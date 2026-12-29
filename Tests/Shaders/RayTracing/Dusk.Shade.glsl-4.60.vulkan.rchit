#version 460 core
// Dusk: the closest hit function 'Shade' as GLSL 4.60 for Vulkan, written by CS2X from the class Demo.Dusk.
#extension GL_EXT_ray_tracing : require

struct Seen
{
    vec3 Color;
    uint Depth;
};

struct BuiltInTriangleIntersectionAttributes
{
    vec2 Barycentrics;
};

struct Material
{
    vec3 Place;
    vec3 Color;
};

struct RayDesc
{
    vec3 Origin;
    float TMin;
    vec3 Direction;
    float TMax;
};

struct Shadow
{
    float Lit;
};

layout(std140, row_major, set = 0, binding = 0) uniform Globals
{
    vec3 Light;
    vec3 Sky;
    float Glow;
};

layout(set = 0, binding = 5) uniform accelerationStructureEXT Scene;

rayPayloadInEXT Seen cs2x_payload;
hitAttributeEXT BuiltInTriangleIntersectionAttributes cs2x_attributes;

layout(location = 0) callableDataEXT Material cs2x_called_Material;

void cs2x_CallShader_Material(uint index, inout Material parameter)
{
    cs2x_called_Material = parameter;
    executeCallableEXT(index, 0);
    parameter = cs2x_called_Material;
}

layout(location = 0) rayPayloadEXT Shadow cs2x_traced_Shadow;

void cs2x_TraceRay_Shadow(accelerationStructureEXT scene, int flags, uint mask, uint offset, uint stride, uint miss, RayDesc ray, inout Shadow payload)
{
    cs2x_traced_Shadow = payload;
    traceRayEXT(scene, uint(flags), mask, offset, stride, miss, ray.Origin, ray.TMin, ray.Direction, ray.TMax, 0);
    payload = cs2x_traced_Shadow;
}

void Shade(inout Seen seen, BuiltInTriangleIntersectionAttributes attributes)
{
    vec3 place = vec3(gl_WorldRayOriginEXT) + (vec3(gl_WorldRayDirectionEXT) * float(gl_RayTmaxEXT));
    Material material = Material(vec3(0.0), vec3(0.0));
    material.Place = place;
    cs2x_CallShader_Material(uint(gl_InstanceCustomIndexEXT) & 1u, material);
    RayDesc toLight = RayDesc(vec3(0.0), 0.0, vec3(0.0), 0.0);
    toLight.Origin = place;
    toLight.TMin = 0.001;
    toLight.Direction = normalize(Light - place);
    toLight.TMax = length(Light - place);
    Shadow shadow = Shadow(0.0);
    cs2x_TraceRay_Shadow(Scene, 12, 255u, 1u, 1u, 1u, toLight, shadow);
    float front = (uint(gl_HitKindEXT) == 254u) ? 1.0 : 0.5;
    seen.Color = ((material.Color * shadow.Lit) * front) * (1.0 - attributes.Barycentrics.x);
    seen.Depth = seen.Depth + 1u;
}

void main()
{
    Shade(cs2x_payload, cs2x_attributes);
}

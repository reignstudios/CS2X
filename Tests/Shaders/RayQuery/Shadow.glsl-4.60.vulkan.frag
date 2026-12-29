#version 460 core
// Shadow: the pixel function 'Ps' as GLSL 4.60 for Vulkan, written by CS2X from the class Demo.Shadow.
#extension GL_EXT_ray_query : require

const int CommittedStatus_Nothing = 0;
const int CommittedStatus_TriangleHit = 1;
const int CommittedStatus_ProceduralPrimitiveHit = 2;

struct Shaded
{
    vec4 Color;
};

struct Seen
{
    vec4 Position;
    vec3 World;
};

struct RayDesc
{
    vec3 Origin;
    float TMin;
    vec3 Direction;
    float TMax;
};

layout(std140, row_major, set = 0, binding = 0) uniform Globals
{
    mat4 Transform;
    vec3 Light;
};

layout(set = 0, binding = 1) uniform accelerationStructureEXT Scene;

layout(location = 0) in vec3 io_TEXCOORD0;
layout(location = 0) out vec4 out_Color;

void cs2x_TraceRayInline(rayQueryEXT t, accelerationStructureEXT x1, int x2, uint x3, RayDesc x4)
{
    rayQueryInitializeEXT(t, x1, uint(x2), x3, x4.Origin, x4.TMin, x4.Direction, x4.TMax);
}

float Reaches(vec3 from, vec3 to)
{
    RayDesc ray = RayDesc(vec3(0.0), 0.0, vec3(0.0), 0.0);
    ray.Origin = from;
    ray.TMin = 0.001;
    ray.Direction = to - from;
    ray.TMax = 1.0;
    rayQueryEXT query;
    cs2x_TraceRayInline(query, Scene, 5, 255u, ray);
    rayQueryProceedEXT(query);
    return (int(rayQueryGetIntersectionTypeEXT(query, true)) == CommittedStatus_Nothing) ? 1.0 : 0.25;
}

Shaded Ps(Seen input_)
{
    Shaded output_ = Shaded(vec4(0.0));
    float light = Reaches(input_.World, Light);
    output_.Color = vec4(light, light, light, 1.0);
    return output_;
}

void main()
{
    Seen stage_input = Seen(gl_FragCoord, io_TEXCOORD0);
    Shaded stage_output = Ps(stage_input);
    out_Color = stage_output.Color;
}

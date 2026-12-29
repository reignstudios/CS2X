// Paint: HLSL 6.3, written by CS2X from the class Demo.Paint.
// Ray generation function: Render (lib_6_3).
// Miss function: Beyond (lib_6_3).
// Miss function: Unshadowed (lib_6_3).
// Closest hit function: Shade of the hit group Surface (lib_6_3).
// Any hit function: Through of the hit group Leaves (lib_6_3).
// Callable function: Plain (lib_6_3).
// Callable function: Checked (lib_6_3).

#define RayFlags_None 0
#define RayFlags_ForceOpaque 1
#define RayFlags_ForceNonOpaque 2
#define RayFlags_AcceptFirstHitAndEndSearch 4
#define RayFlags_SkipClosestHitShader 8
#define RayFlags_CullBackFacingTriangles 16
#define RayFlags_CullFrontFacingTriangles 32
#define RayFlags_CullOpaque 64
#define RayFlags_CullNonOpaque 128

struct Seen
{
    float3 Color;
    uint Depth;
};

struct Shadow
{
    float Lit;
};

struct Material
{
    float3 Place;
    float3 Color;
};

struct Camera
{
    float3 Eye;
    float Near;
    float3 Right;
    float Far;
    float3 Up;
    float3 Forward;
};

cbuffer View : register(b1)
{
    Camera View;
};

float3 Light;
float3 Sky;

RaytracingAccelerationStructure Scene : register(t1);
RWTexture2D<float4> Picture : register(u0);

Texture2D Leaf : register(t0);
SamplerState LeafSampler : register(s0);

static RayDesc Through_2(uint3 pixel, uint3 size)
{
    float2 place = (((float2((float)(pixel.x), (float)(pixel.y)) + 0.5) / float2((float)(size.x), (float)(size.y))) * 2.0) - 1.0;
    RayDesc ray = (RayDesc)0;
    ray.Origin = View.Eye;
    ray.TMin = View.Near;
    ray.Direction = normalize((View.Forward + (View.Right * place.x)) - (View.Up * place.y));
    ray.TMax = View.Far;
    return ray;
}

[shader("raygeneration")]
void Render()
{
    uint3 pixel = DispatchRaysIndex();
    Seen seen = (Seen)0;
    TraceRay(Scene, RayFlags_None, 255u, 0u, 1u, 0u, Through_2(pixel, DispatchRaysDimensions()), seen);
    Picture[uint2(pixel.x, pixel.y)] = float4(seen.Color, 1.0);
}

[shader("miss")]
void Beyond(inout Seen seen)
{
    seen.Color = Sky * (0.5 + (0.5 * WorldRayDirection().y));
}

[shader("miss")]
void Unshadowed(inout Shadow shadow)
{
    shadow.Lit = 1.0;
}

[shader("closesthit")]
void Shade(inout Seen seen, BuiltInTriangleIntersectionAttributes attributes)
{
    float3 place = WorldRayOrigin() + (WorldRayDirection() * RayTCurrent());
    Material material = (Material)0;
    material.Place = place;
    CallShader(InstanceID() & 1u, material);
    RayDesc toLight = (RayDesc)0;
    toLight.Origin = place;
    toLight.TMin = 0.001;
    toLight.Direction = normalize(Light - place);
    toLight.TMax = length(Light - place);
    Shadow shadow = (Shadow)0;
    TraceRay(Scene, 12, 255u, 1u, 1u, 1u, toLight, shadow);
    float front = (HitKind() == 254u) ? 1.0 : 0.5;
    seen.Color = ((material.Color * shadow.Lit) * front) * (1.0 - attributes.barycentrics.x);
    seen.Depth = seen.Depth + 1u;
}

[shader("anyhit")]
void Through(inout Shadow shadow, BuiltInTriangleIntersectionAttributes attributes)
{
    if (Leaf.SampleLevel(LeafSampler, attributes.barycentrics, 0.0).w < 0.5)
    {
        IgnoreHit();
    }
    shadow.Lit = 0.0;
    AcceptHitAndEndSearch();
}

[shader("callable")]
void Plain(inout Material material)
{
    material.Color = float3(0.75, 0.75, 0.75);
}

[shader("callable")]
void Checked(inout Material material)
{
    float3 cell = floor(material.Place);
    float odd = frac(((cell.x + cell.y) + cell.z) * 0.5) * 2.0;
    material.Color = lerp(float3(0.125, 0.125, 0.125), float3(1.0, 1.0, 1.0), odd);
}

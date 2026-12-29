// Shadow: HLSL 6.5, written by CS2X from the class Demo.Shadow.
// Vertex function: Vs (vs_6_5).
// Pixel function: Ps (ps_6_5).

#define CommittedStatus_Nothing 0
#define CommittedStatus_TriangleHit 1
#define CommittedStatus_ProceduralPrimitiveHit 2

struct Seen
{
    float4 Position : SV_Position;
    float3 World : TEXCOORD0;
};

struct Vertex
{
    float4 Position : POSITION0;
};

struct Shaded
{
    float4 Color : SV_Target0;
};

float4x4 Transform;
float3 Light;

RaytracingAccelerationStructure Scene : register(t0);

Seen Vs(Vertex input)
{
    Seen output = (Seen)0;
    output.Position = mul(input.Position, Transform);
    output.World = input.Position.xyz;
    return output;
}

float Reaches(float3 from, float3 to)
{
    RayDesc ray = (RayDesc)0;
    ray.Origin = from;
    ray.TMin = 0.001;
    ray.Direction = to - from;
    ray.TMax = 1.0;
    RayQuery<RAY_FLAG_NONE> query;
    query.TraceRayInline(Scene, 5, 255u, ray);
    query.Proceed();
    return (query.CommittedStatus() == CommittedStatus_Nothing) ? 1.0 : 0.25;
}

Shaded Ps(Seen input)
{
    Shaded output = (Shaded)0;
    float light = Reaches(input.World, Light);
    output.Color = float4(light, light, light, 1.0);
    return output;
}

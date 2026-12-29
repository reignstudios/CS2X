// Both: HLSL 6.5, written by CS2X from the class Demo.Both.
// Compute function: Cs (cs_6_5).

#define RayFlags_None 0
#define RayFlags_ForceOpaque 1
#define RayFlags_ForceNonOpaque 2
#define RayFlags_AcceptFirstHitAndEndSearch 4
#define RayFlags_SkipClosestHitShader 8
#define RayFlags_CullBackFacingTriangles 16
#define RayFlags_CullFrontFacingTriangles 32
#define RayFlags_CullOpaque 64
#define RayFlags_CullNonOpaque 128

#define CommittedStatus_Nothing 0
#define CommittedStatus_TriangleHit 1
#define CommittedStatus_ProceduralPrimitiveHit 2

struct Depths
{
    float Near;
    float Far;
};

RaytracingAccelerationStructure Walls : register(t0);
RaytracingAccelerationStructure Glass : register(t5);
RWStructuredBuffer<Depths> Hits : register(u0);

float Through(float3 origin, float3 direction)
{
    RayDesc ray = (RayDesc)0;
    ray.Origin = origin;
    ray.TMin = 0.0;
    ray.Direction = direction;
    ray.TMax = 100.0;
    RayQuery<RAY_FLAG_NONE> glass;
    glass.TraceRayInline(Glass, RayFlags_ForceOpaque, 255u, ray);
    glass.Proceed();
    return (glass.CommittedStatus() == CommittedStatus_Nothing) ? 100.0 : glass.CommittedRayT();
}

[numthreads(4, 1, 1)]
void Cs(uint3 thread : SV_DispatchThreadID)
{
    RayDesc ray = (RayDesc)0;
    ray.Origin = float3(thread.x, 0.0, 0.0);
    ray.TMin = 0.0;
    ray.Direction = float3(0.0, 0.0, 1.0);
    ray.TMax = 100.0;
    RayQuery<RAY_FLAG_NONE> first;
    RayQuery<RAY_FLAG_NONE> second;
    first.TraceRayInline(Walls, RayFlags_ForceOpaque, 255u, ray);
    second.TraceRayInline(Glass, 17, 15u, ray);
    first.Proceed();
    second.Proceed();
    Depths depths = (Depths)0;
    depths.Near = (first.CommittedStatus() == CommittedStatus_Nothing) ? Through(ray.Origin, ray.Direction) : first.CommittedRayT();
    depths.Far = (second.CommittedStatus() == CommittedStatus_TriangleHit) ? second.CommittedRayT() : 0.0;
    Hits[thread.x] = depths;
}

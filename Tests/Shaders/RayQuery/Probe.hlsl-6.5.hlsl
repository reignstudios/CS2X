// Probe: HLSL 6.5, written by CS2X from the class Demo.Probe.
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

#define CandidateType_NonOpaqueTriangle 0
#define CandidateType_ProceduralPrimitive 1

#define CommittedStatus_Nothing 0
#define CommittedStatus_TriangleHit 1
#define CommittedStatus_ProceduralPrimitiveHit 2

struct Asked
{
    float3 Origin;
    float Near;
    float3 Direction;
    float Far;
};

struct Found
{
    float Distance;
    uint Instance;
    uint Id;
    uint Primitive;
    uint Geometry;
    uint Kind;
    float2 Weights;
    float3 Origin;
    float3 Direction;
    float3 Moved;
    float3 Back;
};

float Radius;
uint Mask;

RaytracingAccelerationStructure Scene : register(t3);
StructuredBuffer<Asked> Rays : register(t0);
RWStructuredBuffer<Found> Hits : register(u0);

float Ball(float3 origin, float3 direction)
{
    float a = dot(direction, direction);
    float b = dot(origin, direction);
    float c = dot(origin, origin) - (Radius * Radius);
    float inside = (b * b) - (a * c);
    if (inside < 0.0)
    {
        return -1.0;
    }
    return ((-b) - sqrt(inside)) / a;
}

[numthreads(8, 1, 1)]
void Cs(uint3 thread : SV_DispatchThreadID)
{
    Asked asked = Rays[thread.x];
    RayDesc ray = (RayDesc)0;
    ray.Origin = asked.Origin;
    ray.TMin = asked.Near;
    ray.Direction = asked.Direction;
    ray.TMax = asked.Far;
    RayQuery<RAY_FLAG_NONE> query;
    query.TraceRayInline(Scene, RayFlags_CullBackFacingTriangles, Mask, ray);
    uint steps = 0u;
    while (query.Proceed())
    {
        steps++;
        if (steps > 64u)
        {
            query.Abort();
        }
        else if (query.CandidateType() == CandidateType_NonOpaqueTriangle)
        {
            float2 weights = query.CandidateTriangleBarycentrics();
            if ((((weights.x + weights.y) < 0.5) && query.CandidateTriangleFrontFace()) && (query.CandidateTriangleRayT() > query.RayTMin()))
            {
                query.CommitNonOpaqueTriangleHit();
            }
        }
        else
        {
            float at = Ball(query.CandidateObjectRayOrigin(), query.CandidateObjectRayDirection());
            bool counts = query.CandidateProceduralPrimitiveNonOpaque() || (query.CandidateInstanceID() != 7u);
            if (((at >= query.RayTMin()) && counts) && (((query.CandidateInstanceIndex() + query.CandidateGeometryIndex()) + query.CandidatePrimitiveIndex()) < 1000u))
            {
                query.CommitProceduralPrimitiveHit(at);
            }
        }
    }
    Found found = (Found)0;
    found.Kind = (uint)(query.CommittedStatus());
    found.Origin = query.WorldRayOrigin();
    found.Direction = query.WorldRayDirection();
    if (query.CommittedStatus() != CommittedStatus_Nothing)
    {
        found.Distance = query.CommittedRayT();
        found.Instance = query.CommittedInstanceIndex();
        found.Id = query.CommittedInstanceID();
        found.Primitive = query.CommittedPrimitiveIndex();
        found.Geometry = query.CommittedGeometryIndex();
        float3 place = query.CommittedObjectRayOrigin() + (query.CommittedObjectRayDirection() * found.Distance);
        found.Moved = mul(query.CommittedObjectToWorld3x4(), float4(place, 1.0));
        found.Back = mul(query.CommittedWorldToObject3x4(), float4(found.Moved, 1.0));
        float3x4 there = query.CandidateObjectToWorld3x4();
        float3x4 back = query.CandidateWorldToObject3x4();
        found.Back = found.Back + ((there._11 - there._11) * back._11);
    }
    if (query.CommittedStatus() == CommittedStatus_TriangleHit)
    {
        found.Weights = query.CommittedTriangleBarycentrics();
        if (!query.CommittedTriangleFrontFace())
        {
            found.Kind = found.Kind + 16u;
        }
    }
    Hits[thread.x] = found;
}

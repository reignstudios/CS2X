// Balls: HLSL 6.3, written by CS2X from the class Demo.Balls.
// Ray generation function: Start (lib_6_3).
// Miss function: Nothing (lib_6_3).
// Intersection function: Around of the hit group Balls (lib_6_3).
// Closest hit function: Nearest of the hit group Balls (lib_6_3).

#define RayFlags_None 0
#define RayFlags_ForceOpaque 1
#define RayFlags_ForceNonOpaque 2
#define RayFlags_AcceptFirstHitAndEndSearch 4
#define RayFlags_SkipClosestHitShader 8
#define RayFlags_CullBackFacingTriangles 16
#define RayFlags_CullFrontFacingTriangles 32
#define RayFlags_CullOpaque 64
#define RayFlags_CullNonOpaque 128

struct Asked
{
    float3 Origin;
    float Near;
    float3 Direction;
    float Far;
};

struct Seen
{
    float3 Color;
    uint Depth;
};

struct OnBall
{
    float3 Normal;
};

float Radius;

RaytracingAccelerationStructure Scene : register(t0);
StructuredBuffer<Asked> Rays : register(t1);
RWStructuredBuffer<Seen> Found : register(u0);

[shader("raygeneration")]
void Start()
{
    uint number = DispatchRaysIndex().x;
    Asked asked = Rays[number];
    RayDesc ray = (RayDesc)0;
    ray.Origin = asked.Origin;
    ray.TMin = asked.Near;
    ray.Direction = asked.Direction;
    ray.TMax = asked.Far;
    Seen seen = (Seen)0;
    TraceRay(Scene, RayFlags_CullBackFacingTriangles, 255u, 0u, 0u, 0u, ray, seen);
    Found[number] = seen;
}

[shader("miss")]
void Nothing(inout Seen seen)
{
    seen.Depth = DispatchRaysDimensions().x;
}

[shader("intersection")]
void Around()
{
    float3 origin = ObjectRayOrigin();
    float3 direction = ObjectRayDirection();
    float a = dot(direction, direction);
    float b = dot(origin, direction);
    float inside = (b * b) - (a * (dot(origin, origin) - (Radius * Radius)));
    if (inside >= 0.0)
    {
        float at = ((-b) - sqrt(inside)) / a;
        OnBall ball = (OnBall)0;
        ball.Normal = normalize(origin + (direction * at));
        if (ReportHit(at, PrimitiveIndex(), ball))
        {
            return;
        }
    }
}

[shader("closesthit")]
void Nearest(inout Seen seen, OnBall ball)
{
    seen.Color = (mul(ObjectToWorld3x4(), float4(ball.Normal, 0.0)) * 0.5) + 0.5;
    seen.Depth = InstanceIndex() + HitKind();
}

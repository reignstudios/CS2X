// Simulate: HLSL 5.0, written by CS2X from the class Demo.Simulate.
// Compute function: Main (cs_5_0).

#define Edge_Stop 0
#define Edge_Bounce 1
#define Edge_Wrap 2

struct Particle
{
    float3 Position;
    float Life;
    float3 Velocity;
    uint Seed;
};

struct Step
{
    float3 Gravity;
    float Delta;
    uint Count;
};

cbuffer Frame : register(b1)
{
    Step Frame;
};

float Damping = 0.5;
int Edges = Edge_Bounce;

StructuredBuffer<Particle> Before : register(t0);
RWStructuredBuffer<Particle> After : register(u0);
RWStructuredBuffer<uint> Alive : register(u1);

uint Next(uint seed)
{
    return (seed * 1664525u) + 1013904223u;
}

Particle Move(Particle particle)
{
    particle.Velocity = particle.Velocity + (Frame.Gravity * Frame.Delta);
    particle.Position = particle.Position + (particle.Velocity * Frame.Delta);
    switch (Edges)
    {
        case Edge_Bounce:
            if (particle.Position.y < 0.0)
            {
                particle.Position.y = -particle.Position.y;
                particle.Velocity.y = (-particle.Velocity.y) * Damping;
            }
            break;
        case Edge_Wrap:
            particle.Position.y = frac(particle.Position.y);
            break;
        default:
            particle.Position.y = max(particle.Position.y, 0.0);
            break;
    }
    particle.Life = particle.Life - Frame.Delta;
    particle.Seed = Next(particle.Seed);
    return particle;
}

[numthreads(64, 1, 1)]
void Main(uint3 thread : SV_DispatchThreadID, uint3 inGroup : SV_GroupThreadID, uint3 group : SV_GroupID, uint index : SV_GroupIndex)
{
    uint at = (group.x * 64u) + inGroup.x;
    if (thread.x >= Frame.Count)
    {
        return;
    }
    Particle particle = Move(Before[at]);
    After[thread.x] = particle;
    Alive[thread.x] = (particle.Life > 0.0) ? (index + 1u) : 0u;
}

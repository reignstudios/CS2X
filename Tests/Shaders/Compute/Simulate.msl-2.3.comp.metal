#include <metal_stdlib>

using namespace metal;

constant int Edge_Bounce = 1;
constant int Edge_Wrap = 2;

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

struct Globals
{
    float Damping;
    int Edges;
};

static uint Next(uint seed)
{
    return (seed * 1664525u) + 1013904223u;
}

static Particle Move(constant Globals& globals, constant Step& Frame, Particle particle)
{
    particle.Velocity = particle.Velocity + (Frame.Gravity * Frame.Delta);
    particle.Position = particle.Position + (particle.Velocity * Frame.Delta);
    switch (globals.Edges)
    {
        case Edge_Bounce:
        {
            if (particle.Position.y < 0.0f)
            {
                particle.Position.y = -particle.Position.y;
                particle.Velocity.y = (-particle.Velocity.y) * globals.Damping;
            }
            break;
        }
        case Edge_Wrap:
        {
            particle.Position.y = fract(particle.Position.y);
            break;
        }
        default:
        {
            particle.Position.y = max(particle.Position.y, 0.0f);
            break;
        }
    }
    particle.Life = particle.Life - Frame.Delta;
    particle.Seed = Next(particle.Seed);
    return particle;
}

static void Main(constant Globals& globals, constant Step& Frame, const device Particle* Before, device Particle* After, device uint* Alive, uint3 thread_, uint3 inGroup, uint3 group, uint index)
{
    uint at = (group.x * 64u) + inGroup.x;
    if (thread_.x >= Frame.Count)
    {
        return;
    }
    Particle particle = Move(globals, Frame, Before[at]);
    After[thread_.x] = particle;
    Alive[thread_.x] = (particle.Life > 0.0f) ? (index + 1u) : 0u;
}

kernel void compute_main(uint3 thread_ [[thread_position_in_grid]], uint3 inGroup [[thread_position_in_threadgroup]], uint3 group [[threadgroup_position_in_grid]], uint index [[thread_index_in_threadgroup]], constant Globals& globals [[buffer(0)]], constant Step& Frame [[buffer(1)]], const device Particle* Before [[buffer(2)]], device Particle* After [[buffer(3)]], device uint* Alive [[buffer(4)]])
{
    Main(globals, Frame, Before, After, Alive, thread_, inGroup, group, index);
}

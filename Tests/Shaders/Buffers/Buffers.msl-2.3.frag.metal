#include <metal_stdlib>

using namespace metal;

struct PixelInput
{
    float4 Position;
    float2 UV;
};

struct Glow
{
    float Strength;
    float3 Color;
};

struct Particle
{
    float3 Position;
    float Life;
    float2 UV;
    float3 Velocity;
    float Mass;
    float4x4 World;
    float2x3 Small;
    float Weights[3];
    Glow Inside;
    Glow Many[2];
    int Count;
    uint Flags;
    float3 Tail;
    float3 Points[2];
    float2x2 Turn;
};

struct Globals
{
    float4x4 Transform;
    int First;
};

static float3 Lit(const device float3* Directions, Particle particle, int direction)
{
    return (particle.Inside.Color * particle.Inside.Strength) + (Directions[direction] * particle.Weights[1]);
}

static float2 cs2x_row(float2x3 m, int row)
{
    return float2(m[0][row], m[1][row]);
}

static float4 cs2x_row_2(float4x4 m, int row)
{
    return float4(m[0][row], m[1][row], m[2][row], m[3][row]);
}

static float4 Pixel(constant Globals& globals, texture2d<float> Diffuse, sampler Linear, const device Particle* Particles, const device float3* Directions, const device float4x4* Bones, const device float* Heights, PixelInput input)
{
    Particle first = Particles[globals.First];
    Particle next = Particles[globals.First + 1];
    uint last = uint(first.Count) + first.Flags;
    float3 color = ((Lit(Directions, first, 2) + next.Many[1].Color) + next.Points[1]) + Particles[last].Tail;
    float4 moved = float4(first.Position + first.Velocity, 1.0f) * Bones[next.Count];
    float2 turned = (first.UV * next.Turn) + cs2x_row(first.Small, 2);
    float height = ((Heights[3] + first.Life) + first.Mass) + cs2x_row_2(first.World, 3)[2];
    return Diffuse.sample(Linear, input.UV + turned) * float4(color + moved.xyz, height);
}

struct fragment_in
{
    float4 Position [[position]];
    float2 UV [[user(TEXCOORD0)]];
};

struct fragment_out
{
    float4 Target [[color(0)]];
};

fragment fragment_out fragment_main(fragment_in input [[stage_in]], constant Globals& globals [[buffer(0)]], texture2d<float> Diffuse [[texture(0)]], sampler Linear [[sampler(0)]], const device Particle* Particles [[buffer(1)]], const device float3* Directions [[buffer(4)]], const device float4x4* Bones [[buffer(2)]], const device float* Heights [[buffer(3)]])
{
    PixelInput stage_input;
    stage_input.Position = input.Position;
    stage_input.UV = input.UV;
    fragment_out output;
    output.Target = Pixel(globals, Diffuse, Linear, Particles, Directions, Bones, Heights, stage_input);
    return output;
}

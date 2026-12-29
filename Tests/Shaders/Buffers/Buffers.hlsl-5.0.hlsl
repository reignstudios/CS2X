// Buffers: HLSL 5.0, written by CS2X from the class Demo.Buffers.
// Vertex function: Vertex (vs_5_0).
// Pixel function: Pixel (ps_5_0).

struct PixelInput
{
    float4 Position : SV_Position;
    float2 UV : TEXCOORD0;
};

struct VertexInput
{
    float3 Position : POSITION0;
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
    float3x2 Small;
    float Weights[3];
    Glow Inside;
    Glow Many[2];
    int Count;
    uint Flags;
    float3 Tail;
    float3 Points[2];
    float2x2 Turn;
};

float4x4 Transform;
int First;

Texture2D Diffuse : register(t0);
SamplerState Linear : register(s0);

StructuredBuffer<Particle> Particles : register(t1);
StructuredBuffer<float3> Directions : register(t4);
StructuredBuffer<float4x4> Bones : register(t2);
StructuredBuffer<float> Heights : register(t3);

PixelInput Vertex(VertexInput input)
{
    PixelInput output;
    output.Position = mul(float4(input.Position, 1.0), Transform);
    output.UV = input.Position.xy;
    return output;
}

float3 Lit(Particle particle, int direction)
{
    return (particle.Inside.Color * particle.Inside.Strength) + (Directions[direction] * particle.Weights[1]);
}

float4 Pixel(PixelInput input) : SV_Target0
{
    Particle first = Particles[First];
    Particle next = Particles[First + 1];
    uint last = ((uint)(first.Count)) + first.Flags;
    float3 color = ((Lit(first, 2) + next.Many[1].Color) + next.Points[1]) + Particles[last].Tail;
    float4 moved = mul(float4(first.Position + first.Velocity, 1.0), Bones[next.Count]);
    float2 turned = mul(first.UV, next.Turn) + first.Small[2];
    float height = ((Heights[3] + first.Life) + first.Mass) + first.World[3][2];
    return Diffuse.Sample(Linear, input.UV + turned) * float4(color + moved.xyz, height);
}

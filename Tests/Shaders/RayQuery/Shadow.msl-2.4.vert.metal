#include <metal_stdlib>

using namespace metal;

struct Vertex
{
    float4 Position;
};

struct Seen
{
    float4 Position;
    float3 World;
};

struct Globals
{
    float4x4 Transform;
    float3 Light;
};

static Seen Vs(constant Globals& globals, Vertex input)
{
    Seen output = Seen{};
    output.Position = input.Position * globals.Transform;
    output.World = input.Position.xyz;
    return output;
}

struct vertex_in
{
    float4 Position [[attribute(0)]];
};

struct vertex_out
{
    float4 Position [[position]];
    float3 World [[user(TEXCOORD0)]];
};

vertex vertex_out vertex_main(vertex_in input [[stage_in]], constant Globals& globals [[buffer(0)]])
{
    Vertex stage_input;
    stage_input.Position = input.Position;
    Seen stage_output = Vs(globals, stage_input);
    vertex_out output;
    output.Position = stage_output.Position;
    output.World = stage_output.World;
    return output;
}

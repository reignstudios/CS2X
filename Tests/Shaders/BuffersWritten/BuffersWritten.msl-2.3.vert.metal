#include <metal_stdlib>

using namespace metal;

struct VertexInput
{
    float3 Position;
};

struct PixelInput
{
    float4 Position;
    float2 UV;
};

struct Globals
{
    float4x4 Transform;
    float4 Tint;
};

static PixelInput Vertex(constant Globals& globals, VertexInput input)
{
    PixelInput output;
    output.Position = float4(input.Position, 1.0f) * globals.Transform;
    output.UV = input.Position.xy;
    return output;
}

struct vertex_in
{
    float3 Position [[attribute(0)]];
};

struct vertex_out
{
    float4 Position [[position]];
    float2 UV [[user(TEXCOORD0)]];
};

vertex vertex_out vertex_main(vertex_in input [[stage_in]], constant Globals& globals [[buffer(0)]])
{
    VertexInput stage_input;
    stage_input.Position = input.Position;
    PixelInput stage_output = Vertex(globals, stage_input);
    vertex_out output;
    output.Position = stage_output.Position;
    output.UV = stage_output.UV;
    return output;
}

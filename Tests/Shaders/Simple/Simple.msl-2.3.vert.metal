#include <metal_stdlib>

using namespace metal;

struct SimpleVertex
{
    float3 Position;
    float2 UV;
    float4 Color;
};

struct SimplePixel
{
    float4 Position;
    float2 UV;
    float4 Color;
};

struct Globals
{
    float4x4 WorldViewProjection;
    float4 Tint;
    float Fade;
};

static SimplePixel Vertex(constant Globals& globals, SimpleVertex input)
{
    SimplePixel output;
    output.Position = float4(input.Position, 1.0f) * globals.WorldViewProjection;
    output.UV = input.UV;
    output.Color = input.Color;
    return output;
}

struct vertex_in
{
    float3 Position [[attribute(0)]];
    float2 UV [[attribute(1)]];
    float4 Color [[attribute(2)]];
};

struct vertex_out
{
    float4 Position [[position]];
    float2 UV [[user(TEXCOORD0)]];
    float4 Color [[user(COLOR0)]];
};

vertex vertex_out vertex_main(vertex_in input [[stage_in]], constant Globals& globals [[buffer(0)]])
{
    SimpleVertex stage_input;
    stage_input.Position = input.Position;
    stage_input.UV = input.UV;
    stage_input.Color = input.Color;
    SimplePixel stage_output = Vertex(globals, stage_input);
    vertex_out output;
    output.Position = stage_output.Position;
    output.UV = stage_output.UV;
    output.Color = stage_output.Color;
    return output;
}

#include <metal_stdlib>

using namespace metal;

struct MeshVertex
{
    float4 Position;
    float4 Color;
};

static float4 Pixel(MeshVertex input)
{
    return input.Color;
}

struct fragment_in
{
    float4 Position [[position]];
    float4 Color [[user(COLOR0)]];
};

struct fragment_out
{
    float4 Target [[color(0)]];
};

fragment fragment_out fragment_main(fragment_in input [[stage_in]])
{
    MeshVertex stage_input;
    stage_input.Position = input.Position;
    stage_input.Color = input.Color;
    fragment_out output;
    output.Target = Pixel(stage_input);
    return output;
}

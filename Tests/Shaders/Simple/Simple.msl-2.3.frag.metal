#include <metal_stdlib>

using namespace metal;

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

static float4 Pixel(constant Globals& globals, texture2d<float> Diffuse, sampler Linear, SimplePixel input)
{
    float4 color = Diffuse.sample(Linear, input.UV) * input.Color;
    return mix(color, globals.Tint, float4(globals.Fade));
}

struct fragment_in
{
    float4 Position [[position]];
    float2 UV [[user(TEXCOORD0)]];
    float4 Color [[user(COLOR0)]];
};

struct fragment_out
{
    float4 Target [[color(0)]];
};

fragment fragment_out fragment_main(fragment_in input [[stage_in]], constant Globals& globals [[buffer(0)]], texture2d<float> Diffuse [[texture(0)]], sampler Linear [[sampler(0)]])
{
    SimplePixel stage_input;
    stage_input.Position = input.Position;
    stage_input.UV = input.UV;
    stage_input.Color = input.Color;
    fragment_out output;
    output.Target = Pixel(globals, Diffuse, Linear, stage_input);
    return output;
}

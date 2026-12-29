#include <metal_stdlib>

using namespace metal;

struct Seen
{
    float4 Position;
    float4 Color;
    float Fade;
    uint Id;
};

static float4 Pixel(Seen input)
{
    return (input.Color * input.Fade) + float4(float(input.Id), 0.0f, 0.0f, 0.0f);
}

struct fragment_in
{
    float4 Position [[position]];
    float4 Color [[user(COLOR0)]];
    float Fade [[user(TEXCOORD3)]];
    uint Id [[user(TEXCOORD4)]];
};

struct fragment_out
{
    float4 Target [[color(0)]];
};

fragment fragment_out fragment_main(fragment_in input [[stage_in]])
{
    Seen stage_input;
    stage_input.Position = input.Position;
    stage_input.Color = input.Color;
    stage_input.Fade = input.Fade;
    stage_input.Id = input.Id;
    fragment_out output;
    output.Target = Pixel(stage_input);
    return output;
}

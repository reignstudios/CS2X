#include <metal_stdlib>

using namespace metal;

constant int Fog_Linear = 1;
constant int Fog_Squared = 2;

struct PixelInput
{
    float4 Position;
    float2 UV;
    float3 Normal;
    float4 Color;
};

struct PixelOutput
{
    float4 Color;
};

struct PerFrame
{
    float4x4 ViewProjection;
    float3 LightDirection;
    float Ambient;
};

struct Globals
{
    float4x4 World;
    float4 Tint;
    int FogMode;
    float FogDensity;
};

static float4 Unlit_Shade(PixelInput input)
{
    return input.Color;
}

constant float3 Colors_Luma = float3(0.299f, 0.587f, 0.114f);

static float Colors_Brightness(float3 color)
{
    return dot(color, Colors_Luma);
}

static float4 Shade(constant Globals& globals, constant PerFrame& Frame, texture2d<float> Diffuse, sampler Linear, PixelInput input)
{
    float4 color = Unlit_Shade(input) * Diffuse.sample(Linear, input.UV);
    float light = saturate(dot(normalize(input.Normal), -Frame.LightDirection)) + Frame.Ambient;
    color.xyz = color.xyz * light;
    switch (globals.FogMode)
    {
        case Fog_Linear:
        {
            color.xyz = mix(color.xyz, float3(Colors_Brightness(color.xyz)), float3(globals.FogDensity));
            break;
        }
        case Fog_Squared:
        {
            color.xyz = mix(color.xyz, float3(Colors_Brightness(color.xyz)), float3(globals.FogDensity * globals.FogDensity));
            break;
        }
    }
    return color;
}

static PixelOutput Pixel(constant Globals& globals, constant PerFrame& Frame, texture2d<float> Diffuse, sampler Linear, PixelInput input)
{
    PixelOutput output;
    output.Color = Shade(globals, Frame, Diffuse, Linear, input);
    return output;
}

struct fragment_in
{
    float4 Position [[position]];
    float2 UV [[user(TEXCOORD0)]];
    float3 Normal [[user(TEXCOORD1)]];
    float4 Color [[user(COLOR0)]];
};

struct fragment_out
{
    float4 Color [[color(0)]];
};

fragment fragment_out fragment_main(fragment_in input [[stage_in]], constant Globals& globals [[buffer(0)]], constant PerFrame& Frame [[buffer(1)]], texture2d<float> Diffuse [[texture(0)]], sampler Linear [[sampler(0)]])
{
    PixelInput stage_input;
    stage_input.Position = input.Position;
    stage_input.UV = input.UV;
    stage_input.Normal = input.Normal;
    stage_input.Color = input.Color;
    PixelOutput stage_output = Pixel(globals, Frame, Diffuse, Linear, stage_input);
    fragment_out output;
    output.Color = stage_output.Color;
    return output;
}

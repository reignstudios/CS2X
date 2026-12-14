// Simple: HLSL 5.0, written by CS2X from the class Demo.Simple.
// Vertex function: Vertex (vs_5_0).
// Pixel function: Pixel (ps_5_0).

struct SimplePixel
{
    float4 Position : SV_Position;
    float2 UV : TEXCOORD0;
    float4 Color : COLOR0;
};

struct SimpleVertex
{
    float3 Position : POSITION0;
    float2 UV : TEXCOORD0;
    float4 Color : COLOR0;
};

float4x4 WorldViewProjection;
float4 Tint = float4(1.0, 0.5, 0.25, 1.0);
float Fade = 0.25;

Texture2D Diffuse : register(t0);
SamplerState Linear : register(s0);

SimplePixel Vertex(SimpleVertex input)
{
    SimplePixel output;
    output.Position = mul(float4(input.Position, 1.0), WorldViewProjection);
    output.UV = input.UV;
    output.Color = input.Color;
    return output;
}

float4 Pixel(SimplePixel input) : SV_Target0
{
    float4 color = Diffuse.Sample(Linear, input.UV) * input.Color;
    return lerp(color, Tint, Fade);
}

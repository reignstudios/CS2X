// Simple: HLSL 3.0, written by CS2X from the class Demo.Simple.
// Vertex function: Vertex (vs_3_0).
// Pixel function: Pixel (ps_3_0).

struct SimplePixel
{
    float4 Position : POSITION0;
    float2 UV : TEXCOORD0;
    float4 Color : COLOR0;
};

struct SimpleVertex
{
    float3 Position : POSITION0;
    float2 UV : TEXCOORD0;
    float4 Color : COLOR0;
};

float4x4 WorldViewProjection : register(c2);
float4 Tint : register(c0) = float4(1.0, 0.5, 0.25, 1.0);
float Fade : register(c1) = 0.25;

sampler2D Diffuse : register(s0);

SimplePixel Vertex(SimpleVertex input)
{
    SimplePixel output;
    output.Position = mul(float4(input.Position, 1.0), WorldViewProjection);
    output.UV = input.UV;
    output.Color = input.Color;
    return output;
}

float4 Pixel(SimplePixel input) : COLOR0
{
    float4 color = tex2D(Diffuse, input.UV) * input.Color;
    return lerp(color, Tint, Fade);
}

// Textured: HLSL 5.0, written by CS2X from the class Demo.Textured.
// Vertex function: Vertex (vs_5_0).
// Pixel function: Pixel (ps_5_0).

#define Fog_None 0
#define Fog_Linear 1
#define Fog_Squared 2

struct PixelInput
{
    float4 Position : SV_Position;
    float2 UV : TEXCOORD0;
    float3 Normal : TEXCOORD1;
    float4 Color : COLOR0;
};

struct VertexInput
{
    float3 Position : POSITION0;
    float3 Normal : NORMAL0;
    float2 UV : TEXCOORD0;
    float4 Color : COLOR0;
};

struct PixelOutput
{
    float4 Color : SV_Target0;
};

struct PerFrame
{
    float4x4 ViewProjection;
    float3 LightDirection;
    float Ambient;
};

cbuffer Frame : register(b1)
{
    PerFrame Frame;
};

float4x4 World;
float4 Tint = float4(1.0, 1.0, 1.0, 1.0);

Texture2D Diffuse : register(t0);
SamplerState Linear : register(s0);

int FogMode;
float FogDensity = 0.5;

PixelInput Vertex(VertexInput input)
{
    PixelInput output;
    float4 world = mul(float4(input.Position, 1.0), World);
    output.Position = mul(world, Frame.ViewProjection);
    output.UV = input.UV;
    output.Normal = mul(input.Normal, (float3x3)(World));
    output.Color = input.Color * Tint;
    return output;
}

float4 Unlit_Shade(PixelInput input)
{
    return input.Color;
}

static const float3 Colors_Luma = float3(0.299, 0.587, 0.114);

float Colors_Brightness(float3 color)
{
    return dot(color, Colors_Luma);
}

float4 Shade(PixelInput input)
{
    float4 color = Unlit_Shade(input) * Diffuse.Sample(Linear, input.UV);
    float light = saturate(dot(normalize(input.Normal), -Frame.LightDirection)) + Frame.Ambient;
    color.xyz = color.xyz * light;
    switch (FogMode)
    {
        case Fog_Linear:
            color.xyz = lerp(color.xyz, (float3)(Colors_Brightness(color.xyz)), FogDensity);
            break;
        case Fog_Squared:
            color.xyz = lerp(color.xyz, (float3)(Colors_Brightness(color.xyz)), FogDensity * FogDensity);
            break;
    }
    return color;
}

PixelOutput Pixel(PixelInput input)
{
    PixelOutput output;
    output.Color = Shade(input);
    return output;
}

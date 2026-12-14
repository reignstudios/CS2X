// Textured: HLSL 3.0, written by CS2X from the class Demo.Textured.
// Vertex function: Vertex (vs_3_0).
// Pixel function: Pixel (ps_3_0).

#define Fog_None 0
#define Fog_Linear 1
#define Fog_Squared 2

struct PixelInput
{
    float4 Position : POSITION0;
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
    float4 Color : COLOR0;
};

struct PerFrame
{
    float4x4 ViewProjection;
    float3 LightDirection;
    float Ambient;
};

PerFrame Frame : register(c0);
float4x4 World : register(c8);
float4 Tint : register(c12) = float4(1.0, 1.0, 1.0, 1.0);

sampler2D Diffuse : register(s0);

int FogMode : register(c6);
float FogDensity : register(c7) = 0.5;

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
    int selector0 = 0;
    float4 color = Unlit_Shade(input) * tex2D(Diffuse, input.UV);
    float light = saturate(dot(normalize(input.Normal), -Frame.LightDirection)) + Frame.Ambient;
    color.xyz = color.xyz * light;
    selector0 = FogMode;
    if (selector0 == Fog_Linear)
    {
        color.xyz = lerp(color.xyz, (float3)(Colors_Brightness(color.xyz)), FogDensity);
    }
    else if (selector0 == Fog_Squared)
    {
        color.xyz = lerp(color.xyz, (float3)(Colors_Brightness(color.xyz)), FogDensity * FogDensity);
    }
    return color;
}

PixelOutput Pixel(PixelInput input)
{
    PixelOutput output;
    output.Color = Shade(input);
    return output;
}

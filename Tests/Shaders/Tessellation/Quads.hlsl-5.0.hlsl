// Quads: HLSL 5.0, written by CS2X from the class Demo.Quads.
// Vertex function: Vertex (vs_5_0).
// Hull function: Hull (hs_5_0), with the patch constant function PatchConstant.
// Domain function: Domain (ds_5_0).
// Pixel function: Pixel (ps_5_0).

struct Lifted
{
    float3 World : WORLD;
    float4 Color : COLOR0;
};

struct Corner
{
    float3 Position : POSITION0;
    float2 UV : TEXCOORD0;
    float4 Color : COLOR0;
};

struct QuadFactors
{
    float4 Tint : COLOR1;
    float Edges[4] : SV_TessFactor;
    float Inside[2] : SV_InsideTessFactor;
    float2 Bias : TEXCOORD4;
};

struct Pinned
{
    float3 World : WORLD;
    float4 Color : COLOR0;
    float Weight : TEXCOORD2;
};

struct Shaded
{
    float4 Position : SV_Position;
    float2 UV : TEXCOORD0;
    float4 Color : COLOR0;
    float Fade : TEXCOORD1;
};

struct Scene
{
    float4x4 ViewProjection;
    float Level;
    float Inner;
};

cbuffer Frame : register(b1)
{
    Scene Frame;
};

float4 Tint = float4(1.0, 0.5, 0.25, 1.0);

Lifted Vertex(Corner input)
{
    Lifted output;
    output.World = input.Position;
    output.Color = input.Color;
    return output;
}

QuadFactors PatchConstant(InputPatch<Lifted, 4> patch)
{
    QuadFactors factors;
    factors.Edges = (float[4])0;
    factors.Inside = (float[2])0;
    factors.Edges[0] = Frame.Level;
    factors.Edges[1] = Frame.Level * 2.0;
    factors.Edges[2] = Frame.Level;
    factors.Edges[3] = Frame.Level * 2.0;
    factors.Inside[0] = Frame.Inner;
    factors.Inside[1] = Frame.Inner * 2.0;
    factors.Tint = Tint * patch[0].Color;
    factors.Bias = float2(0.125, 0.25);
    return factors;
}

[domain("quad")]
[partitioning("integer")]
[outputtopology("triangle_ccw")]
[outputcontrolpoints(4)]
[patchconstantfunc("PatchConstant")]
Pinned Hull(InputPatch<Lifted, 4> patch, uint index : SV_OutputControlPointID, uint primitive : SV_PrimitiveID)
{
    Pinned output;
    output.World = patch[index].World;
    output.Color = patch[index].Color;
    output.Weight = ((float)(index)) + ((float)(primitive));
    return output;
}

[domain("quad")]
Shaded Domain(const OutputPatch<Pinned, 4> patch, QuadFactors factors, float2 location : SV_DomainLocation, uint primitive : SV_PrimitiveID)
{
    Shaded output;
    float3 low = lerp(patch[0].World, patch[1].World, location.x);
    float3 high = lerp(patch[3].World, patch[2].World, location.x);
    output.Position = mul(float4(lerp(low, high, location.y), 1.0), Frame.ViewProjection);
    output.UV = location + factors.Bias;
    output.Color = lerp(patch[0].Color, patch[2].Color, location.x) * factors.Tint;
    output.Fade = ((patch[1].Weight * 0.125) + (factors.Inside[1] * 0.0625)) + ((float)(primitive));
    return output;
}

float4 Pixel(Shaded input) : SV_Target0
{
    return (input.Color * (1.0 - input.Fade)) + float4(input.UV, 0.0, 0.0);
}

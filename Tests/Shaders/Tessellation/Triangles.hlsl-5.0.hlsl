// Triangles: HLSL 5.0, written by CS2X from the class Demo.Triangles.
// Vertex function: Vertex (vs_5_0).
// Hull function: Hull (hs_5_0), with the patch constant function PatchConstant.
// Domain function: Domain (ds_5_0).
// Pixel function: Pixel (ps_5_0).

struct Control
{
    float4 Position : SV_Position;
    float2 UV : TEXCOORD0;
    float4 Color : COLOR0;
};

struct Corner
{
    float3 Position : POSITION0;
    float2 UV : TEXCOORD0;
    float4 Color : COLOR0;
};

struct TriangleFactors
{
    float Edges[3] : SV_TessFactor;
    float Inside : SV_InsideTessFactor;
    float Fade : TEXCOORD3;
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

float Height = 0.25;

Texture2D Heights : register(t0);
SamplerState Linear : register(s0);

Control Vertex(Corner input)
{
    Control output;
    output.Position = float4(input.Position, 1.0);
    output.UV = input.UV;
    output.Color = input.Color;
    return output;
}

TriangleFactors PatchConstant(InputPatch<Control, 3> patch, uint primitive : SV_PrimitiveID)
{
    TriangleFactors factors;
    factors.Edges = (float[3])0;
    for (int i = 0; i < 3; i++)
    {
        factors.Edges[i] = Frame.Level;
    }
    factors.Inside = Frame.Inner;
    factors.Fade = ((float)(primitive)) * 0.5;
    return factors;
}

[domain("tri")]
[partitioning("fractional_odd")]
[outputtopology("triangle_cw")]
[outputcontrolpoints(3)]
[patchconstantfunc("PatchConstant")]
Control Hull(InputPatch<Control, 3> patch, uint index : SV_OutputControlPointID)
{
    return patch[index];
}

[domain("tri")]
Shaded Domain(TriangleFactors factors, float3 location : SV_DomainLocation, const OutputPatch<Control, 3> patch)
{
    Shaded output;
    float4 position = ((patch[0].Position * location.x) + (patch[1].Position * location.y)) + (patch[2].Position * location.z);
    output.UV = ((patch[0].UV * location.x) + (patch[1].UV * location.y)) + (patch[2].UV * location.z);
    position.y += Heights.SampleLevel(Linear, output.UV, 0.0).x * Height;
    output.Position = mul(position, Frame.ViewProjection);
    output.Color = ((patch[0].Color * location.x) + (patch[1].Color * location.y)) + (patch[2].Color * location.z);
    output.Fade = factors.Fade + (factors.Edges[1] * 0.125);
    return output;
}

float4 Pixel(Shaded input) : SV_Target0
{
    return input.Color * (1.0 - input.Fade);
}

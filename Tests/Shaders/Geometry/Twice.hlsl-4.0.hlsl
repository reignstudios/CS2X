// Twice: HLSL 4.0, written by CS2X from the class Demo.Twice.
// Vertex function: Vertex (vs_4_0).
// Geometry function: Geometry (gs_4_0).
// Pixel function: Pixel (ps_4_0).

struct Moved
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

struct Shaded
{
    float4 Position : SV_Position;
    float2 UV : TEXCOORD0;
    float4 Color : COLOR0;
    float Copy : TEXCOORD1;
};

struct Scene
{
    float4x4 ViewProjection;
    float2 Spread;
    float Size;
};

cbuffer Frame : register(b1)
{
    Scene Frame;
};

float4 Tint = float4(0.5, 0.5, 1.0, 1.0);

Texture2D Diffuse : register(t0);
SamplerState Linear : register(s0);

Moved Vertex(Corner input)
{
    Moved output;
    output.Position = mul(float4(input.Position, 1.0), Frame.ViewProjection);
    output.UV = input.UV;
    output.Color = input.Color;
    return output;
}

[maxvertexcount(6)]
void Geometry(triangle Moved input[3], inout TriangleStream<Shaded> output)
{
    for (int copy = 0; copy < 2; copy++)
    {
        for (int i = 0; i < 3; i++)
        {
            Shaded vertex;
            vertex.Position = input[i].Position + float4(Frame.Spread * ((float)(copy)), 0.0, 0.0);
            vertex.UV = input[i].UV;
            vertex.Color = (copy == 0) ? input[i].Color : (input[i].Color * Tint);
            vertex.Copy = (float)(copy);
            output.Append(vertex);
        }
        output.RestartStrip();
    }
}

float4 Pixel(Shaded input) : SV_Target0
{
    float4 color = Diffuse.Sample(Linear, input.UV) * input.Color;
    return lerp(color, Tint, input.Copy * 0.5);
}

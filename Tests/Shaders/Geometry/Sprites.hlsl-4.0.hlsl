// Sprites: HLSL 4.0, written by CS2X from the class Demo.Sprites.
// Vertex function: Vertex (vs_4_0).
// Geometry function: Geometry (gs_4_0).
// Pixel function: Pixel (ps_4_0).

struct Moved
{
    float4 Position : SV_Position;
    float2 UV : TEXCOORD0;
    float4 Color : COLOR0;
};

struct Corner_2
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

cbuffer Frame : register(b0)
{
    Scene Frame;
};

Moved Vertex(Corner_2 input)
{
    Moved output;
    output.Position = mul(float4(input.Position, 1.0), Frame.ViewProjection);
    output.UV = input.UV;
    output.Color = input.Color;
    return output;
}

Shaded Corner(Moved center, float2 corner, uint primitive)
{
    Shaded vertex;
    vertex.Position = center.Position + float4(corner * Frame.Size, 0.0, 0.0);
    vertex.UV = (corner * 0.5) + float2(0.5, 0.5);
    vertex.Color = center.Color;
    vertex.Copy = (float)(primitive % 4u);
    return vertex;
}

[maxvertexcount(4)]
void Geometry(point Moved input[1], inout TriangleStream<Shaded> output, uint primitive : SV_PrimitiveID)
{
    output.Append(Corner(input[0], float2(-1.0, -1.0), primitive));
    output.Append(Corner(input[0], float2(-1.0, 1.0), primitive));
    output.Append(Corner(input[0], float2(1.0, -1.0), primitive));
    output.Append(Corner(input[0], float2(1.0, 1.0), primitive));
}

float4 Pixel(Shaded input) : SV_Target0
{
    return (input.Color * (1.0 - (input.Copy * 0.125))) + float4(input.UV, 0.0, 0.0);
}

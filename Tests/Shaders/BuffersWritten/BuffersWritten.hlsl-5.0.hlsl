// BuffersWritten: HLSL 5.0, written by CS2X from the class Demo.BuffersWritten.
// Vertex function: Vertex (vs_5_0).
// Pixel function: Pixel (ps_5_0).

struct PixelInput
{
    float4 Position : SV_Position;
    float2 UV : TEXCOORD0;
};

struct VertexInput
{
    float3 Position : POSITION0;
};

struct Hit
{
    float3 Color;
    float Depth;
    int2 Place;
    uint Count;
};

float4x4 Transform;
float4 Tint = float4(1.0, 0.5, 0.25, 1.0);

StructuredBuffer<Hit> Before : register(t0);
RWStructuredBuffer<Hit> Hits : register(u1);
RWTexture2D<float4> Half : register(u2);
RWTexture2D<float> Depths : register(u3);
RWTexture2D<uint> Counts : register(u4);
RWTexture2D<int4> Places : register(u5);
RWTexture3D<float4> Volume : register(u6);
RWTexture2DArray<int> Layers : register(u7);

PixelInput Vertex(VertexInput input)
{
    PixelInput output;
    output.Position = mul(float4(input.Position, 1.0), Transform);
    output.UV = input.Position.xy;
    return output;
}

void Count(uint2 place)
{
    Counts[place] = Counts[place] + 1u;
}

float4 Pixel(PixelInput input) : SV_Target0
{
    int2 place = int2((int)(input.Position.x), (int)(input.Position.y));
    Hit hit = Before[place.x];
    hit.Color = hit.Color * Tint.xyz;
    hit.Depth = min(hit.Depth, Depths[place]);
    hit.Place = place;
    hit.Count = hit.Count + 1u;
    Hits[place.x] = hit;
    Hit old = Hits[0u];
    Depths[place] = hit.Depth;
    Half[place] = float4(old.Color, hit.Depth);
    Places[uint2(1u, 2u)] = int4(1, 2, 3, 4);
    Places[place] = int4(place.x, place.y, old.Place.x, old.Place.y);
    Volume[int3(place.x, place.y, 0)] = Tint * hit.Depth;
    Layers[int3(place.x, place.y, 1)] = Layers[int3(place.x, place.y, 0)] + 1;
    Count(uint2((uint)(place.x), (uint)(place.y)));
    return float4(hit.Color, hit.Depth);
}

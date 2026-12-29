#include <metal_stdlib>

using namespace metal;

struct PixelInput
{
    float4 Position;
    float2 UV;
};

struct Hit
{
    float3 Color;
    float Depth;
    int2 Place;
    uint Count;
};

struct Globals
{
    float4x4 Transform;
    float4 Tint;
};

static int4 cs2x_read_layer(texture2d_array<int, access::read_write> image, uint3 place)
{
    return image.read(place.xy, place.z);
}

static void cs2x_write_layer(texture2d_array<int, access::read_write> image, int4 value, uint3 place)
{
    image.write(value, place.xy, place.z);
}

static void Count(texture2d<uint, access::read_write> Counts, uint2 place)
{
    Counts.write(uint4(Counts.read(place).x + 1u, 0u, 0u, 1u), place);
}

static float4 Pixel(constant Globals& globals, const device Hit* Before, device Hit* Hits, texture2d<float, access::write> Half, texture2d<float, access::read_write> Depths, texture2d<uint, access::read_write> Counts, texture2d<int, access::write> Places, texture3d<float, access::write> Volume, texture2d_array<int, access::read_write> Layers, PixelInput input)
{
    int2 place = int2(int(input.Position.x), int(input.Position.y));
    Hit hit = Before[place.x];
    hit.Color = hit.Color * globals.Tint.xyz;
    hit.Depth = min(hit.Depth, Depths.read(uint2(place)).x);
    hit.Place = place;
    hit.Count = hit.Count + 1u;
    Hits[place.x] = hit;
    Hit old = Hits[0u];
    Depths.write(float4(hit.Depth, 0.0f, 0.0f, 1.0f), uint2(place));
    Half.write(float4(old.Color, hit.Depth), uint2(place));
    Places.write(int4(1, 2, 3, 4), uint2(1u, 2u));
    Places.write(int4(place.x, place.y, old.Place.x, old.Place.y), uint2(place));
    Volume.write(globals.Tint * hit.Depth, uint3(int3(place.x, place.y, 0)));
    cs2x_write_layer(Layers, int4(cs2x_read_layer(Layers, uint3(int3(place.x, place.y, 0))).x + 1, 0, 0, 1), uint3(int3(place.x, place.y, 1)));
    Count(Counts, uint2(uint(place.x), uint(place.y)));
    return float4(hit.Color, hit.Depth);
}

struct fragment_in
{
    float4 Position [[position]];
    float2 UV [[user(TEXCOORD0)]];
};

struct fragment_out
{
    float4 Target [[color(0)]];
};

fragment fragment_out fragment_main(fragment_in input [[stage_in]], constant Globals& globals [[buffer(0)]], const device Hit* Before [[buffer(1)]], device Hit* Hits [[buffer(2)]], texture2d<float, access::write> Half [[texture(0)]], texture2d<float, access::read_write> Depths [[texture(1)]], texture2d<uint, access::read_write> Counts [[texture(2)]], texture2d<int, access::write> Places [[texture(3)]], texture3d<float, access::write> Volume [[texture(4)]], texture2d_array<int, access::read_write> Layers [[texture(5)]])
{
    PixelInput stage_input;
    stage_input.Position = input.Position;
    stage_input.UV = input.UV;
    fragment_out output;
    output.Target = Pixel(globals, Before, Hits, Half, Depths, Counts, Places, Volume, Layers, stage_input);
    return output;
}

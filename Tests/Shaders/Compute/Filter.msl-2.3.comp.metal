#include <metal_stdlib>

using namespace metal;

struct Globals
{
    float2 TexelSize;
    float4 Tint;
};

static float4 cs2x_Load(texture2d<float> t, int3 x1)
{
    return t.read(uint2(x1.xy), uint(x1.z));
}

constant float3 Weights = float3(0.299f, 0.587f, 0.114f);

static void Main(constant Globals& globals, texture2d<float> Source, sampler Linear, texture2d<float, access::write> Target, texture2d<float, access::write> Small, texture2d<float, access::read_write> Luma, texture2d<uint, access::read_write> Hits, uint3 thread_)
{
    uint2 place = thread_.xy;
    float2 uv = (float2(place) + float2(0.5f)) * globals.TexelSize;
    float4 smooth = Source.sample(Linear, uv, level(0.0f));
    float4 exact = cs2x_Load(Source, int3(int(place.x), int(place.y), 0));
    float4 color = mix(exact, smooth, float4(0.5f)) * globals.Tint;
    Target.write(color, place);
    Small.write(saturate(color), place);
    Luma.write(float4((Luma.read(place).x * 0.5f) + dot(color.xyz, Weights), 0.0f, 0.0f, 1.0f), place);
    Hits.write(uint4(Hits.read(place).x + 1u, 0u, 0u, 1u), place);
}

kernel void compute_main(uint3 thread_ [[thread_position_in_grid]], constant Globals& globals [[buffer(0)]], texture2d<float> Source [[texture(0)]], sampler Linear [[sampler(0)]], texture2d<float, access::write> Target [[texture(1)]], texture2d<float, access::write> Small [[texture(2)]], texture2d<float, access::read_write> Luma [[texture(3)]], texture2d<uint, access::read_write> Hits [[texture(4)]])
{
    Main(globals, Source, Linear, Target, Small, Luma, Hits, thread_);
}

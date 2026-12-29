// Filter: HLSL 5.0, written by CS2X from the class Demo.Filter.
// Compute function: Main (cs_5_0).

float2 TexelSize;
float4 Tint = float4(1.0, 0.5, 0.25, 1.0);

Texture2D Source : register(t0);
SamplerState Linear : register(s0);

RWTexture2D<float4> Target : register(u0);
RWTexture2D<unorm float4> Small : register(u1);
RWTexture2D<float> Luma : register(u2);
RWTexture2D<uint> Hits : register(u3);

static const float3 Weights = float3(0.299, 0.587, 0.114);

[numthreads(8, 8, 1)]
void Main(uint3 thread : SV_DispatchThreadID)
{
    uint2 place = thread.xy;
    float2 uv = (((float2)(place)) + ((float2)(0.5))) * TexelSize;
    float4 smooth = Source.SampleLevel(Linear, uv, 0.0);
    float4 exact = Source.Load(int3((int)(place.x), (int)(place.y), 0));
    float4 color = lerp(exact, smooth, 0.5) * Tint;
    Target[place] = color;
    Small[place] = saturate(color);
    Luma[place] = (Luma[place] * 0.5) + dot(color.xyz, Weights);
    Hits[place] = Hits[place] + 1u;
}

#include <metal_stdlib>

using namespace metal;

struct Corner
{
    float3 Position;
    float2 UV;
    float4 Color;
};

struct Shaded
{
    float4 Position;
    float2 UV;
    float4 Color;
    float Fade;
};

struct Scene
{
    float4x4 ViewProjection;
    float Level;
    float Inner;
};

struct Globals
{
    float4 Tint;
};

static Shaded Domain(constant Globals& globals, constant Scene& Frame, thread Corner (&patch)[4], float2 location)
{
    Shaded output;
    float3 low = mix(patch[0].Position, patch[1].Position, float3(location.x));
    float3 high = mix(patch[3].Position, patch[2].Position, float3(location.x));
    output.Position = float4(mix(low, high, float3(location.y)), 1.0f) * Frame.ViewProjection;
    output.UV = location;
    output.Color = mix(patch[0].Color, patch[2].Color, float4(location.x)) * globals.Tint;
    output.Fade = 0.0f;
    return output;
}

struct domain_point
{
    float3 Position [[attribute(0)]];
    float2 UV [[attribute(1)]];
    float4 Color [[attribute(2)]];
};

struct domain_in
{
    patch_control_point<domain_point> points;
};

struct vertex_out
{
    float4 Position [[position]];
    float2 UV [[user(TEXCOORD0)]];
    float4 Color [[user(COLOR0)]];
    float Fade [[user(TEXCOORD1)]];
};

[[patch(quad, 4)]]
vertex vertex_out domain_main(domain_in input [[stage_in]], float2 location [[position_in_patch]], constant Globals& globals [[buffer(0)]], constant Scene& Frame [[buffer(1)]])
{
    Corner stage_patch[4];
    stage_patch[0].Position = input.points[0].Position;
    stage_patch[0].UV = input.points[0].UV;
    stage_patch[0].Color = input.points[0].Color;
    stage_patch[1].Position = input.points[1].Position;
    stage_patch[1].UV = input.points[1].UV;
    stage_patch[1].Color = input.points[1].Color;
    stage_patch[2].Position = input.points[2].Position;
    stage_patch[2].UV = input.points[2].UV;
    stage_patch[2].Color = input.points[2].Color;
    stage_patch[3].Position = input.points[3].Position;
    stage_patch[3].UV = input.points[3].UV;
    stage_patch[3].Color = input.points[3].Color;
    Shaded stage_output = Domain(globals, Frame, stage_patch, location);
    vertex_out output;
    output.Position = stage_output.Position;
    output.UV = stage_output.UV;
    output.Color = stage_output.Color;
    output.Fade = stage_output.Fade;
    return output;
}

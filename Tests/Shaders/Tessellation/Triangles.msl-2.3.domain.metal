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
    float Height;
};

static Shaded Domain(constant Globals& globals, constant Scene& Frame, texture2d<float> Heights, sampler Linear, float3 location, thread Corner (&patch)[3], uint primitive)
{
    Shaded output;
    float3 position = ((patch[0].Position * location.x) + (patch[1].Position * location.y)) + (patch[2].Position * location.z);
    output.UV = ((patch[0].UV * location.x) + (patch[1].UV * location.y)) + (patch[2].UV * location.z);
    position.y += Heights.sample(Linear, output.UV, level(0.0f)).x * globals.Height;
    output.Position = float4(position, 1.0f) * Frame.ViewProjection;
    output.Color = ((patch[0].Color * location.x) + (patch[1].Color * location.y)) + (patch[2].Color * location.z);
    output.Fade = float(primitive) * 0.5f;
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

[[patch(triangle, 3)]]
vertex vertex_out domain_main(domain_in input [[stage_in]], float3 location [[position_in_patch]], uint primitive [[patch_id]], constant Globals& globals [[buffer(0)]], constant Scene& Frame [[buffer(1)]], texture2d<float> Heights [[texture(0)]], sampler Linear [[sampler(0)]])
{
    Corner stage_patch[3];
    stage_patch[0].Position = input.points[0].Position;
    stage_patch[0].UV = input.points[0].UV;
    stage_patch[0].Color = input.points[0].Color;
    stage_patch[1].Position = input.points[1].Position;
    stage_patch[1].UV = input.points[1].UV;
    stage_patch[1].Color = input.points[1].Color;
    stage_patch[2].Position = input.points[2].Position;
    stage_patch[2].UV = input.points[2].UV;
    stage_patch[2].Color = input.points[2].Color;
    Shaded stage_output = Domain(globals, Frame, Heights, Linear, location, stage_patch, primitive);
    vertex_out output;
    output.Position = stage_output.Position;
    output.UV = stage_output.UV;
    output.Color = stage_output.Color;
    output.Fade = stage_output.Fade;
    return output;
}

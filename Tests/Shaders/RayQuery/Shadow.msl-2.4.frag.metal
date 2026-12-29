#include <metal_stdlib>

using namespace metal;

constant int CommittedStatus_Nothing = 0;

struct Seen
{
    float4 Position;
    float3 World;
};

struct Shaded
{
    float4 Color;
};

struct RayDesc
{
    float3 Origin;
    float TMin;
    float3 Direction;
    float TMax;
};

struct Globals
{
    float4x4 Transform;
    float3 Light;
};

static void cs2x_TraceRayInline(thread raytracing::intersection_query<raytracing::instancing, raytracing::triangle_data>& t, raytracing::instance_acceleration_structure x1, int x2, uint x3, RayDesc x4)
{
    raytracing::intersection_params p;
    p.force_opacity((x2 & 1) != 0 ? raytracing::forced_opacity::opaque : (x2 & 2) != 0 ? raytracing::forced_opacity::non_opaque : raytracing::forced_opacity::none);
    p.accept_any_intersection((x2 & 4) != 0);
    p.set_triangle_cull_mode((x2 & 16) != 0 ? raytracing::triangle_cull_mode::back : (x2 & 32) != 0 ? raytracing::triangle_cull_mode::front : raytracing::triangle_cull_mode::none);
    p.set_opacity_cull_mode((x2 & 64) != 0 ? raytracing::opacity_cull_mode::opaque : (x2 & 128) != 0 ? raytracing::opacity_cull_mode::non_opaque : raytracing::opacity_cull_mode::none);
    t.reset(raytracing::ray(x4.Origin, x4.Direction, x4.TMin, x4.TMax), x1, x3, p);
}

static float Reaches(raytracing::instance_acceleration_structure Scene, float3 from, float3 to)
{
    RayDesc ray_ = RayDesc{};
    ray_.Origin = from;
    ray_.TMin = 0.001f;
    ray_.Direction = to - from;
    ray_.TMax = 1.0f;
    raytracing::intersection_query<raytracing::instancing, raytracing::triangle_data> query;
    cs2x_TraceRayInline(query, Scene, 5, 255u, ray_);
    query.next();
    return ((query.get_committed_intersection_type() == raytracing::intersection_type::triangle ? 1 : query.get_committed_intersection_type() == raytracing::intersection_type::bounding_box ? 2 : 0) == CommittedStatus_Nothing) ? 1.0f : 0.25f;
}

static Shaded Ps(constant Globals& globals, raytracing::instance_acceleration_structure Scene, Seen input)
{
    Shaded output = Shaded{};
    float light = Reaches(Scene, input.World, globals.Light);
    output.Color = float4(light, light, light, 1.0f);
    return output;
}

struct fragment_in
{
    float4 Position [[position]];
    float3 World [[user(TEXCOORD0)]];
};

struct fragment_out
{
    float4 Color [[color(0)]];
};

fragment fragment_out fragment_main(fragment_in input [[stage_in]], constant Globals& globals [[buffer(0)]], raytracing::instance_acceleration_structure Scene [[buffer(1)]])
{
    Seen stage_input;
    stage_input.Position = input.Position;
    stage_input.World = input.World;
    Shaded stage_output = Ps(globals, Scene, stage_input);
    fragment_out output;
    output.Color = stage_output.Color;
    return output;
}

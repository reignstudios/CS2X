#include <metal_stdlib>

using namespace metal;

constant int RayFlags_ForceOpaque = 1;
constant int CommittedStatus_Nothing = 0;
constant int CommittedStatus_TriangleHit = 1;

struct RayDesc
{
    float3 Origin;
    float TMin;
    float3 Direction;
    float TMax;
};

struct Depths
{
    float Near;
    float Far;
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

static float Through(raytracing::instance_acceleration_structure Glass, float3 origin, float3 direction)
{
    RayDesc ray_ = RayDesc{};
    ray_.Origin = origin;
    ray_.TMin = 0.0f;
    ray_.Direction = direction;
    ray_.TMax = 100.0f;
    raytracing::intersection_query<raytracing::instancing, raytracing::triangle_data> glass;
    cs2x_TraceRayInline(glass, Glass, RayFlags_ForceOpaque, 255u, ray_);
    glass.next();
    return ((glass.get_committed_intersection_type() == raytracing::intersection_type::triangle ? 1 : glass.get_committed_intersection_type() == raytracing::intersection_type::bounding_box ? 2 : 0) == CommittedStatus_Nothing) ? 100.0f : glass.get_committed_distance();
}

static void Cs(raytracing::instance_acceleration_structure Walls, raytracing::instance_acceleration_structure Glass, device Depths* Hits, uint3 thread_)
{
    RayDesc ray_ = RayDesc{};
    ray_.Origin = float3(float(thread_.x), 0.0f, 0.0f);
    ray_.TMin = 0.0f;
    ray_.Direction = float3(0.0f, 0.0f, 1.0f);
    ray_.TMax = 100.0f;
    raytracing::intersection_query<raytracing::instancing, raytracing::triangle_data> first;
    raytracing::intersection_query<raytracing::instancing, raytracing::triangle_data> second;
    cs2x_TraceRayInline(first, Walls, RayFlags_ForceOpaque, 255u, ray_);
    cs2x_TraceRayInline(second, Glass, 17, 15u, ray_);
    first.next();
    second.next();
    Depths depths = Depths{};
    depths.Near = ((first.get_committed_intersection_type() == raytracing::intersection_type::triangle ? 1 : first.get_committed_intersection_type() == raytracing::intersection_type::bounding_box ? 2 : 0) == CommittedStatus_Nothing) ? Through(Glass, ray_.Origin, ray_.Direction) : first.get_committed_distance();
    depths.Far = ((second.get_committed_intersection_type() == raytracing::intersection_type::triangle ? 1 : second.get_committed_intersection_type() == raytracing::intersection_type::bounding_box ? 2 : 0) == CommittedStatus_TriangleHit) ? second.get_committed_distance() : 0.0f;
    Hits[thread_.x] = depths;
}

kernel void compute_main(uint3 thread_ [[thread_position_in_grid]], raytracing::instance_acceleration_structure Walls [[buffer(0)]], raytracing::instance_acceleration_structure Glass [[buffer(5)]], device Depths* Hits [[buffer(1)]])
{
    Cs(Walls, Glass, Hits, thread_);
}

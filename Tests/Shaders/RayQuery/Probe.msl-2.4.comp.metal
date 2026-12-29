#include <metal_stdlib>

using namespace metal;

constant int RayFlags_CullBackFacingTriangles = 16;
constant int CandidateType_NonOpaqueTriangle = 0;
constant int CommittedStatus_Nothing = 0;
constant int CommittedStatus_TriangleHit = 1;

struct Asked
{
    float3 Origin;
    float Near;
    float3 Direction;
    float Far;
};

struct RayDesc
{
    float3 Origin;
    float TMin;
    float3 Direction;
    float TMax;
};

struct Found
{
    float Distance;
    uint Instance;
    uint Id;
    uint Primitive;
    uint Geometry;
    uint Kind;
    float2 Weights;
    float3 Origin;
    float3 Direction;
    float3 Moved;
    float3 Back;
};

struct Globals
{
    float Radius;
    uint Mask;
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

static float Ball(constant Globals& globals, float3 origin, float3 direction)
{
    float a = dot(direction, direction);
    float b = dot(origin, direction);
    float c = dot(origin, origin) - (globals.Radius * globals.Radius);
    float inside = (b * b) - (a * c);
    if (inside < 0.0f)
    {
        return -1.0f;
    }
    return ((-b) - sqrt(inside)) / a;
}

static void Cs(constant Globals& globals, raytracing::instance_acceleration_structure Scene, const device Asked* Rays, device Found* Hits, uint3 thread_)
{
    Asked asked = Rays[thread_.x];
    RayDesc ray_ = RayDesc{};
    ray_.Origin = asked.Origin;
    ray_.TMin = asked.Near;
    ray_.Direction = asked.Direction;
    ray_.TMax = asked.Far;
    raytracing::intersection_query<raytracing::instancing, raytracing::triangle_data> query;
    cs2x_TraceRayInline(query, Scene, RayFlags_CullBackFacingTriangles, globals.Mask, ray_);
    uint steps = 0u;
    while (query.next())
    {
        steps++;
        if (steps > 64u)
        {
            query.abort();
        }
        else if ((query.get_candidate_intersection_type() == raytracing::intersection_type::triangle ? 0 : 1) == CandidateType_NonOpaqueTriangle)
        {
            float2 weights = query.get_candidate_triangle_barycentric_coord();
            if ((((weights.x + weights.y) < 0.5f) && query.is_candidate_triangle_front_facing()) && (query.get_candidate_triangle_distance() > query.get_ray_min_distance()))
            {
                query.commit_triangle_intersection();
            }
        }
        else
        {
            float at = Ball(globals, query.get_candidate_ray_origin(), query.get_candidate_ray_direction());
            bool counts = query.is_candidate_non_opaque_bounding_box() || (query.get_candidate_user_instance_id() != 7u);
            if (((at >= query.get_ray_min_distance()) && counts) && (((query.get_candidate_instance_id() + query.get_candidate_geometry_id()) + query.get_candidate_primitive_id()) < 1000u))
            {
                query.commit_bounding_box_intersection(at);
            }
        }
    }
    Found found = Found{};
    found.Kind = uint(query.get_committed_intersection_type() == raytracing::intersection_type::triangle ? 1 : query.get_committed_intersection_type() == raytracing::intersection_type::bounding_box ? 2 : 0);
    found.Origin = query.get_world_space_ray_origin();
    found.Direction = query.get_world_space_ray_direction();
    if ((query.get_committed_intersection_type() == raytracing::intersection_type::triangle ? 1 : query.get_committed_intersection_type() == raytracing::intersection_type::bounding_box ? 2 : 0) != CommittedStatus_Nothing)
    {
        found.Distance = query.get_committed_distance();
        found.Instance = query.get_committed_instance_id();
        found.Id = query.get_committed_user_instance_id();
        found.Primitive = query.get_committed_primitive_id();
        found.Geometry = query.get_committed_geometry_id();
        float3 place = query.get_committed_ray_origin() + (query.get_committed_ray_direction() * found.Distance);
        found.Moved = query.get_committed_object_to_world_transform() * float4(place, 1.0f);
        found.Back = query.get_committed_world_to_object_transform() * float4(found.Moved, 1.0f);
        float4x3 there = query.get_candidate_object_to_world_transform();
        float4x3 back = query.get_candidate_world_to_object_transform();
        found.Back = found.Back + ((there[0][0] - there[0][0]) * back[0][0]);
    }
    if ((query.get_committed_intersection_type() == raytracing::intersection_type::triangle ? 1 : query.get_committed_intersection_type() == raytracing::intersection_type::bounding_box ? 2 : 0) == CommittedStatus_TriangleHit)
    {
        found.Weights = query.get_committed_triangle_barycentric_coord();
        if (!query.is_committed_triangle_front_facing())
        {
            found.Kind = found.Kind + 16u;
        }
    }
    Hits[thread_.x] = found;
}

kernel void compute_main(uint3 thread_ [[thread_position_in_grid]], constant Globals& globals [[buffer(0)]], raytracing::instance_acceleration_structure Scene [[buffer(3)]], const device Asked* Rays [[buffer(1)]], device Found* Hits [[buffer(2)]])
{
    Cs(globals, Scene, Rays, Hits, thread_);
}

#include <metal_stdlib>

using namespace metal;

struct Meshlets
{
    float4 Tint;
    uint First[4];
    uint Count;
};

static void Amplify(uint index, uint3 group, object_data Meshlets& meshlets, mesh_grid_properties cs2x_grid)
{
    meshlets.First[int(index)] = (group.x * 4u) + index;
    if (index == 0u)
    {
        meshlets.Tint = float4(1.0f, 0.5f, 0.25f, 1.0f);
        meshlets.Count = 1u;
    }
    cs2x_grid.set_threadgroups_per_grid(uint3(1u, 1u, 1u));
}

[[object, max_total_threads_per_threadgroup(4)]]
void object_main(uint index [[thread_index_in_threadgroup]], uint3 group [[threadgroup_position_in_grid]], object_data Meshlets& meshlets [[payload]], mesh_grid_properties cs2x_grid)
{
    Amplify(index, group, meshlets, cs2x_grid);
}

#include <metal_stdlib>

using namespace metal;

struct mesh_vertex
{
    float4 Position [[position]];
    float4 Color [[user(COLOR0)]];
};

using cs2x_mesh_type = metal::mesh<mesh_vertex, void, 2, 1, metal::topology::line>;

struct MeshVertex
{
    float4 Position;
    float4 Color;
};

static void cs2x_set_vertex(cs2x_mesh_type cs2x_mesh, int index, MeshVertex value)
{
    mesh_vertex written;
    written.Position = value.Position;
    written.Color = value.Color;
    cs2x_mesh.set_vertex(uint(index), written);
}

static void cs2x_set_line(cs2x_mesh_type cs2x_mesh, int index, uint2 value)
{
    cs2x_mesh.set_index((uint(index) * 2u) + 0u, value.x);
    cs2x_mesh.set_index((uint(index) * 2u) + 1u, value.y);
}

static void Mesh(cs2x_mesh_type cs2x_mesh)
{
    cs2x_mesh.set_primitive_count(1u);
    MeshVertex vertex_;
    vertex_.Position = float4(-1.0f, 0.0f, 0.5f, 1.0f);
    vertex_.Color = float4(1.0f, 1.0f, 1.0f, 1.0f);
    cs2x_set_vertex(cs2x_mesh, 0, vertex_);
    vertex_.Position = float4(1.0f, 0.0f, 0.5f, 1.0f);
    cs2x_set_vertex(cs2x_mesh, 1, vertex_);
    cs2x_set_line(cs2x_mesh, 0, uint2(0u, 1u));
}

[[mesh, max_total_threads_per_threadgroup(1)]]
void mesh_main(cs2x_mesh_type cs2x_mesh)
{
    Mesh(cs2x_mesh);
}

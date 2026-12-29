#include <metal_stdlib>

using namespace metal;

struct mesh_vertex
{
    float4 Position [[position]];
    float4 Color [[user(COLOR0)]];
};

struct mesh_primitive
{
    float Fade [[user(TEXCOORD3)]];
    uint Id [[user(TEXCOORD4)]];
};

using cs2x_mesh_type = metal::mesh<mesh_vertex, mesh_primitive, 64, 126, metal::topology::triangle>;

struct Meshlets
{
    float4 Tint;
    uint First[4];
    uint Count;
};

struct MeshVertex
{
    float4 Position;
    float4 Color;
};

struct Flat
{
    float Fade;
    uint Id;
};

struct Scene
{
    float4 Shift;
    float Level;
};

struct Globals
{
    float Scale;
};

static void cs2x_set_vertex(cs2x_mesh_type cs2x_mesh, int index, MeshVertex value)
{
    mesh_vertex written;
    written.Position = value.Position;
    written.Color = value.Color;
    cs2x_mesh.set_vertex(uint(index), written);
}

static void cs2x_set_triangle(cs2x_mesh_type cs2x_mesh, int index, uint3 value)
{
    cs2x_mesh.set_index((uint(index) * 3u) + 0u, value.x);
    cs2x_mesh.set_index((uint(index) * 3u) + 1u, value.y);
    cs2x_mesh.set_index((uint(index) * 3u) + 2u, value.z);
}

static void cs2x_set_primitive(cs2x_mesh_type cs2x_mesh, int index, Flat value)
{
    mesh_primitive written;
    written.Fade = value.Fade;
    written.Id = value.Id;
    cs2x_mesh.set_primitive(uint(index), written);
}

static void Mesh(constant Globals& globals, constant Scene& Frame, uint index, uint3 thread_, const object_data Meshlets& meshlets, cs2x_mesh_type cs2x_mesh)
{
    cs2x_mesh.set_primitive_count(1u);
    if (index < 3u)
    {
        MeshVertex vertex_;
        vertex_.Position = float4((index == 1u) ? 3.0f : (-1.0f), (index == 2u) ? 3.0f : (-1.0f), 0.5f, 1.0f) + Frame.Shift;
        vertex_.Color = meshlets.Tint * globals.Scale;
        cs2x_set_vertex(cs2x_mesh, int(index), vertex_);
    }
    if (index == 0u)
    {
        cs2x_set_triangle(cs2x_mesh, 0, uint3(0u, 1u, 2u));
        Flat flat;
        flat.Fade = Frame.Level;
        flat.Id = meshlets.First[3] + thread_.x;
        cs2x_set_primitive(cs2x_mesh, 0, flat);
    }
}

[[mesh, max_total_threads_per_threadgroup(4)]]
void mesh_main(cs2x_mesh_type cs2x_mesh, uint index_2 [[thread_index_in_threadgroup]], uint3 thread_ [[thread_position_in_threadgroup]], const object_data Meshlets& meshlets_2 [[payload]], constant Globals& globals [[buffer(0)]], constant Scene& Frame [[buffer(1)]])
{
    Mesh(globals, Frame, index_2, thread_, meshlets_2, cs2x_mesh);
}

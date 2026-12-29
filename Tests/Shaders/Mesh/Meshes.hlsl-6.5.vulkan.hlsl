// Meshes: HLSL 6.5, written by CS2X from the class Demo.Meshes.
// Amplification function: Amplify (as_6_5).
// Mesh function: Mesh (ms_6_5).
// Pixel function: Pixel (ps_6_5).

struct Meshlets
{
    float4 Tint;
    uint First[4];
    uint Count;
};

struct MeshVertex
{
    float4 Position : SV_Position;
    float4 Color : COLOR0;
};

struct Flat
{
    float Fade : TEXCOORD3;
    uint Id : TEXCOORD4;
};

struct Seen
{
    float4 Position : SV_Position;
    float4 Color : COLOR0;
    [[vk::ext_decorate(5271)]] float Fade : TEXCOORD3;
    [[vk::ext_decorate(5271)]] uint Id : TEXCOORD4;
};

struct Scene
{
    float4 Shift;
    float Level;
};

cbuffer Frame : register(b1)
{
    Scene Frame;
};

float Scale;

groupshared Meshlets meshlets;

[numthreads(4, 1, 1)]
void Amplify(uint index : SV_GroupIndex, uint3 group : SV_GroupID)
{
    meshlets.First[(int)(index)] = (group.x * 4u) + index;
    if (index == 0u)
    {
        meshlets.Tint = float4(1.0, 0.5, 0.25, 1.0);
        meshlets.Count = 1u;
    }
    DispatchMesh(1u, 1u, 1u, meshlets);
}

[numthreads(4, 1, 1)]
[outputtopology("triangle")]
void Mesh(uint index : SV_GroupIndex, uint3 thread : SV_GroupThreadID, in payload Meshlets meshlets_2, out vertices MeshVertex vertices[64], out indices uint3 triangles[126], out primitives Flat primitives[126])
{
    SetMeshOutputCounts(3u, 1u);
    if (index < 3u)
    {
        MeshVertex vertex;
        vertex.Position = float4((index == 1u) ? 3.0 : (-1.0), (index == 2u) ? 3.0 : (-1.0), 0.5, 1.0) + Frame.Shift;
        vertex.Color = meshlets_2.Tint * Scale;
        vertices[(int)(index)] = vertex;
    }
    if (index == 0u)
    {
        triangles[0] = uint3(0u, 1u, 2u);
        Flat flat;
        flat.Fade = Frame.Level;
        flat.Id = meshlets_2.First[3] + thread.x;
        primitives[0] = flat;
    }
}

[[vk::ext_extension("SPV_EXT_mesh_shader")]]
[[vk::ext_capability(5283)]]
float4 Pixel(Seen input) : SV_Target0
{
    return (input.Color * input.Fade) + float4((float)(input.Id), 0.0, 0.0, 0.0);
}

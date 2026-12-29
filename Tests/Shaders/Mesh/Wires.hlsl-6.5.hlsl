// Wires: HLSL 6.5, written by CS2X from the class Demo.Wires.
// Mesh function: Mesh (ms_6_5).
// Pixel function: Pixel (ps_6_5).

struct MeshVertex
{
    float4 Position : SV_Position;
    float4 Color : COLOR0;
};

[numthreads(1, 1, 1)]
[outputtopology("line")]
void Mesh(out vertices MeshVertex vertices[2], out indices uint2 lines[1])
{
    SetMeshOutputCounts(2u, 1u);
    MeshVertex vertex;
    vertex.Position = float4(-1.0, 0.0, 0.5, 1.0);
    vertex.Color = float4(1.0, 1.0, 1.0, 1.0);
    vertices[0] = vertex;
    vertex.Position = float4(1.0, 0.0, 0.5, 1.0);
    vertices[1] = vertex;
    lines[0] = uint2(0u, 1u);
}

float4 Pixel(MeshVertex input) : SV_Target0
{
    return input.Color;
}

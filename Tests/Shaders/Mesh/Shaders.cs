using CS2X;

namespace Demo
{
    /// <summary>What the amplification function hands the mesh function.</summary>
    public struct Meshlets
    {
        public Float4 Tint;
        [ArrayLength(4)] public uint[] First;
        public uint Count;
    }

    [VertexOutPixelIn]
    public struct MeshVertex
    {
        [Position] public Float4 Position;
        [Color] public Float4 Color;
    }

    /// <summary>What a mesh function writes once for a whole primitive.</summary>
    [PerPrimitive]
    public struct Flat
    {
        [TexCoord(3)] public float Fade;
        [TexCoord(4)] public uint Id;
    }

    /// <summary>What the pixel function reads: the values of a vertex, and those of the primitive by their semantics.</summary>
    [VertexOutPixelIn]
    public struct Seen
    {
        [Position] public Float4 Position;
        [Color] public Float4 Color;
        [TexCoord(3)] public float Fade;
        [TexCoord(4)] public uint Id;
    }

    [ConstantBuffer]
    public struct Scene
    {
        public Float4 Shift;
        public float Level;
    }

    /// <summary>
    /// An amplification function, a mesh function and a pixel function. The amplification
    /// function fills what it hands on with the threads of its group and says how many groups of
    /// the mesh function run; the mesh function writes one triangle, each thread one vertex, and
    /// one value for the whole triangle.
    /// </summary>
    [ShaderEmit]
    public class Meshes : Shader
    {
        public Scene Frame;
        public float Scale = 0.5f;

        [Amplification(4, 1, 1)]
        public virtual void Amplify([GroupIndex] uint index, [GroupId] UInt3 group, ref Meshlets meshlets)
        {
            meshlets.First[(int)index] = (group.X * 4u) + index;
            if (index == 0u)
            {
                meshlets.Tint = new Float4(1f, 0.5f, 0.25f, 1f);
                meshlets.Count = 1u;
            }
            DispatchMesh(1u, 1u, 1u);
        }

        [Mesh(4, 1, 1)]
        public void Mesh([GroupIndex] uint index, [GroupThreadId] UInt3 thread, in Meshlets meshlets,
            [ArrayLength(64)] MeshVertex[] vertices, [ArrayLength(126)] UInt3[] triangles, [ArrayLength(126)] Flat[] primitives)
        {
            SetMeshOutputCounts(3u, 1u);
            if (index < 3u)
            {
                MeshVertex vertex;
                vertex.Position = new Float4(index == 1u ? 3f : -1f, index == 2u ? 3f : -1f, 0.5f, 1f) + Frame.Shift;
                vertex.Color = meshlets.Tint * Scale;
                vertices[(int)index] = vertex;
            }
            if (index == 0u)
            {
                triangles[0] = new UInt3(0u, 1u, 2u);
                Flat flat;
                flat.Fade = Frame.Level;
                flat.Id = meshlets.First[3] + thread.X;
                primitives[0] = flat;
            }
        }

        [Pixel]
        public Float4 Pixel(Seen input)
        {
            return (input.Color * input.Fade) + new Float4((float)input.Id, 0f, 0f, 0f);
        }
    }

    /// <summary>An override is the amplification function of what it overrides, with the threads and the parameters that one says.</summary>
    [ShaderEmit]
    public class Wider : Meshes
    {
        public override void Amplify(uint index, UInt3 group, ref Meshlets meshlets)
        {
            meshlets.First[(int)index] = index;
            meshlets.Tint = new Float4(0.25f, 0.5f, 1f, 1f);
            meshlets.Count = 2u;
            DispatchMesh(2u, 1u, 1u);
        }
    }

    /// <summary>A mesh function alone, which writes lines: its primitives are an array of UInt2.</summary>
    [ShaderEmit]
    public class Wires : Shader
    {
        [Mesh(1, 1, 1)]
        public void Mesh([ArrayLength(2)] MeshVertex[] vertices, [ArrayLength(1)] UInt2[] lines)
        {
            SetMeshOutputCounts(2u, 1u);
            MeshVertex vertex;
            vertex.Position = new Float4(-1f, 0f, 0.5f, 1f);
            vertex.Color = new Float4(1f, 1f, 1f, 1f);
            vertices[0] = vertex;
            vertex.Position = new Float4(1f, 0f, 0.5f, 1f);
            vertices[1] = vertex;
            lines[0] = new UInt2(0u, 1u);
        }

        [Pixel]
        public Float4 Pixel(MeshVertex input)
        {
            return input.Color;
        }
    }

    /// <summary>
    /// A mesh function with a group of threads in two directions that is told all four numbers
    /// of a thread, reads a buffer of elements in a function it calls, and counts with an
    /// unsigned number where it writes.
    /// </summary>
    [ShaderEmit]
    public class Grid : Shader
    {
        public StructuredBuffer<Float4> Corners;
        public float Size = 0.25f;

        private Float4 Corner(uint index)
        {
            return Corners[index] * Size;
        }

        [Mesh(2, 2, 1)]
        public void Mesh([DispatchThreadId] UInt3 id, [GroupId] UInt3 group, [GroupThreadId] UInt3 thread, [GroupIndex] uint index,
            [ArrayLength(4)] MeshVertex[] vertices, [ArrayLength(2)] UInt3[] triangles)
        {
            SetMeshOutputCounts(4u, 2u);
            MeshVertex vertex;
            vertex.Position = Corner(index) + new Float4((float)group.X, (float)group.Y, 0f, 0f);
            vertex.Color = new Float4((float)id.X, (float)id.Y, (float)thread.X, 1f);
            vertices[index] = vertex;
            for (uint i = 0u; i < 2u; i++)
            {
                if (index == i)
                {
                    triangles[i] = new UInt3(i, i + 1u, i + 2u);
                }
            }
        }

        [Pixel]
        public Float4 Pixel(MeshVertex input)
        {
            return input.Color;
        }
    }
}

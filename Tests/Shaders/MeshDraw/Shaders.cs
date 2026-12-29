using CS2X;

namespace Demo
{
    /// <summary>What the amplification function hands the mesh function.</summary>
    public struct Handed
    {
        public Float4 Tint;
        public float Level;
        public uint Base;
    }

    /// <summary>A vertex of the mesh.</summary>
    [VertexOutPixelIn]
    public struct Corner
    {
        [Position] public Float4 Position;
        [Color] public Float4 Color;
    }

    /// <summary>What the mesh function writes once for a primitive.</summary>
    [PerPrimitive]
    public struct Flat
    {
        [TexCoord(1)] public float Level;
        [TexCoord(2)] public uint Id;
    }

    /// <summary>What the pixel function reads: the values of a vertex, and those of the primitive.</summary>
    [VertexOutPixelIn]
    public struct Seen
    {
        [Position] public Float4 Position;
        [Color] public Float4 Color;
        [TexCoord(1)] public float Level;
        [TexCoord(2)] public uint Id;
    }

    [ConstantBuffer]
    public struct Scene
    {
        public Float4 Shift;
        public Float4 Tint;
    }

    /// <summary>
    /// The shader the tests draw with on a device. No vertex is given to it: the three threads
    /// of one group of the mesh function each write one corner of a triangle that lies five
    /// units to the left of the target, moved there by a constant of a constant buffer no other
    /// function reads. Each number of the color shows something else: the red one the color of
    /// a vertex with the tint the amplification function read from the buffer and handed on,
    /// the green one a loose constant the amplification function handed on and the mesh
    /// function wrote for the primitive, and the blue one a number of the primitive that is
    /// made of what the amplification function handed on and of the numbers of the thread that
    /// wrote it.
    /// </summary>
    [ShaderEmit]
    public class Draw : Shader
    {
        public Scene Frame;
        public float Scale = 0.5f;
        public float Fade = 0.5f;

        [Amplification(1, 1, 1)]
        public void Amplify([GroupId] UInt3 group, ref Handed handed)
        {
            handed.Tint = Frame.Tint;
            handed.Level = Scale;
            handed.Base = group.X + 5u;
            DispatchMesh(1u, 1u, 1u);
        }

        [Mesh(3, 1, 1)]
        public void Mesh([GroupIndex] uint index, [GroupThreadId] UInt3 thread, [GroupId] UInt3 group, in Handed handed,
            [ArrayLength(3)] Corner[] vertices, [ArrayLength(1)] UInt3[] triangles, [ArrayLength(1)] Flat[] primitives)
        {
            SetMeshOutputCounts(3u, 1u);

            // The corners of a triangle that covers the target: lower left, upper left, lower right.
            Corner corner;
            float x = index == 2u ? 3f : -1f;
            float y = index == 1u ? 3f : -1f;
            corner.Position = new Float4(x - 5f, y, 0.5f, 1f) + Frame.Shift;
            corner.Color = new Float4(1f, 0.5f, 1f, 1f) * handed.Tint;
            vertices[index] = corner;

            // The thread 1 of the group writes the one primitive.
            if (thread.X == 1u)
            {
                Flat flat;
                flat.Level = handed.Level;
                flat.Id = handed.Base + thread.X + group.X;
                triangles[0] = new UInt3(0u, 1u, 2u);
                primitives[0] = flat;
            }
        }

        [Pixel]
        public Float4 Pixel(Seen input)
        {
            return new Float4(input.Color.X, input.Color.Y * input.Level * Fade, (float)input.Id / 8f, 1f);
        }
    }

    /// <summary>
    /// The same triangle from a mesh function alone, which reads the constant buffer itself: no
    /// amplification function runs before it, and the program names the groups of the mesh
    /// function when it draws.
    /// </summary>
    [ShaderEmit]
    public class Alone : Shader
    {
        public Scene Frame;
        public float Scale = 0.5f;
        public float Fade = 0.5f;

        [Mesh(3, 1, 1)]
        public void Mesh([GroupIndex] uint index, [ArrayLength(3)] Corner[] vertices, [ArrayLength(1)] UInt3[] triangles, [ArrayLength(1)] Flat[] primitives)
        {
            SetMeshOutputCounts(3u, 1u);
            Corner corner;
            float x = index == 2u ? 3f : -1f;
            float y = index == 1u ? 3f : -1f;
            corner.Position = new Float4(x - 5f, y, 0.5f, 1f) + Frame.Shift;
            corner.Color = new Float4(1f, 0.5f, 1f, 1f) * Frame.Tint;
            vertices[index] = corner;
            if (index == 0u)
            {
                Flat flat;
                flat.Level = Scale;
                flat.Id = 3u;
                triangles[0] = new UInt3(0u, 1u, 2u);
                primitives[0] = flat;
            }
        }

        [Pixel]
        public Float4 Pixel(Seen input)
        {
            return new Float4(input.Color.X, input.Color.Y * input.Level * Fade, (float)input.Id / 8f, 1f);
        }
    }
}

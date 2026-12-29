// arch: hlsl-6.5
using CS2X;

namespace Refused
{
    [VertexIn]
    public struct In
    {
        [Position] public Float3 Position;
    }

    [VertexOutPixelIn]
    public struct Mid
    {
        [Position] public Float4 Position;
        [TexCoord(0)] public Float2 UV;
    }

    [PerPrimitive]
    public struct Flat
    {
        [TexCoord(3)] public float Fade;
    }

    public struct Handed
    {
        public Float4 Tint;
        [ArrayLength(2)] public uint[] First;
    }

    public struct Other
    {
        public float Level;
    }

    // ---- What a mesh function writes for a primitive ----

    /// <summary>It is one value for a whole primitive, and nothing of a vertex or of a pixel.</summary>
    [PerPrimitive, VertexOutPixelIn]
    public struct AlsoOfAVertex // expect: CS2X1057
    {
        [TexCoord(0)] public float Fade;
    }

    /// <summary>A field is a number or a vector, and says what it is.</summary>
    [PerPrimitive]
    public struct WrongFields
    {
        [TexCoord(0)] public Float4x4 World; // expect: CS2X1057
        [TexCoord(4)] public Other Inner; // expect: CS2X1057
        public float Unnamed; // expect: CS2X1057
        [TexCoord(5), Color] public float Twice; // expect: CS2X1057
        [TexCoord(6)] public float Same;
        [TexCoord(6)] public float Again; // expect: CS2X1057
    }

    /// <summary>No position of a vertex, nothing a pixel function writes, and no value the graphics API keeps.</summary>
    [PerPrimitive]
    public struct OfTheApi
    {
        [Position] public Float4 Where; // expect: CS2X1057
        [Target(0)] public Float4 Color; // expect: CS2X1057
        [Depth] public float Depth; // expect: CS2X1057
        [Semantic("SV_CullPrimitive")] public uint Culled; // expect: CS2X1057
    }

    // ---- Where the functions are ----

    public static class Tools
    {
        /// <summary>The two functions are methods of a shader.</summary>
        [Mesh(1, 1, 1)]
        public static void NotOfAShader([ArrayLength(3)] Mid[] vertices, [ArrayLength(1)] UInt3[] triangles) // expect: CS2X1056
        {
        }

        [Amplification(1, 1, 1)]
        public static void NeitherIsThis() // expect: CS2X1056
        {
        }

        /// <summary>What a mesh function writes is a parameter of a mesh function alone.</summary>
        public static float Counted([ArrayLength(3)] Mid[] vertices) // expect: CS2X1055 CS2X1056
        {
            return 0f;
        }
    }

    public abstract class Drawn : Shader
    {
        [Pixel]
        public Float4 Pixel(Mid input)
        {
            return new Float4(input.UV, 0f, 1f);
        }

        protected Mid Corner(uint index)
        {
            Mid vertex;
            vertex.Position = new Float4(index == 1u ? 3f : -1f, index == 2u ? 3f : -1f, 0.5f, 1f);
            vertex.UV = new Float2(0f, 0f);
            return vertex;
        }
    }

    // ---- The stages of a shader with a mesh function ----

    /// <summary>An amplification function says how many groups of the mesh function of its shader run.</summary>
    [ShaderEmit]
    public class NoMesh : Drawn // expect: CS2X1056
    {
        [Amplification(1, 1, 1)]
        public void Amplify()
        {
            DispatchMesh(1u, 1u, 1u);
        }
    }

    /// <summary>A mesh function stands in place of everything in front of the pixel function.</summary>
    [ShaderEmit]
    public class WithVertex : Drawn // expect: CS2X1056
    {
        [Vertex]
        public Mid Vertex(In input)
        {
            Mid output;
            output.Position = new Float4(input.Position, 1f);
            output.UV = input.Position.XY;
            return output;
        }

        [Mesh(1, 1, 1)]
        public void Mesh([ArrayLength(3)] Mid[] vertices, [ArrayLength(1)] UInt3[] triangles)
        {
            SetMeshOutputCounts(3u, 1u);
        }
    }

    /// <summary>A shader has one mesh function and one amplification function.</summary>
    [ShaderEmit]
    public class TwoOfEach : Drawn // expect: CS2X1056 CS2X1056
    {
        [Amplification(1, 1, 1)]
        public void First()
        {
            DispatchMesh(1u, 1u, 1u);
        }

        [Amplification(1, 1, 1)]
        public void Second()
        {
            DispatchMesh(1u, 1u, 1u);
        }

        [Mesh(1, 1, 1)]
        public void Third([ArrayLength(3)] Mid[] vertices, [ArrayLength(1)] UInt3[] triangles)
        {
            SetMeshOutputCounts(3u, 1u);
        }

        [Mesh(1, 1, 1)]
        public void Fourth([ArrayLength(3)] Mid[] vertices, [ArrayLength(1)] UInt3[] triangles)
        {
            SetMeshOutputCounts(3u, 1u);
        }
    }

    /// <summary>A method is the function of one stage.</summary>
    [ShaderEmit]
    public class Both : Drawn
    {
        [Mesh(1, 1, 1), Amplification(1, 1, 1)]
        public void Mesh([ArrayLength(3)] Mid[] vertices, [ArrayLength(1)] UInt3[] triangles) // expect: CS2X1056
        {
            SetMeshOutputCounts(3u, 1u);
        }
    }

    // ---- The threads of a group ----

    [ShaderEmit]
    public class NoThreads : Drawn
    {
        [Mesh(0, 1, 1)]
        public void Mesh([ArrayLength(3)] Mid[] vertices, [ArrayLength(1)] UInt3[] triangles) // expect: CS2X1056
        {
            SetMeshOutputCounts(3u, 1u);
        }
    }

    [ShaderEmit]
    public class TooManyThreads : Drawn
    {
        [Amplification(8, 8, 4)]
        public void Amplify() // expect: CS2X1056
        {
            DispatchMesh(1u, 1u, 1u);
        }

        [Mesh(129, 1, 1)]
        public void Mesh([ArrayLength(3)] Mid[] vertices, [ArrayLength(1)] UInt3[] triangles) // expect: CS2X1056
        {
            SetMeshOutputCounts(3u, 1u);
        }
    }

    // ---- What a mesh function is given ----

    /// <summary>It returns nothing.</summary>
    [ShaderEmit]
    public class Returns : Drawn
    {
        [Mesh(1, 1, 1)]
        public float Mesh([ArrayLength(3)] Mid[] vertices, [ArrayLength(1)] UInt3[] triangles) // expect: CS2X1056
        {
            SetMeshOutputCounts(3u, 1u);
            return 0f;
        }
    }

    /// <summary>It writes the vertices and the primitives of one mesh.</summary>
    [ShaderEmit]
    public class NoVertices : Drawn
    {
        [Mesh(1, 1, 1)]
        public void Mesh([ArrayLength(1)] UInt3[] triangles) // expect: CS2X1056
        {
            SetMeshOutputCounts(3u, 1u);
        }
    }

    [ShaderEmit]
    public class NoPrimitives : Drawn
    {
        [Mesh(1, 1, 1)]
        public void Mesh([ArrayLength(3)] Mid[] vertices) // expect: CS2X1056
        {
            SetMeshOutputCounts(3u, 1u);
        }
    }

    [ShaderEmit]
    public class TwoOfAnArray : Drawn
    {
        [Mesh(1, 1, 1)]
        public void Mesh([ArrayLength(3)] Mid[] vertices, [ArrayLength(3)] Mid[] more, [ArrayLength(1)] UInt3[] triangles, [ArrayLength(1)] UInt2[] lines, // expect: CS2X1056 CS2X1056 CS2X1056
            [ArrayLength(1)] Flat[] primitives, [ArrayLength(1)] Flat[] again)
        {
            SetMeshOutputCounts(3u, 1u);
        }
    }

    /// <summary>An array says the most elements a group writes, 1 to 256, and is passed by value.</summary>
    [ShaderEmit]
    public class Lengths : Drawn
    {
        [Mesh(1, 1, 1)]
        public void Mesh(
            [ArrayLength(257)] Mid[] vertices, // expect: CS2X1056
            UInt3[] triangles) // expect: CS2X1056
        {
            SetMeshOutputCounts(3u, 1u);
        }
    }

    [ShaderEmit]
    public class ByReference : Drawn
    {
        [Mesh(1, 1, 1)]
        public void Mesh(
            [ArrayLength(3)] ref Mid[] vertices, // expect: CS2X1056
            [ArrayLength(1)] in UInt3[] triangles) // expect: CS2X1056
        {
            SetMeshOutputCounts(3u, 1u);
        }
    }

    /// <summary>An array is the vertices, the primitives, or what is one for a primitive.</summary>
    [ShaderEmit]
    public class WrongArrays : Drawn
    {
        [Mesh(1, 1, 1)]
        public void Mesh([ArrayLength(3)] Mid[] vertices, [ArrayLength(1)] UInt3[] triangles,
            [ArrayLength(3)] float[] weights, // expect: CS2X1056
            [ArrayLength(3)] In[] inputs, // expect: CS2X1056
            [ArrayLength(1)] UInt4[] quads) // expect: CS2X1056
        {
            SetMeshOutputCounts(3u, 1u);
        }
    }

    /// <summary>There is one value of a primitive for each primitive.</summary>
    [ShaderEmit]
    public class Uneven : Drawn
    {
        [Mesh(1, 1, 1)]
        public void Mesh([ArrayLength(3)] Mid[] vertices, [ArrayLength(2)] UInt3[] triangles, [ArrayLength(1)] Flat[] primitives) // expect: CS2X1056
        {
            SetMeshOutputCounts(3u, 1u);
        }
    }

    /// <summary>What the amplification function hands it is one struct, passed with "in".</summary>
    [ShaderEmit]
    public class Given : Drawn
    {
        [Mesh(1, 1, 1)]
        public void Mesh([ArrayLength(3)] Mid[] vertices, [ArrayLength(1)] UInt3[] triangles,
            Handed byValue, // expect: CS2X1056
            ref Handed byReference, // expect: CS2X1056
            float level, // expect: CS2X1056
            in Mid vertex) // expect: CS2X1056
        {
            SetMeshOutputCounts(3u, 1u);
        }
    }

    [ShaderEmit]
    public class GivenTwice : Drawn
    {
        [Mesh(1, 1, 1)]
        public void Mesh([ArrayLength(3)] Mid[] vertices, [ArrayLength(1)] UInt3[] triangles, in Handed first, in Other second) // expect: CS2X1056
        {
            SetMeshOutputCounts(3u, 1u);
        }
    }

    /// <summary>The numbers a thread is told: each once, of its type, by value.</summary>
    [ShaderEmit]
    public class Told : Drawn
    {
        [Mesh(1, 1, 1)]
        public void Mesh([ArrayLength(3)] Mid[] vertices, [ArrayLength(1)] UInt3[] triangles,
            [GroupIndex] UInt3 index, // expect: CS2X1056
            [GroupId] uint group, // expect: CS2X1056
            [GroupThreadId] UInt3 thread,
            [GroupThreadId] UInt3 again, // expect: CS2X1056
            [DispatchThreadId, GroupId] UInt3 both) // expect: CS2X1056
        {
            SetMeshOutputCounts(3u, 1u);
        }
    }

    // ---- What a mesh function does with what it writes ----

    /// <summary>An array is only written, one whole element at a time.</summary>
    [ShaderEmit]
    public class Reads : Drawn
    {
        private float Sum([ArrayLength(3)] Mid[] vertices) // expect: CS2X1055 CS2X1056
        {
            return 0f;
        }

        [Mesh(1, 1, 1)]
        public void Mesh([ArrayLength(3)] Mid[] vertices, [ArrayLength(1)] UInt3[] triangles, [ArrayLength(1)] Flat[] primitives)
        {
            SetMeshOutputCounts(3u, 1u);
            vertices[0] = Corner(0u);
            Mid read = vertices[0]; // expect: CS2X1056
            vertices[1].UV = read.UV; // expect: CS2X1056
            triangles[0].X = 1u; // expect: CS2X1056
            float sum = Sum(vertices); // expect: CS2X1056
            Mid[] kept = vertices; // expect: CS2X1055 CS2X1056
            vertices[2] = vertices[1] = read; // expect: CS2X1056
            int length = triangles.Length; // expect: CS2X1056
        }
    }

    /// <summary>It says once how many vertices and primitives it writes, as a statement of its own body.</summary>
    [ShaderEmit]
    public class NeverCounts : Drawn
    {
        [Mesh(1, 1, 1)]
        public void Mesh([ArrayLength(3)] Mid[] vertices, [ArrayLength(1)] UInt3[] triangles) // expect: CS2X1056
        {
            vertices[0] = Corner(0u);
        }
    }

    [ShaderEmit]
    public class CountsTwice : Drawn
    {
        [Mesh(1, 1, 1)]
        public void Mesh([ArrayLength(3)] Mid[] vertices, [ArrayLength(1)] UInt3[] triangles) // expect: CS2X1056
        {
            SetMeshOutputCounts(3u, 1u);
            SetMeshOutputCounts(3u, 1u);
        }
    }

    [ShaderEmit]
    public class CountsSometimes : Drawn
    {
        public float Level;

        [Mesh(1, 1, 1)]
        public void Mesh([ArrayLength(3)] Mid[] vertices, [ArrayLength(1)] UInt3[] triangles) // expect: CS2X1056
        {
            if (Level > 0f)
            {
                SetMeshOutputCounts(3u, 1u);
            }
        }
    }

    /// <summary>The two calls are made in the functions themselves, and in no function they call.</summary>
    [ShaderEmit]
    public class CalledElsewhere : Drawn
    {
        private void Count()
        {
            SetMeshOutputCounts(3u, 1u); // expect: CS2X1056
        }

        private void Dispatch()
        {
            DispatchMesh(1u, 1u, 1u); // expect: CS2X1056
        }

        [Amplification(1, 1, 1)]
        public void Amplify() // expect: CS2X1056
        {
            Dispatch();
        }

        [Mesh(1, 1, 1)]
        public void Mesh([ArrayLength(3)] Mid[] vertices, [ArrayLength(1)] UInt3[] triangles) // expect: CS2X1056
        {
            Count();
        }
    }

    // ---- What an amplification function is given, and what it does ----

    [ShaderEmit]
    public class Amplified : Drawn
    {
        [Amplification(1, 1, 1)]
        public float Amplify( // expect: CS2X1056
            Handed byValue, // expect: CS2X1056
            in Handed read, // expect: CS2X1056
            ref Mid vertex, // expect: CS2X1056
            float level, // expect: CS2X1056
            [GroupIndex] int index) // expect: CS2X1056
        {
            DispatchMesh(1u, 1u, 1u);
            return 0f;
        }

        [Mesh(1, 1, 1)]
        public void Mesh([ArrayLength(3)] Mid[] vertices, [ArrayLength(1)] UInt3[] triangles)
        {
            SetMeshOutputCounts(3u, 1u);
        }
    }

    [ShaderEmit]
    public class HandsOnTwice : Drawn
    {
        [Amplification(1, 1, 1)]
        public void Amplify(ref Handed first, ref Other second) // expect: CS2X1056
        {
            DispatchMesh(1u, 1u, 1u);
        }

        [Mesh(1, 1, 1)]
        public void Mesh([ArrayLength(3)] Mid[] vertices, [ArrayLength(1)] UInt3[] triangles)
        {
            SetMeshOutputCounts(3u, 1u);
        }
    }

    /// <summary>It ends with DispatchMesh, once.</summary>
    [ShaderEmit]
    public class NeverDispatches : Drawn
    {
        [Amplification(1, 1, 1)]
        public void Amplify(ref Handed handed) // expect: CS2X1056
        {
            handed.Tint = new Float4(1f, 1f, 1f, 1f);
        }

        [Mesh(1, 1, 1)]
        public void Mesh([ArrayLength(3)] Mid[] vertices, [ArrayLength(1)] UInt3[] triangles)
        {
            SetMeshOutputCounts(3u, 1u);
        }
    }

    [ShaderEmit]
    public class DispatchesEarly : Drawn
    {
        [Amplification(1, 1, 1)]
        public void Amplify(ref Handed handed) // expect: CS2X1056
        {
            DispatchMesh(1u, 1u, 1u);
            handed.Tint = new Float4(1f, 1f, 1f, 1f);
        }

        [Mesh(1, 1, 1)]
        public void Mesh([ArrayLength(3)] Mid[] vertices, [ArrayLength(1)] UInt3[] triangles)
        {
            SetMeshOutputCounts(3u, 1u);
        }
    }

    [ShaderEmit]
    public class DispatchesSometimes : Drawn
    {
        [Amplification(1, 1, 1)]
        public void Amplify([GroupIndex] uint index) // expect: CS2X1056
        {
            if (index == 0u)
            {
                DispatchMesh(1u, 1u, 1u);
            }
        }

        [Mesh(1, 1, 1)]
        public void Mesh([ArrayLength(3)] Mid[] vertices, [ArrayLength(1)] UInt3[] triangles)
        {
            SetMeshOutputCounts(3u, 1u);
        }
    }

    /// <summary>What is handed on is no argument that is passed by reference, in either function.</summary>
    [ShaderEmit]
    public class PassedOn : Drawn
    {
        private void Fill(ref Handed handed)
        {
            handed.Tint = new Float4(1f, 1f, 1f, 1f);
        }

        private void Set(out uint first)
        {
            first = 1u;
        }

        private float Read(in Handed handed)
        {
            return handed.Tint.X;
        }

        private float Level(Handed handed)
        {
            return handed.Tint.X;
        }

        [Amplification(1, 1, 1)]
        public void Amplify(ref Handed handed)
        {
            Fill(ref handed); // expect: CS2X1056
            Set(out handed.First[1]); // expect: CS2X1056
            float level = Level(handed);
            DispatchMesh(1u, 1u, 1u);
        }

        [Mesh(1, 1, 1)]
        public void Mesh([ArrayLength(3)] Mid[] vertices, [ArrayLength(1)] UInt3[] triangles, in Handed handed)
        {
            SetMeshOutputCounts(3u, 1u);
            float read = Read(in handed); // expect: CS2X1056
            float level = Level(handed);
        }
    }

    // ---- What only these functions are told ----

    /// <summary>The numbers a thread is told are for the functions that run in groups of threads.</summary>
    [ShaderEmit]
    public class NotInGroups : Drawn
    {
        private float Told([GroupIndex] uint index) // expect: CS2X1056
        {
            return (float)index;
        }

        [Mesh(1, 1, 1)]
        public void Mesh([ArrayLength(3)] Mid[] vertices, [ArrayLength(1)] UInt3[] triangles)
        {
            SetMeshOutputCounts(3u, 1u);
        }
    }
}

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

    [PixelOut]
    public struct Colors
    {
        [Target(0)] public Float4 Color;
    }

    public struct Plain
    {
        public Float4 Position;
    }

    public static class Tools
    {
        /// <summary>A geometry function is a method of a shader.</summary>
        [Geometry(MaxVertexCount = 3)]
        public static void NotOfAShader([ArrayLength(3)] Mid[] input, TriangleStream<Mid> output) // expect: CS2X1056
        {
        }

        /// <summary>The number of the primitive and the vertices of one are for the geometry function alone.</summary>
        public static float Numbered([PrimitiveId] uint primitive) // expect: CS2X1056
        {
            return (float)primitive;
        }

        /// <summary>A stream is the parameter of the geometry function and of no other method.</summary>
        public static void Helper(TriangleStream<Mid> output, Mid vertex) // expect: CS2X1058
        {
            output.Append(vertex);
        }
    }

    /// <summary>A shader with a geometry function has a vertex function too.</summary>
    [ShaderEmit]
    public class Alone : Shader // expect: CS2X1056
    {
        [Geometry(MaxVertexCount = 3)]
        public void Geometry([ArrayLength(3)] Mid[] input, TriangleStream<Mid> output)
        {
        }

        [Pixel]
        public Float4 Pixel(Mid input)
        {
            return input.Position;
        }
    }

    public abstract class Drawn : Shader
    {
        [Vertex]
        public Mid Vertex(In input)
        {
            Mid output;
            output.Position = new Float4(input.Position, 1f);
            output.UV = input.Position.XY;
            return output;
        }

        [Pixel]
        public Float4 Pixel(Mid input)
        {
            return new Float4(input.UV, 0f, 1f);
        }
    }

    /// <summary>A geometry function returns nothing.</summary>
    [ShaderEmit]
    public class Returns : Drawn
    {
        [Geometry(MaxVertexCount = 3)]
        public Mid Geometry([ArrayLength(3)] Mid[] input, TriangleStream<Mid> output) // expect: CS2X1056
        {
            return input[0];
        }
    }

    /// <summary>It says the most vertices one run appends.</summary>
    [ShaderEmit]
    public class Unsaid : Drawn
    {
        [Geometry]
        public void Geometry([ArrayLength(3)] Mid[] input, TriangleStream<Mid> output) // expect: CS2X1056
        {
        }
    }

    [ShaderEmit]
    public class None : Drawn
    {
        [Geometry(MaxVertexCount = 0)]
        public void Geometry([ArrayLength(3)] Mid[] input, TriangleStream<Mid> output) // expect: CS2X1056
        {
        }
    }

    [ShaderEmit]
    public class TooMany : Drawn
    {
        [Geometry(MaxVertexCount = 1025)]
        public void Geometry([ArrayLength(3)] Mid[] input, TriangleStream<Mid> output) // expect: CS2X1056
        {
        }
    }

    /// <summary>The length of the array is the primitive: 1, 2, 3, 4 or 6 vertices.</summary>
    [ShaderEmit]
    public class FiveVertices : Drawn
    {
        [Geometry(MaxVertexCount = 3)]
        public void Geometry(
            [ArrayLength(5)] Mid[] input, // expect: CS2X1056
            TriangleStream<Mid> output)
        {
        }
    }

    [ShaderEmit]
    public class NoLength : Drawn
    {
        [Geometry(MaxVertexCount = 3)]
        public void Geometry(
            Mid[] input, // expect: CS2X1056
            TriangleStream<Mid> output)
        {
        }
    }

    /// <summary>The vertices are what the vertex function returns, by value.</summary>
    [ShaderEmit]
    public class OtherVertices : Drawn
    {
        [Geometry(MaxVertexCount = 3)]
        public void Geometry(
            [ArrayLength(3)] In[] input, // expect: CS2X1056
            TriangleStream<Mid> output)
        {
        }
    }

    [ShaderEmit]
    public class ByReference : Drawn
    {
        [Geometry(MaxVertexCount = 3)]
        public void Geometry(
            [ArrayLength(3)] ref Mid[] input, // expect: CS2X1056
            ref TriangleStream<Mid> output) // expect: CS2X1056
        {
        }
    }

    /// <summary>One array and one stream.</summary>
    [ShaderEmit]
    public class TwoOfEach : Drawn
    {
        [Geometry(MaxVertexCount = 3)]
        public void Geometry([ArrayLength(3)] Mid[] input, [ArrayLength(3)] Mid[] other, TriangleStream<Mid> output, LineStream<Mid> lines) // expect: CS2X1056 CS2X1056
        {
        }
    }

    [ShaderEmit]
    public class Neither : Drawn
    {
        [Geometry(MaxVertexCount = 3)]
        public void Geometry() // expect: CS2X1056 CS2X1056
        {
        }
    }

    /// <summary>A vertex that is appended is what the pixel function reads.</summary>
    [ShaderEmit]
    public class OtherStream : Drawn
    {
        [Geometry(MaxVertexCount = 3)]
        public void Geometry(
            [ArrayLength(3)] Mid[] input,
            TriangleStream<Plain> output) // expect: CS2X1055
        {
        }
    }

    /// <summary>Every other parameter is the number of the primitive: one uint, by value.</summary>
    [ShaderEmit]
    public class Numbers : Drawn
    {
        [Geometry(MaxVertexCount = 3)]
        public void Geometry( // expect: CS2X1056
            [ArrayLength(3)] Mid[] input,
            TriangleStream<Mid> output,
            [PrimitiveId] int signed, // expect: CS2X1056
            [PrimitiveId] ref uint byReference, // expect: CS2X1056
            uint unmarked, // expect: CS2X1056
            In vertex) // expect: CS2X1056
        {
        }
    }

    /// <summary>A method is the function of one stage.</summary>
    [ShaderEmit]
    public class Both : Drawn // expect: CS2X1056
    {
        [Geometry(MaxVertexCount = 3), Compute(1, 1, 1)]
        public void Geometry([ArrayLength(3)] Mid[] input, TriangleStream<Mid> output) // expect: CS2X1056
        {
        }
    }

    /// <summary>A shader has one geometry function.</summary>
    [ShaderEmit]
    public class Two : Drawn // expect: CS2X1056
    {
        [Geometry(MaxVertexCount = 3)]
        public void First([ArrayLength(3)] Mid[] input, TriangleStream<Mid> output)
        {
        }

        [Geometry(MaxVertexCount = 3)]
        public void Second([ArrayLength(3)] Mid[] input, TriangleStream<Mid> output)
        {
        }
    }

    /// <summary>A stream is no field, no local and no value a method returns.</summary>
    [ShaderEmit]
    public class Kept : Drawn
    {
        public TriangleStream<Mid> Field; // expect: CS2X1058

        [Geometry(MaxVertexCount = 3)]
        public void Geometry([ArrayLength(3)] Mid[] input, TriangleStream<Mid> output)
        {
            TriangleStream<Mid> local = output; // expect: CS2X1058
            local.Append(input[0]);
        }
    }
}

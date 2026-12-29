using CS2X;

namespace Demo
{
    [VertexIn]
    public struct Corner
    {
        [Position] public Float3 Position;
        [Color] public Float4 Color;
    }

    /// <summary>What the vertex function hands to the geometry function.</summary>
    [VertexOutPixelIn]
    public struct Moved
    {
        [Position] public Float4 Position;
        [Color] public Float4 Color;
    }

    /// <summary>What the geometry function appends and the pixel function reads: one value more than it was given.</summary>
    [VertexOutPixelIn]
    public struct Shaded
    {
        [Position] public Float4 Position;
        [Color] public Float4 Color;
        [TexCoord(0)] public Float2 Weights;
    }

    [ConstantBuffer]
    public struct Scene
    {
        public Float4 Shift;
        public Float4 Tint;
    }

    /// <summary>
    /// The shader the tests draw with on a device. The triangle it is given lies beside the
    /// target, and only the geometry function moves it there, by a constant of a constant
    /// buffer no other function reads. Each number of the color shows something else of the
    /// geometry function: the red one the color of the vertex with the tint of the buffer, the
    /// green one a value that the geometry function adds to a vertex and a loose constant, and
    /// the blue one the number of the primitive.
    /// </summary>
    [ShaderEmit]
    public class Draw : Shader
    {
        public Scene Frame;
        public float Scale = 0.5f;
        public float Fade = 0.5f;

        [Vertex]
        public Moved Vertex(Corner input)
        {
            Moved output;
            output.Position = new Float4(input.Position, 1f);
            output.Color = input.Color;
            return output;
        }

        [Geometry(MaxVertexCount = 3)]
        public void Geometry([ArrayLength(3)] Moved[] input, TriangleStream<Shaded> output, [PrimitiveId] uint primitive)
        {
            for (int i = 0; i < 3; i++)
            {
                Shaded vertex;
                vertex.Position = input[i].Position + Frame.Shift;
                vertex.Color = input[i].Color * Frame.Tint;
                vertex.Weights = new Float2(Scale, (float)primitive + 0.75f);
                output.Append(vertex);
            }
            output.RestartStrip();
        }

        [Pixel]
        public Float4 Pixel(Shaded input)
        {
            return new Float4(input.Color.X, input.Color.Y * input.Weights.X * Fade, input.Weights.Y, 1f);
        }
    }
}

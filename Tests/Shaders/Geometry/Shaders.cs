using CS2X;

namespace Demo
{
    [VertexIn]
    public struct Corner
    {
        [Position] public Float3 Position;
        [TexCoord] public Float2 UV;
        [Color] public Float4 Color;
    }

    /// <summary>What the vertex function hands the geometry function.</summary>
    [VertexOutPixelIn]
    public struct Moved
    {
        [Position] public Float4 Position;
        [TexCoord] public Float2 UV;
        [Color] public Float4 Color;
    }

    /// <summary>What a geometry function appends and the pixel function reads.</summary>
    [VertexOutPixelIn]
    public struct Shaded
    {
        [Position] public Float4 Position;
        [TexCoord] public Float2 UV;
        [Color] public Float4 Color;
        [TexCoord(1)] public float Copy;
    }

    [ConstantBuffer]
    public struct Scene
    {
        public Float4x4 ViewProjection;
        public Float2 Spread;
        public float Size;
    }

    /// <summary>
    /// Two triangles of each triangle: the triangle itself, and a copy that is moved and
    /// tinted. The geometry function reads a constant buffer and a loose constant.
    /// </summary>
    [ShaderEmit]
    public class Twice : Shader
    {
        public Scene Frame;
        public Float4 Tint = new Float4(0.5f, 0.5f, 1f, 1f);
        public Texture2D Diffuse;
        public SamplerState Linear;

        [Vertex]
        public Moved Vertex(Corner input)
        {
            Moved output;
            output.Position = Mul(new Float4(input.Position, 1f), Frame.ViewProjection);
            output.UV = input.UV;
            output.Color = input.Color;
            return output;
        }

        [Geometry(MaxVertexCount = 6)]
        public virtual void Geometry([ArrayLength(3)] Moved[] input, TriangleStream<Shaded> output)
        {
            for (int copy = 0; copy < 2; copy++)
            {
                for (int i = 0; i < input.Length; i++)
                {
                    Shaded vertex;
                    vertex.Position = input[i].Position + new Float4(Frame.Spread * (float)copy, 0f, 0f);
                    vertex.UV = input[i].UV;
                    vertex.Color = copy == 0 ? input[i].Color : input[i].Color * Tint;
                    vertex.Copy = (float)copy;
                    output.Append(vertex);
                }
                output.RestartStrip();
            }
        }

        [Pixel]
        public Float4 Pixel(Shaded input)
        {
            Float4 color = Diffuse.Sample(Linear, input.UV) * input.Color;
            return Lerp(color, Tint, input.Copy * 0.5f);
        }
    }

    /// <summary>
    /// A shader that derives from another and overrides its geometry function: the override
    /// leaves the attributes to the method it overrides.
    /// </summary>
    [ShaderEmit]
    public class Flipped : Twice
    {
        public override void Geometry(Moved[] input, TriangleStream<Shaded> output)
        {
            for (int i = 2; i >= 0; i--)
            {
                Shaded vertex;
                vertex.Position = input[i].Position * new Float4(-1f, 1f, 1f, 1f);
                vertex.UV = input[i].UV;
                vertex.Color = input[i].Color;
                vertex.Copy = 0f;
                output.Append(vertex);
            }
        }
    }

    /// <summary>
    /// A square of two triangles around each point: one strip of four vertices. The geometry
    /// function is told the number of its primitive and calls a function of the shader.
    /// </summary>
    [ShaderEmit]
    public class Sprites : Shader
    {
        public Scene Frame;

        [Vertex]
        public Moved Vertex(Corner input)
        {
            Moved output;
            output.Position = Mul(new Float4(input.Position, 1f), Frame.ViewProjection);
            output.UV = input.UV;
            output.Color = input.Color;
            return output;
        }

        private Shaded Corner(Moved center, Float2 corner, uint primitive)
        {
            Shaded vertex;
            vertex.Position = center.Position + new Float4(corner * Frame.Size, 0f, 0f);
            vertex.UV = corner * 0.5f + new Float2(0.5f, 0.5f);
            vertex.Color = center.Color;
            vertex.Copy = (float)(primitive % 4u);
            return vertex;
        }

        [Geometry(MaxVertexCount = 4)]
        public void Geometry([ArrayLength(1)] Moved[] input, TriangleStream<Shaded> output, [PrimitiveId] uint primitive)
        {
            output.Append(Corner(input[0], new Float2(-1f, -1f), primitive));
            output.Append(Corner(input[0], new Float2(-1f, 1f), primitive));
            output.Append(Corner(input[0], new Float2(1f, -1f), primitive));
            output.Append(Corner(input[0], new Float2(1f, 1f), primitive));
        }

        [Pixel]
        public Float4 Pixel(Shaded input)
        {
            return input.Color * (1f - input.Copy * 0.125f) + new Float4(input.UV, 0f, 0f);
        }
    }

    /// <summary>
    /// The three sides of each triangle as one strip of lines. What the geometry function
    /// appends is the struct the vertex function returns.
    /// </summary>
    [ShaderEmit]
    public class Sides : Shader
    {
        public Float4x4 WorldViewProjection;

        [Vertex]
        public Moved Vertex(Corner input)
        {
            Moved output;
            output.Position = Mul(new Float4(input.Position, 1f), WorldViewProjection);
            output.UV = input.UV;
            output.Color = input.Color;
            return output;
        }

        [Geometry(MaxVertexCount = 4)]
        public void Geometry([ArrayLength(3)] Moved[] input, LineStream<Moved> output)
        {
            output.Append(input[0]);
            output.Append(input[1]);
            output.Append(input[2]);
            output.Append(input[0]);
            output.RestartStrip();
        }

        [Pixel]
        public Float4 Pixel(Moved input)
        {
            return input.Color;
        }
    }

    /// <summary>The two ends of each line as points, the second one only where the line is long enough.</summary>
    [ShaderEmit]
    public class Ends : Shader
    {
        public Float4x4 WorldViewProjection;
        public float Least = 0.25f;

        [Vertex]
        public Moved Vertex(Corner input)
        {
            Moved output;
            output.Position = Mul(new Float4(input.Position, 1f), WorldViewProjection);
            output.UV = input.UV;
            output.Color = input.Color;
            return output;
        }

        [Geometry(MaxVertexCount = 2)]
        public void Geometry([ArrayLength(2)] Moved[] input, PointStream<Moved> output)
        {
            output.Append(input[0]);
            Float4 along = input[1].Position - input[0].Position;
            if (Length(along.XY) >= Least)
            {
                output.Append(input[1]);
            }
        }

        [Pixel]
        public Float4 Pixel(Moved input)
        {
            return input.Color;
        }
    }

    /// <summary>A line with the two points beside it: the line, bent towards them.</summary>
    [ShaderEmit]
    public class Bent : Shader
    {
        public Float4x4 WorldViewProjection;
        public float Pull = 0.5f;

        [Vertex]
        public Moved Vertex(Corner input)
        {
            Moved output;
            output.Position = Mul(new Float4(input.Position, 1f), WorldViewProjection);
            output.UV = input.UV;
            output.Color = input.Color;
            return output;
        }

        [Geometry(MaxVertexCount = 2)]
        public void Geometry([ArrayLength(4)] Moved[] input, LineStream<Moved> output)
        {
            Moved from = input[1];
            from.Position = Lerp(input[1].Position, input[0].Position, Pull);
            Moved to = input[2];
            to.Position = Lerp(input[2].Position, input[3].Position, Pull);
            output.Append(from);
            output.Append(to);
        }

        [Pixel]
        public Float4 Pixel(Moved input)
        {
            return input.Color;
        }
    }

    /// <summary>A triangle with the three points beside it: the triangle, and one more to each of those points.</summary>
    [ShaderEmit]
    public class Fins : Shader
    {
        public Float4x4 WorldViewProjection;

        [Vertex]
        public Moved Vertex(Corner input)
        {
            Moved output;
            output.Position = Mul(new Float4(input.Position, 1f), WorldViewProjection);
            output.UV = input.UV;
            output.Color = input.Color;
            return output;
        }

        [Geometry(MaxVertexCount = 12)]
        public void Geometry([ArrayLength(6)] Moved[] input, TriangleStream<Moved> output)
        {
            output.Append(input[0]);
            output.Append(input[2]);
            output.Append(input[4]);
            output.RestartStrip();
            for (int side = 0; side < 3; side++)
            {
                output.Append(input[side * 2]);
                output.Append(input[side * 2 + 1]);
                output.Append(input[side == 2 ? 0 : side * 2 + 2]);
                output.RestartStrip();
            }
        }

        [Pixel]
        public Float4 Pixel(Moved input)
        {
            return input.Color;
        }
    }
}

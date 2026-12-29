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

    /// <summary>What a domain function returns and the pixel function reads.</summary>
    [VertexOutPixelIn]
    public struct Shaded
    {
        [Position] public Float4 Position;
        [TexCoord] public Float2 UV;
        [Color] public Float4 Color;
        [TexCoord(1)] public float Fade;
    }

    [ConstantBuffer]
    public struct Scene
    {
        public Float4x4 ViewProjection;
        public float Level;
        public float Inner;
    }

#if !CS2X_METAL
    /// <summary>A control point as the vertex function returns it.</summary>
    [VertexOutPixelIn]
    public struct Control
    {
        [Position] public Float4 Position;
        [TexCoord] public Float2 UV;
        [Color] public Float4 Color;
    }

    /// <summary>A control point without a position on the screen: the domain function makes that one.</summary>
    [VertexOutPixelIn]
    public struct Lifted
    {
        [Semantic("WORLD")] public Float3 World;
        [Color] public Float4 Color;
    }

    /// <summary>A control point a hull function returns that is more than it was given.</summary>
    [VertexOutPixelIn]
    public struct Pinned
    {
        [Semantic("WORLD")] public Float3 World;
        [Color] public Float4 Color;
        [TexCoord(2)] public float Weight;
    }

    /// <summary>What is one for a patch that is a triangle.</summary>
    [PatchConstant]
    public struct TriangleFactors
    {
        [TessFactor, ArrayLength(3)] public float[] Edges;
        [InsideTessFactor] public float Inside;
        [TexCoord(3)] public float Fade;
    }

    /// <summary>What is one for a patch that is a quad.</summary>
    [PatchConstant]
    public struct QuadFactors
    {
        [Color(1)] public Float4 Tint;
        [TessFactor, ArrayLength(4)] public float[] Edges;
        [InsideTessFactor, ArrayLength(2)] public float[] Inside;
        [TexCoord(4)] public Float2 Bias;
    }

    /// <summary>What is one for a patch that is an isoline: how many lines, and the parts of each.</summary>
    [PatchConstant]
    public struct LineFactors
    {
        [TessFactor, ArrayLength(2)] public float[] Lines;
    }

    /// <summary>
    /// A triangle that is tessellated: the control points are the vertices, the factors come
    /// from a constant buffer, and the domain function lifts each vertex by a texture.
    /// </summary>
    [ShaderEmit]
    public class Triangles : Shader
    {
        public Scene Frame;
        public float Height = 0.25f;
        public Texture2D Heights;
        public SamplerState Linear;

        [Vertex]
        public Control Vertex(Corner input)
        {
            Control output;
            output.Position = new Float4(input.Position, 1f);
            output.UV = input.UV;
            output.Color = input.Color;
            return output;
        }

        [PatchConstant]
        public virtual TriangleFactors PatchConstant([ArrayLength(3)] Control[] patch, [PrimitiveId] uint primitive)
        {
            TriangleFactors factors;
            factors.Edges = new float[3];
            for (int i = 0; i < patch.Length; i++)
            {
                factors.Edges[i] = Frame.Level;
            }
            factors.Inside = Frame.Inner;
            factors.Fade = (float)primitive * 0.5f;
            return factors;
        }

        [Hull(Partitioning = Partitioning.FractionalOdd, OutputTopology = OutputTopology.TriangleCW, OutputControlPoints = 3)]
        public Control Hull([ArrayLength(3)] Control[] patch, [OutputControlPointId] uint index)
        {
            return patch[index];
        }

        [Domain(PatchDomain.Triangle)]
        public Shaded Domain(TriangleFactors factors, [DomainLocation] Float3 location, [ArrayLength(3)] Control[] patch)
        {
            Shaded output;
            Float4 position = patch[0].Position * location.X + patch[1].Position * location.Y + patch[2].Position * location.Z;
            output.UV = patch[0].UV * location.X + patch[1].UV * location.Y + patch[2].UV * location.Z;
            position.Y += Heights.SampleLevel(Linear, output.UV, 0f).X * Height;
            output.Position = Mul(position, Frame.ViewProjection);
            output.Color = patch[0].Color * location.X + patch[1].Color * location.Y + patch[2].Color * location.Z;
            output.Fade = factors.Fade + factors.Edges[1] * 0.125f;
            return output;
        }

        [Pixel]
        public Float4 Pixel(Shaded input)
        {
            return input.Color * (1f - input.Fade);
        }
    }

    /// <summary>A shader that derives from one that tessellates and overrides its patch constant function.</summary>
    [ShaderEmit]
    public class Finer : Triangles
    {
        public float Boost = 2f;

        public override TriangleFactors PatchConstant(Control[] patch, uint primitive)
        {
            TriangleFactors factors = base.PatchConstant(patch, primitive);
            factors.Inside *= Boost;
            return factors;
        }
    }

    /// <summary>A shader that tessellates and has a geometry function: it reads the triangles the patch is tessellated into.</summary>
    [ShaderEmit]
    public class Both : Triangles
    {
        public Float2 Spread = new Float2(0.5f, 0f);

        [Geometry(MaxVertexCount = 3)]
        public void Geometry([ArrayLength(3)] Shaded[] input, TriangleStream<Shaded> output)
        {
            for (int i = 0; i < input.Length; i++)
            {
                Shaded vertex = input[i];
                vertex.Position += new Float4(Spread, 0f, 0f);
                output.Append(vertex);
            }
            output.RestartStrip();
        }
    }

    /// <summary>
    /// A quad: four control points without a position on the screen, a hull function that
    /// returns more than it was given, and values that are one for the patch.
    /// </summary>
    [ShaderEmit]
    public class Quads : Shader
    {
        public Scene Frame;
        public Float4 Tint = new Float4(1f, 0.5f, 0.25f, 1f);

        [Vertex]
        public Lifted Vertex(Corner input)
        {
            Lifted output;
            output.World = input.Position;
            output.Color = input.Color;
            return output;
        }

        [PatchConstant]
        public QuadFactors PatchConstant([ArrayLength(4)] Lifted[] patch)
        {
            QuadFactors factors;
            factors.Edges = new float[4];
            factors.Inside = new float[2];
            factors.Edges[0] = Frame.Level;
            factors.Edges[1] = Frame.Level * 2f;
            factors.Edges[2] = Frame.Level;
            factors.Edges[3] = Frame.Level * 2f;
            factors.Inside[0] = Frame.Inner;
            factors.Inside[1] = Frame.Inner * 2f;
            factors.Tint = Tint * patch[0].Color;
            factors.Bias = new Float2(0.125f, 0.25f);
            return factors;
        }

        [Hull(Partitioning = Partitioning.Integer, OutputTopology = OutputTopology.TriangleCCW, OutputControlPoints = 4)]
        public Pinned Hull([ArrayLength(4)] Lifted[] patch, [OutputControlPointId] uint index, [PrimitiveId] uint primitive)
        {
            Pinned output;
            output.World = patch[index].World;
            output.Color = patch[index].Color;
            output.Weight = (float)index + (float)primitive;
            return output;
        }

        [Domain(PatchDomain.Quad)]
        public Shaded Domain([ArrayLength(4)] Pinned[] patch, QuadFactors factors, [DomainLocation] Float2 location, [PrimitiveId] uint primitive)
        {
            Shaded output;
            Float3 low = Lerp(patch[0].World, patch[1].World, location.X);
            Float3 high = Lerp(patch[3].World, patch[2].World, location.X);
            output.Position = Mul(new Float4(Lerp(low, high, location.Y), 1f), Frame.ViewProjection);
            output.UV = location + factors.Bias;
            output.Color = Lerp(patch[0].Color, patch[2].Color, location.X) * factors.Tint;
            output.Fade = patch[1].Weight * 0.125f + factors.Inside[1] * 0.0625f + (float)primitive;
            return output;
        }

        [Pixel]
        public Float4 Pixel(Shaded input)
        {
            return input.Color * (1f - input.Fade) + new Float4(input.UV, 0f, 0f);
        }
    }

    /// <summary>Isolines: a curve of four control points that is tessellated into lines.</summary>
    [ShaderEmit]
    public class Lines : Shader
    {
        public Scene Frame;

        [Vertex]
        public Control Vertex(Corner input)
        {
            Control output;
            output.Position = Mul(new Float4(input.Position, 1f), Frame.ViewProjection);
            output.UV = input.UV;
            output.Color = input.Color;
            return output;
        }

        [PatchConstant]
        public LineFactors PatchConstant()
        {
            LineFactors factors;
            factors.Lines = new float[2];
            factors.Lines[0] = 1f;
            factors.Lines[1] = Frame.Level;
            return factors;
        }

        [Hull(Partitioning = Partitioning.FractionalEven, OutputTopology = OutputTopology.Line, OutputControlPoints = 4)]
        public Control Hull([ArrayLength(4)] Control[] patch, [OutputControlPointId] uint index)
        {
            return patch[index];
        }

        [Domain(PatchDomain.Isoline)]
        public Shaded Domain([DomainLocation] Float2 location, [ArrayLength(4)] Control[] patch)
        {
            float t = location.X;
            float s = 1f - t;
            Shaded output;
            output.Position = patch[0].Position * (s * s * s) + patch[1].Position * (3f * s * s * t) + patch[2].Position * (3f * s * t * t) + patch[3].Position * (t * t * t);
            output.UV = new Float2(t, location.Y);
            output.Color = Lerp(patch[0].Color, patch[3].Color, t);
            output.Fade = 0f;
            return output;
        }

        [Pixel]
        public Float4 Pixel(Shaded input)
        {
            return input.Color;
        }
    }

    /// <summary>A patch of one control point that leaves the hull function with three, and is tessellated into points.</summary>
    [ShaderEmit]
    public class Dots : Shader
    {
        public Scene Frame;
        public float Size = 0.5f;

        [Vertex]
        public Lifted Vertex(Corner input)
        {
            Lifted output;
            output.World = input.Position;
            output.Color = input.Color;
            return output;
        }

        [PatchConstant]
        public TriangleFactors PatchConstant([PrimitiveId] uint primitive)
        {
            TriangleFactors factors;
            factors.Edges = new float[3];
            factors.Edges[0] = Frame.Level;
            factors.Edges[1] = Frame.Level;
            factors.Edges[2] = Frame.Level;
            factors.Inside = Frame.Inner;
            factors.Fade = (float)primitive;
            return factors;
        }

        [Hull(Partitioning = Partitioning.Integer, OutputTopology = OutputTopology.Point, OutputControlPoints = 3)]
        public Lifted Hull([ArrayLength(1)] Lifted[] patch, [OutputControlPointId] uint index)
        {
            Lifted output = patch[0];
            if (index == 1u)
            {
                output.World.X += Size;
            }
            else if (index == 2u)
            {
                output.World.Y += Size;
            }
            return output;
        }

        [Domain(PatchDomain.Triangle)]
        public Shaded Domain([DomainLocation] Float3 location, [ArrayLength(3)] Lifted[] patch, TriangleFactors factors)
        {
            Shaded output;
            Float3 world = patch[0].World * location.X + patch[1].World * location.Y + patch[2].World * location.Z;
            output.Position = Mul(new Float4(world, 1f), Frame.ViewProjection);
            output.UV = location.XY;
            output.Color = patch[0].Color;
            output.Fade = factors.Fade;
            return output;
        }

        [Pixel]
        public Float4 Pixel(Shaded input)
        {
            return input.Color * (1f - input.Fade);
        }
    }
#else
    /// <summary>
    /// The Metal Shading Language has the domain function alone: it reads the control points
    /// of a patch from the vertex buffers, and a program gives Metal the tessellation factors.
    /// </summary>
    [ShaderEmit]
    public class Triangles : Shader
    {
        public Scene Frame;
        public float Height = 0.25f;
        public Texture2D Heights;
        public SamplerState Linear;

        [Domain(PatchDomain.Triangle)]
        public Shaded Domain([DomainLocation] Float3 location, [ArrayLength(3)] Corner[] patch, [PrimitiveId] uint primitive)
        {
            Shaded output;
            Float3 position = patch[0].Position * location.X + patch[1].Position * location.Y + patch[2].Position * location.Z;
            output.UV = patch[0].UV * location.X + patch[1].UV * location.Y + patch[2].UV * location.Z;
            position.Y += Heights.SampleLevel(Linear, output.UV, 0f).X * Height;
            output.Position = Mul(new Float4(position, 1f), Frame.ViewProjection);
            output.Color = patch[0].Color * location.X + patch[1].Color * location.Y + patch[2].Color * location.Z;
            output.Fade = (float)primitive * 0.5f;
            return output;
        }

        [Pixel]
        public Float4 Pixel(Shaded input)
        {
            return input.Color * (1f - input.Fade);
        }
    }

    /// <summary>A quad of four control points.</summary>
    [ShaderEmit]
    public class Quads : Shader
    {
        public Scene Frame;
        public Float4 Tint = new Float4(1f, 0.5f, 0.25f, 1f);

        [Domain(PatchDomain.Quad)]
        public Shaded Domain([ArrayLength(4)] Corner[] patch, [DomainLocation] Float2 location)
        {
            Shaded output;
            Float3 low = Lerp(patch[0].Position, patch[1].Position, location.X);
            Float3 high = Lerp(patch[3].Position, patch[2].Position, location.X);
            output.Position = Mul(new Float4(Lerp(low, high, location.Y), 1f), Frame.ViewProjection);
            output.UV = location;
            output.Color = Lerp(patch[0].Color, patch[2].Color, location.X) * Tint;
            output.Fade = 0f;
            return output;
        }

        [Pixel]
        public Float4 Pixel(Shaded input)
        {
            return input.Color * (1f - input.Fade) + new Float4(input.UV, 0f, 0f);
        }
    }
#endif
}

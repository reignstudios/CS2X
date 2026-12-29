using CS2X;

namespace Demo
{
    [VertexIn]
    public struct Corner
    {
        [Position] public Float3 Position;
        [Color] public Float4 Color;
    }

    /// <summary>What the domain function returns, and the vertex function of a shader that does not tessellate.</summary>
    [VertexOutPixelIn]
    public struct Shaded
    {
        [Position] public Float4 Position;
        [Color] public Float4 Color;
        [TexCoord(0)] public Float2 Weights;
    }

    /// <summary>What the pixel function reads: what was returned for the vertices, and which side of its triangle the pixel is on.</summary>
    [VertexOutPixelIn]
    public struct Seen
    {
        [Position] public Float4 Position;
        [Color] public Float4 Color;
        [TexCoord(0)] public Float2 Weights;
        [Semantic("SV_IsFrontFace")] public bool Front;
    }

    [ConstantBuffer]
    public struct Scene
    {
        public Float4 Shift;
        public Float4 Tint;
        public float Level;
        public float Lift;
    }

    /// <summary>What every shader of the project draws with, and the pixel function, which is the same in all of them.</summary>
    public abstract class Drawn : Shader
    {
        public Scene Frame;
        public float Scale = 0.5f;
        public float Fade = 2f;

        /// <summary>
        /// Each number of the color shows something else: the red one the color of the vertex
        /// with a tint, the green one two numbers that came with the vertex and a loose
        /// constant, and the blue one a third number, halved on the back of a triangle.
        /// </summary>
        [Pixel]
        public Float4 Pixel(Seen input)
        {
            float side = input.Front ? 1f : 0.5f;
            return new Float4(input.Color.X, input.Color.Y * input.Weights.X * Fade, input.Weights.Y * side, 1f);
        }
    }

    /// <summary>
    /// A shader that does not tessellate, with the same triangle and the same pixel function:
    /// it shows which side of that triangle the graphics API takes for its front.
    /// </summary>
    [ShaderEmit]
    public class Plain : Drawn
    {
        [Vertex]
        public Shaded Vertex(Corner input)
        {
            Shaded output;
            output.Position = new Float4(input.Position, 1f) + Frame.Shift;
            output.Color = input.Color * Frame.Tint;
            output.Weights = new Float2(Scale * 0.75f, Frame.Lift + 0.25f);
            return output;
        }
    }

#if !CS2X_METAL
    /// <summary>A control point: where it is, without the shift that brings it to the target, and its color.</summary>
    [VertexOutPixelIn]
    public struct Control
    {
        [Semantic("WORLD")] public Float3 World;
        [Color] public Float4 Color;
    }

    [PatchConstant]
    public struct TriangleFactors
    {
        [TessFactor, ArrayLength(3)] public float[] Edges;
        [InsideTessFactor] public float Inside;
        [TexCoord(4)] public float Lift;
    }

    [PatchConstant]
    public struct QuadFactors
    {
        [TessFactor, ArrayLength(4)] public float[] Edges;
        [InsideTessFactor, ArrayLength(2)] public float[] Inside;
        [TexCoord(4)] public float Lift;
    }

    /// <summary>
    /// The shader the tests draw a patch with on a device: a triangle of three control points.
    /// The patch lies beside the target, and only the domain function moves its vertices there,
    /// by a constant of a constant buffer. Every function leaves its mark on the color: the
    /// hull function the tint, the patch constant function the factors and a number that is
    /// one for the patch, with the number of the patch, and the domain function a loose
    /// constant. The factors differ, so the color shows which of them the domain function is
    /// given under which index.
    /// </summary>
    public abstract class Patched : Drawn
    {
        [Vertex]
        public Control Vertex(Corner input)
        {
            Control output;
            output.World = input.Position;
            output.Color = input.Color;
            return output;
        }

        [PatchConstant]
        public TriangleFactors PatchConstant([ArrayLength(3)] Control[] patch, [PrimitiveId] uint primitive)
        {
            TriangleFactors factors;
            factors.Edges = new float[3];
            factors.Edges[0] = Frame.Level;
            factors.Edges[1] = Frame.Level + 1f;
            factors.Edges[2] = Frame.Level + 2f;
            factors.Inside = Frame.Level + 3f;
            factors.Lift = Frame.Lift + (float)primitive;
            return factors;
        }

        protected Control Tinted(Control point)
        {
            point.Color *= Frame.Tint;
            return point;
        }

        [Domain(PatchDomain.Triangle)]
        public Shaded Domain(TriangleFactors factors, [DomainLocation] Float3 location, [ArrayLength(3)] Control[] patch)
        {
            Shaded output;
            Float3 world = patch[0].World * location.X + patch[1].World * location.Y + patch[2].World * location.Z;
            output.Position = new Float4(world, 1f) + Frame.Shift;
            output.Color = patch[0].Color * location.X + patch[1].Color * location.Y + patch[2].Color * location.Z;
            output.Weights = new Float2(Scale * factors.Edges[1] * 0.25f, factors.Lift + factors.Inside * 0.0625f);
            return output;
        }
    }

    /// <summary>The triangles of the patch turn as its control points do: clockwise where those are clockwise.</summary>
    [ShaderEmit]
    public class Draw : Patched
    {
        [Hull(Partitioning = Partitioning.Integer, OutputTopology = OutputTopology.TriangleCW, OutputControlPoints = 3)]
        public Control Hull([ArrayLength(3)] Control[] patch, [OutputControlPointId] uint index)
        {
            return Tinted(patch[index]);
        }
    }

    /// <summary>The same patch with the triangles turned the other way.</summary>
    [ShaderEmit]
    public class Reversed : Patched
    {
        [Hull(Partitioning = Partitioning.FractionalOdd, OutputTopology = OutputTopology.TriangleCCW, OutputControlPoints = 3)]
        public Control Hull([ArrayLength(3)] Control[] patch, [OutputControlPointId] uint index)
        {
            return Tinted(patch[index]);
        }
    }

    /// <summary>A quad of four control points, which is the whole target: the domain function places a vertex by two numbers.</summary>
    [ShaderEmit]
    public class Squares : Drawn
    {
        [Vertex]
        public Control Vertex(Corner input)
        {
            Control output;
            output.World = input.Position;
            output.Color = input.Color;
            return output;
        }

        [PatchConstant]
        public QuadFactors PatchConstant([PrimitiveId] uint primitive)
        {
            QuadFactors factors;
            factors.Edges = new float[4];
            factors.Inside = new float[2];
            factors.Edges[0] = Frame.Level;
            factors.Edges[1] = Frame.Level + 1f;
            factors.Edges[2] = Frame.Level + 2f;
            factors.Edges[3] = Frame.Level + 3f;
            factors.Inside[0] = Frame.Level;
            factors.Inside[1] = Frame.Level + 4f;
            factors.Lift = Frame.Lift + (float)primitive;
            return factors;
        }

        [Hull(Partitioning = Partitioning.FractionalEven, OutputTopology = OutputTopology.TriangleCW, OutputControlPoints = 4)]
        public Control Hull([ArrayLength(4)] Control[] patch, [OutputControlPointId] uint index)
        {
            Control output = patch[index];
            output.Color *= Frame.Tint;
            return output;
        }

        [Domain(PatchDomain.Quad)]
        public Shaded Domain(QuadFactors factors, [DomainLocation] Float2 location, [ArrayLength(4)] Control[] patch)
        {
            Shaded output;
            Float3 low = Lerp(patch[0].World, patch[1].World, location.X);
            Float3 high = Lerp(patch[3].World, patch[2].World, location.X);
            output.Position = new Float4(Lerp(low, high, location.Y), 1f) + Frame.Shift;
            output.Color = Lerp(Lerp(patch[0].Color, patch[1].Color, location.X), Lerp(patch[3].Color, patch[2].Color, location.X), location.Y);
            output.Weights = new Float2(Scale * factors.Edges[3] * 0.125f, factors.Lift + factors.Inside[1] * 0.0625f);
            return output;
        }
    }
#else
    /// <summary>
    /// The shader the tests draw a patch with on a Metal device: the domain function reads the
    /// control points from the vertex buffer, and the program gives Metal the factors.
    /// </summary>
    [ShaderEmit]
    public class Draw : Drawn
    {
        [Domain(PatchDomain.Triangle)]
        public Shaded Domain([DomainLocation] Float3 location, [ArrayLength(3)] Corner[] patch, [PrimitiveId] uint primitive)
        {
            Shaded output;
            Float3 world = patch[0].Position * location.X + patch[1].Position * location.Y + patch[2].Position * location.Z;
            output.Position = new Float4(world, 1f) + Frame.Shift;
            output.Color = (patch[0].Color * location.X + patch[1].Color * location.Y + patch[2].Color * location.Z) * Frame.Tint;
            output.Weights = new Float2(Scale * Frame.Level * 0.25f, Frame.Lift + (float)primitive + 0.25f);
            return output;
        }
    }

    /// <summary>A quad of four control points, which is the whole target.</summary>
    [ShaderEmit]
    public class Squares : Drawn
    {
        [Domain(PatchDomain.Quad)]
        public Shaded Domain([DomainLocation] Float2 location, [ArrayLength(4)] Corner[] patch)
        {
            Shaded output;
            Float3 low = Lerp(patch[0].Position, patch[1].Position, location.X);
            Float3 high = Lerp(patch[3].Position, patch[2].Position, location.X);
            output.Position = new Float4(Lerp(low, high, location.Y), 1f) + Frame.Shift;
            output.Color = Lerp(Lerp(patch[0].Color, patch[1].Color, location.X), Lerp(patch[3].Color, patch[2].Color, location.X), location.Y) * Frame.Tint;
            output.Weights = new Float2(Scale * Frame.Level * 0.125f, Frame.Lift + 0.5f);
            return output;
        }
    }
#endif
}

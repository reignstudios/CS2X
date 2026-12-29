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

    [PatchConstant]
    public struct Factors
    {
        [TessFactor, ArrayLength(3)] public float[] Edges;
        [InsideTessFactor] public float Inside;
        [TexCoord(2)] public float Fade;
    }

    public struct Plain
    {
        public Float4 Position;
    }

    // ---- What a patch constant function returns ----

    /// <summary>A field is the factors of the edges or those of the inside.</summary>
    [PatchConstant]
    public struct BothKinds // expect: CS2X1057
    {
        [TessFactor, InsideTessFactor, ArrayLength(3)] public float[] Edges; // expect: CS2X1057
    }

    /// <summary>The factors have no other semantic.</summary>
    [PatchConstant]
    public struct Named
    {
        [TessFactor, TexCoord(0), ArrayLength(3)] public float[] Edges; // expect: CS2X1057
        [InsideTessFactor] public float Inside;
    }

    /// <summary>The factors of the edges are an array of 2, 3 or 4 floats.</summary>
    [PatchConstant]
    public struct FiveEdges
    {
        [TessFactor, ArrayLength(5)] public float[] Edges; // expect: CS2X1057
    }

    [PatchConstant]
    public struct NoArray
    {
        [TessFactor] public Float3 Edges; // expect: CS2X1057
        [InsideTessFactor] public float Inside;
    }

    /// <summary>The factors of the inside are a float, or an array of two.</summary>
    [PatchConstant]
    public struct ThreeInside
    {
        [TessFactor, ArrayLength(3)] public float[] Edges;
        [InsideTessFactor, ArrayLength(3)] public float[] Inside; // expect: CS2X1057
    }

    /// <summary>One field is the factors of the edges.</summary>
    [PatchConstant]
    public struct TwoEdges // expect: CS2X1057
    {
        [TessFactor, ArrayLength(3)] public float[] Edges;
        [TessFactor, ArrayLength(3)] public float[] More;
    }

    [PatchConstant]
    public struct NoEdges // expect: CS2X1057
    {
        [TexCoord(0)] public float Fade;
    }

    [PatchConstant]
    public struct TwoInsides // expect: CS2X1057
    {
        [TessFactor, ArrayLength(3)] public float[] Edges;
        [InsideTessFactor] public float Inside;
        [InsideTessFactor] public float Other;
    }

    /// <summary>Every other field says what it is, and is a number or a vector.</summary>
    [PatchConstant]
    public struct Unsaid
    {
        [TessFactor, ArrayLength(3)] public float[] Edges;
        [InsideTessFactor] public float Inside;
        public float Fade; // expect: CS2X1057
        [TexCoord(0)] public Float4x4 Matrix; // expect: CS2X1057
        [TexCoord(1), Color] public float Twice; // expect: CS2X1057
        [TexCoord(3)] public float Same;
        [TexCoord(3)] public float Again; // expect: CS2X1057
    }

    /// <summary>It is one value for a whole patch: no position of a vertex, and nothing a pixel function writes.</summary>
    [PatchConstant]
    public struct OfAVertex
    {
        [TessFactor, ArrayLength(3)] public float[] Edges;
        [InsideTessFactor] public float Inside;
        [Position] public Float4 Where; // expect: CS2X1057
        [Target(0)] public Float4 Color; // expect: CS2X1057
        [Depth] public float Depth; // expect: CS2X1057
    }

    /// <summary>The factors are fields of what a patch constant function returns, and of no other struct.</summary>
    [VertexOutPixelIn]
    public struct NotOfAPatch
    {
        [Position] public Float4 Position;
        [TessFactor, ArrayLength(3)] public float[] Edges; // expect: CS2X1057 CS2X1057 CS2X1057
        [InsideTessFactor] public float Inside; // expect: CS2X1057 CS2X1057
    }

    // ---- Where the functions and their parameters are ----

    public static class Tools
    {
        /// <summary>The functions of the tessellation stages are methods of a shader.</summary>
        [Hull(Partitioning = Partitioning.Integer, OutputTopology = OutputTopology.TriangleCW, OutputControlPoints = 3)]
        public static Mid NotOfAShader([ArrayLength(3)] Mid[] patch, [OutputControlPointId] uint index) // expect: CS2X1056
        {
            return patch[0];
        }

        [PatchConstant]
        public static Factors NeitherIsThis() // expect: CS2X1056
        {
            Factors factors;
            factors.Edges = new float[3];
            factors.Inside = 1f;
            factors.Fade = 0f;
            return factors;
        }

        [Domain(PatchDomain.Triangle)]
        public static Mid NorThis([DomainLocation] Float3 location) // expect: CS2X1056
        {
            Mid output;
            output.Position = new Float4(location, 1f);
            output.UV = location.XY;
            return output;
        }

        /// <summary>What a function of the tessellation stages is told is for those functions alone.</summary>
        public static float Numbered([OutputControlPointId] uint index) // expect: CS2X1056
        {
            return (float)index;
        }

        public static Float3 Placed([DomainLocation] Float3 location) // expect: CS2X1056
        {
            return location;
        }

        public static float Counted([ArrayLength(3)] float[] values) // expect: CS2X1055 CS2X1056
        {
            return 0f;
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

        protected static Factors Even()
        {
            Factors factors;
            factors.Edges = new float[3];
            factors.Edges[0] = 1f;
            factors.Edges[1] = 1f;
            factors.Edges[2] = 1f;
            factors.Inside = 1f;
            factors.Fade = 0f;
            return factors;
        }
    }

    // ---- The three together ----

    /// <summary>A shader that tessellates has a hull function, a patch constant function and a domain function.</summary>
    [ShaderEmit]
    public class NoDomain : Drawn // expect: CS2X1056
    {
        [PatchConstant]
        public Factors PatchConstant()
        {
            return Even();
        }

        [Hull(Partitioning = Partitioning.Integer, OutputTopology = OutputTopology.TriangleCW, OutputControlPoints = 3)]
        public Mid Hull([ArrayLength(3)] Mid[] patch, [OutputControlPointId] uint index)
        {
            return patch[index];
        }
    }

    [ShaderEmit]
    public class NoHull : Drawn // expect: CS2X1056
    {
        [PatchConstant]
        public Factors PatchConstant()
        {
            return Even();
        }

        [Domain(PatchDomain.Triangle)]
        public Mid Domain([DomainLocation] Float3 location, [ArrayLength(3)] Mid[] patch)
        {
            return patch[0];
        }
    }

    [ShaderEmit]
    public class NoPatchConstant : Drawn // expect: CS2X1056
    {
        [Hull(Partitioning = Partitioning.Integer, OutputTopology = OutputTopology.TriangleCW, OutputControlPoints = 3)]
        public Mid Hull([ArrayLength(3)] Mid[] patch, [OutputControlPointId] uint index)
        {
            return patch[index];
        }

        [Domain(PatchDomain.Triangle)]
        public Mid Domain([DomainLocation] Float3 location, [ArrayLength(3)] Mid[] patch)
        {
            return patch[0];
        }
    }

    /// <summary>And a vertex function, whose control points the hull function reads.</summary>
    [ShaderEmit]
    public class NoVertex : Shader // expect: CS2X1056
    {
        [PatchConstant]
        public Factors PatchConstant()
        {
            Factors factors;
            factors.Edges = new float[3];
            factors.Inside = 1f;
            factors.Fade = 0f;
            return factors;
        }

        [Hull(Partitioning = Partitioning.Integer, OutputTopology = OutputTopology.TriangleCW, OutputControlPoints = 3)]
        public Mid Hull([ArrayLength(3)] Mid[] patch, [OutputControlPointId] uint index)
        {
            return patch[index];
        }

        [Domain(PatchDomain.Triangle)]
        public Mid Domain([DomainLocation] Float3 location, [ArrayLength(3)] Mid[] patch)
        {
            return patch[0];
        }

        [Pixel]
        public Float4 Pixel(Mid input)
        {
            return new Float4(input.UV, 0f, 1f);
        }
    }

    /// <summary>The hull function and the patch constant function of a shader: the classes below have the domain function alone.</summary>
    public abstract class Hulled : Drawn
    {
        [PatchConstant]
        public Factors PatchConstant([ArrayLength(3)] Mid[] patch)
        {
            return Even();
        }

        [Hull(Partitioning = Partitioning.Integer, OutputTopology = OutputTopology.TriangleCW, OutputControlPoints = 3)]
        public Mid Hull([ArrayLength(3)] Mid[] patch, [OutputControlPointId] uint index)
        {
            return patch[index];
        }
    }

    /// <summary>The patch constant function and the domain function of a shader: the classes below have the hull function alone.</summary>
    public abstract class Shaped : Drawn
    {
        [PatchConstant]
        public Factors PatchConstant([ArrayLength(3)] Mid[] patch)
        {
            return Even();
        }

        [Domain(PatchDomain.Triangle)]
        public Mid Domain([DomainLocation] Float3 location, [ArrayLength(3)] Mid[] patch)
        {
            return patch[0];
        }
    }

    /// <summary>The hull function and the domain function of a shader: the classes below have the patch constant function alone.</summary>
    public abstract class Ended : Drawn
    {
        [Hull(Partitioning = Partitioning.Integer, OutputTopology = OutputTopology.TriangleCW, OutputControlPoints = 3)]
        public Mid Hull([ArrayLength(3)] Mid[] patch, [OutputControlPointId] uint index)
        {
            return patch[index];
        }

        [Domain(PatchDomain.Triangle)]
        public Mid Domain([DomainLocation] Float3 location, [ArrayLength(3)] Mid[] patch)
        {
            return patch[0];
        }
    }

    // ---- The hull function ----

    /// <summary>A hull function returns one control point.</summary>
    [ShaderEmit]
    public class HullReturnsNothing : Shaped
    {
        [Hull(Partitioning = Partitioning.Integer, OutputTopology = OutputTopology.TriangleCW, OutputControlPoints = 3)]
        public void Hull([ArrayLength(3)] Mid[] patch, [OutputControlPointId] uint index) // expect: CS2X1056
        {
        }
    }

    [ShaderEmit]
    public class HullReturnsAnotherStruct : Shaped
    {
        [Hull(Partitioning = Partitioning.Integer, OutputTopology = OutputTopology.TriangleCW, OutputControlPoints = 3)]
        public Plain Hull([ArrayLength(3)] Mid[] patch, [OutputControlPointId] uint index) // expect: CS2X1056
        {
            Plain plain;
            plain.Position = patch[index].Position;
            return plain;
        }
    }

    /// <summary>It says how the edges are divided, what the patch becomes and how many control points leave it.</summary>
    [ShaderEmit]
    public class HullSaysNothing : Shaped
    {
        [Hull]
        public Mid Hull([ArrayLength(3)] Mid[] patch, [OutputControlPointId] uint index) // expect: CS2X1056 CS2X1056 CS2X1056
        {
            return patch[index];
        }
    }

    [ShaderEmit]
    public class HullWithoutPoints : Shaped
    {
        [Hull(Partitioning = Partitioning.Integer, OutputTopology = OutputTopology.TriangleCW, OutputControlPoints = 0)]
        public Mid Hull([ArrayLength(3)] Mid[] patch, [OutputControlPointId] uint index) // expect: CS2X1056
        {
            return patch[index];
        }
    }

    [ShaderEmit]
    public class HullWithTooManyPoints : Shaped
    {
        [Hull(Partitioning = Partitioning.Integer, OutputTopology = OutputTopology.TriangleCW, OutputControlPoints = 33)]
        public Mid Hull([ArrayLength(3)] Mid[] patch, [OutputControlPointId] uint index) // expect: CS2X1056
        {
            return patch[index];
        }
    }

    [ShaderEmit]
    public class HullWithOtherWords : Shaped
    {
        [Hull(Partitioning = (Partitioning)7, OutputTopology = (OutputTopology)9, OutputControlPoints = 3)]
        public Mid Hull([ArrayLength(3)] Mid[] patch, [OutputControlPointId] uint index) // expect: CS2X1056 CS2X1056
        {
            return patch[index];
        }
    }

    /// <summary>The control points are an array of what the vertex function returns, by value, with its length.</summary>
    [ShaderEmit]
    public class HullWithoutLength : Shaped
    {
        [Hull(Partitioning = Partitioning.Integer, OutputTopology = OutputTopology.TriangleCW, OutputControlPoints = 3)]
        public Mid Hull(
            Mid[] patch, // expect: CS2X1056
            [OutputControlPointId] uint index)
        {
            return patch[index];
        }
    }

    [ShaderEmit]
    public class HullWithTooManyRead : Shaped
    {
        [Hull(Partitioning = Partitioning.Integer, OutputTopology = OutputTopology.TriangleCW, OutputControlPoints = 3)]
        public Mid Hull(
            [ArrayLength(33)] Mid[] patch, // expect: CS2X1056
            [OutputControlPointId] uint index)
        {
            return patch[index];
        }
    }

    [ShaderEmit]
    public class HullOfOtherPoints : Shaped
    {
        [Hull(Partitioning = Partitioning.Integer, OutputTopology = OutputTopology.TriangleCW, OutputControlPoints = 3)]
        public Mid Hull(
            [ArrayLength(3)] In[] patch, // expect: CS2X1056
            [OutputControlPointId] uint index)
        {
            Mid output;
            output.Position = new Float4(patch[index].Position, 1f);
            output.UV = new Float2(0f, 0f);
            return output;
        }
    }

    [ShaderEmit]
    public class HullByReference : Shaped
    {
        [Hull(Partitioning = Partitioning.Integer, OutputTopology = OutputTopology.TriangleCW, OutputControlPoints = 3)]
        public Mid Hull(
            [ArrayLength(3)] ref Mid[] patch, // expect: CS2X1056
            [OutputControlPointId] ref uint index, // expect: CS2X1056
            [PrimitiveId] int primitive) // expect: CS2X1056
        {
            return patch[0];
        }
    }

    /// <summary>One array, one number of the control point, one number of the patch, and nothing else.</summary>
    [ShaderEmit]
    public class HullWithMore : Shaped
    {
        [Hull(Partitioning = Partitioning.Integer, OutputTopology = OutputTopology.TriangleCW, OutputControlPoints = 3)]
        public Mid Hull( // expect: CS2X1056 CS2X1056 CS2X1056
            [ArrayLength(3)] Mid[] patch,
            [ArrayLength(3)] Mid[] other,
            [OutputControlPointId] uint index,
            [OutputControlPointId] uint again,
            [PrimitiveId] uint primitive,
            [PrimitiveId] uint second,
            uint unmarked, // expect: CS2X1056
            [DomainLocation] Float3 location) // expect: CS2X1056 CS2X1056
        {
            return patch[index];
        }
    }

    [ShaderEmit]
    public class HullWithoutPatch : Shaped
    {
        [Hull(Partitioning = Partitioning.Integer, OutputTopology = OutputTopology.TriangleCW, OutputControlPoints = 3)]
        public Mid Hull([OutputControlPointId] uint index) // expect: CS2X1056
        {
            Mid output;
            output.Position = new Float4(0f, 0f, 0f, 1f);
            output.UV = new Float2(0f, 0f);
            return output;
        }
    }

    /// <summary>A shader has one hull function.</summary>
    [ShaderEmit]
    public class TwoHulls : Shaped // expect: CS2X1056
    {
        [Hull(Partitioning = Partitioning.Integer, OutputTopology = OutputTopology.TriangleCW, OutputControlPoints = 3)]
        public Mid First([ArrayLength(3)] Mid[] patch, [OutputControlPointId] uint index)
        {
            return patch[index];
        }

        [Hull(Partitioning = Partitioning.Integer, OutputTopology = OutputTopology.TriangleCW, OutputControlPoints = 3)]
        public Mid Second([ArrayLength(3)] Mid[] patch, [OutputControlPointId] uint index)
        {
            return patch[index];
        }
    }

    // ---- The patch constant function ----

    /// <summary>A patch constant function returns a struct marked [PatchConstant].</summary>
    [ShaderEmit]
    public class ConstantsOfAnotherStruct : Ended
    {
        [PatchConstant]
        public Mid PatchConstant([ArrayLength(3)] Mid[] patch) // expect: CS2X1056
        {
            return patch[0];
        }
    }

    /// <summary>It reads the control points and the number of the patch, and nothing else.</summary>
    [ShaderEmit]
    public class ConstantsWithMore : Ended
    {
        [PatchConstant]
        public Factors PatchConstant( // expect: CS2X1056 CS2X1056
            [ArrayLength(3)] Mid[] patch,
            [ArrayLength(3)] Mid[] other,
            [PrimitiveId] uint primitive,
            [PrimitiveId] uint second,
            [OutputControlPointId] uint index, // expect: CS2X1056 CS2X1056
            [PrimitiveId] float real, // expect: CS2X1056
            Float3 unmarked) // expect: CS2X1056
        {
            return Even();
        }
    }

    [ShaderEmit]
    public class ConstantsOfOtherPoints : Ended
    {
        [PatchConstant]
        public Factors PatchConstant(
            [ArrayLength(3)] In[] patch) // expect: CS2X1056
        {
            return Even();
        }
    }

    // ---- The domain function ----

    /// <summary>A domain function returns the vertex.</summary>
    [ShaderEmit]
    public class DomainReturnsNothing : Hulled
    {
        [Domain(PatchDomain.Triangle)]
        public void Domain([DomainLocation] Float3 location, [ArrayLength(3)] Mid[] patch) // expect: CS2X1056
        {
        }
    }

    /// <summary>It says the shape of the patch.</summary>
    [ShaderEmit]
    public class DomainOfNoShape : Hulled
    {
        [Domain((PatchDomain)0)]
        public Mid Domain([DomainLocation] Float3 location, [ArrayLength(3)] Mid[] patch) // expect: CS2X1056
        {
            return patch[0];
        }
    }

    /// <summary>Where the vertex is: three weights in a triangle, two numbers in a quad and an isoline.</summary>
    [ShaderEmit]
    public class DomainWithTwoWeights : Hulled
    {
        [Domain(PatchDomain.Triangle)]
        public Mid Domain(
            [DomainLocation] Float2 location, // expect: CS2X1056
            [ArrayLength(3)] Mid[] patch)
        {
            return patch[0];
        }
    }

    [ShaderEmit]
    public class DomainWithThreeNumbers : Hulled
    {
        [Domain(PatchDomain.Quad)]
        public Mid Domain(
            [DomainLocation] Float3 location, // expect: CS2X1056
            [ArrayLength(3)] Mid[] patch)
        {
            return patch[0];
        }
    }

    /// <summary>Its parameters are the location, the control points, the constants and the number of the patch, each once and by value.</summary>
    [ShaderEmit]
    public class DomainWithMore : Hulled
    {
        [Domain(PatchDomain.Triangle)]
        public Mid Domain( // expect: CS2X1056 CS2X1056 CS2X1056 CS2X1056
            [DomainLocation] Float3 location,
            [DomainLocation] Float3 again,
            [ArrayLength(3)] Mid[] patch,
            [ArrayLength(3)] Mid[] other,
            Factors factors,
            Factors more,
            [PrimitiveId] uint primitive,
            [PrimitiveId] uint second,
            [OutputControlPointId] uint index, // expect: CS2X1056 CS2X1056
            float unmarked) // expect: CS2X1056
        {
            return patch[0];
        }
    }

    [ShaderEmit]
    public class DomainByReference : Hulled
    {
        [Domain(PatchDomain.Triangle)]
        public Mid Domain(
            [DomainLocation] ref Float3 location, // expect: CS2X1056
            [ArrayLength(3)] ref Mid[] patch, // expect: CS2X1056
            ref Factors factors, // expect: CS2X1056
            [PrimitiveId] ref uint primitive) // expect: CS2X1056
        {
            return patch[0];
        }
    }

    /// <summary>A method is the function of one stage.</summary>
    [ShaderEmit]
    public class TwoStages : Hulled // expect: CS2X1056
    {
        [Domain(PatchDomain.Triangle), Vertex]
        public Mid Domain([DomainLocation] Float3 location, [ArrayLength(3)] Mid[] patch) // expect: CS2X1056
        {
            return patch[0];
        }
    }

    /// <summary>A compute function is a pipeline by itself.</summary>
    [ShaderEmit]
    public class WithCompute : Hulled // expect: CS2X1056
    {
        [Domain(PatchDomain.Triangle)]
        public Mid Domain([DomainLocation] Float3 location, [ArrayLength(3)] Mid[] patch)
        {
            return patch[0];
        }

        [Compute(1, 1, 1)]
        public void Compute()
        {
        }
    }

    /// <summary>A shader that tessellates in full reports nothing.</summary>
    [ShaderEmit]
    public class Whole : Hulled
    {
        [Domain(PatchDomain.Triangle)]
        public Mid Domain(Factors factors, [DomainLocation] Float3 location, [ArrayLength(3)] Mid[] patch, [PrimitiveId] uint primitive)
        {
            Mid output;
            output.Position = (patch[0].Position * location.X) + (patch[1].Position * location.Y) + (patch[2].Position * location.Z);
            output.UV = new Float2(factors.Fade, (float)primitive);
            return output;
        }
    }
}

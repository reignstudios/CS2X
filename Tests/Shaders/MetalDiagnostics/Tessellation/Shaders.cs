using CS2X;

namespace Refused
{
    [VertexIn]
    public struct Corner
    {
        [Position] public Float3 Position;
        [TexCoord(0)] public Float2 UV;
    }

    [VertexOutPixelIn]
    public struct Mid
    {
        [Position] public Float4 Position;
        [TexCoord(0)] public Float2 UV;
    }

    public static class Tools
    {
        /// <summary>A domain function is a method of a shader.</summary>
        [Domain(PatchDomain.Triangle)]
        public static Mid NotOfAShader([DomainLocation] Float3 location, [ArrayLength(3)] Corner[] patch) // expect: CS2X1056
        {
            Mid output;
            output.Position = new Float4(location, 1f);
            output.UV = location.XY;
            return output;
        }

        /// <summary>What a domain function is told is for that function alone.</summary>
        public static Float3 Placed([DomainLocation] Float3 location) // expect: CS2X1056
        {
            return location;
        }

        public static float Numbered([PrimitiveId] uint primitive) // expect: CS2X1056
        {
            return (float)primitive;
        }

        public static float Counted([ArrayLength(3)] float[] values) // expect: CS2X1055 CS2X1056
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

        protected static Mid At(Float3 position)
        {
            Mid output;
            output.Position = new Float4(position, 1f);
            output.UV = position.XY;
            return output;
        }
    }

    /// <summary>Metal runs the domain function in place of a vertex function.</summary>
    [ShaderEmit]
    public class WithVertex : Drawn // expect: CS2X1056
    {
        [Vertex]
        public Mid Vertex(Corner input)
        {
            return At(input.Position);
        }

        [Domain(PatchDomain.Triangle)]
        public Mid Domain([DomainLocation] Float3 location, [ArrayLength(3)] Corner[] patch)
        {
            return At(patch[0].Position);
        }
    }

    /// <summary>A domain function returns the vertex.</summary>
    [ShaderEmit]
    public class ReturnsNothing : Drawn
    {
        [Domain(PatchDomain.Triangle)]
        public void Domain([DomainLocation] Float3 location, [ArrayLength(3)] Corner[] patch) // expect: CS2X1056
        {
        }
    }

    [ShaderEmit]
    public class ReturnsAControlPoint : Drawn
    {
        [Domain(PatchDomain.Triangle)]
        public Corner Domain([DomainLocation] Float3 location, [ArrayLength(3)] Corner[] patch) // expect: CS2X1056
        {
            return patch[0];
        }
    }

    /// <summary>It says the shape of the patch: a triangle or a quad.</summary>
    [ShaderEmit]
    public class OfNoShape : Drawn
    {
        [Domain((PatchDomain)3)]
        public Mid Domain([DomainLocation] Float2 location, [ArrayLength(4)] Corner[] patch) // expect: CS2X1056
        {
            return At(patch[0].Position);
        }
    }

    /// <summary>The control points are an array of a struct marked [VertexIn], by value, with its length.</summary>
    [ShaderEmit]
    public class OfReturnedPoints : Drawn
    {
        [Domain(PatchDomain.Triangle)]
        public Mid Domain(
            [DomainLocation] Float3 location,
            [ArrayLength(3)] Mid[] patch) // expect: CS2X1056
        {
            return patch[0];
        }
    }

    [ShaderEmit]
    public class WithoutLength : Drawn
    {
        [Domain(PatchDomain.Triangle)]
        public Mid Domain(
            [DomainLocation] Float3 location,
            Corner[] patch) // expect: CS2X1056
        {
            return At(patch[0].Position);
        }
    }

    [ShaderEmit]
    public class WithTooMany : Drawn
    {
        [Domain(PatchDomain.Triangle)]
        public Mid Domain(
            [DomainLocation] Float3 location,
            [ArrayLength(33)] Corner[] patch) // expect: CS2X1056
        {
            return At(patch[0].Position);
        }
    }

    [ShaderEmit]
    public class WithoutPatch : Drawn
    {
        [Domain(PatchDomain.Triangle)]
        public Mid Domain([DomainLocation] Float3 location) // expect: CS2X1056
        {
            return At(location);
        }
    }

    /// <summary>Where the vertex is: three weights in a triangle, two numbers in a quad.</summary>
    [ShaderEmit]
    public class WithTwoWeights : Drawn
    {
        [Domain(PatchDomain.Triangle)]
        public Mid Domain(
            [DomainLocation] Float2 location, // expect: CS2X1056
            [ArrayLength(3)] Corner[] patch)
        {
            return At(patch[0].Position);
        }
    }

    [ShaderEmit]
    public class WithThreeNumbers : Drawn
    {
        [Domain(PatchDomain.Quad)]
        public Mid Domain(
            [DomainLocation] Float3 location, // expect: CS2X1056
            [ArrayLength(4)] Corner[] patch)
        {
            return At(patch[0].Position);
        }
    }

    /// <summary>Its parameters are the location, the control points and the number of the patch, each once and by value.</summary>
    [ShaderEmit]
    public class WithMore : Drawn
    {
        [Domain(PatchDomain.Triangle)]
        public Mid Domain( // expect: CS2X1056 CS2X1056 CS2X1056
            [DomainLocation] Float3 location,
            [DomainLocation] Float3 again,
            [ArrayLength(3)] Corner[] patch,
            [ArrayLength(3)] Corner[] other,
            [PrimitiveId] uint primitive,
            [PrimitiveId] uint second,
            [PrimitiveId] int signed, // expect: CS2X1056
            float unmarked) // expect: CS2X1056
        {
            return At(patch[0].Position);
        }
    }

    [ShaderEmit]
    public class ByReference : Drawn
    {
        [Domain(PatchDomain.Triangle)]
        public Mid Domain(
            [DomainLocation] ref Float3 location, // expect: CS2X1056
            [ArrayLength(3)] ref Corner[] patch, // expect: CS2X1056
            [PrimitiveId] ref uint primitive) // expect: CS2X1056
        {
            return At(patch[0].Position);
        }
    }

    /// <summary>A shader has one domain function, which is no other function as well.</summary>
    [ShaderEmit]
    public class Two : Drawn // expect: CS2X1056
    {
        [Domain(PatchDomain.Triangle)]
        public Mid First([DomainLocation] Float3 location, [ArrayLength(3)] Corner[] patch)
        {
            return At(patch[0].Position);
        }

        [Domain(PatchDomain.Triangle)]
        public Mid Second([DomainLocation] Float3 location, [ArrayLength(3)] Corner[] patch)
        {
            return At(patch[0].Position);
        }
    }

    /// <summary>A domain function that is right reports nothing.</summary>
    [ShaderEmit]
    public class Whole : Drawn
    {
        [Domain(PatchDomain.Quad)]
        public Mid Domain([ArrayLength(4)] Corner[] patch, [DomainLocation] Float2 location, [PrimitiveId] uint primitive)
        {
            Mid output = At(Lerp(patch[0].Position, patch[2].Position, location.X));
            output.UV = new Float2(location.Y, (float)primitive);
            return output;
        }
    }
}

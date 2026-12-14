// platform: hlsl-1.4
using CS2X;

namespace Refused
{
    [VertexIn]
    public struct In
    {
        [Position] public Float3 Position;
        [Normal] public Float3 Normal;
    }

    [VertexOutPixelIn]
    public struct Mid
    {
        [Position] public Float4 Position;
        [TexCoord] public Float3 Normal;
        [Color] public Float4 Color;
    }

    /// <summary>
    /// The pixel shaders of HLSL 1.x have a handful of functions. What a pixel function reaches
    /// is found through its calls, the overrides of a virtual method included; the vertex
    /// function has every function.
    /// </summary>
    public class Lit : Shader
    {
        public Float4x4 Transform;

        [Vertex]
        public Mid Vertex(In input)
        {
            Mid output;
            output.Position = Mul(new Float4(input.Position, 1f), Transform);
            output.Normal = Normalize(input.Normal);
            output.Color = new Float4(Sqrt(Length(input.Normal)));
            return output;
        }

        [Pixel]
        public Float4 Pixel(Mid input)
        {
            return Shade(input) * Max(input.Color, new Float4(0.5f));
        }

        protected virtual Float4 Shade(Mid input)
        {
            return Saturate(input.Color);
        }

        protected Float3 Unit(Float3 value)
        {
            return Normalize(value); // expect: CS2X1054
        }

        protected float NotReached(Float3 value)
        {
            return Length(value);
        }
    }

    [ShaderEmit]
    public class Bumped : Lit
    {
        protected override Float4 Shade(Mid input)
        {
            Float3 normal = Unit(input.Normal);
            return new Float4(normal, Sin(input.Color.W)); // expect: CS2X1054
        }
    }
}

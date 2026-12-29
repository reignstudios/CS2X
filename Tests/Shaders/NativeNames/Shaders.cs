using CS2X;

namespace Demo
{
    // What a declaration of a project is in each shader language, side by side, as the core
    // library says it: a build reads the attribute of its own language ([Hlsl], [Glsl], [Msl]),
    // and [Native] where a declaration has none. CS2X writes each as it is named and does not
    // check that the language has it.
    public static class Names
    {
        [Hlsl("frac"), Glsl("fract"), Msl("fract")]
        public static extern float Fraction(float value);

        // One name in every language.
        [Native("smoothstep")]
        public static extern float Smooth(float low, float high, float value);

        // The attribute of the language of the build comes before [Native]: ceil in GLSL, floor in the others.
        [Native("floor"), Glsl("ceil")]
        public static extern float Whole(float value);
    }

    [Hlsl("float4"), Glsl("vec4"), Msl("float4")]
    public struct Shade
    {
        [Hlsl("float4"), Glsl("vec4"), Msl("float4")]
        public extern Shade(float red, float green, float blue, float alpha);

        [Native("rgb")]
        public extern Float3 Color { get; set; }

        [Hlsl("a"), Glsl("w"), Msl("a")]
        public extern float Alpha { get; set; }
    }

    [VertexIn]
    public struct NamedVertex
    {
        [Position] public Float3 Position;
        [TexCoord] public Float2 UV;
    }

    [VertexOutPixelIn]
    public struct NamedPixel
    {
        [Position] public Float4 Position;
        [TexCoord] public Float2 UV;
    }

    [ShaderEmit]
    public class Named : Shader
    {
        public Float4x4 WorldViewProjection;

        [Vertex]
        public NamedPixel Vertex(NamedVertex input)
        {
            NamedPixel output;
            output.Position = Mul(new Float4(input.Position, 1f), WorldViewProjection);
            output.UV = input.UV;
            return output;
        }

        [Pixel]
        public Float4 Pixel(NamedPixel input)
        {
            Shade shade = new Shade(1f, 0.5f, 0.25f, 1f);
            shade.Alpha = Names.Fraction(input.UV.X) + Names.Whole(input.UV.Y);
            float edge = Names.Smooth(0.25f, 0.75f, input.UV.X);
            shade.Color = shade.Color * edge;
            return new Float4(shade.Color, shade.Alpha);
        }
    }
}

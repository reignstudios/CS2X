using CS2X;

namespace Demo
{
    // A type of the project that is a type of HLSL: [Native] on the struct names the type, on
    // the extern constructor what makes one, and on an extern property the members it reads
    // and writes. CS2X writes each as it is named and does not check that HLSL has it.
#if CS2X_GLSL
    [Native("vec4")]
#else
    [Native("float4")]
#endif
    public struct Tint
    {
#if CS2X_GLSL
        [Native("vec4")]
#else
        [Native("float4")]
#endif
        public extern Tint(float red, float green, float blue, float alpha);

        [Native("rgb")]
        public extern Float3 Color { get; set; }

        [Native("a")]
        public extern float Alpha { get; set; }
    }

    [VertexIn]
    public struct TintVertex
    {
        [Position] public Float3 Position;
        [TexCoord] public Float2 UV;
    }

    [VertexOutPixelIn]
    public struct TintPixel
    {
        [Position] public Float4 Position;
        [TexCoord] public Float2 UV;
    }

    [ShaderEmit]
    public class Tinted : Shader
    {
        public Float4x4 WorldViewProjection;

        [Vertex]
        public TintPixel Vertex(TintVertex input)
        {
            TintPixel output;
            output.Position = Mul(new Float4(input.Position, 1f), WorldViewProjection);
            output.UV = input.UV;
            return output;
        }

        [Pixel]
        public Float4 Pixel(TintPixel input)
        {
            Tint tint = new Tint(1f, 0.5f, 0.25f, 1f);
            tint.Alpha = input.UV.X;
            tint.Color = tint.Color * input.UV.Y;
            return new Float4(tint.Color, tint.Alpha);
        }
    }
}

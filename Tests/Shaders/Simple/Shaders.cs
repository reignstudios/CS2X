using CS2X;

namespace Demo
{
    [VertexIn]
    public struct SimpleVertex
    {
        [Position] public Float3 Position;
        [TexCoord] public Float2 UV;
        [Color] public Float4 Color;
    }

    [VertexOutPixelIn]
    public struct SimplePixel
    {
        [Position] public Float4 Position;
        [TexCoord] public Float2 UV;
        [Color] public Float4 Color;
    }

    /// <summary>
    /// A shader every version of HLSL has, the pixel shaders of 1.1 included: a texture times
    /// the color of the vertex, faded to a tint.
    /// </summary>
    [ShaderEmit]
    public class Simple : Shader
    {
        public Float4x4 WorldViewProjection;
        public Float4 Tint = new Float4(1f, 0.5f, 0.25f, 1f);
        public float Fade = 0.25f;
        public Texture2D Diffuse;
        public SamplerState Linear;

        [Vertex]
        public SimplePixel Vertex(SimpleVertex input)
        {
            SimplePixel output;
            output.Position = Mul(new Float4(input.Position, 1f), WorldViewProjection);
            output.UV = input.UV;
            output.Color = input.Color;
            return output;
        }

        [Pixel]
        public Float4 Pixel(SimplePixel input)
        {
            Float4 color = Diffuse.Sample(Linear, input.UV) * input.Color;
            return Lerp(color, Tint, Fade);
        }
    }
}

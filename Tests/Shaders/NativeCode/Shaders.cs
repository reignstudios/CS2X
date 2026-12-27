using CS2X;

namespace Demo
{
    public static class Hlsl
    {
#if CS2X_GLSL_ES_1_00
        // GLSL ES 1.00 has the slopes of a value as an extension only.
        [Native("abs")]
#else
        [Native("fwidth")]
#endif
        public static extern float Width(float value);

        [Native("smoothstep")]
        public static extern float Smooth(float low, float high, float value);
    }

    [VertexIn]
    public struct EdgeVertex
    {
        [Position] public Float3 Position;
        [TexCoord] public Float2 UV;
    }

    [VertexOutPixelIn]
    public struct EdgePixel
    {
        [Position] public Float4 Position;
        [TexCoord] public Float2 UV;
    }

    [ShaderEmit]
    public class Edge : Shader
    {
        public Float4x4 WorldViewProjection;

#if CS2X_GLSL_ES_1_00
        [Native("fract")]
#elif CS2X_GLSL
        [Native("dFdx")]
#elif CS2X_METAL
        [Native("dfdx")]
#else
        [Native("ddx")]
#endif
        private static extern float Slope(float value);

        [Vertex]
        public EdgePixel Vertex(EdgeVertex input)
        {
            EdgePixel output;
            output.Position = Mul(new Float4(input.Position, 1f), WorldViewProjection);
            output.UV = input.UV;
            return output;
        }

        [Pixel]
        public Float4 Pixel(EdgePixel input)
        {
            float width = Hlsl.Width(input.UV.X) + Slope(input.UV.Y);
            float edge = Hlsl.Smooth(0.5f - width, 0.5f + width, input.UV.X);
            return new Float4(edge, edge, edge, 1f);
        }
    }
}

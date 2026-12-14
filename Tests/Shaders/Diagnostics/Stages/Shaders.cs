using CS2X;

namespace Refused
{
    [VertexIn]
    public struct In
    {
        [Position] public Float3 Position;
        public Float2 Unnamed; // expect: CS2X1057
        [TexCoord(0)] public Float2 First;
        [TexCoord(0)] public Float2 Again; // expect: CS2X1057
        [Target] public Float4 Written; // expect: CS2X1057
        [TexCoord(1)] public Float4x4 Matrix; // expect: CS2X1057
        [Normal, Tangent] public Float3 Two; // expect: CS2X1057
        [Semantic("FOG"), Stream(1)] public float Fog;
    }

    [VertexOutPixelIn]
    public struct Mid
    {
        [Position] public Float4 Position;
        [TexCoord, Stream(1)] public Float2 UV; // expect: CS2X1057
    }

    [PixelOut]
    public struct Out
    {
        [Target] public Float4 Color;
        [Depth] public float Depth;
        [TexCoord(3)] public Float4 Other; // expect: CS2X1057
    }

    public struct Plain
    {
        public Float4 Value;
    }

    public static class Tools
    {
        [Pixel]
        public static Out NotAShader(Mid input) // expect: CS2X1056
        {
            Out output = default;
            return output;
        }
    }

    [ShaderEmit]
    public class Bad : Shader // expect: CS2X1056
    {
        [Vertex]
        public Mid PlainIn(Plain input) // expect: CS2X1056
        {
            Mid output = default;
            return output;
        }

        [Vertex]
        public Plain PlainOut(In input) // expect: CS2X1056
        {
            Plain output = default;
            return output;
        }

        [Pixel]
        public float Number(Mid input) // expect: CS2X1056
        {
            return 1f;
        }

        [Pixel]
        public Out TwoParameters(Mid input, float extra) // expect: CS2X1056
        {
            Out output = default;
            return output;
        }

        [Vertex, Pixel]
        public Mid Both(In input) // expect: CS2X1056
        {
            Mid output = default;
            return output;
        }

        [Pixel]
        public Float4 Color(Mid input)
        {
            return new Float4(1f);
        }
    }
}

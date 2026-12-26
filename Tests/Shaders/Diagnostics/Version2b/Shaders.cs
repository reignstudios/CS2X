// arch: hlsl-2.b
using CS2X;

namespace Refused
{
    [VertexIn]
    public struct In
    {
        [Position] public Float3 Position;
        [TexCoord] public Float2 Uv;
    }

    [VertexOutPixelIn]
    public struct Mid
    {
        [Position] public Float4 Position;
        [TexCoord] public Float2 Uv;
    }

    /// <summary>
    /// The derivatives are instructions of the pixel shaders 2.a, and of 3.0 and later: the
    /// pixel shaders 2.0 and 2.b have none, so Ddx, Ddy, Fwidth and a texture read with its
    /// slopes are refused where a pixel function reaches them. A vertex function has no
    /// derivatives in any version, and reads a texture with slopes from 4.0 on.
    /// </summary>
    [ShaderEmit]
    public class Slopes : Shader
    {
        public Float4x4 Transform;
        public Texture2D Albedo;
        public SamplerState Linear;

        [Vertex]
        public Mid Vertex(In input)
        {
            Mid output;
            output.Position = Mul(new Float4(input.Position, 1f), Transform);
            output.Uv = input.Uv + Read(input.Uv).XY;
            return output;
        }

        [Pixel]
        public Float4 Pixel(Mid input)
        {
            Float2 width = Fwidth(input.Uv); // expect: CS2X1054
            Float2 slope = Ddx(input.Uv) + Ddy(input.Uv); // expect: CS2X1054 CS2X1054
            return Albedo.SampleGrad(Linear, input.Uv, slope, width); // expect: CS2X1054
        }

        private Float4 Read(Float2 uv)
        {
            return Albedo.SampleGrad(Linear, uv, new Float2(0.1f, 0f), new Float2(0f, 0.1f)); // expect: CS2X1054
        }
    }
}

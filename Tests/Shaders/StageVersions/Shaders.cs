using CS2X;

namespace StageVersions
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
    /// A shader whose two functions need different versions of HLSL: the vertex function reads
    /// a texture at a level, which a vertex shader has from 3.0 on, and the pixel function
    /// takes a derivative, which a pixel shader has from 2.a on. Direct3D 9 runs a vertex
    /// shader of 3.0 with a pixel shader of 2.a ("--arch-vs hlsl-3.0 --arch-ps hlsl-2.a").
    /// </summary>
    [ShaderEmit]
    public class Displaced : Shader
    {
        public Float4x4 Transform;
        public Texture2D Height;
        public SamplerState Linear;

        [Vertex]
        public Mid Vertex(In input)
        {
            Mid output;
            float height = Height.SampleLevel(Linear, input.Uv, 0f).X;
            output.Position = Mul(new Float4(input.Position + new Float3(0f, height, 0f), 1f), Transform);
            output.Uv = input.Uv;
            return output;
        }

        [Pixel]
        public Float4 Pixel(Mid input)
        {
            Float2 slope = Ddx(input.Uv);
            return new Float4(slope, 0f, 1f);
        }
    }
}

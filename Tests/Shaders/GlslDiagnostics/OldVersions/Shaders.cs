// version: glsl-1.10
using CS2X;

namespace Oldest
{
    [VertexIn]
    public struct Vertex
    {
        [Position] public Float3 Position;
        [TexCoord] public Float2 UV;
    }

    [VertexOutPixelIn]
    public struct Mid
    {
        [Position] public Float4 Position;
        [TexCoord] public Float2 UV;
    }

    public struct Kernel
    {
        [ArrayLength(3)] public float[] Weights;
        public float Scale;
    }

    [ShaderEmit]
    public class Old : Shader
    {
        public Float4x4 World;
        public Float3x4 Wide; // expect: CS2X1054
        public uint Bits; // expect: CS2X1054
        public int Small;
        public Kernel Blur;
        public Texture2D Diffuse;
        public Texture2DArray Layers; // expect: CS2X1054
        public SamplerState Linear;

        private Kernel Make() // expect: CS2X1054
        {
            Kernel made = default(Kernel);
            made.Scale = 2f;
            return made;
        }

        private float Sum(Kernel kernel)
        {
            return kernel.Weights[0] + kernel.Weights[1] + kernel.Scale;
        }

        [Vertex]
        public Mid Vertex(Vertex input)
        {
            Mid output;
            Float3x3 turn = (Float3x3)World; // expect: CS2X1054
            Float4x4 turned = Transpose(World); // expect: CS2X1054
            output.Position = Mul(new Float4(Mul(input.Position, turn), 1f), turned);
            output.UV = input.UV * Determinant(World); // expect: CS2X1054
            return output;
        }

        [Pixel]
        public Float4 Pixel(Mid input)
        {
            // The operators of bits are an extension of GLSL 1.10 and 1.20 (opengl-gpu-shader4), so the build
            // reports them where it writes, not the analyzer: GLSL ES 1.00 has none, and reports them here.
            int mixed = (Small & 6) | (Small << 2);
            mixed ^= ~Small;
            bool both = Small > 1 & Small < 9;
            Kernel local = default(Kernel);
            local.Scale = 1f;
            local.Weights[1] = 0.5f;
            Kernel copy = Blur; // expect: CS2X1054
            copy = local; // expect: CS2X1054
            float sum = Sum(local) + Sum(Blur) + Sum(copy);
            float none = 0f / 0f + 1f / 0f; // expect: CS2X1054
            float wide = Round(Sinh(sum)) + Ddx(input.UV.X) + (float)Abs(mixed); // expect: CS2X1054 CS2X1054 CS2X1054
            Float4 color = Diffuse.Sample(Linear, input.UV) + Diffuse.SampleLevel(Linear, input.UV, 0f); // by an extension, as the slopes of GLSL ES 1.00 are
            return color * (both ? sum : none) * wide * 7.5f % 2f;
        }
    }
}

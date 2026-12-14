// platform: hlsl-5.0
using CS2X;

namespace Refused
{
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

        public void Set(int index)
        {
            Weights[index] = 1f; // expect: CS2X1054
            Weights[1] = 1f;
        }
    }

    public struct Outer
    {
        public Kernel Inner;
    }

    [ShaderEmit]
    public class Newer : Shader
    {
        public int Pick;

        private void Fill(ref Kernel kernel, int index)
        {
            kernel.Weights[index] = 1f; // expect: CS2X1054
        }

        [Pixel]
        public Float4 Pixel(Mid input)
        {
            float[] weights = new float[3];
            Float2[] pairs = new Float2[2];
            Kernel[] kernels = new Kernel[2];
            Kernel kernel;
            kernel.Weights = new float[3];
            kernel.Scale = 1f;
            Outer outer;
            outer.Inner = kernel;
            Float4 color = new Float4(0f, 0f, 0f, 1f);
            Float4x4 matrix = new Float4x4();

            // The variable is an array: the compiler takes any index.
            weights[Pick] = 1f;
            weights[Pick] += 1f;
            pairs[Pick].Y = 1f;
            kernels[Pick].Scale = 1f;
            kernels[1].Weights[Pick] = 1f;
            kernels[Pick].Weights[Pick] = 1f;

            // The array is part of a struct, or the element a component of a vector.
            kernel.Weights[Pick] = 1f; // expect: CS2X1054
            kernel.Weights[Pick]++; // expect: CS2X1054
            outer.Inner.Weights[Pick] = 1f; // expect: CS2X1054
            color[Pick] = 1f; // expect: CS2X1054
            matrix[Pick] = color; // expect: CS2X1054
            kernel.Weights[2] = 1f;
            color[2] = 1f;
            for (int i = 0; i < 3; i++)
            {
                kernel.Weights[i] = 1f;
                color[i] = 1f;
            }

            Fill(ref kernel, 1);
            kernel.Set(2);
            return color * (weights[Pick] + kernel.Weights[Pick] + outer.Inner.Weights[Pick] + pairs[1].Y + matrix[Pick].X);
        }
    }
}
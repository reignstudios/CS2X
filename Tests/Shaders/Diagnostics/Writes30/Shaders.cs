// platform: hlsl-3.0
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
    }

    [ShaderEmit]
    public class Old : Shader
    {
        public int Pick;

        private int Choose(int value)
        {
            return value + 1;
        }

        [Pixel]
        public Float4 Pixel(Mid input)
        {
            float[] weights = new float[3];
            Kernel[] kernels = new Kernel[2];
            Kernel kernel;
            kernel.Weights = new float[3];
            kernel.Scale = 1f;
            Float4 color = new Float4(0f, 0f, 0f, 1f);

            // What the compiler knows: a constant, the counter of a loop, and sums of those.
            const int Second = 1;
            weights[0] = 1f;
            weights[Second] = 2f;
            weights[Second + 1] += 3f;
            for (int i = 0; i < 3; i++)
            {
                weights[i] = i;
                kernel.Weights[2 - i] = weights[i];
                kernels[i / 2].Weights[i] = 1f;
            }
            int counter = 0;
            while (counter < 3)
            {
                weights[counter] = 1f;
                counter++;
            }
            int fixedIndex = 1;
            fixedIndex = fixedIndex + 1;
            weights[fixedIndex]++;
            color[fixedIndex] = 0.5f;

            // What it does not: a constant of the shader, a parameter, a call, a local that depends on one.
            weights[Pick] = 1f; // expect: CS2X1054
            weights[Choose(1)] = 1f; // expect: CS2X1054
            weights[(int)input.UV.X] += 1f; // expect: CS2X1054
            weights[Pick]++; // expect: CS2X1054
            kernel.Weights[Pick] = 1f; // expect: CS2X1054
            kernels[Pick].Scale = 1f; // expect: CS2X1054
            kernels[1].Weights[Pick] = 1f; // expect: CS2X1054
            color[Pick] = 1f; // expect: CS2X1054
            int moved = 1;
            if (input.UV.X > 0.5f) moved++;
            weights[moved] = 1f; // expect: CS2X1054
            int taken = Pick;
            weights[taken] = 1f; // expect: CS2X1054

            // A read is no write.
            float read = weights[Pick] + kernel.Weights[Pick] + kernels[Pick].Weights[moved] + color[Pick];
            return color * read;
        }
    }
}
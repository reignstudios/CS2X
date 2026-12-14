// platform: hlsl-6.0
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
    public class Wrong : Shader
    {
        public int Count;
        [ArrayLength(3)] public float[] Table;
        public Texture2D Diffuse;

        private float First(float[] values) // expect: CS2X1055
        {
            return values[0];
        }

        private float[] Make() // expect: CS2X1055
        {
            return new float[3]; // expect: CS2X1052
        }

        [Pixel]
        public Float4 Pixel(Mid input)
        {
            float[] sized = new float[Count]; // expect: CS2X1055
            float[] later; // expect: CS2X1055
            later = new float[3]; // expect: CS2X1052
            float[] copy = sized; // expect: CS2X1055
            float[] table = Table; // expect: CS2X1055
            float[] good = new float[3];
            float[] other = { 1f, 2f, 3f };
            good = other; // expect: CS2X1052
            good = new float[3]; // expect: CS2X1052
            bool same = good == other; // expect: CS2X1052
            float[][] nested = new float[2][]; // expect: CS2X1055
            float[,] grid = new float[2, 2]; // expect: CS2X1055 CS2X1016
            Texture2D[] textures = new Texture2D[2]; // expect: CS2X1055
            float[] none = new float[0]; // expect: CS2X1055

            Kernel kernel;
            kernel.Weights = new float[3];
            kernel.Weights = new float[4]; // expect: CS2X1058
            kernel.Weights = new float[] { 1f, 2f, 3f }; // expect: CS2X1058
            kernel.Weights = other; // expect: CS2X1052
            kernel.Scale = First(new float[3]); // expect: CS2X1052

            float sum = 0f;
            foreach (float value in other) // expect: CS2X1052
            {
                sum += value;
            }
            return new Float4(sum + good[1] + kernel.Weights[0], same ? 1f : 0f, 0f, 1f);
        }
    }
}
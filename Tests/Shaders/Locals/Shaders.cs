using CS2X;

namespace Demo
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

    public struct Tap
    {
        public Float2 Offset;
        public float Weight;
    }

    public struct Kernel
    {
        [ArrayLength(3)] public float[] Weights;
        public float Scale;
    }

    [ShaderEmit]
    public class Locals : Shader
    {
        public Float4x4 ViewProjection;
        public float Gain;
        public int Pick;
        [ArrayLength(4)] public float[] Table;
        public Texture2D Diffuse;
        public SamplerState Linear;

        private float Sum(Kernel kernel)
        {
            float sum = 0f;
            for (int i = 0; i < kernel.Weights.Length; i++)
            {
                sum += kernel.Weights[i];
            }
            return sum * kernel.Scale;
        }

        [Vertex]
        public Mid Vertex(Vertex input)
        {
            Float2[] corners = { new Float2(0f, 0f), new Float2(1f, 0f), new Float2(0f, 1f), new Float2(1f, 1f) };
            float[] scales = new float[Table.Length];
            for (int i = 0; i < scales.Length; i++)
            {
                scales[i] = Table[i] * Gain;
            }
            Mid output;
            output.Position = Mul(new Float4(input.Position, 1f), ViewProjection);
            output.UV = input.UV + corners[3] * scales[2] + corners[Pick] * scales[Pick];
            return output;
        }

        [Pixel]
        public Float4 Pixel(Mid input)
        {
            float[] weights = { 0.25f, 0.5f, 0.25f };
            Float2[] offsets = new Float2[3];
            Tap[] taps = new Tap[weights.Length];
            for (int i = 0; i < taps.Length; i++)
            {
                offsets[i] = new Float2(i - 1, 0f) * Gain;
                taps[i].Offset = offsets[i];
                taps[i].Weight = weights[i];
            }

            Kernel kernel;
            kernel.Weights = new float[3];
            kernel.Scale = Gain;
            kernel.Weights[1] = weights[1];
            kernel.Weights[2] += taps[2].Weight;

            int[] steps = new int[] { 2, 1, 0 };
            int last = 1;
            last += 1;
            weights[last] *= steps[0];
#if CS2X_HLSL_4_0_OR_GREATER || CS2X_GLSL || CS2X_METAL
            weights[Pick] = Table[Pick];
            taps[Pick].Weight += 1f;
#endif
#if CS2X_HLSL_6_0_OR_GREATER || CS2X_GLSL || CS2X_METAL
            kernel.Weights[Pick] = 1f;
            Float4 mask = new Float4(0f, 0f, 0f, 0f);
            mask[Pick] = 1f;
            weights[0] += mask.X;
#endif

            Float4 color = new Float4(0f, 0f, 0f, 0f);
            for (int i = 0; i < 3; i++)
            {
                color += Diffuse.Sample(Linear, input.UV + taps[i].Offset) * (taps[i].Weight * weights[i]);
            }
            return color * Sum(kernel);
        }
    }
}
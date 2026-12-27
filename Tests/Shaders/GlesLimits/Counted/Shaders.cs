using CS2X;

namespace Limits
{
    [VertexIn]
    public struct In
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

    public static class Sizes
    {
        public const int Taps = 3;
        public static readonly int Last = 2;
    }

    [ShaderEmit]
    public class Counted : Shader
    {
        public Float4x4 ViewProjection;
        public int Pick;
        [ArrayLength(4)] public float[] Table;
        [ArrayLength(2)] public Float4x4[] Bones;

        private float Sum(float start)
        {
            float total = start;
            float[] weights = { 0.25f, 0.5f, 0.25f };
            Float4 mask = new Float4(0f, 1f, 0f, 0f);
            for (int i = 0; i < 3; i++)
            {
                total += weights[i];
            }
            for (int i = 2; i >= 0; i--)
            {
                total += weights[i] * Table[i + 1];
            }
            for (int i = 0; i != 4; i += 2)
            {
                total += Table[i] * mask[i];
            }
            for (float f = 0f; f <= 1f; f += 0.5f)
            {
                total += f;
            }
            for (int i = 3; i > 0; i -= 1)
            {
                total += Table[i - 1];
            }
            for (int i = 0; i < weights.Length; ++i)
            {
                for (int j = 0; j < Sizes.Taps; j++)
                {
                    total += weights[i] * Table[j] + ViewProjection[i][j] + mask[(i + j) / 2];
                    if (total > 100f) break;
                    if (j == 1) continue;
                    weights[j] = total;
                }
            }
            total += Table[2] + weights[Sizes.Taps - 1] + weights[Sizes.Last] + ViewProjection[1].X + mask[3];
            return total;
        }

        /// <summary>A constant of the shader takes any index in what the vertex function alone runs.</summary>
        private Float4 Skinned(Float4 position)
        {
            int bone = Pick + 1;
            return Mul(position, Bones[bone]) * Table[Pick] + Bones[Pick][bone] * ViewProjection[bone].X;
        }

        [Vertex]
        public Mid Vertex(In input)
        {
            Mid output;
            output.Position = Mul(Skinned(new Float4(input.Position, 1f)), ViewProjection);
            output.UV = input.UV * Sum(1f);
            return output;
        }

        [Pixel]
        public Float4 Pixel(Mid input)
        {
            float value = Sum(input.UV.X);
            return new Float4(value, value, value, 1f);
        }
    }
}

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

    [ShaderEmit]
    public class Refused : Shader
    {
        public Float4x4 ViewProjection;
        public int Count;
        public int Pick;
        [ArrayLength(4)] public float[] Table;

        private float Loops(float start)
        {
            float total = start;
            for (int i = 0; i < Count; i++) // limit: gles-dynamic-loop
            {
                total += 1f;
            }
            for (int i = Pick; i < 4; i++) // limit: gles-dynamic-loop
            {
                total += 1f;
            }
            int n;
            for (n = 0; n < 4; n++) // limit: gles-dynamic-loop
            {
                total += 1f;
            }
            for (int i = 0, j = 4; i < j; i++) // limit: gles-dynamic-loop
            {
                total += 1f;
            }
            for (int i = 0; i < 4; i += Count) // limit: gles-dynamic-loop
            {
                total += 1f;
            }
            for (int i = 0; i < 4; i = i + 1) // limit: gles-dynamic-loop
            {
                total += 1f;
            }
            for (int i = 0; i < 4; i++) // limit: gles-dynamic-loop
            {
                if (total > 2f) i = 4;
            }
            for (int i = 0; 4 > i; i++) // limit: gles-dynamic-loop
            {
                total += 1f;
            }
            for (int i = 0; i < 4 && total < 9f; i++) // limit: gles-dynamic-loop
            {
                total += 1f;
            }
            for (int i = 0; i < 4; i++, total += 1f) // limit: gles-dynamic-loop
            {
                total += 1f;
            }
            for (int i = 0; ; i++) // limit: gles-dynamic-loop
            {
                if (i > 2) break;
            }
            return total + n;
        }

        private float Whiles(float start)
        {
            float total = start;
            int left = 3;
            while (left > 0) // limit: gles-while-loop
            {
                total *= 0.5f;
                left--;
            }
            do // limit: gles-while-loop
            {
                total += 1f;
                left++;
            }
            while (left < 2);
            return total;
        }

        private float Indexes(float start)
        {
            float[] weights = { 0.25f, 0.5f, 0.25f };
            Float4 mask = new Float4(0f, 1f, 0f, 0f);
            float total = start + weights[Pick]; // limit: gles-dynamic-index
            int at = 1;
            total += weights[at]; // limit: gles-dynamic-index
            total += mask[Pick]; // limit: gles-dynamic-index
            total += mask[at + 1] * weights[2 - at]; // limit: gles-dynamic-index gles-dynamic-index
            weights[at] = 1f; // limit: gles-dynamic-index
            for (int i = 0; i < Count; i++) // limit: gles-dynamic-loop
            {
                // The counter of a loop that does not count to a constant is no counter to GLSL ES 1.00.
                total += weights[i]; // limit: gles-dynamic-index
            }
            return total;
        }

        /// <summary>A constant of the shader takes any index in what the vertex function runs, and no other in what the pixel function runs.</summary>
        private float OfVertex()
        {
            return Table[Pick] + ViewProjection[Pick].X + ViewProjection[1][Pick];
        }

        private float OfPixel()
        {
            float total = Table[Pick]; // limit: gles-dynamic-index
            total += ViewProjection[Pick].X; // limit: gles-dynamic-index
            return total;
        }

        private float OfBoth()
        {
            return Table[Pick + 1]; // limit: gles-dynamic-index
        }

        [Vertex]
        public Mid Vertex(In input)
        {
            Mid output;
            output.Position = Mul(new Float4(input.Position, 1f), ViewProjection) * OfVertex();
            output.UV = input.UV * OfBoth();
            return output;
        }

        [Pixel]
        public Float4 Pixel(Mid input)
        {
            float value = Loops(input.UV.X) + Whiles(input.UV.Y) + Indexes(1f) + OfPixel() + OfBoth();
            return new Float4(value, value, value, 1f);
        }
    }
}

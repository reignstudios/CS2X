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

    [ShaderEmit]
    public class Old : Shader
    {
        public int Mode;
        public uint Flags; // expect: CS2X1054
        public UInt2 Pair; // expect: CS2X1054
        public double Precise; // expect: CS2X1054
        public Texture2D Diffuse;
        public Texture2DArray Sheets; // expect: CS2X1054
        public SamplerState Linear;

        [Pixel]
        public Float4 Pixel(Mid input)
        {
            int bits = Mode & 3; // expect: CS2X1054
            bits = bits | 4; // expect: CS2X1054
            bits = bits ^ Mode; // expect: CS2X1054
            bits = bits << 1; // expect: CS2X1054
            bits = bits >> 1; // expect: CS2X1054
            bits = ~bits; // expect: CS2X1054
            bits |= 8; // expect: CS2X1054
            bool both = (Mode > 1) & (bits > 2);
            Float4 texel = Diffuse.Load(new Int3(1, 2, 0)); // expect: CS2X1054
            float reciprocal = Rcp(texel.X); // expect: CS2X1054
            return Diffuse.SampleLevel(Linear, input.UV, 1f) * (both ? reciprocal : (float)(bits % 2));
        }
    }
}

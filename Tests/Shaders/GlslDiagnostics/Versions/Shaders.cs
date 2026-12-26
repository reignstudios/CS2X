// version: glsl-3.30
using CS2X;

namespace Refused
{
    [VertexOutPixelIn]
    public struct Mid
    {
        [Position] public Float4 Position;
        [TexCoord] public Float2 UV;
    }

    public struct Counters
    {
        public float First;
        public long Big; // expect: CS2X1055
        public double Fine; // expect: CS2X1054
    }

    public static class Clock
    {
        public const long Second = 10000000L; // expect: CS2X1055

        public static double Twice(double value) // expect: CS2X1054 CS2X1054
        {
            return value * 2;
        }
    }

    [ShaderEmit]
    public class Old : Shader
    {
        public ulong Mask; // expect: CS2X1055
        public double Wide; // expect: CS2X1054
        public uint Bits;
        public int Small;

        [Pixel]
        public Float4 Pixel(Mid input)
        {
            uint set = CountBits(Bits) + FirstBitLow(Bits); // expect: CS2X1054 CS2X1054
            int high = FirstBitHigh(Small); // expect: CS2X1054
            float scaled = (float)(Small * 5L); // expect: CS2X1055
            uint shifted = (Bits >> 3) ^ (uint)Small;
            return new Float4((float)set, (float)high, scaled, (float)shifted);
        }
    }
}

// platform: hlsl-5.1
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
        public long Big; // expect: CS2X1054
    }

    public static class Clock
    {
        public const long Second = 10000000L; // expect: CS2X1054

        public static long Twice(long value) // expect: CS2X1054
        {
            return value * 2;
        }
    }

    [ShaderEmit]
    public class Old : Shader
    {
        public long Ticks; // expect: CS2X1054
        public ulong Mask; // expect: CS2X1054
        [ArrayLength(2)] public long[] Many; // expect: CS2X1054
        public double Wide;
        public int Small;

        [Pixel]
        public Float4 Pixel(Mid input)
        {
            ulong bits = Mask >> 3; // expect: CS2X1054
            float scaled = (float)(Small * 5L); // expect: CS2X1054
            float cast = (float)(long)input.UV.X; // expect: CS2X1054
            return new Float4((float)Wide, (float)bits, scaled, cast);
        }
    }
}
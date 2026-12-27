using CS2X;

namespace Wide
{
    [VertexOutPixelIn]
    public struct Mid
    {
        [Position] public Float4 Position;
        [TexCoord] public Float2 UV;
    }

    /// <summary>A struct with 64-bit members: each starts at a multiple of 8.</summary>
    public struct Counters
    {
        public float First;
        public long Big;
        public ulong Bits;
        public float After;
    }

    [ConstantBuffer]
    public struct Totals
    {
        public float Lead;
        public long Sum;
        public Counters Both;
        [ArrayLength(2)] public ulong[] Masks;
        public float End;
    }

    public static class Clock
    {
        public const long Second = 10000000L;
        public static readonly ulong All = 18446744073709551615UL;

        public static long Twice(long value)
        {
            return value * 2L;
        }
    }

    [ShaderEmit]
    public class Long : Shader
    {
        public Totals Totals;
        public float Lead;
#if CS2X_METAL
        // The Metal Shading Language has no "double".
        public float Wide;
#else
        public double Wide;
#endif
        public float Mid;
        public long Ticks = -5000000000L;
        public float Tail;
        public ulong Mask = 0xFFFFFFFF00000001UL;
        [ArrayLength(3)] public long[] Many;
        public Counters Both;
        public long Lowest = -9223372036854775807L - 1L;
        public int Small = 3;

        private float Kind(long value)
        {
            switch (value)
            {
                case 1L:
                    return 1f;
                case 5000000000L:
                    return 2f;
                default:
                    return 3f;
            }
        }

        [Pixel]
        public Float4 Pixel(Mid input)
        {
            long a = Ticks + Clock.Second + 5000000000L;
            ulong b = (Mask >> 3) ^ Clock.All;
            a = Clock.Twice(a) + Many[1] + Both.Big + Totals.Sum + Small;
            b += Both.Bits & Totals.Masks[1] | Totals.Both.Bits;
            long c = Clamp(Max(Abs(a), 7L), 1L, Min(a, 9L));
            ulong d = Max(b, 2UL) % 7UL;
            int e = (int)(c % 10L) + Sign(a);
            bool same = a == (long)b || Lowest < a;
            a <<= Small;
#if CS2X_METAL
            float x = (float)a + (Wide * 2f) + Lead + Mid + Tail + Both.First + Both.After + Totals.Lead + Totals.End;
#else
            float x = (float)a + (float)(Wide * 2.0) + Lead + Mid + Tail + Both.First + Both.After + Totals.Lead + Totals.End;
#endif
            return new Float4(x * input.UV.X, (float)b + Kind(a), (float)d + (float)(-c) + (float)(~b), same ? 1f : (float)e);
        }
    }
}
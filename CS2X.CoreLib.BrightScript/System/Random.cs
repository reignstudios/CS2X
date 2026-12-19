namespace System
{
    /// <summary>
    /// Pseudo-random numbers; not for secrets.
    ///
    /// "new Random(seed)" gives the numbers .NET gives for that seed (.NET keeps Knuth's
    /// subtractive generator for seeds, and so does this class), so a program that seeds its
    /// generator behaves the same here and there. "new Random()" has no numbers to agree with and
    /// uses the generator that is fastest on every processor, xoshiro128** (Blackman and Vigna):
    /// its state is four 32-bit numbers and it needs no 64-bit arithmetic.
    ///
    /// The methods are not virtual, unlike .NET's: a call costs what the arithmetic costs. An
    /// instance must not be used by two threads at once, as in .NET.
    ///
    /// Both generators need numbers that wrap around at 32 bits, and no number of this target
    /// does that by itself: every "(uint)" and "(int)" below in front of a value that has that
    /// type already is the cast that brings the value back into the range of its type.
    /// </summary>
    public class Random
    {
        // With a seed: the table of the subtractive generator, and the two places in it.
        private int[] _seedArray;
        private int _inext;
        private int _inextp;

        // Without a seed: the state of xoshiro128**, never all zero.
        private uint _s0;
        private uint _s1;
        private uint _s2;
        private uint _s3;

        [CS2X.Native("cs2x_random_seed")]
        private static extern int SystemSeed();

        public Random()
        {
            uint x = (uint)SystemSeed();
            _s0 = Mix(ref x);
            _s1 = Mix(ref x);
            _s2 = Mix(ref x);
            _s3 = Mix(ref x);
            if ((_s0 | _s1 | _s2 | _s3) == 0) _s0 = 1;
        }

        public Random(int Seed)
        {
            int[] seedArray = new int[56];
            int subtraction = Seed == int.MinValue ? int.MaxValue : Math.Abs(Seed);
            int mj = 161803398 - subtraction;
            seedArray[55] = mj;
            int mk = 1;

            int ii = 0;
            for (int i = 1; i < 55; i++)
            {
                if ((ii += 21) >= 55) ii -= 55;
                seedArray[ii] = mk;
                mk = (int)(mj - mk);
                if (mk < 0) mk += int.MaxValue;
                mj = seedArray[ii];
            }

            for (int k = 1; k < 5; k++)
            {
                for (int i = 1; i < 56; i++)
                {
                    int n = i + 30;
                    if (n >= 55) n -= 55;
                    seedArray[i] = (int)(seedArray[i] - seedArray[1 + n]);
                    if (seedArray[i] < 0) seedArray[i] += int.MaxValue;
                }
            }

            _seedArray = seedArray;
            _inext = 0;
            _inextp = 21;
        }

        /// <summary>A number from 0 up to, but not including, int.MaxValue.</summary>
        public int Next()
        {
            if (_seedArray != null) return SeededSample();
            while (true)
            {
                uint result = NextUInt32() >> 1;
                if (result != int.MaxValue) return (int)result;
            }
        }

        /// <summary>A number from 0 up to, but not including, maxValue; 0 when maxValue is 0.</summary>
        public int Next(int maxValue)
        {
#if CS2X_ARGUMENT_CHECKS
            if (maxValue < 0)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ArgumentOutOfRangeException("maxValue");
            }
#endif
            if (_seedArray != null) return (int)(SeededSample() * (1.0 / int.MaxValue) * maxValue);
            return (int)NextUInt32((uint)maxValue);
        }

        /// <summary>A number from minValue up to, but not including, maxValue; minValue when the two are equal.</summary>
        public int Next(int minValue, int maxValue)
        {
#if CS2X_ARGUMENT_CHECKS
            if (minValue > maxValue)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ArgumentOutOfRangeException("minValue");
            }
#endif
            if (_seedArray != null)
            {
                long range = (long)maxValue - minValue;
                if (range <= int.MaxValue) return (int)(SeededSample() * (1.0 / int.MaxValue) * range) + minValue;
                return (int)((long)(SeededSampleForLargeRange() * range) + minValue);
            }
            return (int)((uint)minValue + NextUInt32((uint)((uint)maxValue - (uint)minValue)));
        }

        /// <summary>A number from 0.0 up to, but not including, 1.0.</summary>
        public double NextDouble()
        {
            if (_seedArray != null) return SeededSample() * (1.0 / int.MaxValue);

            // 53 random bits, as many as a double holds.
            uint high = NextUInt32() >> 5;
            uint low = NextUInt32() >> 6;
            return (high * 67108864.0 + low) * (1.0 / 9007199254740992.0);
        }

        /// <summary>A number from 0.0 up to, but not including, 1.0.</summary>
        public float NextSingle()
        {
            if (_seedArray != null)
            {
                // As .NET does with a seed: the double as a float, and again when that rounds up to 1.
                while (true)
                {
                    float f = (float)(SeededSample() * (1.0 / int.MaxValue));
                    if (f < 1.0f) return f;
                }
            }

            // 24 random bits, as many as a float holds.
            return (NextUInt32() >> 8) * (1.0f / 16777216.0f);
        }

        // ---- With a seed ---------------------------------------------------------------------------

        private int SeededSample()
        {
            int[] seedArray = _seedArray;
            int next = _inext;
            if (++next == 56) next = 1;
            int nextp = _inextp;
            if (++nextp == 56) nextp = 1;

            int result = seedArray[next] - seedArray[nextp];
            if (result == int.MaxValue) result--;
            if (result < 0) result += int.MaxValue;

            seedArray[next] = result;
            _inext = next;
            _inextp = nextp;
            return result;
        }

        private double SeededSampleForLargeRange()
        {
            // A range wider than int.MaxValue takes its sign from a second number.
            int result = SeededSample();
            if (SeededSample() % 2 == 0) result = -result;
            double d = result;
            d += int.MaxValue - 1;
            d /= 2 * (uint)int.MaxValue - 1;
            return d;
        }

        // ---- Without a seed ------------------------------------------------------------------------

        /// <summary>One step of the generator that spreads a seed over the state (splitmix32).</summary>
        private static uint Mix(ref uint x)
        {
            x = (uint)(x + 0x9e3779b9);
            uint z = x;
            z = (uint)((z ^ (z >> 16)) * 0x85ebca6b);
            z = (uint)((z ^ (z >> 13)) * 0xc2b2ae35);
            return z ^ (z >> 16);
        }

        private uint NextUInt32()
        {
            uint s0 = _s0;
            uint s1 = _s1;
            uint s2 = _s2;
            uint s3 = _s3;

            uint x = (uint)(s1 * 5);
            uint result = (uint)((uint)((x << 7) | (x >> 25)) * 9);
            uint t = (uint)(s1 << 9);

            s2 ^= s0;
            s3 ^= s1;
            s1 ^= s2;
            s0 ^= s3;
            s2 ^= t;
            s3 = (uint)((s3 << 11) | (s3 >> 21));

            _s0 = s0;
            _s1 = s1;
            _s2 = s2;
            _s3 = s3;
            return result;
        }

        /// <summary>A number below range, every one as likely as another (Lemire's method); 0 when range is 0.</summary>
        private uint NextUInt32(uint range)
        {
            ulong product = (ulong)NextUInt32() * range;
            uint low = (uint)product;
            if (low < range)
            {
                uint threshold = (uint)(0 - range) % range;
                while (low < threshold)
                {
                    product = (ulong)NextUInt32() * range;
                    low = (uint)product;
                }
            }
            return (uint)(product >> 32);
        }
    }
}

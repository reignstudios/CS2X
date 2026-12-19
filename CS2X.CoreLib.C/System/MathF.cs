namespace System
{
    // Math for float. Where the C standard of the build is C99 or later the functions are the
    // float functions of the C library (sqrtf, floorf, ceilf, rintf, powf, sinf, cosf), which is
    // what .NET calls: faster than computing as double, and the digits of .NET wherever the C
    // library is the one .NET uses. C89 has no float functions, so a build as C89 computes as
    // double and makes the result a float again; Pow, Sin and Cos can then differ from the
    // float functions in their last digit (cs2x_runtime.h).
    public static class MathF
    {
        public const float PI = 3.14159265f;
        public const float E = 2.71828183f;

        [CS2X.Native("cs2x_mathf_sqrt")]
        public static extern float Sqrt(float x);

        [CS2X.Native("cs2x_mathf_floor")]
        public static extern float Floor(float x);

        [CS2X.Native("cs2x_mathf_ceiling")]
        public static extern float Ceiling(float x);

        [CS2X.Native("cs2x_mathf_pow")]
        public static extern float Pow(float x, float y);

        [CS2X.Native("cs2x_mathf_sin")]
        public static extern float Sin(float x);

        [CS2X.Native("cs2x_mathf_cos")]
        public static extern float Cos(float x);

        public static float Abs(float x) { return x < 0 ? -x : x; }
        public static float Min(float x, float y) { return x < y ? x : y; }
        public static float Max(float x, float y) { return x > y ? x : y; }

        /// <summary>The whole number nearest to the value; a value halfway between two goes to the even one, as in .NET.</summary>
        [CS2X.Native("cs2x_mathf_round")]
        public static extern float Round(float x);

        /// <summary>
        /// The value with that many digits after the decimal point, 0 to 6, computed as .NET
        /// computes it (Math.Round). A number of digits outside 0 to 6 is checked only with
        /// --argument-checks.
        /// </summary>
        public static float Round(float x, int digits)
        {
#if CS2X_ARGUMENT_CHECKS
            if (digits < 0 || digits > 6)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ArgumentOutOfRangeException("digits");
            }
#endif
            if (Abs(x) < 1e8f)
            {
                float power = 1.0f;
                for (int i = 0; i < digits; i++) power *= 10.0f;
                x = Round(x * power) / power;
            }
            return x;
        }
    }
}

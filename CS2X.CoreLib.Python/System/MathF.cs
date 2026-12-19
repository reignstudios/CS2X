namespace System
{
    // Math for float: the functions of System.Math, which compute a double, with the result made a float again.
    public static class MathF
    {
        public const float PI = 3.14159265f;
        public const float E = 2.71828183f;

        public static float Sqrt(float x) { return (float)Math.Sqrt(x); }
        public static float Floor(float x) { return (float)Math.Floor(x); }
        public static float Ceiling(float x) { return (float)Math.Ceiling(x); }
        public static float Pow(float x, float y) { return (float)Math.Pow(x, y); }
        public static float Sin(float x) { return (float)Math.Sin(x); }
        public static float Cos(float x) { return (float)Math.Cos(x); }

        public static float Abs(float x) { return x < 0 ? -x : x; }
        public static float Min(float x, float y) { return x < y ? x : y; }
        public static float Max(float x, float y) { return x > y ? x : y; }

        /// <summary>The whole number nearest to the value; a value halfway between two goes to the even one, as in .NET.</summary>
        public static float Round(float x) { return (float)Math.Round(x); }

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

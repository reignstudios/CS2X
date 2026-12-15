namespace System
{
    // Math for float. The functions of the C library are computed as double and the result made
    // a float again, which a C compiler turns into the float instruction where one exists (the
    // square root).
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
    }
}

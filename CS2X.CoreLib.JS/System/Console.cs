namespace System
{
    public static class Console
    {
        [CS2X.Native("cs2x_console_write")]
        public static extern void Write(string value);

        [CS2X.Native("cs2x_console_write_line")]
        public static extern void WriteLine(string value);

        [CS2X.Native("cs2x_console_error_write_line")]
        internal static extern void WriteErrorLine(string value);

        public static void WriteLine()
        {
            WriteLine((string)null);
        }

        public static void Write(bool value) { Write(value.ToString()); }
        public static void Write(char value) { Write(value.ToString()); }
        public static void Write(int value) { Write(value.ToString()); }
        public static void Write(uint value) { Write(value.ToString()); }
        public static void Write(long value) { Write(value.ToString()); }
        public static void Write(ulong value) { Write(value.ToString()); }
        public static void Write(float value) { Write(value.ToString()); }
        public static void Write(double value) { Write(value.ToString()); }

        public static void Write(object value)
        {
            if (value != null) Write(value.ToString());
        }

        public static void WriteLine(bool value) { WriteLine(value.ToString()); }
        public static void WriteLine(char value) { WriteLine(value.ToString()); }
        public static void WriteLine(int value) { WriteLine(value.ToString()); }
        public static void WriteLine(uint value) { WriteLine(value.ToString()); }
        public static void WriteLine(long value) { WriteLine(value.ToString()); }
        public static void WriteLine(ulong value) { WriteLine(value.ToString()); }
        public static void WriteLine(float value) { WriteLine(value.ToString()); }
        public static void WriteLine(double value) { WriteLine(value.ToString()); }

        public static void WriteLine(object value)
        {
            if (value == null) WriteLine();
            else WriteLine(value.ToString());
        }
    }

    public static class Environment
    {
        [CS2X.Native("cs2x_environment_exit")]
        public static extern void Exit(int exitCode);
    }

    /// <summary>
    /// The collector of a JavaScript program is the one of the JavaScript engine, and the language
    /// has no way to run it or to ask it anything. So, on every JavaScript platform alike:
    ///
    ///   - a method that returns nothing does nothing;
    ///   - a method that returns a value returns the default of its type (0), because every
    ///     number it could return would be made up. Such numbers are mostly reported, and a
    ///     program that reports them goes on.
    ///
    /// No method of this class throws. All of them are silent, and a debug build ("cs2x --debug")
    /// writes one warning to standard error the first time each is called.
    /// </summary>
    public static class GC
    {
        [CS2X.Native("cs2x_gc_collect")]
        public static extern void Collect();

        /// <summary>Always 0: a JavaScript engine does not say how much memory is in use.</summary>
        [CS2X.Native("cs2x_gc_get_total_memory")]
        public static extern long GetTotalMemory(bool forceFullCollection);

        /// <summary>Always 0: a JavaScript engine does not say when it collects.</summary>
        [CS2X.Native("cs2x_gc_collection_count")]
        public static extern int CollectionCount(int generation);
    }

    public static class Math
    {
        public const double PI = 3.14159265358979323846;
        public const double E = 2.7182818284590452354;

        [CS2X.Native("Math.sqrt($0)")]
        public static extern double Sqrt(double d);

        [CS2X.Native("Math.floor($0)")]
        public static extern double Floor(double d);

        [CS2X.Native("Math.ceil($0)")]
        public static extern double Ceiling(double a);

        // Math.pow of JavaScript differs from pow of C where an operand is NaN or infinite; the runtime function gives what C gives.
        [CS2X.Native("cs2x_math_pow")]
        public static extern double Pow(double x, double y);

        [CS2X.Native("Math.sin($0)")]
        public static extern double Sin(double a);

        [CS2X.Native("Math.cos($0)")]
        public static extern double Cos(double d);

        public static int Abs(int value) { return value < 0 ? -value : value; }
        public static long Abs(long value) { return value < 0 ? -value : value; }
        public static float Abs(float value) { return value < 0 ? -value : value; }
        public static double Abs(double value) { return value < 0 ? -value : value; }

        public static int Min(int val1, int val2) { return val1 < val2 ? val1 : val2; }
        public static long Min(long val1, long val2) { return val1 < val2 ? val1 : val2; }
        public static float Min(float val1, float val2) { return val1 < val2 ? val1 : val2; }
        public static double Min(double val1, double val2) { return val1 < val2 ? val1 : val2; }

        public static int Max(int val1, int val2) { return val1 > val2 ? val1 : val2; }
        public static long Max(long val1, long val2) { return val1 > val2 ? val1 : val2; }
        public static float Max(float val1, float val2) { return val1 > val2 ? val1 : val2; }
        public static double Max(double val1, double val2) { return val1 > val2 ? val1 : val2; }
    }
}
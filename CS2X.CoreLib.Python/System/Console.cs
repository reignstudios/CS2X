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
    /// The collector of a Python program is the one of Python: reference counts, which free an
    /// object the moment nothing refers to it, and a collector for objects that refer to
    /// themselves. What Python can really do, it does:
    ///
    ///   - Collect runs the collector of cycles (gc.collect());
    ///   - CollectionCount is the number of collections that collector has made, on Python 3.
    ///     Python 2.7 keeps no such number: 0;
    ///   - GetTotalMemory is 0: Python does not say how much memory is in use.
    ///
    /// No method of this class throws. Where a method returns a number Python cannot give, it
    /// is silent, and a debug build ("cs2x --debug") writes one warning to standard error the
    /// first time it is called.
    /// </summary>
    public static class GC
    {
        [CS2X.Native("cs2x_gc_collect")]
        public static extern void Collect();

        [CS2X.Native("cs2x_gc_get_total_memory")]
        public static extern long GetTotalMemory(bool forceFullCollection);

        [CS2X.Native("cs2x_gc_collection_count")]
        public static extern int CollectionCount(int generation);
    }

    /// <summary>
    /// The functions of Python's math module, as they are. Where C# gives NaN or an infinity and
    /// Python raises an error instead (the square root of a negative number, a power that is
    /// too large), the error of Python stands: guarding every call would slow all of them down
    /// for a case that is rare (AGENTS.md, "Python target").
    /// </summary>
    public static class Math
    {
        public const double PI = 3.14159265358979323846;
        public const double E = 2.7182818284590452354;

        [CS2X.Native("cs2x_sqrt($0)")]
        public static extern double Sqrt(double d);

        [CS2X.Native("cs2x_floor")]
        public static extern double Floor(double d);

        [CS2X.Native("cs2x_ceil")]
        public static extern double Ceiling(double a);

        [CS2X.Native("cs2x_pow($0, $1)")]
        public static extern double Pow(double x, double y);

        [CS2X.Native("cs2x_sin($0)")]
        public static extern double Sin(double a);

        [CS2X.Native("cs2x_cos($0)")]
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
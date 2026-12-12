namespace System
{
    public static class Console
    {
        [CS2X.Native("cs2x.runtime.Console.write")]
        public static extern void Write(string value);

        [CS2X.Native("cs2x.runtime.Console.writeLine")]
        public static extern void WriteLine(string value);

        [CS2X.Native("cs2x.runtime.Console.errorWriteLine")]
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
        [CS2X.Native("cs2x.runtime.Console.exit")]
        public static extern void Exit(int exitCode);
    }

    /// <summary>
    /// The collector of a Java program is the one of the Java virtual machine. What Java can
    /// really do, it does:
    ///
    ///   - Collect asks the virtual machine for a collection (System.gc());
    ///   - GetTotalMemory is the memory in use on the heap, after a collection when one is asked for;
    ///   - CollectionCount is the number of collections the virtual machine has made. It has no
    ///     generations a program can name, so the number is the same for every generation.
    ///
    /// No method of this class throws.
    /// </summary>
    public static class GC
    {
        [CS2X.Native("cs2x.runtime.Memory.collect")]
        public static extern void Collect();

        [CS2X.Native("cs2x.runtime.Memory.totalMemory")]
        public static extern long GetTotalMemory(bool forceFullCollection);

        [CS2X.Native("cs2x.runtime.Memory.collectionCount")]
        public static extern int CollectionCount(int generation);
    }

    public static class Math
    {
        public const double PI = 3.14159265358979323846;
        public const double E = 2.7182818284590452354;

        [CS2X.Native("java.lang.Math.sqrt($0)")]
        public static extern double Sqrt(double d);

        [CS2X.Native("java.lang.Math.floor($0)")]
        public static extern double Floor(double d);

        [CS2X.Native("java.lang.Math.ceil($0)")]
        public static extern double Ceiling(double a);

        // Math.pow of Java differs from pow of C where an operand is NaN or infinite; the runtime method gives what C gives.
        [CS2X.Native("cs2x.runtime.Numbers.pow")]
        public static extern double Pow(double x, double y);

        [CS2X.Native("java.lang.StrictMath.sin($0)")]
        public static extern double Sin(double a);

        [CS2X.Native("java.lang.StrictMath.cos($0)")]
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
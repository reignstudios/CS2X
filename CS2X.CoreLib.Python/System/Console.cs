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

        /// <summary>
        /// True once the host of a program that was built as a library has asked it to end
        /// (CS2X_Shutdown): the program then ends itself, by returning from Main. Always
        /// false in a program that was built as an executable, where nothing sets the flag
        /// (cs2x_shutdown of the runtime).
        /// </summary>
        [CS2X.Native("cs2x_shutdown[0]")]
        public static extern bool HasShutdownStarted { get; }

        /// <summary>
        /// How many logical processors Python says the machine has, asked at each call
        /// (os.cpu_count() on Python 3, multiprocessing.cpu_count() on Python 2.7); 1 where
        /// Python does not say. Unlike .NET it is not made smaller by the processors the
        /// program is bound to or by the limit of a container.
        /// </summary>
        public static int ProcessorCount { get { return GetProcessorCount(); } }

        [CS2X.Native("cs2x_processor_count")]
        private static extern int GetProcessorCount();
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

        // Clamp: the value, or the bound it is beyond. A NaN stays a NaN, as in .NET. That min is
        // not above max is checked only with --argument-checks (.NET: ArgumentException).
        public static byte Clamp(byte value, byte min, byte max)
        {
#if CS2X_ARGUMENT_CHECKS
            if (min > max) ThrowMinAboveMax();
#endif
            return value < min ? min : value > max ? max : value;
        }

        public static sbyte Clamp(sbyte value, sbyte min, sbyte max)
        {
#if CS2X_ARGUMENT_CHECKS
            if (min > max) ThrowMinAboveMax();
#endif
            return value < min ? min : value > max ? max : value;
        }

        public static short Clamp(short value, short min, short max)
        {
#if CS2X_ARGUMENT_CHECKS
            if (min > max) ThrowMinAboveMax();
#endif
            return value < min ? min : value > max ? max : value;
        }

        public static ushort Clamp(ushort value, ushort min, ushort max)
        {
#if CS2X_ARGUMENT_CHECKS
            if (min > max) ThrowMinAboveMax();
#endif
            return value < min ? min : value > max ? max : value;
        }

        public static int Clamp(int value, int min, int max)
        {
#if CS2X_ARGUMENT_CHECKS
            if (min > max) ThrowMinAboveMax();
#endif
            return value < min ? min : value > max ? max : value;
        }

        public static uint Clamp(uint value, uint min, uint max)
        {
#if CS2X_ARGUMENT_CHECKS
            if (min > max) ThrowMinAboveMax();
#endif
            return value < min ? min : value > max ? max : value;
        }

        public static long Clamp(long value, long min, long max)
        {
#if CS2X_ARGUMENT_CHECKS
            if (min > max) ThrowMinAboveMax();
#endif
            return value < min ? min : value > max ? max : value;
        }

        public static ulong Clamp(ulong value, ulong min, ulong max)
        {
#if CS2X_ARGUMENT_CHECKS
            if (min > max) ThrowMinAboveMax();
#endif
            return value < min ? min : value > max ? max : value;
        }

        public static float Clamp(float value, float min, float max)
        {
#if CS2X_ARGUMENT_CHECKS
            if (min > max) ThrowMinAboveMax();
#endif
            return value < min ? min : value > max ? max : value;
        }

        public static double Clamp(double value, double min, double max)
        {
#if CS2X_ARGUMENT_CHECKS
            if (min > max) ThrowMinAboveMax();
#endif
            return value < min ? min : value > max ? max : value;
        }

#if CS2X_ARGUMENT_CHECKS
        private static void ThrowMinAboveMax()
        {
            CS2X.ArgumentChecks.Failed();
            throw new ArgumentException("'min' cannot be greater than 'max'.");
        }
#endif

        /// <summary>
        /// The whole number nearest to the value; a value halfway between two goes to the even
        /// one, as in .NET. It is made of Floor: the difference between a value and its floor
        /// is exact, so the halfway case is found exactly.
        /// </summary>
        public static double Round(double a)
        {
            double whole = Floor(a);
            double rest = a - whole;
            if (rest > 0.5 || (rest == 0.5 && Floor(whole * 0.5) * 2.0 != whole)) whole += 1.0;
            // A value from -0.5 up to zero rounds to the zero with the sign, as in .NET.
            return whole == 0.0 && a < 0.0 ? -0.0 : whole;
        }

        /// <summary>
        /// The value with that many digits after the decimal point, 0 to 15, computed as .NET
        /// computes it: the value times a power of ten, rounded (a value halfway goes to the
        /// even one) and divided again. A number of digits outside 0 to 15 is checked only
        /// with --argument-checks.
        /// </summary>
        public static double Round(double value, int digits)
        {
#if CS2X_ARGUMENT_CHECKS
            if (digits < 0 || digits > 15)
            {
                CS2X.ArgumentChecks.Failed();
                throw new ArgumentOutOfRangeException("digits");
            }
#endif
            if (Abs(value) < 1e16)
            {
                // A power of ten up to the fifteenth is an exact double, and so is each product on the way to it.
                double power = 1.0;
                for (int i = 0; i < digits; i++) power *= 10.0;
                value = Round(value * power) / power;
            }
            return value;
        }
    }
}
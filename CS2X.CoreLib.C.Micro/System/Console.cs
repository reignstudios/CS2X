namespace System
{
    /// <summary>
    /// Console output. The text of a number is made, written and freed here, so that a program
    /// prints a value without a string of its own.
    /// </summary>
    public static class Console
    {
        [CS2X.Native("cs2x_console_write")]
        public static extern void Write(string value);

        [CS2X.Native("cs2x_console_write_line")]
        public static extern void WriteLine(string value);

        [CS2X.Native("cs2x_console_error_write")]
        internal static extern void WriteError(string value);

        [CS2X.Native("cs2x_console_error_write_line")]
        internal static extern void WriteErrorLine(string value);

        public static void WriteLine()
        {
            WriteLine((string)null);
        }

        public static void Write(bool value) { Write(value ? "True" : "False"); }
        public static void Write(char value) { string text = value.ToString(); Write(text); GC.Free(text); }
        public static void Write(int value) { string text = value.ToString(); Write(text); GC.Free(text); }
        public static void Write(uint value) { string text = value.ToString(); Write(text); GC.Free(text); }
        public static void Write(long value) { string text = value.ToString(); Write(text); GC.Free(text); }
        public static void Write(ulong value) { string text = value.ToString(); Write(text); GC.Free(text); }
        public static void Write(float value) { string text = value.ToString(); Write(text); GC.Free(text); }
        public static void Write(double value) { string text = value.ToString(); Write(text); GC.Free(text); }

        public static void Write(object value)
        {
            if (value == null) return;
            string text = value.ToString();
            Write(text);
            GC.Free(text);
        }

        public static void WriteLine(bool value) { WriteLine(value ? "True" : "False"); }
        public static void WriteLine(char value) { string text = value.ToString(); WriteLine(text); GC.Free(text); }
        public static void WriteLine(int value) { string text = value.ToString(); WriteLine(text); GC.Free(text); }
        public static void WriteLine(uint value) { string text = value.ToString(); WriteLine(text); GC.Free(text); }
        public static void WriteLine(long value) { string text = value.ToString(); WriteLine(text); GC.Free(text); }
        public static void WriteLine(ulong value) { string text = value.ToString(); WriteLine(text); GC.Free(text); }
        public static void WriteLine(float value) { string text = value.ToString(); WriteLine(text); GC.Free(text); }
        public static void WriteLine(double value) { string text = value.ToString(); WriteLine(text); GC.Free(text); }

        public static void WriteLine(object value)
        {
            if (value == null)
            {
                WriteLine();
                return;
            }
            string text = value.ToString();
            WriteLine(text);
            GC.Free(text);
        }
    }

    public static class Environment
    {
        [CS2X.Native("cs2x_environment_exit")]
        public static extern void Exit(int exitCode);

        /// <summary>
        /// True once the host of a program that was built as a library has asked it to end
        /// (CS2X_Shutdown): the program then ends itself, by returning from Main. Always
        /// false in a program that was built as an executable.
        /// </summary>
        public static extern bool HasShutdownStarted { [CS2X.Native("cs2x_shutdown_started")] get; }
    }

    /// <summary>
    /// The memory of a program of the Micro runtime. There is no garbage collector: an object is
    /// allocated with the C library where the program makes it, and it lives until the program
    /// frees it here.
    /// </summary>
    public static class GC
    {
        /// <summary>
        /// Frees an object, an array, a string or a delegate. Null is allowed and does nothing,
        /// and so is a string literal, which is static data of the program and is left alone: a
        /// string may be freed without knowing where it came from. Only the object itself is
        /// freed, not what its fields refer to. Nothing else is checked: the object must not be
        /// freed already and must not be used afterwards. Each of those is undefined behaviour,
        /// as with free in C.
        /// </summary>
        [CS2X.Native("cs2x_object_free")]
        public static extern void Free(object obj);

        /// <summary>How many objects the program has made and not freed yet.</summary>
        [CS2X.Native("cs2x_gc_live_objects")]
        public static extern int GetLiveObjectCount();
    }

    public static class Math
    {
        public const double PI = 3.14159265358979323846;
        public const double E = 2.7182818284590452354;

        [CS2X.Native("cs2x_math_sqrt")]
        public static extern double Sqrt(double d);

        [CS2X.Native("cs2x_math_floor")]
        public static extern double Floor(double d);

        [CS2X.Native("cs2x_math_ceiling")]
        public static extern double Ceiling(double a);

        [CS2X.Native("cs2x_math_pow")]
        public static extern double Pow(double x, double y);

        [CS2X.Native("cs2x_math_sin")]
        public static extern double Sin(double a);

        [CS2X.Native("cs2x_math_cos")]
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

        /// <summary>The whole number nearest to the value; a value halfway between two goes to the even one, as in .NET.</summary>
        [CS2X.Native("cs2x_math_round")]
        public static extern double Round(double a);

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

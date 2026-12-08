using System;

namespace CS2X
{
    /// <summary>
    /// Managed entry points the native runtime calls back into. CS2X always includes these methods in
    /// the generated program, whether or not the application references them.
    /// </summary>
    internal static class RuntimeHooks
    {
        private static void ThrowIndexOutOfRange()
        {
            throw new IndexOutOfRangeException();
        }

        private static void ThrowInvalidCast()
        {
            throw new InvalidCastException();
        }

        private static void ThrowNullReference()
        {
            throw new NullReferenceException();
        }

        private static void ThrowDivideByZero()
        {
            throw new DivideByZeroException();
        }

        private static void ThrowOverflow()
        {
            throw new OverflowException();
        }

        private static void UnhandledException(Exception exception)
        {
            Console.WriteErrorLine("Unhandled exception. " + exception.ToString());
        }
    }
}

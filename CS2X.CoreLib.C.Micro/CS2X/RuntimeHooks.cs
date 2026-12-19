using System;

namespace CS2X
{
    /// <summary>
    /// Managed entry points the native runtime calls back into. CS2X includes every method of this
    /// class in the generated program, whether or not the application references it.
    ///
    /// The methods that raise the exception of a failed run-time check are therefore conditional:
    /// each exists only in a build with an option whose checks raise that exception, so a default
    /// build, which has no checks, carries neither the method nor the exception class. The
    /// conditions name the same symbols the native runtime tests (cs2x_runtime.h) and must list
    /// every option under which the runtime or generated code calls the hook.
    /// </summary>
    internal static class RuntimeHooks
    {
        /// <summary>
        /// Frees an object the compiler owns: one an expression made and gave to no one
        /// ("Take(a + b)"). The compiler calls it after the expression. That this hook exists is
        /// what tells the compiler that the objects of this runtime are freed by hand.
        /// </summary>
        private static void FreeTemporary(object obj)
        {
            GC.Free(obj);
        }

#if CS2X_BOUNDS_CHECKS || CS2X_ARGUMENT_CHECKS
        private static void ThrowIndexOutOfRange()
        {
            throw new IndexOutOfRangeException();
        }
#endif

#if CS2X_CAST_CHECKS || CS2X_ARGUMENT_CHECKS
        private static void ThrowInvalidCast()
        {
            throw new InvalidCastException();
        }
#endif

#if CS2X_NULL_CHECKS || CS2X_ARGUMENT_CHECKS
        private static void ThrowNullReference()
        {
            throw new NullReferenceException();
        }
#endif

#if CS2X_ARITHMETIC_CHECKS
        private static void ThrowDivideByZero()
        {
            throw new DivideByZeroException();
        }
#endif

#if CS2X_ARITHMETIC_CHECKS || CS2X_BOUNDS_CHECKS
        private static void ThrowOverflow()
        {
            throw new OverflowException();
        }
#endif

        private static void UnhandledException(Exception exception)
        {
            string text = exception.ToString();
            Console.WriteError("Unhandled exception. ");
            Console.WriteErrorLine(text);
            GC.Free(text);
        }
    }
}

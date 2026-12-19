using System;

namespace CS2X
{
    /// <summary>
    /// On a method with a body that is only atomic while one thread runs at a time: the name of
    /// the native atomic operation that does the same. Where the threads of a program are real
    /// threads the target calls that operation in place of the body; everywhere else (a program
    /// that cannot start a thread, emulated threads) the body is used as it is written, which is
    /// the cheapest form there. The operation takes what the method takes and returns what it
    /// returns. Used by System.Threading.Interlocked and Volatile.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class NativeAtomicAttribute : Attribute
    {
        public NativeAtomicAttribute(string name)
        {
        }
    }
}

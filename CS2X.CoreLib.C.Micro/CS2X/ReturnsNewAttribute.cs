using System;

namespace CS2X
{
    /// <summary>
    /// Says that a method returns a new object, which its caller owns and has to free with
    /// GC.Free. The Micro runtime has no garbage collector, so a call of such a method is
    /// treated like "new": its result is the program's where it is stored, and where nothing
    /// takes it the compiler frees it after the expression. A method that returns a new object
    /// must have this attribute (CS2X1060). An override of a marked method is marked as well.
    ///
    /// It is a promise of the method, and nothing checks that the method keeps it: a marked
    /// method must never return an object that something else still refers to, or the caller
    /// frees an object that is in use.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class ReturnsNewAttribute : Attribute
    {
    }
}

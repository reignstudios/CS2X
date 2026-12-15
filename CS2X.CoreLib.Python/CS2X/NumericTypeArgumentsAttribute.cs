using System;

namespace CS2X
{
    /// <summary>
    /// On a generic type whose code computes with values of its type arguments
    /// (CS2X.Numeric&lt;T&gt;): the type arguments are primitive number types (sbyte, byte, short,
    /// ushort, int, uint, long, ulong, float, double). A use of the type with any other type
    /// argument is an error where the program is built (CS2X2001), whatever the program does
    /// with it. The vector types have it.
    /// </summary>
    [AttributeUsage(AttributeTargets.Struct | AttributeTargets.Class)]
    public sealed class NumericTypeArgumentsAttribute : Attribute
    {
    }
}

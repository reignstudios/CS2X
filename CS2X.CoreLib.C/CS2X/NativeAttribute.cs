using System;

namespace CS2X
{
    /// <summary>
    /// Binds a declaration to the hand-written native runtime of the target.
    ///  - On an extern method or accessor: the name of the native function that implements it.
    ///  - On an extern constructor: the native function that allocates and returns the instance.
    ///  - On a class: the native struct that provides its layout.
    ///  - On an auto-property or field of such a class: the member of the native struct.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Constructor
        | AttributeTargets.Property | AttributeTargets.Field)]
    public sealed class NativeAttribute : Attribute
    {
        public NativeAttribute(string name)
        {
        }
    }
}

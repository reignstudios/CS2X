using System;

namespace CS2X
{
    /// <summary>
    /// On a type of the core library whose code is in native runtime files of their own: the
    /// name of the feature those files have in the project file of the core library
    /// (Feature="name"). A program gets the files when it uses the type, and only then, so a
    /// program that does not is generated exactly as if the type did not exist.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
    public sealed class NativeFeatureAttribute : Attribute
    {
        public NativeFeatureAttribute(string name)
        {
        }
    }
}

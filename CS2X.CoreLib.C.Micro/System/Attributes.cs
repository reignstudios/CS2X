namespace System
{
    public abstract class Attribute
    {
        protected Attribute()
        {
        }
    }

    [Flags]
    public enum AttributeTargets
    {
        Assembly = 0x0001,
        Module = 0x0002,
        Class = 0x0004,
        Struct = 0x0008,
        Enum = 0x0010,
        Constructor = 0x0020,
        Method = 0x0040,
        Property = 0x0080,
        Field = 0x0100,
        Event = 0x0200,
        Interface = 0x0400,
        Parameter = 0x0800,
        Delegate = 0x1000,
        ReturnValue = 0x2000,
        GenericParameter = 0x4000,
        All = 0x7FFF
    }

    [AttributeUsage(AttributeTargets.Class)]
    public sealed class AttributeUsageAttribute : Attribute
    {
        public AttributeUsageAttribute(AttributeTargets validOn)
        {
        }

        public bool AllowMultiple { get; set; }
        public bool Inherited { get; set; }
    }

    [AttributeUsage(AttributeTargets.Enum)]
    public sealed class FlagsAttribute : Attribute
    {
    }

    [AttributeUsage(AttributeTargets.All)]
    public sealed class ObsoleteAttribute : Attribute
    {
        public ObsoleteAttribute()
        {
        }

        public ObsoleteAttribute(string message)
        {
        }

        public ObsoleteAttribute(string message, bool error)
        {
        }
    }

    [AttributeUsage(AttributeTargets.Parameter)]
    public sealed class ParamArrayAttribute : Attribute
    {
    }

    /// <summary>
    /// On a static field: every thread has its own copy, which starts as zero / null on each
    /// thread. An initializer, as in .NET, only sets the copy of one thread; in CS2X a constant
    /// one sets the copy of the main thread. In a program that cannot start a thread the field
    /// is an ordinary static.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, Inherited = false)]
    public class ThreadStaticAttribute : Attribute
    {
    }
}

namespace System.Reflection
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface)]
    public sealed class DefaultMemberAttribute : Attribute
    {
        public DefaultMemberAttribute(string memberName)
        {
        }
    }
}

namespace System.Runtime.CompilerServices
{
    /// <summary>What the C# compiler marks a volatile field with.</summary>
    public static class IsVolatile
    {
    }

    [AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Method)]
    public sealed class ExtensionAttribute : Attribute
    {
    }

    [AttributeUsage(AttributeTargets.All)]
    public sealed class CompilerGeneratedAttribute : Attribute
    {
    }

    [AttributeUsage(AttributeTargets.Property)]
    public sealed class IndexerNameAttribute : Attribute
    {
        public IndexerNameAttribute(string indexerName)
        {
        }
    }

    /// <summary>
    /// Accepted so that code shared with .NET compiles, and ignored. In .NET this attribute turns off
    /// the zeroing of locals for one module, type or method. In CS2X stack nulling is off unless the
    /// whole build turns it on (cs2x --stack-nulling), which no project, type or method can change.
    /// </summary>
    [AttributeUsage(AttributeTargets.Module | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface
        | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Event, Inherited = false)]
    public sealed class SkipLocalsInitAttribute : Attribute
    {
    }

    /// <summary>
    /// What a method asks of the compiler that makes its machine code, the values of .NET that
    /// are wishes: they change nothing a program computes. The values of .NET that change what
    /// a method is (Synchronized, InternalCall, ForwardRef, PreserveSig, Unmanaged) are not
    /// here, so a program that names one does not compile.
    /// </summary>
    [Flags]
    public enum MethodImplOptions
    {
        NoInlining = 0x0008,
        NoOptimization = 0x0040,
        AggressiveInlining = 0x0100,
        AggressiveOptimization = 0x0200
    }

    /// <summary>
    /// [MethodImpl(MethodImplOptions.AggressiveInlining)] on a method is passed on to the C
    /// compiler as the "inline" of C99, on the functions of single-file output
    /// (CS2X_AGGRESSIVE_INLINING in cs2x_runtime.h). It is a hint there, as it is in .NET: the C
    /// compiler weighs the function as one its author wants inlined and still decides by itself.
    /// A compiler in C89 mode, and multi-file output, get nothing. The other values are
    /// accepted so that code shared with .NET compiles, and ignored.
    /// </summary>
    [AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method, Inherited = false)]
    public sealed class MethodImplAttribute : Attribute
    {
        public MethodImplAttribute()
        {
        }

        public MethodImplAttribute(MethodImplOptions methodImplOptions)
        {
        }
    }
}

namespace System.Collections
{
    // The C# compiler requires these members to exist before it accepts any foreach statement.
    // CS2X lowers foreach over arrays and strings to an index loop and does not use them, and
    // a program cannot: non-generic collections are not supported (System.Collections.Generic).
    public interface IEnumerator
    {
        object Current { get; }
        bool MoveNext();
        void Reset();
    }

    public interface IEnumerable
    {
        IEnumerator GetEnumerator();
    }
}

namespace System.Runtime.InteropServices
{
    /// <summary>
    /// Marks a static method that the program of a host calls when this program is built as a
    /// library ("cs2x --output-type library" or "library-source"). The method is exported under
    /// the name <see cref="EntryPoint"/> gives it, and a method without that name is not
    /// exported. Its parameters and what it returns are numbers, bool, char, enums and structs
    /// of those: the host has to know the signature, and no header is written for it.
    ///
    /// Unlike .NET there is no CallConvs: the calling convention is the one of C on the
    /// platform. C# code cannot call such a method, as in .NET.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, Inherited = false)]
    public sealed class UnmanagedCallersOnlyAttribute : Attribute
    {
        public string EntryPoint;
    }
}

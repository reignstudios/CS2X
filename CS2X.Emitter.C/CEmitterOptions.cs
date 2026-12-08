using CS2X.Core.Targets;

namespace CS2X.Emitter.C;

public enum COutputMode
{
    /// <summary>One self-contained .c file: generated code plus the native runtime.</summary>
    SingleFile,

    /// <summary>One header plus several .c files, and the native runtime as separate files.</summary>
    MultipleFiles
}

public sealed class CEmitterOptions
{
    public COutputMode OutputMode { get; set; } = COutputMode.SingleFile;

    /// <summary>Name of the garbage collector adapter to use. Phase 1 supports only "boehm".</summary>
    public string GarbageCollector { get; set; } = "boehm";

    /// <summary>
    /// The platform the program is built for ("cs2x --target"). Null means the machine CS2X runs
    /// on (<see cref="TargetCatalog.Host"/>). What the C emitter makes of a target is in
    /// <see cref="CTargetSettings"/>.
    /// </summary>
    public Target? Target { get; set; }

    // Performance and size options (AGENTS.md). Maximum performance is the default: a program is
    // built without any check whose only purpose is to raise a C# exception, and what such a check
    // would have caught is undefined behaviour, as in C. Every option below is off by default and
    // can only be turned on. Each is one switch for the whole build: it covers the code of every
    // project, the core library included, and is deliberately not read from project files.
    // User-written throw, try, catch and finally work in every build.

    /// <summary>
    /// Check references before they are used (a field, an array element, a call, a delegate,
    /// unboxing, "throw null"), so a null reference raises NullReferenceException.
    /// </summary>
    public bool NullChecks { get; set; }

    /// <summary>
    /// Check the index of array element access and string indexing, so an index outside the array
    /// or string raises IndexOutOfRangeException, and the length of a new array, so a negative
    /// length raises OverflowException.
    /// </summary>
    public bool BoundsChecks { get; set; }

    /// <summary>
    /// Check casts to a class and unboxing, so a cast the object does not satisfy raises
    /// InvalidCastException. The operators "is" and "as" test the type in every build.
    /// </summary>
    public bool CastChecks { get; set; }

    /// <summary>
    /// Check integer division and remainder: dividing by zero raises DivideByZeroException and
    /// dividing the smallest integer by -1 raises OverflowException. Without it the C operators
    /// are used directly.
    /// </summary>
    public bool ArithmeticChecks { get; set; }

    /// <summary>
    /// Make library routines validate their arguments: Substring, Array.Copy, the String
    /// constructors, and null arguments of String.Format and the Parse methods.
    /// </summary>
    public bool ArgumentChecks { get; set; }

    /// <summary>
    /// Start every local variable and temporary of a generated function as zero / null, as .NET
    /// does. By default they start uninitialized; C# only reads a local after assigning it, so
    /// program behaviour does not change. [SkipLocalsInit] in source (the per-module switch of
    /// .NET) is accepted but has no effect either way.
    /// </summary>
    public bool StackNulling { get; set; }

    /// <summary>Turns every check on: what "cs2x --checks" does. Stack nulling is not a check and is left alone.</summary>
    public void EnableAllChecks()
    {
        NullChecks = true;
        BoundsChecks = true;
        CastChecks = true;
        ArithmeticChecks = true;
        ArgumentChecks = true;
    }
}

/// <summary>The files an emit produced.</summary>
public sealed class CEmitResult
{
    public CEmitResult(string outputDirectory, string programName, string garbageCollector, CTargetSettings target)
    {
        OutputDirectory = outputDirectory;
        ProgramName = programName;
        GarbageCollector = garbageCollector;
        Target = target;
    }

    /// <summary>The platform the program was emitted for, with what the C emitter decided for it.</summary>
    public CTargetSettings Target { get; }

    public string OutputDirectory { get; }
    public string ProgramName { get; }
    public string GarbageCollector { get; }

    /// <summary>The C translation units to compile, as full paths.</summary>
    public List<string> SourceFiles { get; } = new();

    /// <summary>Headers written next to the sources, as full paths.</summary>
    public List<string> HeaderFiles { get; } = new();

    /// <summary>
    /// Preprocessor symbols every translation unit must be compiled with: the garbage collector and
    /// the build-wide options that are on. The macros of the target are in <see cref="Target"/>.
    /// </summary>
    public List<string> Defines { get; } = new();
}

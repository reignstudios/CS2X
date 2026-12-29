using CS2X.Core.Platforms;
using CS2X.Core.Targets;

namespace CS2X.Emitter.Python;

public sealed class PythonEmitterOptions
{
    /// <summary>
    /// The platform the program is built for ("cs2x --platform"): a system. Null means the
    /// machine that builds (<see cref="PlatformCatalog.Host"/>), as for the C target.
    /// </summary>
    public Platform? Platform { get; set; }

    /// <summary>
    /// The version of Python the program is written in ("cs2x --compiler cpython-2.7"). Null means the one of the
    /// Python target (<see cref="PythonCompiler.DefaultStandard"/>): Python 3.
    /// </summary>
    public PythonStandard? Standard { get; set; }

    /// <summary>
    /// A debug build ("cs2x --debug"): the program says once, on standard error, when it calls
    /// something that Python cannot answer (GC.GetTotalMemory).
    /// </summary>
    public bool Debug { get; set; }

    /// <summary>
    /// The program is written as a library ("cs2x --output-type library" or "library-source",
    /// which are the same for this target): the file is a module of Python that starts nothing
    /// when it is loaded. It has CS2X_Main, which the program of a host calls to run the
    /// program, CS2X_Shutdown, and the methods the program exports (PythonEmitter.Library.cs).
    /// </summary>
    public bool Library { get; set; }

    // Performance and size options (AGENTS.md). As for every target, maximum performance is the
    // default: a program is built without any check whose only purpose is to raise a C# exception.
    // Each option is one switch for the whole build, the core library included.

    /// <summary>Check references before they are used, so a null reference raises NullReferenceException.</summary>
    public bool NullChecks { get; set; }

    /// <summary>Check the index of array element access and string indexing, and the length of a new array.</summary>
    public bool BoundsChecks { get; set; }

    /// <summary>Check casts to a class, so a cast the object does not satisfy raises InvalidCastException.</summary>
    public bool CastChecks { get; set; }

    /// <summary>Check integer division and remainder (DivideByZeroException, OverflowException).</summary>
    public bool ArithmeticChecks { get; set; }

    /// <summary>Make library routines validate their arguments.</summary>
    public bool ArgumentChecks { get; set; }

    /// <summary>Accepted for every target. A Python local has no value before it is assigned, so nothing changes.</summary>
    public bool StackNulling { get; set; }

    /// <summary>Turns every check on: what "cs2x --checks" does.</summary>
    public void EnableAllChecks()
    {
        NullChecks = true;
        BoundsChecks = true;
        CastChecks = true;
        ArithmeticChecks = true;
        ArgumentChecks = true;
    }
}

/// <summary>The file an emit produced.</summary>
public sealed class PythonEmitResult
{
    public PythonEmitResult(string outputDirectory, string programName, Platform platform, PythonStandard standard, string scriptFile)
    {
        OutputDirectory = outputDirectory;
        ProgramName = programName;
        Platform = platform;
        Standard = standard;
        ScriptFile = scriptFile;
    }

    public string OutputDirectory { get; }
    public string ProgramName { get; }

    /// <summary>The platform the program was emitted for.</summary>
    public Platform Platform { get; }

    /// <summary>The version of Python the program is written in.</summary>
    public PythonStandard Standard { get; }

    /// <summary>The program: one Python file, as a full path. It runs with "python file".</summary>
    public string ScriptFile { get; }
}

public sealed class PythonEmitException : Exception
{
    public PythonEmitException(string message) : base(message)
    {
    }
}

using CS2X.Core.Platforms;

namespace CS2X.Emitter.Java;

public sealed class JavaEmitterOptions
{
    /// <summary>
    /// The platform the program is built for ("cs2x --platform"). Null means the platform of the
    /// Java target (<see cref="JavaCompiler.DefaultPlatform"/>).
    /// </summary>
    public Platform? Platform { get; set; }

    /// <summary>
    /// A debug build ("cs2x --debug"): the classes are compiled with debug information, and an
    /// exception of the program records the stack it was made on.
    /// </summary>
    public bool Debug { get; set; }

    // Performance and size options (AGENTS.md). As for every target, a program is built without
    // any check whose only purpose is to raise a C# exception. Each option is one switch for the
    // whole build, the core library included.

    /// <summary>Check references before they are used, so a null reference raises NullReferenceException.</summary>
    public bool NullChecks { get; set; }

    /// <summary>Check the index of array element access and string indexing, and the length of a new array.</summary>
    public bool BoundsChecks { get; set; }

    /// <summary>Check casts to a class and unboxing, so a cast the object does not satisfy raises InvalidCastException.</summary>
    public bool CastChecks { get; set; }

    /// <summary>Check integer division and remainder (DivideByZeroException, OverflowException).</summary>
    public bool ArithmeticChecks { get; set; }

    /// <summary>Make library routines validate their arguments.</summary>
    public bool ArgumentChecks { get; set; }

    /// <summary>
    /// Start every local variable as zero / null, as .NET does. Java requires that of every
    /// variable, so the option changes nothing on this target.
    /// </summary>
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

/// <summary>The files an emit produced.</summary>
public sealed class JavaEmitResult
{
    public JavaEmitResult(string outputDirectory, string programName, JavaPlatform platform, string sourceDirectory, IReadOnlyList<string> sourceFiles)
    {
        OutputDirectory = outputDirectory;
        ProgramName = programName;
        Platform = platform;
        SourceDirectory = sourceDirectory;
        SourceFiles = sourceFiles;
    }

    public string OutputDirectory { get; }
    public string ProgramName { get; }

    /// <summary>The platform the program was emitted for.</summary>
    public JavaPlatform Platform { get; }

    /// <summary>The root of the source tree: a folder for each package below it.</summary>
    public string SourceDirectory { get; }

    /// <summary>Every .java file of the program, as full paths: one for each C# type, and the runtime.</summary>
    public IReadOnlyList<string> SourceFiles { get; }

    /// <summary>
    /// The file that lists the source files, each as a path from the output directory: the Java
    /// compiler reads it as its arguments, and the next emit into the folder reads it to remove
    /// the files this one wrote and that one does not.
    /// </summary>
    public string SourceList { get; init; } = "";

    /// <summary>True when the build keeps debug information.</summary>
    public bool Debug { get; set; }

    /// <summary>The class "java" starts.</summary>
    public string MainClass => JavaEmitter.MainClass;
}

public sealed class JavaEmitException : Exception
{
    public JavaEmitException(string message) : base(message)
    {
    }
}

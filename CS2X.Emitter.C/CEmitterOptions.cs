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
    /// Emit null checks on member access and calls so a null reference raises NullReferenceException
    /// instead of crashing the process.
    /// </summary>
    public bool NullChecks { get; set; } = true;
}

/// <summary>The files an emit produced.</summary>
public sealed class CEmitResult
{
    public CEmitResult(string outputDirectory, string programName, string garbageCollector)
    {
        OutputDirectory = outputDirectory;
        ProgramName = programName;
        GarbageCollector = garbageCollector;
    }

    public string OutputDirectory { get; }
    public string ProgramName { get; }
    public string GarbageCollector { get; }

    /// <summary>The C translation units to compile, as full paths.</summary>
    public List<string> SourceFiles { get; } = new();

    /// <summary>Headers written next to the sources, as full paths.</summary>
    public List<string> HeaderFiles { get; } = new();

    /// <summary>Preprocessor symbols every translation unit must be compiled with.</summary>
    public List<string> Defines { get; } = new();
}

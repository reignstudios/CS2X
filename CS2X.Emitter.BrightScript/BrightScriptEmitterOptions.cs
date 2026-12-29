using CS2X.Core.Platforms;

namespace CS2X.Emitter.BrightScript;

public sealed class BrightScriptEmitterOptions
{
    /// <summary>
    /// The platform the program is built for ("cs2x --platform"). Null means the default
    /// platform of the BrightScript target (<see cref="BrightScriptCompiler.DefaultPlatform"/>): Roku OS 11.5.
    /// </summary>
    public Platform? Platform { get; set; }

    /// <summary>
    /// A debug build ("cs2x --debug"): the program says once, on the debug console, when it calls
    /// something that BrightScript cannot answer (GC.GetTotalMemory).
    /// </summary>
    public bool Debug { get; set; }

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

    /// <summary>Accepted for every target. A BrightScript local has no value before it is assigned, so nothing changes.</summary>
    public bool StackNulling { get; set; }

    /// <summary>
    /// Build the program without try, catch and throw ("cs2x --no-try-catch"), as a platform
    /// before Roku OS 9.4 is always built (<see cref="BrightScriptEmitter.WritesTryCatch"/>):
    /// no catch clause is entered, the code of a finally block and the Dispose of a using
    /// statement still run on every way out that is no error, and something thrown reports
    /// itself and ends the program.
    /// </summary>
    public bool NoTryCatch { get; set; }

    /// <summary>
    /// Not an option of cs2x; the tests of CS2X set it. The threads of the program do not take
    /// turns by the clock: a time slice is one yield check, and time is a count. The program
    /// then runs the same way every time (Native/cs2x_threads.brs).
    /// </summary>
    public bool DeterministicThreads { get; set; }

    /// <summary>
    /// Not an option of cs2x; the tests of CS2X set it. How many loop rounds a function counts
    /// between two yield checks; 0 is the default (<see cref="BrightScriptEmitter.DefaultYieldInterval"/>).
    /// With 1 and <see cref="DeterministicThreads"/> a thread that waits to begin does so at the
    /// next loop round of the running thread.
    /// </summary>
    public int YieldInterval { get; set; }

    /// <summary>
    /// The program is written as a library ("cs2x --output-type library-source"): one
    /// BrightScript file without the Main of a channel, with CS2X_Main, CS2X_Shutdown and the
    /// methods the program exports as its functions (BrightScriptEmitter.Library.cs). A host
    /// puts the file into the folder "source" of its own channel; no manifest and no package
    /// are written.
    /// </summary>
    public bool Library { get; set; }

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

/// <summary>The channel an emit produced.</summary>
public sealed class BrightScriptEmitResult
{
    public BrightScriptEmitResult(string outputDirectory, string programName, RokuPlatform platform, string scriptFile, string? manifestFile, string? packageFile)
    {
        OutputDirectory = outputDirectory;
        ProgramName = programName;
        Platform = platform;
        ScriptFile = scriptFile;
        ManifestFile = manifestFile;
        PackageFile = packageFile;
    }

    /// <summary>The folder of the channel: it has the manifest and the folder "source".</summary>
    public string OutputDirectory { get; }
    public string ProgramName { get; }

    /// <summary>The platform the program was emitted for.</summary>
    public RokuPlatform Platform { get; }

    /// <summary>The program: one BrightScript file, "source/[Project].brs", as a full path.</summary>
    public string ScriptFile { get; }

    /// <summary>The manifest of the channel, as a full path. A library has none: it is a file of the channel of its host.</summary>
    public string? ManifestFile { get; }

    /// <summary>The channel as one file, "[Project].zip": what is sideloaded onto a Roku device in developer mode. A library has none.</summary>
    public string? PackageFile { get; }
}

public sealed class BrightScriptEmitException : Exception
{
    public BrightScriptEmitException(string message) : base(message)
    {
    }
}

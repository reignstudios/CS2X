using CS2X.Core.Platforms;

namespace CS2X.Emitter.JS;

public sealed class JSEmitterOptions
{
    /// <summary>
    /// The platform the program is built for ("cs2x --platform"). Null means the general
    /// platform of the JS target (<see cref="JSCompiler.DefaultPlatform"/>): a program for any
    /// browser and node.js that has what it needs.
    /// </summary>
    public Platform? Platform { get; set; }

    /// <summary>
    /// The one engine the program is for, which "cs2x --compiler js-chrome-41" names, or null
    /// for a program for every engine that has the level of the platform ("cs2x --compiler js").
    /// </summary>
    public JSEngine? Engine { get; set; }

    /// <summary>
    /// The program is written as a library ("cs2x --output-type library-source"): the file
    /// starts nothing when it is loaded, and gives its host one object with CS2X_Main,
    /// CS2X_Shutdown and the methods the program exports (JSEmitter.Library.cs).
    /// </summary>
    public bool Library { get; set; }

    /// <summary>
    /// A debug build ("cs2x --debug"): the program says once, on standard error, when it calls
    /// something that does nothing on this target (GC.Collect).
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

    /// <summary>Start every local variable of a generated function as zero / null, as .NET does.</summary>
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
public sealed class JSEmitResult
{
    public JSEmitResult(string outputDirectory, string programName, JavaScriptPlatform platform, JSEngine? engine, string scriptFile)
    {
        OutputDirectory = outputDirectory;
        ProgramName = programName;
        Platform = platform;
        Engine = engine;
        ScriptFile = scriptFile;
    }

    public string OutputDirectory { get; }
    public string ProgramName { get; }

    /// <summary>The platform the program was emitted for.</summary>
    public JavaScriptPlatform Platform { get; }

    /// <summary>The one engine the program was emitted for, or null for a program for every engine of the platform.</summary>
    public JSEngine? Engine { get; }

    /// <summary>The program: one JavaScript file, as a full path. It runs with "node file" and loads with a script tag.</summary>
    public string ScriptFile { get; }

    /// <summary>The page written next to the script, which loads it and shows what it prints; a full path.</summary>
    public string? PageFile { get; set; }
}

public sealed class JSEmitException : Exception
{
    public JSEmitException(string message) : base(message)
    {
    }
}
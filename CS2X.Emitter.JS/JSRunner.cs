namespace CS2X.Emitter.JS;

/// <summary>
/// Runs an emitted JavaScript program with node.js: what "cs2x --run" and the tests do. A
/// browser runs the same file from the page that is written next to it.
///
/// node.js is looked for as the C emitter looks for it for asm.js and WebAssembly programs, in
/// code of its own (emitters share no source):
///
///   CS2X_NODE      the executable to use. When it is set, nothing else is looked at.
///   PATH           "node".
///   EMSDK_NODE     what an Emscripten SDK that was activated left in the environment.
/// </summary>
public static class JSRunner
{
    /// <summary>The environment variable that names the node.js executable.</summary>
    public const string NodeVariable = "CS2X_NODE";

    private static string? Setting(string name)
    {
        string? value = Environment.GetEnvironmentVariable(name);
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim().Trim('"');
    }

    /// <summary>The full path of node.js, or null when there is none.</summary>
    public static string? FindNode()
    {
        string? pinned = Setting(NodeVariable);
        if (pinned != null) return File.Exists(pinned) ? Path.GetFullPath(pinned) : null;

        string executable = OperatingSystem.IsWindows() ? "node.exe" : "node";
        foreach (string directory in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            try
            {
                string candidate = Path.Combine(directory.Trim().Trim('"'), executable);
                if (File.Exists(candidate)) return Path.GetFullPath(candidate);
            }
            catch (ArgumentException)
            {
                // An entry of PATH that is no path.
            }
        }

        return Setting("EMSDK_NODE") is string emsdk && File.Exists(emsdk) ? Path.GetFullPath(emsdk) : null;
    }

    /// <summary>Why there is no node.js, for a message.</summary>
    public static string MissingNodeMessage()
    {
        string? pinned = Setting(NodeVariable);
        return pinned != null
            ? $"{NodeVariable} is '{pinned}', which does not exist."
            : $"node.js was not found on PATH (set {NodeVariable} to its executable); it runs the program.";
    }

    /// <summary>
    /// Runs the program with node.js and returns what it printed and its exit code. Throws
    /// <see cref="JSEmitException"/> when there is no node.js.
    /// </summary>
    public static ProcessResult Run(JSEmitResult emit, IEnumerable<string>? arguments = null, TimeSpan? timeout = null, string? workingDirectory = null)
    {
        string node = FindNode() ?? throw new JSEmitException(MissingNodeMessage());
        var all = new List<string> { emit.ScriptFile };
        if (arguments != null) all.AddRange(arguments);
        return ProcessRunner.Run(node, all, workingDirectory ?? emit.OutputDirectory, null, timeout);
    }
}

using System.Globalization;
using System.Text;

namespace CS2X.Emitter.BrightScript;

/// <summary>
/// Runs an emitted BrightScript program on this machine: what "cs2x --run" and the tests do.
/// A BrightScript program runs on a Roku device, and Roku has no emulator that runs on a PC,
/// so the program runs in brs-node, the command line of the BrightScript Simulation Engine
/// (https://github.com/lvcabral/brs-engine), which is a node.js program.
///
/// node.js is looked for as the JavaScript emitter looks for it, in code of its own (emitters
/// share no source):
///
///   CS2X_NODE      the executable to use. When it is set, nothing else is looked at.
///   PATH           "node".
///   EMSDK_NODE     what an Emscripten SDK that was activated left in the environment.
///
/// brs-node is looked for in this order:
///
///   CS2X_BRS       its command line script (brs.cli.js), or a folder it was installed into
///                  with npm: [folder]\node_modules\brs-node, or [folder]\brs-node\node_modules\brs-node.
///                  When the variable is set, nothing else is looked at.
///   PATH           "brs-cli", which a global install of npm puts there; the script is next to it.
///
/// A Roku channel has no standard error, no exit code and no command line. The runtime of the
/// core library (cs2x_runtime.brs) gives a program all three when it runs here: it is started
/// with the deep-link parameter "cs2x", and then marks on its one output what C# wrote to
/// Console.Error and the exit code, and reads its arguments from the parameters after it. This
/// class takes the marks apart again. On a device a program has none of that: everything it
/// writes is on the debug console (port 8085), and it ends when Main returns.
/// </summary>
public static class BrightScriptRunner
{
    /// <summary>The environment variable that names the node.js executable.</summary>
    public const string NodeVariable = "CS2X_NODE";

    /// <summary>The environment variable that names brs-node: its script brs.cli.js, or the folder it was installed into.</summary>
    public const string SimulatorVariable = "CS2X_BRS";

    /// <summary>In the output of a program: the rest of the line was written to Console.Error.</summary>
    public const char ErrorMark = '\u001E';

    /// <summary>In the output of a program: the rest of the line is "exit=" and the exit code.</summary>
    public const char ExitMark = '\u001F';

    private static string? Setting(string name)
    {
        string? value = Environment.GetEnvironmentVariable(name);
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim().Trim('"');
    }

    private static IEnumerable<string> PathDirectories()
    {
        foreach (string directory in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            string trimmed = directory.Trim().Trim('"');
            if (trimmed.Length > 0) yield return trimmed;
        }
    }

    /// <summary>The full path of node.js, or null when there is none.</summary>
    public static string? FindNode()
    {
        string? pinned = Setting(NodeVariable);
        if (pinned != null) return File.Exists(pinned) ? Path.GetFullPath(pinned) : null;

        string executable = OperatingSystem.IsWindows() ? "node.exe" : "node";
        foreach (string directory in PathDirectories())
        {
            try
            {
                string candidate = Path.Combine(directory, executable);
                if (File.Exists(candidate)) return Path.GetFullPath(candidate);
            }
            catch (ArgumentException)
            {
                // An entry of PATH that is no path.
            }
        }

        return Setting("EMSDK_NODE") is string emsdk && File.Exists(emsdk) ? Path.GetFullPath(emsdk) : null;
    }

    private static readonly string Script = Path.Combine("node_modules", "brs-node", "bin", "brs.cli.js");

    /// <summary>The full path of the script of brs-node (brs.cli.js), or null when there is none.</summary>
    public static string? FindSimulator()
    {
        string? pinned = Setting(SimulatorVariable);
        if (pinned != null)
        {
            if (File.Exists(pinned)) return Path.GetFullPath(pinned);
            foreach (string candidate in new[] { Path.Combine(pinned, Script), Path.Combine(pinned, "brs-node", Script) })
            {
                if (File.Exists(candidate)) return Path.GetFullPath(candidate);
            }
            return null;
        }

        foreach (string directory in PathDirectories())
        {
            try
            {
                if (!File.Exists(Path.Combine(directory, "brs-cli")) && !File.Exists(Path.Combine(directory, "brs-cli.cmd"))) continue;
                foreach (string candidate in new[] { Path.Combine(directory, Script), Path.Combine(directory, "..", "lib", Script) })
                {
                    if (File.Exists(candidate)) return Path.GetFullPath(candidate);
                }
            }
            catch (ArgumentException)
            {
                // An entry of PATH that is no path.
            }
        }
        return null;
    }

    /// <summary>True when this machine can run a BrightScript program.</summary>
    public static bool CanRun => FindNode() != null && FindSimulator() != null;

    /// <summary>Why a program cannot run here, for a message. Null when it can.</summary>
    public static string? MissingMessage()
    {
        if (FindNode() == null)
        {
            string? pinned = Setting(NodeVariable);
            return pinned != null
                ? $"{NodeVariable} is '{pinned}', which does not exist."
                : $"node.js was not found on PATH (set {NodeVariable} to its executable); it runs brs-node, which runs the program.";
        }
        if (FindSimulator() == null)
        {
            string? pinned = Setting(SimulatorVariable);
            return pinned != null
                ? $"{SimulatorVariable} is '{pinned}', which has no brs-node (the variable names its script brs.cli.js, or the folder 'npm install --prefix [folder] brs-node' installed it into)."
                : $"brs-node was not found (set {SimulatorVariable} to its script brs.cli.js, or to the folder 'npm install --prefix [folder] brs-node' installed it into); " +
                  "it runs the program on this machine. A Roku device runs the channel itself: sideload the .zip file.";
        }
        return null;
    }

    /// <summary>
    /// The deep-link parameters a program is started with: "cs2x", which tells the runtime that
    /// this class reads its output, and the arguments of the program. A parameter cannot have
    /// every character, so an argument is written as the numbers of its characters (UTF-16),
    /// four hexadecimal digits each.
    /// </summary>
    private static string DeepLink(IEnumerable<string>? arguments)
    {
        var builder = new StringBuilder("cs2x=1");
        int index = 0;
        foreach (string argument in arguments ?? Array.Empty<string>())
        {
            builder.Append(",cs2x_a").Append(index++.ToString(CultureInfo.InvariantCulture)).Append("=x");
            foreach (char c in argument) builder.Append(((int)c).ToString("X4", CultureInfo.InvariantCulture));
        }
        return builder.ToString();
    }

    /// <summary>
    /// Runs the program in brs-node and returns what it wrote to Console.Out and to
    /// Console.Error and its exit code. Throws <see cref="BrightScriptEmitException"/> when
    /// this machine cannot run it.
    /// </summary>
    public static ProcessResult Run(BrightScriptEmitResult emit, IEnumerable<string>? arguments = null, TimeSpan? timeout = null, string? workingDirectory = null)
    {
        if (MissingMessage() is string missing) throw new BrightScriptEmitException(missing);
        string node = FindNode()!;
        string simulator = FindSimulator()!;

        var all = new List<string> { simulator, emit.ScriptFile, "-k", DeepLink(arguments) };
        ProcessResult result = ProcessRunner.Run(node, all, workingDirectory ?? emit.OutputDirectory, null, timeout);
        return Split(result);
    }

    /// <summary>Takes the one output of a program apart: what was written to Console.Out, what to Console.Error, and the exit code.</summary>
    internal static ProcessResult Split(ProcessResult result)
    {
        var output = new StringBuilder();
        var error = new StringBuilder();
        int? exitCode = null;

        string text = result.StandardOutput.Replace("\r\n", "\n");
        int position = 0;
        while (position < text.Length)
        {
            int end = text.IndexOf('\n', position);
            bool hasEnd = end >= 0;
            string line = hasEnd ? text.Substring(position, end - position) : text.Substring(position);
            position = hasEnd ? end + 1 : text.Length;

            // What brs-node says itself when the program has ended, and an empty line after it.
            if (line.StartsWith("------ Finished '", StringComparison.Ordinal) && line.EndsWith("------", StringComparison.Ordinal)) break;

            int exit = line.IndexOf(ExitMark);
            if (exit >= 0)
            {
                string rest = line.Substring(exit + 1);
                if (rest.StartsWith("exit=", StringComparison.Ordinal) && int.TryParse(rest.AsSpan(5), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int code)) exitCode = code;
                line = line.Substring(0, exit);
                hasEnd = false;

                // The program has ended: what follows is brs-node's.
                position = text.Length;
            }

            int mark = line.IndexOf(ErrorMark);
            if (mark >= 0)
            {
                // What stands before the mark was written to Console.Out without a line end.
                output.Append(line, 0, mark);
                error.Append(line, mark + 1, line.Length - mark - 1);
                if (hasEnd) error.Append('\n');
            }
            else
            {
                output.Append(line);
                if (hasEnd) output.Append('\n');
            }
        }

        // What brs-node writes to its own standard error: the error of BrightScript that ended a program, and noise about the network of this machine.
        foreach (string raw in result.StandardError.Replace("\r\n", "\n").Split('\n'))
        {
            string line = raw.Trim();
            if (line.Length == 0) continue;
            if (line.Contains("Network Gateway", StringComparison.Ordinal) || line.Contains("wmic", StringComparison.OrdinalIgnoreCase)
                || line.Contains("operable program or batch file", StringComparison.Ordinal))
            {
                continue;
            }
            error.Append(raw.TrimEnd('\r')).Append('\n');
        }

        // A program that did not say how it ended was ended by an error of BrightScript (brs-node returns 1), or was stopped.
        int final = exitCode ?? (result.ExitCode != 0 ? result.ExitCode : 1);
        return new ProcessResult(final, output.ToString(), error.ToString(), result.TimedOut, result.CommandLine);
    }
}

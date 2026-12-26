using System.Collections.Concurrent;
using System.Globalization;
using System.Runtime.Versioning;
using CS2X.Core.Platforms;
using CS2X.Core.Targets;
using Microsoft.Win32;

namespace CS2X.Emitter.Python;

/// <summary>A Python interpreter on this machine.</summary>
public sealed class PythonInterpreter
{
    public PythonInterpreter(string path, int major, int minor, int micro)
    {
        Path = path;
        Major = major;
        Minor = minor;
        Micro = micro;
    }

    /// <summary>The executable, as a full path.</summary>
    public string Path { get; }
    public int Major { get; }
    public int Minor { get; }
    public int Micro { get; }

    public string Version => string.Format(CultureInfo.InvariantCulture, "{0}.{1}.{2}", Major, Minor, Micro);

    /// <summary>True when a program built for <paramref name="platform"/> runs on this Python: the same major version, and not an older one.</summary>
    public bool Runs(PythonStandard platform)
    {
        if (Major != platform.Major) return false;
        return platform.Major == 2 ? Minor == platform.Minor : Minor >= platform.Minor;
    }
}

/// <summary>
/// Finds the Pythons of this machine and runs an emitted program with the one of its platform:
/// what "cs2x --run" and the tests do. Nothing is compiled: Python runs the file as it is.
///
/// Python 3 and Python 2 are looked for separately, each in this order:
///
///   CS2X_PYTHON3,     the executable to use, or the folder it is in. When the variable is set,
///   CS2X_PYTHON2      nothing else is looked at for that version.
///   the registry      on Windows, where Python registers itself (PEP 514):
///                     Software\Python\PythonCore\[version]\InstallPath, for the user and for the
///                     machine, 64-bit and 32-bit. The newest version is taken.
///   PATH              "python3" (or "python2"), then "python". Each is asked which version it is.
/// </summary>
public static class PythonRunner
{
    /// <summary>The environment variable that names the Python 3 executable, or its folder.</summary>
    public const string Python3Variable = "CS2X_PYTHON3";

    /// <summary>The environment variable that names the Python 2 executable, or its folder.</summary>
    public const string Python2Variable = "CS2X_PYTHON2";

    private static readonly ConcurrentDictionary<string, PythonInterpreter?> Asked = new(StringComparer.OrdinalIgnoreCase);
    private static readonly ConcurrentDictionary<string, PythonInterpreter?> Found = new(StringComparer.Ordinal);

    private static string? Setting(string name)
    {
        string? value = Environment.GetEnvironmentVariable(name);
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim().Trim('"');
    }

    private static string? Pinned(int major) => major == 2 ? Setting("CS2X_PYTHON2") : Setting("CS2X_PYTHON3");

    private static string VariableName(int major) => major == 2 ? Python2Variable : Python3Variable;

    /// <summary>The Python that runs programs of <paramref name="platform"/>, or null when this machine has none.</summary>
    public static PythonInterpreter? Find(PythonStandard platform)
    {
        string key = platform.Name + "|" + Pinned(platform.Major);
        return Found.GetOrAdd(key, _ => Search(platform));
    }

    private static PythonInterpreter? Search(PythonStandard platform)
    {
        string? pinned = Pinned(platform.Major);
        if (pinned != null)
        {
            foreach (string candidate in Executables(pinned, platform.Major))
            {
                if (Ask(candidate) is PythonInterpreter python && python.Runs(platform)) return python;
            }
            return null;
        }

        PythonInterpreter? best = null;
        if (OperatingSystem.IsWindows())
        {
            foreach (string candidate in RegisteredPythons())
            {
                if (Ask(candidate) is not PythonInterpreter python || !python.Runs(platform)) continue;
                if (best == null || python.Minor > best.Minor || (python.Minor == best.Minor && python.Micro > best.Micro)) best = python;
            }
        }
        if (best != null) return best;

        string suffix = OperatingSystem.IsWindows() ? ".exe" : "";
        string[] names = { "python" + platform.Major.ToString(CultureInfo.InvariantCulture) + suffix, "python" + suffix };
        foreach (string name in names)
        {
            foreach (string directory in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
            {
                try
                {
                    string candidate = Path.Combine(directory.Trim().Trim('"'), name);
                    if (File.Exists(candidate) && Ask(candidate) is PythonInterpreter python && python.Runs(platform)) return python;
                }
                catch (ArgumentException)
                {
                    // An entry of PATH that is no path.
                }
            }
        }
        return null;
    }

    /// <summary>The executables a setting can mean: the file itself, or the Python in that folder.</summary>
    private static IEnumerable<string> Executables(string setting, int major)
    {
        if (File.Exists(setting))
        {
            yield return Path.GetFullPath(setting);
            yield break;
        }
        if (!Directory.Exists(setting)) yield break;
        string suffix = OperatingSystem.IsWindows() ? ".exe" : "";
        foreach (string name in new[] { "python" + suffix, "python" + major.ToString(CultureInfo.InvariantCulture) + suffix, Path.Combine("bin", "python" + major.ToString(CultureInfo.InvariantCulture)) })
        {
            string candidate = Path.Combine(setting, name);
            if (File.Exists(candidate)) yield return Path.GetFullPath(candidate);
        }
    }

    /// <summary>The executables of the Pythons that are registered on this Windows machine.</summary>
    [SupportedOSPlatform("windows")]
    private static List<string> RegisteredPythons()
    {
        var result = new List<string>();
        var roots = new (RegistryHive Hive, RegistryView View)[]
        {
            (RegistryHive.CurrentUser, RegistryView.Default),
            (RegistryHive.LocalMachine, RegistryView.Registry64),
            (RegistryHive.LocalMachine, RegistryView.Registry32)
        };
        foreach ((RegistryHive hive, RegistryView view) in roots)
        {
            try
            {
                using RegistryKey root = RegistryKey.OpenBaseKey(hive, view);
                using RegistryKey? core = root.OpenSubKey(@"Software\Python\PythonCore");
                if (core == null) continue;
                foreach (string version in core.GetSubKeyNames())
                {
                    using RegistryKey? install = core.OpenSubKey(version + @"\InstallPath");
                    if (install == null) continue;
                    string? executable = install.GetValue("ExecutablePath") as string;
                    if (string.IsNullOrWhiteSpace(executable) && install.GetValue(null) is string folder && !string.IsNullOrWhiteSpace(folder))
                    {
                        executable = Path.Combine(folder, "python.exe");
                    }
                    if (!string.IsNullOrWhiteSpace(executable) && File.Exists(executable) && !result.Contains(executable, StringComparer.OrdinalIgnoreCase)) result.Add(executable);
                }
            }
            catch (Exception exception) when (exception is System.Security.SecurityException or UnauthorizedAccessException or IOException)
            {
                // A part of the registry that cannot be read has no Python for us.
            }
        }
        return result;
    }

    /// <summary>Asks an executable which Python it is. Null when it does not answer as a Python does.</summary>
    private static PythonInterpreter? Ask(string executable)
    {
        return Asked.GetOrAdd(executable, path =>
        {
            try
            {
                // -B: no cache files are written, wherever the Python is. -S and -E: nothing of the site or the environment is loaded.
                ProcessResult result = ProcessRunner.Run(path, new[] { "-B", "-S", "-E", "-c", "import sys; sys.stdout.write('%d.%d.%d' % sys.version_info[:3])" }, null, null, TimeSpan.FromSeconds(20));
                if (result.TimedOut || result.ExitCode != 0) return null;
                string[] parts = result.StandardOutput.Trim().Split('.');
                if (parts.Length != 3) return null;
                if (!int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out int major)) return null;
                if (!int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int minor)) return null;
                if (!int.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out int micro)) return null;
                return new PythonInterpreter(Path.GetFullPath(path), major, minor, micro);
            }
            catch (Exception exception) when (exception is System.ComponentModel.Win32Exception or InvalidOperationException or IOException)
            {
                return null;
            }
        });
    }

    /// <summary>Why there is no Python for a platform, for a message.</summary>
    public static string MissingMessage(PythonStandard platform)
    {
        string? pinned = Pinned(platform.Major);
        string variable = VariableName(platform.Major);
        string wanted = platform.Major == 2 ? "Python 2.7" : $"Python {platform.Version} or later";
        return pinned != null
            ? $"{variable} is '{pinned}', which is not {wanted} (the variable names the Python executable, or the folder it is in)."
            : $"{wanted} was not found (set {variable} to its executable, or the folder it is in); it runs programs of --compiler {PythonCompiler.Target.WordOf(platform)}.";
    }

    /// <summary>
    /// Runs the program with the Python of its platform and returns what it printed and its
    /// exit code. Throws <see cref="PythonEmitException"/> when there is no such Python.
    /// </summary>
    public static ProcessResult Run(PythonEmitResult emit, IEnumerable<string>? arguments = null, TimeSpan? timeout = null, string? workingDirectory = null)
    {
        PythonInterpreter python = Find(emit.Standard) ?? throw new PythonEmitException(MissingMessage(emit.Standard));
        return Run(python, emit, arguments, timeout, workingDirectory);
    }

    /// <summary>Runs the program with a given Python, whatever platform it was built for.</summary>
    public static ProcessResult Run(PythonInterpreter python, PythonEmitResult emit, IEnumerable<string>? arguments = null, TimeSpan? timeout = null, string? workingDirectory = null)
    {
        // -B: Python writes no cache files. -S: the site module, which a program does not use, is not loaded.
        var all = new List<string> { "-B", "-S", emit.ScriptFile };
        if (arguments != null) all.AddRange(arguments);
        return ProcessRunner.Run(python.Path, all, workingDirectory ?? emit.OutputDirectory, null, timeout);
    }
}

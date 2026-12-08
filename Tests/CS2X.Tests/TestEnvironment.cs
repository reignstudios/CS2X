using System.Collections.Concurrent;
using CS2X.Emitter.C;

namespace CS2X.Tests;

/// <summary>Locations and shared state of the test run.</summary>
internal static class TestEnvironment
{
    private static readonly Lazy<string> Root = new(FindRepositoryRoot);
    private static readonly ConcurrentDictionary<string, Lazy<CCompileResult>> Transpiled = new(StringComparer.OrdinalIgnoreCase);

    public static string RepositoryRoot => Root.Value;

    /// <summary>The test applications: one folder each under Tests/Apps.</summary>
    public static string AppsDirectory => Path.Combine(RepositoryRoot, "Tests", "Apps");

    /// <summary>Programs that CS2X must reject: one .cs file each under Tests/Diagnostics.</summary>
    public static string DiagnosticsDirectory => Path.Combine(RepositoryRoot, "Tests", "Diagnostics");

    public static string CoreLibProject => Path.Combine(RepositoryRoot, "CS2X.CoreLib.C", "CS2X.CoreLib.C.csproj");

    /// <summary>Where generated C and executables of test runs go, kept for inspection.</summary>
    public static string ArtifactsDirectory => Path.Combine(RepositoryRoot, "artifacts", "tests");

    private static string FindRepositoryRoot()
    {
        for (DirectoryInfo? directory = new DirectoryInfo(AppContext.BaseDirectory); directory != null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "CS2X.slnx"))) return directory.FullName;
        }
        throw new InvalidOperationException("The CS2X repository root (the folder with CS2X.slnx) was not found above " + AppContext.BaseDirectory);
    }

    public static IEnumerable<string> AppNames()
    {
        foreach (string directory in Directory.GetDirectories(AppsDirectory).OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
        {
            if (Directory.GetFiles(directory, "*.csproj").Length == 1) yield return Path.GetFileName(directory);
        }
    }

    public static string AppDirectory(string app) => Path.Combine(AppsDirectory, app);

    /// <summary>
    /// Transpiles a test application to C once per output mode; every compiler then builds the same C.
    /// Single-file output goes to artifacts/tests/App, multi-file output to artifacts/tests/App-multi.
    /// </summary>
    public static CCompileResult Transpile(string app, COutputMode mode = COutputMode.SingleFile)
    {
        string folder = mode == COutputMode.MultipleFiles ? app + "-multi" : app;
        return Transpiled.GetOrAdd(folder, _ => new Lazy<CCompileResult>(() =>
        {
            string output = Path.Combine(ArtifactsDirectory, folder);
            Directory.CreateDirectory(output);
            return CCompiler.Compile(AppDirectory(app), output, new CEmitterOptions { OutputMode = mode });
        })).Value;
    }

    public static string NormalizeNewlines(string text) => text.Replace("\r\n", "\n").Replace('\r', '\n');
}

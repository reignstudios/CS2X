using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;

namespace CS2X.Emitter.Java;

/// <summary>
/// The JDK that builds and runs a Java program: its compiler (javac) and its virtual machine
/// (java). It is looked for in this order, and the first place that names one decides:
///
///   CS2X_JDK       the folder of a JDK (the one that has "bin"). When it is set, nothing else is looked at.
///   JAVA_HOME      the same, as other tools set it.
///   PATH           "javac", and "java" next to it.
/// </summary>
public sealed class JavaToolchain
{
    /// <summary>The environment variable that names the folder of the JDK.</summary>
    public const string JdkVariable = "CS2X_JDK";

    /// <summary>The name of the Java compiler for --compiler.</summary>
    public const string CompilerName = "javac";

    private JavaToolchain(string compiler, string launcher, string? home, string source)
    {
        Compiler = compiler;
        Launcher = launcher;
        Home = home;
        Source = source;
        Version = ReadVersion(home);
    }

    /// <summary>javac, as a full path.</summary>
    public string Compiler { get; }

    /// <summary>java, as a full path.</summary>
    public string Launcher { get; }

    /// <summary>The folder of the JDK, when its "bin" folder is where the tools are.</summary>
    public string? Home { get; }

    /// <summary>What named this JDK: CS2X_JDK, JAVA_HOME or PATH.</summary>
    public string Source { get; }

    /// <summary>The version the JDK says it is in its "release" file ("25.0.5"), or null.</summary>
    public string? Version { get; }

    /// <summary>The feature release of the JDK (25), or 0 when it does not say.</summary>
    public int Release
    {
        get
        {
            if (Version == null) return 0;
            string first = Version.Split('.', '-', '+')[0];
            return int.TryParse(first, NumberStyles.None, CultureInfo.InvariantCulture, out int release) ? release : 0;
        }
    }

    private static string? Setting(string name)
    {
        string? value = Environment.GetEnvironmentVariable(name);
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim().Trim('"');
    }

    private static string Executable(string name) => OperatingSystem.IsWindows() ? name + ".exe" : name;

    private static JavaToolchain? InHome(string home, string source)
    {
        string compiler = Path.Combine(home, "bin", Executable("javac"));
        string launcher = Path.Combine(home, "bin", Executable("java"));
        return File.Exists(compiler) && File.Exists(launcher) ? new JavaToolchain(Path.GetFullPath(compiler), Path.GetFullPath(launcher), Path.GetFullPath(home), source) : null;
    }

    /// <summary>The JDK to use, or null when there is none.</summary>
    public static JavaToolchain? Find()
    {
        if (Setting(JdkVariable) is string pinned) return InHome(pinned, JdkVariable);
        if (Setting("JAVA_HOME") is string javaHome && InHome(javaHome, "JAVA_HOME") is JavaToolchain fromHome) return fromHome;

        foreach (string directory in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            try
            {
                string folder = directory.Trim().Trim('"');
                string compiler = Path.Combine(folder, Executable("javac"));
                string launcher = Path.Combine(folder, Executable("java"));
                if (!File.Exists(compiler) || !File.Exists(launcher)) continue;
                string? home = Path.GetDirectoryName(Path.GetFullPath(folder).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
                return new JavaToolchain(Path.GetFullPath(compiler), Path.GetFullPath(launcher), home, "PATH");
            }
            catch (ArgumentException)
            {
                // An entry of PATH that is no path.
            }
        }
        return null;
    }

    /// <summary>Why there is no JDK, for a message.</summary>
    public static string MissingMessage()
    {
        return Setting(JdkVariable) is string pinned
            ? $"{JdkVariable} is '{pinned}', which is not the folder of a JDK (it has no bin/javac and bin/java)."
            : $"No JDK was found: JAVA_HOME names none and javac is not on PATH (set {JdkVariable} to the folder of a JDK {JavaBuilder.Release} or later). It compiles and runs the program.";
    }

    private static string? ReadVersion(string? home)
    {
        try
        {
            if (home == null) return null;
            string release = Path.Combine(home, "release");
            if (!File.Exists(release)) return null;
            Match match = Regex.Match(File.ReadAllText(release), "^JAVA_VERSION=\"([^\"]+)\"", RegexOptions.Multiline | RegexOptions.CultureInvariant);
            return match.Success ? match.Groups[1].Value : null;
        }
        catch (IOException)
        {
            return null;
        }
        catch (UnauthorizedAccessException)
        {
            return null;
        }
    }
}

/// <summary>What building an emitted Java program gave.</summary>
public sealed class JavaBuildResult
{
    public JavaBuildResult(bool success, string output, string? jarFile, JavaToolchain? toolchain, string? commandLine)
    {
        Success = success;
        Output = output;
        JarFile = jarFile;
        Toolchain = toolchain;
        CommandLine = commandLine;
    }

    public bool Success { get; }

    /// <summary>What the Java compiler printed, or why nothing was compiled.</summary>
    public string Output { get; }

    /// <summary>The program: one .jar, as a full path. "java -jar" runs it.</summary>
    public string? JarFile { get; }

    public JavaToolchain? Toolchain { get; }
    public string? CommandLine { get; }
}

/// <summary>
/// Builds an emitted Java program: javac compiles every source file into the folder "classes"
/// of the output directory, and the classes are put into one .jar whose manifest names the class
/// that starts the program. The .jar is written here (it is a zip file), so javac and java are
/// the only tools of the JDK that are run.
/// </summary>
public static class JavaBuilder
{
    /// <summary>The Java SE release the sources are written for and compiled against.</summary>
    public const int Release = 25;

    public static JavaBuildResult Build(JavaEmitResult emit, TimeSpan? timeout = null)
    {
        JavaToolchain? toolchain = JavaToolchain.Find();
        if (toolchain == null) return new JavaBuildResult(false, JavaToolchain.MissingMessage() + "\n", null, null, null);
        if (toolchain.Release != 0 && toolchain.Release < Release)
        {
            return new JavaBuildResult(false,
                $"The JDK at '{toolchain.Home}' ({toolchain.Source}) is Java {toolchain.Version}; the program needs a JDK {Release} or later.\n", null, toolchain, null);
        }

        string classes = Path.Combine(emit.OutputDirectory, "classes");
        string jar = Path.Combine(emit.OutputDirectory, emit.ProgramName + ".jar");
        try
        {
            // Classes of an earlier build would be put into the .jar with the new ones.
            if (Directory.Exists(classes))
            {
                foreach (string file in Directory.EnumerateFiles(classes, "*.class", SearchOption.AllDirectories)) File.Delete(file);
            }
            Directory.CreateDirectory(classes);
            if (File.Exists(jar)) File.Delete(jar);

            // The sources are named by the list the emitter wrote: a command line has no room for
            // them. Its paths are from the output directory, which the compiler runs in.
            var arguments = new List<string>
            {
                "--release", Release.ToString(CultureInfo.InvariantCulture),
                "-encoding", "UTF-8",
                "-nowarn",
                "-proc:none",
                "-Xlint:none",
                "-d", classes,
                "@" + emit.SourceList
            };

            // Without it the classes still say file and line, which an error of the virtual machine itself names; with it also the variables.
            if (emit.Debug) arguments.Insert(0, "-g");
            ProcessResult compiled = ProcessRunner.Run(toolchain.Compiler, arguments, emit.OutputDirectory, null, timeout ?? TimeSpan.FromMinutes(10));
            if (!compiled.Success)
            {
                string why = compiled.TimedOut ? "The Java compiler did not finish in time.\n" : "";
                return new JavaBuildResult(false, why + compiled.Output, null, toolchain, compiled.CommandLine);
            }

            WriteJar(jar, classes, emit.MainClass);
            return new JavaBuildResult(true, compiled.Output, jar, toolchain, compiled.CommandLine);
        }
        catch (IOException exception)
        {
            return new JavaBuildResult(false, $"The program could not be built: {exception.Message}\n", null, toolchain, null);
        }
        catch (UnauthorizedAccessException exception)
        {
            return new JavaBuildResult(false, $"The program could not be built: {exception.Message}\n", null, toolchain, null);
        }
    }

    /// <summary>A .jar is a zip file with a manifest as its first entry. The entries are in one order whatever the file system says.</summary>
    private static void WriteJar(string jar, string classes, string mainClass)
    {
        using FileStream stream = File.Create(jar);
        using var archive = new ZipArchive(stream, ZipArchiveMode.Create);

        ZipArchiveEntry manifest = archive.CreateEntry("META-INF/MANIFEST.MF", CompressionLevel.Optimal);
        using (Stream text = manifest.Open())
        {
            byte[] bytes = Encoding.UTF8.GetBytes($"Manifest-Version: 1.0\r\nMain-Class: {mainClass}\r\nCreated-By: CS2X\r\n\r\n");
            text.Write(bytes, 0, bytes.Length);
        }

        string root = Path.GetFullPath(classes);
        var files = Directory.EnumerateFiles(root, "*.class", SearchOption.AllDirectories)
            .Select(file => (File: file, Name: Path.GetRelativePath(root, file).Replace('\\', '/')))
            .OrderBy(entry => entry.Name, StringComparer.Ordinal);
        foreach ((string file, string name) in files)
        {
            ZipArchiveEntry entry = archive.CreateEntry(name, CompressionLevel.Optimal);
            using Stream target = entry.Open();
            using FileStream source = File.OpenRead(file);
            source.CopyTo(target);
        }
    }
}

/// <summary>Runs a built Java program with the virtual machine of the JDK: what "cs2x --run" and the tests do.</summary>
public static class JavaRunner
{
    /// <summary>
    /// Runs the .jar and returns what it printed and its exit code. Throws
    /// <see cref="JavaEmitException"/> when the program was not built.
    /// </summary>
    public static ProcessResult Run(JavaBuildResult build, IEnumerable<string>? arguments = null, TimeSpan? timeout = null, string? workingDirectory = null)
    {
        if (!build.Success || build.JarFile == null || build.Toolchain == null) throw new JavaEmitException("The program was not built, so it cannot run.");

        // The program writes UTF-8 itself; the two options keep what the virtual machine writes (an error of its own) in the same encoding.
        var all = new List<string> { "-Dstdout.encoding=UTF-8", "-Dstderr.encoding=UTF-8", "-jar", build.JarFile };
        if (arguments != null) all.AddRange(arguments);
        return ProcessRunner.Run(build.Toolchain.Launcher, all, workingDirectory ?? Path.GetDirectoryName(build.JarFile), null, timeout);
    }
}

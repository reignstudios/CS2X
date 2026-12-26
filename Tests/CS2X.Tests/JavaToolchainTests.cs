using CS2X.Emitter.Java;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of how the JDK is found and what it says about itself (JavaToolchain): the version it
/// reads from the folder of the JDK, also when "javac" on PATH is a link into that folder, the
/// version it asks the compiler for when the folder says none, and that a JDK older than the
/// release the sources are written for is found and says why it builds nothing.
///
/// The JDKs here are folders with a "release" file and files named as the tools are, in folders
/// of their own, so the tests need no JDK and change no environment variable.
/// </summary>
public sealed class JavaToolchainTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("cs2x-jdk-").FullName;

    public void Dispose()
    {
        try { Directory.Delete(_root, recursive: true); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    private static string Tool(string name) => OperatingSystem.IsWindows() ? name + ".exe" : name;

    /// <summary>A folder that looks like a JDK: bin/javac, bin/java and, with a version, the file "release".</summary>
    private string Jdk(string name, string? version)
    {
        string home = Path.Combine(_root, name);
        Directory.CreateDirectory(Path.Combine(home, "bin"));
        File.WriteAllText(Path.Combine(home, "bin", Tool("javac")), "");
        File.WriteAllText(Path.Combine(home, "bin", Tool("java")), "");
        if (version != null) File.WriteAllText(Path.Combine(home, "release"), $"IMPLEMENTOR=\"Tests\"\nJAVA_VERSION=\"{version}\"\nJAVA_VERSION_DATE=\"2026-01-01\"\n");
        return home;
    }

    [Fact]
    public void A_JDK_of_the_release_or_later_has_no_problem()
    {
        string home = Jdk("jdk-25", "25.0.5");
        JavaToolchain jdk = Assert.IsType<JavaToolchain>(JavaToolchain.InFolder(home));
        Assert.Equal(home, jdk.Home);
        Assert.Equal(Path.Combine(home, "bin", Tool("javac")), jdk.Compiler);
        Assert.Equal(Path.Combine(home, "bin", Tool("java")), jdk.Launcher);
        Assert.Equal("25.0.5", jdk.Version);
        Assert.Equal(25, jdk.Release);
        Assert.Null(jdk.Problem);

        Assert.Null(Assert.IsType<JavaToolchain>(JavaToolchain.InFolder(Jdk("jdk-27", "27"))).Problem);
    }

    [Fact]
    public void An_older_JDK_is_found_and_says_why_it_builds_nothing()
    {
        string home = Jdk("jdk-17", "17.0.19");
        JavaToolchain jdk = Assert.IsType<JavaToolchain>(JavaToolchain.InFolder(home));
        Assert.Equal(17, jdk.Release);
        Assert.Equal($"The JDK at '{home}' (CS2X_JDK) is Java 17.0.19; a program needs a JDK {JavaBuilder.Release} or later (set CS2X_JDK to the folder of one).", jdk.Problem);
    }

    [Fact]
    public void A_folder_without_the_tools_is_no_JDK()
    {
        string home = Path.Combine(_root, "empty");
        Directory.CreateDirectory(Path.Combine(home, "bin"));
        File.WriteAllText(Path.Combine(home, "bin", Tool("java")), "");
        Assert.Null(JavaToolchain.InFolder(home));
        Assert.Null(JavaToolchain.OnPath(Path.Combine(home, "bin")));
        Assert.Null(JavaToolchain.OnPath(""));
    }

    [Fact]
    public void The_first_folder_of_a_PATH_with_both_tools_is_the_JDK()
    {
        string none = Path.Combine(_root, "none");
        Directory.CreateDirectory(none);
        string first = Jdk("first", "26.0.1");
        string second = Jdk("second", "25.0.5");
        string path = string.Join(Path.PathSeparator, none, Path.Combine(first, "bin"), Path.Combine(second, "bin"));

        JavaToolchain jdk = Assert.IsType<JavaToolchain>(JavaToolchain.OnPath(path));
        Assert.Equal("PATH", jdk.Source);
        Assert.Equal(first, jdk.Home);
        Assert.Equal("26.0.1", jdk.Version);
        Assert.Null(jdk.Problem);
    }

    /// <summary>
    /// What Linux has: "/usr/bin/javac" is a link (to a link) into the folder of the JDK, and
    /// "/usr" has no "release" file. The version is the one of the folder the link leads to.
    /// </summary>
    [Fact]
    public void A_javac_on_PATH_that_is_a_link_is_the_JDK_the_link_leads_to()
    {
        Assert.SkipWhen(OperatingSystem.IsWindows(), "Windows has no links for a compiler on PATH: a JDK is on PATH with its own bin folder there.");

        string home = Jdk("lib-jvm-java-17", "17.0.19");
        string alternatives = Path.Combine(_root, "alternatives");
        string bin = Path.Combine(_root, "usr", "bin");
        Directory.CreateDirectory(alternatives);
        Directory.CreateDirectory(bin);
        foreach (string tool in new[] { "javac", "java" })
        {
            File.CreateSymbolicLink(Path.Combine(alternatives, tool), Path.Combine(home, "bin", tool));
            File.CreateSymbolicLink(Path.Combine(bin, tool), Path.Combine(alternatives, tool));
        }

        JavaToolchain jdk = Assert.IsType<JavaToolchain>(JavaToolchain.OnPath(bin));
        Assert.Equal(Path.Combine(bin, "javac"), jdk.Compiler);
        Assert.Equal(Path.Combine(bin, "java"), jdk.Launcher);
        Assert.Equal(home, jdk.Home);
        Assert.Equal("17.0.19", jdk.Version);
        Assert.Equal($"The JDK at '{home}' (PATH) is Java 17.0.19; a program needs a JDK {JavaBuilder.Release} or later (set CS2X_JDK to the folder of one).", jdk.Problem);
    }

    [Fact]
    public void A_JDK_without_a_release_file_is_asked_for_its_version()
    {
        Assert.SkipWhen(OperatingSystem.IsWindows(), "The compiler here is a shell script.");

        string home = Jdk("asked", null);
        string compiler = Path.Combine(home, "bin", "javac");
        File.WriteAllText(compiler, "#!/bin/sh\necho \"javac 17.0.19\"\n");
        File.SetUnixFileMode(compiler, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);

        JavaToolchain jdk = Assert.IsType<JavaToolchain>(JavaToolchain.OnPath(Path.Combine(home, "bin")));
        Assert.Equal("17.0.19", jdk.Version);
        Assert.Equal(17, jdk.Release);
        Assert.NotNull(jdk.Problem);
    }

    [Fact]
    public void A_JDK_that_does_not_say_which_Java_it_is_has_no_problem_of_its_own()
    {
        // The file named javac is no program, so asking it says nothing: its compiler would say what it refuses.
        JavaToolchain jdk = Assert.IsType<JavaToolchain>(JavaToolchain.InFolder(Jdk("silent", null)));
        Assert.Null(jdk.Version);
        Assert.Equal(0, jdk.Release);
        Assert.Null(jdk.Problem);
    }
}

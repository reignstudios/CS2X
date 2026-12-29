using CS2X.Core.Projects;
using CS2X.Emitter.C;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// "cs2x --configuration &lt;name&gt;": the C# configuration the projects of a program are read
/// with, which is the conditions of the project files and the symbols they define, and nothing
/// of how the output is built (AGENTS.md, "Build &amp; Tooling"). No C compiler is needed: the
/// generated C is read.
///
/// Tests\Solutions\Configurations\App calls one method for each configuration it knows: Debug
/// and Release, Profile, which its project lists, and Staging, which a condition of it names.
/// </summary>
public sealed class ConfigurationTests
{
    private static string App => Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Solutions", "Configurations", "App");

    private static string Output(string name)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "configurations", name);
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        return directory;
    }

    /// <summary>The method the program calls when it is read with these arguments, which is the configuration it saw.</summary>
    private static string ReadAs(string name, string project, params string[] arguments)
    {
        string directory = Output(name);
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(new[] { project, "-o", directory, "--quiet", "--output-type", "exe-source" }.Concat(arguments).ToArray());
        Assert.True(written.ExitCode == 0, written.Output + written.Error);
        string source = File.ReadAllText(Path.Combine(directory, "App.c"));
        return Assert.Single(new[] { "ReadAsDebug", "ReadAsRelease", "ReadAsProfile", "ReadAsStaging", "ReadAsAnother" }.Where(source.Contains));
    }

    [Fact]
    public void A_program_is_read_as_Release_without_the_option()
    {
        Assert.Equal("ReadAsRelease", ReadAs("none", App));
        Assert.Equal("ReadAsRelease", ReadAs("release", App, "--configuration", "release"));
        Assert.Equal("ReadAsRelease", ReadAs("release-upper", App, "--configuration", "RELEASE"));
    }

    [Theory]
    [InlineData("debug", "ReadAsDebug")] // DEBUG is defined in the configuration Debug, as the .NET SDK defines it
    [InlineData("Debug", "ReadAsDebug")]
    [InlineData("Profile", "ReadAsProfile")] // one of the property Configurations
    [InlineData("profile", "ReadAsProfile")]
    [InlineData("staging", "ReadAsStaging")] // one that a condition compares $(Configuration) with
    public void The_option_names_the_configuration_the_project_is_read_with(string configuration, string method)
    {
        Assert.Equal(method, ReadAs("named-" + configuration, App, "--configuration", configuration));
    }

    [Fact]
    public void The_configuration_changes_nothing_of_how_the_output_is_built()
    {
        // The same C but for what the program itself does with the symbol: no check, no option of a debug build.
        string release = File.ReadAllText(Path.Combine(OutputOf("same-release", "release"), "App.c"));
        string debug = File.ReadAllText(Path.Combine(OutputOf("same-debug", "debug"), "App.c"));
        Assert.Equal(release.Replace("ReadAsRelease", "ReadAs"), debug.Replace("ReadAsDebug", "ReadAs"));
        Assert.Equal(
            File.ReadAllText(Path.Combine(TestEnvironment.ArtifactsDirectory, "configurations", "same-release", "cs2x-output.txt")).Replace("same-release", "?"),
            File.ReadAllText(Path.Combine(TestEnvironment.ArtifactsDirectory, "configurations", "same-debug", "cs2x-output.txt")).Replace("same-debug", "?"));

        static string OutputOf(string name, string configuration)
        {
            string directory = Output(name);
            Assert.Equal(0, TestEnvironment.CommandLine(App, "-o", directory, "--quiet", "--output-type", "exe-source", "--configuration", configuration).ExitCode);
            return directory;
        }
    }

    [Fact]
    public void A_name_the_project_does_not_have_is_an_error_with_the_names_it_has()
    {
        string directory = Output("unknown");
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(App, "-o", directory, "--configuration", "Nightly");
        Assert.Equal(1, refused.ExitCode);
        Assert.Contains("App.csproj' has no configuration 'Nightly' (--configuration). The configurations are: Debug, Release, Profile, Staging. ", refused.Error);
        Assert.False(File.Exists(Path.Combine(directory, "App.c")), "A run without a configuration must not write anything.");

        // The library says the same, for every target.
        var error = Assert.Throws<ProjectLoadException>(() => ProjectLoader.ResolveProgram(App, null, null, CCompiler.Target.CoreLibrary, CCompiler.Target.StartsAtMain, "c", "Nightly"));
        Assert.Contains("has no configuration 'Nightly'", error.Message);
        Assert.Equal("Profile", ProjectLoader.ResolveProgram(App, null, null, CCompiler.Target.CoreLibrary, CCompiler.Target.StartsAtMain, "c", "PROFILE").Configuration);
        Assert.Equal("Release", ProjectLoader.ResolveProgram(App, null, null, CCompiler.Target.CoreLibrary, CCompiler.Target.StartsAtMain, "c").Configuration);
    }

    [Theory]
    [InlineData(".slnx")]
    [InlineData(".sln")]
    public void A_configuration_of_the_solution_is_one_too(string extension)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "configurations", "solution" + extension.Replace('.', '-'));
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        Directory.CreateDirectory(directory);
        string project = Path.Combine(App, "App.csproj");
        string solution = Path.Combine(directory, "Nightly" + extension);
        File.WriteAllText(solution, extension == ".slnx"
            ? "<Solution>\n  <Configurations>\n    <BuildType Name=\"Debug\" />\n    <BuildType Name=\"Nightly\" />\n    <BuildType Name=\"Release\" />\n  </Configurations>\n" +
              $"  <Project Path=\"{project}\" />\n</Solution>\n"
            : "Microsoft Visual Studio Solution File, Format Version 12.00\n" +
              $"Project(\"{{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}}\") = \"App\", \"{project}\", \"{{11111111-2222-3333-4444-555555555555}}\"\nEndProject\n" +
              "Global\n\tGlobalSection(SolutionConfigurationPlatforms) = preSolution\n\t\tDebug|Any CPU = Debug|Any CPU\n\t\tNightly|Any CPU = Nightly|Any CPU\n\t\tNightly|x64 = Nightly|x64\n\t\tRelease|Any CPU = Release|Any CPU\n\tEndGlobalSection\nEndGlobal\n");

        Assert.Equal(new[] { "Debug", "Nightly", "Release" }, SolutionFile.Read(solution).Configurations);

        // The name is given to the project as it is: the project has no symbol for it, so it is read as it is for Release.
        Assert.Equal("ReadAsRelease", ReadAs("solution-nightly" + extension.Replace('.', '-'), solution, "--configuration", "nightly"));
        Assert.Equal("ReadAsProfile", ReadAs("solution-profile" + extension.Replace('.', '-'), solution, "--configuration", "profile"));

        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(solution, "-o", Output("solution-unknown" + extension.Replace('.', '-')), "--configuration", "Weekly");
        Assert.Equal(1, refused.ExitCode);
        Assert.Contains("has no configuration 'Weekly' (--configuration), and neither has solution '", refused.Error);
        Assert.Contains("The configurations are: Debug, Release, Profile, Staging, Nightly.", refused.Error);
    }

    [Theory]
    [InlineData(new[] { "--configuration" }, "cs2x: option '--configuration' needs a value.")]
    [InlineData(new[] { "--configuration", "debug", "--configuration", "release" }, "cs2x: option '--configuration' is given twice.")]
    public void The_option_is_given_once_with_a_name(string[] arguments, string message)
    {
        string directory = Output("usage-" + arguments.Length);
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(new[] { App, "-o", directory }.Concat(arguments).ToArray());
        Assert.Equal(2, refused.ExitCode);
        Assert.Contains(message, refused.Error);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    [Theory]
    [InlineData("javac", "src/program/Program.java")]
    [InlineData("js", "App.js")]
    [InlineData("cpython", "App.py")]
    [InlineData("brightscript", "source/App.brs")]
    public void Every_target_reads_its_projects_with_the_configuration(string compiler, string file)
    {
        foreach ((string configuration, string method) in new[] { ("debug", "ReadAsDebug"), ("profile", "ReadAsProfile") })
        {
            string directory = Output(compiler + "-" + configuration);
            TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(App, "-o", directory, "--quiet", "--compiler", compiler, "--output-type", "exe-source", "--configuration", configuration);
            Assert.True(written.ExitCode == 0, written.Output + written.Error);
            string source = File.ReadAllText(Path.Combine(directory, file.Replace('/', Path.DirectorySeparatorChar)));
            Assert.Contains(method, source, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("ReadAsRelease", source, StringComparison.OrdinalIgnoreCase);
        }
    }
}

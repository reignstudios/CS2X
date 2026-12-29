using CS2X.Core.Projects;
using CS2X.Emitter.C;
using CS2X.Emitter.HLSL;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests that "cs2x" takes a solution file (.sln or .slnx) where it takes a project: the solution
/// leads to the one project that is the program, and "--project" names it where there are several.
/// No C compiler is needed: the generated C is read.
///
/// Tests\Solutions\Paths is a solution in both forms with a program (App), a class library
/// (Library) and an ordinary .NET program that is no program of CS2X (Tool). App has a source
/// file that its project names with "$(SolutionDir)".
/// </summary>
public sealed class SolutionTests
{
    private static string Paths => Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Solutions", "Paths");

    private static string Output(string name) => Path.Combine(TestEnvironment.ArtifactsDirectory, "solutions", name);

    /// <summary>A solution file in the XML form, in a folder of its own, that names the test programs given.</summary>
    private static string SolutionOf(string name, params string[] apps)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "solutions", name + "-solution");
        if (Directory.Exists(directory)) Directory.Delete(directory, true);
        Directory.CreateDirectory(directory);
        string file = Path.Combine(directory, name + ".slnx");
        File.WriteAllText(file, "<Solution>\n" + string.Concat(apps.Select(app => $"  <Project Path=\"{ProjectLoader.ResolveProjectFile(TestEnvironment.AppDirectory(app))}\" />\n")) + "</Solution>\n");
        return file;
    }

    [Theory]
    [InlineData("Paths.sln")]
    [InlineData("Paths.slnx")]
    public void Both_forms_name_the_same_projects(string file)
    {
        SolutionFile solution = SolutionFile.Read(Path.Combine(Paths, file));

        // The solution folder "Programs" is a project in the text form, and no project here.
        Assert.Equal(
            new[] { Path.Combine(Paths, "App", "App.csproj"), Path.Combine(Paths, "Library", "Library.csproj"), Path.Combine(Paths, "Tool", "Tool.csproj") },
            solution.Projects);
        Assert.Equal(Paths + Path.DirectorySeparatorChar, solution.Properties["SolutionDir"]);
        Assert.Equal("Paths", solution.Properties["SolutionName"]);
        Assert.Equal(file, solution.Properties["SolutionFileName"]);
    }

    [Theory]
    [InlineData("Paths.sln")]
    [InlineData("Paths.slnx")]
    public void A_solution_with_one_program_builds_it(string file)
    {
        // Library is no executable and Tool references no core library: App is the program.
        string directory = Output(file.Replace('.', '-'));
        TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(Path.Combine(Paths, file), "-o", directory, "--output-type", "exe-source");
        Assert.True(built.ExitCode == 0, built.Error);

        // Shared\Message.cs is found through $(SolutionDir), and Library through the reference of the project.
        string source = File.ReadAllText(Path.Combine(directory, "App.c"));
        Assert.Contains("found from the folder of the solution", source);
        Assert.Contains("Numbers_Twice", source);
    }

    [Fact]
    public void A_project_alone_has_no_folder_of_a_solution()
    {
        // As with MSBuild: $(SolutionDir) is of a build that starts at the solution.
        TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(Path.Combine(Paths, "App"), "-o", Output("alone"));
        Assert.Equal(1, built.ExitCode);
        Assert.Contains("CS0103", built.Error);
        Assert.Contains("'Message'", built.Error);
    }

    [Fact]
    public void A_folder_with_one_solution_and_no_project_is_that_solution()
    {
        string solution = SolutionOf("Single", "HelloWorld");
        string directory = Output("folder");
        TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(Path.GetDirectoryName(solution)!, "-o", directory, "--output-type", "exe-source");
        Assert.True(built.ExitCode == 0, built.Error);
        Assert.True(File.Exists(Path.Combine(directory, "HelloWorld.c")));
    }

    [Fact]
    public void A_folder_with_two_solutions_needs_the_file()
    {
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Paths, "-o", Output("two-solutions"));
        Assert.Equal(1, refused.ExitCode);
        Assert.Contains("More than one solution file was found", refused.Error);
    }

    [Fact]
    public void A_solution_with_several_programs_needs_a_name()
    {
        string solution = SolutionOf("Several", "HelloWorld", "Arrays");
        string directory = Output("several");
        if (Directory.Exists(directory)) Directory.Delete(directory, true);

        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(solution, "-o", directory);
        Assert.Equal(1, refused.ExitCode);
        Assert.Contains("has 2 programs for the target 'c', and a run builds one: HelloWorld, Arrays. Name one with --project <name>.", refused.Error);
        Assert.False(Directory.Exists(directory), "A run without a program must not write anything.");

        foreach (string name in new[] { "Arrays", "arrays.csproj", Path.Combine(TestEnvironment.AppDirectory("Arrays"), "Arrays.csproj") })
        {
            TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(solution, "--project", name, "-o", directory, "--output-type", "exe-source");
            Assert.True(built.ExitCode == 0, built.Error);
            Assert.True(File.Exists(Path.Combine(directory, "Arrays.c")));
            Assert.False(File.Exists(Path.Combine(directory, "HelloWorld.c")));
            Directory.Delete(directory, true);
        }

        TestEnvironment.CommandLineResult unknown = TestEnvironment.CommandLine(solution, "--project", "Strings", "-o", directory);
        Assert.Equal(1, unknown.ExitCode);
        Assert.Contains("has no C# project 'Strings'. Its projects are: HelloWorld, Arrays.", unknown.Error);
    }

    [Fact]
    public void A_named_project_that_is_no_program_gets_the_error_of_the_compiler()
    {
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Path.Combine(Paths, "Paths.slnx"), "--project", "Library", "-o", Output("library"));
        Assert.Equal(1, refused.ExitCode);
        Assert.Contains("Project 'Library' is not an executable", refused.Error);
    }

    [Fact]
    public void The_programs_of_a_solution_are_those_of_the_target()
    {
        // No project of the solution references the core library of HLSL.
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Path.Combine(Paths, "Paths.slnx"), "--compiler", "fxc", "-o", Output("hlsl"));
        Assert.Equal(1, refused.ExitCode);
        Assert.Contains("has no program for the target 'hlsl': such a program is a project that references the core library CS2X.CoreLib.HLSL.", refused.Error);

        // The solution of CS2X itself: the shaders are the programs of HLSL, which need no Main, and none of them is one of C.
        string repository = Path.Combine(TestEnvironment.RepositoryRoot, "CS2X.slnx");
        var shaders = Assert.Throws<ProjectLoadException>(() => ProjectLoader.ResolveProgram(repository, null, HlslCompiler.BuildProperties, HlslCompiler.Target.CoreLibrary, HlslCompiler.Target.StartsAtMain, "hlsl"));
        Assert.Contains("Simple, Textured. Name one", shaders.Message);
        var programs = Assert.Throws<ProjectLoadException>(() => ProjectLoader.ResolveProgram(repository, null, null, CCompiler.Target.CoreLibrary, CCompiler.Target.StartsAtMain, "c"));
        Assert.Contains("HelloWorld", programs.Message);
        Assert.DoesNotContain("Textured", programs.Message);
        Assert.DoesNotContain("CS2X.CLI", programs.Message);
        Assert.DoesNotContain("CS2X.Tests", programs.Message);
    }

    [Fact]
    public void The_option_is_for_a_solution()
    {
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(TestEnvironment.AppDirectory("HelloWorld"), "--project", "HelloWorld", "-o", Output("no-solution"));
        Assert.Equal(1, refused.ExitCode);
        Assert.Contains("'--project HelloWorld' chooses a project of a solution", refused.Error);
    }
}

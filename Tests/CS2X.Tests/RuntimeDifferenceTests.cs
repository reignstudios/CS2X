using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// What a CS2X program does differently from .NET at run time, as DOCS.md says under "Runtime
/// differences from .NET": the programs under Tests/Runtime, on both targets. Their
/// expected.txt is what CS2X prints and dotnet.txt is what .NET prints, so a change to either
/// order is noticed here.
///
/// StaticConstructorOrder: CS2X runs the static constructor of a type before the arguments of
/// the call, assignment or "new" that makes it run, and .NET after them.
/// </summary>
public sealed class RuntimeDifferenceTests
{
    private const string StaticConstructorOrder = "Runtime/StaticConstructorOrder";

    private static string Text(string program, string file)
    {
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(TestEnvironment.ProgramDirectory(program), file)));
    }

    [Theory]
    [InlineData("gcc")]
    [InlineData("clang")]
    [InlineData("msvc")]
    public void C_runs_a_static_constructor_before_the_arguments_of_what_makes_it_run(string compiler)
    {
        CToolchain? toolchain = CToolchainLocator.Find(compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");

        CCompileResult compiled = TestEnvironment.Transpile(StaticConstructorOrder, COutputMode.SingleFile, BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain!);
        Assert.True(built.Success, $"Building with {compiler} failed:\n{built.Log}");

        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
        Assert.Equal(Text(StaticConstructorOrder, "expected.txt"), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.True(run.ExitCode == 0, $"Exit code {run.ExitCode}.\nStandard error:\n{run.StandardError}");
    }

    [Fact]
    public void JavaScript_runs_a_static_constructor_before_the_arguments_of_what_makes_it_run()
    {
        JSTestEnvironment.SkipWithoutNode();
        JSTestEnvironment.AssertRuns(StaticConstructorOrder, BuildOptions.Default);
    }

    [Fact]
    public void The_order_that_is_documented_as_different_is_different_from_the_one_of_dotnet()
    {
        string cs2x = Text(StaticConstructorOrder, "expected.txt");
        string dotnet = Text(StaticConstructorOrder, "dotnet.txt");
        Assert.NotEqual(dotnet, cs2x);
        Assert.Equal(dotnet.Split('\n').Order(StringComparer.Ordinal), cs2x.Split('\n').Order(StringComparer.Ordinal));
        Assert.Contains("static constructor of Registry\nargument of Registry.Add\nRegistry.Add\n", cs2x);
        Assert.Contains("argument of Registry.Add\nstatic constructor of Registry\nRegistry.Add\n", dotnet);
    }
}

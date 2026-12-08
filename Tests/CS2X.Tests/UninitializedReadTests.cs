using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Locals of generated functions start uninitialized unless a build has --stack-nulling, so a
/// program must never read one it has not assigned. AppTests and OptionAppTests fail when a C
/// compiler reports such a read (TestEnvironment.AssertNoUninitializedRead). This test shows that
/// the report is really there to be seen: it adds a function that reads an unassigned local to a
/// generated program and expects each compiler, as the tests invoke it, to say so.
/// </summary>
public sealed class UninitializedReadTests
{
    private const string Probe =
        "\n/* Added by UninitializedReadTests: reads a local that was never assigned. */\n" +
        "int cs2x_test_unassigned(int flag);\n" +
        "int cs2x_test_unassigned(int flag)\n" +
        "{\n" +
        "    int value;\n" +
        "    return value + flag;\n" +
        "}\n";

    private static readonly Lazy<CCompileResult> Transpiled = new(() =>
    {
        CCompileResult compiled = TestEnvironment.Transpile("Apps/HelloWorld", COutputMode.SingleFile, BuildOptions.Default, "unassigned");
        if (compiled.Success) File.AppendAllText(compiled.Emit!.SourceFiles[0], Probe);
        return compiled;
    });

    [Theory]
    [InlineData("gcc")]
    [InlineData("clang")]
    [InlineData("msvc")]
    public void A_read_of_an_unassigned_local_is_reported(string compiler)
    {
        CToolchain? toolchain = CToolchainLocator.Find(compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");

        CCompileResult compiled = Transpiled.Value;
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain!);
        Assert.True(built.Success, $"Building with {compiler} failed:\n{built.Log}");
        Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => TestEnvironment.AssertNoUninitializedRead(built));
    }
}

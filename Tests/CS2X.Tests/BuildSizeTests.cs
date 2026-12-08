using System.Text;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// An optimized build passes each C compiler the options that keep what nothing uses out of the
/// executable (CBuilder.SizeCompileOptions and SizeLinkOptions). This test shows the effect instead
/// of comparing command lines: it adds a function that nothing calls to a generated program and
/// looks for it in the executable.
///   Clang and MSVC   the linker leaves the function and its string out of an optimized build.
///   GCC (MinGW-w64)  keeps unreferenced code (measured: removing it saves about 1 %), but an
///                    optimized build has no symbol table, so the name of the function is gone.
/// A build without optimization (cs2x --debug) keeps both, which also shows that the test can see them.
/// </summary>
public sealed class BuildSizeTests
{
    private const string FunctionName = "cs2x_test_unreferenced_function";
    private const string Text = "cs2x-test-unreferenced-text";

    private const string Probe =
        "\n/* Added by BuildSizeTests: a function that nothing calls. */\n" +
        "const char* " + FunctionName + "(void);\n" +
        "const char* " + FunctionName + "(void)\n" +
        "{\n" +
        "    return \"" + Text + "\";\n" +
        "}\n";

    private static readonly Lazy<CCompileResult> Transpiled = new(() =>
    {
        CCompileResult compiled = TestEnvironment.Transpile("Apps/HelloWorld", COutputMode.SingleFile, BuildOptions.Default, "unreferenced");
        if (compiled.Success) File.AppendAllText(compiled.Emit!.SourceFiles[0], Probe);
        return compiled;
    });

    private static bool Contains(byte[] data, string text)
    {
        return data.AsSpan().IndexOf(Encoding.ASCII.GetBytes(text)) >= 0;
    }

    private static byte[] Build(CToolchain toolchain, bool optimize)
    {
        CCompileResult compiled = Transpiled.Value;
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain, new CBuildOptions { Optimize = optimize });
        Assert.True(built.Success, $"Building with {toolchain.Name} failed:\n{built.Log}");
        return File.ReadAllBytes(built.ExecutablePath!);
    }

    [Theory]
    [InlineData("gcc")]
    [InlineData("clang")]
    [InlineData("msvc")]
    public void An_optimized_executable_leaves_out_what_the_toolchain_can_drop(string compiler)
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "The size options were measured and are applied on Windows only.");
        CToolchain? toolchain = CToolchainLocator.Find(compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");

        byte[] plain = Build(toolchain!, optimize: false);
        byte[] optimized = Build(toolchain!, optimize: true);

        if (toolchain!.Kind == CCompilerKind.Gcc)
        {
            Assert.True(Contains(plain, FunctionName), "The executable built without optimization has no symbol table.");
            Assert.False(Contains(optimized, FunctionName), "The optimized executable still has a symbol table.");
        }
        else
        {
            Assert.True(Contains(plain, Text), "The executable built without optimization does not contain the unreferenced function.");
            Assert.False(Contains(optimized, Text), "The optimized executable still contains a function that nothing calls.");
        }
    }
}

using CS2X.Core;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using CS2X.Emitter.HLSL;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Native code of a program's own (SPEC.md, "Native code"): an extern member with
/// [CS2X.Native("...")] is what the attribute names in the target language, in a project as in
/// the core library. CS2X writes it and does not check that the target has it. An extern
/// member without the attribute has nothing to be and is refused.
///
/// This class has the C target, which has had it from the start, and the HLSL target. The
/// other targets have it in their own tests (An_extern_member_of_a_project_is_what_its_attribute_names
/// in JSTargetTests, JavaTargetTests, PythonTargetTests and BrightScriptTargetTests).
/// </summary>
public sealed class NativeCodeTests
{
    private const string Program = "C/NativeCode";
    private const string Unnamed = "C/NativeCodeUnnamed";

    [Fact]
    public void C_writes_the_call_of_the_function_and_declares_nothing()
    {
        CCompileResult compiled = TestEnvironment.Transpile(Program, COutputMode.SingleFile, BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        string source = TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(compiled.Emit!.SourceFiles, file => Path.GetFileName(file) == "NativeCode.c")));

        Assert.Contains("floor(7.75)", source);
        Assert.Contains("fabs(-2.5)", source);
        Assert.Contains("fmod(7.5, 2.0)", source);

        // No function of the program stands for the extern method, and nothing declares the C function:
        // <math.h>, which the runtime includes, does.
        Assert.DoesNotContain("Program_Floor", source);
        Assert.DoesNotContain("Program_Magnitude", source);
        Assert.DoesNotContain("double fabs(", source);
    }

    [Theory]
    [InlineData("clang")]
    [GccData]
    [InlineData("msvc")]
    public void C_calls_the_function_an_extern_method_of_a_project_names(string compiler)
    {
        CToolchain? toolchain = CToolchainLocator.Find(compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");

        CCompileResult compiled = TestEnvironment.Transpile(Program, COutputMode.SingleFile, BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain!);
        Assert.True(built.Success, $"Building with {compiler} failed:\n{built.Log}");

        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
        Assert.Equal(TestEnvironment.ExpectedOutput(Program, BuildOptions.Default), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.True(run.ExitCode == 0, $"Exit code {run.ExitCode}.\nStandard error:\n{run.StandardError}");
    }

    [Fact]
    public void C_refuses_an_extern_method_without_the_attribute_where_Main_reaches_it()
    {
        CCompileResult compiled = TestEnvironment.Transpile(Unnamed, COutputMode.SingleFile, BuildOptions.Default);
        Assert.False(compiled.Success);
        Assert.Null(compiled.Emit);

        // Program.Unused has no attribute either and is not reached: the compiler reads only what Main can reach.
        CompilerDiagnostic error = Assert.Single(compiled.Diagnostics, diagnostic => diagnostic.IsError);
        Assert.Equal("CS2X2001", error.Id);
        Assert.Contains("Extern method 'Program.Now()' needs a [CS2X.Native(\"name\")] attribute naming the native function.", error.Message);
    }

    [Theory]
    [InlineData("hlsl-3.0")]
    [InlineData("hlsl-5.0")]
    [InlineData("hlsl-6.0")]
    public void HLSL_writes_the_function_an_extern_method_of_a_project_names(string platform)
    {
        // Hlsl.Width is "fwidth" and Hlsl.Smooth "smoothstep", in a static class of the project, and Edge.Slope is
        // "ddx", in the shader itself: each is written as the function of HLSL its attribute names.
        string source = HlslTestEnvironment.Source("NativeCode", "Edge", platform);
        Assert.Contains("float width = fwidth(input.UV.x) + ddx(input.UV.y);", source);
        Assert.Contains("float edge = smoothstep(0.5 - width, 0.5 + width, input.UV.x);", source);
        Assert.DoesNotContain("Hlsl_Width", source);
        Assert.DoesNotContain("Slope", source);
    }

    [Theory]
    [InlineData("hlsl-3.0")]
    [InlineData("hlsl-5.0")]
    [InlineData("hlsl-6.0")]
    public void HLSL_compiles_the_function_an_extern_method_of_a_project_names(string platform)
    {
        // fxc and dxc have the three functions, so the shader compiles: that they do is not checked by CS2X.
        HlslTestEnvironment.SkipWithoutCompiler(platform);
        HlslBuildResult built = HlslTestEnvironment.Build("NativeCode", platform);
        Assert.True(built.Success, string.Join("\n", built.Diagnostics));
        Assert.Empty(built.Diagnostics);
    }
}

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
/// member without the attribute has nothing to be and is refused, and so is an extern
/// constructor of a type that has no attribute: what it makes is a value of the target.
///
/// A shader project may also say what a member is in each shader language side by side,
/// [Hlsl("frac"), Glsl("fract"), Msl("fract")], as the core library of the shader targets does:
/// those tests are in ShaderCoreLibraryTests.
///
/// This class has the C target, which has had it from the start, and the HLSL target. The
/// other targets have it in their own tests (the tests named An_extern_... in JSTargetTests,
/// JavaTargetTests, PythonTargetTests and BrightScriptTargetTests).
/// </summary>
public sealed class NativeCodeTests
{
    private const string Program = "C/NativeCode";
    private const string Unnamed = "C/NativeCodeUnnamed";
    private const string Members = "C/NativeMembers";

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

    [Fact]
    public void C_writes_the_functions_of_extern_properties_and_of_an_extern_constructor()
    {
        // A property that is read is a call of its function, one that is written a call with the value, and a struct
        // with [CS2X.Native] is the C type of that name: "new" of it is a call of the function its extern constructor
        // names, its fields are the members their attributes name, and an instance member takes its address.
        CCompileResult compiled = TestEnvironment.Transpile(Members, COutputMode.SingleFile, BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        string source = TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(compiled.Emit!.SourceFiles, file => Path.GetFileName(file) == "NativeMembers.c")));

        Assert.Contains("WriteLine__Int32(demo_limit());", source);
        Assert.Contains("demo_counter_set(5);", source);
        Assert.Contains("demo_counter_set(demo_counter_get() + 2);", source);
        Assert.Contains("demo_division division;", source);
        Assert.Contains("division = demo_divide(17, 5);", source);
        Assert.Contains("division.quotient", source);
        Assert.Contains("demo_division_sum(&division)", source);

        // The type is the one of the header of the project, which is part of the file.
        Assert.Contains("typedef struct demo_division", source);
        Assert.DoesNotContain("struct Division", source);
    }

    [Theory]
    [InlineData("clang")]
    [GccData]
    [InlineData("msvc")]
    public void C_calls_the_functions_of_extern_properties_and_of_an_extern_constructor(string compiler)
    {
        CToolchain? toolchain = CToolchainLocator.Find(compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");

        CCompileResult compiled = TestEnvironment.Transpile(Members, COutputMode.SingleFile, BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain!);
        Assert.True(built.Success, $"Building with {compiler} failed:\n{built.Log}");

        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
        Assert.Equal(TestEnvironment.ExpectedOutput(Members, BuildOptions.Default), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.True(run.ExitCode == 0, $"Exit code {run.ExitCode}.\nStandard error:\n{run.StandardError}");
    }

    [Fact]
    public void C_refuses_an_extern_constructor_of_a_type_CS2X_writes()
    {
        CCompileResult compiled = TestEnvironment.Transpile("C/NativeConstructor", COutputMode.SingleFile, BuildOptions.Default);
        Assert.False(compiled.Success);
        Assert.Null(compiled.Emit);

        CompilerDiagnostic error = Assert.Single(compiled.Diagnostics, diagnostic => diagnostic.IsError);
        Assert.Equal("CS2X2001", error.Id);
        Assert.Contains("Extern constructor 'Table.Table()' needs a [CS2X.Native(\"name\")] attribute on its type 'Table' as well: it makes a value of the target, and the type has to name what that is.", error.Message);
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

    [Theory]
    [InlineData("hlsl-3.0")]
    [InlineData("hlsl-5.0")]
    [InlineData("hlsl-6.0")]
    public void HLSL_writes_what_an_extern_constructor_and_extern_properties_of_a_project_name(string platform)
    {
        // Tint is "float4": "new" of it is the constructor of HLSL its extern constructor names, and its extern
        // properties are the members their attributes name, read and written.
        string source = HlslTestEnvironment.Source("NativeMembers", "Tinted", platform);
        Assert.Contains("float4 tint = float4(1.0, 0.5, 0.25, 1.0);", source);
        Assert.Contains("tint.a = input.UV.x;", source);
        Assert.Contains("tint.rgb = tint.rgb * input.UV.y;", source);
        Assert.Contains("return float4(tint.rgb, tint.a);", source);
        Assert.DoesNotContain("Tint", source.Replace("Tinted", "").Replace("TintVertex", "").Replace("TintPixel", ""));
    }

    [Theory]
    [InlineData("hlsl-3.0")]
    [InlineData("hlsl-5.0")]
    [InlineData("hlsl-6.0")]
    public void HLSL_compiles_what_an_extern_constructor_and_extern_properties_of_a_project_name(string platform)
    {
        HlslTestEnvironment.SkipWithoutCompiler(platform);
        HlslBuildResult built = HlslTestEnvironment.Build("NativeMembers", platform);
        Assert.True(built.Success, string.Join("\n", built.Diagnostics));
        Assert.Empty(built.Diagnostics);
    }
}

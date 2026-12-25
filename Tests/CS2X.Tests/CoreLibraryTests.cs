using CS2X.Core;
using CS2X.Core.Platforms;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// What the core library of the C target has in native code of its own (DOCS.md, "The core
/// library: differences from .NET"): System.Diagnostics.Stopwatch with System.TimeSpan,
/// System.IO.FileStream, Environment.ProcessorCount, the float functions of System.MathF, and
/// [MethodImpl(MethodImplOptions.AggressiveInlining)] as a wish to the C compiler. The programs
/// are under Tests/C; each prints what .NET prints (Tests\reference.ps1 makes expected.txt from
/// .NET), and is built in the forms generated C has: a single file and many, as the C standard
/// of the platform and as strict C89, and for WebAssembly, the hosted platform this machine
/// can run.
///
/// The members every target has (Math.Clamp, Math.Round, MathF.Round, Array.Empty,
/// Random.NextSingle, Encoding.ASCII, the attribute) are the program Tests/Apps/LibraryMembers,
/// and Array.Clone is the program Tests/Apps/ArrayClone; the tests of every target run both.
/// CoreLibraryTargetTests runs the clock and the number of processors on the other targets.
/// </summary>
public sealed class CoreLibraryTests
{
    /// <summary>True when the programs of the hosted platforms are built and run in this test run (TheoryWhen).</summary>
    public static bool HostedInThisRun => TestEnvironment.HostedInThisRun;

    // TimedWorkers uses the clock, the files and the number of processors in a program with threads: in a single
    // file their native code is one C file with the thread runtime, and no name of one may be a name of another.
    // LongToFloat is here for the conversion of a 64-bit integer to a float, which is a function of the runtime
    // with some compilers (cs2x_runtime.h; PlatformBuildTests builds it with the Visual C++ of every Windows).
    private static readonly string[] Programs = { "Stopwatch", "Files", "MathFloat", "Inlining", "TimedWorkers", "LongToFloat" };

    private static readonly string[] Forms = { "single", "multi", "c89" };

    public static IEnumerable<TheoryDataRow<string, string, string>> Builds()
    {
        foreach (string compiler in new[] { "clang", "gcc", "msvc" })
        {
            foreach (string program in Programs)
            {
                foreach (string form in Forms)
                {
                    var row = new TheoryDataRow<string, string, string>(compiler, program, form);
                    if (compiler == "gcc" && !TestEnvironment.GccInThisRun) row.Skip = GccDataAttribute.OnlyOnLinux;
                    yield return row;
                }
            }
        }
    }

    /// <summary>
    /// Runs a program in a folder of its own that is empty, as the programs that make files
    /// expect, and returns what it printed.
    /// </summary>
    private static string Run(CBuildResult built, string folder)
    {
        string work = Path.Combine(Path.GetDirectoryName(built.ExecutablePath!)!, "run-" + folder);
        if (Directory.Exists(work)) Directory.Delete(work, recursive: true);
        Directory.CreateDirectory(work);
        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), workingDirectory: work, timeout: TimeSpan.FromMinutes(2));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
        Assert.True(run.ExitCode == 0, $"Exit code {run.ExitCode}.\nStandard output:\n{run.StandardOutput}\nStandard error:\n{run.StandardError}");
        return TestEnvironment.NormalizeNewlines(run.StandardOutput);
    }

    private static CCompileResult Transpile(string program, string form, BuildOptions options)
    {
        CCompileResult compiled = TestEnvironment.Transpile(
            "C/" + program, form == "multi" ? COutputMode.MultipleFiles : COutputMode.SingleFile, options, variant: form == "c89" ? "c89" : null);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        return compiled;
    }

    [Theory]
    [MemberData(nameof(Builds))]
    public void Prints_what_dotnet_prints(string compiler, string program, string form)
    {
        CToolchain? toolchain = CToolchainLocator.Find(compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");

        CCompileResult compiled = Transpile(program, form, BuildOptions.Default);
        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain!, form == "c89" ? new CBuildOptions { Standard = CStandard.C89 } : null);
        Assert.True(built.Success, $"Building with {compiler} failed:\n{built.Log}");
        if (form == "c89") Assert.Contains(toolchain!.Kind == CCompilerKind.Msvc ? " /Za " : " -std=c89 -pedantic-errors ", built.Log);

        Assert.Equal(TestEnvironment.ExpectedOutput("C/" + program, BuildOptions.Default), Run(built, toolchain!.Name));

        if (program == "Files")
        {
            // The name with characters outside ASCII reached the system as it is.
            string work = Path.Combine(Path.GetDirectoryName(built.ExecutablePath!)!, "run-" + toolchain.Name);
            Assert.True(File.Exists(Path.Combine(work, "cs2x-files-\u00e4\u4e2d.bin")), "The file with a name outside ASCII is not there.");
            Assert.Equal(1048576, new FileInfo(Path.Combine(work, "cs2x-files.bin")).Length);
        }
    }

    [Theory]
    [InlineData("clang")]
    [GccData]
    [InlineData("msvc")]
    public void Argument_checks_find_what_dotnet_finds(string compiler)
    {
        CToolchain? toolchain = CToolchainLocator.Find(compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");

        CCompileResult compiled = Transpile("CheckedMembers", "single", BuildOptions.ArgumentChecksOnly);
        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain!);
        Assert.True(built.Success, $"Building with {compiler} failed:\n{built.Log}");
        Assert.Equal(TestEnvironment.ExpectedOutput("C/CheckedMembers", BuildOptions.ArgumentChecksOnly), Run(built, toolchain!.Name));
    }

    [Theory]
    [InlineData("clang")]
    [GccData]
    [InlineData("msvc")]
    public void ProcessorCount_is_the_number_of_processors_of_the_machine(string compiler)
    {
        CToolchain? toolchain = CToolchainLocator.Find(compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");

        CCompileResult compiled = Transpile("Processors", "single", BuildOptions.Default);
        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain!);
        Assert.True(built.Success, $"Building with {compiler} failed:\n{built.Log}");

        // .NET takes from the number what a limit on the process takes (an affinity mask, the quota of a
        // container), and a CS2X program does not: it is never below what .NET says, and the same without a limit.
        int count = int.Parse(Run(built, toolchain!.Name).Trim(), System.Globalization.CultureInfo.InvariantCulture);
        Assert.True(count >= Environment.ProcessorCount, $"{count} processors, and .NET says {Environment.ProcessorCount}.");
        Assert.True(count <= 4096, $"{count} processors.");
    }

    public static IEnumerable<TheoryDataRow<string, string>> HostedBuilds()
    {
        foreach (string program in new[] { "Stopwatch", "Files", "MathFloat", "Inlining", "Processors", "TimedWorkers", "LongToFloat" })
        {
            yield return new TheoryDataRow<string, string>("wasm-2.0", program);
            yield return new TheoryDataRow<string, string>("asmjs", program);
        }
    }

    /// <summary>
    /// The hosted platforms of Emscripten have all of it: a clock (the one of the host), the
    /// files of the C library (in the memory of the program, unless its host gives it others)
    /// and a number of processors (1 for a program without threads). A WebAssembly program is
    /// run by node.js; an asm.js program is for a browser and is built only.
    /// </summary>
    [TheoryWhen(nameof(HostedInThisRun))]
    [MemberData(nameof(HostedBuilds))]
    public void Builds_for_a_hosted_platform_and_where_this_machine_runs_it_prints_the_same(string name, string program)
    {
        HostedPlatform platform = Assert.IsType<HostedPlatform>(TestEnvironment.FindPlatform(name));
        CToolchain toolchain = TestEnvironment.HostedToolchain(platform);

        CCompileResult compiled = TestEnvironment.Transpile("C/" + program, COutputMode.SingleFile, BuildOptions.Default, platform: platform);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain);
        Assert.True(built.Success, $"Building for {platform.FullName} failed:\n{built.Log}");
        Assert.Contains(" -fno-math-errno ", built.Log);
        if (built.RunCommand.Count == 0) return;

        ProcessResult run = built.Run(Array.Empty<string>(), TimeSpan.FromMinutes(5));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
        Assert.True(run.ExitCode == 0, $"Exit code {run.ExitCode}.\nStandard error:\n{run.StandardError}");
        string output = TestEnvironment.NormalizeNewlines(run.StandardOutput);
        if (program == "Processors") Assert.True(int.Parse(output.Trim(), System.Globalization.CultureInfo.InvariantCulture) >= 1, output);
        else Assert.Equal(TestEnvironment.ExpectedOutput("C/" + program, BuildOptions.Default), output);
    }

    /// <summary>
    /// Native Client has no clock in cs2x_clock.c, and a program for it that uses a Stopwatch
    /// does not build: the C says so (#error), in preference to a Stopwatch that measures
    /// nothing. (No Native Client SDK is needed to see it: the text is the same for every compiler.)
    /// </summary>
    [Fact]
    public void A_platform_without_a_clock_is_an_error_of_the_C_compiler_and_no_Stopwatch_that_throws()
    {
        string clock = File.ReadAllText(Path.Combine(TestEnvironment.RepositoryRoot, "CS2X.CoreLib.C", "Native", "cs2x_clock.c"));
        Assert.Contains("#error \"CS2X: System.Diagnostics.Stopwatch needs a clock that measures real time, and cs2x_clock.c has none for this platform.\"", clock);
        Assert.DoesNotContain("__native_client__", clock);
    }

    // ---- What a program has of the native runtime --------------------------------------------------

    [Theory]
    [InlineData("Stopwatch", "cs2x_stopwatch_timestamp(void)", true)]
    [InlineData("Files", "cs2x_file_open(cs2x_string* path", true)]
    [InlineData("Processors", "cs2x_processor_count(void)", true)]
    [InlineData("MathFloat", "cs2x_stopwatch_timestamp(void)", false)]
    [InlineData("MathFloat", "cs2x_file_open(cs2x_string* path", false)]
    [InlineData("MathFloat", "cs2x_processor_count(void)", false)]
    [InlineData("Stopwatch", "cs2x_file_open(cs2x_string* path", false)]
    [InlineData("Files", "cs2x_stopwatch_timestamp(void)", false)]
    public void A_program_has_the_native_code_of_what_it_uses_and_no_other(string program, string function, bool has)
    {
        // The clock, the files and the number of processors are native features: a program without a Stopwatch
        // has no clock, and the C compiler never sees the system headers the clock needs.
        string source = Source(Transpile(program, "single", BuildOptions.Default), program);
        Assert.Equal(has, source.Contains(function, StringComparison.Ordinal));
    }

    private static string Source(CCompileResult compiled, string program)
    {
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(compiled.Emit!.SourceFiles, file => Path.GetFileName(file) == program + ".c")));
    }

    // ---- MathF -------------------------------------------------------------------------------------

    [Fact]
    public void MathF_calls_the_float_functions_of_C99_and_the_double_functions_in_C89()
    {
        string source = Source(Transpile("MathFloat", "single", BuildOptions.Default), "MathFloat");

        // The program calls the functions of the runtime, which are one or the other by the C standard of the build.
        Assert.Contains("cs2x_mathf_sin(", source);
        Assert.Contains("cs2x_mathf_pow(", source);
        Assert.Contains("cs2x_mathf_sqrt(", source);
        Assert.Contains(
            "#if defined(__STDC_VERSION__) && __STDC_VERSION__ >= 199901L\n" +
            "cs2x_single cs2x_mathf_pow(cs2x_single value, cs2x_single power) { return powf(value, power); }\n" +
            "cs2x_single cs2x_mathf_sin(cs2x_single value) { return sinf(value); }\n" +
            "cs2x_single cs2x_mathf_cos(cs2x_single value) { return cosf(value); }\n" +
            "#else\n" +
            "cs2x_single cs2x_mathf_pow(cs2x_single value, cs2x_single power) { return (cs2x_single)pow((cs2x_double)value, (cs2x_double)power); }\n",
            source);
        Assert.Contains("CS2X_SMALL cs2x_single cs2x_mathf_sqrt(cs2x_single value) { return sqrtf(value); }\n", source);
        Assert.Contains("CS2X_SMALL cs2x_single cs2x_mathf_sqrt(cs2x_single value) { return (cs2x_single)sqrt((cs2x_double)value); }\n", source);
        Assert.Contains("CS2X_SMALL cs2x_double cs2x_math_round(cs2x_double value) { return rint(value); }\n", source);
    }

    // ---- [MethodImpl(MethodImplOptions.AggressiveInlining)] ----------------------------------------

    [Fact]
    public void AggressiveInlining_is_the_inline_of_C99_or_the_forceinline_of_Visual_Cpp_on_the_functions_of_a_single_file()
    {
        string source = Source(Transpile("Inlining", "single", BuildOptions.Default), "Inlining");

        // Every marked method: a static method, an instance method, a constructor, an operator, the accessor of
        // a property, a copy of a generic method, and one that calls itself.
        foreach (string marked in new[]
        {
            "cs2x_single Vec_Dot(", "Vec Vec_Scaled(", "cs2x_single Vec_get_Length(", "void Counter_Add(", "cs2x_int32 Counter_Twice(",
            "cs2x_int32 Counter_Factorial("
        })
        {
            Assert.Contains("\nstatic CS2X_AGGRESSIVE_INLINING " + marked, source);
        }
        Assert.Contains("static CS2X_AGGRESSIVE_INLINING Vec Vec_op_Addition(", source);
        Assert.Contains("static CS2X_AGGRESSIVE_INLINING cs2x_int32 Counter_First", source);
        Assert.Contains("static CS2X_AGGRESSIVE_INLINING cs2x_string* Counter_First", source);

        // The other values of the attribute, the attribute without a value and no attribute: nothing.
        foreach (string plain in new[] { "cs2x_int32 Counter_Total(", "cs2x_int32 Counter_Plain(", "cs2x_int32 Counter_Unmarked(", "void Program_Main(" })
        {
            Assert.Contains("\nstatic " + plain, source);
        }

        // The wish is the keyword of C99 for GCC and Clang, which they need not obey, the word of Visual C++ for
        // Visual C++, whose "inline" weighs too little (measured: cs2x_runtime.h), and nothing in C89.
        Assert.Contains(
            "#if defined(__STDC_VERSION__) && __STDC_VERSION__ >= 199901L\n" +
            "#if defined(_MSC_VER) && !defined(__clang__)\n#define CS2X_AGGRESSIVE_INLINING __forceinline\n#else\n#define CS2X_AGGRESSIVE_INLINING inline\n#endif\n" +
            "#else\n#define CS2X_AGGRESSIVE_INLINING\n#endif\n",
            source);
        Assert.DoesNotContain("always_inline", source);
    }

    [Fact]
    public void AggressiveInlining_is_nothing_in_multi_file_output()
    {
        // A function of multi-file output is defined in one file and called from others: "inline" there would
        // make a definition the other files cannot call.
        CCompileResult compiled = Transpile("Inlining", "multi", BuildOptions.Default);
        var generated = compiled.Emit!.SourceFiles.Concat(compiled.Emit.HeaderFiles).Where(file => !Path.GetFileName(file).StartsWith("cs2x_", StringComparison.Ordinal)).ToList();
        Assert.True(generated.Count > 2, "Multi-file output has a file for each type.");
        foreach (string file in generated) Assert.DoesNotContain("CS2X_AGGRESSIVE_INLINING", File.ReadAllText(file));
    }

    [Fact]
    public void A_program_without_the_attribute_has_no_inline_function_of_its_own()
    {
        CCompileResult compiled = TestEnvironment.Transpile("Apps/Structs", COutputMode.SingleFile, BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        string source = TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(compiled.Emit!.SourceFiles, file => Path.GetFileName(file) == "Structs.c")));
        Assert.DoesNotContain("static CS2X_AGGRESSIVE_INLINING ", source);
    }

    // ---- What the C compiler is told about math ----------------------------------------------------

    [Fact]
    public void GCC_and_Clang_are_told_that_math_functions_set_no_errno_and_Visual_Cpp_has_no_such_option()
    {
        var none = new Dictionary<string, string>();
        Assert.Equal(new[] { "-fno-math-errno" }, CBuilder.MathOptions(new CToolchain(CCompilerKind.Gcc, "gcc", "", none)));
        Assert.Equal(new[] { "-fno-math-errno" }, CBuilder.MathOptions(new CToolchain(CCompilerKind.Clang, "clang", "", none)));
        Assert.Empty(CBuilder.MathOptions(new CToolchain(CCompilerKind.Msvc, "msvc", "", none)));
    }

    [Theory]
    [InlineData("clang")]
    [GccData]
    [InlineData("msvc")]
    public void A_build_is_told_so_and_is_given_no_option_that_changes_what_a_float_is(string compiler)
    {
        CToolchain? toolchain = CToolchainLocator.Find(compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");

        CCompileResult compiled = Transpile("MathFloat", "single", BuildOptions.Default);
        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain!);
        Assert.True(built.Success, $"Building with {compiler} failed:\n{built.Log}");
        Assert.Equal(toolchain!.Kind != CCompilerKind.Msvc, built.Log.Contains(" -fno-math-errno ", StringComparison.Ordinal));

        // Nothing that lets a compiler compute a float another way, and no other level of optimization.
        foreach (string option in new[] { "-ffast-math", "-Ofast", "-O3", "-funsafe-math-optimizations", "-ffinite-math-only", "/fp:fast", "/Ox " })
        {
            Assert.DoesNotContain(option, built.Log);
        }
    }
}

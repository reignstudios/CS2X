using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// End-to-end tests of the vector types of System.Numerics (DOCS.md, "Vectors and SIMD"), which
/// only the C target has: the programs under Tests/Simd are transpiled, built with one C
/// compiler and the garbage collector of the test run, run, and their output compared with
/// expected.txt.
///
/// What a vector is in C is decided by the native header (cs2x_vectors.h), which has three
/// sides. Every program is built in each way that takes a different one, and must print the
/// same in all of them:
///   simd         the default build. On x64, GCC and Clang take the side of their vector types
///                and Visual C++ the side of the SSE2 intrinsics; on every other processor this
///                is the plain side.
///   no-simd      "cs2x --no-simd": the plain side, compiled as the C standard of the platform.
///   c89          the default C compiled as strict C89 (CBuildOptions.Standard), which a legacy
///                platform is: the plain side, with its functions as ordinary functions.
///   intrinsics   the default C with CS2X_SIMD_TEST_INTRINSICS defined, which makes GCC and
///                Clang take the side of Visual C++: that side is compiled and run on a machine
///                without Visual C++.
///   stress       PortableGC collecting at every allocation and overwriting what it frees: a
///                vector the collector moved, freed or put where a SIMD register cannot be
///                loaded from fails the test.
///
/// The programs are Vectors (Vector&lt;T&gt; with every element type), Geometry (Vector2, Vector3,
/// Vector4, Quaternion and Matrix4x4) and Checks (the checks of a build in the native code: it
/// fails them on purpose, so it is built with the options of its required-options.txt, as the
/// applications of Tests/Apps are).
///
/// A compiler that is not installed makes its tests report as skipped, never as passed.
/// </summary>
public abstract class SimdTests
{
    public const string TestIntrinsicsDefine = "CS2X_SIMD_TEST_INTRINSICS";

    protected abstract string Compiler { get; }

    /// <summary>True when the tests of the class are part of this test run (TheoryWhen): the tests of GCC are not on Windows.</summary>
    public static bool InThisRun => true;

    protected virtual COutputMode OutputMode => COutputMode.SingleFile;

    public static readonly string[] Builds = { "simd", "no-simd", "c89", "intrinsics", "stress" };

    /// <summary>The program that prints something else with SIMD than without. It has no expected.txt.</summary>
    private const string Accelerated = "Simd/Accelerated";

    internal static IEnumerable<string> SimdPrograms()
    {
        foreach (string directory in Directory.GetDirectories(TestEnvironment.SimdDirectory).OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
        {
            if (File.Exists(Path.Combine(directory, "expected.txt"))) yield return "Simd/" + Path.GetFileName(directory);
        }
    }

    public static IEnumerable<TheoryDataRow<string, string>> Programs()
    {
        foreach (string program in SimdPrograms())
        {
            foreach (string build in Builds) yield return new TheoryDataRow<string, string>(program, build);
        }
    }

    public static IEnumerable<TheoryDataRow<string>> AllBuilds() => Builds.Select(build => new TheoryDataRow<string>(build));

    /// <summary>Transpiles, builds and runs a program in one of the ways of <see cref="Builds"/>; each has a copy of the C of its own.</summary>
    private ProcessResult BuildAndRun(string program, string build, CToolchain toolchain)
    {
        bool simd = build != "no-simd";
        string? variant = build is "simd" or "no-simd" ? null : build == "stress" ? TestEnvironment.StressVariant : build;
        CCompileResult compiled = TestEnvironment.Transpile(program, OutputMode, TestEnvironment.RequiredOptions(program), variant, simd: simd);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        // The option is a macro for the native header, and nothing else is.
        Assert.Equal(!simd, compiled.Emit!.Defines.Contains(CEmitter.NoSimdDefine));

        if (build == "intrinsics")
        {
            lock (compiled.Emit.Defines)
            {
                if (!compiled.Emit.Defines.Contains(TestIntrinsicsDefine)) compiled.Emit.Defines.Add(TestIntrinsicsDefine);
            }
        }

        CBuildResult built = CBuilder.Build(compiled.Emit, toolchain, build == "c89" ? new CBuildOptions { Standard = CStandard.C89 } : null);
        Assert.True(built.Success, $"Building with {Compiler} ({build}) failed:\n{built.Log}");
        if (build == "c89") Assert.Contains(toolchain.Kind == CCompilerKind.Msvc ? " /Za " : " -std=c89 -pedantic-errors ", built.Log);
        TestEnvironment.AssertNoUninitializedRead(built);

        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
        Assert.True(run.ExitCode == 0, $"Exit code {run.ExitCode}.\nStandard error:\n{run.StandardError}");
        return run;
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Programs))]
    public void Prints_the_same_with_and_without_SIMD(string program, string build)
    {
        CToolchain? toolchain = CToolchainLocator.Find(Compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{Compiler}' was not found on this machine.");

        ProcessResult run = BuildAndRun(program, build, toolchain!);
        Assert.Equal(TestEnvironment.ExpectedOutput(program, TestEnvironment.RequiredOptions(program)), TestEnvironment.NormalizeNewlines(run.StandardOutput));
    }

    /// <summary>
    /// The builds above print the same, so they cannot tell which side of the header a build
    /// took. This program says it (Vector.IsHardwareAccelerated): SIMD is used on x64 by a
    /// build that is neither "cs2x --no-simd" nor strict C89, and nowhere else.
    /// </summary>
    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(AllBuilds))]
    public void Uses_SIMD_on_x64_unless_it_is_turned_off_or_the_C_is_C89(string build)
    {
        CToolchain? toolchain = CToolchainLocator.Find(Compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{Compiler}' was not found on this machine.");

        ProcessResult run = BuildAndRun(Accelerated, build, toolchain!);
        bool expected = TestEnvironment.MachineProcessor == CS2X.Core.Platforms.CpuArchitecture.X64 && build is "simd" or "intrinsics" or "stress";
        Assert.Equal($"accelerated: {expected}\ndot: 30\n", TestEnvironment.NormalizeNewlines(run.StandardOutput));
    }
}

public sealed class ClangSimdTests : SimdTests
{
    protected override string Compiler => "clang";
}

public sealed class MsvcSimdTests : SimdTests
{
    protected override string Compiler => "msvc";
}

public sealed class GccSimdTests : SimdTests
{
    public static new bool InThisRun => TestEnvironment.GccInThisRun;
    protected override string Compiler => "gcc";
}

public sealed class ClangMultiFileSimdTests : SimdTests
{
    protected override string Compiler => "clang";
    protected override COutputMode OutputMode => COutputMode.MultipleFiles;
}

public sealed class MsvcMultiFileSimdTests : SimdTests
{
    protected override string Compiler => "msvc";
    protected override COutputMode OutputMode => COutputMode.MultipleFiles;
}

public sealed class GccMultiFileSimdTests : SimdTests
{
    public static new bool InThisRun => TestEnvironment.GccInThisRun;
    protected override string Compiler => "gcc";
    protected override COutputMode OutputMode => COutputMode.MultipleFiles;
}

/// <summary>
/// What the vector types and "cs2x --no-simd" change in the C that is written, and what they
/// leave as it was: these tests read the C and build nothing.
/// </summary>
public sealed class SimdEmitTests
{
    private const string Vectors = "Simd/Vectors";
    private const string Accelerated = "Simd/Accelerated";
    private const string Plain = "Apps/HelloWorld";

    private static string Source(CCompileResult compiled)
    {
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(compiled.Emit!.SourceFiles)));
    }

    /// <summary>The C of a build with "--no-simd", without the two places that say so: the macro and the comment at the top of the file.</summary>
    private static string WithoutTheOption(string source)
    {
        string define = "#ifndef " + CEmitter.NoSimdDefine + "\n#define " + CEmitter.NoSimdDefine + " 1\n#endif\n";
        const string comment = " * Built with: no SIMD.\n";
        Assert.Contains(define, source);
        Assert.Contains(comment, source);
        return source.Replace(define, "").Replace(comment, "");
    }

    [Fact]
    public void SIMD_is_on_unless_the_option_turns_it_off()
    {
        Assert.True(new CEmitterOptions().Simd);
        Assert.False(CEmitter.BuildSymbols(null)[CEmitter.NoSimdDefine]);
        Assert.False(CEmitter.BuildSymbols(new CEmitterOptions())[CEmitter.NoSimdDefine]);
        Assert.True(CEmitter.BuildSymbols(new CEmitterOptions { Simd = false })[CEmitter.NoSimdDefine]);
    }

    [Fact]
    public void A_program_without_vectors_has_nothing_of_them()
    {
        string simd = Source(TestEnvironment.Transpile(Plain, COutputMode.SingleFile, BuildOptions.Default));
        string plain = Source(TestEnvironment.Transpile(Plain, COutputMode.SingleFile, BuildOptions.Default, simd: false));
        Assert.DoesNotContain("cs2x_vector", simd);
        Assert.DoesNotContain("cs2x_matrix4x4", simd);
        Assert.DoesNotContain("emmintrin", simd);
        Assert.DoesNotContain(CEmitter.NoSimdDefine, simd);
        Assert.Equal(simd, WithoutTheOption(plain));

        CCompileResult files = TestEnvironment.Transpile(Plain, COutputMode.MultipleFiles, BuildOptions.Default);
        Assert.True(files.Success, "Transpiling failed:\n" + string.Join("\n", files.Diagnostics));
        Assert.DoesNotContain(files.Emit!.HeaderFiles.Concat(files.Emit.SourceFiles), file => Path.GetFileName(file).StartsWith("cs2x_vectors", StringComparison.Ordinal));
    }

    [Fact]
    public void The_generated_C_is_the_same_with_and_without_SIMD()
    {
        // The option is a macro for the native header: what a vector is in C is decided there, by the C compiler.
        CCompileResult simd = TestEnvironment.Transpile(Vectors, COutputMode.SingleFile, BuildOptions.Default);
        CCompileResult plain = TestEnvironment.Transpile(Vectors, COutputMode.SingleFile, BuildOptions.Default, simd: false);
        Assert.DoesNotContain(CEmitter.NoSimdDefine, simd.Emit!.Defines);
        Assert.Contains(CEmitter.NoSimdDefine, plain.Emit!.Defines);
        Assert.Equal(Source(simd), WithoutTheOption(Source(plain)));

        // A vector is a value of the native type and an operation is a call of the native function.
        string source = Source(simd);
        Assert.Contains("static void System_Numerics_Vector_System_SByte__ctor__SByte_Array(cs2x_vector_sbyte* self, System_SByte_Array* values)\n{\n    (*self) = cs2x_vector_sbyte_from_array((cs2x_array*)values, 0);\n}\n", source);
        Assert.Contains("        sum = cs2x_vector_single_add(t3, cs2x_vector_single_create(1.0f));\n", source);
        Assert.Contains("    cs2x_vector_single Floats;\n", source);
        Assert.DoesNotContain("typedef struct cs2x_vector_single cs2x_vector_single;", source);
    }

    [Fact]
    public void The_native_files_are_part_of_a_program_that_uses_a_vector_type()
    {
        CCompileResult files = TestEnvironment.Transpile(Accelerated, COutputMode.MultipleFiles, BuildOptions.Default);
        Assert.True(files.Success, "Transpiling failed:\n" + string.Join("\n", files.Diagnostics));
        Assert.Contains(files.Emit!.HeaderFiles, file => Path.GetFileName(file) == "cs2x_vectors.h");
        Assert.Contains(files.Emit.SourceFiles, file => Path.GetFileName(file) == "cs2x_vectors.c");

        // Only what the program uses is in it: Vector4 here, and no other vector type (DOCS.md, "What a build does").
        string[] types = files.Emit.SourceFiles.Select(file => Path.GetFileName(file)).Where(name => name.StartsWith("System_Numerics_", StringComparison.Ordinal)).ToArray();
        Assert.Equal(new[] { "System_Numerics_Vector4.c" }, types);
    }

    [Fact]
    public void The_command_line_takes_the_option_for_the_C_target()
    {
        foreach (bool off in new[] { false, true })
        {
            string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "simd", off ? "cli-no-simd" : "cli-simd");
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
            var arguments = new List<string> { TestEnvironment.ProgramDirectory(Accelerated), "-o", directory, "-q" };
            if (off) arguments.Add("--no-simd");
            TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(arguments.ToArray());
            Assert.True(written.ExitCode == 0, written.Error);
            string source = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "Accelerated.c")));
            Assert.Equal(off, source.Contains("#define " + CEmitter.NoSimdDefine + " 1\n", StringComparison.Ordinal));
        }
    }

    [Fact]
    public void The_help_names_the_option()
    {
        TestEnvironment.CommandLineResult help = TestEnvironment.CommandLine("--help");
        Assert.Equal(0, help.ExitCode);
        Assert.Contains("--no-simd", help.Output);
        Assert.Contains(CEmitter.NoSimdDefine, help.Output);
    }
}

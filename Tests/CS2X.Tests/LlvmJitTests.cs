using CS2X.Core.Platforms;
using CS2X.Core.Tools;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// "cs2x --llvm-jit" (DOCS.md, "A program as LLVM IR"): Clang writes a program as LLVM bitcode,
/// and the program is a launcher that compiles it with the LLVM JIT where it is started and
/// keeps the machine code in a cache. The programs of the suite, those with threads and those
/// of the Micro runtime are each built that way and started twice, with a cache of their own:
/// the first start compiles, the second one takes the cache, and both print what the program
/// prints when it is built without the option.
///
/// For Clang and Windows x64 so far, so the tests that build are skipped anywhere else, and
/// where the Clang has no LLVM library next to it. BoehmGC is not for such a build, so a test
/// run with it has none of these.
/// </summary>
public sealed class LlvmJitTests
{
    public static bool InThisRun => TestEnvironment.Portable;

    private static readonly string Directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "llvm-jit");

    private static CToolchain Clang()
    {
        Platform host = PlatformCatalog.Host();
        Assert.SkipUnless(TestEnvironment.Portable, "A program as LLVM IR is not built with BoehmGC.");
        Assert.SkipUnless(OperatingSystem.IsWindows() && host is NativePlatform { Architecture: CpuArchitecture.X64 }, "A program as LLVM IR is for Windows x64 so far.");
        CToolchain? clang = CToolchainLocator.Find("clang", host);
        Assert.SkipWhen(clang == null, "Clang was not found.");
        Assert.SkipUnless(File.Exists(Path.Combine(Path.GetDirectoryName(clang!.CompilerPath)!, CBuilder.LlvmLibraryName)), "The Clang of this machine has no LLVM library next to it.");
        return clang;
    }

    public static IEnumerable<TheoryDataRow<string, bool>> Programs()
    {
        foreach (string app in TestEnvironment.AppNames()) yield return new TheoryDataRow<string, bool>("Apps/" + app, false);
        foreach (string app in TestEnvironment.ThreadAppNames()) yield return new TheoryDataRow<string, bool>("Threads/" + app, false);
        foreach (string app in MicroEnvironment.AppNames()) yield return new TheoryDataRow<string, bool>("Micro/" + app, false);
        yield return new TheoryDataRow<string, bool>("Apps/Exceptions", true);
        yield return new TheoryDataRow<string, bool>("Threads/ThreadLocks", true);
        yield return new TheoryDataRow<string, bool>("Micro/Threads", true);
    }

    private sealed record Built(CBuildResult Result, string Expected, int ExitCode, string Name);

    private static Built Build(string program, bool multiFile, CToolchain clang, int level = 2, bool optimize = true)
    {
        COutputMode mode = multiFile ? COutputMode.MultipleFiles : COutputMode.SingleFile;
        bool micro = program.StartsWith("Micro/", StringComparison.Ordinal);
        bool threads = program.StartsWith("Threads/", StringComparison.Ordinal);
        string app = program.Substring(program.IndexOf('/') + 1);
        CCompileResult compiled;
        string expected;
        int exitCode;
        if (micro)
        {
            compiled = MicroEnvironment.Transpile(app, mode, BuildOptions.Default);
            expected = MicroEnvironment.Expected(app);
            exitCode = MicroEnvironment.ExpectedExitCode(app);
        }
        else if (threads)
        {
            compiled = TestEnvironment.Transpile(program, mode, BuildOptions.Default, threads: ThreadSetup.Native);
            expected = TestEnvironment.ThreadFile(program, "expected", "txt", ThreadSetup.Native)!;
            string? code = TestEnvironment.ThreadFile(program, "exitcode", "txt", ThreadSetup.Native);
            exitCode = code == null ? 0 : int.Parse(code.Trim());
        }
        else
        {
            BuildOptions options = TestEnvironment.RequiredOptions(program);
            compiled = TestEnvironment.Transpile(program, mode, options);
            expected = TestEnvironment.ExpectedOutput(program, options);
            exitCode = TestEnvironment.ExpectedExitCode(program);
        }
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        // One folder for every program: the LLVM library is copied into it once.
        string name = program.Replace('/', '-') + (multiFile ? "-multi" : "") + (optimize ? level == 2 ? "" : "-O" + level : "-debug");
        System.IO.Directory.CreateDirectory(Directory);
        CBuildResult built = CBuilder.Build(compiled.Emit!, clang, new CBuildOptions
        {
            LlvmJit = true, Optimize = optimize, OptimizationLevel = level, ExecutablePath = Path.Combine(Directory, name + ".exe")
        });
        Assert.True(built.Success, "Building failed:\n" + built.Log);
        return new Built(built, TestEnvironment.NormalizeNewlines(expected), exitCode, name);
    }

    private static string FreshCache(string name)
    {
        string cache = Path.Combine(Directory, "cache", name);
        if (System.IO.Directory.Exists(cache)) System.IO.Directory.Delete(cache, recursive: true);
        System.IO.Directory.CreateDirectory(cache);
        return cache;
    }

    private static ProcessResult Start(Built built, string cache)
    {
        var environment = new Dictionary<string, string> { ["CS2X_JIT_CACHE"] = cache, ["CS2X_JIT_LOG"] = "1" };
        ProcessResult run = ProcessRunner.Run(built.Result.ExecutablePath!, Array.Empty<string>(), null, environment, TimeSpan.FromMinutes(10));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
        Assert.Equal(built.Expected, TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.True(built.ExitCode == run.ExitCode, $"Exit code {run.ExitCode}, expected {built.ExitCode}.\nStandard error:\n{run.StandardError}");
        return run;
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Programs))]
    public void Compiles_itself_at_the_first_start_and_runs_from_the_cache_at_the_second(string program, bool multiFile)
    {
        CToolchain clang = Clang();
        Built built = Build(program, multiFile, clang);
        Assert.True(File.Exists(Path.ChangeExtension(built.Result.ExecutablePath!, ".bc")), "The bitcode is next to the launcher.");
        Assert.True(File.Exists(Path.Combine(Directory, CBuilder.LlvmLibraryName)), "The LLVM library is next to the launcher.");

        string cache = FreshCache(built.Name);
        ProcessResult first = Start(built, cache);
        Assert.Contains("cs2x-jit: compiled for ", first.StandardError);
        Assert.Single(System.IO.Directory.GetFiles(cache, "*.obj"));
        ProcessResult second = Start(built, cache);
        Assert.Contains("cs2x-jit: from the cache: ", second.StandardError);
        Assert.DoesNotContain("cs2x-jit: compiled", second.StandardError);
        Assert.Single(System.IO.Directory.GetFiles(cache));
    }

    [TheoryWhen(nameof(InThisRun))]
    [InlineData(3, true)]
    [InlineData(2, false)]
    public void Runs_at_every_level_of_the_build(int level, bool optimize)
    {
        Built built = Build("Apps/Exceptions", false, Clang(), level, optimize);
        string cache = FreshCache(built.Name);
        Assert.Contains("cs2x-jit: compiled for ", Start(built, cache).StandardError);
        Assert.Contains("cs2x-jit: from the cache: ", Start(built, cache).StandardError);
    }

    [Fact]
    public void A_cache_file_that_is_cut_short_or_something_else_is_compiled_again()
    {
        Built built = Build("Apps/HelloWorld", false, Clang());
        string cache = FreshCache(built.Name + "-damaged");
        Start(built, cache);
        string file = Assert.Single(System.IO.Directory.GetFiles(cache, "*.obj"));

        byte[] whole = File.ReadAllBytes(file);
        File.WriteAllBytes(file, whole.Take(whole.Length / 2).ToArray());
        Assert.Contains("cs2x-jit: compiled for ", Start(built, cache).StandardError);
        Assert.Equal(whole, File.ReadAllBytes(file));

        byte[] changed = (byte[])whole.Clone();
        changed[^10] ^= 0x55;
        File.WriteAllBytes(file, changed);
        Assert.Contains("cs2x-jit: compiled for ", Start(built, cache).StandardError);
        Assert.Equal(whole, File.ReadAllBytes(file));
        Assert.Contains("cs2x-jit: from the cache: ", Start(built, cache).StandardError);
    }

    [Fact]
    public void Without_its_bitcode_the_launcher_says_so()
    {
        Built built = Build("Apps/HelloWorld", false, Clang());
        string alone = Path.Combine(Directory, "alone");
        System.IO.Directory.CreateDirectory(alone);
        string launcher = Path.Combine(alone, "Alone.exe");
        File.Copy(built.Result.ExecutablePath!, launcher, overwrite: true);
        string library = Path.Combine(alone, CBuilder.LlvmLibraryName);
        if (!File.Exists(library)) File.Copy(Path.Combine(Directory, CBuilder.LlvmLibraryName), library);
        ProcessResult run = ProcessRunner.Run(launcher, Array.Empty<string>(), null, null, TimeSpan.FromMinutes(1));
        Assert.Equal(70, run.ExitCode);
        Assert.Contains("cs2x-jit: the LLVM bitcode of the program is missing: ", run.StandardError);
        Assert.Contains("Alone.bc", run.StandardError);
    }

    [Fact]
    public void The_bitcode_is_compiled_without_the_vector_steps_which_the_launcher_runs()
    {
        Built built = Build("Apps/HelloWorld", false, Clang());
        foreach (string option in CBuilder.LlvmJitCompileOptions) Assert.Contains(" " + option + " ", built.Result.Log);
        Assert.Contains(" -emit-llvm ", built.Result.Log);
        Assert.Contains("-DCS2X_JIT_LEVEL=2", built.Result.Log);
    }

    [Fact]
    public void The_command_line_builds_and_runs_one_with_Clang_where_it_names_no_compiler()
    {
        Clang();
        string directory = Path.Combine(Directory, "cli");
        if (System.IO.Directory.Exists(directory)) System.IO.Directory.Delete(directory, recursive: true);
        TestEnvironment.CommandLineResult run = TestEnvironment.CommandLine(
            TestEnvironment.ProgramDirectory("Apps/HelloWorld"), "-o", directory, "--quiet", "--llvm-jit", "--run");
        Assert.True(run.ExitCode == 0, run.Output + run.Error);
        Assert.Equal(TestEnvironment.ExpectedOutput("Apps/HelloWorld", BuildOptions.Default), run.Output);
        Assert.True(File.Exists(Path.Combine(directory, "HelloWorld-clang.bc")));
        Assert.True(File.Exists(Path.Combine(directory, "HelloWorld-clang.exe")));
        Assert.True(File.Exists(Path.Combine(directory, CBuilder.LlvmLibraryName)));
    }

    [Fact]
    public void It_is_refused_for_another_compiler_another_platform_and_BoehmGC()
    {
        CCompileResult windows = TestEnvironment.Transpile("Apps/HelloWorld", COutputMode.SingleFile, BuildOptions.Default, platform: TestEnvironment.FindPlatform("win-11 x64"));
        CCompileResult linux = TestEnvironment.Transpile("Apps/HelloWorld", COutputMode.SingleFile, BuildOptions.Default, platform: TestEnvironment.FindPlatform("linux-standard-6 x64"));
        CCompileResult arm = TestEnvironment.Transpile("Apps/HelloWorld", COutputMode.SingleFile, BuildOptions.Default, platform: TestEnvironment.FindPlatform("win-11 arm64"));
        var clang = new CToolchain(CCompilerKind.Clang, Path.Combine(Directory, "none", "clang.exe"), "clang version 22.1.3", null);
        var msvc = new CToolchain(CCompilerKind.Msvc, "cl", "19.52.0", null);
        var gcc = new CToolchain(CCompilerKind.Gcc, "gcc", "gcc (GCC) 14.2.0", null);

        Assert.Contains("is for Clang", CBuilder.LlvmJitRefusal(windows.Emit!, msvc));
        Assert.Contains("is for Clang", CBuilder.LlvmJitRefusal(linux.Emit!, gcc));
        Assert.Contains("is not for platform 'linux-standard-6 x64'", CBuilder.LlvmJitRefusal(linux.Emit!, clang));
        Assert.Contains("is not for platform 'win-11 arm64'", CBuilder.LlvmJitRefusal(arm.Emit!, clang));
        if (OperatingSystem.IsWindows() && TestEnvironment.Portable)
        {
            // A Clang without the LLVM library next to it.
            Assert.Contains("needs the LLVM library", CBuilder.LlvmJitRefusal(windows.Emit!, clang));
        }

        CBuildResult refused = CBuilder.Build(windows.Emit!, msvc, new CBuildOptions { LlvmJit = true });
        Assert.False(refused.Success);
        Assert.Contains("Option '--llvm-jit' is for Clang", refused.Log);
    }

    [Theory]
    [InlineData("js", "JavaScript is not compiled")]
    [InlineData("java", "the Java virtual machine that runs a Java program compiles it")]
    [InlineData("python", "Python is not compiled")]
    [InlineData("brightscript", "BrightScript is not compiled")]
    [InlineData("hlsl", "a shader is compiled by the compiler of HLSL")]
    public void It_is_refused_for_every_other_target(string target, string reason)
    {
        string directory = Path.Combine(Directory, "refused-" + target);
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(new[]
            { TestEnvironment.ProgramDirectory("Apps/HelloWorld"), "-o", directory }.Concat(TestEnvironment.CompilerArguments(target)).Append("--llvm-jit").ToArray());
        Assert.Equal(2, refused.ExitCode);
        Assert.Contains("--llvm-jit", refused.Error);
        Assert.Contains(reason, refused.Error);
    }

    [Fact]
    public void The_command_line_refuses_it_with_Visual_Cpp_and_with_BoehmGC()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Visual C++ is a compiler of Windows.");
        Assert.SkipWhen(CToolchainLocator.Find("msvc", PlatformCatalog.Host()) == null, "Visual C++ was not found.");
        string directory = Path.Combine(Directory, "refused-msvc");
        TestEnvironment.CommandLineResult msvc = TestEnvironment.CommandLine(
            TestEnvironment.ProgramDirectory("Apps/HelloWorld"), "-o", directory, "--quiet", "-c", "msvc", "--llvm-jit");
        Assert.Equal(3, msvc.ExitCode);
        Assert.Contains("cs2x: option '--llvm-jit' is for Clang", msvc.Error);
    }
}

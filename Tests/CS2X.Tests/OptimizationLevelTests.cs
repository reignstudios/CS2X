using CS2X.Core.Platforms;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// "cs2x --optimization-level": GCC and Clang are given -O2, and -O3 in a build that asks for
/// level 3 (DOCS.md, "Compilers"). Visual C++ has no level above /O2, so level 3 is refused with
/// it, and so it is for a hosted platform and with --debug. The levels 0 and 1 are options that
/// no program is built with here (a decision of the owner): the tests have what each compiler
/// is given for them, and no more.
/// </summary>
public sealed class OptimizationLevelTests
{
    private const string Program = "Apps/HelloWorld";

    private static string Fresh(string folder)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "optimization-level", TestEnvironment.PathName(folder));
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        return directory;
    }

    [Fact]
    public void GCC_and_Clang_get_O3_for_level_3_and_Visual_Cpp_what_it_always_gets()
    {
        Platform platform = TestEnvironment.FindPlatform("win-11 x64")!;
        Platform linux = TestEnvironment.FindPlatform("linux-standard-6 x64")!;
        var clang = new CToolchain(CCompilerKind.Clang, "clang", "clang version 20.1.0", null);
        var gcc = new CToolchain(CCompilerKind.Gcc, "gcc", "gcc (GCC) 14.2.0", null);
        var msvc = new CToolchain(CCompilerKind.Msvc, "cl", "19.52.0", null);

        Assert.Equal(new[] { "-O2" }, CBuilder.OptimizeOptions(clang, platform, CSimdLevel.None));
        Assert.Equal(new[] { "-O2" }, CBuilder.OptimizeOptions(clang, platform, CSimdLevel.None, 2));
        Assert.Equal(new[] { "-O3" }, CBuilder.OptimizeOptions(clang, platform, CSimdLevel.None, 3));
        Assert.Equal(new[] { "-O2" }, CBuilder.OptimizeOptions(gcc, linux, CSimdLevel.None));
        Assert.Equal(new[] { "-O3" }, CBuilder.OptimizeOptions(gcc, linux, CSimdLevel.None, 3));
        Assert.Equal(CBuilder.OptimizeOptions(msvc, platform, CSimdLevel.None), CBuilder.OptimizeOptions(msvc, platform, CSimdLevel.None, 3));
        Assert.Equal(2, new CBuildOptions().OptimizationLevel);

        // The levels 0 and 1, and a Visual C++ that is not given all of /O2: the same part is left out of /O1.
        Assert.Equal(new[] { "-O0" }, CBuilder.OptimizeOptions(clang, platform, CSimdLevel.None, 0));
        Assert.Equal(new[] { "-O1" }, CBuilder.OptimizeOptions(gcc, linux, CSimdLevel.None, 1));
        Assert.Equal(new[] { "/Od" }, CBuilder.OptimizeOptions(msvc, 0));
        Assert.Equal(new[] { "/O1" }, CBuilder.OptimizeOptions(new CToolchain(CCompilerKind.Msvc, "cl", "19.44.0", null) { MsvcVersion = 1944 }, 1));
        var visualStudio2017 = new CToolchain(CCompilerKind.Msvc, "cl", "19.16.0", null) { MsvcVersion = 1916 };
        Assert.DoesNotContain(CBuilder.OptimizeOptions(visualStudio2017, 1), option => option is "/O1" or "/O2" or "/Og" or "/Ot" or "/Oi");
        Assert.Contains("/Os", CBuilder.OptimizeOptions(visualStudio2017, 1));
    }

    [Theory]
    [InlineData("2")]
    [InlineData("3")]
    public void A_program_built_with_a_level_prints_what_it_prints_without(string level)
    {
        Platform host = PlatformCatalog.Host();
        CToolchain? compiler = CToolchainLocator.Find(host.FullName.StartsWith("linux", StringComparison.Ordinal) ? "gcc" : "clang", host);
        Assert.SkipWhen(compiler == null || compiler.CannotBuildFor(host) != null, "No GCC or Clang that builds for this machine was found.");

        string directory = Fresh("run-" + level);
        TestEnvironment.CommandLineResult run = TestEnvironment.CommandLine(
            TestEnvironment.ProgramDirectory(Program), "-o", directory, "--quiet", "-c", compiler!.Name, "--optimization-level", level, "--run");
        Assert.True(run.ExitCode == 0, run.Output + run.Error);
        Assert.Equal(TestEnvironment.ExpectedOutput(Program, BuildOptions.Default), run.Output);
    }

    [Theory]
    [InlineData("-1")]
    [InlineData("4")]
    [InlineData("s")]
    [InlineData("O3")]
    [InlineData("")]
    public void The_command_line_refuses_what_is_no_level(string value)
    {
        string directory = Fresh("refused");
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(
            TestEnvironment.ProgramDirectory(Program), "-o", directory, "--optimization-level", value);
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal($"cs2x: unknown optimization level '{value}'. It is --optimization-level 0, 1, 2 or 3.\n", refused.Error);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    [Fact]
    public void Level_3_is_refused_with_debug_and_without_a_value()
    {
        string project = TestEnvironment.ProgramDirectory(Program);
        string directory = Fresh("refused-debug");

        TestEnvironment.CommandLineResult missing = TestEnvironment.CommandLine(project, "-o", directory, "--optimization-level");
        Assert.Equal(2, missing.ExitCode);
        Assert.Contains("cs2x: option '--optimization-level' needs a value.", missing.Error);

        foreach (string[] order in new[] { new[] { "--debug", "--optimization-level", "3" }, new[] { "--optimization-level", "3", "--debug" } })
        {
            TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(new[] { project, "-o", directory }.Concat(order).ToArray());
            Assert.Equal(2, refused.ExitCode);
            Assert.Equal(
                "cs2x: option '--optimization-level 3' is not for a build with --debug, which is built without optimization. Leave one of them out.\n",
                refused.Error);
        }
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");

        // Level 2 is what a debug build is not given either way, so it is no error there.
        TestEnvironment.CommandLineResult taken = TestEnvironment.CommandLine(project, "-o", Fresh("debug-2"), "--output-type", "exe-source", "--quiet", "--debug", "--optimization-level", "2");
        Assert.True(taken.ExitCode == 0, taken.Output + taken.Error);
    }

    [Fact]
    public void Level_3_is_refused_with_Visual_Cpp()
    {
        Assert.SkipWhen(!OperatingSystem.IsWindows(), "Visual C++ is a compiler of Windows.");
        Platform host = PlatformCatalog.Host();
        Assert.SkipWhen(CToolchainLocator.Find("msvc", host) == null, "Visual C++ was not found on this machine.");

        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(
            TestEnvironment.ProgramDirectory(Program), "-o", Fresh("refused-msvc"), "--quiet", "-c", "msvc", "--optimization-level", "3");
        Assert.Equal(3, refused.ExitCode);
        Assert.Equal(
            "cs2x: option '--optimization-level 3' is for GCC and Clang, which are given -O3. Visual C++ has no level above /O2: " +
            "build with --compiler clang, or leave the option out.\n",
            refused.Error);
    }

    [Fact]
    public void Level_3_is_refused_for_a_hosted_platform()
    {
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(
            TestEnvironment.ProgramDirectory(Program), "-o", Fresh("refused-hosted"), "--quiet", "--platform", "wasm-2.0", "-c", "auto", "--optimization-level", "3");
        Assert.Equal(3, refused.ExitCode);
        Assert.Equal(
            "cs2x: option '--optimization-level 3' is not for platform 'wasm-2.0': the compiler of a hosted platform is given -O2. " +
            "The option is for the C compilers of Windows, Linux and macOS platforms.\n",
            refused.Error);
    }
}

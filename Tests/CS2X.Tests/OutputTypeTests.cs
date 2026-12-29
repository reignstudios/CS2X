using CS2X.Core.Platforms;
using CS2X.Core.Targets;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// "cs2x --output-type" and "--output-library": what a run writes (DOCS.md; AGENTS.md,
/// "Libraries"). A program is an executable, a library, or the source of either; a shader build
/// is the binary file of each shader or its sources. Tests of the command line and of
/// <see cref="OutputSelection"/>, which need no compiler but for the one that builds a program
/// where the command line names none.
/// </summary>
public sealed class OutputTypeTests
{
    private static readonly string Project = TestEnvironment.ProgramDirectory("Apps/HelloWorld");

    private static string Fresh(string folder)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "output-type", TestEnvironment.PathName(folder));
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        return directory;
    }

    private static Target TargetOf(string name) => CS2X.CLI.Program.Targets.First(target => target.Name == name);

    [Fact]
    public void A_program_has_four_types_and_a_shader_build_two()
    {
        Assert.Equal(new[] { "exe", "library", "exe-source", "library-source" }, OutputSelection.OfPrograms.Select(OutputSelection.NameOf));
        Assert.Equal(new[] { "binary", "source" }, OutputSelection.OfShaders.Select(OutputSelection.NameOf));
        foreach (Target target in CS2X.CLI.Program.Targets)
        {
            bool shaders = !target.StartsAtMain;
            Assert.Equal(shaders ? OutputSelection.OfShaders : OutputSelection.OfPrograms, target.OutputTypes);

            // Without the option: the executable, or the binary file of each shader.
            OutputSelection? selection = OutputSelection.Resolve(target, null, null, null, out string? error);
            Assert.Null(error);
            Assert.Equal(shaders ? OutputType.ShaderBinary : OutputType.Executable, selection!.Type);
            Assert.False(selection.IsSource);
            Assert.False(selection.IsLibrary);
        }
    }

    [Theory]
    [InlineData("c", "exe-source", OutputType.ExecutableSource, true, false)]
    [InlineData("c", "LIBRARY-SOURCE", OutputType.LibrarySource, true, true)]
    [InlineData("c", "library", OutputType.Library, false, true)]
    [InlineData("java", "library", OutputType.Library, false, true)]
    [InlineData("python", "library-source", OutputType.LibrarySource, true, true)]
    [InlineData("js", "library-source", OutputType.LibrarySource, true, true)]
    [InlineData("brightscript", "exe-source", OutputType.ExecutableSource, true, false)]
    [InlineData("hlsl", "source", OutputType.ShaderSource, true, false)]
    [InlineData("glsl", "binary", OutputType.ShaderBinary, false, false)]
    [InlineData("metal", "Source", OutputType.ShaderSource, true, false)]
    public void A_type_of_the_target_is_taken(string target, string word, OutputType type, bool source, bool library)
    {
        OutputSelection? selection = OutputSelection.Resolve(TargetOf(target), word, null, null, out string? error);
        Assert.Null(error);
        Assert.Equal(type, selection!.Type);
        Assert.Equal(source, selection.IsSource);
        Assert.Equal(library, selection.IsLibrary);
        Assert.Equal(word.ToLowerInvariant(), selection.Name);
    }

    [Fact]
    public void A_library_is_dynamic_unless_the_platform_has_static_ones_alone()
    {
        Target c = TargetOf("c");
        Platform windows = TestEnvironment.FindPlatform("win-11 x64")!;
        Platform wasm = TestEnvironment.FindPlatform("wasm-2.0")!;

        Assert.Equal(LibraryKind.Dynamic, OutputSelection.Resolve(c, "library", null, windows, out _)!.Kind);
        Assert.Equal(LibraryKind.Static, OutputSelection.Resolve(c, "library", "static", windows, out _)!.Kind);
        Assert.Equal(LibraryKind.Static, OutputSelection.Resolve(c, "library-source", "STATIC", windows, out _)!.Kind);
        Assert.Equal(LibraryKind.Dynamic, OutputSelection.Resolve(c, "library-source", "dynamic", windows, out _)!.Kind);

        // A hosted platform: the source of a library that is linked into the program of the host, with and without the option.
        Assert.Equal(LibraryKind.Static, OutputSelection.Resolve(c, "library-source", null, wasm, out string? none)!.Kind);
        Assert.Null(none);
        Assert.Equal(LibraryKind.Static, OutputSelection.Resolve(c, "library-source", "static", wasm, out _)!.Kind);
        Assert.Null(OutputSelection.Resolve(c, "library-source", "dynamic", wasm, out string? refused));
        Assert.StartsWith("a library of the kind 'dynamic' (--output-library) is not for platform 'wasm-2.0': ", refused);
    }

    [Theory]
    // A word that is no type, and a type of the other kind of build.
    [InlineData(new[] { "--output-type", "dll" }, "cs2x: unknown output type 'dll' (--output-type). For the target 'c' it is --output-type exe, which a build is without the option, library, exe-source or library-source.")]
    [InlineData(new[] { "--output-type", "source" }, "cs2x: output type 'source' (--output-type) is for a shader build")]
    [InlineData(new[] { "--output-type", "binary" }, "cs2x: output type 'binary' (--output-type) is for a shader build")]
    [InlineData(new[] { "--compiler", "fxc", "--output-type", "exe" }, "cs2x: output type 'exe' (--output-type) is for a program")]
    [InlineData(new[] { "--compiler", "driver", "--output-type", "library-source" }, "cs2x: output type 'library-source' (--output-type) is for a program")]
    [InlineData(new[] { "--compiler", "metal", "--output-type", "exe-source" }, "cs2x: output type 'exe-source' (--output-type) is for a program")]
    // A library that a host loads does not exist there: its source does.
    [InlineData(new[] { "--platform", "wasm-2.0", "--output-type", "library" }, "--output-type library-source")]
    [InlineData(new[] { "--platform", "asmjs", "--output-type", "library" }, "--output-type library-source")]
    [InlineData(new[] { "--platform", "nacl-37", "--arch", "x64", "--output-type", "library" }, "--output-type library-source")]
    [InlineData(new[] { "--platform", "pnacl-37", "--output-type", "library" }, "--output-type library-source")]
    [InlineData(new[] { "--compiler", "js", "--output-type", "library" }, "--output-type library-source")]
    [InlineData(new[] { "--compiler", "brightscript", "--output-type", "library" }, "--output-type library-source")]
    // The kind of a library.
    [InlineData(new[] { "--output-library", "static" }, "cs2x: option '--output-library' is for a library (--output-type library or library-source)")]
    [InlineData(new[] { "--output-type", "exe-source", "--output-library", "dynamic" }, "cs2x: option '--output-library' is for a library (--output-type library or library-source)")]
    [InlineData(new[] { "--compiler", "fxc", "--output-library", "static" }, "cs2x: option '--output-library' is for a library (--output-type library or library-source)")]
    [InlineData(new[] { "--output-type", "library", "--output-library", "shared" }, "cs2x: unknown kind of library 'shared' (--output-library). It is --output-library dynamic, which a library is without the option, or --output-library static.")]
    [InlineData(new[] { "--compiler", "javac", "--output-type", "library", "--output-library", "static" }, "is not for the target 'java': a library of the target java is its Java source")]
    [InlineData(new[] { "--compiler", "cpython", "--output-type", "library-source", "--output-library", "dynamic" }, "is not for the target 'python': a library of the target python is one Python file")]
    [InlineData(new[] { "--compiler", "js", "--output-type", "library-source", "--output-library", "static" }, "is not for the target 'js'")]
    [InlineData(new[] { "--compiler", "brightscript", "--output-type", "library-source", "--output-library", "static" }, "is not for the target 'brightscript'")]
    [InlineData(new[] { "--platform", "asmjs", "--output-type", "library-source", "--output-library", "dynamic" }, "cs2x: a library of the kind 'dynamic' (--output-library) is not for platform 'asmjs'")]
    // Given twice, and without a value.
    [InlineData(new[] { "--output-type", "exe", "--output-type", "exe-source" }, "cs2x: option '--output-type' is given twice. A run writes one output; another output is another run of cs2x.")]
    [InlineData(new[] { "--output-type", "library", "--output-library", "static", "--output-library", "static" }, "cs2x: option '--output-library' is given twice.")]
    [InlineData(new[] { "--output-type" }, "cs2x: option '--output-type' needs a value.")]
    [InlineData(new[] { "--output-library" }, "cs2x: option '--output-library' needs a value.")]
    // What needs a program that was built, or is no part of a library.
    [InlineData(new[] { "--output-type", "exe-source", "--run" }, "cs2x: option '--run' is not for a build with --output-type exe-source")]
    [InlineData(new[] { "--output-type", "library", "--run" }, "cs2x: option '--run' is not for a build with --output-type library")]
    [InlineData(new[] { "--compiler", "javac", "--output-type", "library-source", "--run" }, "cs2x: option '--run' is not for a build with --output-type library-source")]
    [InlineData(new[] { "--output-type", "library", "--llvm-jit" }, "cs2x: option '--llvm-jit' is not for a build with --output-type library:")]
    [InlineData(new[] { "--output-type", "library-source", "--llvm-jit" }, "cs2x: option '--llvm-jit' is not for a build with --output-type library-source:")]
    // The option that is gone is an unknown one, like any other.
    [InlineData(new[] { "--source-only" }, "cs2x: unknown option '--source-only'.")]
    public void What_does_not_fit_is_refused_before_anything_is_written(string[] arguments, string message)
    {
        string directory = Fresh("refused-" + string.Join("-", arguments).Replace("--", ""));
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(new[] { Project, "-o", directory }.Concat(arguments).ToArray());
        Assert.True(refused.ExitCode == 2, refused.Output + refused.Error);
        Assert.Equal("", refused.Output);
        Assert.StartsWith("cs2x: ", refused.Error);
        Assert.Contains(message, refused.Error);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("auto")]
    [InlineData("clang")]
    [InlineData("gcc")]
    [InlineData("msvc")]
    public void The_source_of_a_C_program_needs_no_compiler_and_is_the_same_whatever_compiler_is_named(string? compiler)
    {
        // A platform of another system than the one of any test machine has, so that no compiler of the machine could build it.
        string directory = Fresh("c-source-" + (compiler ?? "none"));
        var arguments = new List<string> { Project, "-o", directory, "--quiet", "--output-type", "exe-source", "--platform", "linux-standard-6", "--arch", "riscv64" };
        if (compiler != null) arguments.AddRange(new[] { "--compiler", compiler });
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.True(written.ExitCode == 0, written.Output + written.Error);
        Assert.Equal("", written.Error);
        Assert.Equal(new[] { "HelloWorld.c", "cs2x-output.txt" }, Directory.GetFiles(directory, "*", SearchOption.AllDirectories).Select(Path.GetFileName).OrderBy(name => name, StringComparer.Ordinal));
    }

    [Fact]
    public void With_exe_source_the_option_for_LLVM_IR_changes_nothing()
    {
        string plain = Fresh("jit-plain");
        string jit = Fresh("jit");
        Assert.Equal(0, TestEnvironment.CommandLine(Project, "-o", plain, "--quiet", "--output-type", "exe-source", "--platform", "win-11", "--arch", "x64").ExitCode);
        Assert.Equal(0, TestEnvironment.CommandLine(Project, "-o", jit, "--quiet", "--output-type", "exe-source", "--platform", "win-11", "--arch", "x64", "--llvm-jit").ExitCode);
        Assert.Equal(File.ReadAllText(Path.Combine(plain, "HelloWorld.c")), File.ReadAllText(Path.Combine(jit, "HelloWorld.c")));
        Assert.Equal(Directory.GetFiles(plain).Select(Path.GetFileName), Directory.GetFiles(jit).Select(Path.GetFileName));
    }

    [Fact]
    public void A_command_line_without_a_compiler_builds_a_C_program_with_the_first_compiler_of_the_machine()
    {
        Platform host = PlatformCatalog.Host();
        IReadOnlyList<CToolchain> candidates = CToolchainLocator.FindAllFor(host);
        CToolchain? expected = candidates.FirstOrDefault(each => each.CannotBuildFor(host) == null && !each.IsNewerThan(host)) ?? candidates.FirstOrDefault(each => each.CannotBuildFor(host) == null);
        Assert.SkipWhen(expected == null, "No C compiler that builds for this machine was found.");

        // "cs2x App": the C target, the compiler "auto", an executable. With "--output-type exe" it is the same.
        foreach (string[] more in new[] { Array.Empty<string>(), new[] { "--output-type", "exe" }, new[] { "--compiler", "auto" } })
        {
            string directory = Fresh("plain-" + string.Join("-", more).Replace("--", ""));
            TestEnvironment.CommandLineResult built = TestEnvironment.CommandLine(new[] { Project, "-o", directory, "--quiet" }.Concat(more).ToArray());
            Assert.True(built.ExitCode == 0, built.Output + built.Error);
            Assert.True(File.Exists(Path.Combine(directory, "HelloWorld.c")));
            string executable = Path.Combine(directory, "HelloWorld-" + expected!.Name + (OperatingSystem.IsWindows() ? ".exe" : ""));
            Assert.True(File.Exists(executable), "No " + executable + " among: " + string.Join(", ", Directory.GetFiles(directory).Select(Path.GetFileName)));
        }

        // And "--run" runs it.
        TestEnvironment.CommandLineResult run = TestEnvironment.CommandLine(Project, "-o", Fresh("plain-run"), "--quiet", "--run");
        Assert.True(run.ExitCode == 0, run.Output + run.Error);
        Assert.Equal(TestEnvironment.ExpectedOutput("Apps/HelloWorld", BuildOptions.Default), run.Output);
    }

    [Fact]
    public void The_help_names_the_types_and_the_kinds()
    {
        string help = TestEnvironment.CommandLine("--help").Output;
        Assert.Contains("\n      --output-type <type>   what the run writes. For a program:\n", help);
        Assert.Contains("\n      --output-library <kind>", help);
        foreach (OutputType type in OutputSelection.OfPrograms.Concat(OutputSelection.OfShaders)) Assert.Contains(OutputSelection.NameOf(type), help);
        Assert.Contains("dynamic", help);
        Assert.Contains("static", help);
        Assert.DoesNotContain("--source-only", help);
    }
}

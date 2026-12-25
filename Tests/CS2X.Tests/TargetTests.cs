using CS2X.Core.Platforms;
using CS2X.Core.Targets;
using CS2X.Emitter.C;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of targets (AGENTS.md, "Targets and Platforms"): the target is the output a program is
/// transpiled to, which "cs2x --target" names: C, the default, or JavaScript (JSTargetTests). What a program runs on is
/// the platform, "cs2x --platform", and has its own tests (PlatformTests). The two words are
/// not interchangeable: a platform given as the target is an error that says where it goes, and
/// the other way round.
/// </summary>
public sealed class TargetTests
{
    private static string Project => TestEnvironment.ProgramDirectory("Apps/HelloWorld");

    private static string FreshDirectory(string name)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "targets", TestEnvironment.PathName(name));
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        return directory;
    }

    // ---- The model --------------------------------------------------------------------------------

    [Fact]
    public void C_is_the_first_target_and_the_one_a_command_line_gets_without_the_option()
    {
        Target target = CS2X.CLI.Program.Targets[0];
        Assert.Same(CCompiler.Target, target);
        Assert.Equal(new[] { "c", "js", "java", "python", "brightscript", "hlsl" }, CS2X.CLI.Program.Targets.Select(each => each.Name));
        Assert.Equal("c", target.Name);
        Assert.Equal("native platforms (an operating system on a CPU) and hosted platforms (WebAssembly, asm.js, Native Client)", target.SupportedPlatforms);

        Assert.Same(target, Target.Find(CS2X.CLI.Program.Targets, "c"));
        Assert.Same(target, Target.Find(CS2X.CLI.Program.Targets, "C"));
        Assert.Null(Target.Find(CS2X.CLI.Program.Targets, "win-11 x64"));
        Assert.Null(Target.Find(CS2X.CLI.Program.Targets, "hlsl-5.0"));
    }

    [Fact]
    public void No_target_has_the_name_of_a_platform()
    {
        // The command line tells the two apart by name, to say which option a word belongs to.
        foreach (Target target in CS2X.CLI.Program.Targets) Assert.Null(TestEnvironment.FindPlatform(target.Name));
        foreach (string platform in PlatformCatalog.Names) Assert.Null(Target.Find(CS2X.CLI.Program.Targets, platform));
    }

    [Fact]
    public void A_target_name_is_lower_case_and_may_carry_a_version()
    {
        Assert.Equal("basic-2.0", new Target("basic-2.0", "", "", _ => false).Name); // a name may carry a version; no target of today has one
        Assert.Throws<ArgumentException>(() => new Target("C", "", "", _ => true));
        Assert.Throws<ArgumentException>(() => new Target("", "", "", _ => true));
        Assert.Throws<ArgumentException>(() => new Target("c 89", "", "", _ => true));
    }

    // ---- The command line -------------------------------------------------------------------------

    [Theory]
    [InlineData("c")]
    [InlineData("C")]
    public void The_command_line_takes_the_target_and_generates_the_same_C_as_without_it(string name)
    {
        string without = FreshDirectory("default");
        string with = FreshDirectory("named-" + (name == "c" ? "lower" : "upper"));
        Assert.Equal(0, TestEnvironment.CommandLine(Project, "-o", without, "--quiet").ExitCode);
        Assert.Equal(0, TestEnvironment.CommandLine(Project, "-o", with, "--quiet", "--target", name).ExitCode);
        Assert.Equal(File.ReadAllText(Path.Combine(without, "HelloWorld.c")), File.ReadAllText(Path.Combine(with, "HelloWorld.c")));
    }

    [Fact]
    public void The_target_and_the_platform_are_given_side_by_side()
    {
        string directory = FreshDirectory("with-platform");
        Assert.Equal(0, TestEnvironment.CommandLine(Project, "-o", directory, "--quiet", "--platform", "win-10 x64", "--target", "c").ExitCode);
        string text = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "HelloWorld.c")));
        Assert.Contains(" * Platform: win-10 x64 (Windows 10, x64). ", text);
    }

    [Theory]
    [InlineData("win-11")]
    [InlineData("win-10")]
    [InlineData("win-xp")]
    [InlineData("linux-standard-6")]
    [InlineData("nacl-37")]
    [InlineData("WIN-7")]
    [InlineData("java-25")] // the platform of the target java is not that target
    [InlineData("python-2.7")] // nor is a platform of the target python
    [InlineData("roku-11.5")] // nor is the platform of the target brightscript
    [InlineData("hlsl-5.0")] // nor is a version of HLSL, which is a platform of the target hlsl
    public void A_platform_given_as_the_target_is_an_error_that_names_the_platform_option(string platform)
    {
        // "--target" took the platform once. It is not an alias: the command line says where the platform goes.
        string directory = FreshDirectory("platform-as-target-" + platform);
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Project, "-o", directory, "--target", platform);

        Assert.Equal(2, refused.ExitCode);
        Assert.Contains(
            $"cs2x: '{platform}' is a platform, not a target. Give it with --platform: --platform {platform}. --target names the output; the targets are: c, js, java, python, brightscript, hlsl.",
            refused.Error);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    [Theory]
    [InlineData("glsl")] // a target of the future: nothing of it exists
    [InlineData("jvm")]
    [InlineData("c89")]
    [InlineData("win-9")] // neither a target nor a platform
    public void The_command_line_rejects_a_target_it_does_not_know(string name)
    {
        string directory = FreshDirectory("unknown-" + name);
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Project, "-o", directory, "--target", name);

        Assert.Equal(2, refused.ExitCode);
        Assert.Contains(
            $"cs2x: unknown target '{name}'. The targets are: c, js, java, python, brightscript, hlsl. Run 'cs2x targets' for what each one is. A platform, such as win-11, is given with --platform.",
            refused.Error);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    [Fact]
    public void A_target_given_as_the_platform_is_an_error_that_names_the_target_option()
    {
        string directory = FreshDirectory("target-as-platform");
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Project, "-o", directory, "--platform", "c");

        Assert.Equal(2, refused.ExitCode);
        Assert.Contains("cs2x: 'c' is a target, not a platform. Give it with --target: --target c. --platform names what the program runs on; the platforms are: win-xp, win-vista, win-7, win-8, ", refused.Error);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    [Fact]
    public void The_target_option_needs_a_value()
    {
        string directory = FreshDirectory("no-value");
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Project, "-o", directory, "--target");
        Assert.Equal(2, refused.ExitCode);
        Assert.Contains("cs2x: option '--target' needs a value.", refused.Error);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    // ---- One compiler for a run -------------------------------------------------------------------
    // A run builds with one compiler (AGENTS.md, "Targets and Platforms"): another compiler is another run.

    [Theory]
    [InlineData("c", "--compiler", "clang,msvc")]
    [InlineData("c", "-c", "gcc,clang")]
    [InlineData("c", "--compiler", "clang,")]
    [InlineData("java", "--compiler", "javac,gcc")]
    [InlineData("hlsl", "--compiler", "fxc,dxc")]
    [InlineData("js", "-c", "clang,msvc")]
    public void A_list_of_compilers_is_refused(string target, string option, string names)
    {
        string directory = FreshDirectory("compiler-list-" + target + "-" + names.Replace(',', '-'));
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Project, "-o", directory, "--target", target, option, names, "--run");

        Assert.Equal(2, refused.ExitCode);
        Assert.Equal($"cs2x: option '{option}' names one compiler, and '{names}' is a list. A run builds with one compiler; another compiler is another run of cs2x.\n", refused.Error);
        Assert.Equal("", refused.Output);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    [Theory]
    [InlineData("--compiler", "clang", "--compiler", "msvc")]
    [InlineData("--compiler", "clang", "-c", "clang")]
    [InlineData("-c", "auto", "--compiler", "clang")]
    public void The_compiler_option_given_twice_is_refused(string first, string firstName, string second, string secondName)
    {
        string directory = FreshDirectory("compiler-twice-" + firstName + "-" + secondName + "-" + second.TrimStart('-'));
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Project, "-o", directory, first, firstName, second, secondName);

        Assert.Equal(2, refused.ExitCode);
        Assert.Equal($"cs2x: option '{second}' is given twice. A run builds with one compiler; another compiler is another run of cs2x.\n", refused.Error);
        Assert.Equal("", refused.Output);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    [Fact]
    public void All_is_no_name_for_the_compilers_of_a_machine()
    {
        // "--compiler all" built with every compiler found. It is a name like any other now, and no compiler has it.
        string directory = FreshDirectory("compiler-all");
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(Project, "-o", directory, "--quiet", "--compiler", "all");

        Assert.Equal(3, refused.ExitCode);
        Assert.StartsWith("cs2x: C compiler 'all' was not found.\n", refused.Error);
        Assert.Empty(Directory.GetFiles(directory, "*.exe"));
    }

    [Fact]
    public void The_command_line_lists_the_targets_and_the_platforms_apart()
    {
        TestEnvironment.CommandLineResult targets = TestEnvironment.CommandLine("targets");
        Assert.Equal(0, targets.ExitCode);
        Assert.StartsWith("c             C source (C89 as the baseline) and, with a C compiler, a program built from it; for native platforms (an operating system on a CPU) and hosted platforms (WebAssembly, asm.js, Native Client)\n", targets.Output);
        Assert.Contains("\nWithout --target: c.\n", targets.Output);
        foreach (string platform in PlatformCatalog.Names) Assert.DoesNotContain(platform + " ", targets.Output);

        TestEnvironment.CommandLineResult platforms = TestEnvironment.CommandLine("platforms");
        Assert.Equal(0, platforms.ExitCode);
        string[] lines = platforms.Output.Split('\n');
        // A line for each profile: the name, and the processor of a platform that has one.
        Assert.Equal(PlatformCatalog.All.Select(platform => platform.FullName), lines.Take(PlatformCatalog.All.Count).Select(line => line.Substring(0, CS2X.CLI.Program.PlatformColumnWidth).TrimEnd()));
        Assert.Contains("\nA platform is named with --platform, and its processor, where it has one, with --arch: --platform win-11 --arch arm64.\n", platforms.Output);
        Assert.StartsWith("win-11 x64                Windows 11, x64; CPU: sse2, sse4.1, cmpxchg16b, lahf-sahf, prefetchw", lines.Single(line => line.StartsWith("win-11 x64 ", StringComparison.Ordinal)));

        // The first column holds the longest name and two spaces, so what follows a name starts in one place on every line.
        Assert.Equal(26, CS2X.CLI.Program.PlatformColumnWidth);
        Assert.Equal(PlatformCatalog.All.Max(platform => platform.FullName.Length) + 2, CS2X.CLI.Program.PlatformColumnWidth);
        Assert.Contains("linux-standard-6 riscv64  Linux with a standard kernel and C library, as on a PC, kernel 6 and later, riscv64; CPU: the base of the architecture", lines);
        Assert.Contains("linux-embedded-6 riscv64  Linux on an embedded device, kernel 6 and later, riscv64; CPU: the base of the architecture", lines);
        Assert.Contains("asmjs                     asm.js, in a browser that compiles asm.js (Firefox); built with emcc-fastcomp", lines);
        foreach (string line in lines.Take(PlatformCatalog.All.Count))
        {
            Assert.Equal(' ', line[CS2X.CLI.Program.PlatformColumnWidth - 1]);
            Assert.NotEqual(' ', line[CS2X.CLI.Program.PlatformColumnWidth]);
        }
        Assert.Equal("java-25                   rest", TestEnvironment.PlatformLine("java-25", "rest"));

        // "cs2x toolchains" has the same column, two spaces in, for the platforms a C compiler builds for.
        TestEnvironment.CommandLineResult toolchains = TestEnvironment.CommandLine("toolchains");
        string[] listed = TestEnvironment.NormalizeNewlines(toolchains.Output).Split('\n');
        int first = Array.IndexOf(listed, "Platforms, each with its processor (--platform <name> --arch <processor>), and the compilers that can build for them:");
        Assert.True(first >= 0, toolchains.Output);
        string[] buildable = PlatformCatalog.All.Where(platform => platform is NativePlatform or HostedPlatform).Select(platform => platform.FullName).ToArray();
        foreach (string name in buildable)
        {
            string line = Assert.Single(listed, line => line.StartsWith("  " + name + " ", StringComparison.Ordinal));
            Assert.Equal(' ', line[2 + CS2X.CLI.Program.PlatformColumnWidth - 1]);
            Assert.NotEqual(' ', line[2 + CS2X.CLI.Program.PlatformColumnWidth]);
        }
        Assert.Contains(listed, line => line.StartsWith("  linux-standard-6 riscv64  ", StringComparison.Ordinal) && line.Length > 28 && line[28] != ' ');
        Assert.Contains(listed, line => line.StartsWith("  win-11 x64                ", StringComparison.Ordinal) && line.Length > 28 && line[28] != ' ');
        Assert.Contains("\nWithout --platform, and with --platform auto: ", platforms.Output);
        Assert.DoesNotContain("--target", platforms.Output);
    }

    [Fact]
    public void The_help_has_both_options_and_both_lists()
    {
        TestEnvironment.CommandLineResult help = TestEnvironment.CommandLine("--help");
        Assert.Equal(0, help.ExitCode);
        Assert.Contains("\n      --target <name>        the output the program is transpiled to: c ", help.Output);
        Assert.Contains("\n      --platform <name>      the platform the program is for: a system or a host,\n", help.Output);
        Assert.Contains(" Windows: win-xp, win-vista, win-7, win-8, win-10,\n", help.Output);
        Assert.Contains("\n      --arch <processor>     the processor the program is for, where its platform\n", help.Output);
        Assert.Contains(" processor. Or auto, which is the default: the system\n", help.Output);
        Assert.Contains("\n  cs2x targets               list the targets (the outputs)\n", help.Output);
        Assert.Contains("\n  cs2x platforms             list the platforms\n", help.Output);
    }
}

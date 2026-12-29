using CS2X.Core.Platforms;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The least a program allocates between two collections of PortableGC, and the option that
/// sets it ("cs2x --gc-min-allocation", in kilobytes):
///
///   - without the option it is the platform's: 1 MB on Windows, Linux and macOS, which the command
///     that compiles the program names, and the collector's own 64 KB (cs2x_gc_portable.c) on
///     a hosted platform, whose command names none. The generated C is the same for all;
///   - the option writes its number into the program as a macro, and changes nothing else,
///     and the compiler is then given that number and not the platform's;
///   - the command line takes 64 to 1048576 and refuses anything else, refuses the option
///     with BoehmGC, and (the tests of each target) for every target but C;
///   - a program built with it collects that often.
///
/// The tests name PortableGC themselves, so they run the same in a test run with BoehmGC.
/// The program is Tests/Platforms/Collections: 128 MB of arrays of 1 KB that die at once.
/// </summary>
public sealed class LeastAllocationTests
{
    private const string Program = "Platforms/Collections";
    private const string Define = CEmitter.MinimumAllocationDefine;

    private static string Fresh(string folder)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "least-allocation", TestEnvironment.PathName(folder));
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        return directory;
    }

    private static CCompileResult Compile(string folder, Platform? platform, long? bytes, string collector = CEmitter.PortableCollector)
    {
        var options = new CEmitterOptions { Platform = platform, GarbageCollector = collector, CollectorMinimumAllocation = bytes };
        return CCompiler.Compile(TestEnvironment.ProgramDirectory(Program), Fresh(folder), options);
    }

    private static string Text(CCompileResult compiled)
    {
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        return TestEnvironment.NormalizeNewlines(string.Concat(compiled.Emit!.SourceFiles.Select(File.ReadAllText)));
    }

    private static string Errors(CCompileResult compiled) => string.Join("\n", compiled.Diagnostics.Where(diagnostic => diagnostic.IsError).Select(diagnostic => diagnostic.Message));

    [Fact]
    public void The_option_has_a_range()
    {
        Assert.Equal("CS2X_GC_MIN_BYTES_ALLOCD", Define);
        Assert.Equal(64L * 1024, CEmitter.MinimumAllocationLeast);
        Assert.Equal(1024L * 1024 * 1024, CEmitter.MinimumAllocationMost);
        Assert.Null(new CEmitterOptions().CollectorMinimumAllocation);
    }

    /// <summary>
    /// Windows, Linux and the hosted platforms: the same lines of the collector in every program,
    /// with its own 64 KB, and nothing of the platform's beside them. The platform's number is
    /// the compiler's (the next test).
    /// </summary>
    [Theory]
    [InlineData("win-xp x86", 1048576L)]
    [InlineData("win-10 x86", 1048576L)]
    [InlineData("win-11 x64", 1048576L)]
    [InlineData("win-11 arm64", 1048576L)]
    [InlineData("linux-standard-6 x64", 1048576L)]
    [InlineData("linux-standard-6 arm64", 1048576L)]
    [InlineData("linux-standard-6 riscv64", 1048576L)]
    [InlineData("linux-embedded-6 x64", 1048576L)]
    [InlineData("linux-embedded-6 arm64", 1048576L)]
    [InlineData("linux-embedded-6 riscv64", 1048576L)]
    [InlineData("wasm-2.0", null)]
    [InlineData("asmjs", null)]
    [InlineData("nacl-37 x64", null)]
    [InlineData("pnacl-37", null)]
    public void The_program_is_the_same_for_every_platform_and_the_option_writes_one_macro_into_it(string name, long? ofThePlatform)
    {
        Platform platform = TestEnvironment.FindPlatform(name)!;
        Assert.Equal(ofThePlatform, CPlatformSettings.For(platform).PortableMinimumAllocation);

        CCompileResult plain = Compile("plain-" + name, platform, null);
        string text = Text(plain);
        Assert.DoesNotContain(plain.Emit!.Defines, define => define.StartsWith(Define, StringComparison.Ordinal));
        Assert.Contains(
            "#if !defined(" + Define + ")\n" +
            "/* The collector's own rule, for a platform that sets none: small, so that a small platform keeps a small heap. */\n" +
            "#define " + Define + " 65536\n" +
            "#endif\n", text);
        Assert.DoesNotContain("#ifndef " + Define, text);
        Assert.Equal(1, Count(text, "#define " + Define));
        Assert.Contains("static size_t cs2x_gc_threshold = " + Define + ";", text);
        Assert.Contains("    cs2x_gc_threshold = live > " + Define + " ? live : " + Define + ";\n", text);

        // With the option: the number, in bytes, as a macro before everything else. The rest of the program is the same.
        CCompileResult megabytes = Compile("megabytes-" + name, platform, 4096 * 1024);
        string changed = Text(megabytes);
        Assert.Contains(Define + "=4194304", megabytes.Emit!.Defines);
        string block = "#ifndef " + Define + "\n#define " + Define + " 4194304\n#endif\n";
        Assert.Contains(block, changed);
        Assert.True(changed.IndexOf(block, StringComparison.Ordinal) < changed.IndexOf("#if !defined(" + Define + ")\n", StringComparison.Ordinal));
        Assert.Equal(text, changed.Replace(block, ""));
    }

    private static int Count(string text, string part)
    {
        int count = 0;
        for (int at = text.IndexOf(part, StringComparison.Ordinal); at >= 0; at = text.IndexOf(part, at + part.Length, StringComparison.Ordinal)) count++;
        return count;
    }

    /// <summary>
    /// A compiler for the platform that is not there: the build fails when it starts it, and
    /// its log has the command it would have run. So the command of a Windows and of a hosted
    /// build is read on any machine.
    /// </summary>
    private static CToolchain Absent(string compiler, Platform platform)
    {
        CCompilerKind kind = compiler switch { "msvc" => CCompilerKind.Msvc, "gcc" => CCompilerKind.Gcc, _ => CCompilerKind.Clang };
        string path = Path.Combine(TestEnvironment.ArtifactsDirectory, "least-allocation", "no-such-compiler");
        if (platform is HostedPlatform hosted)
        {
            return new CToolchain(kind, path, "none", null)
            {
                HostedName = CToolchainLocator.HostedName(hosted),
                Hosted = hosted.Code,
                Architecture = hosted.Architecture ?? CpuArchitecture.Other
            };
        }
        var native = (NativePlatform)platform;
        return new CToolchain(kind, path, "none", null) { OperatingSystem = native.OperatingSystem, Architecture = native.Architecture };
    }

    /// <summary>
    /// What the compiler is told. Windows, Linux and macOS: the megabyte of the platform, once, unless
    /// the build names a number; then that number, once, and not the platform's as well. A
    /// hosted platform: nothing without the option, so its programs have the collector's 64 KB.
    /// </summary>
    [Theory]
    [InlineData("msvc", "win-xp x86", "/D")]
    [InlineData("msvc", "win-11 x64", "/D")]
    [InlineData("msvc", "win-11 arm64", "/D")]
    [InlineData("clang", "win-10 x86", "-D")]
    [InlineData("clang", "win-11 x64", "-D")]
    [InlineData("gcc", "linux-standard-6 x64", "-D")]
    [InlineData("clang", "linux-standard-6 x64", "-D")]
    [InlineData("clang", "linux-standard-6 arm64", "-D")]
    [InlineData("gcc", "linux-standard-6 riscv64", "-D")]
    [InlineData("gcc", "linux-embedded-6 x64", "-D")]
    [InlineData("clang", "linux-embedded-6 x64", "-D")]
    [InlineData("gcc", "linux-embedded-6 arm64", "-D")]
    [InlineData("clang", "linux-embedded-6 riscv64", "-D")]
    [InlineData("clang", "macos-11 x64", "-D")]
    [InlineData("clang", "macos-11 arm64", "-D")]
    [InlineData("clang", "wasm-2.0", null)]
    [InlineData("clang", "asmjs", null)]
    [InlineData("gcc", "nacl-37 x64", null)]
    [InlineData("clang", "pnacl-37", null)]
    public void The_compiler_is_given_the_megabyte_of_Windows_Linux_and_macOS_and_nothing_for_a_hosted_platform(string compiler, string name, string? option)
    {
        Platform platform = TestEnvironment.FindPlatform(name)!;
        CToolchain absent = Absent(compiler, platform);
        Assert.Null(absent.CannotBuildFor(platform));

        string Command(string folder, long? bytes)
        {
            CCompileResult compiled = Compile(folder + "-" + compiler + "-" + name, platform, bytes);
            Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
            CBuildResult built = CBuilder.Build(compiled.Emit!, absent);
            Assert.False(built.Success);
            string log = TestEnvironment.NormalizeNewlines(built.Log);
            Assert.StartsWith("> ", log);
            Assert.Contains("no-such-compiler", log);
            return log.Substring(0, log.IndexOf('\n'));
        }

        string plain = Command("command", null);
        if (option == null) Assert.DoesNotContain(Define, plain);
        else
        {
            Assert.Contains(" " + option + Define + "=1048576 ", plain);
            Assert.Equal(1, Count(plain, Define));
        }

        // The option: its number where the macros of the program are, and the platform's is gone.
        string named = Command("command-named", 64 * 1024);
        Assert.Contains(" " + (option ?? "-D") + Define + "=65536 ", named);
        Assert.Equal(1, Count(named, Define));
        Assert.DoesNotContain(Define + "=1048576", named);
        if (option == null) Assert.Equal(plain, named.Replace(" -D" + Define + "=65536", "").Replace("command-named-", "command-"));
    }

    [Fact]
    public void The_option_is_refused_with_BoehmGC_and_outside_its_range()
    {
        NativePlatform windows = Assert.IsType<NativePlatform>(TestEnvironment.FindPlatform("win-11 x64"));

        CCompileResult boehm = Compile("boehm", windows, 1024 * 1024, CEmitter.BoehmCollector);
        Assert.False(boehm.Success);
        Assert.Null(boehm.Emit);
        Assert.Contains(
            "The least allocation between two collections (--gc-min-allocation) is a setting of PortableGC, and the program is built with 'boehm', " +
            "which decides by its own rule when to collect. Build the program without the option, or with PortableGC, which is the default.", Errors(boehm));

        // BoehmGC without the option is what it was.
        Assert.True(Compile("boehm-plain", windows, null, CEmitter.BoehmCollector).Success);

        foreach (long bytes in new[] { 0L, 1L, 64 * 1024 - 1, 1024L * 1024 * 1024 + 1, long.MaxValue, -4096L })
        {
            CCompileResult refused = Compile("range", windows, bytes);
            Assert.False(refused.Success);
            Assert.Contains($"The least allocation between two collections (--gc-min-allocation) is from 64 KB to 1048576 KB, and {bytes} bytes is outside that range.", Errors(refused));
        }
        Assert.True(Compile("least", windows, 64 * 1024).Success);
        Assert.True(Compile("most", windows, 1024L * 1024 * 1024).Success);
    }

    [Theory]
    [InlineData("64", 65536L)]
    [InlineData("1024", 1048576L)]
    [InlineData("4096", 4194304L)]
    [InlineData("1048576", 1073741824L)]
    public void The_command_line_takes_kilobytes(string kilobytes, long bytes)
    {
        string project = TestEnvironment.ProgramDirectory(Program);
        foreach (string[] collector in new[] { Array.Empty<string>(), new[] { "--gc", "portable" } })
        {
            string directory = Fresh("cli-" + kilobytes + (collector.Length == 0 ? "" : "-portable"));
            var arguments = new List<string> { project, "-o", directory, "--output-type", "exe-source", "--quiet", "--platform", "win-10 x64", "--gc-min-allocation", kilobytes };
            arguments.AddRange(collector);
            TestEnvironment.CommandLineResult taken = TestEnvironment.CommandLine(arguments.ToArray());
            Assert.True(taken.ExitCode == 0, taken.Output + taken.Error);
            string text = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "Collections.c")));
            Assert.Contains("#ifndef " + Define + "\n#define " + Define + " " + bytes + "\n#endif\n", text);
        }
    }

    [Theory]
    [InlineData("0")]
    [InlineData("63")]
    [InlineData("1048577")]
    [InlineData("99999999999999999999")]
    [InlineData("-4096")]
    [InlineData("4096.5")]
    [InlineData("4mb")]
    [InlineData("4 096")]
    [InlineData("")]
    public void The_command_line_refuses_what_is_no_number_of_kilobytes_in_the_range(string value)
    {
        string directory = Fresh("cli-refused");
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(
            TestEnvironment.ProgramDirectory(Program), "-o", directory, "--gc-min-allocation", value);
        Assert.Equal(2, refused.ExitCode);
        Assert.Equal(
            $"cs2x: '{value}' is not a least allocation between two collections. --gc-min-allocation takes a whole number of kilobytes from 64 to 1048576. " +
            "Without it a program has 1024 (1 MB) on Windows, Linux and macOS platforms and 64 on hosted platforms.\n",
            TestEnvironment.NormalizeNewlines(refused.Error));
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    [Fact]
    public void The_command_line_refuses_the_option_without_a_value_and_with_BoehmGC()
    {
        string project = TestEnvironment.ProgramDirectory(Program);
        string directory = Fresh("cli-boehm");

        TestEnvironment.CommandLineResult missing = TestEnvironment.CommandLine(project, "-o", directory, "--gc-min-allocation");
        Assert.Equal(2, missing.ExitCode);
        Assert.Contains("cs2x: option '--gc-min-allocation' needs a value.", missing.Error);

        foreach (string[] order in new[]
        {
            new[] { "--gc", "boehm", "--gc-min-allocation", "4096" },
            new[] { "--gc-min-allocation", "4096", "--gc", "boehm" }
        })
        {
            TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(new[] { project, "-o", directory, "--platform", "win-10 x64" }.Concat(order).ToArray());
            Assert.Equal(2, refused.ExitCode);
            Assert.Equal(
                "cs2x: option '--gc-min-allocation' is not for BoehmGC (--gc boehm): it sets the least a program allocates between two collections of PortableGC. " +
                "BoehmGC decides by its own rule when to collect. Leave the option out, or build with PortableGC, which is the default.\n",
                TestEnvironment.NormalizeNewlines(refused.Error));
        }
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    /// <summary>
    /// What the number does, on this machine: the program allocates 128 MB and keeps nothing,
    /// so it collects once per least allocation. Without the option that is the megabyte of
    /// Windows, Linux and macOS: 128 collections. The option is a lower bound and no more; a program
    /// with more live data than it collects by the collector's other rule, which it does not change.
    /// </summary>
    [Theory]
    [InlineData("clang", null, 60, 250)]
    [InlineData("clang", 64, 1000, 4100)]
    [InlineData("clang", 1024, 60, 250)]
    [InlineData("clang", 4096, 16, 60)]
    [InlineData("clang", 65536, 1, 4)]
    [InlineData("msvc", null, 60, 250)]
    [InlineData("msvc", 4096, 16, 60)]
    [GccData(null, 60, 250)]
    [GccData(64, 1000, 4100)]
    [GccData(1024, 60, 250)]
    [GccData(4096, 16, 60)]
    [GccData(65536, 1, 4)]
    public void A_program_collects_about_once_per_least_allocation(string compiler, int? kilobytes, int least, int most)
    {
        NativePlatform machine = PlatformCatalog.Host();
        CToolchain? toolchain = CToolchainLocator.Find(compiler, machine);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");
        Assert.SkipWhen(toolchain!.CannotBuildFor(machine) != null, $"'{compiler}' does not build for this machine.");

        CCompileResult compiled = Compile("run-" + compiler + "-" + (kilobytes?.ToString() ?? "default"), null, kilobytes * 1024L);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain);
        Assert.True(built.Success, $"Building with {compiler} failed:\n{built.Log}");

        // The compiler is given the number the build names, and the megabyte of the platform when it names none.
        string command = built.Log.Substring(built.Log.LastIndexOf("> ", StringComparison.Ordinal));
        Assert.Contains("D" + Define + "=" + (kilobytes ?? 1024) * 1024L + " ", command);
        Assert.Equal(1, Count(command, Define));

        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
        Assert.Equal(0, run.ExitCode);
        string[] lines = TestEnvironment.NormalizeNewlines(run.StandardOutput).Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(2, lines.Length);
        Assert.Equal("131072", lines[0]);
        Assert.InRange(int.Parse(lines[1]), least, most);
    }
}

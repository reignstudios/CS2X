using CS2X.Core.Platforms;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The least a program allocates between two collections of PortableGC, and the option that
/// sets it ("cs2x --gc-min-allocation", in kilobytes):
///
///   - it is 4 MB on every platform, in the collector itself (cs2x_gc_portable.c), and no
///     platform and no compiler command line names another;
///   - the option writes its number into the program as a macro, and changes nothing else;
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
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "least-allocation", folder);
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
    public void The_collector_has_four_megabytes_and_the_option_has_a_range()
    {
        Assert.Equal("CS2X_GC_MIN_BYTES_ALLOCD", Define);
        Assert.Equal(4L * 1024 * 1024, CEmitter.MinimumAllocationDefault);
        Assert.Equal(64L * 1024, CEmitter.MinimumAllocationLeast);
        Assert.Equal(1024L * 1024 * 1024, CEmitter.MinimumAllocationMost);
        Assert.Null(new CEmitterOptions().CollectorMinimumAllocation);
    }

    /// <summary>
    /// Windows, Linux and the hosted platforms: the same line of the collector in every program,
    /// and nothing of the platform's beside it.
    /// </summary>
    [Theory]
    [InlineData("win-xp")]
    [InlineData("win-10-x86")]
    [InlineData("win-11")]
    [InlineData("win-11-arm64")]
    [InlineData("linux-standard")]
    [InlineData("linux-embedded")]
    [InlineData("wasm-2.0")]
    [InlineData("asmjs")]
    [InlineData("nacl-37")]
    [InlineData("pnacl-37")]
    public void Every_platform_has_four_megabytes_and_the_option_writes_one_macro_into_the_program(string name)
    {
        Platform platform = PlatformCatalog.Find(name)!;

        CCompileResult plain = Compile("plain-" + name, platform, null);
        string text = Text(plain);
        Assert.DoesNotContain(plain.Emit!.Defines, define => define.StartsWith(Define, StringComparison.Ordinal));
        Assert.Contains(
            "#if !defined(" + Define + ")\n" +
            "/* The least a program allocates between two collections, in bytes: 4 MB, the same on every platform. A build that names another defines this (\"cs2x --gc-min-allocation\"). */\n" +
            "#define " + Define + " " + CEmitter.MinimumAllocationDefault + "\n" +
            "#endif\n", text);
        Assert.DoesNotContain("#ifndef " + Define, text);
        Assert.Contains("static size_t cs2x_gc_threshold = " + Define + ";", text);
        Assert.Contains("    cs2x_gc_threshold = live > " + Define + " ? live : " + Define + ";\n", text);

        // With the option: the number, in bytes, as a macro before everything else. The rest of the program is the same.
        CCompileResult megabyte = Compile("megabyte-" + name, platform, 1024 * 1024);
        string changed = Text(megabyte);
        Assert.Contains(Define + "=1048576", megabyte.Emit!.Defines);
        string block = "#ifndef " + Define + "\n#define " + Define + " 1048576\n#endif\n";
        Assert.Contains(block, changed);
        Assert.True(changed.IndexOf(block, StringComparison.Ordinal) < changed.IndexOf("#if !defined(" + Define + ")\n", StringComparison.Ordinal));
        Assert.Equal(text, changed.Replace(block, ""));
    }

    [Fact]
    public void The_option_is_refused_with_BoehmGC_and_outside_its_range()
    {
        NativePlatform windows = Assert.IsType<NativePlatform>(PlatformCatalog.Find("win-11"));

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
            var arguments = new List<string> { project, "-o", directory, "--quiet", "--platform", "win-10", "--gc-min-allocation", kilobytes };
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
            $"cs2x: '{value}' is not a least allocation between two collections. --gc-min-allocation takes a whole number of kilobytes from 64 to 1048576; 4096, which is 4 MB, is the default.\n",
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
            TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(new[] { project, "-o", directory, "--platform", "win-10" }.Concat(order).ToArray());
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
    /// so it collects once per least allocation. Without the option that is 4 MB: 32
    /// collections. The option is a lower bound and no more; a program with more live data
    /// than it collects by the collector's other rule, which it does not change.
    /// </summary>
    [Theory]
    [InlineData("clang", null, 16, 60)]
    [InlineData("clang", 64, 1000, 4100)]
    [InlineData("clang", 1024, 60, 250)]
    [InlineData("clang", 65536, 1, 4)]
    [InlineData("msvc", null, 16, 60)]
    [InlineData("msvc", 1024, 60, 250)]
    [GccData(null, 16, 60)]
    [GccData(64, 1000, 4100)]
    [GccData(1024, 60, 250)]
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

        // The compiler is given the number when the build names one, and none otherwise: the 4 MB are the collector's own.
        string command = built.Log.Substring(built.Log.LastIndexOf("> ", StringComparison.Ordinal));
        if (kilobytes == null) Assert.DoesNotContain(Define, command);
        else Assert.Contains("D" + Define + "=" + kilobytes.Value * 1024L, command);

        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
        Assert.Equal(0, run.ExitCode);
        string[] lines = TestEnvironment.NormalizeNewlines(run.StandardOutput).Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(2, lines.Length);
        Assert.Equal("131072", lines[0]);
        Assert.InRange(int.Parse(lines[1]), least, most);
    }
}

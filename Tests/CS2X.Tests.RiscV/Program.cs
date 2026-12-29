// Builds the tests of the C target for Linux on 64-bit RISC-V on a PC, with a cross compiler: it generates
// what the tests build on a machine and builds it through CBuilder, as the tests do. The programs then only
// run on the RISC-V machine (run.py), which compares what they print. run.sh does a whole run.
//
//   CS2X.Tests.RiscV apps|options|simd|emu|libraries ID [JOBS]     ID names the compiler in the output: gcc-13, gcc-15 or clang-18.
//
// The compiler is the one CS2X itself finds: CS2X_GCC or CS2X_CLANG names the cross compiler (run.sh).
// CS2X_TEST_GC names the collector, as for the tests. The time limit of a build is CBuilder's own.
// CS2X_RV_ONLY: only the builds whose "kind/name" matches this regular expression (to build a few again).
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text.Json;
using CS2X.Core.Platforms;
using CS2X.Core.Targets;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using CS2X.Tests;
using Xunit;

string set = args[0];
string id = args[1];
int jobs = args.Length > 2 ? int.Parse(args[2]) : Environment.ProcessorCount;
string root = TestEnvironment.RepositoryRoot;
string gc = TestEnvironment.CollectorName;
string top = Path.Combine(root, "artifacts", "riscv-run");
string part = Path.Combine(gc, id, set);
string output = Path.Combine(top, part);
if (Directory.Exists(output)) Directory.Delete(output, true);
Directory.CreateDirectory(output);

string compilerName = id.StartsWith("gcc", StringComparison.Ordinal) ? "gcc" : "clang";
CToolchain toolchain = CToolchainLocator.Find(compilerName)
    ?? throw new InvalidOperationException(compilerName + " was not found:\n" + string.Join("\n", CToolchainLocator.SearchNotes));
if (toolchain.OperatingSystem != OperatingSystemFamily.Linux || toolchain.Architecture != CpuArchitecture.RiscV64)
    throw new InvalidOperationException($"{toolchain} builds for {toolchain.Triple}, not for Linux on 64-bit RISC-V. CS2X_GCC or CS2X_CLANG names the cross compiler.");
// What a RISC-V machine is without --platform, and what --platform names on a PC.
NativePlatform platform = (NativePlatform)PlatformCatalog.Find("linux-standard-6", CpuArchitecture.RiscV64)!;
if (!ReferenceEquals(platform, PlatformCatalog.ForHost(OperatingSystemFamily.Linux, new Version(6, 6, 36, 0), CpuArchitecture.RiscV64, 64, Endianness.Little)))
    throw new InvalidOperationException("A Linux machine with a 64-bit RISC-V processor is not " + platform.Name + ".");
if (toolchain.CannotBuildFor(platform) is string refusal) throw new InvalidOperationException(refusal);

var works = new List<Work>();

if (set == "apps")
{
    // AppTests: single file and multi-file, with the options a program cannot do without.
    foreach (string app in TestEnvironment.AppNames())
    {
        string program = "Apps/" + app;
        BuildOptions required = TestEnvironment.RequiredOptions(program);
        foreach (COutputMode mode in new[] { COutputMode.SingleFile, COutputMode.MultipleFiles })
        {
            works.Add(new Work(mode == COutputMode.SingleFile ? "app" : "app-multi", app,
                () => TestEnvironment.Transpile(program, mode, required, null, platform),
                TestEnvironment.ExpectedOutput(program, required), TestEnvironment.ExpectedExitCode(program), null, 1));
        }
    }

    // ThreadAppTests, the rows with real threads: default, every check, multi-file. Each program runs five times.
    foreach (string app in TestEnvironment.ThreadAppNames())
    {
        string program = "Threads/" + app;
        ThreadSetup threads = ThreadSetup.Native;
        foreach ((string kind, BuildOptions options, COutputMode mode) in new[]
        {
            ("thread", BuildOptions.Default, COutputMode.SingleFile),
            ("thread-checks", BuildOptions.Checks, COutputMode.SingleFile),
            ("thread-multi", BuildOptions.Default, COutputMode.MultipleFiles)
        })
        {
            string? exitCode = TestEnvironment.ThreadFile(program, "exitcode", "txt", threads);
            works.Add(new Work(kind, app,
                () => TestEnvironment.Transpile(program, mode, options, null, platform, threads),
                TestEnvironment.ThreadFile(program, "expected", "txt", threads) ?? throw new InvalidOperationException(program + " has no expected.txt"),
                exitCode == null ? 0 : int.Parse(exitCode.Trim()), TestEnvironment.ThreadFile(program, "stderr", "txt", threads), threads.Runs));
        }
    }

    // LeastAllocationTests, two of its rows: PortableGC collects about once per least allocation.
    if (TestEnvironment.Portable)
    {
        foreach ((int? kilobytes, int least, int most) in new (int?, int, int)[] { (null, 60, 250), (4096, 16, 60) })
        {
            string name = "Collections-" + (kilobytes?.ToString() ?? "default");
            works.Add(new Work("collections", name, () =>
            {
                string folder = Path.Combine(TestEnvironment.ArtifactsDirectory, "Collections-run-" + compilerName + "-" + (kilobytes?.ToString() ?? "default") + "-" + platform.Name);
                Directory.CreateDirectory(folder);
                return CCompiler.Compile(Path.Combine(root, "Tests", "Platforms", "Collections"), folder,
                    new CEmitterOptions { Platform = platform, GarbageCollector = CEmitter.PortableCollector, CollectorMinimumAllocation = kilobytes * 1024L });
            }, "", 0, null, 1) { Extra = new { least, most } });
        }
    }
}
else if (set == "options")
{
    // OptionAppTests, its own rows: every program of Tests/Apps with each combination of the build-wide options other
    // than its default (which "apps" has), and the programs of Tests/Options with every combination. Single file and multi-file.
    foreach (TheoryDataRow<string, string> row in OptionAppTests.Programs())
    {
        object?[] data = ((ITheoryDataRow)row).GetData();
        string program = (string)data[0]!;
        BuildOptions options = BuildOptions.Parse((string)data[1]!);
        foreach (COutputMode mode in new[] { COutputMode.SingleFile, COutputMode.MultipleFiles })
        {
            works.Add(new Work(mode == COutputMode.SingleFile ? "option" : "option-multi", program.Replace('/', '-') + "-" + options.Name, () =>
            {
                CCompileResult compiled = TestEnvironment.Transpile(program, mode, options, null, platform);
                if (!compiled.Success) return compiled;
                // The C compiler gets the enabled options as macros too: the native runtime reads them.
                var defines = new (bool On, string Define)[]
                {
                    (options.NullChecks, CEmitter.NullChecksDefine), (options.BoundsChecks, CEmitter.BoundsChecksDefine), (options.CastChecks, CEmitter.CastChecksDefine),
                    (options.ArithmeticChecks, CEmitter.ArithmeticChecksDefine), (options.ArgumentChecks, CEmitter.ArgumentChecksDefine), (options.StackNulling, CEmitter.StackNullingDefine)
                };
                foreach ((bool on, string define) in defines)
                {
                    if (on != compiled.Emit!.Defines.Contains(define)) throw new InvalidOperationException($"{program} with {options.Name}: the macro {define} is {(on ? "missing" : "set")}");
                }
                return compiled;
            }, TestEnvironment.ExpectedOutput(program, options), TestEnvironment.ExpectedExitCode(program), null, 1));
        }
    }
}
else if (set == "emu")
{
    // The builds with emulated threads, which the tests skip for a PC (ThreadSetup.EmulationBuildsAreSkippedForPC):
    // the rows of ThreadAppTests and ThreadReportTests, for the embedded platform, which allows the option.
    NativePlatform embedded = PlatformCatalog.EmbeddedLike(platform) ?? throw new InvalidOperationException("No embedded platform for " + platform.Name);
    void AddEmulated(string kind, string program, ThreadSetup threads, BuildOptions options, COutputMode mode)
    {
        string? exitCode = TestEnvironment.ThreadFile(program, "exitcode", "txt", threads);
        works.Add(new Work(kind + "-" + threads.Name, Path.GetFileName(program),
            () => TestEnvironment.Transpile(program, mode, options, null, embedded, threads),
            TestEnvironment.ThreadFile(program, "expected", "txt", threads) ?? throw new InvalidOperationException(program + " has no expected.txt"),
            exitCode == null ? 0 : int.Parse(exitCode.Trim()), TestEnvironment.ThreadFile(program, "stderr", "txt", threads), threads.Runs));
    }
    foreach (string app in TestEnvironment.ThreadAppNames())
    {
        foreach (ThreadSetup model in ThreadSetup.Models)
        {
            AddEmulated("emu", "Threads/" + app, model, BuildOptions.Default, COutputMode.SingleFile);
            AddEmulated("emu", "Threads/" + app, model.AsDeterministic(), BuildOptions.Default, COutputMode.SingleFile);
            AddEmulated("emu", "Threads/" + app, model.AsInterleaved(), BuildOptions.Default, COutputMode.SingleFile);
            AddEmulated("emu-checks", "Threads/" + app, model, BuildOptions.Checks, COutputMode.SingleFile);
            AddEmulated("emu-multi", "Threads/" + app, model, BuildOptions.Default, COutputMode.MultipleFiles);
        }
    }
    foreach (string app in TestEnvironment.ThreadReportNames())
    {
        foreach (ThreadSetup model in ThreadSetup.Models)
        {
            AddEmulated("report", "ThreadReports/" + app, model, BuildOptions.Default, COutputMode.SingleFile);
            AddEmulated("report", "ThreadReports/" + app, model.AsInterleaved(), BuildOptions.Default, COutputMode.SingleFile);
        }
    }
}
else if (set == "simd")
{
    // SimdTests: the builds a RISC-V machine has, without the ones in C89 (no C89 tests on RISC-V).
    SimdBuild[] builds = SimdTests.AllBuilds.Where(build => SimdTests.IsFor(build, CpuArchitecture.RiscV64) && !build.C89).ToArray();
    var accelerated = new (string Name, bool Asks)[] { ("none", false), ("no-simd", false), ("rvv", true), ("rvv-no-simd", false), ("rvv-gnu", true), ("rvv-stress", true), ("rvv-zb", true), ("rvv256", true) };
    void Add(string program, SimdBuild build, COutputMode mode, string expected)
    {
        string name = Path.GetFileName(program) + "-" + build.Name;
        string? variant = build.Name is "none" or "no-simd" ? null : build.Name;
        works.Add(new Work(mode == COutputMode.SingleFile ? "simd" : "simd-multi", name, () =>
        {
            CCompileResult compiled = TestEnvironment.Transpile(program, mode, TestEnvironment.RequiredOptions(program), variant, platform,
                simd: build.Simd, configure: build.Everywhere ? null : build.Apply, stress: build.Stress, prepare: build.ChangesDefines ? build.Prepare : null);
            if (!compiled.Success) return compiled;
            if (compiled.Emit!.SimdLevel != build.BuildLevel) throw new InvalidOperationException(name + ": not built for the level that was asked for");
            if (!build.Simd && compiled.Emit.Defines.Any(define => define.StartsWith("CS2X_SIMD_", StringComparison.Ordinal))) throw new InvalidOperationException(name + ": --no-simd left a set");
            if (build.Gnu != compiled.Emit.Defines.Contains(SimdTests.TestGnuDefine)) throw new InvalidOperationException(name + ": the macro of the tests");
            return compiled;
        }, expected, 0, null, 1) { Simd = true });
    }
    foreach (COutputMode mode in new[] { COutputMode.SingleFile, COutputMode.MultipleFiles })
    {
        foreach (SimdBuild build in builds)
        {
            if (mode == COutputMode.MultipleFiles && !SimdTests.IsMultiFile(build.Name)) continue;
            // The stress mode is PortableGC whatever the run asks for, and the macro of the tests changes nothing for Clang: built once.
            if (build.Stress && !TestEnvironment.Portable) continue;
            if (build.Gnu && toolchain.Kind == CCompilerKind.Clang && !TestEnvironment.Portable) continue;
            foreach (string program in SimdTests.SimdPrograms()) Add(program, build, mode, SimdTests.Expected(program, build));
            if (build.Name is "none" or "rvv" or "no-simd")
            {
                foreach (string program in SimdTests.ProgramsOfEveryTarget) Add(program, build, mode, SimdTests.Expected(program, build));
            }
            foreach ((string name, bool asks) in accelerated)
            {
                if (name == build.Name) Add("Simd/Accelerated", build, mode, $"accelerated: {SimdTests.Accelerates(build, toolchain, asks)}\ndot: 30\n");
            }
            Add("Simd/Registers", build, mode, SimdTests.ExpectedRegisters(build, toolchain));
            // The classes of System.Runtime.Intrinsics.Extensions.RiscV: every method, held to the recorded numbers.
            if (mode == COutputMode.SingleFile && !build.Stress && !build.Gnu)
            {
                Add(SimdTests.IntrinsicsExtensionsRiscV, build, mode, SimdTests.ExpectedOfIntrinsics(SimdTests.IntrinsicsExtensionsRiscV, build));
            }
        }
    }
}
else if (set == "libraries")
{
    // LibraryTests: the libraries of Tests/Libraries, each linked into a host in C of Tests/Libraries/Hosts as a static
    // library, so that a host is one file, which is what the RISC-V machine is sent. A dynamic library is built too,
    // for the compiler and the linker alone. With and without a collection at every allocation (PortableGC).
    foreach (bool stress in TestEnvironment.Portable ? new[] { false, true } : new[] { false })
    {
        foreach ((string host, string library, string expected, int runs) in new[]
        {
            ("host_main", "Libraries/Embedded", "expected.main.txt", 1),
            ("host_thread", "Libraries/Embedded", "expected.thread.txt", 1),
            ("host_callers", "Libraries/Called", "expected.txt", ThreadSetup.Native.Runs)
        })
        {
            // A copy for each host: the builds run at the same time, and a library is built inside its copy.
            string variant = "library-" + host + (stress ? "-stress" : "");
            works.Add(new Work(stress ? "library-stress" : "library", host,
                () => TestEnvironment.Transpile(library, COutputMode.SingleFile, BuildOptions.Default, variant, platform, configure: options => options.Library = LibraryKind.Static, stress: stress),
                TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(TestEnvironment.ProgramDirectory(library), expected))), 0, null, runs) { Host = host });
        }
    }
    foreach (string library in new[] { "Libraries/Embedded", "Libraries/Called" })
    {
        works.Add(new Work("library-dynamic", Path.GetFileName(library),
            () => TestEnvironment.Transpile(library, COutputMode.SingleFile, BuildOptions.Default, "library-dynamic", platform, configure: options => options.Library = LibraryKind.Dynamic),
            "", 0, null, 0) { OnlyBuilt = true });
    }
}
else throw new ArgumentException("The set is apps, options, simd, emu or libraries, not '" + set + "'.");

if (Environment.GetEnvironmentVariable("CS2X_RV_ONLY") is { Length: > 0 } only)
    works = works.Where(work => System.Text.RegularExpressions.Regex.IsMatch(work.Kind + "/" + work.Name, only)).ToList();
if (works.Select(work => work.Kind + "/" + work.Name).Distinct().Count() != works.Count) throw new InvalidOperationException("two builds with one name");

var cases = new ConcurrentDictionary<int, object>();
var total = Stopwatch.StartNew();
int done = 0, failed = 0;
Parallel.For(0, works.Count, new ParallelOptions { MaxDegreeOfParallelism = jobs }, index =>
{
    Work work = works[index];
    string exe = Path.Combine(output, work.Kind, work.Name);
    bool ok = false;
    string detail = "";
    string log = "";
    double seconds = 0;
    CEmitResult? emit = null;
    try
    {
        CCompileResult compiled = work.Transpile();
        if (!compiled.Success) detail = "transpiling failed:\n" + string.Join("\n", compiled.Diagnostics);
        else
        {
            emit = compiled.Emit!;
            var watch = Stopwatch.StartNew();
            // A library is built where CBuilder puts it (the directory of its compiler); its host is the program that runs.
            CBuildResult built = CBuilder.Build(emit, toolchain, emit.Library == null ? new CBuildOptions { ExecutablePath = exe } : null);
            seconds = watch.Elapsed.TotalSeconds;
            log = built.Log;
            bool hostBuilt = true;
            if (built.Success && work.Host != null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(exe)!);
                var arguments = new List<string>(CBuilder.SystemOptions(toolchain, platform))
                {
                    "-Wall", "-Werror", "-O1", Path.Combine(root, "Tests", "Libraries", "Hosts", work.Host + ".c"), "-I", Path.GetDirectoryName(built.ExecutablePath)!, built.ExecutablePath!
                };
                arguments.AddRange(built.HostLinks);
                arguments.AddRange(new[] { "-pthread", "-o", exe });
                var host = toolchain.Run(arguments, Path.GetDirectoryName(exe)!, TimeSpan.FromMinutes(10));
                log += "\n" + host.Output;
                hostBuilt = host.Success && File.Exists(exe);
            }
            // As the tests: a compiler that reports a variable read before it is assigned fails the build.
            if (!built.Success) detail = "the build failed:\n" + Tail(log, 3000);
            else if (!hostBuilt) detail = "compiling the host failed:\n" + Tail(log, 3000);
            else if (new[] { "uninitialized", "C4700", "C4701", "C4703" }.Any(sign => log.Contains(sign, StringComparison.OrdinalIgnoreCase)))
                detail = "the compiler reports a variable read before it is assigned\n" + Tail(log, 3000);
            else ok = true;
        }
    }
    catch (Exception error)
    {
        detail = error.GetType().Name + ": " + error.Message;
    }
    cases[index] = new
    {
        kind = work.Kind, name = work.Name, gc, compiler = id, built = ok, buildDetail = detail, buildSeconds = Math.Round(seconds, 1),
        command = log.Split('\n').LastOrDefault(line => line.StartsWith("> ", StringComparison.Ordinal)),
        warnings = log.Split("warning:").Length - 1, compilerOutput = ok && Said(log).Length > 0 ? Tail(Said(log), 1500) : null,
        exe = ok && !work.OnlyBuilt ? Path.GetRelativePath(top, exe) : null, onlyBuilt = work.OnlyBuilt, expected = work.Expected, exitCode = work.ExitCode, stderr = work.Stderr, runs = work.Runs, extra = work.Extra,
        checksAtStart = emit?.PlatformSettings.ChecksProcessorAtStart,
        fused = work.Simd && emit != null && SimdTests.Fuses(toolchain, emit.SimdLevel) ? SimdTests.FusedDigits.Select(rule => new { line = rule.Line, fused = rule.Fused, exact = rule.Exact }).ToArray() : null,
        simd = work.Simd && emit != null ? string.Join("+", new[] { CEmitter.SimdLevelName(emit.SimdLevel) }.Concat(emit.SimdExtensions)) : null
    };
    int now = Interlocked.Increment(ref done);
    if (!ok)
    {
        Interlocked.Increment(ref failed);
        Console.WriteLine($"BUILD FAILED {work.Kind} {work.Name} {id} {gc}: {Tail(detail, 1500)}");
    }
    if (now % 50 == 0) Console.WriteLine($"... {now} of {works.Count}, {failed} failed, {total.Elapsed.TotalSeconds:F0} s");
});

// LinuxStartTests: the program is told what uname says by a library loaded before the C library. It is built here too.
string? told = null;
if (set == "apps")
{
    string source = Path.Combine(output, "told.c");
    told = Path.Combine(output, "told.so");
    File.WriteAllText(source, """
        #include <stdlib.h>
        #include <string.h>
        #include <sys/utsname.h>

        int uname(struct utsname* said)
        {
            const char* system = getenv("CS2X_TEST_UNAME_SYSTEM");
            const char* machine = getenv("CS2X_TEST_UNAME_MACHINE");
            memset(said, 0, sizeof(*said));
            strcpy(said->sysname, system != NULL ? system : "");
            strcpy(said->machine, machine != NULL ? machine : "");
            return 0;
        }

        """);
    var result = toolchain.Run(new[] { "-shared", "-fPIC", source, "-o", told }, output, TimeSpan.FromMinutes(10));
    if (!result.Success || !File.Exists(told)) throw new InvalidOperationException("told.so: " + result.Output);
}

string manifest = Path.Combine(top, $"manifest-{gc}-{id}-{set}.json");
File.WriteAllText(manifest, JsonSerializer.Serialize(new
{
    gc, set, compiler = id, version = toolchain.Version, triple = toolchain.Triple, path = toolchain.CompilerPath, platform = platform.Name, description = platform.Description,
    folder = part, told = told == null ? null : Path.GetRelativePath(top, told), jobs, buildSeconds = Math.Round(total.Elapsed.TotalSeconds),
    cases = Enumerable.Range(0, works.Count).Select(index => cases[index]).ToArray()
}, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"BUILT {gc} {set} {id} ({toolchain.Version}): {works.Count} builds, {failed} failed, {total.Elapsed.TotalSeconds:F0} s with {jobs} at a time, platform {platform.Name} -> {manifest}");

// What the compiler printed, without the command lines CBuilder writes in front.
static string Said(string log) => string.Join("\n", log.Split('\n').Where(line => !line.StartsWith("> ", StringComparison.Ordinal))).Trim();

static string Tail(string text, int length) => text.Length <= length ? text : text.Substring(text.Length - length);

sealed record Work(string Kind, string Name, Func<CCompileResult> Transpile, string Expected, int ExitCode, string? Stderr, int Runs)
{
    public object? Extra { get; init; }
    public bool Simd { get; init; }

    /// <summary>The host in C (Tests/Libraries/Hosts) a library is linked into; the host is the program that runs.</summary>
    public string? Host { get; init; }

    /// <summary>A build that is not run on the RISC-V machine: it shows that the compiler and the linker take it.</summary>
    public bool OnlyBuilt { get; init; }
}

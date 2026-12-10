using System.Collections.Concurrent;
using CS2X.Core;
using CS2X.Core.Platforms;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The hosted programs in the host they are made for: the page CS2X writes next to a program
/// (CBuildResult.HostPage) is loaded by a browser, and what the page shows is compared with
/// what the program prints everywhere else.
///
///   wasm-2.0    Firefox
///   asmjs       Firefox, which must also say that it compiled the program as asm.js
///   nacl-37     Chrome, where the program is a Pepper plugin
///   pnacl-37    Chrome, when it has the component that translates the bitcode. A Chrome
///               without it says so, and the tests are skipped with what it said
///
/// The browsers are named by CS2X_FIREFOX and CS2X_CHROME (BrowserHost); without the variable
/// of its browser a test is skipped, as it is without the SDK of its platform. HostedAppTests
/// runs the same programs without a browser (node.js, the loader of the Native Client SDK).
///
/// Every application is run, and three of the thread programs with the threads the platform
/// has: in a browser the threads of a WebAssembly program are workers of a page, and those of
/// a Native Client program run beside the thread of the plugin, which neither node.js nor the
/// loader shows.
///
/// A page shows standard output and standard error as one text. A program that ends with
/// exit code 0 writes nothing to standard error, so there the text is compared as a whole;
/// of another program the text has to start with its standard output.
///
/// A test run with BoehmGC (CS2X_TEST_GC=boehm) has the programs BoehmGC builds and no others:
/// nothing for a platform BoehmGC is not allowed on, and for Native Client the applications
/// without the thread programs, whose real threads BoehmGC cannot stop there.
/// </summary>
public abstract class BrowserAppTests<TPlatform> where TPlatform : IHostedPlatformName
{
    private static HostedPlatform Platform => Assert.IsType<HostedPlatform>(PlatformCatalog.Find(TPlatform.Name));

    /// <summary>True when the programs of the platform are built and run in this test run (TheoryWhen).</summary>
    public static bool InThisRun => TestEnvironment.TestedInThisRun(Platform);

    protected abstract BrowserKind Browser { get; }

    private static readonly string[] ThreadPrograms = { "ThreadBasics", "ThreadGarbage", "ThreadSignals" };

    /// <summary>The threads a thread program is built with: the ones the platform has.</summary>
    private static ThreadSetup Threads(HostedPlatform platform) => platform.Threads == ThreadSupport.Preemptive ? ThreadSetup.Native : ThreadSetup.Nested;

    public static IEnumerable<TheoryDataRow<string>> Programs()
    {
        HostedPlatform platform = Platform;
        foreach (string app in TestEnvironment.AppNames()) yield return new TheoryDataRow<string>("Apps/" + app);

        if (TestEnvironment.Collector == CEmitter.BoehmCollector && Threads(platform).IsNative && !CPlatformSettings.For(platform).BoehmHasThreads) yield break;
        foreach (string app in ThreadPrograms) yield return new TheoryDataRow<string>("Threads/" + app);
    }

    /// <summary>Why the browser does not run programs of a platform at all, by platform; null when it does. Found once, with HelloWorld.</summary>
    private static readonly ConcurrentDictionary<string, Lazy<string?>> Refusals = new();

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Programs))]
    public void The_page_of_a_program_shows_in_the_browser_what_the_program_prints(string program)
    {
        string? browser = BrowserHost.Find(Browser, out string note);
        Assert.SkipWhen(browser == null, note);

        HostedPlatform platform = Platform;
        CToolchain toolchain = TestEnvironment.HostedToolchain(platform);

        ThreadSetup? threads = program.StartsWith("Threads/", StringComparison.Ordinal) ? Threads(platform) : null;

        // A browser that has nothing to run the platform's programs with (a Chrome without the translator of Portable Native Client) says so once.
        if (platform.Code == HostedCode.PortableNativeClient && program != "Apps/HelloWorld")
        {
            string? refusal = Refusals.GetOrAdd(platform.Name, name => new Lazy<string?>(() =>
            {
                BrowserRun probe = BuildAndRun("Apps/HelloWorld", null, platform, toolchain, browser!, out _);
                return !probe.Ended && probe.Failure.Contains("is not installed", StringComparison.Ordinal) ? probe.Failure : null;
            })).Value;
            Assert.SkipWhen(refusal != null, $"The browser does not run programs for platform '{platform.Name}': {refusal}");
        }

        BrowserRun run = BuildAndRun(program, threads, platform, toolchain, browser!, out BuildOptions options);
        Assert.SkipWhen(
            platform.Code == HostedCode.PortableNativeClient && !run.Ended && run.Failure.Contains("is not installed", StringComparison.Ordinal),
            $"The browser does not run programs for platform '{platform.Name}': {run.Failure}");
        Assert.True(run.Ended, "The program did not end in the browser.\n" + run.Describe());

        string expected;
        int expectedExitCode;
        if (threads != null)
        {
            string? text = TestEnvironment.ThreadFile(program, "expected", "txt", threads);
            Assert.True(text != null, $"'{program}' has no expected.txt.");
            expected = text!;
            string? exitCode = TestEnvironment.ThreadFile(program, "exitcode", "txt", threads);
            expectedExitCode = exitCode == null ? 0 : int.Parse(exitCode.Trim());
        }
        else
        {
            expected = TestEnvironment.ExpectedOutput(program, options);
            expectedExitCode = TestEnvironment.ExpectedExitCode(program);
        }

        string shown = TestEnvironment.NormalizeNewlines(run.Output);
        if (expectedExitCode == 0) Assert.Equal(expected, shown);
        else Assert.StartsWith(expected, shown);
        Assert.True(expectedExitCode == run.ExitCode, $"Exit code {run.ExitCode}, expected {expectedExitCode}.\n" + run.Describe());

        if (platform.Code == HostedCode.AsmJs)
        {
            Assert.True(
                run.Console.Contains("Successfully compiled asm.js code", StringComparison.Ordinal),
                "The browser did not say that it compiled the program as asm.js.\n" + run.Describe());
        }
    }

    private BrowserRun BuildAndRun(string program, ThreadSetup? threads, HostedPlatform platform, CToolchain toolchain, string browser, out BuildOptions options)
    {
        options = threads != null ? BuildOptions.Default : TestEnvironment.RequiredOptions(program);
        CCompileResult compiled = TestEnvironment.Transpile(program, COutputMode.SingleFile, options, platform: platform, threads: threads);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        // In a folder of its own: HostedAppTests builds the same C at the same time, into the folder of the C.
        string folder = Path.Combine(compiled.Emit!.OutputDirectory, "browser");
        var buildOptions = new CBuildOptions { HostFiles = true, ExecutablePath = Path.Combine(folder, compiled.Emit.ProgramName + "-" + toolchain.Name) };
        CBuildResult built = CBuilder.Build(compiled.Emit, toolchain, buildOptions);
        Assert.True(built.Success, $"Building for {platform.Name} failed:\n{built.Log}");
        Assert.True(built.HostPage != null && File.Exists(built.HostPage), "The build wrote no page for the host.");

        string work = Path.Combine(TestEnvironment.ArtifactsDirectory, "browser", platform.Name + "-" + program.Replace('/', '-') + (TestEnvironment.Collector == null ? "" : "-" + TestEnvironment.Collector));
        return BrowserHost.Run(Browser, browser, built.HostPage!, work, TimeSpan.FromMinutes(2));
    }
}

public sealed class FirefoxWasmTests : BrowserAppTests<WasmPlatform>
{
    protected override BrowserKind Browser => BrowserKind.Firefox;
}

public sealed class FirefoxAsmJsTests : BrowserAppTests<AsmJsPlatform>
{
    protected override BrowserKind Browser => BrowserKind.Firefox;
}

public sealed class ChromeNaClTests : BrowserAppTests<NaClPlatform>
{
    protected override BrowserKind Browser => BrowserKind.Chrome;
}

public sealed class ChromePNaClTests : BrowserAppTests<PNaClPlatform>
{
    protected override BrowserKind Browser => BrowserKind.Chrome;
}

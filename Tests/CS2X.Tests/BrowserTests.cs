using System.Collections.Concurrent;
using CS2X.Core;
using CS2X.Core.Platforms;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// A hosted program in the host it is made for: built with the page CS2X writes next to a
/// program (CBuildResult.HostPage), which a browser loads (BrowserHost).
///
/// For asm.js that browser is the only host. An asm.js program is for the engine that compiles
/// asm.js ahead of time, the asm.js compiler of Firefox (the one Firefox OS has), so every test
/// that runs one runs it in the Firefox CS2X_FIREFOX names, which must also say that it compiled
/// the program as asm.js. No test runs an asm.js program in node.js or anything else, and
/// without CS2X_FIREFOX such a test is skipped (<see cref="RunAsmJs"/>).
/// </summary>
internal static class BrowserProgram
{
    /// <summary>How long a program has in a browser.</summary>
    public static readonly TimeSpan Limit = TimeSpan.FromMinutes(2);

    /// <summary>The Firefox that runs the asm.js programs of the tests. The test is skipped without it.</summary>
    public static string FirefoxForAsmJs()
    {
        string? firefox = BrowserHost.Find(BrowserKind.Firefox, out string note);
        Assert.SkipWhen(firefox == null, "An asm.js program is run in Firefox only. " + note);
        return firefox!;
    }

    /// <summary>
    /// Builds the program with what its host loads and runs its page in the browser.
    /// The build is in a folder of its own, below the folder of the C: a test that runs the
    /// program without a browser builds the same C at the same time, into the folder of the C.
    /// </summary>
    public static BrowserRun BuildAndRun(CEmitResult emit, CToolchain toolchain, BrowserKind kind, string browser, bool optimize = true, IReadOnlyList<string>? hostSources = null)
    {
        string folder = Path.Combine(emit.OutputDirectory, "browser");
        var buildOptions = new CBuildOptions { HostFiles = true, Optimize = optimize, ExecutablePath = Path.Combine(folder, emit.ProgramName + "-" + toolchain.Name) };
        // The C of a library, with the program in C of its host (LibraryTests).
        if (hostSources != null) buildOptions.HostSources = hostSources;
        CBuildResult built = CBuilder.Build(emit, toolchain, buildOptions);
        Assert.True(built.Success, $"Building with {toolchain.Name} failed:\n{built.Log}");

        // The programs of the other platforms are also built without a page, by the tests that run them without a browser, and are looked at there.
        if (toolchain.Hosted == HostedCode.AsmJs) TestEnvironment.AssertNoUninitializedRead(built);
        Assert.True(built.HostPage != null && File.Exists(built.HostPage), "The build wrote no page for the host.");

        // The folder of the C names the program, how it was built and its platform: one folder of the browser for each build.
        string work = Path.Combine(TestEnvironment.ArtifactsDirectory, "browser", Path.GetFileName(emit.OutputDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)));
        return BrowserHost.Run(kind, browser, built.HostPage!, work, Limit);
    }

    /// <summary>
    /// Builds an asm.js program and runs it in Firefox, which must end it and must say that it
    /// compiled it as asm.js. Nothing on a machine runs such a program without a browser: the
    /// build has no command for that and says why.
    ///
    /// A build without optimization is the exception to the second: Emscripten writes such a
    /// program as plain JavaScript ("almost asm" where an optimized one has "use asm"), and
    /// Firefox runs it without its asm.js compiler. That is what "cs2x --debug" builds for this
    /// platform, and DOCS.md says so; a Firefox that does compile it fails here, so that the
    /// sentence is looked at again.
    /// </summary>
    public static BrowserRun RunAsmJs(CEmitResult emit, CToolchain toolchain, string firefox, bool optimize = true, IReadOnlyList<string>? hostSources = null)
    {
        Assert.Equal(HostedCode.AsmJs, toolchain.Hosted);
        Assert.True(toolchain.Tools is { RunCommand.Count: 0, RunNote.Length: > 0 }, "The compiler of asm.js names something that runs its programs here.");
        BrowserRun run = BuildAndRun(emit, toolchain, BrowserKind.Firefox, firefox, optimize, hostSources);
        Assert.True(run.Ended, "The program did not end in the browser.\n" + run.Describe());
        if (optimize) AssertCompiledAsAsmJs(run);
        else Assert.False(run.Console.Contains(CompiledAsAsmJs, StringComparison.Ordinal), "The browser compiled a program built without optimization as asm.js.\n" + run.Describe());
        return run;
    }

    /// <summary>What Firefox writes to its console when its asm.js compiler took a program.</summary>
    private const string CompiledAsAsmJs = "Successfully compiled asm.js code";

    public static void AssertCompiledAsAsmJs(BrowserRun run)
    {
        Assert.True(
            run.Console.Contains(CompiledAsAsmJs, StringComparison.Ordinal),
            "The browser did not say that it compiled the program as asm.js.\n" + run.Describe());
    }

    /// <summary>
    /// Compares what the page showed with what the program prints. A page shows standard output
    /// and standard error as one text, in the order they came. A program that ends with exit
    /// code 0 writes nothing to standard error, so there the text is the standard output. Of a
    /// program that ends with another code the text starts with its standard output, and where
    /// the test knows what it writes to standard error (<paramref name="expectedError"/>) the
    /// text is the two, one after the other.
    /// </summary>
    public static void AssertShows(BrowserRun run, string expected, int expectedExitCode, string? expectedError = null)
    {
        string shown = TestEnvironment.NormalizeNewlines(run.Output);
        if (expectedExitCode == 0) Assert.Equal(expected, shown);
        else if (expectedError != null) Assert.Equal(expected + expectedError, shown);
        else Assert.StartsWith(expected, shown);
        Assert.True(expectedExitCode == run.ExitCode, $"Exit code {run.ExitCode}, expected {expectedExitCode}.\n" + run.Describe());
    }
}

/// <summary>
/// The hosted programs in the host they are made for: the page CS2X writes next to a program
/// (CBuildResult.HostPage) is loaded by a browser, and what the page shows is compared with
/// what the program prints everywhere else.
///
///   wasm-2.0    Firefox
///   asmjs       Firefox, which must also say that it compiled the program as asm.js. This is
///               where an asm.js program runs at all: nothing else runs one (BrowserProgram)
///   nacl-37 x64     Chrome, where the program is a Pepper plugin
///   pnacl-37    Chrome, when it has the component that translates the bitcode. A Chrome
///               without it says so, and the tests are skipped with what it said
///
/// The browsers are named by CS2X_FIREFOX and CS2X_CHROME (BrowserHost); without the variable
/// of its browser a test is skipped, as it is without the SDK of its platform. HostedAppTests
/// runs the programs of the other platforms without a browser as well (node.js, the loader of
/// the Native Client SDK).
///
/// Every application is run. Where the platform has threads of its own, three of the thread
/// programs are run with them too (BrowserThreadedAppTests): in a browser the threads of a
/// WebAssembly program are workers of a page, and those of a Native Client program run beside
/// the thread of the plugin, which neither node.js nor the loader shows. The thread programs
/// of asm.js, whose threads take turns on one, are all run in Firefox by AsmJsThreadTests.
///
/// A page shows standard output and standard error as one text (BrowserProgram.AssertShows).
///
/// A hosted platform has PortableGC only, so a test run with BoehmGC (CS2X_TEST_GC=boehm) has
/// none of these (TestEnvironment.HostedInThisRun).
/// </summary>
public abstract class BrowserAppTests
{
    protected abstract string PlatformName { get; }

    protected abstract BrowserKind Browser { get; }

    /// <summary>True when the programs of the hosted platforms are built and run in this test run (TheoryWhen).</summary>
    public static bool InThisRun => TestEnvironment.HostedInThisRun;

    public static IEnumerable<TheoryDataRow<string>> Programs()
    {
        foreach (string app in TestEnvironment.AppNames()) yield return new TheoryDataRow<string>("Apps/" + app);
    }

    /// <summary>Why the browser does not run programs of a platform at all, by platform; null when it does. Found once, with HelloWorld.</summary>
    private static readonly ConcurrentDictionary<string, Lazy<string?>> Refusals = new();

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Programs))]
    public void The_page_of_a_program_shows_in_the_browser_what_the_program_prints(string program)
    {
        Shows(program);
    }

    protected void Shows(string program)
    {
        string? browser = BrowserHost.Find(Browser, out string note);
        Assert.SkipWhen(browser == null, note);

        HostedPlatform platform = Assert.IsType<HostedPlatform>(TestEnvironment.FindPlatform(PlatformName));
        CToolchain toolchain = TestEnvironment.HostedToolchain(platform);

        // A thread program is built with the threads the platform has.
        bool threadProgram = program.StartsWith("Threads/", StringComparison.Ordinal);
        ThreadSetup? threads = !threadProgram ? null : platform.Threads == ThreadSupport.Preemptive ? ThreadSetup.Native : ThreadSetup.Nested;

        // A browser that has nothing to run the platform's programs with (a Chrome without the translator of Portable Native Client) says so once.
        if (platform.Code == HostedCode.PortableNativeClient && program != "Apps/HelloWorld")
        {
            string? refusal = Refusals.GetOrAdd(platform.FullName, name => new Lazy<string?>(() =>
            {
                BrowserRun probe = BuildAndRun("Apps/HelloWorld", null, platform, toolchain, browser!, out _);
                return !probe.Ended && probe.Failure.Contains("is not installed", StringComparison.Ordinal) ? probe.Failure : null;
            })).Value;
            Assert.SkipWhen(refusal != null, $"The browser does not run programs for platform '{platform.FullName}': {refusal}");
        }

        BrowserRun run = BuildAndRun(program, threads, platform, toolchain, browser!, out BuildOptions options);
        Assert.SkipWhen(
            platform.Code == HostedCode.PortableNativeClient && !run.Ended && run.Failure.Contains("is not installed", StringComparison.Ordinal),
            $"The browser does not run programs for platform '{platform.FullName}': {run.Failure}");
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

        BrowserProgram.AssertShows(run, expected, expectedExitCode);
        if (platform.Code == HostedCode.AsmJs) BrowserProgram.AssertCompiledAsAsmJs(run);
    }

    private BrowserRun BuildAndRun(string program, ThreadSetup? threads, HostedPlatform platform, CToolchain toolchain, string browser, out BuildOptions options)
    {
        options = threads != null ? BuildOptions.Default : TestEnvironment.RequiredOptions(program);
        CCompileResult compiled = TestEnvironment.Transpile(program, COutputMode.SingleFile, options, platform: platform, threads: threads);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        return BrowserProgram.BuildAndRun(compiled.Emit!, toolchain, Browser, browser);
    }
}

/// <summary>The same for a platform that has threads of its own: three of the thread programs as well, with those threads.</summary>
public abstract class BrowserThreadedAppTests : BrowserAppTests
{
    public static IEnumerable<TheoryDataRow<string>> ThreadPrograms()
    {
        foreach (string app in new[] { "ThreadBasics", "ThreadGarbage", "ThreadSignals" }) yield return new TheoryDataRow<string>("Threads/" + app);
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(ThreadPrograms))]
    public void The_page_of_a_thread_program_shows_in_the_browser_what_the_program_prints(string program)
    {
        Shows(program);
    }
}

public sealed class FirefoxWasmTests : BrowserThreadedAppTests
{
    protected override string PlatformName => "wasm-2.0";
    protected override BrowserKind Browser => BrowserKind.Firefox;
}

public sealed class FirefoxAsmJsTests : BrowserAppTests
{
    protected override string PlatformName => "asmjs";
    protected override BrowserKind Browser => BrowserKind.Firefox;
}

public sealed class ChromeNaClTests : BrowserThreadedAppTests
{
    protected override string PlatformName => "nacl-37 x64";
    protected override BrowserKind Browser => BrowserKind.Chrome;
}

public sealed class ChromePNaClTests : BrowserThreadedAppTests
{
    protected override string PlatformName => "pnacl-37";
    protected override BrowserKind Browser => BrowserKind.Chrome;
}

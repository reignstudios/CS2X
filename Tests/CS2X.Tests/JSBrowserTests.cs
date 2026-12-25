using System.Text.RegularExpressions;
using CS2X.Core.Platforms;
using CS2X.Emitter.JS;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// JavaScript programs in the browsers: the page CS2X writes next to a program
/// (JSEmitResult.PageFile) is loaded by a browser, and what the page shows is compared with
/// what the program prints everywhere else. node.js is the main host of the tests (JSAppTests
/// runs every application there); a browser runs a smaller set:
///
///   - five applications, HelloWorld (the page and the console), Strings, Arithmetic, Long
///     (64-bit integers, which are two numbers each: every engine has to compute the same
///     with them) and Exceptions, each as a program for any engine (es-2015) and as a
///     program for that browser alone (firefox-40, chrome-41);
///   - a program for another engine, which the browser has to refuse: the page shows why, and
///     reports exit code 70.
///
/// The browsers are the ones CS2X_FIREFOX and CS2X_CHROME name (BrowserHost); without the
/// variable of its browser a test is skipped. Safari is not on a Windows machine, so a
/// program for safari-9 is only ever seen refused. A program for node-4 has no page; a
/// browser is given it with the page of the general build, and refuses it as well.
///
/// A page shows standard output and standard error as one text. A program that ends with
/// exit code 0 writes nothing to standard error, so there the text is compared as a whole;
/// of another program the text has to start with its standard output.
/// </summary>
public abstract class JSBrowserTests
{
    protected abstract BrowserKind Browser { get; }

    /// <summary>The platform of this browser alone: "firefox-40".</summary>
    protected abstract string OwnPlatform { get; }

    /// <summary>True when the JavaScript programs are run in this test run (TheoryWhen).</summary>
    public static bool InThisRun => JSTestEnvironment.InThisRun;

    private static readonly string[] Apps = { "HelloWorld", "Strings", "Arithmetic", "Long", "Exceptions" };

    public static IEnumerable<TheoryDataRow<string, bool>> Programs()
    {
        foreach (string app in Apps)
        {
            yield return new TheoryDataRow<string, bool>("Apps/" + app, false);
            yield return new TheoryDataRow<string, bool>("Apps/" + app, true);
        }
    }

    public static IEnumerable<TheoryDataRow<string>> EnginePlatforms()
    {
        foreach (JavaScriptEnginePlatform platform in PlatformCatalog.All.OfType<JavaScriptEnginePlatform>()) yield return new TheoryDataRow<string>(platform.FullName);
    }

    private BrowserRun Run(string program, string? platform, out BuildOptions options)
    {
        string? browser = BrowserHost.Find(Browser, out string note);
        Assert.SkipWhen(browser == null, note);

        options = TestEnvironment.RequiredOptions(program);
        JSCompileResult compiled = JSTestEnvironment.Transpile(program, options, platform);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        string work = Path.Combine(JSTestEnvironment.ArtifactsDirectory, "browser", Browser + "-" + (platform ?? "es-2015") + "-" + program.Replace('/', '-'));
        string? page = compiled.Emit!.PageFile;
        if (page == null)
        {
            // A program for node.js alone has no page. A browser is given it all the same, with the page
            // of the same program for any engine, in a folder of their own.
            JSCompileResult general = JSTestEnvironment.Transpile(program, options);
            Assert.True(general.Success, "Transpiling failed:\n" + string.Join("\n", general.Diagnostics));
            string folder = work + "-files";
            if (Directory.Exists(folder)) Directory.Delete(folder, recursive: true);
            Directory.CreateDirectory(folder);
            page = Path.Combine(folder, Path.GetFileName(general.Emit!.PageFile!));
            File.Copy(general.Emit.PageFile!, page);
            File.Copy(compiled.Emit.ScriptFile, Path.Combine(folder, Path.GetFileName(compiled.Emit.ScriptFile)));
        }
        Assert.True(File.Exists(page), "No page was written for the program.");
        return BrowserHost.Run(Browser, browser!, page, work, TimeSpan.FromMinutes(2));
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Programs))]
    public void The_page_of_a_program_shows_in_the_browser_what_the_program_prints(string program, bool forThisBrowserOnly)
    {
        BrowserRun run = Run(program, forThisBrowserOnly ? OwnPlatform : null, out BuildOptions options);
        Assert.True(run.Ended, "The program did not end in the browser.\n" + run.Describe());

        string expected = JSTestEnvironment.ExpectedOutput(program, options);
        int expectedExitCode = TestEnvironment.ExpectedExitCode(program);
        string shown = TestEnvironment.NormalizeNewlines(run.Output);
        if (expectedExitCode == 0) Assert.Equal(expected, shown);
        else Assert.StartsWith(expected, shown);
        Assert.True(expectedExitCode == run.ExitCode, $"Exit code {run.ExitCode}, expected {expectedExitCode}.\n" + run.Describe());
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(EnginePlatforms))]
    public void The_browser_refuses_a_program_for_another_engine(string platform)
    {
        // Its own platform is not another engine: the theory above runs that.
        if (platform == OwnPlatform) return;

        JavaScriptEnginePlatform built = Assert.IsType<JavaScriptEnginePlatform>(TestEnvironment.FindPlatform(platform));
        JavaScriptEnginePlatform own = Assert.IsType<JavaScriptEnginePlatform>(TestEnvironment.FindPlatform(OwnPlatform));

        BrowserRun run = Run("Apps/HelloWorld", platform, out _);
        Assert.True(run.Ended, "The page did not report the refusal.\n" + run.Describe());
        Assert.True(run.ExitCode == JSEmitter.WrongEngineExitCode, $"Exit code {run.ExitCode}, expected {JSEmitter.WrongEngineExitCode}.\n" + run.Describe());

        // Nothing of the program ran: the page shows the refusal and nothing else.
        Assert.Matches(
            "^" + Regex.Escape($"CS2X: this program was built for {built.EngineName} {built.MinimumVersion} or later and cannot run in {own.EngineName} ") + "\\d+"
            + Regex.Escape($". Build it for this browser (cs2x --platform {own.FullName}) or for any browser (cs2x without --platform).") + "\n$",
            TestEnvironment.NormalizeNewlines(run.Output));
    }
}

public sealed class FirefoxJSTests : JSBrowserTests
{
    protected override BrowserKind Browser => BrowserKind.Firefox;
    protected override string OwnPlatform => "firefox-40";
}

public sealed class ChromeJSTests : JSBrowserTests
{
    protected override BrowserKind Browser => BrowserKind.Chrome;
    protected override string OwnPlatform => "chrome-41";
}

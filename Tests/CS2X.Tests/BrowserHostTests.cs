using Xunit;

namespace CS2X.Tests;

/// <summary>
/// What BrowserHost does with a browser that never opens the page. A Firefox with a new profile
/// does that now and then (it shows its home page instead), which is why the host starts a
/// browser again that has asked for nothing. No browser is needed here: the command interpreter
/// of Windows stands in for one, as it asks a server for nothing either.
/// </summary>
public sealed class BrowserHostTests
{
    [Fact]
    public void A_browser_that_asks_for_nothing_is_started_again_twice_and_then_given_up()
    {
        string? standIn = OperatingSystem.IsWindows() ? Environment.GetEnvironmentVariable("ComSpec") : null;
        Assert.SkipWhen(standIn == null || !File.Exists(standIn), "The stand-in for a browser is the command interpreter of Windows.");

        string folder = Path.Combine(TestEnvironment.ArtifactsDirectory, "browser-host");
        Directory.CreateDirectory(folder);
        string page = Path.Combine(folder, "page.html");
        File.WriteAllText(page, "<html><body><pre id=\"output\"></pre></body></html>\n");
        string work = Path.Combine(folder, "work");

        // Three starts and two seconds of silence have to fit into the whole time, and while every other
        // test class starts its first programs a start alone has taken seconds: so the whole time is long.
        BrowserRun run = BrowserHost.Run(BrowserKind.Chrome, standIn!, page, work, TimeSpan.FromSeconds(15), TimeSpan.FromSeconds(1));

        Assert.False(run.Ended);
        Assert.Equal("the page reported nothing within 15 s", run.Failure);
        Assert.Equal(
            new[]
            {
                "(nothing asked for within 1 s of start 1: the browser was ended and started again)",
                "(nothing asked for within 1 s of start 2: the browser was ended and started again)"
            },
            run.Requests);
        Assert.Equal(2, File.ReadAllLines(Path.Combine(work, "started-again.txt")).Length);

        // Every start had a profile of its own, and of a browser that reported nothing they stay.
        Assert.True(Directory.Exists(Path.Combine(work, "profile")));
        Assert.True(Directory.Exists(Path.Combine(work, "profile-2")));
        Assert.True(Directory.Exists(Path.Combine(work, "profile-3")));
        Assert.False(Directory.Exists(Path.Combine(work, "profile-4")));
    }
}

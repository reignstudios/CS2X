using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;

namespace CS2X.Tests;

/// <summary>Which browser runs a page.</summary>
public enum BrowserKind
{
    Firefox,
    Chrome
}

/// <summary>What a program did in a browser.</summary>
public sealed class BrowserRun
{
    /// <summary>True when the page reported that the program ended.</summary>
    public bool Ended { get; init; }

    /// <summary>The exit code of the program, when it ended.</summary>
    public int ExitCode { get; init; }

    /// <summary>What the page showed: everything the program printed, standard output and standard error in the order they came.</summary>
    public string Output { get; init; } = "";

    /// <summary>Why there is no exit code: the page's own words (the host did not load the program, it crashed), or that nothing came in time.</summary>
    public string Failure { get; init; } = "";

    /// <summary>The console of the browser, where it writes one (Firefox, when it ended by itself).</summary>
    public string Console { get; init; } = "";

    /// <summary>What the browser asked the server for, with the answer to each.</summary>
    public IReadOnlyList<string> Requests { get; init; } = Array.Empty<string>();

    public string Describe() =>
        (Ended ? "exit code " + ExitCode : "no exit code: " + Failure) + "\nOutput:\n" + Output + "\nRequests:\n" + string.Join("\n", Requests) + (Console.Length > 0 ? "\nConsole:\n" + Console : "");
}

/// <summary>
/// Runs the page CS2X writes for a hosted program (CBuildResult.HostPage) in a browser, without a
/// window and without anyone at the machine:
///
///   - a server on localhost, on a port that is free, serves the folder of the page. A page
///     from a file would not do: a browser loads neither a WebAssembly module nor a Native
///     Client program from one;
///   - the page is served with a few lines added at its end that wait until it shows the exit
///     code and then post what it shows to the server. The page itself is what CS2X wrote;
///   - the browser is started with a profile of its own in a new folder, so it shares nothing
///     with a browser of the user, and is ended when the result is there or the time is up.
///     Only that process and what it started are ended;
///   - a browser that has asked the server for nothing 30 s after its start is ended and started
///     again with another new profile, twice at most (see Run). The folder of the run then has
///     a file started-again.txt that says when.
///
/// The browsers are the ones the environment variables CS2X_FIREFOX and CS2X_CHROME name (the
/// executable). Nothing is looked for: a test without its variable is skipped, so a test run
/// never starts a browser nobody named.
///
///   Firefox   --headless --no-remote --wait-for-browser --profile DIR URL. The profile lets
///             a page close its window (which ends a headless Firefox) and turns off what a
///             new profile does at its first start, updates among it, with settings of the
///             profile only: nothing of the installation is set. XRE_CONSOLE_LOG names a file Firefox
///             writes its console to; "Successfully compiled asm.js code" in it says that
///             Firefox took a program as asm.js.
///   Chrome    --headless=chrome --enable-nacl --user-data-dir=DIR URL. The older --headless
///             has no Native Client.
///
/// A WebAssembly program with threads needs shared memory, which a browser gives only to a page
/// that is isolated from other origins; the server sends the two headers for that.
/// </summary>
public static class BrowserHost
{
    public const string FirefoxVariable = "CS2X_FIREFOX";
    public const string ChromeVariable = "CS2X_CHROME";

    private const string ResultPath = "cs2x-result";

    /// <summary>How long a browser has to ask for the page before it is ended and started again, and how often it is started at most.</summary>
    private static readonly TimeSpan StartLimit = TimeSpan.FromSeconds(30);
    private const int StartAttempts = 3;

    /// <summary>The lines added to the page: they post "exit N" or "failed", a line break, and what the page shows.</summary>
    private const string Reporter =
        "<script>\n" +
        "(function () {\n" +
        "    var sent = false;\n" +
        "    function send(what) {\n" +
        "        if (sent) return;\n" +
        "        sent = true;\n" +
        "        var request = new XMLHttpRequest();\n" +
        "        request.open('POST', '/" + ResultPath + "');\n" +
        "        request.setRequestHeader('Content-Type', 'text/plain');\n" +
        "        request.onloadend = function () { window.close(); };\n" +
        "        request.send(what + '\\n' + document.getElementById('output').textContent);\n" +
        "    }\n" +
        "    var timer = setInterval(function () {\n" +
        "        var exit = /\\(exit code (-?\\d+)\\)$/.exec(document.title);\n" +
        "        var text = document.getElementById('output').textContent;\n" +
        "        if (exit) send('exit ' + exit[1]);\n" +
        "        else if (text.indexOf('The program did not load: ') >= 0 || text.indexOf('The program crashed') >= 0) send('failed');\n" +
        "        else return;\n" +
        "        clearInterval(timer);\n" +
        "    }, 10);\n" +
        "})();\n" +
        "</script>\n";

    private static readonly Dictionary<string, string> ContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        [".html"] = "text/html; charset=utf-8",
        [".js"] = "application/javascript",
        [".wasm"] = "application/wasm",
        [".nmf"] = "application/json",
        [".pexe"] = "application/x-pnacl"
    };

    /// <summary>The executable the variable of the browser names, or null with the reason a test is skipped for.</summary>
    public static string? Find(BrowserKind kind, out string note)
    {
        string variable = kind == BrowserKind.Firefox ? FirefoxVariable : ChromeVariable;
        string? value = Environment.GetEnvironmentVariable(variable);
        if (string.IsNullOrWhiteSpace(value))
        {
            note = $"{variable} is not set. Set it to the executable of {kind} to run the hosted programs in it.";
            return null;
        }
        if (!File.Exists(value))
        {
            note = $"{variable} names '{value}', which does not exist.";
            return null;
        }
        note = "";
        return Path.GetFullPath(value);
    }

    /// <summary>Runs the page in the browser and returns what it reported. <paramref name="work"/> is a folder for the profile and the log; it is made new, and the profile is removed from it at the end. <paramref name="startLimit"/> is how long the browser has to ask for the page before it is started again (30 s; a test of that gives less).</summary>
    public static BrowserRun Run(BrowserKind kind, string browser, string page, string work, TimeSpan limit, TimeSpan? startLimit = null)
    {
        string root = Path.GetDirectoryName(Path.GetFullPath(page))!;
        if (Directory.Exists(work)) Directory.Delete(work, recursive: true);
        Directory.CreateDirectory(work);
        TimeSpan silence = startLimit ?? StartLimit;
        string consoleLog = Path.Combine(work, "console.log");

        var requests = new List<string>();
        using HttpListener listener = Listen(out int port);
        string url = $"http://localhost:{port}/{Uri.EscapeDataString(Path.GetFileName(page))}";

        string? posted = null;
        var profiles = new List<string>();
        var watch = Stopwatch.StartNew();
        Task<HttpListenerContext>? next = null;
        try
        {
            for (int attempt = 1; posted == null && watch.Elapsed < limit; attempt++)
            {
                string profile = Path.Combine(work, attempt == 1 ? "profile" : "profile-" + attempt);
                Directory.CreateDirectory(profile);
                profiles.Add(profile);

                Process process = Process.Start(Start(kind, browser, profile, work, consoleLog, url)) ?? throw new InvalidOperationException($"'{browser}' did not start.");
                try
                {
                    int asked = requests.Count;
                    TimeSpan started = watch.Elapsed;
                    while (posted == null && watch.Elapsed < limit)
                    {
                        next ??= listener.GetContextAsync();
                        if (!next.Wait(100))
                        {
                            // Now and then a Firefox with a new profile shows its home page and never
                            // opens the address it was started with (its session file says so, and
                            // no request reaches the server). That is not what the program did, so a
                            // browser that has asked for nothing by then is ended and started again.
                            // A browser that asked for the page is never started again.
                            if (attempt < StartAttempts && requests.Count == asked && watch.Elapsed - started >= silence)
                            {
                                requests.Add($"(nothing asked for within {silence.TotalSeconds:0} s of start {attempt}: the browser was ended and started again)");
                                File.AppendAllText(Path.Combine(work, "started-again.txt"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " start " + attempt + " asked for nothing\n");
                                break;
                            }
                            continue;
                        }
                        HttpListenerContext context = next.Result;
                        next = null;
                        posted = Answer(context, root, page, kind, requests);
                    }

                    // A Firefox whose page closed its window ends by itself, and writes its console when it does.
                    if (posted != null && kind == BrowserKind.Firefox) process.WaitForExit(10000);
                }
                finally
                {
                    try
                    {
                        if (!process.HasExited) process.Kill(entireProcessTree: true);
                        process.WaitForExit(10000);
                    }
                    catch (InvalidOperationException)
                    {
                        // It has ended in between.
                    }
                    process.Dispose();
                }
            }
        }
        finally
        {
            listener.Stop();
        }

        string console = "";
        try
        {
            if (File.Exists(consoleLog)) console = File.ReadAllText(consoleLog);
        }
        catch (IOException)
        {
            // Still held by a process that is ending; the console is only ever additional.
        }

        // The profile has done its work, and a browser fills it with tens of megabytes; the console stays.
        // Of a browser that reported nothing the profiles stay too: they are what there is to look at.
        if (posted != null)
        {
            foreach (string profile in profiles)
            {
                try
                {
                    Directory.Delete(profile, recursive: true);
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    // A file of it is still held by a process that is ending; the next run of the test makes the folder new.
                }
            }
        }

        if (posted == null)
        {
            return new BrowserRun { Failure = $"the page reported nothing within {limit.TotalSeconds:0} s", Console = console, Requests = requests };
        }

        int lineEnd = posted.IndexOf('\n');
        string head = lineEnd < 0 ? posted : posted.Substring(0, lineEnd);
        string output = lineEnd < 0 ? "" : posted.Substring(lineEnd + 1);
        Match exit = Regex.Match(head, @"^exit (-?\d+)$");
        return exit.Success
            ? new BrowserRun { Ended = true, ExitCode = int.Parse(exit.Groups[1].Value), Output = output, Console = console, Requests = requests }
            : new BrowserRun { Failure = output.Trim(), Output = output, Console = console, Requests = requests };
    }

    /// <summary>How the browser is started: with a profile of its own, without a window, at the address of the page.</summary>
    private static ProcessStartInfo Start(BrowserKind kind, string browser, string profile, string work, string consoleLog, string url)
    {
        var start = new ProcessStartInfo(browser) { UseShellExecute = false, CreateNoWindow = true, WorkingDirectory = work };
        if (kind == BrowserKind.Firefox)
        {
            File.WriteAllText(Path.Combine(profile, "user.js"),
                "user_pref('dom.allow_scripts_to_close_windows', true);\n" +
                "user_pref('browser.shell.checkDefaultBrowser', false);\n" +
                "user_pref('browser.aboutwelcome.enabled', false);\n" +
                "user_pref('datareporting.policy.dataSubmissionEnabled', false);\n" +
                "user_pref('toolkit.telemetry.reportingpolicy.firstRun', false);\n" +
                "user_pref('browser.startup.homepage_override.mstone', 'ignore');\n" +
                // Updates: none is looked for, and the installation is neither probed for write access nor has a setting of it written.
                "user_pref('app.update.disabledForTesting', true);\n" +
                "user_pref('app.update.staging.enabled', false);\n" +
                "user_pref('app.update.service.enabled', false);\n" +
                "user_pref('app.update.checkInstallTime', false);\n" +
                "user_pref('app.update.auto.migrated', true);\n" +
                "user_pref('app.update.interval', 2000000000);\n" +
                "user_pref('app.update.timerFirstInterval', 2000000000);\n" +
                "user_pref('app.update.timerMinimumDelay', 2000000000);\n" +
                // No studies and rollouts of Mozilla: one of them turns app.update.background.allowUpdatesForUnelevatedInstallations
                // on, and Firefox then tests whether it may write to its own folder by creating and deleting "update.test" there.
                "user_pref('app.shield.optoutstudies.enabled', false);\n" +
                "user_pref('datareporting.healthreport.uploadEnabled', false);\n");
            foreach (string argument in new[] { "--headless", "--no-remote", "--wait-for-browser", "--profile", profile, url }) start.ArgumentList.Add(argument);
            start.Environment["XRE_CONSOLE_LOG"] = consoleLog;
        }
        else
        {
            foreach (string argument in new[]
            {
                "--headless=chrome", "--enable-nacl", "--user-data-dir=" + profile, "--no-first-run", "--no-default-browser-check",
                "--disable-component-update", "--disable-background-networking", "--disable-sync", url
            })
            {
                start.ArgumentList.Add(argument);
            }
        }
        return start;
    }

    /// <summary>A listener on a port of localhost that nothing else has.</summary>
    private static HttpListener Listen(out int port)
    {
        for (int attempt = 0; ; attempt++)
        {
            var probe = new TcpListener(IPAddress.Loopback, 0);
            probe.Start();
            port = ((IPEndPoint)probe.LocalEndpoint).Port;
            probe.Stop();

            var listener = new HttpListener();
            listener.Prefixes.Add($"http://localhost:{port}/");
            try
            {
                listener.Start();
                return listener;
            }
            catch (HttpListenerException) when (attempt < 20)
            {
                // Another test took the port between the two; the next one.
                listener.Close();
            }
        }
    }

    /// <summary>Answers one request. Returns what the page posted when this was its result, otherwise null.</summary>
    private static string? Answer(HttpListenerContext context, string root, string page, BrowserKind kind, List<string> requests)
    {
        HttpListenerRequest request = context.Request;
        HttpListenerResponse response = context.Response;
        string name = Uri.UnescapeDataString(request.Url!.AbsolutePath.TrimStart('/'));
        string? posted = null;
        try
        {
            // Shared memory (threads of a WebAssembly program) is for pages isolated from other origins.
            if (kind == BrowserKind.Firefox)
            {
                response.Headers["Cross-Origin-Opener-Policy"] = "same-origin";
                response.Headers["Cross-Origin-Embedder-Policy"] = "require-corp";
                response.Headers["Cross-Origin-Resource-Policy"] = "same-origin";
            }
            response.Headers["Cache-Control"] = "no-store";

            byte[] body;
            if (request.HttpMethod == "POST" && name == ResultPath)
            {
                using var reader = new StreamReader(request.InputStream, Encoding.UTF8);
                posted = reader.ReadToEnd();
                body = Encoding.UTF8.GetBytes("ok");
                response.ContentType = "text/plain";
                requests.Add("POST " + name + " (the result)");
            }
            else
            {
                string file = Path.GetFullPath(Path.Combine(root, name));
                bool inside = file.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
                if (!inside || !File.Exists(file))
                {
                    response.StatusCode = 404;
                    body = Array.Empty<byte>();
                    requests.Add(request.HttpMethod + " " + name + " (404)");
                }
                else
                {
                    body = File.ReadAllBytes(file);
                    if (string.Equals(file, Path.GetFullPath(page), StringComparison.OrdinalIgnoreCase))
                    {
                        string text = Encoding.UTF8.GetString(body);
                        int end = text.LastIndexOf("</body>", StringComparison.Ordinal);
                        if (end < 0) throw new InvalidOperationException($"'{page}' has no </body>.");
                        body = Encoding.UTF8.GetBytes(text.Insert(end, Reporter));
                    }
                    response.ContentType = ContentTypes.TryGetValue(Path.GetExtension(file), out string? type) ? type : "application/octet-stream";
                    requests.Add(request.HttpMethod + " " + name + " (" + body.Length + " bytes)");
                }
            }
            response.ContentLength64 = body.Length;
            response.OutputStream.Write(body, 0, body.Length);
        }
        catch (Exception exception) when (exception is HttpListenerException or IOException)
        {
            // The browser closed the connection (it does when it ends); what it asked for is on the list.
            requests.Add(request.HttpMethod + " " + name + " (" + exception.Message + ")");
        }
        finally
        {
            try
            {
                response.Close();
            }
            catch (Exception exception) when (exception is HttpListenerException or IOException or ObjectDisposedException)
            {
            }
        }
        return posted;
    }
}

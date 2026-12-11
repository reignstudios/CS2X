using System.ComponentModel;
using System.Diagnostics;
using System.Text;

namespace CS2X.Core.Tools;

public sealed class ProcessResult
{
    public ProcessResult(int exitCode, string standardOutput, string standardError, bool timedOut, string commandLine)
    {
        ExitCode = exitCode;
        StandardOutput = standardOutput;
        StandardError = standardError;
        TimedOut = timedOut;
        CommandLine = commandLine;
    }

    public int ExitCode { get; }
    public string StandardOutput { get; }
    public string StandardError { get; }
    public bool TimedOut { get; }
    public string CommandLine { get; }
    public bool Success => ExitCode == 0 && !TimedOut;

    /// <summary>Standard output followed by standard error.</summary>
    public string Output => StandardError.Length == 0 ? StandardOutput : StandardOutput + StandardError;
}

/// <summary>
/// Runs a tool (a C compiler, node.js, a built program) and captures what it prints. The tool
/// inherits the environment, changed by <c>environment</c>: a variable with a value is set, one
/// with an empty value is removed. Nothing here belongs to one target: every emitter, the
/// command line and the tests use it.
/// </summary>
public static class ProcessRunner
{
    public static ProcessResult Run(
        string fileName,
        IEnumerable<string> arguments,
        string? workingDirectory = null,
        IReadOnlyDictionary<string, string>? environment = null,
        TimeSpan? timeout = null)
    {
        var info = new ProcessStartInfo(fileName)
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            RedirectStandardInput = true,
            CreateNoWindow = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };
        if (workingDirectory != null) info.WorkingDirectory = workingDirectory;
        foreach (string argument in arguments) info.ArgumentList.Add(argument);
        if (environment != null)
        {
            // An empty value takes the variable out of what the tool inherits.
            foreach (KeyValuePair<string, string> variable in environment)
            {
                if (variable.Value.Length == 0) info.Environment.Remove(variable.Key);
                else info.Environment[variable.Key] = variable.Value;
            }
        }

        string commandLine = Quote(fileName) + string.Concat(info.ArgumentList.Select(argument => " " + Quote(argument)));
        var output = new StringBuilder();
        var error = new StringBuilder();

        using var process = new Process { StartInfo = info };
        process.OutputDataReceived += (_, e) =>
        {
            if (e.Data != null) lock (output) output.Append(e.Data).Append('\n');
        };
        process.ErrorDataReceived += (_, e) =>
        {
            if (e.Data != null) lock (error) error.Append(e.Data).Append('\n');
        };

        try
        {
            process.Start();
        }
        catch (Win32Exception exception)
        {
            return new ProcessResult(-1, "", $"Could not start '{fileName}': {exception.Message}\n", false, commandLine);
        }

        process.StandardInput.Close();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        bool exited = process.WaitForExit((int)(timeout ?? TimeSpan.FromMinutes(5)).TotalMilliseconds);
        if (!exited)
        {
            try
            {
                process.Kill(entireProcessTree: true);
            }
            catch (InvalidOperationException)
            {
                // already gone
            }
            process.WaitForExit();
            return new ProcessResult(-1, output.ToString(), error.ToString(), true, commandLine);
        }

        process.WaitForExit(); // lets the asynchronous readers finish
        return new ProcessResult(process.ExitCode, output.ToString(), error.ToString(), false, commandLine);
    }

    private static string Quote(string text) => text.Length > 0 && text.IndexOfAny(new[] { ' ', '\t', '"' }) < 0 ? text : "\"" + text.Replace("\"", "\\\"") + "\"";
}

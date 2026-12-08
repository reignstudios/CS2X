using CS2X.IntermediateSyntax;
using Microsoft.CodeAnalysis;

namespace CS2X.Core;

public enum CompilerDiagnosticSeverity
{
    Warning,
    Error
}

/// <summary>A diagnostic from any stage of the CS2X pipeline, in one common shape.</summary>
public sealed record CompilerDiagnostic(
    string Id,
    CompilerDiagnosticSeverity Severity,
    string Message,
    string? File = null,
    int Line = 0,
    int Column = 0)
{
    public bool IsError => Severity == CompilerDiagnosticSeverity.Error;

    public static CompilerDiagnostic Error(string id, string message) => new(id, CompilerDiagnosticSeverity.Error, message);

    public static CompilerDiagnostic FromRoslyn(Diagnostic diagnostic)
    {
        var severity = diagnostic.Severity == DiagnosticSeverity.Error ? CompilerDiagnosticSeverity.Error : CompilerDiagnosticSeverity.Warning;
        if (diagnostic.Location.IsInSource)
        {
            FileLinePositionSpan span = diagnostic.Location.GetLineSpan();
            return new CompilerDiagnostic(diagnostic.Id, severity, diagnostic.GetMessage(), span.Path,
                span.StartLinePosition.Line + 1, span.StartLinePosition.Character + 1);
        }
        return new CompilerDiagnostic(diagnostic.Id, severity, diagnostic.GetMessage());
    }

    public static CompilerDiagnostic FromIR(IRDiagnostic diagnostic)
    {
        var severity = diagnostic.Severity == IRDiagnosticSeverity.Error ? CompilerDiagnosticSeverity.Error : CompilerDiagnosticSeverity.Warning;
        return diagnostic.Location is { } location
            ? new CompilerDiagnostic(diagnostic.Id, severity, diagnostic.Message, location.File, location.Line, location.Column)
            : new CompilerDiagnostic(diagnostic.Id, severity, diagnostic.Message);
    }

    public override string ToString()
    {
        string severity = IsError ? "error" : "warning";
        return File != null ? $"{File}({Line},{Column}): {severity} {Id}: {Message}" : $"CS2X: {severity} {Id}: {Message}";
    }
}

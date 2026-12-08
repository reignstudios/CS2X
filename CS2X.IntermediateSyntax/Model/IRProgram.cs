namespace CS2X.IntermediateSyntax;

/// <summary>
/// A whole program in CS2X IntermediateSyntax form.
///
/// The program is closed and monomorphic: it contains only the types and methods reachable from the
/// entry point, every generic type/method has already been specialized, and every interface (Type Class)
/// use has been resolved to a concrete type. Emitters lower this tree to their target language and never
/// see Roslyn syntax or symbols.
/// </summary>
public sealed class IRProgram
{
    /// <summary>All reachable types, in discovery order.</summary>
    public List<IRType> Types { get; } = new();

    /// <summary>The program entry point (<c>static Main</c>).</summary>
    public IRMethod? EntryPoint { get; set; }

    public IRType? ObjectType { get; set; }
    public IRType? StringType { get; set; }
    public IRType? ArrayType { get; set; }
    public IRType? ValueTypeType { get; set; }
    public IRType? ExceptionType { get; set; }

    /// <summary>
    /// Static methods of CoreLib's <c>CS2X.RuntimeHooks</c> class, by name. Emitters call these for
    /// behavior the runtime needs from managed code, such as throwing an IndexOutOfRangeException.
    /// The class decides with conditional compilation which methods a build has, so a hook can be
    /// missing; the loader takes what is there and knows nothing about build options.
    /// </summary>
    public Dictionary<string, IRMethod> RuntimeHooks { get; } = new();

    /// <summary>All methods of all types, in discovery order.</summary>
    public IEnumerable<IRMethod> AllMethods => Types.SelectMany(t => t.Methods);
}

/// <summary>A source position carried by IR nodes for diagnostics and debug comments.</summary>
public readonly record struct IRSourceLocation(string File, int Line, int Column)
{
    public override string ToString() => $"{File}({Line},{Column})";
}

public enum IRDiagnosticSeverity
{
    Warning,
    Error
}

/// <summary>A diagnostic produced while loading C# into IntermediateSyntax.</summary>
public sealed record IRDiagnostic(string Id, IRDiagnosticSeverity Severity, string Message, IRSourceLocation? Location)
{
    public override string ToString()
    {
        string severity = Severity == IRDiagnosticSeverity.Error ? "error" : "warning";
        return Location is { } location ? $"{location}: {severity} {Id}: {Message}" : $"{severity} {Id}: {Message}";
    }
}

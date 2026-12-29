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

    /// <summary>The program entry point (<c>static Main</c>). Null for a program that has <see cref="Roots"/> in its place.</summary>
    public IRMethod? EntryPoint { get; set; }

    /// <summary>
    /// What a program without an entry point starts from (<see cref="IRRoots"/>): the classes
    /// that derive from a class the target names, each with the methods that carry an attribute
    /// the target names. Empty for every program with <see cref="EntryPoint"/>.
    /// </summary>
    public List<IRRoot> Roots { get; } = new();

    /// <summary>
    /// The methods the program of a host calls, in a program that is loaded as a library
    /// (<see cref="IRExport"/>): the projects in the order they are built, and in a project the
    /// order of its source. Empty in a program that is loaded as an executable, where a method
    /// with the attribute is a method nothing calls.
    /// </summary>
    public List<IRExport> Exports { get; } = new();

    /// <summary>
    /// The types that have a static constructor (<see cref="IRType.StaticConstructor"/>), in the
    /// order the program runs them when it starts, before <see cref="EntryPoint"/>. An emitter
    /// calls them in this order and nowhere else: no code asks whether a static constructor has
    /// run. <see cref="IRStartup"/> has the rules of the order, which is the same for every target.
    /// </summary>
    public List<IRType> StaticConstructorOrder { get; } = new();

    public IRType? ObjectType { get; set; }
    public IRType? StringType { get; set; }
    public IRType? ArrayType { get; set; }
    public IRType? ExceptionType { get; set; }

    /// <summary>
    /// Static methods of CoreLib's <c>CS2X.RuntimeHooks</c> class, by name. Emitters call these for
    /// behavior the runtime needs from managed code, such as throwing an IndexOutOfRangeException.
    /// The class decides with conditional compilation which methods a build has, so a hook can be
    /// missing; the loader takes what is there and knows nothing about build options.
    /// </summary>
    public Dictionary<string, IRMethod> RuntimeHooks { get; } = new();

    // Threads. Whether a program can ever have a second thread is a fact of the program, not an
    // option: it can only get one by calling System.Threading.Thread.Start, and the program is
    // closed, so the loader knows whether that call is reachable. Emitters use it to keep
    // everything threads cost (yield checks, guarded static constructors, per-thread statics,
    // real locks) out of a program that cannot start one.

    /// <summary>True when System.Threading.Thread.Start is reachable, so the program may run more than one thread.</summary>
    public bool CanStartThreads { get; set; }

    /// <summary>
    /// The core library method a new thread begins in, <c>System.Threading.Thread.Run(Thread)</c>:
    /// it calls the delegate the thread was created with. It is only loaded when
    /// <see cref="CanStartThreads"/> is true, and the target's runtime calls it on the new thread.
    /// </summary>
    public IRMethod? ThreadEntry { get; set; }

    /// <summary>
    /// True when the program reaches a part of System.Threading that the target implements
    /// natively: an extern method, or a type whose layout the native runtime owns (Thread, Lock).
    /// A target adds its thread runtime to the output only then.
    /// </summary>
    public bool UsesThreadingRuntime { get; set; }

    /// <summary>
    /// True when the program reaches something that depends on which thread holds a lock:
    /// Monitor.Wait, Pulse, PulseAll or IsEntered, or Lock.IsHeldByCurrentThread. A "lock"
    /// statement must then really take its lock, even in a program that cannot start a thread
    /// (<see cref="IRLock"/>).
    /// </summary>
    public bool ObservesLocks { get; set; }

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

using Microsoft.CodeAnalysis;

namespace CS2X.Analyzer.C;

/// <summary>
/// The diagnostics of the C target analyzer (CS2X1xxx). Every rule is an error: code that uses an
/// unsupported feature is rejected before any C is generated.
/// </summary>
public static class Rules
{
    public const string Category = "CS2X.C";

    private static DiagnosticDescriptor Rule(string id, string title, string message)
    {
        // NotConfigurable: the rules describe what the target can compile, so they cannot be
        // turned off with #pragma, .editorconfig or a ruleset.
        return new DiagnosticDescriptor(id, title, message, Category, DiagnosticSeverity.Error, isEnabledByDefault: true,
            customTags: new[] { WellKnownDiagnosticTags.NotConfigurable });
    }

    private static DiagnosticDescriptor Unsupported(string id, string feature)
    {
        return Rule(id, feature + " are not supported", feature + " are not supported by the CS2X C target");
    }

    public static readonly DiagnosticDescriptor Async = Unsupported("CS2X1001", "async and await");
    public static readonly DiagnosticDescriptor Linq = Unsupported("CS2X1002", "LINQ query expressions");
    public static readonly DiagnosticDescriptor Lambda = Rule("CS2X1003", "Lambdas are not supported",
        "Lambdas and anonymous methods are not supported by the CS2X C target; use a local function or a method");
    public static readonly DiagnosticDescriptor PatternMatching = Rule("CS2X1004", "Pattern matching is not supported",
        "Pattern matching is not supported by the CS2X C target; use ==, 'is <type>' or a cast");
    public static readonly DiagnosticDescriptor Record = Unsupported("CS2X1005", "Records, 'with' expressions and init accessors");
    public static readonly DiagnosticDescriptor Iterator = Unsupported("CS2X1006", "Iterators (yield)");
    public static readonly DiagnosticDescriptor Dynamic = Unsupported("CS2X1007", "'dynamic' values");
    // Tuples are supported. What is left of this rule is deconstruction of a value that is not a tuple,
    // which C# does by calling a Deconstruct method.
    public static readonly DiagnosticDescriptor Deconstruct = Rule("CS2X1008", "Only tuples can be deconstructed",
        "Deconstruction of a value of type '{0}' is not supported by the CS2X C target: only tuples can be deconstructed, a Deconstruct method is not called");
    public static readonly DiagnosticDescriptor NullableValueType = Unsupported("CS2X1009", "Nullable value types");
    public static readonly DiagnosticDescriptor NullConditional = Rule("CS2X1010", "Null-conditional operators are not supported",
        "The operators ?. ?[] and ??= are not supported by the CS2X C target; test for null explicitly");
    public static readonly DiagnosticDescriptor Unsafe = Rule("CS2X1011", "Unsafe code is not supported",
        "Unsafe code (pointers, stackalloc, fixed, sizeof) is not supported by the CS2X C target yet");
    public static readonly DiagnosticDescriptor Event = Rule("CS2X1012", "Events are not supported",
        "Events are not supported by the CS2X C target; use a delegate field or property");
    // CS2X1013 is retired and must not be given to another rule. It rejected 'using' and 'lock'
    // until the C target got using statements and declarations, and then lock statements with threads.
    public static readonly DiagnosticDescriptor ExceptionFilter = Unsupported("CS2X1014", "Exception filters ('when')");
    public static readonly DiagnosticDescriptor Checked = Rule("CS2X1015", "'checked' is not supported",
        "'checked' is not supported by the CS2X C target; integer arithmetic always wraps");
    public static readonly DiagnosticDescriptor MultiDimensionalArray = Rule("CS2X1016", "Multi-dimensional arrays are not supported",
        "Multi-dimensional arrays are not supported by the CS2X C target; use an array of arrays or compute the index");
    public static readonly DiagnosticDescriptor RefLocal = Unsupported("CS2X1017", "ref locals, ref returns and ref structs");
    public static readonly DiagnosticDescriptor AnonymousType = Unsupported("CS2X1018", "Anonymous types");
    public static readonly DiagnosticDescriptor IndexRange = Unsupported("CS2X1019", "Index (^) and range (..) expressions");
    public static readonly DiagnosticDescriptor ThrowExpression = Rule("CS2X1020", "Throw expressions are not supported",
        "'throw' as an expression is not supported by the CS2X C target; use a throw statement");
    public static readonly DiagnosticDescriptor TypeOf = Rule("CS2X1021", "'typeof' is not supported",
        "'typeof' is not supported by the CS2X C target; there is no reflection");
    public static readonly DiagnosticDescriptor Finalizer = Unsupported("CS2X1022", "Finalizers");
    public static readonly DiagnosticDescriptor TopLevelStatement = Rule("CS2X1023", "Top-level statements are not supported",
        "Top-level statements are not supported by the CS2X C target; declare a static Main method");
    public static readonly DiagnosticDescriptor InterpolationFormat = Rule("CS2X1024", "Format specifiers are not supported",
        "Alignment and format specifiers in interpolated strings are not supported by the CS2X C target");
    public static readonly DiagnosticDescriptor CollectionExpression = Rule("CS2X1025", "Collection expressions are not supported",
        "Collection expressions are not supported by the CS2X C target; use 'new T[] { ... }'");
    public static readonly DiagnosticDescriptor InterfaceMember = Rule("CS2X1026", "Interfaces can only declare instance methods and properties",
        "Interface member '{0}' is not supported by the CS2X C target: interfaces are type classes and can only declare instance methods and properties without a body");
    public static readonly DiagnosticDescriptor PrimaryConstructor = Unsupported("CS2X1027", "Primary constructors");

    public static readonly DiagnosticDescriptor InterfaceAsType = Rule("CS2X1030", "An interface cannot be used as the type of a value",
        "Interface '{0}' is a type class: it can only be used as a parameter type or a generic constraint, not as the type of a {1}");
    public static readonly DiagnosticDescriptor InterfaceCast = Rule("CS2X1031", "Values cannot be converted to an interface",
        "A value cannot be cast to or tested for interface '{0}': interfaces are type classes that are resolved at compile time");
    public static readonly DiagnosticDescriptor InterfaceParameter = Rule("CS2X1032", "This member cannot take an interface",
        "Interface '{0}' cannot be the type of a parameter of {1}: only non-virtual methods are compiled once per argument type");
}

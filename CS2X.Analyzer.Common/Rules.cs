using Microsoft.CodeAnalysis;

#if CS2X_ANALYZER_JS
namespace CS2X.Analyzer.JS;
#elif CS2X_ANALYZER_JAVA
namespace CS2X.Analyzer.Java;
#elif CS2X_ANALYZER_PYTHON
namespace CS2X.Analyzer.Python;
#elif CS2X_ANALYZER_BRIGHTSCRIPT
namespace CS2X.Analyzer.BrightScript;
#elif CS2X_ANALYZER_HLSL
namespace CS2X.Analyzer.HLSL;
#elif CS2X_ANALYZER_GLSL
namespace CS2X.Analyzer.GLSL;
#elif CS2X_ANALYZER_METAL
namespace CS2X.Analyzer.Metal;
#elif CS2X_ANALYZER_C_MICRO
namespace CS2X.Analyzer.C.Micro;
#else
namespace CS2X.Analyzer.C;
#endif

/// <summary>
/// The diagnostics of a target's analyzer (CS2X1xxx). Every rule is an error: code that uses an
/// unsupported feature is rejected before anything is generated.
///
/// The rules are those of the CS2X subset, so the targets share them. The files of this folder
/// (CS2X.Analyzer.Common) belong to no project of their own: the analyzer project of every
/// target compiles them as linked files, so each analyzer is one assembly with nothing to load
/// beside it. A project defines its own symbol (CS2X_ANALYZER_JS), which only picks the
/// namespace here, and has the other half of this class (Rules.C.cs, Rules.JS.cs) with what
/// belongs to its target alone: the name the messages give the target, the category, and the
/// rules no other target has.
/// </summary>
public static partial class Rules
{
    private static DiagnosticDescriptor Rule(string id, string title, string message)
    {
        // NotConfigurable: the rules describe what the target can compile, so they cannot be
        // turned off with #pragma, .editorconfig or a ruleset.
        return new DiagnosticDescriptor(id, title, message, Category, DiagnosticSeverity.Error, isEnabledByDefault: true,
            customTags: new[] { WellKnownDiagnosticTags.NotConfigurable });
    }

    private static DiagnosticDescriptor Unsupported(string id, string feature)
    {
        return Rule(id, feature + " are not supported", feature + " are not supported by the CS2X " + Target + " target");
    }

    public static readonly DiagnosticDescriptor Async = Unsupported("CS2X1001", "async and await");
    public static readonly DiagnosticDescriptor Linq = Unsupported("CS2X1002", "LINQ query expressions");
    public static readonly DiagnosticDescriptor Lambda = Rule("CS2X1003", "Lambdas are not supported",
        "Lambdas and anonymous methods are not supported by the CS2X " + Target + " target; use a local function or a method");
    public static readonly DiagnosticDescriptor PatternMatching = Rule("CS2X1004", "Pattern matching is not supported",
        "Pattern matching is not supported by the CS2X " + Target + " target; use ==, 'is <type>' or a cast");
    public static readonly DiagnosticDescriptor Record = Unsupported("CS2X1005", "Records, 'with' expressions and init accessors");
    public static readonly DiagnosticDescriptor Iterator = Unsupported("CS2X1006", "Iterators (yield)");
    public static readonly DiagnosticDescriptor Dynamic = Unsupported("CS2X1007", "'dynamic' values");
    // Tuples are supported. What is left of this rule is deconstruction of a value that is not a tuple,
    // which C# does by calling a Deconstruct method.
    public static readonly DiagnosticDescriptor Deconstruct = Rule("CS2X1008", "Only tuples can be deconstructed",
        "Deconstruction of a value of type '{0}' is not supported by the CS2X " + Target + " target: only tuples can be deconstructed, a Deconstruct method is not called");
    // Nullable value types ("int?") are supported. This rule, which rejected them, now rejects
    // what is left: nullable reference types, in every way a program can ask for them. {0} is
    // what was found ("'string?'", "'#nullable enable'", "The '!' operator").
    public static readonly DiagnosticDescriptor NullableReference = Rule("CS2X1009", "Nullable reference types are not supported",
        "{0} is not supported by the CS2X " + Target + " target: there are no nullable reference types, every reference can be null and only a value type takes '?'");
    // CS2X1010 is retired and must not be given to another rule. It rejected the value of a "?."
    // or "?[]" that ends in a member of a value type until nullable value types joined the subset.
    // UnsafeOutlook is " yet" for a target that may get unsafe code later and nothing for one that never will.
    public static readonly DiagnosticDescriptor Unsafe = Rule("CS2X1011", "Unsafe code is not supported",
        "Unsafe code (pointers, stackalloc, fixed, sizeof of a type that is not a primitive) is not supported by the CS2X " + Target + " target" + UnsafeOutlook);
    public static readonly DiagnosticDescriptor Event = Rule("CS2X1012", "Events are not supported",
        "Events are not supported by the CS2X " + Target + " target; use a delegate field or property");
    // CS2X1013 is retired and must not be given to another rule. It rejected 'using' and 'lock'
    // until the C target got using statements and declarations, and then lock statements with threads.
    public static readonly DiagnosticDescriptor ExceptionFilter = Unsupported("CS2X1014", "Exception filters ('when')");
    public static readonly DiagnosticDescriptor Checked = Rule("CS2X1015", "'checked' is not supported",
        "'checked' is not supported by the CS2X " + Target + " target; no target checks its numbers, and a number that leaves its range does what the number of the target does");
    public static readonly DiagnosticDescriptor MultiDimensionalArray = Rule("CS2X1016", "Multi-dimensional arrays are not supported",
        "Multi-dimensional arrays are not supported by the CS2X " + Target + " target; use an array of arrays or compute the index");
    // Ref locals (ref var p = ref items[i];) are supported; what else C# builds on references is not.
    public static readonly DiagnosticDescriptor RefReturn = Unsupported("CS2X1017", "ref returns, ref reassignments, ref foreach variables and ref structs");
    public static readonly DiagnosticDescriptor AnonymousType = Unsupported("CS2X1018", "Anonymous types");
    public static readonly DiagnosticDescriptor IndexRange = Unsupported("CS2X1019", "Index (^) and range (..) expressions");
    // CS2X1020 is retired and must not be given to another rule. It rejected 'throw' as an
    // expression ("a ?? throw e") until the loader made it the call of a method that throws.
    public static readonly DiagnosticDescriptor TypeOf = Rule("CS2X1021", "'typeof' is not supported",
        "'typeof' is not supported by the CS2X " + Target + " target; there is no reflection");
    public static readonly DiagnosticDescriptor Finalizer = Unsupported("CS2X1022", "Finalizers");
    public static readonly DiagnosticDescriptor TopLevelStatement = Rule("CS2X1023", "Top-level statements are not supported",
        "Top-level statements are not supported by the CS2X " + Target + " target; declare a static Main method");
    public static readonly DiagnosticDescriptor InterpolationFormat = Rule("CS2X1024", "Format specifiers are not supported",
        "Alignment and format specifiers in interpolated strings are not supported by the CS2X " + Target + " target");
    public static readonly DiagnosticDescriptor CollectionExpression = Rule("CS2X1025", "Collection expressions are not supported",
        "Collection expressions are not supported by the CS2X " + Target + " target; use 'new T[] { ... }'");
    public static readonly DiagnosticDescriptor InterfaceMember = Rule("CS2X1026", "Interfaces can only declare instance methods, properties and indexers",
        "Interface member '{0}' is not supported by the CS2X " + Target + " target: interfaces are type classes and can only declare instance methods, properties and indexers without a body");
    public static readonly DiagnosticDescriptor PrimaryConstructor = Unsupported("CS2X1027", "Primary constructors");
    // A property whose accessors have no body is a field, and one whose accessors have bodies is
    // methods (SPEC.md, "Properties and indexers"). C# 14 has a third kind, which has both a body
    // and a hidden field: one that uses the 'field' keyword, or where only one of two accessors
    // has a body. {0} is the property, {1} which of the two it is.
    public static readonly DiagnosticDescriptor HiddenField = Rule("CS2X1028", "The accessors of a property all have bodies or none has",
        "Property '{0}' {1}: C# gives such a property a hidden field, which CS2X does not have. The accessors of a property all have bodies and are methods, or none has and the property is a field; keep the value in a field the type declares");
    // {0} is the property, {1} the modifier ("virtual", "override").
    public static readonly DiagnosticDescriptor FieldProperty = Rule("CS2X1029", "A property without accessor bodies is a field",
        "Property '{0}' cannot be '{1}': its accessors have no body, so it is a field in CS2X, and a field cannot be overridden; give the accessors bodies, or write a virtual method");

    public static readonly DiagnosticDescriptor InterfaceAsType = Rule("CS2X1030", "An interface cannot be used as the type of a value",
        "Interface '{0}' is a type class: it can only be used as a parameter type or a generic constraint, not as the type of a {1}");
    public static readonly DiagnosticDescriptor InterfaceCast = Rule("CS2X1031", "Values cannot be converted to an interface",
        "A value cannot be cast to or tested for interface '{0}': interfaces are type classes that are resolved at compile time");
    public static readonly DiagnosticDescriptor InterfaceParameter = Rule("CS2X1032", "This member cannot take an interface",
        "Interface '{0}' cannot be the type of a parameter of {1}: only non-virtual methods are compiled once per argument type");

    // A value type is not an object: there is no boxing, in either direction, and Equals(object)
    // is a method of classes only. {0} and {1} are the two types.
    public static readonly DiagnosticDescriptor Boxing = Rule("CS2X1033", "A value type cannot be converted to an object",
        "A value of type '{0}' cannot be converted to '{1}': CS2X has no boxing, and a value type is not an object");
    public static readonly DiagnosticDescriptor Unboxing = Rule("CS2X1034", "An object is never a value type",
        "A value of type '{0}' cannot be converted to or tested for the value type '{1}': CS2X has no boxing, so an object never holds a value type");
    public static readonly DiagnosticDescriptor ValueEquals = Rule("CS2X1035", "A value type has no Equals(object)",
        "'{0}.Equals(object)' cannot be called: a value type is not an object in CS2X and has no Equals(object); compare with '==', with a method 'bool Equals({0} other)' of the type, or with EqualityComparer<T>.Default in generic code");
    // {0} is the value type, {1} the member of System.Object, {2} what to do instead.
    public static readonly DiagnosticDescriptor ValueMember = Rule("CS2X1036", "A value type has only the methods it declares",
        "'{0}' has no method '{1}': a value type is not an object in CS2X and does not inherit the members of 'object'; {2}");
    // {0} is the type.
    public static readonly DiagnosticDescriptor NonGenericCollection = Rule("CS2X1037", "Non-generic collections are not supported",
        "'{0}' is a non-generic collection type: a collection of objects cannot hold a value type, and CS2X has the generic collections of System.Collections.Generic only");
    // {0} is the property, {1} what is wrong with it.
    public static readonly DiagnosticDescriptor NativeFieldName = Rule("CS2X1038", "[NativeFieldName] is for a property written '{ get; }'",
        "'{0}' cannot have [NativeFieldName]: {1}; a property with it is another field under its own name, has no storage and no accessor, and is written '{{ get; }}' in a class or struct");

    // {0} is the struct, {1} the collection type, {2} what the struct is in it (key or item), {3} the method that is missing.
    public static readonly DiagnosticDescriptor KeyEquality = Rule("CS2X1039", "A struct that is a key declares its equality",
        "'{0}' cannot be the {2} of '{1}': the struct has no method '{3}'. A value type has no Equals(object) and inherits no GetHashCode() in CS2X; declare 'bool Equals({0} other)' and 'int GetHashCode()' in the struct");

    // CS2X1040 and up are for rules that one target alone has; they are in that target's half of this class.
    // CS2X1067 and CS2X1068 are the exception: the rules of exported methods, which every target with libraries has.

    // {0} is the name EntryPoint gives, {1} the method, {2} what is wrong with the name.
    public static readonly DiagnosticDescriptor ExportName = Rule("CS2X1067", "An exported method needs a name a host can call it by",
        "'{0}' cannot be the name '{1}' is exported under (EntryPoint): {2}");
    // {0} is the local function.
    public static readonly DiagnosticDescriptor ExportLocalFunction = Rule("CS2X1068", "A local function is not exported",
        "The local function '{0}' cannot be exported (EntryPoint): a method the program of a host calls is a static method of a class or a struct");
}

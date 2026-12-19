using Microsoft.CodeAnalysis;

namespace CS2X.Analyzer.C.Micro;

/// <summary>
/// What the rules of the Micro runtime of the C target have of their own. The rules of the subset
/// are shared: CS2X.Analyzer.Common/Rules.cs. The rules here are those of a program without a
/// garbage collector (SPEC.md, "The Micro runtime").
/// </summary>
public static partial class Rules
{
    public const string Category = "CS2X.C.Micro";

    /// <summary>The target as the messages name it: "the CS2X C target".</summary>
    private const string Target = "C";

    /// <summary>Unsafe code is deferred for C, not excluded.</summary>
    private const string UnsafeOutlook = " yet";

    // {0} is what makes the object, as the program wrote it.
    public static readonly DiagnosticDescriptor UnownedObject = Rule("CS2X1059", "A new object must be stored where the program can free it",
        "'{0}' makes a new object that nothing could free: the Micro runtime has no garbage collector. Store it in a variable, a field or an array element of its own first, and free it with GC.Free when it is no longer used");

    // {0} is the method.
    public static readonly DiagnosticDescriptor UnmarkedReturn = Rule("CS2X1060", "A method that returns a new object says so",
        "'{0}' returns a new object, which its caller must free, and is not marked [CS2X.ReturnsNew]: mark the method, so that every call of it is checked like 'new'");

    // {0} is the type of the operand.
    public static readonly DiagnosticDescriptor HiddenText = Rule("CS2X1061", "Only strings are joined to a string",
        "A value of type '{0}' cannot be joined to a string here: its text would be a new string that nothing could free. The Micro runtime has no garbage collector; make the text with ToString(), store it, join it and free it");

    public static readonly DiagnosticDescriptor InterpolatedText = Rule("CS2X1062", "Interpolated strings are not supported by the Micro runtime",
        "An interpolated string makes strings that nothing could free: the Micro runtime has no garbage collector. Join strings with '+', each part a string of its own");

    // {0} is the method.
    public static readonly DiagnosticDescriptor HiddenArray = Rule("CS2X1063", "The arguments of a 'params' parameter are passed as an array",
        "The call of '{0}' would make a hidden array for its 'params' parameter, which nothing could free: the Micro runtime has no garbage collector. Make the array, pass it and free it");

    // {0} is the local function, {1} what it uses of the method around it.
    public static readonly DiagnosticDescriptor Capture = Rule("CS2X1064", "A local function cannot use the variables of its method",
        "The local function '{0}' uses '{1}' of the method around it, which would keep the variables in a hidden object that nothing could free: the Micro runtime has no garbage collector. Pass what it needs as parameters and make it 'static'");

    public static readonly DiagnosticDescriptor CatchWithoutVariable = Rule("CS2X1065", "A catch clause names its exception",
        "A catch clause without a variable could not free the exception it catches: the Micro runtime has no garbage collector. Write 'catch (Exception e)' and free it with GC.Free(e)");

    // {0} is the type of the enumerator.
    public static readonly DiagnosticDescriptor EnumeratorObject = Rule("CS2X1066", "foreach needs an enumerator that is a struct",
        "foreach here would make an enumerator object of type '{0}' that nothing could free: the Micro runtime has no garbage collector. Use an index loop, or a collection whose GetEnumerator() returns a struct");
}

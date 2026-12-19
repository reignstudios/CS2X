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
    public static readonly DiagnosticDescriptor UnownedObject = Rule("CS2X1059", "A new object here could not be freed",
        "'{0}' makes a new object here that neither the program nor the compiler could free: the Micro runtime has no garbage collector. Store it in a variable of its own first, and free it with GC.Free when it is no longer used");

    // {0} is the method.
    public static readonly DiagnosticDescriptor UnmarkedReturn = Rule("CS2X1060", "A method that returns a new object says so",
        "'{0}' returns a new object, which its caller must free, and is not marked [CS2X.ReturnsNew]: mark the method, so that every call of it is treated like 'new'");

    // {0} is the string that is added to.
    public static readonly DiagnosticDescriptor JoinedInPlace = Rule("CS2X1061", "A string is not joined in place",
        "'+=' would leave the text '{0}' had with no name, and nothing could free it: the Micro runtime has no garbage collector. Join into a new variable, free the old text if it was made by the program, and assign");

    // {0} is the local function, {1} what it uses of the method around it.
    public static readonly DiagnosticDescriptor Capture = Rule("CS2X1064", "A local function cannot use the variables of its method",
        "The local function '{0}' uses '{1}' of the method around it, which would keep the variables in a hidden object that nothing could free: the Micro runtime has no garbage collector. Pass what it needs as parameters and make it 'static'");

    public static readonly DiagnosticDescriptor Catch = Rule("CS2X1065", "The Micro runtime has no catch",
        "A catch clause is not supported by the Micro runtime: nothing that is thrown is caught, and a throw ends the program. Test for the error before it happens and return a result; 'try' with 'finally', and 'using', are supported");

    // {0} is the type of the enumerator.
    public static readonly DiagnosticDescriptor EnumeratorObject = Rule("CS2X1066", "foreach needs an enumerator that is a struct",
        "foreach here would make an enumerator object of type '{0}' that nothing could free: the Micro runtime has no garbage collector. Use an index loop, or a collection whose GetEnumerator() returns a struct");
}

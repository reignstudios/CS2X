using Microsoft.CodeAnalysis;

namespace CS2X.Analyzer.BrightScript;

/// <summary>What the rules of the BrightScript target have of their own. The rules themselves are shared: CS2X.Analyzer.Common/Rules.cs.</summary>
public static partial class Rules
{
    public const string Category = "CS2X.BrightScript";

    /// <summary>The target as the messages name it: "the CS2X BrightScript target".</summary>
    private const string Target = "BrightScript";

    /// <summary>Unsafe code is excluded for good: a BrightScript program has no memory to point into.</summary>
    private const string UnsafeOutlook = "";

    public static readonly DiagnosticDescriptor NativeCode = Rule("CS2X1040", "An extern member needs [CS2X.Native]",
        "'{0}' is extern and has no [CS2X.Native(\"...\")] attribute, so the CS2X BrightScript target has nothing to write for it: name what it is in BrightScript with the attribute, or give it a body");

    // {0} is the constructor, {1} its type.
    public static readonly DiagnosticDescriptor NativeConstructor = Rule("CS2X1041", "An extern constructor needs a native type",
        "'{0}' is an extern constructor of '{1}', a type that CS2X writes itself, so there is nothing of BrightScript it can make: give the type a [CS2X.Native(\"...\")] attribute that names what it is in BrightScript, or give the constructor a body");
}

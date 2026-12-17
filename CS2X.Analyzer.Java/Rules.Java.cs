using Microsoft.CodeAnalysis;

namespace CS2X.Analyzer.Java;

/// <summary>What the rules of the Java target have of their own. The rules themselves are shared: CS2X.Analyzer.Common/Rules.cs.</summary>
public static partial class Rules
{
    public const string Category = "CS2X.Java";

    /// <summary>The target as the messages name it: "the CS2X Java target".</summary>
    private const string Target = "Java";

    /// <summary>Unsafe code is excluded for good: a Java program has no memory to point into.</summary>
    private const string UnsafeOutlook = "";

    public static readonly DiagnosticDescriptor NativeCode = Rule("CS2X1040", "An extern member needs [CS2X.Native]",
        "'{0}' is extern and has no [CS2X.Native(\"...\")] attribute, so the CS2X Java target has nothing to write for it: name what it is in Java with the attribute, or give it a body");
}
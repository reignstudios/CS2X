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

    public static readonly DiagnosticDescriptor NativeCode = Rule("CS2X1040", "Native code is only in the core library",
        "'{0}' is extern: the CS2X BrightScript target has native code in its core library only, a project cannot add its own yet");
}

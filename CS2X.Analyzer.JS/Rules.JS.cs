using Microsoft.CodeAnalysis;

namespace CS2X.Analyzer.JS;

/// <summary>What the rules of the JS target have of their own. The rules themselves are shared: CS2X.Analyzer.Common/Rules.cs.</summary>
public static partial class Rules
{
    public const string Category = "CS2X.JS";

    /// <summary>The target as the messages name it: "the CS2X JS target".</summary>
    private const string Target = "JS";

    /// <summary>Unsafe code is excluded for good: a JavaScript program has no memory to point into.</summary>
    private const string UnsafeOutlook = "";

    public static readonly DiagnosticDescriptor NativeCode = Rule("CS2X1040", "Native code is only in the core library",
        "'{0}' is extern: the CS2X JS target has native code in its core library only, a project cannot add its own yet");
}
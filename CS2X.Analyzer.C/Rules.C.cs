namespace CS2X.Analyzer.C;

/// <summary>What the rules of the C target have of their own. The rules themselves are shared: CS2X.Analyzer.Common/Rules.cs.</summary>
public static partial class Rules
{
    public const string Category = "CS2X.C";

    /// <summary>The target as the messages name it: "the CS2X C target".</summary>
    private const string Target = "C";

    /// <summary>Unsafe code is deferred for C, not excluded.</summary>
    private const string UnsafeOutlook = " yet";
}
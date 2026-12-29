using Microsoft.CodeAnalysis;

namespace CS2X.Analyzer.HLSL;

/// <summary>
/// What the rules of the HLSL target have of their own. The rules every target has are shared
/// (CS2X.Analyzer.Common/Rules.cs); a shader is a far smaller subset, and what it leaves out
/// beyond them is here: CS2X1050 and up.
/// </summary>
public static partial class Rules
{
    public const string Category = "CS2X.HLSL";

    /// <summary>The target as the messages name it: "the CS2X HLSL target".</summary>
    private const string Target = "HLSL";

    /// <summary>Unsafe code is excluded for good: a shader has no memory to point into.</summary>
    private const string UnsafeOutlook = "";

    /// <summary>A rule that is reported once the whole project is read: it follows calls from method to method.</summary>
    private static DiagnosticDescriptor WholeProjectRule(string id, string title, string message)
    {
        return new DiagnosticDescriptor(id, title, message, Category, DiagnosticSeverity.Error, isEnabledByDefault: true,
            customTags: new[] { WellKnownDiagnosticTags.NotConfigurable, WellKnownDiagnosticTags.CompilationEnd });
    }

    public static readonly DiagnosticDescriptor NativeCode = Rule("CS2X1040", "An extern member needs [CS2X.Hlsl] or [CS2X.Native]",
        "'{0}' is extern and has neither a [CS2X.Hlsl(\"...\")] nor a [CS2X.Native(\"...\")] attribute, so the CS2X HLSL target has nothing to write for it: name what it is in HLSL with [CS2X.Hlsl], or in every shader language with [CS2X.Native], or give it a body");

    // {0} is the constructor, {1} its type.
    public static readonly DiagnosticDescriptor NativeConstructor = Rule("CS2X1041", "An extern constructor needs a native type",
        "'{0}' is an extern constructor of '{1}', a type that CS2X writes itself, so there is nothing of HLSL it can make: give the type a [CS2X.Hlsl(\"...\")] or a [CS2X.Native(\"...\")] attribute that names what it is in HLSL, or give the constructor a body");

    // {0} is the class.
    public static readonly DiagnosticDescriptor ShaderClass = Rule("CS2X1050", "A class is a shader or a static class",
        "Class '{0}' is neither a shader nor static: the CS2X HLSL target has a class only as a shader (a class that derives from CS2X.Shader) or as a static class of functions and constants; a value is a struct");

    // {0} is the type, {1} what it is the type of ("local", "parameter", "field", "return value", "new object").
    public static readonly DiagnosticDescriptor ClassValue = Rule("CS2X1051", "A shader has no objects",
        "'{0}' cannot be the type of a {1}: a shader has no objects and no references, so a class is never a value; use a struct");

    // {0} is the feature ("'try'", "A delegate"), {1} why.
    public static readonly DiagnosticDescriptor ShaderFeature = Rule("CS2X1052", "Not supported in a shader",
        "{0} is not supported by the CS2X HLSL target: {1}");

    // {0} is the method, {1} the way back to it ("A calls B calls A").
    public static readonly DiagnosticDescriptor Recursion = WholeProjectRule("CS2X1053", "HLSL has no recursion",
        "'{0}' calls itself ({1}): HLSL has no recursion, every call is written into the function that makes it");

    // {0} is what is used, {1} the version it needs ("4.0"), {2} the version of the build ("3.0"), {3} more ("" or " in a pixel function").
    public static readonly DiagnosticDescriptor ShaderVersion = Rule("CS2X1054", "Not in this version of HLSL",
        "{0} needs HLSL {1}{3}, and the shaders are built for HLSL {2}");

    // The same, found by following the calls of a [Pixel] method.
    public static readonly DiagnosticDescriptor PixelVersion = WholeProjectRule("CS2X1054", "Not in this version of HLSL",
        "{0} needs HLSL {1}{3}, and the shaders are built for HLSL {2}");

    // {0} is the type, {1} why and what to use.
    public static readonly DiagnosticDescriptor ShaderType = Rule("CS2X1055", "A type HLSL does not have",
        "Type '{0}' is not supported by the CS2X HLSL target: {1}");

    // {0} is the method or the shader, {1} what is wrong with it.
    public static readonly DiagnosticDescriptor StageMethod = Rule("CS2X1056", "A stage function reads and returns the structs of its stage",
        "'{0}': {1}");

    // {0} is the field or the struct, {1} what is wrong with it.
    public static readonly DiagnosticDescriptor StageStruct = Rule("CS2X1057", "A struct a stage reads or writes names what each field is",
        "'{0}': {1}");

    // {0} is the member, {1} what is wrong with it.
    public static readonly DiagnosticDescriptor ShaderMember = Rule("CS2X1058", "A shader has constants, textures, samplers and functions",
        "'{0}': {1}");
}

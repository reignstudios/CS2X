using System.Collections.Concurrent;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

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
/// Enforces the CS2X rules of exported methods: the static methods with
/// [UnmanagedCallersOnly(EntryPoint = "name")] that the program of a host calls when a program
/// is built as a library ("cs2x --output-type library").
///
/// The C# compiler itself refuses most of what cannot be exported: a method that is not static,
/// a generic one or one of a generic type, a parameter by reference, and a parameter or a
/// result that is or holds a reference (a string, an array, an object). So what is left is a
/// number, a bool, a char, an enum or a struct of those. It also refuses a call of such a method
/// from C#.
///
/// What is left for CS2X is the name. Only a method with EntryPoint is exported, under exactly
/// that name, and the name has to be one a host of any target can call (CS2X1067): letters of
/// ASCII, digits and '_', not beginning with a digit; not a name the runtime of a library has
/// itself (CS2X_Main, CS2X_Shutdown, main, anything that begins with cs2x in any case, anything
/// that begins with GC_); and the name of one method. Two methods of one project with one name
/// are reported here, and two of different projects by the compiler, which sees the whole
/// program. A word of the language a library is written in (int in C, def in Python) is reported
/// by the compiler as well, since it is another one for each target.
///
/// A local function is not exported (CS2X1068): C# lets it have the attribute, and a host has
/// nothing to call it by.
///
/// The rules hold in every build, also one of an executable, where nothing is exported: a
/// project is then right for both.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ExportAnalyzer : DiagnosticAnalyzer
{
    public const string AttributeName = "System.Runtime.InteropServices.UnmanagedCallersOnlyAttribute";
    public const string EntryPoint = "EntryPoint";

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(Rules.ExportName, Rules.ExportLocalFunction);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(start =>
        {
            // The methods of each name, so that a name two of them have is reported for both, in the order of the source.
            var names = new ConcurrentDictionary<string, ConcurrentBag<IMethodSymbol>>(System.StringComparer.Ordinal);
            start.RegisterSymbolAction(symbol => CheckMethod(symbol, names), SymbolKind.Method);
            start.RegisterSyntaxNodeAction(CheckLocalFunction, SyntaxKind.LocalFunctionStatement);
            start.RegisterCompilationEndAction(end =>
            {
                foreach (var pair in names)
                {
                    if (pair.Value.Count < 2) continue;
                    foreach (IMethodSymbol method in pair.Value)
                    {
                        IMethodSymbol other = pair.Value.Where(each => !SymbolEqualityComparer.Default.Equals(each, method))
                            .OrderBy(each => each.ToDisplayString(), System.StringComparer.Ordinal).First();
                        end.ReportDiagnostic(Diagnostic.Create(Rules.ExportName, LocationOf(method, end.CancellationToken), pair.Key, method.ToDisplayString(),
                            "'" + other.ToDisplayString() + "' is exported under the same name, and a host calls one method by a name"));
                    }
                }
            });
        });
    }

    /// <summary>The name a method is exported under, or null for a method that is not exported: one without the attribute, or without EntryPoint in it.</summary>
    public static string? ExportedName(ISymbol method, out AttributeData? attribute)
    {
        attribute = null;
        foreach (AttributeData each in method.GetAttributes())
        {
            if (each.AttributeClass?.ToDisplayString() != AttributeName) continue;
            foreach (var argument in each.NamedArguments)
            {
                if (argument.Key != EntryPoint || argument.Value.Value is not string name) continue;
                attribute = each;
                return name;
            }
        }
        return null;
    }

    /// <summary>What is wrong with a name as the name of an exported method, or null for a name a host can call a method by.</summary>
    public static string? NameProblem(string name)
    {
        if (name.Length == 0) return "the name is empty";
        bool letters = name.All(character => character == '_' || (character >= '0' && character <= '9') || (character >= 'a' && character <= 'z') || (character >= 'A' && character <= 'Z'));
        if (!letters || (name[0] >= '0' && name[0] <= '9'))
        {
            return "a host calls the method by this name, so it is letters of ASCII, digits and '_' and does not begin with a digit";
        }
        if (name == "CS2X_Main" || name == "CS2X_Shutdown") return "it is a function every library has itself";
        if (name == "main") return "it is the name the program of the host starts at";
        if (name.StartsWith("cs2x", System.StringComparison.OrdinalIgnoreCase)) return "a name that begins with 'cs2x', in any case, is one of the runtime of the library";
        if (name.StartsWith("GC_", System.StringComparison.Ordinal)) return "a name that begins with 'GC_' is one of the garbage collector BoehmGC";
        return null;
    }

    private static void CheckMethod(SymbolAnalysisContext context, ConcurrentDictionary<string, ConcurrentBag<IMethodSymbol>> names)
    {
        var method = (IMethodSymbol)context.Symbol;
        if (method.MethodKind != MethodKind.Ordinary) return;
        string? name = ExportedName(method, out _);
        if (name == null) return;
        if (NameProblem(name) is string problem)
        {
            context.ReportDiagnostic(Diagnostic.Create(Rules.ExportName, LocationOf(method, context.CancellationToken), name, method.ToDisplayString(), problem));
            return;
        }
        names.GetOrAdd(name, _ => new ConcurrentBag<IMethodSymbol>()).Add(method);
    }

    private static void CheckLocalFunction(SyntaxNodeAnalysisContext context)
    {
        var function = (LocalFunctionStatementSyntax)context.Node;
        if (function.AttributeLists.Count == 0) return;
        if (context.SemanticModel.GetDeclaredSymbol(function, context.CancellationToken) is not IMethodSymbol symbol) return;
        if (ExportedName(symbol, out AttributeData? attribute) == null) return;
        Location location = attribute?.ApplicationSyntaxReference?.GetSyntax(context.CancellationToken).GetLocation() ?? function.Identifier.GetLocation();
        context.ReportDiagnostic(Diagnostic.Create(Rules.ExportLocalFunction, location, symbol.Name));
    }

    /// <summary>Where the attribute of an exported method stands, which is where its name is written.</summary>
    private static Location LocationOf(IMethodSymbol method, System.Threading.CancellationToken cancellation)
    {
        ExportedName(method, out AttributeData? attribute);
        return attribute?.ApplicationSyntaxReference?.GetSyntax(cancellation).GetLocation() ?? method.Locations.FirstOrDefault() ?? Location.None;
    }
}

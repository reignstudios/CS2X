using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections.Immutable;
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
/// Enforces the CS2X rule that interfaces are type classes. A method that takes an interface is
/// compiled once per concrete argument type, exactly like a generic method, so an interface never
/// exists as the type of a value at run time: it cannot be the type of a field, local, return value,
/// array element or type argument, and nothing can be cast to it.
///
/// Members declared inside an interface are signatures only and are not checked, and neither are
/// their explicit implementations.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TypeClassAnalyzer : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(Rules.InterfaceAsType, Rules.InterfaceCast, Rules.InterfaceParameter);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();

        context.RegisterSymbolAction(CheckField, SymbolKind.Field);
        context.RegisterSymbolAction(CheckProperty, SymbolKind.Property);
        context.RegisterSymbolAction(CheckMethod, SymbolKind.Method);
        context.RegisterSymbolAction(CheckDelegate, SymbolKind.NamedType);

        context.RegisterSyntaxNodeAction(CheckLocalDeclaration, SyntaxKind.VariableDeclaration);
        context.RegisterSyntaxNodeAction(CheckLocalFunction, SyntaxKind.LocalFunctionStatement);
        context.RegisterSyntaxNodeAction(CheckForEach, SyntaxKind.ForEachStatement);
        context.RegisterSyntaxNodeAction(CheckDeclarationExpression, SyntaxKind.DeclarationExpression);
        context.RegisterSyntaxNodeAction(CheckCast, SyntaxKind.CastExpression, SyntaxKind.AsExpression, SyntaxKind.IsExpression);
        context.RegisterSyntaxNodeAction(CheckCreation,
            SyntaxKind.ObjectCreationExpression, SyntaxKind.ArrayCreationExpression, SyntaxKind.DefaultExpression);
        context.RegisterSyntaxNodeAction(CheckTypeArguments, SyntaxKind.GenericName);
    }

    /// <summary>
    /// The interface that makes a type unusable as the type of a value: the type itself, the element
    /// type of an array or a type argument. With <paramref name="allowInterface"/> the type itself
    /// may be an interface (a parameter).
    /// </summary>
    private static ITypeSymbol? FindInterface(ITypeSymbol? type, bool allowInterface = false)
    {
        switch (type)
        {
            case null:
                return null;
            case IArrayTypeSymbol array:
                return FindInterface(array.ElementType);
            case INamedTypeSymbol named:
                if (named.TypeKind == TypeKind.Interface && !allowInterface) return named;
                foreach (ITypeSymbol argument in named.TypeArguments)
                {
                    ITypeSymbol? found = FindInterface(argument);
                    if (found != null) return found;
                }
                return null;
            default:
                return null;
        }
    }

    private static string Name(ITypeSymbol type) => type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat);

    private static bool IsInsideInterface(ISymbol symbol) => symbol.ContainingType?.TypeKind == TypeKind.Interface;

    private static void Report(Action<Diagnostic> report, Location? location, ITypeSymbol? type, string usage)
    {
        ITypeSymbol? found = FindInterface(type);
        if (found != null && location != null) report(Diagnostic.Create(Rules.InterfaceAsType, location, Name(found), usage));
    }

    private static void CheckField(SymbolAnalysisContext context)
    {
        var field = (IFieldSymbol)context.Symbol;
        if (field.IsImplicitlyDeclared || IsInsideInterface(field)) return;
        Report(context.ReportDiagnostic, field.Locations.FirstOrDefault(), field.Type, "field");
    }

    private static void CheckProperty(SymbolAnalysisContext context)
    {
        var property = (IPropertySymbol)context.Symbol;
        if (IsInsideInterface(property) || !property.ExplicitInterfaceImplementations.IsEmpty) return;
        Report(context.ReportDiagnostic, property.Locations.FirstOrDefault(), property.Type, "property");
        CheckParameters(context.ReportDiagnostic, property.Parameters, property.IsVirtual || property.IsAbstract || property.IsOverride ? "a virtual indexer" : null);
    }

    private static void CheckMethod(SymbolAnalysisContext context)
    {
        var method = (IMethodSymbol)context.Symbol;
        if (method.IsImplicitlyDeclared || IsInsideInterface(method)) return;
        if (method.MethodKind is MethodKind.PropertyGet or MethodKind.PropertySet or MethodKind.DelegateInvoke) return;

        // An explicit implementation repeats the signature of the interface member, which is not checked either.
        if (!method.ExplicitInterfaceImplementations.IsEmpty) return;

        Report(context.ReportDiagnostic, method.Locations.FirstOrDefault(), method.ReturnType, "return value");
        CheckParameters(context.ReportDiagnostic, method.Parameters, method.IsVirtual || method.IsAbstract || method.IsOverride ? "a virtual method" : null);
    }

    private static void CheckDelegate(SymbolAnalysisContext context)
    {
        var type = (INamedTypeSymbol)context.Symbol;
        if (type.TypeKind != TypeKind.Delegate || type.DelegateInvokeMethod == null) return;
        Report(context.ReportDiagnostic, type.Locations.FirstOrDefault(), type.DelegateInvokeMethod.ReturnType, "return value");
        CheckParameters(context.ReportDiagnostic, type.DelegateInvokeMethod.Parameters, "a delegate");
    }

    /// <summary>
    /// A parameter may be an interface, but not an array of interfaces or a generic type over one.
    /// With <paramref name="fixedSignature"/> (virtual methods, delegates) it may not be an interface
    /// either, because such a member has one signature that cannot be compiled per argument type.
    /// </summary>
    private static void CheckParameters(Action<Diagnostic> report, ImmutableArray<IParameterSymbol> parameters, string? fixedSignature)
    {
        foreach (IParameterSymbol parameter in parameters)
        {
            Location? location = parameter.Locations.FirstOrDefault();
            if (location == null) continue;

            if (parameter.Type.TypeKind == TypeKind.Interface && fixedSignature != null)
            {
                report(Diagnostic.Create(Rules.InterfaceParameter, location, Name(parameter.Type), fixedSignature));
                continue;
            }

            ITypeSymbol? found = FindInterface(parameter.Type, allowInterface: true);
            if (found != null) report(Diagnostic.Create(Rules.InterfaceAsType, location, Name(found), "parameter (only the interface itself can be a parameter type)"));
        }
    }

    private static void CheckLocalDeclaration(SyntaxNodeAnalysisContext context)
    {
        var declaration = (VariableDeclarationSyntax)context.Node;

        // Fields are checked through their symbols.
        if (declaration.Parent is BaseFieldDeclarationSyntax) return;

        ITypeSymbol? type = context.SemanticModel.GetTypeInfo(declaration.Type, context.CancellationToken).Type;
        Report(context.ReportDiagnostic, declaration.Type.GetLocation(), type, "local variable");
    }

    private static void CheckLocalFunction(SyntaxNodeAnalysisContext context)
    {
        var function = (LocalFunctionStatementSyntax)context.Node;
        if (context.SemanticModel.GetDeclaredSymbol(function, context.CancellationToken) is not IMethodSymbol symbol) return;
        Report(context.ReportDiagnostic, function.ReturnType.GetLocation(), symbol.ReturnType, "return value");
        CheckParameters(context.ReportDiagnostic, symbol.Parameters, null);
    }

    private static void CheckForEach(SyntaxNodeAnalysisContext context)
    {
        var forEach = (ForEachStatementSyntax)context.Node;
        ITypeSymbol? type = context.SemanticModel.GetDeclaredSymbol(forEach, context.CancellationToken)?.Type;
        Report(context.ReportDiagnostic, forEach.Type.GetLocation(), type, "local variable");
    }

    private static void CheckDeclarationExpression(SyntaxNodeAnalysisContext context)
    {
        var declaration = (DeclarationExpressionSyntax)context.Node;
        ITypeSymbol? type = context.SemanticModel.GetTypeInfo(declaration, context.CancellationToken).Type;
        Report(context.ReportDiagnostic, declaration.Type.GetLocation(), type, "local variable");
    }

    private static void CheckCast(SyntaxNodeAnalysisContext context)
    {
        TypeSyntax? typeSyntax = context.Node switch
        {
            CastExpressionSyntax cast => cast.Type,
            BinaryExpressionSyntax binary => binary.Right as TypeSyntax,
            _ => null
        };
        if (typeSyntax == null) return;

        ITypeSymbol? type = context.SemanticModel.GetTypeInfo(typeSyntax, context.CancellationToken).Type;
        ITypeSymbol? found = FindInterface(type);
        if (found != null) context.ReportDiagnostic(Diagnostic.Create(Rules.InterfaceCast, typeSyntax.GetLocation(), Name(found)));
    }

    private static void CheckCreation(SyntaxNodeAnalysisContext context)
    {
        TypeSyntax typeSyntax = context.Node switch
        {
            ObjectCreationExpressionSyntax creation => creation.Type,
            ArrayCreationExpressionSyntax array => array.Type,
            _ => ((DefaultExpressionSyntax)context.Node).Type
        };

        ITypeSymbol? type = context.SemanticModel.GetTypeInfo(typeSyntax, context.CancellationToken).Type;
        Report(context.ReportDiagnostic, typeSyntax.GetLocation(), type, context.Node is ArrayCreationExpressionSyntax ? "array element" : "value");
    }

    /// <summary>Explicit type arguments of a generic method call: Method&lt;IShape&gt;(...).</summary>
    private static void CheckTypeArguments(SyntaxNodeAnalysisContext context)
    {
        var name = (GenericNameSyntax)context.Node;
        if (context.SemanticModel.GetSymbolInfo(name, context.CancellationToken).Symbol is not IMethodSymbol method) return;
        foreach (ITypeSymbol argument in method.TypeArguments)
        {
            ITypeSymbol? found = FindInterface(argument);
            if (found != null)
            {
                context.ReportDiagnostic(Diagnostic.Create(Rules.InterfaceAsType, name.TypeArgumentList.GetLocation(), Name(found), "type argument"));
                return;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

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
/// Rejects the C# features that are outside the CS2X subset for the target. These checks look at
/// syntax, so unsupported code is reported even where the compiler would never reach it.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class UnsupportedSyntaxAnalyzer : DiagnosticAnalyzer
{
    /// <summary>Syntax that is unsupported wherever it appears.</summary>
    private static readonly ImmutableDictionary<SyntaxKind, DiagnosticDescriptor> Simple = new Dictionary<SyntaxKind, DiagnosticDescriptor>
    {
        [SyntaxKind.AwaitExpression] = Rules.Async,
        [SyntaxKind.QueryExpression] = Rules.Linq,
        [SyntaxKind.SimpleLambdaExpression] = Rules.Lambda,
        [SyntaxKind.ParenthesizedLambdaExpression] = Rules.Lambda,
        [SyntaxKind.AnonymousMethodExpression] = Rules.Lambda,
        [SyntaxKind.IsPatternExpression] = Rules.PatternMatching,
        [SyntaxKind.SwitchExpression] = Rules.PatternMatching,
        [SyntaxKind.CasePatternSwitchLabel] = Rules.PatternMatching,
        [SyntaxKind.RecordDeclaration] = Rules.Record,
        [SyntaxKind.RecordStructDeclaration] = Rules.Record,
        [SyntaxKind.WithExpression] = Rules.Record,
        [SyntaxKind.InitAccessorDeclaration] = Rules.Record,
        [SyntaxKind.YieldReturnStatement] = Rules.Iterator,
        [SyntaxKind.YieldBreakStatement] = Rules.Iterator,

        [SyntaxKind.UnsafeStatement] = Rules.Unsafe,
        [SyntaxKind.PointerType] = Rules.Unsafe,
        [SyntaxKind.FunctionPointerType] = Rules.Unsafe,
        [SyntaxKind.StackAllocArrayCreationExpression] = Rules.Unsafe,
        [SyntaxKind.ImplicitStackAllocArrayCreationExpression] = Rules.Unsafe,
        [SyntaxKind.FixedStatement] = Rules.Unsafe,
        [SyntaxKind.AddressOfExpression] = Rules.Unsafe,
        [SyntaxKind.PointerIndirectionExpression] = Rules.Unsafe,
        [SyntaxKind.PointerMemberAccessExpression] = Rules.Unsafe,
        [SyntaxKind.EventDeclaration] = Rules.Event,
        [SyntaxKind.EventFieldDeclaration] = Rules.Event,
        [SyntaxKind.CatchFilterClause] = Rules.ExceptionFilter,
        [SyntaxKind.CheckedExpression] = Rules.Checked,
        [SyntaxKind.CheckedStatement] = Rules.Checked,
        [SyntaxKind.RefType] = Rules.RefReturn,
        [SyntaxKind.RefExpression] = Rules.RefReturn,
        [SyntaxKind.AnonymousObjectCreationExpression] = Rules.AnonymousType,
        [SyntaxKind.IndexExpression] = Rules.IndexRange,
        [SyntaxKind.RangeExpression] = Rules.IndexRange,

        [SyntaxKind.TypeOfExpression] = Rules.TypeOf,
        [SyntaxKind.DestructorDeclaration] = Rules.Finalizer,
        [SyntaxKind.GlobalStatement] = Rules.TopLevelStatement,
        [SyntaxKind.InterpolationFormatClause] = Rules.InterpolationFormat,
        [SyntaxKind.InterpolationAlignmentClause] = Rules.InterpolationFormat,
        [SyntaxKind.CollectionExpression] = Rules.CollectionExpression,
        [SyntaxKind.SuppressNullableWarningExpression] = Rules.NullableReference
    }.ToImmutableDictionary();

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = ImmutableArray.Create(
        Rules.Async, Rules.Linq, Rules.Lambda, Rules.PatternMatching, Rules.Record, Rules.Iterator, Rules.Dynamic, Rules.Deconstruct,
        Rules.NullableReference, Rules.Unsafe, Rules.Event, Rules.ExceptionFilter,
        Rules.Checked, Rules.MultiDimensionalArray, Rules.RefReturn, Rules.AnonymousType, Rules.IndexRange,
        Rules.TypeOf, Rules.Finalizer, Rules.TopLevelStatement, Rules.InterpolationFormat, Rules.CollectionExpression,
        Rules.InterfaceMember, Rules.PrimaryConstructor, Rules.HiddenField, Rules.FieldProperty);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();

        context.RegisterSyntaxNodeAction(ReportSimple, Simple.Keys.ToImmutableArray());
        context.RegisterSyntaxNodeAction(CheckModifiers,
            SyntaxKind.MethodDeclaration, SyntaxKind.LocalFunctionStatement, SyntaxKind.ClassDeclaration, SyntaxKind.StructDeclaration,
            SyntaxKind.InterfaceDeclaration, SyntaxKind.FieldDeclaration, SyntaxKind.PropertyDeclaration, SyntaxKind.ConstructorDeclaration,
            SyntaxKind.OperatorDeclaration, SyntaxKind.ConversionOperatorDeclaration, SyntaxKind.IndexerDeclaration, SyntaxKind.DelegateDeclaration);
        context.RegisterSyntaxNodeAction(CheckStatement,
            SyntaxKind.UsingStatement, SyntaxKind.LocalDeclarationStatement, SyntaxKind.ForEachStatement,
            SyntaxKind.ForEachVariableStatement);
        context.RegisterSyntaxNodeAction(CheckDeconstruction, SyntaxKind.SimpleAssignmentExpression, SyntaxKind.ForEachVariableStatement);
        context.RegisterSyntaxNodeAction(CheckArrayRank, SyntaxKind.ArrayRankSpecifier);
        context.RegisterSyntaxNodeAction(CheckNullableType, SyntaxKind.NullableType);
        context.RegisterSyntaxTreeAction(CheckNullableDirectives);
        context.RegisterSyntaxNodeAction(CheckDynamic, SyntaxKind.IdentifierName);
        context.RegisterSyntaxNodeAction(CheckInterface, SyntaxKind.InterfaceDeclaration);
        context.RegisterSyntaxNodeAction(CheckPrimaryConstructor, SyntaxKind.ClassDeclaration, SyntaxKind.StructDeclaration);
        context.RegisterSyntaxNodeAction(CheckProperty, SyntaxKind.PropertyDeclaration);
        context.RegisterSyntaxNodeAction(CheckSizeOf, SyntaxKind.SizeOfExpression);
    }

    private static void ReportSimple(SyntaxNodeAnalysisContext context)
    {
        SyntaxNode node = context.Node;
        if (!Simple.TryGetValue(node.Kind(), out DiagnosticDescriptor? rule)) return;

        // "ref" before a parameter type or an argument is fine, and so is a ref local; ref returns are not.
        if (node is RefTypeSyntax && node.Parent is ParameterSyntax) return;
        if (IsRefLocal(node)) return;

        // Report on the first token rather than on a whole block of code.
        Location location = node switch
        {
            RecordDeclarationSyntax record => record.Identifier.GetLocation(),
            EventDeclarationSyntax eventDeclaration => eventDeclaration.Identifier.GetLocation(),
            DestructorDeclarationSyntax destructor => destructor.Identifier.GetLocation(),
            AnonymousFunctionExpressionSyntax or SwitchExpressionSyntax or QueryExpressionSyntax or UnsafeStatementSyntax
                or FixedStatementSyntax or CheckedStatementSyntax or GlobalStatementSyntax => node.GetFirstToken().GetLocation(),
            PostfixUnaryExpressionSyntax suppression when node.IsKind(SyntaxKind.SuppressNullableWarningExpression) => suppression.OperatorToken.GetLocation(),
            _ => node.GetLocation()
        };
        if (ReferenceEquals(rule, Rules.NullableReference))
        {
            context.ReportDiagnostic(Diagnostic.Create(rule, location, "The '!' operator after a value"));
            return;
        }
        context.ReportDiagnostic(Diagnostic.Create(rule, location));
    }

    /// <summary>
    /// The type of a ref local or a ref readonly local ("ref var p"), or the storage it refers to
    /// ("= ref items[i]"), declared in a block or in the header of a "for". A ref local is another
    /// name for a variable, a field or an array element. Giving it other storage later
    /// ("p = ref other"), a ref return, a ref foreach variable and a ref struct stay refused.
    /// </summary>
    private static bool IsRefLocal(SyntaxNode node)
    {
        if (node is RefTypeSyntax { Parent: VariableDeclarationSyntax declaration })
        {
            return declaration.Parent is LocalDeclarationStatementSyntax or ForStatementSyntax;
        }
        if (node is RefExpressionSyntax { Parent: EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax { Parent: VariableDeclarationSyntax refDeclaration } } })
        {
            return refDeclaration.Type is RefTypeSyntax && IsRefLocal(refDeclaration.Type);
        }
        return false;
    }

    /// <summary>
    /// "sizeof" of a primitive type is a constant of C#, the same number on every target:
    /// sizeof(int) is 4 and sizeof(char) is 2 also where the target keeps the value in something
    /// else. Every other "sizeof" asks how a target lays a type out, and is refused: of a struct
    /// or a pointer, which is unsafe code in C# as well, and of an enum.
    /// </summary>
    private static void CheckSizeOf(SyntaxNodeAnalysisContext context)
    {
        var node = (SizeOfExpressionSyntax)context.Node;
        ITypeSymbol? type = context.SemanticModel.GetTypeInfo(node.Type, context.CancellationToken).Type;
        bool isPrimitive = type?.SpecialType is SpecialType.System_Boolean or SpecialType.System_Char
            or SpecialType.System_SByte or SpecialType.System_Byte or SpecialType.System_Int16 or SpecialType.System_UInt16
            or SpecialType.System_Int32 or SpecialType.System_UInt32 or SpecialType.System_Int64 or SpecialType.System_UInt64
            or SpecialType.System_Single or SpecialType.System_Double;
        if (!isPrimitive) context.ReportDiagnostic(Diagnostic.Create(Rules.Unsafe, node.GetLocation()));
    }

    private static void CheckModifiers(SyntaxNodeAnalysisContext context)
    {
        SyntaxTokenList modifiers = context.Node switch
        {
            MemberDeclarationSyntax member => member.Modifiers,
            LocalFunctionStatementSyntax local => local.Modifiers,
            _ => default
        };

        foreach (SyntaxToken modifier in modifiers)
        {
            DiagnosticDescriptor? rule = modifier.Kind() switch
            {
                SyntaxKind.AsyncKeyword => Rules.Async,
                SyntaxKind.UnsafeKeyword => Rules.Unsafe,
                SyntaxKind.RefKeyword when context.Node is StructDeclarationSyntax structDeclaration && !IsLockScope(structDeclaration) => Rules.RefReturn,
                _ => null
            };
            if (rule != null) context.ReportDiagnostic(Diagnostic.Create(rule, modifier.GetLocation()));
        }
    }

    /// <summary>
    /// The one ref struct there is: System.Threading.Lock.Scope. C# only compiles "lock" on a
    /// System.Threading.Lock when Lock.EnterScope() returns a ref struct of that name with a
    /// Dispose method, so a core library has to declare it. It is recognized by where it is
    /// declared, which no other struct can share.
    /// </summary>
    private static bool IsLockScope(StructDeclarationSyntax declaration)
    {
        if (declaration.Identifier.ValueText != "Scope") return false;
        if (declaration.Parent is not ClassDeclarationSyntax { Identifier.ValueText: "Lock" } owner) return false;

        var names = new List<string>();
        for (SyntaxNode? parent = owner.Parent; parent != null; parent = parent.Parent)
        {
            if (parent is BaseNamespaceDeclarationSyntax @namespace) names.Insert(0, @namespace.Name.ToString());
            else if (parent is not CompilationUnitSyntax) return false;
        }
        return string.Join(".", names) == "System.Threading";
    }

    private static void CheckStatement(SyntaxNodeAnalysisContext context)
    {
        switch (context.Node)
        {
            // "using" is supported, as a statement and as a declaration. "await using" is not: it is async.
            case UsingStatementSyntax usingStatement:
                if (usingStatement.AwaitKeyword != default) context.ReportDiagnostic(Diagnostic.Create(Rules.Async, usingStatement.AwaitKeyword.GetLocation()));
                break;

            // "lock" is supported in every form C# has: on a System.Threading.Lock and on any other object.

            case LocalDeclarationStatementSyntax declaration:
                if (declaration.AwaitKeyword != default) context.ReportDiagnostic(Diagnostic.Create(Rules.Async, declaration.AwaitKeyword.GetLocation()));
                break;

            case CommonForEachStatementSyntax forEach:
                if (forEach.AwaitKeyword != default) context.ReportDiagnostic(Diagnostic.Create(Rules.Async, forEach.AwaitKeyword.GetLocation()));
                break;
        }
    }

    /// <summary>
    /// Tuples are deconstructed: "var (a, b) = t", "(a, b) = (b, a)", "foreach (var (a, b) in tuples)".
    /// A value of any other type is not: C# would call its Deconstruct method.
    /// </summary>
    private static void CheckDeconstruction(SyntaxNodeAnalysisContext context)
    {
        ITypeSymbol? type;
        Location location;
        switch (context.Node)
        {
            case AssignmentExpressionSyntax assignment:
                if (!IsDeconstructionTarget(assignment.Left)) return;
                TypeInfo info = context.SemanticModel.GetTypeInfo(assignment.Right, context.CancellationToken);
                type = info.Type ?? info.ConvertedType;
                location = assignment.Right.GetLocation();
                break;

            case ForEachVariableStatementSyntax forEach:
                type = context.SemanticModel.GetForEachStatementInfo(forEach).ElementType;
                location = forEach.Variable.GetLocation();
                break;

            default:
                return;
        }

        if (type == null || type.TypeKind == TypeKind.Error || type.IsTupleType) return;
        context.ReportDiagnostic(Diagnostic.Create(Rules.Deconstruct, location, type.ToDisplayString()));
    }

    private static bool IsDeconstructionTarget(ExpressionSyntax left)
    {
        return left is TupleExpressionSyntax or DeclarationExpressionSyntax { Designation: ParenthesizedVariableDesignationSyntax };
    }

    private static void CheckArrayRank(SyntaxNodeAnalysisContext context)
    {
        var rank = (ArrayRankSpecifierSyntax)context.Node;
        if (rank.Rank > 1) context.ReportDiagnostic(Diagnostic.Create(Rules.MultiDimensionalArray, rank.GetLocation()));
    }

    /// <summary>
    /// "int?" is a nullable value type, System.Nullable&lt;int&gt;, which is supported. "string?" is
    /// an annotation of nullable reference types, which are not: every reference can be null.
    /// </summary>
    private static void CheckNullableType(SyntaxNodeAnalysisContext context)
    {
        var nullable = (NullableTypeSyntax)context.Node;
        ITypeSymbol? type = context.SemanticModel.GetTypeInfo(nullable.ElementType, context.CancellationToken).Type;
        if (type == null || type.TypeKind == TypeKind.Error || type.IsValueType) return;
        context.ReportDiagnostic(Diagnostic.Create(Rules.NullableReference, nullable.GetLocation(), "'" + nullable + "'"));
    }

    /// <summary>"#nullable enable" (and "#nullable enable annotations", "#nullable enable warnings") turns nullable reference types on for the lines after it.</summary>
    private static void CheckNullableDirectives(SyntaxTreeAnalysisContext context)
    {
        SyntaxNode root = context.Tree.GetRoot(context.CancellationToken);
        if (!root.ContainsDirectives) return;
        foreach (SyntaxTrivia trivia in root.DescendantTrivia(descendIntoTrivia: false))
        {
            if (!trivia.IsKind(SyntaxKind.NullableDirectiveTrivia)) continue;
            if (trivia.GetStructure() is not NullableDirectiveTriviaSyntax directive || !directive.SettingToken.IsKind(SyntaxKind.EnableKeyword)) continue;
            context.ReportDiagnostic(Diagnostic.Create(Rules.NullableReference, directive.GetLocation(), "'#nullable enable'"));
        }
    }
    private static void CheckDynamic(SyntaxNodeAnalysisContext context)
    {
        var name = (IdentifierNameSyntax)context.Node;
        if (name.Identifier.ValueText != "dynamic") return;
        if (context.SemanticModel.GetTypeInfo(name, context.CancellationToken).Type?.TypeKind == TypeKind.Dynamic)
        {
            context.ReportDiagnostic(Diagnostic.Create(Rules.Dynamic, name.GetLocation()));
        }
    }

    private static void CheckInterface(SyntaxNodeAnalysisContext context)
    {
        var declaration = (InterfaceDeclarationSyntax)context.Node;
        foreach (MemberDeclarationSyntax member in declaration.Members)
        {
            bool supported = member switch
            {
                MethodDeclarationSyntax method => method.Body == null && method.ExpressionBody == null && !IsStatic(method.Modifiers),
                PropertyDeclarationSyntax property => property.ExpressionBody == null && !IsStatic(property.Modifiers)
                    && (property.AccessorList == null || property.AccessorList.Accessors.All(accessor => accessor.Body == null && accessor.ExpressionBody == null)),
                IndexerDeclarationSyntax indexer => indexer.ExpressionBody == null
                    && (indexer.AccessorList == null || indexer.AccessorList.Accessors.All(accessor => accessor.Body == null && accessor.ExpressionBody == null)),
                EventFieldDeclarationSyntax or EventDeclarationSyntax => true, // reported as events
                _ => false
            };
            if (supported) continue;

            SyntaxToken identifier = member switch
            {
                MethodDeclarationSyntax method => method.Identifier,
                PropertyDeclarationSyntax property => property.Identifier,
                BaseTypeDeclarationSyntax type => type.Identifier,
                DelegateDeclarationSyntax delegateDeclaration => delegateDeclaration.Identifier,
                _ => member.GetFirstToken()
            };
            context.ReportDiagnostic(Diagnostic.Create(Rules.InterfaceMember, identifier.GetLocation(), identifier.ValueText));
        }
    }

    private static bool IsStatic(SyntaxTokenList modifiers)
    {
        foreach (SyntaxToken modifier in modifiers)
        {
            if (modifier.IsKind(SyntaxKind.StaticKeyword)) return true;
        }
        return false;
    }

    /// <summary>
    /// A property is a field or it is methods. Its accessors have no body, and it is a field: a
    /// read or a write of it is one of the field, no accessor is called, and so it cannot be
    /// virtual. Or its accessors have bodies, and they are methods as in C#. What is neither is
    /// refused: a property that has a body and the hidden field of C# 14 as well.
    ///
    /// An abstract property and an extern one have no field, and a property of an interface is
    /// checked with the interface. An indexer is not a property in this sense: it is a method.
    /// </summary>
    private static void CheckProperty(SyntaxNodeAnalysisContext context)
    {
        var declaration = (PropertyDeclarationSyntax)context.Node;
        if (declaration.Parent is InterfaceDeclarationSyntax) return;

        string? overridable = null;
        bool partial = false;
        foreach (SyntaxToken modifier in declaration.Modifiers)
        {
            if (modifier.IsKind(SyntaxKind.AbstractKeyword) || modifier.IsKind(SyntaxKind.ExternKeyword)) return;
            if (modifier.IsKind(SyntaxKind.PartialKeyword)) partial = true;
            if (modifier.IsKind(SyntaxKind.VirtualKeyword) || modifier.IsKind(SyntaxKind.OverrideKeyword)) overridable ??= modifier.ValueText;
        }

        bool anyBody = declaration.ExpressionBody != null;
        bool anyWithout = false;
        if (declaration.AccessorList != null)
        {
            foreach (AccessorDeclarationSyntax accessor in declaration.AccessorList.Accessors)
            {
                if (accessor.Body != null || accessor.ExpressionBody != null) anyBody = true;
                else anyWithout = true;
            }
        }

        if (!anyBody)
        {
            // The two halves of a partial property are one property, which the half with the bodies decides.
            if (partial) return;
            if (overridable != null) context.ReportDiagnostic(Diagnostic.Create(Rules.FieldProperty, declaration.Identifier.GetLocation(), declaration.Identifier.ValueText, overridable));
            return;
        }

        // The hidden field is asked of the compiler and not looked for as a keyword, so that this
        // is right with every version of the compiler an analyzer is loaded into.
        if (context.SemanticModel.GetDeclaredSymbol(declaration, context.CancellationToken) is not IPropertySymbol property) return;
        bool hidden = false;
        foreach (ISymbol member in property.ContainingType.GetMembers())
        {
            if (member is IFieldSymbol field && SymbolEqualityComparer.Default.Equals(field.AssociatedSymbol, property)) hidden = true;
        }
        if (!hidden) return;

        context.ReportDiagnostic(Diagnostic.Create(Rules.HiddenField, declaration.Identifier.GetLocation(), declaration.Identifier.ValueText,
            UsesFieldKeyword(declaration) || !anyWithout ? "uses the 'field' keyword" : "has one accessor with a body and one without"));
    }

    /// <summary>
    /// Whether a body of the property names its hidden field. The analyzers are built with a
    /// version of the compiler that is older than the keyword, so that an older editor loads
    /// them, and its syntax has no name for the expression: it is the token "field" where it is
    /// an expression and not a name (a name is a field, a local or a parameter called "field").
    /// </summary>
    private static bool UsesFieldKeyword(PropertyDeclarationSyntax declaration)
    {
        foreach (SyntaxToken token in declaration.DescendantTokens())
        {
            if (token.ValueText == "field" && token.Parent is ExpressionSyntax and not IdentifierNameSyntax) return true;
        }
        return false;
    }

    private static void CheckPrimaryConstructor(SyntaxNodeAnalysisContext context)
    {
        var declaration = (TypeDeclarationSyntax)context.Node;
        if (declaration.ParameterList != null)
        {
            context.ReportDiagnostic(Diagnostic.Create(Rules.PrimaryConstructor, declaration.ParameterList.GetLocation()));
        }
    }
}

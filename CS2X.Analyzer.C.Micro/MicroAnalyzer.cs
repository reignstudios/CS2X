using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace CS2X.Analyzer.C.Micro;

/// <summary>
/// The rules of a program without a garbage collector (the Micro runtime of the C target). Such
/// a program frees its objects itself, with GC.Free, so it must be able to: every object that is
/// made has to reach a name the program wrote. What would make an object the program never
/// sees is refused here, when the program is built, in preference to a leak when it runs.
///
/// What makes a new object:
///   - "new" of a class and of an array;
///   - a method group that becomes a delegate;
///   - "+" of two strings that is not a constant;
///   - a call of a method marked [CS2X.ReturnsNew], which says that the caller owns the result
///     (an operator the program declares is such a method).
///
/// Where a new object may stand:
///   - as the value a variable or a field is declared with;
///   - as the value of an assignment ("x = ...", also to a field, an element or a member written
///     in an object initializer), and as an element of an array initializer;
///   - as what a method marked [CS2X.ReturnsNew] returns (CS2X1060 without the mark);
///   - as what is thrown: an exception nothing catches ends the program, and one that is caught
///     has a name in its catch clause (CS2X1065).
/// Anywhere else it is CS2X1059: an argument, an operand, a statement of its own.
///
/// The other rules refuse the objects C# or CS2X would make by themselves: the text of a value
/// that is joined to a string (CS2X1061), an interpolated string (CS2X1062), the array of a
/// "params" parameter (CS2X1063), the variables a local function shares with its method
/// (CS2X1064) and an enumerator that is an object (CS2X1066).
///
/// The rules are about making objects, not about freeing them: nothing here checks that an
/// object is freed, freed once, or not used afterwards. That is the program's, as in C.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MicroAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The attribute of the core library that says a method returns an object its caller owns.</summary>
    private const string ReturnsNewAttribute = "ReturnsNewAttribute";
    private const string ReturnsNewNamespace = "CS2X";

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = ImmutableArray.Create(
        Rules.UnownedObject, Rules.UnmarkedReturn, Rules.HiddenText, Rules.InterpolatedText, Rules.HiddenArray,
        Rules.Capture, Rules.CatchWithoutVariable, Rules.EnumeratorObject);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterOperationAction(NewObject,
            OperationKind.ObjectCreation, OperationKind.ArrayCreation, OperationKind.DelegateCreation, OperationKind.Invocation, OperationKind.Binary,
            OperationKind.Unary, OperationKind.Conversion);
        context.RegisterOperationAction(JoinedText, OperationKind.Binary, OperationKind.CompoundAssignment);
        context.RegisterOperationAction(Interpolated, OperationKind.InterpolatedString);
        context.RegisterOperationAction(ParamsArgument, OperationKind.Argument);
        context.RegisterSyntaxNodeAction(LocalFunction, SyntaxKind.LocalFunctionStatement);
        context.RegisterSyntaxNodeAction(Catch, SyntaxKind.CatchClause);
        context.RegisterSyntaxNodeAction(ForEach, SyntaxKind.ForEachStatement, SyntaxKind.ForEachVariableStatement);
    }

    // ---------------------------------------------------------------------------------------------
    // A new object and where it stands
    // ---------------------------------------------------------------------------------------------

    private static void NewObject(OperationAnalysisContext context)
    {
        IOperation operation = context.Operation;
        if (!MakesObject(operation)) return;
        // An attribute is no object of the program: it is read when the program is built.
        if (operation.Syntax.FirstAncestorOrSelf<AttributeSyntax>() != null) return;

        // What the object is the value of, through what only passes it on.
        IOperation value = operation;
        IOperation? parent = operation.Parent;
        while (parent != null)
        {
            bool passes = parent switch
            {
                IParenthesizedOperation => true,
                IConversionOperation conversion => conversion.OperatorMethod == null,
                IConditionalOperation conditional => !ReferenceEquals(conditional.Condition, value),
                ICoalesceOperation coalesce => ReferenceEquals(coalesce.WhenNull, value),
                _ => false
            };
            if (!passes) break;
            value = parent;
            parent = parent.Parent;
        }

        switch (parent)
        {
            case IVariableInitializerOperation:
            case IFieldInitializerOperation:
            case IPropertyInitializerOperation:
            case IArrayInitializerOperation:
            case IThrowOperation:
                return;

            case ISimpleAssignmentOperation assignment when ReferenceEquals(assignment.Value, value):
            case ICoalesceAssignmentOperation coalesceAssignment when ReferenceEquals(coalesceAssignment.Value, value):
                return;

            case IReturnOperation:
                if (context.ContainingSymbol is IMethodSymbol method && !ReturnsNew(method))
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.UnmarkedReturn, operation.Syntax.GetLocation(), method.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)));
                }
                return;
        }

        context.ReportDiagnostic(Diagnostic.Create(Rules.UnownedObject, operation.Syntax.GetLocation(), Shown(operation.Syntax)));
    }

    private static bool MakesObject(IOperation operation)
    {
        switch (operation)
        {
            case IObjectCreationOperation creation:
                return creation.Type is { IsReferenceType: true, TypeKind: not TypeKind.TypeParameter };

            case IArrayCreationOperation array:
                // The array of a "params" parameter is CS2X1063, reported at its argument.
                return !(array.IsImplicit && array.Parent is IArgumentOperation { ArgumentKind: ArgumentKind.ParamArray });

            case IDelegateCreationOperation delegateCreation:
                return delegateCreation.Target is IMethodReferenceOperation;

            case IInvocationOperation invocation:
                return ReturnsNew(invocation.TargetMethod);

            case IBinaryOperation binary:
                return IsJoin(binary) || (binary.OperatorMethod != null && ReturnsNew(binary.OperatorMethod));

            // An operator the program declares is a method, and may be marked like one.
            case IUnaryOperation unary:
                return unary.OperatorMethod != null && ReturnsNew(unary.OperatorMethod);

            case IConversionOperation conversion:
                return conversion.OperatorMethod != null && ReturnsNew(conversion.OperatorMethod);

            default:
                return false;
        }
    }

    /// <summary>True for "+" of strings that is computed when the program runs.</summary>
    private static bool IsJoin(IBinaryOperation binary)
    {
        return binary.OperatorKind == BinaryOperatorKind.Add && binary.OperatorMethod == null
            && binary.Type?.SpecialType == SpecialType.System_String && !binary.ConstantValue.HasValue;
    }

    /// <summary>
    /// True when the method, the method it overrides or implements the same way, or the property
    /// it is an accessor of is marked [CS2X.ReturnsNew].
    /// </summary>
    private static bool ReturnsNew(IMethodSymbol method)
    {
        for (IMethodSymbol? current = method.ReducedFrom ?? method; current != null; current = current.OverriddenMethod)
        {
            if (IsMarked(current.OriginalDefinition) || (current.AssociatedSymbol != null && IsMarked(current.AssociatedSymbol.OriginalDefinition))) return true;
        }
        return false;
    }

    private static bool IsMarked(ISymbol symbol)
    {
        foreach (AttributeData attribute in symbol.GetAttributes())
        {
            INamedTypeSymbol? type = attribute.AttributeClass;
            if (type != null && type.Name == ReturnsNewAttribute && type.ContainingNamespace?.Name == ReturnsNewNamespace) return true;
        }
        return false;
    }

    private static string Shown(SyntaxNode syntax)
    {
        string text = syntax.ToString();
        int line = text.IndexOfAny(new[] { '\r', '\n' });
        if (line >= 0) text = text.Substring(0, line).TrimEnd() + " ...";
        return text.Length > 60 ? text.Substring(0, 57) + "..." : text;
    }

    // ---------------------------------------------------------------------------------------------
    // Objects C# and CS2X would make by themselves
    // ---------------------------------------------------------------------------------------------

    /// <summary>An operand of "+" of strings that is no string: C# would make its text, and nothing could free that.</summary>
    private static void JoinedText(OperationAnalysisContext context)
    {
        switch (context.Operation)
        {
            case IBinaryOperation binary when IsJoin(binary):
                CheckOperand(context, binary.LeftOperand);
                CheckOperand(context, binary.RightOperand);
                break;

            case ICompoundAssignmentOperation compound
                when compound.OperatorKind == BinaryOperatorKind.Add && compound.OperatorMethod == null && compound.Target.Type?.SpecialType == SpecialType.System_String:
                CheckOperand(context, compound.Value);
                break;
        }
    }

    private static void CheckOperand(OperationAnalysisContext context, IOperation operand)
    {
        while (operand is IConversionOperation { IsImplicit: true, OperatorMethod: null } conversion) operand = conversion.Operand;
        while (operand is IParenthesizedOperation parenthesized) operand = parenthesized.Operand;
        ITypeSymbol? type = operand.Type;
        if (type == null || type.SpecialType == SpecialType.System_String) return; // null, or a string
        context.ReportDiagnostic(Diagnostic.Create(Rules.HiddenText, operand.Syntax.GetLocation(), type.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)));
    }

    private static void Interpolated(OperationAnalysisContext context)
    {
        if (context.Operation.ConstantValue.HasValue) return;
        context.ReportDiagnostic(Diagnostic.Create(Rules.InterpolatedText, context.Operation.Syntax.GetLocation()));
    }

    private static void ParamsArgument(OperationAnalysisContext context)
    {
        var argument = (IArgumentOperation)context.Operation;
        if (argument.ArgumentKind != ArgumentKind.ParamArray) return;
        ISymbol? called = argument.Parent switch
        {
            IInvocationOperation invocation => invocation.TargetMethod,
            IObjectCreationOperation creation => creation.Constructor,
            IPropertyReferenceOperation property => property.Property,
            _ => null
        };
        SyntaxNode syntax = argument.Parent?.Syntax ?? argument.Syntax;
        context.ReportDiagnostic(Diagnostic.Create(Rules.HiddenArray, syntax.GetLocation(), called?.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat) ?? Shown(syntax)));
    }

    /// <summary>
    /// A local function that uses a variable of the method around it (or "this"): CS2X keeps what
    /// the two share in an object on the heap, which the program has no name for.
    /// </summary>
    private static void LocalFunction(SyntaxNodeAnalysisContext context)
    {
        var function = (LocalFunctionStatementSyntax)context.Node;
        SyntaxNode? body = (SyntaxNode?)function.Body ?? function.ExpressionBody?.Expression;
        if (body == null) return;
        if (context.SemanticModel.GetDeclaredSymbol(function, context.CancellationToken) is not IMethodSymbol symbol) return;

        DataFlowAnalysis? flow = context.SemanticModel.AnalyzeDataFlow(body);
        if (flow == null || !flow.Succeeded) return;
        foreach (ISymbol used in flow.ReadInside.Concat(flow.WrittenInside))
        {
            if (flow.VariablesDeclared.Contains(used)) continue;
            if (SymbolEqualityComparer.Default.Equals(used.ContainingSymbol, symbol)) continue; // its own parameters
            string name = used is IParameterSymbol { IsThis: true } ? "this" : used.Name;
            context.ReportDiagnostic(Diagnostic.Create(Rules.Capture, function.Identifier.GetLocation(), symbol.Name, name));
            return;
        }
    }

    private static void Catch(SyntaxNodeAnalysisContext context)
    {
        var clause = (CatchClauseSyntax)context.Node;
        if (clause.Declaration != null && !clause.Declaration.Identifier.IsKind(SyntaxKind.None)) return;
        context.ReportDiagnostic(Diagnostic.Create(Rules.CatchWithoutVariable, clause.CatchKeyword.GetLocation()));
    }

    /// <summary>
    /// foreach over a collection whose GetEnumerator() returns an object. An array and a string
    /// are index loops in CS2X, and a collection that is a type parameter or an interface has
    /// the enumerator of the type that is passed, which is not known here.
    /// </summary>
    private static void ForEach(SyntaxNodeAnalysisContext context)
    {
        var loop = (CommonForEachStatementSyntax)context.Node;
        ITypeSymbol? collection = context.SemanticModel.GetTypeInfo(loop.Expression, context.CancellationToken).Type;
        if (collection == null || collection.TypeKind is TypeKind.Array or TypeKind.TypeParameter or TypeKind.Interface) return;
        if (collection.SpecialType == SpecialType.System_String) return;

        ForEachStatementInfo info = context.SemanticModel.GetForEachStatementInfo(loop);
        ITypeSymbol? enumerator = info.GetEnumeratorMethod?.ReturnType;
        if (enumerator == null || !enumerator.IsReferenceType) return;
        context.ReportDiagnostic(Diagnostic.Create(Rules.EnumeratorObject, loop.Expression.GetLocation(), enumerator.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)));
    }
}

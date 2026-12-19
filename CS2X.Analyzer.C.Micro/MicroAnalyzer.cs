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
/// a program frees its objects itself, with GC.Free, so every object that is made has an owner:
/// the program, where the object reaches a name the program wrote, or the compiler, which frees
/// an object nothing took once the expression it stands in has been evaluated
/// (IRTemporaryObjects in CS2X.IntermediateSyntax). What would make an object neither of them
/// could free is refused here, when the program is built, in preference to a leak when it runs.
///
/// What makes a new object:
///   - "new" of a class and of an array;
///   - a method group that becomes a delegate;
///   - "+" of strings that is not a constant, and an interpolated string;
///   - a call of a method marked [CS2X.ReturnsNew], which says that the caller owns the result
///     (an operator the program declares is such a method).
///
/// The rules:
///   - a method that returns a new object is marked [CS2X.ReturnsNew] (CS2X1060);
///   - a new object is not what a "switch", a "foreach" or a "using" statement is given
///     directly: the statement uses it after its expression, when the compiler has freed it,
///     and the program has no name to free it by (CS2X1059);
///   - "+=" on a string would leave the old text without a name (CS2X1061);
///   - a local function does not share variables with its method (CS2X1064), there is no
///     catch clause (CS2X1065), and an enumerator is a struct (CS2X1066).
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
        Rules.UnownedObject, Rules.UnmarkedReturn, Rules.JoinedInPlace, Rules.Capture, Rules.Catch, Rules.EnumeratorObject);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterOperationAction(NewObject,
            OperationKind.ObjectCreation, OperationKind.ArrayCreation, OperationKind.DelegateCreation, OperationKind.Invocation, OperationKind.Binary,
            OperationKind.Unary, OperationKind.Conversion, OperationKind.InterpolatedString);
        context.RegisterOperationAction(JoinedInPlace, OperationKind.CompoundAssignment);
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
            case IReturnOperation:
                if (context.ContainingSymbol is IMethodSymbol method && !ReturnsNew(method))
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.UnmarkedReturn, operation.Syntax.GetLocation(), method.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat)));
                }
                return;

            // A statement that goes on using the value of its expression: the compiler frees
            // what nothing took once the expression has been evaluated, which is too early
            // here, and the program has no name for the object.
            case ISwitchOperation:
            case IForEachLoopOperation loop when ReferenceEquals(loop.Collection, value):
            case IUsingOperation usingStatement when ReferenceEquals(usingStatement.Resources, value):
            case ILockOperation:
                context.ReportDiagnostic(Diagnostic.Create(Rules.UnownedObject, operation.Syntax.GetLocation(), Shown(operation.Syntax)));
                return;
        }
    }

    private static bool MakesObject(IOperation operation)
    {
        switch (operation)
        {
            case IObjectCreationOperation creation:
                return creation.Type is { IsReferenceType: true, TypeKind: not TypeKind.TypeParameter };

            case IArrayCreationOperation:
                return true;

            case IInterpolatedStringOperation interpolated:
                return !interpolated.ConstantValue.HasValue;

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

    /// <summary>"text += more": the join is a new string, and the text the variable had is left with no name.</summary>
    private static void JoinedInPlace(OperationAnalysisContext context)
    {
        var compound = (ICompoundAssignmentOperation)context.Operation;
        if (compound.OperatorKind != BinaryOperatorKind.Add || compound.OperatorMethod != null) return;
        if (compound.Target.Type?.SpecialType != SpecialType.System_String) return;
        context.ReportDiagnostic(Diagnostic.Create(Rules.JoinedInPlace, compound.Syntax.GetLocation(), Shown(compound.Target.Syntax)));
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

    /// <summary>
    /// A catch clause. A program without a collector cannot be unwound safely: what the methods
    /// an exception passes had allocated, and what an expression had made before the throw, would
    /// be left. So nothing is caught, and a throw ends the program.
    /// </summary>
    private static void Catch(SyntaxNodeAnalysisContext context)
    {
        var clause = (CatchClauseSyntax)context.Node;
        context.ReportDiagnostic(Diagnostic.Create(Rules.Catch, clause.CatchKeyword.GetLocation()));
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

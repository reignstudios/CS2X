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
/// Enforces the CS2X rule that a value type is not an object. A struct, an enum or a number is
/// never boxed, so it cannot become an "object" (or a System.ValueType or System.Enum), written
/// as a cast or not, and nothing of those types can be cast to or tested for a value type.
/// Equals(object) belongs to classes: on a value it cannot be called. A value type has the
/// methods it declares and does not inherit those of System.Object, with two exceptions that
/// need nothing of an object: ToString() of a struct is the name of its type, and
/// GetHashCode() of an enum is the hash of its number. An enum has no ToString(): the names of
/// its members are not part of a program.
///
/// What C# converts to object only to make text of it is no boxing in CS2X and is allowed: an
/// operand of a string concatenation and a hole of an interpolated string. A value passed for
/// an interface parameter is not boxed either (interfaces are type classes).
///
/// The body of the Equals(object) a value type declares is not looked at. C# code may need the
/// method to exist, but CS2X never compiles it.
///
/// A type parameter without a "struct" constraint is not known here. The compiler reports the
/// same errors for each copy of a generic method that a value type makes.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class BoxingAnalyzer : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(Rules.Boxing, Rules.Unboxing, Rules.ValueEquals, Rules.ValueMember);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterOperationAction(CheckConversion, OperationKind.Conversion);
        context.RegisterOperationAction(CheckIsType, OperationKind.IsType);
        context.RegisterOperationAction(CheckInvocation, OperationKind.Invocation);
        context.RegisterOperationAction(CheckDeconstruction, OperationKind.DeconstructionAssignment);
        context.RegisterOperationAction(CheckForEach, OperationKind.Loop);
    }

    private static string Name(ITypeSymbol type) => type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat);

    /// <summary>True for "bool Equals(object)": the method of System.Object, or an override of it.</summary>
    private static bool IsObjectEquals(IMethodSymbol method)
    {
        return !method.IsStatic && method.Name == "Equals" && method.Parameters.Length == 1
            && method.Parameters[0].Type.SpecialType == SpecialType.System_Object;
    }

    /// <summary>True inside the Equals(object) of a value type, which is never compiled.</summary>
    private static bool IsInsideValueEquals(ISymbol? symbol)
    {
        for (; symbol != null; symbol = symbol.ContainingSymbol)
        {
            if (symbol is IMethodSymbol { MethodKind: MethodKind.Ordinary } method && IsObjectEquals(method) && method.ContainingType?.IsValueType == true) return true;
            if (symbol is INamedTypeSymbol) return false;
        }
        return false;
    }

    /// <summary>A class a value would have to be boxed for: object, System.ValueType, System.Enum, or any other class.</summary>
    private static bool IsObjectType(ITypeSymbol type)
    {
        return type.TypeKind is TypeKind.Class or TypeKind.Dynamic && type.IsReferenceType;
    }

    private static bool IsCallOfValueEquals(IOperation? operation)
    {
        return operation is IInvocationOperation { Instance.Type.IsValueType: true } invocation && IsObjectEquals(invocation.TargetMethod);
    }

    /// <summary>True where C# converts a value to object only to make text of it.</summary>
    private static bool IsTextOperand(IConversionOperation conversion)
    {
        IOperation? parent = conversion.Parent;
        while (parent is IParenthesizedOperation) parent = parent.Parent;
        return parent switch
        {
            IBinaryOperation binary => binary.OperatorKind == BinaryOperatorKind.Add && binary.Type?.SpecialType == SpecialType.System_String,
            ICompoundAssignmentOperation compound => compound.OperatorKind == BinaryOperatorKind.Add && compound.Type?.SpecialType == SpecialType.System_String,
            IInterpolationOperation => true,
            _ => false
        };
    }

    private static void CheckConversion(OperationAnalysisContext context)
    {
        var conversion = (IConversionOperation)context.Operation;
        if (conversion.OperatorMethod != null) return;
        ITypeSymbol? from = conversion.Operand.Type;
        ITypeSymbol? to = conversion.Type;
        if (from == null || to == null || from.TypeKind == TypeKind.Error || to.TypeKind == TypeKind.Error) return;
        if (IsInsideValueEquals(context.ContainingSymbol)) return;

        if (from.IsValueType && IsObjectType(to))
        {
            if (IsTextOperand(conversion))
            {
                // The text of a value is its ToString().
                if (MissingMember(from, "ToString") is { } advice)
                {
                    context.ReportDiagnostic(Diagnostic.Create(Rules.ValueMember, conversion.Syntax.GetLocation(), Name(from), "ToString", advice));
                }
                return;
            }
            // The call itself is reported, once.
            if (conversion.Parent is IArgumentOperation argument && IsCallOfValueEquals(argument.Parent)) return;
            context.ReportDiagnostic(Diagnostic.Create(Rules.Boxing, conversion.Syntax.GetLocation(), Name(from), Name(to)));
        }
        else if (to.IsValueType && IsObjectType(from))
        {
            context.ReportDiagnostic(Diagnostic.Create(Rules.Unboxing, conversion.Syntax.GetLocation(), Name(from), Name(to)));
        }
    }

    private static void CheckIsType(OperationAnalysisContext context)
    {
        var test = (IIsTypeOperation)context.Operation;
        ITypeSymbol? from = test.ValueOperand.Type;
        ITypeSymbol? to = test.TypeOperand;
        if (from == null || to == null || !to.IsValueType || !IsObjectType(from)) return;
        if (IsInsideValueEquals(context.ContainingSymbol)) return;
        context.ReportDiagnostic(Diagnostic.Create(Rules.Unboxing, test.Syntax.GetLocation(), Name(from), Name(to)));
    }

    /// <summary>
    /// "(any, name) = pair": each element is converted to its target, and C# keeps those
    /// conversions out of the operation tree unless the value is written as a tuple.
    /// </summary>
    private static void CheckDeconstruction(OperationAnalysisContext context)
    {
        var assignment = (IDeconstructionAssignmentOperation)context.Operation;
        if (IsInsideValueEquals(context.ContainingSymbol)) return;
        CheckElements(context, assignment.Target, assignment.Value, assignment.Value.Type);
    }

    private static void CheckElements(OperationAnalysisContext context, IOperation target, IOperation? value, ITypeSymbol? valueType)
    {
        while (true)
        {
            if (target is IParenthesizedOperation parenthesized) target = parenthesized.Operand;
            else if (target is IDeclarationExpressionOperation declaration) target = declaration.Expression;
            else break;
        }
        while (value is IParenthesizedOperation or IConversionOperation { OperatorMethod: null, Operand: ITupleOperation })
        {
            value = value is IParenthesizedOperation inner ? inner.Operand : ((IConversionOperation)value).Operand;
        }

        if (target is ITupleOperation targets)
        {
            if (value is ITupleOperation values && values.Elements.Length == targets.Elements.Length)
            {
                for (int i = 0; i < targets.Elements.Length; i++) CheckElements(context, targets.Elements[i], values.Elements[i], values.Elements[i].Type);
            }
            else if (valueType is INamedTypeSymbol { IsTupleType: true } tuple && tuple.TupleElements.Length == targets.Elements.Length)
            {
                for (int i = 0; i < targets.Elements.Length; i++) CheckElements(context, targets.Elements[i], null, tuple.TupleElements[i].Type);
            }
            return;
        }

        // An element written in a tuple carries its conversion, which is reported as one.
        if (value != null || valueType == null || target.Type is not { } to) return;
        if (valueType.IsValueType && IsObjectType(to))
        {
            context.ReportDiagnostic(Diagnostic.Create(Rules.Boxing, target.Syntax.GetLocation(), Name(valueType), Name(to)));
        }
    }

    /// <summary>"foreach (object item in numbers)": the element is converted to the type of the loop variable.</summary>
    private static void CheckForEach(OperationAnalysisContext context)
    {
        if (context.Operation is not IForEachLoopOperation loop || loop.Syntax is not ForEachStatementSyntax syntax) return;
        if (IsInsideValueEquals(context.ContainingSymbol)) return;
        // The characters of a string are read as characters, whatever C# makes of its enumerator.
        IOperation collection = loop.Collection;
        while (collection is IConversionOperation { OperatorMethod: null } converted) collection = converted.Operand;
        if (collection.Type?.SpecialType == SpecialType.System_String) return;
        ITypeSymbol? from = loop.SemanticModel?.GetForEachStatementInfo(syntax).ElementType;
        ITypeSymbol? to = loop.Locals.Length == 1 ? loop.Locals[0].Type : null;
        if (from == null || to == null) return;
        if (from.IsValueType && IsObjectType(to))
        {
            context.ReportDiagnostic(Diagnostic.Create(Rules.Boxing, syntax.Type.GetLocation(), Name(from), Name(to)));
        }
        else if (to.IsValueType && IsObjectType(from))
        {
            context.ReportDiagnostic(Diagnostic.Create(Rules.Unboxing, syntax.Type.GetLocation(), Name(from), Name(to)));
        }
    }

    private static void CheckInvocation(OperationAnalysisContext context)
    {
        var invocation = (IInvocationOperation)context.Operation;
        if (IsInsideValueEquals(context.ContainingSymbol)) return;
        if (IsCallOfValueEquals(invocation))
        {
            context.ReportDiagnostic(Diagnostic.Create(Rules.ValueEquals, invocation.Syntax.GetLocation(), Name(invocation.Instance!.Type!)));
            return;
        }

        // "value.GetHashCode()", "day.ToString()": a method of System.Object the value type does not declare.
        IMethodSymbol target = invocation.TargetMethod;
        if (target.IsStatic || target.Parameters.Length != 0 || invocation.Instance?.Type is not { IsValueType: true } receiver) return;
        if (target.ContainingType?.TypeKind != TypeKind.Class || target.Name is not ("ToString" or "GetHashCode")) return;
        if (MissingMember(receiver, target.Name) is { } advice)
        {
            context.ReportDiagnostic(Diagnostic.Create(Rules.ValueMember, invocation.Syntax.GetLocation(), Name(receiver), target.Name, advice));
        }
    }

    /// <summary>
    /// What to do instead where a value type lacks ToString() or GetHashCode() of System.Object,
    /// or null where it has the method: it declares it, or it is one of the two a value type
    /// has without declaring it.
    /// </summary>
    private static string? MissingMember(ITypeSymbol type, string name)
    {
        if (type.TypeKind == TypeKind.TypeParameter) return null;
        if (type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable) return MissingMember(nullable.TypeArguments[0], name);
        if (type.TypeKind == TypeKind.Enum) return name == "ToString" ? "an enum has no names in a program, convert the value to its number" : null;
        if (name == "ToString") return null;
        foreach (ISymbol member in type.GetMembers(name))
        {
            if (member is IMethodSymbol { IsStatic: false, Parameters.Length: 0 }) return null;
        }
        return "declare the method in the type";
    }
}

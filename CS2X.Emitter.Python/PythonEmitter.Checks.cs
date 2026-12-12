using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.Python;

// What a check option of the build adds, and arrays.
//
// Python fails where C# fails for most of what the options check (an attribute of None, an
// index past the end of a list), but with its own errors, which no catch clause of C# sees,
// and not for all of it (a negative index counts from the end of a list). So a build with an
// option tests what the option names itself, before the operation, and raises the exception
// of C# through CS2X.RuntimeHooks. A build without options has none of these tests: its code
// is the plain operation.
public sealed partial class PythonEmitter
{
    /// <summary>True when the program asks whether an object is an array of some type: only then does an array say what it is an array of.</summary>
    private bool _tagsArrays;

    private void FindArrayTests()
    {
        foreach (IRMethod method in _program.AllMethods)
        {
            if (method.Body == null) continue;
            foreach (IRExpression expression in IRWalk.AllExpressions(method.Body))
            {
                IRType? tested = expression switch
                {
                    IRIsInstance isInstance => isInstance.TargetType,
                    IRAsInstance asInstance => asInstance.Type,
                    IRCast { Kind: IRCastKind.Downcast } cast when _options.CastChecks => cast.Type,
                    _ => null
                };

                // Array.Copy of a build with argument checks refuses two arrays of different types.
                bool copies = _options.ArgumentChecks && expression is IRCall { Method: { IsExtern: true } called }
                    && NativeText(called).StartsWith("cs2x_array_copy", StringComparison.Ordinal);
                if (copies || tested is { Kind: IRTypeKind.Array })
                {
                    _tagsArrays = true;
                    return;
                }
            }
        }
    }

    /// <summary>The class the arrays of a type are instances of, in a program that tests for array types; null in any other program.</summary>
    private string? ArrayClass(IRType type) => _tagsArrays ? _names.Type(type) : null;

    /// <summary>
    /// An array is a list. In a program that tests for array types it is an object of a class
    /// that derives from list, one for each array type; an array of a class derives from the
    /// array of its base class, as C# takes one for the other.
    /// </summary>
    private void WriteArrayClass(PythonWriter w, IRType type)
    {
        if (!_tagsArrays) return;
        string parent = WiderArray(_program.Types, type) is { } wider ? _names.Type(wider) : "list";
        w.Open($"class {_names.Type(type)}({parent})");
        w.Line("__slots__ = ()");
        w.Line("cs2x_name = " + StringLiteral(type.FullName));
        w.Close();
    }

    /// <summary>The array type of the program that an array of a class is also an instance of: the array of the nearest base class that has one.</summary>
    private static IRType? WiderArray(IReadOnlyList<IRType> types, IRType array)
    {
        if (array.ElementType is not { IsReferenceType: true } element) return null;
        for (IRType? ancestor = element.BaseType; ancestor != null; ancestor = ancestor.BaseType)
        {
            foreach (IRType other in types)
            {
                if (other.Kind == IRTypeKind.Array && ReferenceEquals(other.ElementType, ancestor)) return other;
            }
        }
        return null;
    }

    private Py TaggedArray(IRType type, Py list)
    {
        return _tagsArrays ? Atom($"{_names.Type(type)}({list.Text})") : list;
    }

    /// <summary>The length of a new array.</summary>
    private Py ArrayLength(IRExpression length, PBlock pre)
    {
        Py value = Expr(length, pre);
        if (!_options.BoundsChecks || length is IRLiteral) return value;
        return Atom($"cs2x_new_length({value.Text})");
    }

    /// <summary>True when a build with null checks has to test the reference: it can be null.</summary>
    private bool NeedsNullCheck(IRExpression instance)
    {
        if (!_options.NullChecks || !instance.Type.IsReferenceType) return false;
        switch (instance)
        {
            case IRThis:
            case IRNewObject:
            case IRNewArray:
            case IRDelegateCreation:
            case IRLiteral { Value: not null }:
            case IRCast { Kind: IRCastKind.Box }:
                return false;
            case IRCast { Kind: IRCastKind.Upcast } cast:
                return NeedsNullCheck(cast.Operand);
            case IRLocalReference local:
                // The closure environment of a method is created before anything else runs.
                return !(local.Local.IsTemporary && local.Local.Type.FullName.Contains("$Closure", StringComparison.Ordinal));
            case IRSequence sequence:
                return NeedsNullCheck(sequence.Value);
            default:
                return true;
        }
    }

    /// <summary>A value the evaluation of which cannot fail and changes nothing: where it stands relative to a check cannot be seen.</summary>
    private static bool IsTrivial(IRExpression expression)
    {
        switch (expression)
        {
            case IRLiteral:
            case IRLocalReference:
            case IRParameterReference:
            case IRThis:
                return true;
            case IRDefault:
                return expression.Type.Kind != IRTypeKind.Struct;
            case IRCast { Kind: IRCastKind.Numeric or IRCastKind.Upcast } cast:
                return IsTrivial(cast.Operand);
            default:
                return false;
        }
    }

    /// <summary>The value of a reference that is used at once, with the null check the build has for it.</summary>
    private Py NotNull(IRExpression instance, PBlock pre)
    {
        Py value = Expr(instance, pre);
        return NeedsNullCheck(instance) ? Atom($"cs2x_not_null({value.Text})") : value;
    }

    /// <summary>True when the access to an element of the array tests the array, the index or both.</summary>
    private bool ElementChecks(IRExpression array) => _options.BoundsChecks || NeedsNullCheck(array);

    /// <summary>
    /// An element of an array, as something that can be read and stored into. In a build that
    /// checks it, the index passes through a function that takes the array as well: it runs
    /// when the array and the index have their values, as the checks of C# do.
    /// </summary>
    private Py Element(Operands operands, int array, int index)
    {
        bool nulls = operands.Source(array) is { } source && NeedsNullCheck(source);
        if (_options.BoundsChecks || nulls)
        {
            Py list = operands.Name(array);
            string check = !_options.BoundsChecks ? "cs2x_index_nn" : nulls ? "cs2x_element_nn" : "cs2x_element";
            return new Py($"{list.Text}[{check}({list.Text}, {operands[index].Text})]", PrecAtom);
        }
        return new Py($"{P(operands[array], PrecAtom)}[{operands[index].Text}]", PrecAtom);
    }

    private Py Downcast(IRCast cast, PBlock pre)
    {
        Py value = Expr(cast.Operand, pre);
        if (!_options.CastChecks || ReferenceEquals(cast.Type, _program.ObjectType)) return value;
        if (cast.Type.Kind == IRTypeKind.Delegate || _delegateBases.Contains(cast.Type)) return Atom($"cs2x_cast_delegate({value.Text})");
        return Atom($"cs2x_cast({value.Text}, {TestClass(cast.Type)})");
    }

    private Py Unbox(IRCast cast, PBlock pre)
    {
        Py value = Expr(cast.Operand, pre);
        if (_options.CastChecks) value = Atom($"{(_options.NullChecks ? "cs2x_unbox" : "cs2x_unbox_cast")}({value.Text}, {_names.Type(cast.Type)})");
        else if (NeedsNullCheck(cast.Operand)) value = Atom($"cs2x_not_null({value.Text})");
        if (cast.Type.Kind == IRTypeKind.Struct) return value;
        return new Py($"{P(value, PrecAtom)}.v", PrecAtom);
    }

    /// <summary>What "throw" raises.</summary>
    private string Thrown(IRExpression value, PBlock block)
    {
        return NotNull(value, block).Text;
    }

    /// <summary>What a method tests when it is entered, in a build with a check option.</summary>
    private void WriteEntryChecks(IRMethod method, PBlock body)
    {
        // A method that is a function of the file takes its object as an argument, and nothing
        // looked into the object to find it: the test of a call of C#, which comes after the arguments.
        if (_options.NullChecks && method.HasThis && method.Kind == IRMethodKind.Ordinary && method.DeclaringType.IsReferenceType)
        {
            body.Add("if self is None: cs2x_throw_null_reference()");
        }
    }
}

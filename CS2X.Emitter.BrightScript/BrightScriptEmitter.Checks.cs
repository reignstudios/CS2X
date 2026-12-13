using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.BrightScript;

// What a check option of the build adds, and arrays.
//
// BrightScript does not fail where C# fails for most of what the options check: an element past
// the end of an array reads as invalid and a store there makes the array longer, a division
// of integers by zero gives a number. A member of a null reference is an error of BrightScript
// that no catch clause of C# sees. So a build with an option tests what the option names
// itself, before the operation, and throws the exception of C# through CS2X.RuntimeHooks. A
// build without options has none of these tests: its code is the plain operation.
public sealed partial class BrightScriptEmitter
{
    /// <summary>The length of a new array.</summary>
    private Brs ArrayLength(IRExpression length, PBlock pre)
    {
        Brs value = Expr(length, pre);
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
    private Brs NotNull(IRExpression instance, PBlock pre)
    {
        Brs value = Expr(instance, pre);
        return NeedsNullCheck(instance) ? Atom($"cs2x_not_null({value.Text})") : value;
    }

    /// <summary>True when the access to an element of the array tests the array, the index or both.</summary>
    private bool ElementChecks(IRExpression array) => _options.BoundsChecks || NeedsNullCheck(array);

    /// <summary>
    /// An element of an array, as something that can be read and stored into. In a build that
    /// checks the index, the index passes through a function that takes the array as well: it
    /// runs when the array and the index have their values, as the checks of C# do. In a build
    /// that tests the array for null, the array passes through the function that tests it,
    /// because BrightScript fails on an array that is invalid before it looks at the index;
    /// the index has its value by then, as in C#.
    /// </summary>
    private Brs Element(Operands operands, int array, int index)
    {
        bool nulls = operands.Source(array) is { } source && NeedsNullCheck(source);
        if (nulls)
        {
            Brs list = operands.Name(array);
            Brs at = operands.Name(index);
            return new Brs(_options.BoundsChecks ? $"cs2x_array_at({list.Text}, {at.Text})[{at.Text}]" : $"cs2x_not_null({list.Text})[{at.Text}]", PrecAtom);
        }
        if (_options.BoundsChecks)
        {
            Brs list = operands.Name(array);
            return new Brs($"{list.Text}[cs2x_element({list.Text}, {operands[index].Text})]", PrecAtom);
        }
        return new Brs($"{P(operands[array], PrecAtom)}[{operands[index].Text}]", PrecAtom);
    }

    /// <summary>
    /// A cast to a derived type. BrightScript has no types to cast between: the value is the
    /// same object. A build with cast checks tests it. An array of BrightScript does not say
    /// what it is an array of, so a cast to an array type tests that the object is an array.
    /// </summary>
    private Brs Downcast(IRCast cast, PBlock pre)
    {
        Brs value = Expr(cast.Operand, pre);
        if (!_options.CastChecks || ReferenceEquals(cast.Type, _program.ObjectType)) return value;
        if (IsString(cast.Type)) return Atom($"cs2x_cast_string({value.Text})");
        if (IsDelegate(cast.Type)) return Atom($"cs2x_cast_delegate({value.Text})");
        if (cast.Type.Kind == IRTypeKind.Array) return Atom($"cs2x_cast_array({value.Text})");
        return Atom($"cs2x_cast({value.Text}, \"{_names.TypeKey(cast.Type)}\")");
    }

    /// <summary>What "throw" throws: an associative array that has the exception (Exceptions, BrightScriptEmitter.Statements.cs).</summary>
    private string Thrown(IRExpression value, PBlock block)
    {
        return $"{{ex: {NotNull(value, block).Text}}}";
    }

    /// <summary>What a method tests when it is entered, in a build with a check option.</summary>
    private void WriteEntryChecks(IRMethod method, PBlock body)
    {
        // A method that is a function of the file takes its object as an argument, and nothing
        // looked into the object to find it: the test of a call of C#, which comes after the arguments.
        if (_options.NullChecks && method.HasThis && method.Kind == IRMethodKind.Ordinary && method.DeclaringType.IsReferenceType)
        {
            var test = new PIf("self = invalid");
            test.Then.Add("cs2x_throw_null_reference()");
            body.Add(test);
        }
    }
}

using System.Globalization;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.JS;

// The run-time checks of the build options (--null-checks, --bounds-checks, --cast-checks,
// --arithmetic-checks). A default build has none of this: no helper is written and no
// expression changes. What a check would have caught is then whatever JavaScript does (a
// TypeError of the engine for a null reference, undefined for an index out of range).
//
// A failed check raises the C# exception through CS2X.RuntimeHooks, as on the C target. The
// functions that do it have the names of the C runtime (cs2x_throw_null_reference and the
// others), because the runtime file calls them too, from the routines that validate their
// arguments.
//
// When a check fails is specified by C#, and the emitted code follows it:
//
//   * A store to a field of an object or to an array element, and a call on an object,
//     evaluate the value and the arguments first and fail afterwards. The object is therefore
//     tested after them: by a helper that takes the object and passes the last argument
//     through ($nc), or after the operands were put in temporaries.
//   * Everything that reads through the reference first fails at once: reading a field or an
//     element, compound assignment and increment, a location passed by reference, anything
//     reached through a struct in a field or an element.
public sealed partial class JSEmitter
{
    private const string ThrowNullReference = "cs2x_throw_null_reference";
    private const string ThrowIndexOutOfRange = "cs2x_throw_index_out_of_range";
    private const string ThrowInvalidCast = "cs2x_throw_invalid_cast";
    private const string ThrowDivideByZero = "cs2x_throw_divide_by_zero";
    private const string ThrowOverflow = "cs2x_throw_overflow";

    /// <summary>The hooks of the core library that raise the exception of a failed check, and the function each is called through.</summary>
    private static readonly (string Hook, string Function)[] CheckFailures =
    {
        ("ThrowNullReference", ThrowNullReference),
        ("ThrowIndexOutOfRange", ThrowIndexOutOfRange),
        ("ThrowInvalidCast", ThrowInvalidCast),
        ("ThrowDivideByZero", ThrowDivideByZero),
        ("ThrowOverflow", ThrowOverflow)
    };

    private static IEnumerable<string> CheckHooks => CheckFailures.Select(failure => failure.Hook);

    /// <summary>The functions that raise the exception of a failed check: one for each hook the build has.</summary>
    private void GenerateCheckFailures()
    {
        foreach ((string hookName, string function) in CheckFailures)
        {
            if (!_program.RuntimeHooks.TryGetValue(hookName, out IRMethod? hook) || !HasBody(hook)) continue;
            _helpers.Comment("A failed check: " + hook.DisplayName);
            _helpers.Open($"function {function}()");
            _helpers.Line($"{_names.Method(hook)}();");
            _helpers.Close();
            _helpers.Line();
        }
    }

    private string Helper(string name, string comment, string parameters, params string[] lines)
    {
        if (_helperNames.Add(name))
        {
            _helpers.Comment(comment);
            _helpers.Open($"function {name}({parameters})");
            foreach (string line in lines)
            {
                if (line.Length > 0) _helpers.Line(line);
            }
            _helpers.Close();
            _helpers.Line();
        }
        return name;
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

    /// <summary>The object, or the exception of a null reference.</summary>
    private string NotNullHelper => Helper("$nn", "The object, when it is not null.", "o",
        $"if (o === null) {ThrowNullReference}();",
        "return o;");

    /// <summary>The second argument, after the test of the first: a null check that comes after the arguments of a call.</summary>
    private string NotNullThenHelper => Helper("$nc", "The value, when the object is not null: the check of a call, made after its arguments.", "o, v",
        $"if (o === null) {ThrowNullReference}();",
        "return v;");

    /// <summary>The value of a reference that is used at once, with the null check the build has for it.</summary>
    private string NotNull(IRExpression instance)
    {
        string text = Val(instance);
        return NeedsNullCheck(instance) ? $"{NotNullHelper}({Unwrap(text)})" : text;
    }

    /// <summary>True when the access to an element tests the array, the index or both.</summary>
    private bool ElementChecks(IRArrayElement element) => _options.BoundsChecks || NeedsNullCheck(element.Array);

    /// <summary>The index of an element, after the checks of the build: the array is not null, the index is in range.</summary>
    private string IndexHelper => Helper("$ix", "The index of an array element, when the array has it.", "a, i",
        _options.NullChecks ? $"if (a === null) {ThrowNullReference}();" : "",
        _options.BoundsChecks ? $"if (i < 0 || i >= a.length) {ThrowIndexOutOfRange}();" : "",
        "return i;");

    /// <summary>
    /// The same for an array of long or ulong, which has two numbers for each element: the
    /// place of the low half of the element, after the checks.
    /// </summary>
    private string WideIndexHelper => Helper("$ixw", "The place of an element in an array of long or ulong, when the array has it.", "a, i",
        _options.NullChecks ? $"if (a === null) {ThrowNullReference}();" : "",
        _options.BoundsChecks ? $"if (i < 0 || i >= a.length >> 1) {ThrowIndexOutOfRange}();" : "",
        "return i << 1;");

    /// <summary>A checked element, from the text of the array (which is written twice) and of the index.</summary>
    private string CheckedElement(string array, string arrayAgain, string index)
    {
        return $"{array}[{IndexHelper}({Unwrap(arrayAgain)}, {index})]";
    }

    /// <summary>The length of a new array: not negative, in a build with bounds checks.</summary>
    private string ArrayLength(IRExpression length)
    {
        string text = Index(length);
        if (!_options.BoundsChecks || (length is IRLiteral { Value: not null } literal && ToInt64(literal.Value) >= 0)) return text;
        string helper = Helper("$len", "The length of a new array, when it is not negative.", "n",
            $"if (n < 0) {ThrowOverflow}();",
            "return n;");
        return $"{helper}({text})";
    }

    /// <summary>A value the evaluation of which cannot fail and changes nothing: where it stands relative to a check cannot be seen.</summary>
    private static bool IsTrivial(IRExpression expression)
    {
        switch (expression)
        {
            case IRLiteral:
            case IRDefault:
            case IRLocalReference:
            case IRParameterReference:
            case IRThis:
                return true;
            case IRCast { Kind: IRCastKind.Numeric or IRCastKind.Upcast } cast:
                return IsTrivial(cast.Operand);
            default:
                return false;
        }
    }

    /// <summary>
    /// A store to a field of an object or to an array element in a build that checks it. C#
    /// evaluates the object, the index and the value, and only then tests the object and the
    /// index. Returns null for any other store.
    /// </summary>
    private string? CheckedStore(IRAssignment assignment)
    {
        IRExpression value = assignment.Value;
        bool tested = StripSequences(assignment.Target) switch
        {
            IRFieldAccess { Instance: { } owner } => NeedsNullCheck(owner),
            IRArrayElement element => ElementChecks(element),
            _ => false
        };
        if (!tested || IsTrivial(value)) return null;

        var pre = new List<string>();
        IRExpression target = assignment.Target;
        while (target is IRSequence sequence)
        {
            foreach (IRExpression effect in sequence.Effects) AddEffect(effect, pre);
            target = sequence.Value;
        }

        string place;
        switch (target)
        {
            case IRFieldAccess { Instance: { } instance } access when NeedsNullCheck(instance):
                {
                    string owner = StableValue(instance, pre, value);
                    place = $"{NotNullHelper}({Unwrap(owner)}).{_names.Field(access.Field)}";
                    break;
                }

            case IRArrayElement element when ElementChecks(element):
                {
                    string array;
                    if (IsStable(element.Array, element.Index) && IsStable(element.Array, value))
                    {
                        array = Val(element.Array);
                    }
                    else
                    {
                        array = NewTemporary();
                        pre.Add($"{array} = {Unwrap(Val(element.Array))}");
                    }
                    place = CheckedElement(array, array, StableIndex(element.Index, pre, value));
                    break;
                }

            default:
                return null;
        }

        // The value is evaluated before the place is touched.
        string stored = NewTemporary();
        int at = pre.Count;
        string valueText = Unwrap(Val(value));
        pre.Insert(at, $"{stored} = {valueText}");
        if (assignment.Type.Kind == IRTypeKind.Struct) return Comma(pre, $"{_names.Copy(assignment.Type)}({place}, {stored})");
        return Comma(pre, $"({place} = {stored})");
    }

    /// <summary>An index that is used after <paramref name="between"/> is evaluated: in a temporary when that can change it.</summary>
    private string StableIndex(IRExpression index, List<string> pre, IRExpression? between)
    {
        if (IsStable(index, between)) return Index(index);
        string temporary = NewTemporary();
        pre.Add($"{temporary} = {Index(index)}");
        return temporary;
    }

    /// <summary>
    /// <see cref="CheckedStore"/> for a 64-bit value: the object, the index and the value are
    /// evaluated, then the object and the index are tested, then the two halves are stored.
    /// Returns null for any other store.
    /// </summary>
    private Pair? WideCheckedStore(IRAssignment assignment, List<string> pre, bool valueUsed)
    {
        IRExpression value = assignment.Value;
        bool tested = StripSequences(assignment.Target) switch
        {
            IRFieldAccess { Instance: { } owner } => NeedsNullCheck(owner),
            IRArrayElement element => ElementChecks(element),
            _ => false
        };
        if (!tested || IsTrivial(value)) return null;

        IRExpression target = assignment.Target;
        while (target is IRSequence sequence)
        {
            foreach (IRExpression effect in sequence.Effects) AddEffect(effect, pre);
            target = sequence.Value;
        }

        switch (target)
        {
            case IRFieldAccess { Instance: { } instance } access when NeedsNullCheck(instance):
                {
                    string owner = NewTemporary();
                    pre.Add($"{owner} = {Unwrap(Val(instance))}");
                    Pair pair = Hold(ToWide(value, assignment.Type, pre), pre);
                    string member = _names.Field(access.Field);
                    pre.Add($"{NotNullHelper}({owner}).{member} = {pair.Lo}");
                    pre.Add($"{owner}.{High(member)} = {pair.Hi}");
                    return pair;
                }

            case IRArrayElement element when ElementChecks(element):
                {
                    string array = NewTemporary();
                    pre.Add($"{array} = {Unwrap(Val(element.Array))}");
                    string index = StableIndex(element.Index, pre, value);
                    Pair pair = Hold(ToWide(value, assignment.Type, pre), pre);
                    string place = NewTemporary();
                    pre.Add($"{place} = {WideIndexHelper}({array}, {index})");
                    pre.Add($"{array}[{place}] = {pair.Lo}");
                    pre.Add($"{array}[{place} + 1] = {pair.Hi}");
                    return pair;
                }

            default:
                return null;
        }
    }

    /// <summary>
    /// The receiver of a call that is tested after the arguments: the parts of the call are
    /// the receiver and the arguments, and the last one passes through the test.
    /// </summary>
    private void CheckReceiverLast(IRExpression receiver, IReadOnlyList<IRExpression> arguments, List<string> parts, int receiverPart)
    {
        if (parts.Count == receiverPart + 1)
        {
            parts[receiverPart] = $"{NotNullHelper}({parts[receiverPart]})";
            return;
        }

        string tested = parts[receiverPart];
        if (!IsStable(receiver, null) || !arguments.All(argument => IsStable(receiver, argument)))
        {
            string temporary = NewTemporary();
            parts[receiverPart] = $"{temporary} = {tested}";
            tested = temporary;
        }
        parts[^1] = $"{NotNullThenHelper}({tested}, {parts[^1]})";
    }

    /// <summary>A virtual call through the object, with the null check after the arguments: a function that tests and calls.</summary>
    private string CheckedVirtualHelper(IRMethod method)
    {
        string slot = SlotName(method);
        var parameters = new List<string> { "o" };
        for (int i = 0; i < JSParameterCount(method.SlotMethod ?? method); i++) parameters.Add("a" + i.ToString(CultureInfo.InvariantCulture));
        string arguments = string.Join(", ", parameters);
        return Helper(slot + "$nn", $"{(method.SlotMethod ?? method).DisplayName}, called on an object that may be null", arguments,
            $"if (o === null) {ThrowNullReference}();",
            $"return o.{slot}({arguments});");
    }

    /// <summary>A cast to a class in a build with cast checks: null passes, an object of another class does not.</summary>
    private string CheckedCast(IRCast cast)
    {
        IRExpression operand = cast.Operand;
        string value = Val(operand);
        if (IRAnalysis.IsRepeatable(operand)) return $"((({value} === null) || {TypeTest(value, cast.Type)}) ? {value} : {ThrowInvalidCast}())";
        string temporary = NewTemporary();
        return $"(((({temporary} = {Unwrap(value)}) === null) || {TypeTest(temporary, cast.Type)}) ? {temporary} : {ThrowInvalidCast}())";
    }

    /// <summary>
    /// Unboxing: the box the value is in ("v", and "v$hi" for a long or ulong), after the checks
    /// of the build (the box is not null, and is one of the type).
    /// </summary>
    private string UnboxedFrom(IRCast cast)
    {
        IRExpression operand = cast.Operand;
        if (!_options.CastChecks) return NotNull(operand);

        string failed = Helper("$ub", "Unboxing what is not a box of the type.", "o",
            _options.NullChecks ? $"if (o === null) {ThrowNullReference}();" : "",
            $"{ThrowInvalidCast}();");
        string value = Val(operand);
        if (IRAnalysis.IsRepeatable(operand)) return $"({TypeTest(value, cast.Type)} ? {value} : {failed}({Unwrap(value)}))";
        string temporary = NewTemporary();
        return $"({TypeTest($"({temporary} = {Unwrap(value)})", cast.Type)} ? {temporary} : {failed}({temporary}))";
    }

    /// <summary>
    /// Integer division and remainder in a build with arithmetic checks: a function that tests
    /// the divisor. Returns null where nothing has to be tested (not an integer, or a constant
    /// divisor other than 0 and -1).
    /// </summary>
    private string? CheckedDivision(bool divide, IRPrimitive primitive, string left, string right, IRExpression? rightExpression)
    {
        if (!_options.ArithmeticChecks || IsReal(primitive)) return null;
        if (rightExpression is IRLiteral { Value: not null } divisor && ToInt64(divisor.Value) is not (0 or -1)) return null;

        string kind;
        string[] lines;
        switch (primitive)
        {
            case IRPrimitive.UInt32:
                kind = "u32";
                lines = new[] { $"if (b === 0) {ThrowDivideByZero}();", divide ? "return (a / b) >>> 0;" : "return (a % b) >>> 0;" };
                break;
            default:
                kind = "i32";
                lines = new[]
                {
                    $"if (b === 0) {ThrowDivideByZero}();",
                    divide ? $"if (b === -1 && a === -2147483648) {ThrowOverflow}();" : "",
                    divide ? "return (a / b) | 0;" : "return (a % b) | 0;"
                };
                break;
        }

        string helper = Helper((divide ? "$div_" : "$rem_") + kind, $"{(divide ? "Division" : "Remainder")} with the checks of --arithmetic-checks.", "a, b", lines);
        string call = $"{helper}({Unwrap(left)}, {Unwrap(right)})";
        return primitive is IRPrimitive.Int32 or IRPrimitive.UInt32 ? call : Fit(primitive, call);
    }

    /// <summary>
    /// The same for long and ulong: a function that tests the halves of the divisor and then
    /// calls the function of the runtime file that divides. Its result is that function's (the
    /// low half, and the high half in cs2x_hi).
    /// </summary>
    private string CheckedWideDivision(bool divide, bool signed, string function)
    {
        return Helper((divide ? "$div_" : "$rem_") + (signed ? "i64" : "u64"), $"{(divide ? "Division" : "Remainder")} with the checks of --arithmetic-checks.", "alo, ahi, blo, bhi",
            $"if ((blo | bhi) === 0) {ThrowDivideByZero}();",
            divide && signed ? $"if ((blo & bhi) === -1 && alo === 0 && ahi === -2147483648) {ThrowOverflow}();" : "",
            $"return {function}(alo, ahi, blo, bhi);");
    }
}

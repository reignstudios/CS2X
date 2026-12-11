using System.Globalization;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.JS;

// -------------------------------------------------------------------------------------------------
// long and ulong: two numbers
//
// A 64-bit integer is its low and its high 32 bits, each a signed 32-bit integer ("x | 0"), for
// ulong too: the same bits. No object is made for a value, and nothing of it needs BigInt.
//
//   a local or a parameter     two variables: x and x$hi
//   a field, a static field    two fields: f and f$hi
//   an array element           two elements of an Int32Array that has two for each element of
//                              the C# array: a[2 * i] and a[2 * i + 1] (cs2x_runtime.js, "Arrays")
//   a boxed value              the fields v and v$hi of the box
//   an argument                two arguments, the low half first
//   by reference               an object and two keys: (owner, "f", "f$hi"), (array, 2 * i, 2 * i + 1),
//                              (holder, "v", "v$hi")
//   a result                   the function returns the low half and leaves the high half in
//                              cs2x_hi, a variable of the runtime file. The caller reads it
//                              before it calls anything else.
//
// An expression of such a type is not one JavaScript expression, so Val does not take it. Wide
// does: it gives the two halves as text (a Pair) and adds what has to happen first to a list,
// in the order C# evaluates. The list becomes the left part of a comma expression, or a
// statement each.
//
// What holds for the two texts of a Pair, once the list has been evaluated:
//
//   * Neither has an effect, so each can be written more than once and in any order.
//   * The text of the low half reads no high half of a 64-bit variable, and the text of the
//     high half no low half. So a store may write the low half and then evaluate the high
//     half, also when the value is made of the variable it is stored in (x = x & y). An
//     operation that mixes the halves (+, -, a shift, anything the runtime computes) puts its
//     result into temporaries.
//   * "Fixed": both are constants or temporaries nothing else writes. Any other pair reads
//     variables, fields or elements, and is used before something can change them, or is put
//     into temporaries first (Operand).
//
// Performance: the halves stay in variables of the function wherever a value is, and the
// operations that are a few instructions are written where they are used: +, -, &, |, ^, ~,
// negation, shifts by a constant, comparisons, ++ and --. Multiplication, division, remainder
// and shifts by a count that is not a constant are functions of the runtime file. A temporary
// is a variable; the engine keeps it in a register and removes the copy.
//
// The halves of a sum wrap around all the time, which a sum of ordinary numbers almost never
// does. An engine that has seen "a + b" leave the 32-bit range computes it with doubles from
// then on, unless it knows both operands to be 32-bit integers: then "(a + b) | 0" is one
// machine addition (measured with node.js 24: 4.3 ns against 0.2 ns for an addition in a
// loop). It knows that of a constant and of the result of a bit operation, and of nothing
// that is read from a variable of a loop, a parameter, a field or the result of a call. So
// every operand of + and - that is not known to be an integer is written "(x | 0)" (Int),
// which costs nothing where the engine knew already. The carry is computed with bit
// operations, without a branch: (a & b) | ((a | b) & ~sum) has the carry in its top bit.
// -------------------------------------------------------------------------------------------------
public sealed partial class JSEmitter
{
    /// <summary>The variable of the runtime file that holds the high half of the result of a call.</summary>
    private const string HighResult = "cs2x_hi";

    /// <summary>The two halves of a 64-bit value, as text (see above).</summary>
    private readonly struct Pair
    {
        public Pair(string lo, string hi, bool isFixed)
        {
            Lo = lo;
            Hi = hi;
            Fixed = isFixed;
        }

        public string Lo { get; }
        public string Hi { get; }

        /// <summary>True when both are constants or made of temporaries nothing else writes: they mean the same wherever they are used later.</summary>
        public bool Fixed { get; }
    }

    private static readonly Pair WideZero = new("0", "0", true);

    private static bool IsWide(IRPrimitive primitive) => primitive is IRPrimitive.Int64 or IRPrimitive.UInt64;

    /// <summary>True for long, ulong and the enums over them: a value is two numbers.</summary>
    private static bool IsWide(IRType type) => type.IsScalar && IsWide(type.ScalarPrimitive);

    /// <summary>The name of the high half of what <paramref name="name"/> is the low half of.</summary>
    private static string High(string name) => name + "$hi";

    /// <summary>True for an integer as <see cref="IntegerText"/> writes it.</summary>
    private static bool IsNumber(string text)
    {
        int start = 0;
        int end = text.Length;
        if (text.Length > 0 && text[0] == '(')
        {
            if (text.Length < 4 || text[1] != '-' || text[^1] != ')') return false;
            start = 2;
            end--;
        }
        if (end <= start) return false;
        for (int i = start; i < end; i++)
        {
            if (!char.IsAsciiDigit(text[i])) return false;
        }
        return true;
    }

    private static int NumberValue(string text)
    {
        return int.Parse(text[0] == '(' ? text.Substring(1, text.Length - 2) : text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
    }

    /// <summary>True for text that costs nothing to write twice: a name, a constant, or the sign of a name ("(x >> 31)").</summary>
    private static bool IsSimple(string text)
    {
        if (IsIdentifier(text) || IsNumber(text)) return true;
        return text.Length > 8 && text[0] == '(' && text.EndsWith(" >> 31)", StringComparison.Ordinal) && IsIdentifier(text.Substring(1, text.Length - 8));
    }

    /// <summary>The constant a pair is, when both halves are constants.</summary>
    private static long? ConstantOf(Pair pair)
    {
        if (!IsNumber(pair.Lo) || !IsNumber(pair.Hi)) return null;
        return ((long)NumberValue(pair.Hi) << 32) | (uint)NumberValue(pair.Lo);
    }

    private static Pair WideConstant(long value)
    {
        return new Pair(IntegerText(unchecked((int)value)), IntegerText(unchecked((int)(value >> 32))), true);
    }

    /// <summary>The number text is as an unsigned 32-bit integer, for a comparison.</summary>
    private static string Unsigned(string text)
    {
        return IsNumber(text) ? unchecked((uint)NumberValue(text)).ToString(CultureInfo.InvariantCulture) : $"({text} >>> 0)";
    }

    private static string Join(List<string> effects) => string.Join(", ", effects.Select(UnwrapAll));

    private static readonly HashSet<string> BitOperators = new(StringComparer.Ordinal) { "&", "|", "^", "<<", ">>", ">>>" };

    /// <summary>True for text the engine knows to be a 32-bit integer whatever its operands are: bit operations in parentheses.</summary>
    private static bool IsBitOperation(string text)
    {
        if (!IsWrapped(text, out bool hasComma) || hasComma) return false;
        if (text[1] == '~') return true;
        int depth = 0;
        bool any = false;
        for (int i = 1; i < text.Length - 1; i++)
        {
            char c = text[i];
            if (c is '(' or '[') depth++;
            else if (c is ')' or ']') depth--;
            else if (c == ' ' && depth == 0)
            {
                int end = text.IndexOf(' ', i + 1);
                if (end < 0) break;
                string token = text.Substring(i + 1, end - i - 1);
                if (token.Length == 0 || char.IsAsciiLetterOrDigit(token[0]) || token[0] is '(' or '$' or '_' or '~') continue;
                if (!BitOperators.Contains(token)) return false;
                any = true;
            }
        }
        return any;
    }

    /// <summary>
    /// An operand of + or - as text the engine knows to be a 32-bit integer (see the top of the
    /// file): a constant, a temporary that holds the result of integer arithmetic, a bit
    /// operation, or "(x | 0)".
    /// </summary>
    private string Int(string text)
    {
        return IsNumber(text) || _fn.Integers.Contains(text) || IsBitOperation(text) ? text : $"({text} | 0)";
    }

    /// <summary>A new temporary that holds the result of integer arithmetic: <paramref name="value"/> ends with a bit operation.</summary>
    private string IntegerTemporary(string value, List<string> pre)
    {
        string name = NewTemporary();
        _fn.Integers.Add(name);
        pre.Add($"{name} = {value}");
        return name;
    }

    /// <summary>The pair in temporaries (a constant stays): it means the same wherever it is used later.</summary>
    private Pair Hold(Pair pair, List<string> pre)
    {
        string lo = pair.Lo;
        string hi = pair.Hi;
        if (!(IsNumber(lo) || (pair.Fixed && IsIdentifier(lo))))
        {
            lo = NewTemporary();
            if (IsBitOperation(pair.Lo)) _fn.Integers.Add(lo);
            pre.Add($"{lo} = {Unwrap(pair.Lo)}");
        }
        if (!(IsNumber(hi) || (pair.Fixed && IsIdentifier(hi))))
        {
            hi = NewTemporary();
            if (IsBitOperation(pair.Hi)) _fn.Integers.Add(hi);
            pre.Add($"{hi} = {Unwrap(pair.Hi)}");
        }
        return new Pair(lo, hi, true);
    }

    /// <summary>The result of a function that returns a 64-bit value, in temporaries.</summary>
    private Pair WideResult(string call, List<string> pre)
    {
        string lo = NewTemporary();
        string hi = NewTemporary();
        pre.Add($"{lo} = {Unwrap(call)}");
        pre.Add($"{hi} = {HighResult}");
        return new Pair(lo, hi, true);
    }

    // ---------------------------------------------------------------------------------------------
    // Values
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// The halves of a 64-bit expression. What has to be evaluated first is added to
    /// <paramref name="pre"/>; the texts hold from then until something changes what they read.
    /// </summary>
    private Pair Wide(IRExpression expression, List<string> pre)
    {
        switch (expression)
        {
            case IRLiteral literal:
                return literal.Value == null ? WideZero : WideConstant(ToInt64(literal.Value));

            case IRDefault:
            case IRNewObject { Constructor: null }:
                return WideZero;

            case IRLocalReference:
            case IRParameterReference:
            case IRThis:
            case IRFieldAccess:
            case IRArrayElement:
                {
                    (string lo, string hi) = WidePlace(expression, pre, null);
                    return new Pair(lo, hi, false);
                }

            case IRCall call:
                return WideResult(Call(call), pre);

            case IRUnary unary:
                return WideUnary(unary, pre);

            case IRBinary binary:
                return WideBinary(binary.Operator, binary.Type, binary.Left, binary.Right, pre);

            case IRAssignment assignment:
                return WideAssignment(assignment, pre, valueUsed: true);

            case IRCompoundAssignment compound:
                return WideCompound(compound, pre, valueUsed: true);

            case IRIncrement increment:
                return WideIncrement(increment, pre, valueUsed: true);

            case IRConditional conditional:
                {
                    // Only one side is evaluated, so each side has its own list, inside its branch.
                    string lo = NewTemporary();
                    string hi = NewTemporary();
                    string condition = Val(conditional.Condition);
                    pre.Add($"{condition} ? {WideBranch(conditional.WhenTrue, lo, hi)} : {WideBranch(conditional.WhenFalse, lo, hi)}");
                    return new Pair(lo, hi, true);
                }

            case IRCast { Kind: IRCastKind.Numeric } cast:
                return ToWide(cast.Operand, cast.Type, pre);

            case IRCast { Kind: IRCastKind.Unbox } cast:
                {
                    string box = NewTemporary();
                    pre.Add($"{box} = {Unwrap(UnboxedFrom(cast))}");
                    return new Pair($"{box}.v", $"{box}.v$hi", false);
                }

            case IRSequence sequence:
                foreach (IRExpression effect in sequence.Effects) AddEffect(effect, pre);
                return Wide(sequence.Value, pre);

            default:
                throw new JSEmitException($"Expression '{expression.GetType().Name}' of the type '{expression.Type.FullName}' is not handled by the JS emitter (in '{_fn.Method.DisplayName}').");
        }
    }

    private string WideBranch(IRExpression expression, string lo, string hi)
    {
        var inner = new List<string>();
        Pair pair = Wide(expression, inner);
        inner.Add($"{lo} = {Unwrap(pair.Lo)}");
        inner.Add($"{hi} = {Unwrap(pair.Hi)}");
        return "(" + Join(inner) + ")";
    }

    /// <summary>
    /// The value of an expression as a 64-bit value of <paramref name="type"/>: the expression
    /// itself when it is one, a conversion of a smaller integer or a real number otherwise.
    /// </summary>
    private Pair ToWide(IRExpression operand, IRType type, List<string> pre)
    {
        if (IsWide(operand.Type)) return Wide(operand, pre);

        IRPrimitive from = Canon(operand.Type.ScalarPrimitive);
        if (operand is IRLiteral { Value: not null and not string } literal && !IsReal(from))
        {
            // A constant becomes a 64-bit constant at compile time.
            long number = ToInt64(literal.Value);
            return WideConstant(from switch
            {
                IRPrimitive.SByte => unchecked((sbyte)number),
                IRPrimitive.Byte => unchecked((byte)number),
                IRPrimitive.Int16 => unchecked((short)number),
                IRPrimitive.UInt16 => unchecked((ushort)number),
                IRPrimitive.Int32 => unchecked((int)number),
                IRPrimitive.UInt32 => unchecked((uint)number),
                _ => number
            });
        }

        string text = Val(operand);
        if (IsReal(from))
        {
            // What is cut off is the fraction; what a long cannot hold is what the runtime says (cs2x_double_to_int64).
            string function = Canon(type.ScalarPrimitive) == IRPrimitive.Int64 ? "cs2x_double_to_int64" : "cs2x_double_to_uint64";
            return WideResult($"{function}({Unwrap(text)})", pre);
        }

        // The high half of a signed integer is its sign, so its text is written twice: a name, or a temporary.
        bool signed = IsSigned(from);
        bool isFixed = false;
        if (IRAnalysis.HasSideEffects(operand) || (signed && !IsIdentifier(text)))
        {
            string held = NewTemporary();
            pre.Add($"{held} = {Unwrap(text)}");
            text = held;
            isFixed = true;
        }
        if (signed) return new Pair(text, $"({text} >> 31)", isFixed);
        return new Pair(from == IRPrimitive.UInt32 ? $"({text} | 0)" : text, "0", isFixed);
    }

    /// <summary>
    /// A 64-bit operand of an operation that evaluates <paramref name="between"/> before it uses
    /// the operand: the halves are put into temporaries when that can change them, and when
    /// they are written more than once (<paramref name="repeated"/>) and are not simple.
    /// </summary>
    private Pair Operand(IRExpression expression, IRType type, List<string> pre, IRExpression? between, bool repeated)
    {
        Pair pair = ToWide(expression, type, pre);
        bool stable = pair.Fixed || between == null || !IRAnalysis.HasSideEffects(between) || IsStable(StripSequences(expression), between);
        bool simple = !repeated || (IsSimple(pair.Lo) && IsSimple(pair.Hi));
        return stable && simple ? pair : Hold(pair, pre);
    }

    private Pair WideUnary(IRUnary unary, List<string> pre)
    {
        switch (unary.Operator)
        {
            case IRUnaryOperator.BitwiseNot:
                {
                    Pair operand = Wide(unary.Operand, pre);
                    return new Pair($"(~{operand.Lo})", $"(~{operand.Hi})", operand.Fixed);
                }

            case IRUnaryOperator.Negate:
                {
                    // -x is ~x + 1: the 1 reaches the high half when the low half is 0.
                    Pair operand = Wide(unary.Operand, pre);
                    string lo = IntegerTemporary($"(0 - {Int(operand.Lo)}) | 0", pre);
                    string hi = IntegerTemporary($"(~{operand.Hi} + ({lo} === 0 ? 1 : 0)) | 0", pre);
                    return new Pair(lo, hi, true);
                }

            default:
                return Wide(unary.Operand, pre);
        }
    }

    private static bool IsRepeating(IRBinaryOperator op)
    {
        return op is IRBinaryOperator.Add or IRBinaryOperator.Subtract or IRBinaryOperator.ShiftLeft or IRBinaryOperator.ShiftRight;
    }

    /// <summary>A binary operation whose result is a 64-bit value. <paramref name="type"/> is the type it computes in (for a shift: the type of the left operand).</summary>
    private Pair WideBinary(IRBinaryOperator op, IRType type, IRExpression left, IRExpression right, List<string> pre)
    {
        bool repeated = IsRepeating(op);
        Pair a = Operand(left, type, pre, right, repeated);
        if (op is IRBinaryOperator.ShiftLeft or IRBinaryOperator.ShiftRight) return WideShift(op, type, a, right, pre);
        Pair b = Operand(right, type, pre, null, repeated);
        return WideOperation(op, type, a, b, pre);
    }

    /// <summary>
    /// "&amp;", "|" or "^" of two halves. A half that is a constant 0 or -1 leaves nothing to compute:
    /// the mask 0xFFFFFFFF of a long is (-1, 0), which keeps the low half and clears the high one.
    /// </summary>
    private static string BitHalf(IRBinaryOperator op, string x, string y)
    {
        if (IsNumber(x) && IsNumber(y))
        {
            int left = NumberValue(x);
            int right = NumberValue(y);
            return IntegerText(op == IRBinaryOperator.BitwiseAnd ? left & right : op == IRBinaryOperator.BitwiseOr ? left | right : left ^ right);
        }
        if (IsNumber(x)) (x, y) = (y, x);
        if (IsNumber(y))
        {
            int constant = NumberValue(y);
            switch (op)
            {
                case IRBinaryOperator.BitwiseAnd when constant == 0: return "0";
                case IRBinaryOperator.BitwiseAnd when constant == -1: return x;
                case IRBinaryOperator.BitwiseOr when constant == 0: return x;
                case IRBinaryOperator.BitwiseOr when constant == -1: return IntegerText(-1);
                case IRBinaryOperator.ExclusiveOr when constant == 0: return x;
            }
        }
        string symbol = op == IRBinaryOperator.BitwiseAnd ? "&" : op == IRBinaryOperator.BitwiseOr ? "|" : "^";
        return $"({x} {symbol} {y})";
    }

    /// <summary>The operation on two operands that are ready (see <see cref="Operand"/>).</summary>
    private Pair WideOperation(IRBinaryOperator op, IRType type, Pair a, Pair b, List<string> pre)
    {
        bool signed = Canon(type.ScalarPrimitive) == IRPrimitive.Int64;
        switch (op)
        {
            case IRBinaryOperator.BitwiseAnd:
            case IRBinaryOperator.BitwiseOr:
            case IRBinaryOperator.ExclusiveOr:
                {
                    // Each half by itself: nothing is carried from one to the other.
                    return new Pair(BitHalf(op, a.Lo, b.Lo), BitHalf(op, a.Hi, b.Hi), a.Fixed && b.Fixed);
                }

            case IRBinaryOperator.Add:
                {
                    // The carry out of the low halves is the top bit of (a & b) | ((a | b) & ~sum).
                    if (b.Lo == "0") return new Pair(a.Lo, IntegerTemporary($"({Int(a.Hi)} + {Int(b.Hi)}) | 0", pre), a.Fixed);
                    string lo = IntegerTemporary($"({Int(a.Lo)} + {Int(b.Lo)}) | 0", pre);
                    string carry = $"((({a.Lo} & {b.Lo}) | (({a.Lo} | {b.Lo}) & ~{lo})) >>> 31)";
                    string hi = IntegerTemporary(b.Hi == "0" ? $"({Int(a.Hi)} + {carry}) | 0" : $"({Int(a.Hi)} + {Int(b.Hi)} + {carry}) | 0", pre);
                    return new Pair(lo, hi, true);
                }

            case IRBinaryOperator.Subtract:
                {
                    // The borrow out of the low halves is the top bit of (~a & b) | ((~a | b) & difference).
                    if (b.Lo == "0") return new Pair(a.Lo, IntegerTemporary($"({Int(a.Hi)} - {Int(b.Hi)}) | 0", pre), a.Fixed);
                    string lo = IntegerTemporary($"({Int(a.Lo)} - {Int(b.Lo)}) | 0", pre);
                    string borrow = $"(((~{a.Lo} & {b.Lo}) | ((~{a.Lo} | {b.Lo}) & {lo})) >>> 31)";
                    string hi = IntegerTemporary(b.Hi == "0" ? $"({Int(a.Hi)} - {borrow}) | 0" : $"({Int(a.Hi)} - {Int(b.Hi)} - {borrow}) | 0", pre);
                    return new Pair(lo, hi, true);
                }

            case IRBinaryOperator.Multiply:
                return WideResult($"cs2x_mul64({Unwrap(a.Lo)}, {Unwrap(a.Hi)}, {Unwrap(b.Lo)}, {Unwrap(b.Hi)})", pre);

            case IRBinaryOperator.Divide:
            case IRBinaryOperator.Remainder:
                {
                    // Without arithmetic checks nothing is tested: dividing by zero gives 0, where C# raises DivideByZeroException.
                    bool divide = op == IRBinaryOperator.Divide;
                    string function = divide ? (signed ? "cs2x_div64" : "cs2x_udiv64") : (signed ? "cs2x_rem64" : "cs2x_urem64");
                    if (_options.ArithmeticChecks && !(ConstantOf(b) is { } divisor && divisor is not (0 or -1))) function = CheckedWideDivision(divide, signed, function);
                    return WideResult($"{function}({Unwrap(a.Lo)}, {Unwrap(a.Hi)}, {Unwrap(b.Lo)}, {Unwrap(b.Hi)})", pre);
                }

            default:
                throw new JSEmitException($"Operator '{op}' is not handled by the JS emitter for the type '{type.FullName}'.");
        }
    }

    /// <summary>
    /// A shift of a 64-bit value. C# uses the low 6 bits of the count. A constant count says
    /// which half each bit ends up in, so the shift is written out; any other count is a
    /// function of the runtime file.
    /// </summary>
    private Pair WideShift(IRBinaryOperator op, IRType type, Pair a, IRExpression count, List<string> pre)
    {
        bool left = op == IRBinaryOperator.ShiftLeft;
        bool signed = Canon(type.ScalarPrimitive) == IRPrimitive.Int64;
        if (StripSequences(count) is not IRLiteral { Value: not null } literal || !ReferenceEquals(count, StripSequences(count)))
        {
            string function = left ? "cs2x_shl64" : signed ? "cs2x_sar64" : "cs2x_shr64";
            return WideResult($"{function}({Unwrap(a.Lo)}, {Unwrap(a.Hi)}, {Unwrap(Val(count))})", pre);
        }

        int n = (int)(ToInt64(literal.Value) & 63);
        if (n == 0) return a;
        string lo;
        string hi;
        if (left)
        {
            lo = n < 32 ? $"{a.Lo} << {n}" : "0";
            hi = n < 32 ? $"({a.Hi} << {n}) | ({a.Lo} >>> {32 - n})" : n == 32 ? a.Lo : $"{a.Lo} << {n - 32}";
        }
        else
        {
            string fill = signed ? ">>" : ">>>";
            lo = n < 32 ? $"({a.Lo} >>> {n}) | ({a.Hi} << {32 - n})" : n == 32 ? a.Hi : $"{a.Hi} {fill} {n - 32}";
            hi = n < 32 ? $"{a.Hi} {fill} {n}" : signed ? $"{a.Hi} >> 31" : "0";
        }

        // The halves are mixed, so the result is in temporaries (a constant 0 stays, and so does a half that is only moved).
        string Half(string text)
        {
            if (IsNumber(text) || (a.Fixed && IsIdentifier(text))) return text;
            if (text == a.Lo || text == a.Hi)
            {
                string moved = NewTemporary();
                pre.Add($"{moved} = {Unwrap(text)}");
                return moved;
            }
            return IntegerTemporary(text, pre);
        }
        return new Pair(Half(lo), Half(hi), true);
    }

    /// <summary>A comparison of two 64-bit values: one JavaScript expression.</summary>
    private string WideCompare(IRBinaryOperator op, IRExpression left, IRExpression right)
    {
        IRType type = IsWide(left.Type) ? left.Type : right.Type;
        bool signed = Canon(type.ScalarPrimitive) == IRPrimitive.Int64;
        bool ordered = op is not (IRBinaryOperator.Equal or IRBinaryOperator.NotEqual);
        var pre = new List<string>();
        Pair a = Operand(left, type, pre, right, ordered);
        Pair b = Operand(right, type, pre, null, ordered);

        // The high halves decide, as signed or unsigned numbers; where they are the same, the low halves do, which are always unsigned.
        // Halves that are the same constant on both sides say nothing ("(x & 0xFFFFFFFF) == 0" has two high halves 0).
        bool sameHigh = IsNumber(a.Hi) && IsNumber(b.Hi) && NumberValue(a.Hi) == NumberValue(b.Hi);
        bool sameLow = IsNumber(a.Lo) && IsNumber(b.Lo) && NumberValue(a.Lo) == NumberValue(b.Lo);
        string Less(Pair x, Pair y, string symbol)
        {
            if (sameHigh) return $"({Unsigned(x.Lo)} {symbol} {Unsigned(y.Lo)})";
            string high = signed ? $"{x.Hi} < {y.Hi}" : $"{Unsigned(x.Hi)} < {Unsigned(y.Hi)}";
            return $"({high} || ({x.Hi} === {y.Hi} && {Unsigned(x.Lo)} {symbol} {Unsigned(y.Lo)}))";
        }

        string Same(string symbol, string joined, string both)
        {
            if (sameHigh && sameLow) return both;
            if (sameHigh) return $"({a.Lo} {symbol} {b.Lo})";
            if (sameLow) return $"({a.Hi} {symbol} {b.Hi})";
            return $"({a.Lo} {symbol} {b.Lo} {joined} {a.Hi} {symbol} {b.Hi})";
        }

        string text = op switch
        {
            IRBinaryOperator.Equal => Same("===", "&&", "true"),
            IRBinaryOperator.NotEqual => Same("!==", "||", "false"),
            IRBinaryOperator.LessThan => Less(a, b, "<"),
            IRBinaryOperator.LessThanOrEqual => Less(a, b, "<="),
            IRBinaryOperator.GreaterThan => Less(b, a, "<"),
            IRBinaryOperator.GreaterThanOrEqual => Less(b, a, "<="),
            _ => throw new JSEmitException($"Operator '{op}' is not handled by the JS emitter for the type '{type.FullName}'.")
        };
        return Comma(pre, text);
    }

    /// <summary>A 64-bit value converted to a type that is one JavaScript value, as unchecked C# does it.</summary>
    private string FromWide(IRExpression operand, IRType toType)
    {
        var pre = new List<string>();
        Pair pair = Wide(operand, pre);
        bool signed = Canon(operand.Type.ScalarPrimitive) == IRPrimitive.Int64;
        IRPrimitive to = Canon(toType.ScalarPrimitive);
        string text = to switch
        {
            IRPrimitive.Double => WideToDouble(pair, signed),

            // One rounding, as C does it: the runtime does not go through a double where that would round twice.
            IRPrimitive.Single => $"{(signed ? "cs2x_int64_to_single" : "cs2x_uint64_to_single")}({Unwrap(pair.Lo)}, {Unwrap(pair.Hi)})",

            // The low half is the value modulo 2^32, as a signed integer.
            IRPrimitive.Int32 or IRPrimitive.None or IRPrimitive.Boolean => pair.Lo,
            _ => Fit(to, pair.Lo)
        };
        return Comma(pre, text);
    }

    /// <summary>The number a 64-bit value is nearest to. Each product and sum is exact but the last sum, which rounds once.</summary>
    private static string WideToDouble(Pair pair, bool signed)
    {
        if (ConstantOf(pair) is { } constant) return RealText(signed ? constant : unchecked((ulong)constant));
        return signed ? $"({pair.Hi} * 4294967296 + {Unsigned(pair.Lo)})" : $"({Unsigned(pair.Hi)} * 4294967296 + {Unsigned(pair.Lo)})";
    }

    // ---------------------------------------------------------------------------------------------
    // Storage locations
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// The two storage locations of a 64-bit variable, field or element: each can stand left
    /// of "=". What they are reached through (an object, an array and an index) is evaluated
    /// once, into <paramref name="pre"/>, and into temporaries unless it is free of effects and
    /// <paramref name="between"/> (what is evaluated before the locations are used) cannot
    /// change it.
    /// </summary>
    private (string Lo, string Hi) WidePlace(IRExpression target, List<string> pre, IRExpression? between)
    {
        switch (target)
        {
            case IRLocalReference local:
                {
                    string name = _fn.Locals[local.Local];
                    return _fn.Held.Contains(local.Local) ? ($"{name}$h.v", $"{name}$h.v$hi") : (name, High(name));
                }

            case IRParameterReference reference:
                {
                    IRParameter parameter = reference.Parameter;
                    string name = _fn.Parameters[parameter];
                    if (parameter.IsByReference) return ($"{name}$o[{name}$k]", $"{name}$o[{name}$j]");
                    return _fn.Held.Contains(parameter) ? ($"{name}$h.v", $"{name}$h.v$hi") : (name, High(name));
                }

            case IRThis:
                return ("$this", "$this$hi");

            case IRFieldAccess { Instance: null } access:
                {
                    IRField field = access.Field;
                    if (NeedsStaticConstructor(field.DeclaringType)) pre.Add(StaticConstructorTrigger(field.DeclaringType));
                    string name = StaticName(field);
                    return _heldStatics.Contains(field) ? ($"{name}.v", $"{name}.v$hi") : (name, High(name));
                }

            case IRFieldAccess { Instance: { } instance } access:
                {
                    string owner;
                    if (NeedsNullCheck(instance))
                    {
                        // Tested once, before the location is used.
                        owner = NewTemporary();
                        pre.Add($"{owner} = {NotNull(instance)}");
                    }
                    else
                    {
                        owner = StableValue(instance, pre, between);
                    }
                    string member = _names.Field(access.Field);
                    return ($"{owner}.{member}", $"{owner}.{High(member)}");
                }

            case IRArrayElement element:
                {
                    // The element is at twice its index, and its high half after that.
                    string array = StableValue(element.Array, pre, between);
                    if (ElementChecks(element))
                    {
                        string tested = NewTemporary();
                        pre.Add($"{tested} = {WideIndexHelper}({Unwrap(array)}, {Index(element.Index)})");
                        return ($"{array}[{tested}]", $"{array}[{tested} + 1]");
                    }
                    if (StripSequences(element.Index) is IRLiteral { Value: not null } constant && ReferenceEquals(element.Index, constant) && !IsWide(constant.Type))
                    {
                        long index = ToInt64(constant.Value);
                        return ($"{array}[{(index * 2).ToString(CultureInfo.InvariantCulture)}]", $"{array}[{(index * 2 + 1).ToString(CultureInfo.InvariantCulture)}]");
                    }

                    string indexText = IndexOperand(element.Index);
                    if (IsIdentifier(indexText) && IsStable(element.Index, between)) return ($"{array}[{indexText} << 1]", $"{array}[{indexText} << 1 | 1]");
                    string doubled = NewTemporary();
                    pre.Add($"{doubled} = {indexText} << 1");
                    return ($"{array}[{doubled}]", $"{array}[{doubled} + 1]");
                }

            case IRSequence sequence:
                foreach (IRExpression effect in sequence.Effects) AddEffect(effect, pre);
                return WidePlace(sequence.Value, pre, between);

            default:
                throw new JSEmitException($"Expression '{target.GetType().Name}' is not a storage location (in '{_fn.Method.DisplayName}').");
        }
    }

    /// <summary>An index as an operand: a number, also where C# gives a long.</summary>
    private string IndexOperand(IRExpression expression)
    {
        if (!IsWide(expression.Type)) return Val(expression);
        var pre = new List<string>();
        Pair pair = Wide(expression, pre);
        return Comma(pre, WideToDouble(pair, Canon(expression.Type.ScalarPrimitive) == IRPrimitive.Int64));
    }

    // ---------------------------------------------------------------------------------------------
    // Assignment
    // ---------------------------------------------------------------------------------------------

    /// <summary>Adds an expression that is evaluated for what it does, in the middle of another expression.</summary>
    private void AddEffect(IRExpression effect, List<string> pre)
    {
        if (IsWide(effect.Type))
        {
            WideEffect(effect, pre);
            return;
        }
        string text = effect is IRIncrement increment ? Increment(increment, valueUsed: false) : Val(effect);
        if (!IsIdentifier(text)) pre.Add(text);
    }

    /// <summary>A 64-bit expression that is evaluated for what it does: its value is not made where that costs anything.</summary>
    private void WideEffect(IRExpression expression, List<string> pre)
    {
        switch (expression)
        {
            case IRAssignment assignment:
                WideAssignment(assignment, pre, valueUsed: false);
                break;
            case IRCompoundAssignment compound:
                WideCompound(compound, pre, valueUsed: false);
                break;
            case IRIncrement increment:
                WideIncrement(increment, pre, valueUsed: false);
                break;
            case IRCall call:
                pre.Add(Call(call));
                break;
            case IRSequence sequence:
                foreach (IRExpression effect in sequence.Effects) AddEffect(effect, pre);
                WideEffect(sequence.Value, pre);
                break;
            default:
                Wide(expression, pre);
                break;
        }
    }

    /// <summary>A half is stored, unless it is what is there already ("x += 0x100000000" leaves the low half alone).</summary>
    private static void Store(string place, string value, List<string> pre)
    {
        value = Unwrap(value);
        if (value != place) pre.Add($"{place} = {value}");
    }

    private Pair WideAssignment(IRAssignment assignment, List<string> pre, bool valueUsed)
    {
        if (WideCheckedStore(assignment, pre, valueUsed) is { } tested) return tested;

        // C# evaluates what the target is reached through, then the value, then stores.
        IRExpression value = assignment.Value;
        (string lo, string hi) = WidePlace(assignment.Target, pre, value);
        if (!valueUsed && value is IRCall call)
        {
            // The halves of a result go straight to where they are stored.
            pre.Add($"{lo} = {Unwrap(Call(call))}");
            pre.Add($"{hi} = {HighResult}");
            return WideZero;
        }

        Pair pair = ToWide(value, assignment.Type, pre);
        if (valueUsed) pair = Hold(pair, pre);
        Store(lo, pair.Lo, pre);
        Store(hi, pair.Hi, pre);
        return pair;
    }

    private Pair WideCompound(IRCompoundAssignment compound, List<string> pre, bool valueUsed)
    {
        IRExpression target = compound.Target;
        IRExpression value = compound.Value;
        IRBinaryOperator op = compound.Operator;
        bool isShift = op is IRBinaryOperator.ShiftLeft or IRBinaryOperator.ShiftRight;
        IRType operationType = value.Type.IsScalar && !isShift ? value.Type : target.Type;
        if (!IsWide(target.Type) || !IsWide(operationType))
        {
            throw new JSEmitException($"A compound assignment that computes in '{operationType.FullName}' and stores a '{target.Type.FullName}' is not handled by the JS emitter (in '{_fn.Method.DisplayName}').");
        }

        // The location is read before the right operand is evaluated, as C# does.
        (string lo, string hi) = WidePlace(target, pre, value);
        var current = new Pair(lo, hi, false);
        bool repeated = IsRepeating(op);
        if (IRAnalysis.HasSideEffects(value) || (repeated && !(IsSimple(lo) && IsSimple(hi)))) current = Hold(current, pre);

        Pair result = isShift
            ? WideShift(op, operationType, current, value, pre)
            : WideOperation(op, operationType, current, Operand(value, operationType, pre, null, repeated), pre);
        if (valueUsed) result = Hold(result, pre);
        Store(lo, result.Lo, pre);
        Store(hi, result.Hi, pre);
        return result;
    }

    private Pair WideIncrement(IRIncrement increment, List<string> pre, bool valueUsed)
    {
        // What crosses into the high half: a carry when the low half becomes 0, a borrow when it becomes -1.
        (string lo, string hi) = WidePlace(increment.Target, pre, null);
        string op = increment.IsDecrement ? "-" : "+";
        string wrapped = increment.IsDecrement ? "-1" : "0";
        if (!valueUsed)
        {
            pre.Add($"{lo} = ({Int(lo)} {op} 1) | 0");
            pre.Add($"{hi} = ({Int(hi)} {op} ({lo} === {wrapped} ? 1 : 0)) | 0");
            return WideZero;
        }

        if (increment.IsPostfix)
        {
            string oldLo = NewTemporary();
            string oldHi = NewTemporary();
            pre.Add($"{oldLo} = {lo}");
            pre.Add($"{oldHi} = {hi}");
            string next = IntegerTemporary($"({Int(oldLo)} {op} 1) | 0", pre);
            pre.Add($"{lo} = {next}");
            pre.Add($"{hi} = ({Int(oldHi)} {op} ({next} === {wrapped} ? 1 : 0)) | 0");
            return new Pair(oldLo, oldHi, true);
        }

        string newLo = IntegerTemporary($"({Int(lo)} {op} 1) | 0", pre);
        string newHi = IntegerTemporary($"({Int(hi)} {op} ({newLo} === {wrapped} ? 1 : 0)) | 0", pre);
        pre.Add($"{lo} = {newLo}");
        pre.Add($"{hi} = {newHi}");
        return new Pair(newLo, newHi, true);
    }

    // ---------------------------------------------------------------------------------------------
    // Where a 64-bit value is handed on
    // ---------------------------------------------------------------------------------------------

    /// <summary>A 64-bit value as two parts of a list: arguments of a call, elements of an array, the fields of an object.</summary>
    private void WideParts(IRExpression expression, IRType type, List<string> parts)
    {
        var pre = new List<string>();
        Pair pair = ToWide(expression, type, pre);
        parts.Add(Unwrap(Comma(pre, pair.Lo)));
        parts.Add(Unwrap(pair.Hi));
    }

    /// <summary>A 64-bit storage location passed by reference: an object and the keys of the two halves.</summary>
    private void WideReferenceArgument(IRExpression expression, List<string> pre, List<string> parts)
    {
        string owner;
        string key = "\"v\"";
        string highKey = "\"v$hi\"";
        switch (expression)
        {
            case IRLocalReference local when _fn.Held.Contains(local.Local):
                owner = _fn.Locals[local.Local] + "$h";
                break;

            case IRParameterReference { Parameter.IsByReference: true } reference:
                owner = _fn.Parameters[reference.Parameter] + "$o";
                key = _fn.Parameters[reference.Parameter] + "$k";
                highKey = _fn.Parameters[reference.Parameter] + "$j";
                break;

            case IRParameterReference reference when _fn.Held.Contains(reference.Parameter):
                owner = _fn.Parameters[reference.Parameter] + "$h";
                break;

            case IRFieldAccess { Instance: null } access when _heldStatics.Contains(access.Field):
                if (NeedsStaticConstructor(access.Field.DeclaringType)) pre.Add(StaticConstructorTrigger(access.Field.DeclaringType));
                owner = StaticName(access.Field);
                break;

            case IRFieldAccess { Instance: { } instance } access:
                owner = NotNull(instance);
                key = StringLiteral(_names.Field(access.Field));
                highKey = StringLiteral(High(_names.Field(access.Field)));
                break;

            case IRArrayElement element:
                {
                    // A location passed by reference is tested at once. The index is doubled once, into a temporary.
                    owner = Val(element.Array);
                    if (!ElementChecks(element) && IndexOperand(element.Index) is { } constant && IsNumber(constant) && NumberValue(constant) is >= 0 and < 0x40000000)
                    {
                        key = IntegerText(NumberValue(constant) * 2);
                        highKey = IntegerText(NumberValue(constant) * 2 + 1);
                        break;
                    }
                    string doubled = NewTemporary();
                    if (ElementChecks(element))
                    {
                        string again = owner;
                        if (!IsStable(element.Array, element.Index))
                        {
                            again = NewTemporary();
                            owner = $"({again} = {Unwrap(owner)})";
                        }
                        key = $"{doubled} = {WideIndexHelper}({Unwrap(again)}, {Index(element.Index)})";
                    }
                    else
                    {
                        key = $"{doubled} = {IndexOperand(element.Index)} << 1";
                    }
                    highKey = $"{doubled} + 1";
                    break;
                }

            default:
                {
                    // A value that has no storage ("in" with a constant or a result): a holder of its own.
                    Pair pair = ToWide(expression, expression.Type, pre);
                    owner = $"{{ v: {Unwrap(pair.Lo)}, v$hi: {Unwrap(pair.Hi)} }}";
                    break;
                }
        }

        parts.Add(Unwrap(Comma(pre, owner)));
        parts.Add(key);
        parts.Add(highKey);
    }

    /// <summary>The fields a 64-bit field is, with the value each starts with: "f = 0", "f$hi = 0".</summary>
    private static IEnumerable<string> WideFields(string prefix, string name, long value)
    {
        Pair pair = WideConstant(value);
        yield return $"{prefix}{name} = {Unwrap(pair.Lo)}";
        yield return $"{prefix}{High(name)} = {Unwrap(pair.Hi)}";
    }

    /// <summary>The value a "switch" over a 64-bit value is over, and the text of a case label for it.</summary>
    private string WideSwitchValue(IRSwitch switchStatement, out Func<IRLiteral, string> label)
    {
        var labels = switchStatement.Sections.SelectMany(section => section.Labels).ToList();
        var pre = new List<string>();
        Pair pair = Operand(switchStatement.Value, switchStatement.Value.Type, pre, null, repeated: true);

        static long Value(IRLiteral literal) => literal.Value == null ? 0 : ToInt64(literal.Value);

        if (labels.All(each => Value(each) == unchecked((int)Value(each))))
        {
            // Every case is a 32-bit integer: a value that is not one is no case (NaN equals nothing).
            label = literal => Unwrap(IntegerText(unchecked((int)Value(literal))));
            return Comma(pre, $"({pair.Hi} === {pair.Lo} >> 31 ? {pair.Lo} : NaN)");
        }

        // The switch is over the number of the case the value is.
        var numbers = new Dictionary<long, int>();
        string text = "(-1)";
        for (int i = labels.Count - 1; i >= 0; i--)
        {
            long value = Value(labels[i]);
            numbers[value] = i;
            Pair constant = WideConstant(value);
            text = $"({pair.Lo} === {constant.Lo} && {pair.Hi} === {constant.Hi} ? {i.ToString(CultureInfo.InvariantCulture)} : {Unwrap(text)})";
        }
        label = literal => numbers[Value(literal)].ToString(CultureInfo.InvariantCulture);
        return Comma(pre, text);
    }
}

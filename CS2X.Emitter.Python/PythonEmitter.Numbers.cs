using System.Globalization;
using System.Text;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.Python;

// Numbers.
//
// Python has one integer type, without a size, and one floating point type, a double.
//
//   bool             True and False
//   float, double    float. A float of C# is a double inside: nothing rounds it to single
//                    precision, so its last digits can differ from those of .NET.
//   every integer    int, kept in the range of its C# type by the code.
//
// An integer never overflows in Python, so the code brings a result back into the range of
// its type where C# wraps it around:
//
//     x & 0xFFFFFFFF                               unsigned
//     (x + 0x80000000 & 0xFFFFFFFF) - 0x80000000   signed
//
// That is done once for a whole expression, not for every operator in it: +, -, *, &, |, ^, ~
// and << give the same low bits whatever the high bits of their operands are, so their operands
// are left as they come ("raw") and the result is wrapped where something needs the true value:
// a variable, a division, a comparison, a shift to the right, an argument. Where the result of
// an addition is stored into a local, a test takes the place of the wrap, because a sum is
// nearly always in range:
//
//     i = i + n
//     if i > 2147483647 or i < -2147483648: i = (i + 0x80000000 & 0xFFFFFFFF) - 0x80000000
//
// What Python does differently from C# in a rare case is left as it is, since the alternative
// costs time in every operation (see DOCS.md, "Python"): a division by zero and other errors
// of floating point operations are errors of Python, the smallest integer divided by -1 is not
// wrapped, and a floating point value outside the range of int or long converts to a number
// outside that range.
public sealed partial class PythonEmitter
{
    /// <summary>The kinds of number of C#.</summary>
    private enum Number
    {
        None,
        Bool,
        I8,
        U8,
        I16,
        U16,
        I32,
        U32,
        I64,
        U64,
        F32,
        F64
    }

    private static Number Kind(IRType type) => type.IsScalar ? Kind(type.ScalarPrimitive) : Number.None;

    private static Number Kind(IRPrimitive primitive)
    {
        return primitive switch
        {
            IRPrimitive.Boolean => Number.Bool,
            IRPrimitive.SByte => Number.I8,
            IRPrimitive.Byte => Number.U8,
            IRPrimitive.Int16 => Number.I16,
            IRPrimitive.UInt16 or IRPrimitive.Char => Number.U16,
            IRPrimitive.Int32 => Number.I32,
            IRPrimitive.UInt32 => Number.U32,
            IRPrimitive.Int64 or IRPrimitive.IntPtr => Number.I64,
            IRPrimitive.UInt64 or IRPrimitive.UIntPtr => Number.U64,
            IRPrimitive.Single => Number.F32,
            IRPrimitive.Double => Number.F64,
            _ => Number.None
        };
    }

    private static bool IsReal(Number kind) => kind is Number.F32 or Number.F64;

    private static bool IsInteger(Number kind) => kind is >= Number.I8 and <= Number.U64;

    private static bool IsSigned(Number kind) => kind is Number.I8 or Number.I16 or Number.I32 or Number.I64;

    private static int Bits(Number kind)
    {
        return kind switch
        {
            Number.I8 or Number.U8 => 8,
            Number.I16 or Number.U16 => 16,
            Number.I32 or Number.U32 => 32,
            Number.I64 or Number.U64 => 64,
            _ => 0
        };
    }

    /// <summary>The kind C# computes in: int for everything smaller.</summary>
    private static Number Promote(Number kind) => kind is Number.I8 or Number.U8 or Number.I16 or Number.U16 ? Number.I32 : kind;

    /// <summary>True when every value of <paramref name="from"/> is a value of <paramref name="to"/>.</summary>
    private static bool Fits(Number from, Number to)
    {
        if (from == to) return true;
        if (IsSigned(from)) return IsSigned(to) && Bits(to) >= Bits(from);
        return IsSigned(to) ? Bits(to) > Bits(from) : Bits(to) >= Bits(from);
    }

    private static string Mask(int bits)
    {
        return bits switch
        {
            8 => "0xFF",
            16 => "0xFFFF",
            32 => "0xFFFFFFFF",
            _ => "0xFFFFFFFFFFFFFFFF"
        };
    }

    private static string Half(int bits)
    {
        return bits switch
        {
            8 => "0x80",
            16 => "0x8000",
            32 => "0x80000000",
            _ => "0x8000000000000000"
        };
    }

    private static string Smallest(Number kind)
    {
        return kind switch
        {
            Number.I8 => "-128",
            Number.I16 => "-32768",
            Number.I32 => "-2147483648",
            Number.I64 => "-9223372036854775808",
            _ => "0"
        };
    }

    private static string Largest(Number kind)
    {
        return kind switch
        {
            Number.I8 => "127",
            Number.U8 => "255",
            Number.I16 => "32767",
            Number.U16 => "65535",
            Number.I32 => "2147483647",
            Number.U32 => "4294967295",
            Number.I64 => "9223372036854775807",
            _ => "18446744073709551615"
        };
    }

    /// <summary>An integer expression that may still have to be brought into the range of its type.</summary>
    private struct Raw
    {
        public Py Value;

        /// <summary>True when the value is in the range of its type: nothing has to be done to it.</summary>
        public bool Exact;

        /// <summary>True for the result of +, - or *: it is rarely out of range, so a test is cheaper than the wrap.</summary>
        public bool Sum;

        /// <summary>True when the value is in range and not negative.</summary>
        public bool NonNegative;

        /// <summary>The value, when it is a constant.</summary>
        public long? Constant;
    }

    private static Raw ExactValue(Py value, bool nonNegative = false) => new Raw { Value = value, Exact = true, NonNegative = nonNegative };

    /// <summary>An integer constant. <paramref name="value"/> has the bits of the number: a ulong above the range of long is negative here.</summary>
    private static Raw ConstantValue(Number kind, long value)
    {
        bool large = kind == Number.U64 && value < 0;
        return new Raw { Value = IntegerLiteral(kind, value), Exact = true, NonNegative = large || value >= 0, Constant = large ? null : value };
    }

    /// <summary>The value in the range of its type.</summary>
    private static Py Wrap(Raw raw, Number kind)
    {
        if (raw.Exact || !IsInteger(kind)) return raw.Value;
        int bits = Bits(kind);
        if (!IsSigned(kind)) return new Py($"{P(raw.Value, PrecBitAnd)} & {Mask(bits)}", PrecBitAnd);
        return new Py($"({P(raw.Value, PrecAdd)} + {Half(bits)} & {Mask(bits)}) - {Half(bits)}", PrecAdd);
    }

    /// <summary>The statement that brings a signed local into range after a sum was stored into it.</summary>
    private static string RangeTest(string name, Number kind)
    {
        int bits = Bits(kind);
        return $"if {name} > {Largest(kind)} or {name} < {Smallest(kind)}: {name} = ({name} + {Half(bits)} & {Mask(bits)}) - {Half(bits)}";
    }

    // ---------------------------------------------------------------------------------------------
    // Literals
    // ---------------------------------------------------------------------------------------------

    private static long ToInt64(object value)
    {
        return value switch
        {
            bool b => b ? 1 : 0,
            char c => c,
            sbyte v => v,
            byte v => v,
            short v => v,
            ushort v => v,
            int v => v,
            uint v => v,
            long v => v,
            ulong v => unchecked((long)v),
            float v => (long)v,
            double v => (long)v,
            _ => throw new PythonEmitException($"Internal error: a constant of type '{value.GetType().Name}' is no integer.")
        };
    }

    private static double ToDouble(object value)
    {
        return value switch
        {
            float v => v,
            double v => v,
            ulong v => v,
            _ => ToInt64(value)
        };
    }

    private static Py IntegerLiteral(Number kind, long value)
    {
        CultureInfo culture = CultureInfo.InvariantCulture;
        string text = kind switch
        {
            Number.I8 => unchecked((sbyte)value).ToString(culture),
            Number.U8 => unchecked((byte)value).ToString(culture),
            Number.I16 => unchecked((short)value).ToString(culture),
            Number.U16 => unchecked((ushort)value).ToString(culture),
            Number.I32 => unchecked((int)value).ToString(culture),
            Number.U32 => unchecked((uint)value).ToString(culture),
            Number.U64 => unchecked((ulong)value).ToString(culture),
            _ => value.ToString(culture)
        };
        return new Py(text, text[0] == '-' ? PrecUnary : PrecAtom);
    }

    private static Py RealLiteral(Number kind, double value)
    {
        if (double.IsNaN(value)) return new Py("cs2x_nan", PrecAtom);
        if (double.IsPositiveInfinity(value)) return new Py("1e999", PrecAtom);
        if (double.IsNegativeInfinity(value)) return new Py("-1e999", PrecUnary);

        // The shortest text that gives the value back. A float is written as the double it is.
        if (kind == Number.F32) value = (float)value;
        string text = value.ToString("R", CultureInfo.InvariantCulture);
        if (text.IndexOfAny(new[] { '.', 'E', 'e' }) < 0) text += ".0";
        return new Py(text, text[0] == '-' ? PrecUnary : PrecAtom);
    }

    /// <summary>A string as a literal of the text type, in ASCII, that Python 2.7 and Python 3 read the same.</summary>
    internal static string StringLiteral(string text)
    {
        var builder = new StringBuilder(text.Length + 3);
        builder.Append("u\"");
        foreach (char c in text)
        {
            switch (c)
            {
                case '"': builder.Append("\\\""); break;
                case '\\': builder.Append("\\\\"); break;
                case '\n': builder.Append("\\n"); break;
                case '\r': builder.Append("\\r"); break;
                case '\t': builder.Append("\\t"); break;
                default:
                    if (c >= ' ' && c <= '~') builder.Append(c);
                    else builder.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                    break;
            }
        }
        builder.Append('"');
        return builder.ToString();
    }

    private static Number LiteralKind(IRType type, object value)
    {
        Number kind = Kind(type);
        if (kind != Number.None) return kind;

        // The type says nothing (a constant typed as object): the value does.
        return value switch
        {
            bool => Number.Bool,
            char => Number.U16,
            float => Number.F32,
            double => Number.F64,
            long => Number.I64,
            ulong => Number.U64,
            uint => Number.U32,
            _ => Number.I32
        };
    }

    /// <summary>A constant as a value of <paramref name="type"/>.</summary>
    private static Py Literal(IRType type, object? value)
    {
        if (value == null) return new Py("None", PrecAtom);
        if (value is string text) return new Py(StringLiteral(text), PrecAtom);

        Number kind = LiteralKind(type, value);
        if (kind == Number.Bool) return new Py(ToInt64(value) != 0 ? "True" : "False", PrecAtom);
        if (IsReal(kind)) return RealLiteral(kind, ToDouble(value));
        if (value is float or double) return IntegerLiteral(kind, (long)Math.Truncate(ToDouble(value)));
        return IntegerLiteral(kind, ToInt64(value));
    }

    /// <summary>The value of an integer constant in the range of <paramref name="kind"/>.</summary>
    private static long Constant(Number kind, object value)
    {
        long number = ToInt64(value);
        return kind switch
        {
            Number.I8 => unchecked((sbyte)number),
            Number.U8 => unchecked((byte)number),
            Number.I16 => unchecked((short)number),
            Number.U16 => unchecked((ushort)number),
            Number.I32 => unchecked((int)number),
            Number.U32 => unchecked((uint)number),
            _ => number
        };
    }

    // ---------------------------------------------------------------------------------------------
    // Integers
    // ---------------------------------------------------------------------------------------------

    private static bool IsComparison(IRBinaryOperator op)
    {
        return op is IRBinaryOperator.Equal or IRBinaryOperator.NotEqual or IRBinaryOperator.LessThan or IRBinaryOperator.LessThanOrEqual
            or IRBinaryOperator.GreaterThan or IRBinaryOperator.GreaterThanOrEqual;
    }

    private static bool IsLogical(IRBinaryOperator op) => op is IRBinaryOperator.LogicalAnd or IRBinaryOperator.LogicalOr;

    /// <summary>
    /// An integer expression whose lowest <paramref name="want"/> bits are right. The caller
    /// wraps it, or hands it to an operation that only looks at those bits.
    /// </summary>
    private Raw Int(IRExpression expression, PBlock pre, int want)
    {
        Number kind = Kind(expression.Type);
        switch (expression)
        {
            case IRLiteral { Value: not null and not string } literal when IsInteger(kind):
                return ConstantValue(kind, Constant(kind, literal.Value!));

            case IRSequence sequence:
                foreach (IRExpression effect in sequence.Effects) Effect(effect, pre);
                return Int(sequence.Value, pre, want);

            case IRUnary unary when IsInteger(kind) && IsInteger(Kind(unary.Operand.Type)):
                return IntUnary(unary, pre, want);

            case IRBinary binary when IsInteger(kind) && !IsComparison(binary.Operator) && !IsLogical(binary.Operator)
                && IsInteger(Kind(binary.Left.Type)) && IsInteger(Kind(binary.Right.Type)):
                return IntBinary(binary, pre, want);

            case IRCast { Kind: IRCastKind.Numeric } cast when IsInteger(kind):
                return IntCast(cast, pre, want);

            default:
                return ExactValue(ExprCore(expression, pre), IsInteger(kind) && (!IsSigned(kind) || IsLength(expression)));
        }
    }

    /// <summary>True for the length of an array or a string.</summary>
    private bool IsLength(IRExpression expression)
    {
        return expression is IRFieldAccess { Instance: not null, Field: { NativeName: { Length: > 0 } } field }
            && (ReferenceEquals(field.DeclaringType, _program.ArrayType) || ReferenceEquals(field.DeclaringType, _program.StringType));
    }

    /// <summary>An operand of an operation computed in <paramref name="computed"/>, of which the lowest <paramref name="want"/> bits count.</summary>
    private Raw IntOperand(IRExpression operand, PBlock pre, Number computed, int want)
    {
        Number kind = Kind(operand.Type);
        if (Bits(kind) >= want)
        {
            Raw raw = Int(operand, pre, want);
            if (kind != computed && !Fits(kind, computed))
            {
                raw.Exact = false;
                raw.NonNegative = false;
            }
            return raw;
        }

        // A smaller type: its true value is the operand.
        Raw exact = Int(operand, pre, Bits(kind));
        Raw result = ExactValue(Wrap(exact, kind), exact.Exact && exact.NonNegative || !IsSigned(kind));
        result.Constant = exact.Constant;
        if (!Fits(kind, computed)) result.Exact = result.NonNegative;
        return result;
    }

    /// <summary>
    /// An operand of a division or a remainder, which needs its true value. A signed division
    /// names its operands, so a sum of 32 or 64 bits is a temporary either way: it is tested,
    /// and wrapped only when it left the range of its type (as Tested does for a store).
    /// </summary>
    private Raw DividedOperand(IRExpression operand, PBlock into, Number computed)
    {
        Number kind = Kind(operand.Type);
        if (kind != computed || !IsSigned(kind) || Bits(kind) < 32) return IntOperand(operand, into, computed, 64);

        Raw raw = Int(operand, into, Bits(kind));
        if (raw.Exact || !raw.Sum)
        {
            // What IntOperand gives for it.
            if (Bits(kind) == 64) return raw;
            Raw result = ExactValue(Wrap(raw, kind), raw.Exact && raw.NonNegative);
            result.Constant = raw.Constant;
            return result;
        }

        string temporary = NewTemporary();
        string line = $"{temporary} = {raw.Value.Text}";
        if (IRAnalysis.HasSideEffects(operand)) into.Add(line);
        else into.AddQuiet(line);
        into.AddQuiet(RangeTest(temporary, kind));
        return ExactValue(Atom(temporary));
    }

    private Raw IntUnary(IRUnary unary, PBlock pre, int want)
    {
        Number kind = Kind(unary.Type);
        Number computed = Promote(Kind(unary.Operand.Type));
        int inner = Math.Min(want, Bits(computed));
        Raw operand = IntOperand(unary.Operand, pre, computed, inner);
        Raw result;
        switch (unary.Operator)
        {
            case IRUnaryOperator.Plus:
                result = operand;
                break;
            case IRUnaryOperator.Negate:
                if (operand.Constant is long constant && constant != long.MinValue && IsSigned(computed) && Constant(computed, -constant) == -constant)
                {
                    result = ConstantValue(computed, -constant);
                }
                else
                {
                    result = new Raw { Value = new Py("-" + P(operand.Value, PrecUnary), PrecUnary), Sum = true };
                }
                break;
            case IRUnaryOperator.BitwiseNot:
                result = new Raw { Value = new Py("~" + P(operand.Value, PrecUnary), PrecUnary), Exact = operand.Exact && IsSigned(computed) };
                break;
            default:
                throw new PythonEmitException($"Operator '{unary.Operator}' on an integer is not handled by the Python emitter.");
        }
        return IntConvert(result, computed, kind, want);
    }

    private Raw IntBinary(IRBinary binary, PBlock pre, int want)
    {
        IRBinaryOperator op = binary.Operator;
        Number kind = Kind(binary.Type);
        Number computed = Promote(Kind(binary.Left.Type));
        bool shift = op is IRBinaryOperator.ShiftLeft or IRBinaryOperator.ShiftRight;
        if (!shift)
        {
            // The wider of the two; C# has made them the same already.
            Number other = Promote(Kind(binary.Right.Type));
            if (Bits(other) > Bits(computed) || (Bits(other) == Bits(computed) && !IsSigned(other))) computed = other;
        }
        int inner = Math.Min(want, Bits(computed));

        // What needs the true value of its operands, and what only their low bits.
        bool exactLeft = op is IRBinaryOperator.Divide or IRBinaryOperator.Remainder or IRBinaryOperator.ShiftRight;
        bool exactRight = exactLeft || op == IRBinaryOperator.ShiftLeft;
        bool divides = op is IRBinaryOperator.Divide or IRBinaryOperator.Remainder;

        Raw left = default;
        Raw right = default;
        var operands = new Operands(this, pre);
        int l = operands.Add(binary.Left, (operand, into) =>
        {
            left = divides ? DividedOperand(operand, into, computed) : IntOperand(operand, into, computed, exactLeft ? 64 : inner);
            if (exactLeft) left = ExactValue(Wrap(left, computed), left.Exact && left.NonNegative || !IsSigned(computed));
            return left.Value;
        });
        int r = operands.Add(binary.Right, (operand, into) =>
        {
            Number own = shift ? Promote(Kind(operand.Type)) : computed;
            right = divides ? DividedOperand(operand, into, own) : IntOperand(operand, into, own, exactRight ? 64 : inner);
            if (exactRight)
            {
                long? constant = right.Constant;
                right = ExactValue(Wrap(right, own), right.Exact && right.NonNegative || !IsSigned(own));
                right.Constant = constant;
            }
            return right.Value;
        });

        Raw result = Arithmetic(op, computed, operands, l, left, r, right);
        return IntConvert(result, computed, kind, want);
    }

    /// <summary>
    /// The operation on two operands that are written already. For an integer kind the flags of
    /// <paramref name="left"/> and <paramref name="right"/> say what is known of them.
    /// </summary>
    private Raw Arithmetic(IRBinaryOperator op, Number computed, Operands operands, int l, Raw left, int r, Raw right)
    {
        Py Infix(string symbol, int prec) => new Py($"{P(operands[l], prec)} {symbol} {P(operands[r], prec + 1)}", prec);

        if (IsReal(computed))
        {
            switch (op)
            {
                case IRBinaryOperator.Add: return ExactValue(Infix("+", PrecAdd));
                case IRBinaryOperator.Subtract: return ExactValue(Infix("-", PrecAdd));
                case IRBinaryOperator.Multiply: return ExactValue(Infix("*", PrecMul));
                case IRBinaryOperator.Divide: return ExactValue(Infix("/", PrecMul));
                case IRBinaryOperator.Remainder: return ExactValue(new Py($"cs2x_fmod({operands[l].Text}, {operands[r].Text})", PrecAtom));
                default: throw new PythonEmitException($"Operator '{op}' on a floating point number is not handled by the Python emitter.");
            }
        }

        if (computed == Number.Bool)
        {
            switch (op)
            {
                case IRBinaryOperator.BitwiseAnd: return ExactValue(Infix("&", PrecBitAnd));
                case IRBinaryOperator.BitwiseOr: return ExactValue(Infix("|", PrecBitOr));
                case IRBinaryOperator.ExclusiveOr: return ExactValue(Infix("^", PrecBitXor));
                default: throw new PythonEmitException($"Operator '{op}' on a bool is not handled by the Python emitter.");
            }
        }

        bool bothExact = left.Exact && right.Exact;
        switch (op)
        {
            case IRBinaryOperator.Add:
                return new Raw { Value = Infix("+", PrecAdd), Sum = true };
            case IRBinaryOperator.Subtract:
                return new Raw { Value = Infix("-", PrecAdd), Sum = true };
            case IRBinaryOperator.Multiply:
                return new Raw { Value = Infix("*", PrecMul), Sum = true };

            case IRBinaryOperator.BitwiseAnd:
                {
                    // With something that is not negative the result is not negative and not larger.
                    bool bounded = left.Exact && left.NonNegative || right.Exact && right.NonNegative;
                    return new Raw { Value = Infix("&", PrecBitAnd), Exact = bothExact || bounded, NonNegative = bounded };
                }
            case IRBinaryOperator.BitwiseOr:
                return new Raw { Value = Infix("|", PrecBitOr), Exact = bothExact, NonNegative = bothExact && left.NonNegative && right.NonNegative };
            case IRBinaryOperator.ExclusiveOr:
                return new Raw { Value = Infix("^", PrecBitXor), Exact = bothExact, NonNegative = bothExact && left.NonNegative && right.NonNegative };

            case IRBinaryOperator.ShiftLeft:
                return new Raw { Value = new Py($"{P(operands[l], PrecShift)} << {ShiftCount(operands[r], right, computed)}", PrecShift) };
            case IRBinaryOperator.ShiftRight:
                // The left operand is the true value: Python shifts the sign in for a negative one, and zeros otherwise.
                return new Raw { Value = new Py($"{P(operands[l], PrecShift)} >> {ShiftCount(operands[r], right, computed)}", PrecShift), Exact = true, NonNegative = left.NonNegative };

            case IRBinaryOperator.Divide:
            case IRBinaryOperator.Remainder:
                return Division(op, computed, operands, l, left, r, right);

            default:
                throw new PythonEmitException($"Operator '{op}' on an integer is not handled by the Python emitter.");
        }
    }

    /// <summary>The count of a shift: C# uses its lowest five or six bits.</summary>
    private static string ShiftCount(Py count, Raw flags, Number computed)
    {
        int limit = Bits(computed) == 64 ? 63 : 31;
        if (flags.Constant is long constant)
        {
            return (constant & limit).ToString(CultureInfo.InvariantCulture);
        }
        return $"({P(count, PrecBitAnd)} & {limit.ToString(CultureInfo.InvariantCulture)})";
    }

    /// <summary>
    /// An integer division or remainder. C# rounds the quotient towards zero and gives the
    /// remainder the sign of the dividend; "//" and "%" of Python round down and give the
    /// remainder the sign of the divisor. They agree when no operand is negative, and that is
    /// what is tested: a conditional expression is faster than a call.
    /// </summary>
    private Raw Division(IRBinaryOperator op, Number computed, Operands operands, int l, Raw left, int r, Raw right)
    {
        string symbol = op == IRBinaryOperator.Divide ? "//" : "%";
        bool nonNegative = left.NonNegative && right.NonNegative;

        if (_options.ArithmeticChecks && !(right.Constant is long known && known != 0 && known != -1))
        {
            // A statement of its own tests the divisor: zero, and for a division the smallest number divided by -1.
            Py dividend = operands.Name(l);
            Py divisor = operands.Name(r);
            bool overflows = IsSigned(computed) && op == IRBinaryOperator.Divide;
            operands.Pre.Add($"cs2x_divide_check({divisor.Text}, {dividend.Text}, {(overflows ? Smallest(computed) : "None")})");
        }

        if (!IsSigned(computed) || nonNegative)
        {
            return ExactValue(new Py($"{P(operands[l], PrecMul)} {symbol} {P(operands[r], PrecMul + 1)}", PrecMul), true);
        }

        Py a = operands.Name(l);
        string negated = "-" + P(a, PrecAtom);
        if (right.Constant is long constant && constant > 0)
        {
            string c = operands[r].Text;
            return ExactValue(new Py($"{P(a, PrecMul)} {symbol} {c} if {P(a, PrecCompare + 1)} >= 0 else -({negated} {symbol} {c})", PrecConditional));
        }
        if (left.NonNegative)
        {
            Py d = operands.Name(r);
            return ExactValue(new Py($"{P(a, PrecMul)} {symbol} {P(d, PrecMul + 1)} if {P(d, PrecCompare + 1)} >= 0 else -({negated} {symbol} {P(d, PrecMul + 1)})", PrecConditional));
        }

        Py b = operands.Name(r);
        return ExactValue(new Py($"{P(a, PrecMul)} {symbol} {P(b, PrecMul + 1)} if ({P(a, PrecBitXor)} ^ {P(b, PrecBitXor + 1)}) >= 0 else -({negated} {symbol} {P(b, PrecMul + 1)})", PrecConditional));
    }

    /// <summary>An integer of one kind as one of another kind, of which the lowest <paramref name="want"/> bits count.</summary>
    private static Raw IntConvert(Raw raw, Number from, Number to, int want)
    {
        if (from == to) return raw;
        if (raw.Constant is long constant && raw.Exact) return ConstantValue(to, Constant(to, constant));

        if (Bits(to) > Bits(from) && want > Bits(from))
        {
            // Wider: the true value of the smaller type, which a signed one keeps and an unsigned one may not have.
            bool nonNegative = raw.Exact && raw.NonNegative || !IsSigned(from);
            Py value = Wrap(raw, from);
            return new Raw { Value = value, Exact = Fits(from, to) || nonNegative, NonNegative = nonNegative };
        }

        // The same low bits.
        bool keeps = raw.Exact && (Fits(from, to) || raw.NonNegative && Bits(to) >= Bits(from) && !IsSigned(to));
        return new Raw { Value = raw.Value, Exact = keeps, NonNegative = keeps && raw.NonNegative, Sum = raw.Sum && Bits(to) >= Bits(from) };
    }

    private Raw IntCast(IRCast cast, PBlock pre, int want)
    {
        Number to = Kind(cast.Type);
        Number from = Kind(cast.Operand.Type);
        want = Math.Min(want, Bits(to));

        if (cast.Operand is IRLiteral { Value: not null and not string } literal && from != Number.None)
        {
            long constant = IsReal(from) ? (long)Math.Truncate(ToDouble(literal.Value!)) : ToInt64(literal.Value!);
            return ConstantValue(to, Constant(to, constant));
        }

        if (IsReal(from))
        {
            // Towards zero, as C# converts. Only a small type is wrapped: see the top of the file.
            Py real = Expr(cast.Operand, pre);
            return new Raw { Value = new Py($"int({real.Text})", PrecAtom), Exact = Bits(to) >= 32 };
        }
        if (from == Number.Bool)
        {
            return ExactValue(new Py($"int({Expr(cast.Operand, pre).Text})", PrecAtom), true);
        }
        if (!IsInteger(from)) return ExactValue(ExprCore(cast.Operand, pre));

        Raw operand = Bits(from) >= want ? Int(cast.Operand, pre, want) : Int(cast.Operand, pre, Bits(from));
        return IntConvert(operand, from, to, want);
    }

    // ---------------------------------------------------------------------------------------------
    // Operators on everything else
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// An operand of a floating point operation. An integer of at most 32 bits that C# converts
    /// first is written as it is where the other operand is a float: Python converts it then.
    /// </summary>
    private Py RealOperand(IRExpression operand, PBlock pre, bool otherIsFloat)
    {
        if (otherIsFloat && IsConvertedInteger(operand))
        {
            return Expr(((IRCast)operand).Operand, pre);
        }
        return Expr(operand, pre);
    }

    private static bool IsConvertedInteger(IRExpression operand)
    {
        if (operand is not IRCast { Kind: IRCastKind.Numeric } cast || !IsReal(Kind(cast.Type))) return false;
        if (cast.Operand is IRLiteral) return false;
        Number from = Kind(cast.Operand.Type);
        return IsInteger(from) && Bits(from) <= 32;
    }

    private Py Binary(IRBinary binary, PBlock pre)
    {
        IRBinaryOperator op = binary.Operator;
        if (IsLogical(op)) return Logical(binary, pre);

        Number leftKind = Kind(binary.Left.Type);
        Number rightKind = Kind(binary.Right.Type);
        Number kind = Kind(binary.Type);
        bool real = IsReal(leftKind) || IsReal(rightKind);
        if (!IsComparison(op) && IsInteger(kind) && IsInteger(leftKind) && IsInteger(rightKind)) return Wrap(Int(binary, pre, Bits(kind)), kind);

        var operands = new Operands(this, pre);
        int l;
        int r;
        if (real)
        {
            // Of two converted integers the left one is made a float, so that "/" divides as floats do.
            bool rightConverted = IsConvertedInteger(binary.Right);
            l = operands.Add(binary.Left, (operand, into) => RealOperand(operand, into, !rightConverted));
            r = operands.Add(binary.Right, (operand, into) => RealOperand(operand, into, true));
        }
        else
        {
            l = operands.Add(binary.Left);
            r = operands.Add(binary.Right);
        }

        if (IsComparison(op))
        {
            string symbol;
            if (leftKind == Number.None && rightKind == Number.None && op is IRBinaryOperator.Equal or IRBinaryOperator.NotEqual)
            {
                // Two references: the same object. Two delegates are the same when they call the same method of the same object.
                bool delegates = binary.Left.Type.Kind == IRTypeKind.Delegate || binary.Right.Type.Kind == IRTypeKind.Delegate
                    || _delegateBases.Contains(binary.Left.Type) || _delegateBases.Contains(binary.Right.Type);
                bool withNull = binary.Left is IRLiteral { Value: null } || binary.Right is IRLiteral { Value: null };
                symbol = delegates && !withNull ? (op == IRBinaryOperator.Equal ? "==" : "!=") : (op == IRBinaryOperator.Equal ? "is" : "is not");
            }
            else
            {
                symbol = op switch
                {
                    IRBinaryOperator.Equal => "==",
                    IRBinaryOperator.NotEqual => "!=",
                    IRBinaryOperator.LessThan => "<",
                    IRBinaryOperator.LessThanOrEqual => "<=",
                    IRBinaryOperator.GreaterThan => ">",
                    _ => ">="
                };
            }
            if (symbol.StartsWith("is", StringComparison.Ordinal) && (IsStringLiteralText(operands[l]) || IsStringLiteralText(operands[r])))
            {
                // Python warns about "is" with a literal when it reads the file.
                string same = $"cs2x_is({operands[l].Text}, {operands[r].Text})";
                return symbol == "is" ? Atom(same) : new Py("not " + same, PrecNot);
            }
            return new Py($"{P(operands[l], PrecCompare + 1)} {symbol} {P(operands[r], PrecCompare + 1)}", PrecCompare);
        }

        if (!real && !(leftKind == Number.Bool && rightKind == Number.Bool))
        {
            throw new PythonEmitException($"Operator '{op}' on '{binary.Left.Type.FullName}' and '{binary.Right.Type.FullName}' is not handled by the Python emitter (in '{_fn.Method.DisplayName}').");
        }
        return Arithmetic(op, real ? Number.F64 : Number.Bool, operands, l, default, r, default).Value;
    }

    /// <summary>True for text that is a string literal of Python and nothing else.</summary>
    private static bool IsStringLiteralText(Py value) => value.Prec == PrecAtom && value.Text.StartsWith("u\"", StringComparison.Ordinal);

    private Py Unary(IRUnary unary, PBlock pre)
    {
        Py operand = Expr(unary.Operand, pre);
        switch (unary.Operator)
        {
            case IRUnaryOperator.Plus:
                return operand;
            case IRUnaryOperator.LogicalNot:
                return new Py("not " + P(operand, PrecNot), PrecNot);
            case IRUnaryOperator.Negate:
                return new Py("-" + P(operand, PrecUnary), PrecUnary);
            default:
                throw new PythonEmitException($"Operator '{unary.Operator}' is not handled by the Python emitter.");
        }
    }

    /// <summary>A conversion between numbers where the result is no integer.</summary>
    private Py RealCast(IRCast cast, PBlock pre)
    {
        Number from = Kind(cast.Operand.Type);
        Number to = Kind(cast.Type);
        if (IsReal(to) && (IsInteger(from) || from == Number.Bool))
        {
            if (cast.Operand is IRLiteral { Value: not null and not string } literal)
            {
                return RealLiteral(to, from == Number.U64 && literal.Value is ulong large ? large : ToDouble(literal.Value!));
            }
            return new Py($"float({Expr(cast.Operand, pre).Text})", PrecAtom);
        }
        if (IsReal(to) && IsReal(from) && cast.Operand is IRLiteral { Value: not null and not string } constant)
        {
            return RealLiteral(to, ToDouble(constant.Value!));
        }

        // float and double are one type; so are an enum and its integer, and a bool stays what it is.
        return Expr(cast.Operand, pre);
    }
}

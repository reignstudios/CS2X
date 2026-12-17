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
//   every integer    int, used as Python has it: it has no size and never overflows.
//
// No code brings the result of an operation back into the range of its C# type. "int.MaxValue + 1"
// is 2147483648, a byte counted up from 255 is 256, "a - b" of two uint can be negative, and
// "1 << 40" of int is 1099511627776. A program that needs the value C# gives there says so with
// a cast, and a cast the program wrote (IRCast.IsWritten) is the one thing that brings an integer
// into the range of a type:
//
//     (uint)x, (ulong)x, (byte)x, (char)x      x & 0xFFFFFFFF
//     (int)x, (long)x, (short)x, (sbyte)x      ((x + 0x80000000) & 0xFFFFFFFF) - 0x80000000
//     a cast that cannot change the value      int(x)
//     (int)x, (long)x, ... of a float          int(x)
//     (float)x, (double)x                      float(x)
//     (bool)x                                  bool(x)
//
// One of them is written for every cast the program wrote: the Python says what the program
// says. A cast cannot change the value where the new type holds every value of the type of its
// operand and the operand is no operation whose result can leave that type: "(long)k" of an
// int, "(int)c" of a char, "(int)color", "(Color)n", "(int)k" of an int. It is "int(x)", which
// says that a cast was written and costs less than bringing a number into a range it is in
// (6 against 32 ns in Python 3.14, 38 against 73 ns in 2.7). "(int)(a + b)" is not one: the
// sum can leave the range of an int in Python, and the cast is how a program brings it back.
// "(double)x" is "float(x)", of a double too. An enum is its integer. A cast between classes
// has no form in Python. A mask the program writes ("x & 0xFF") is the "&" of Python and
// gives what it gives in C#.
//
// What is not a matter of overflow stays as C# has it, since it is what the operator means for
// ordinary values: "/" and "%" round towards zero where an operand is negative ("//" and "%" of
// Python round down), and "~" of a uint or ulong turns its 32 or 64 bits.
//
// What Python does differently from C# in a rare case is left as it is (see SPEC.md, "Floating point (Python target)"):
// a division by zero and other errors of floating point operations are errors of Python, a
// floating point value outside the range of int or long converts to a number outside that range,
// and the count of a shift is used as it is (C# uses its lowest five or six bits).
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

    /// <summary>The largest value of a type (of ulong: the largest one this file can name).</summary>
    private static long Most(Number kind)
    {
        return kind switch
        {
            Number.I8 => sbyte.MaxValue,
            Number.U8 => byte.MaxValue,
            Number.I16 => short.MaxValue,
            Number.U16 => ushort.MaxValue,
            Number.I32 => int.MaxValue,
            Number.U32 => uint.MaxValue,
            _ => long.MaxValue
        };
    }

    /// <summary>An integer expression and what is known of its value.</summary>
    private struct Raw
    {
        public Py Value;

        /// <summary>True when the value is not negative as long as what it is made of is in the range of its type.</summary>
        public bool NonNegative;

        /// <summary>The value, when it is a constant.</summary>
        public long? Constant;

        /// <summary>
        /// Set when the value is between zero and this number whatever its operands are: a
        /// constant, or what "&amp;" with one leaves. A cast to a type that holds it has nothing to do.
        /// </summary>
        public long? Top;
    }

    private static Raw Plain(Py value, bool nonNegative = false) => new Raw { Value = value, NonNegative = nonNegative };

    /// <summary>An integer constant. <paramref name="value"/> has the bits of the number: a ulong above the range of long is negative here.</summary>
    private static Raw ConstantValue(Number kind, long value)
    {
        bool large = kind == Number.U64 && value < 0;
        return new Raw { Value = IntegerLiteral(kind, value), NonNegative = large || value >= 0, Constant = large ? null : value, Top = !large && value >= 0 ? value : null };
    }

    /// <summary>A value brought into the range of a type: what a cast the program wrote does.</summary>
    private static Py Wrap(Py value, Number kind)
    {
        int bits = Bits(kind);
        if (!IsSigned(kind)) return new Py($"{P(value, PrecBitAnd)} & {Mask(bits)}", PrecBitAnd);
        return new Py($"(({P(value, PrecAdd)} + {Half(bits)}) & {Mask(bits)}) - {Half(bits)}", PrecAdd);
    }

    /// <summary>The smallest number of the form 2^n - 1 that is not below <paramref name="value"/>.</summary>
    private static long AllBits(long value)
    {
        long bits = 0;
        while (bits < value) bits = (bits << 1) | 1;
        return bits;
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

    /// <summary>An integer expression, as Python computes it.</summary>
    private Raw Int(IRExpression expression, PBlock pre)
    {
        Number kind = Kind(expression.Type);
        switch (expression)
        {
            case IRLiteral { Value: not null and not string } literal when IsInteger(kind):
                return ConstantValue(kind, Constant(kind, literal.Value!));

            case IRSequence sequence:
                foreach (IRExpression effect in sequence.Effects) Effect(effect, pre);
                return Int(sequence.Value, pre);

            case IRUnary unary when IsInteger(kind) && IsInteger(Kind(unary.Operand.Type)):
                return IntUnary(unary, pre);

            case IRBinary binary when IsInteger(kind) && !IsComparison(binary.Operator) && !IsLogical(binary.Operator)
                && IsInteger(Kind(binary.Left.Type)) && IsInteger(Kind(binary.Right.Type)):
                return IntBinary(binary, pre);

            case IRCast { Kind: IRCastKind.Numeric } cast when IsInteger(kind):
                return IntCast(cast, pre);

            default:
                return Plain(ExprCore(expression, pre), IsInteger(kind) && (!IsSigned(kind) || IsLength(expression)));
        }
    }

    /// <summary>True for the length of an array or a string.</summary>
    private bool IsLength(IRExpression expression)
    {
        return expression is IRFieldAccess { Instance: not null, Field: { NativeName: { Length: > 0 } } field }
            && (ReferenceEquals(field.DeclaringType, _program.ArrayType) || ReferenceEquals(field.DeclaringType, _program.StringType));
    }

    private Raw IntUnary(IRUnary unary, PBlock pre)
    {
        Number kind = Kind(unary.Type);
        Number computed = Promote(Kind(unary.Operand.Type));
        Raw operand = Int(unary.Operand, pre);
        Raw result;
        switch (unary.Operator)
        {
            case IRUnaryOperator.Plus:
                // "+x" does nothing to a number, in Python as in C#, and is written because the program wrote it.
                result = operand.Constant != null ? operand : Plain(new Py("+" + Signed(operand.Value), PrecUnary));
                break;
            case IRUnaryOperator.Negate:
                if (operand.Constant is long constant && constant != long.MinValue && IsSigned(computed) && Constant(computed, -constant) == -constant)
                {
                    result = ConstantValue(computed, -constant);
                }
                else
                {
                    result = Plain(new Py("-" + Signed(operand.Value), PrecUnary));
                }
                break;
            case IRUnaryOperator.BitwiseNot:
                if (IsSigned(computed))
                {
                    result = Plain(new Py("~" + P(operand.Value, PrecUnary), PrecUnary));
                }
                else
                {
                    // "~" of Python gives a negative number; this turns the bits of the type and costs the same.
                    result = Plain(new Py($"{P(operand.Value, PrecBitXor)} ^ {Mask(Bits(computed))}", PrecBitXor), nonNegative: true);
                }
                break;
            default:
                throw new PythonEmitException($"Operator '{unary.Operator}' on an integer is not handled by the Python emitter.");
        }
        return IntConvert(result, computed, kind, wraps: false);
    }

    private Raw IntBinary(IRBinary binary, PBlock pre)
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

        Raw left = default;
        Raw right = default;
        var operands = new Operands(this, pre);
        int l = operands.Add(binary.Left, (operand, into) =>
        {
            left = Int(operand, into);
            return left.Value;
        });
        int r = operands.Add(binary.Right, (operand, into) =>
        {
            right = Int(operand, into);
            return right.Value;
        });

        Raw result = Arithmetic(op, computed, operands, l, left, r, right);
        return IntConvert(result, computed, kind, wraps: false);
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
                case IRBinaryOperator.Add: return Plain(Infix("+", PrecAdd));
                case IRBinaryOperator.Subtract: return Plain(Infix("-", PrecAdd));
                case IRBinaryOperator.Multiply: return Plain(Infix("*", PrecMul));
                case IRBinaryOperator.Divide: return Plain(Infix("/", PrecMul));
                case IRBinaryOperator.Remainder: return Plain(new Py($"cs2x_fmod({operands[l].Text}, {operands[r].Text})", PrecAtom));
                default: throw new PythonEmitException($"Operator '{op}' on a floating point number is not handled by the Python emitter.");
            }
        }

        if (computed == Number.Bool)
        {
            switch (op)
            {
                case IRBinaryOperator.BitwiseAnd: return Plain(Infix("&", PrecBitAnd));
                case IRBinaryOperator.BitwiseOr: return Plain(Infix("|", PrecBitOr));
                case IRBinaryOperator.ExclusiveOr: return Plain(Infix("^", PrecBitXor));
                default: throw new PythonEmitException($"Operator '{op}' on a bool is not handled by the Python emitter.");
            }
        }

        // The result of +, - and * is the number itself: nothing wraps it around (see the top of the file).
        bool noneNegative = left.NonNegative && right.NonNegative;
        switch (op)
        {
            case IRBinaryOperator.Add:
                return Plain(Infix("+", PrecAdd), noneNegative);
            case IRBinaryOperator.Subtract:
                return Plain(Infix("-", PrecAdd));
            case IRBinaryOperator.Multiply:
                return Plain(Infix("*", PrecMul), noneNegative);

            case IRBinaryOperator.BitwiseAnd:
                {
                    // With something that is not negative the result is not negative and not larger.
                    long? top = left.Top is long a && right.Top is long b ? Math.Min(a, b) : left.Top ?? right.Top;
                    return new Raw { Value = Infix("&", PrecBitAnd), NonNegative = left.NonNegative || right.NonNegative, Top = top };
                }
            case IRBinaryOperator.BitwiseOr:
            case IRBinaryOperator.ExclusiveOr:
                {
                    long? top = left.Top is long a && right.Top is long b ? AllBits(Math.Max(a, b)) : null;
                    Py value = op == IRBinaryOperator.BitwiseOr ? Infix("|", PrecBitOr) : Infix("^", PrecBitXor);
                    return new Raw { Value = value, NonNegative = noneNegative, Top = top };
                }

            case IRBinaryOperator.ShiftLeft:
                return Plain(new Py($"{P(operands[l], PrecShift)} << {ShiftCount(operands[r], right, computed)}", PrecShift), left.NonNegative);
            case IRBinaryOperator.ShiftRight:
                // Python shifts the sign in for a negative number, and zeros otherwise.
                return new Raw { Value = new Py($"{P(operands[l], PrecShift)} >> {ShiftCount(operands[r], right, computed)}", PrecShift), NonNegative = left.NonNegative, Top = left.Top };

            case IRBinaryOperator.Divide:
            case IRBinaryOperator.Remainder:
                return Division(op, computed, operands, l, left, r, right);

            default:
                throw new PythonEmitException($"Operator '{op}' on an integer is not handled by the Python emitter.");
        }
    }

    /// <summary>
    /// The count of a shift. C# uses its lowest five or six bits, which is done here for a
    /// constant; any other count is used as it is: one of 32 or more shifts that far, and Python
    /// refuses a negative one (ValueError).
    /// </summary>
    private static string ShiftCount(Py count, Raw flags, Number computed)
    {
        int limit = Bits(computed) == 64 ? 63 : 31;
        if (flags.Constant is long constant)
        {
            return (constant & limit).ToString(CultureInfo.InvariantCulture);
        }
        return P(count, PrecShift + 1);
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
            return Plain(new Py($"{P(operands[l], PrecMul)} {symbol} {P(operands[r], PrecMul + 1)}", PrecMul), true);
        }

        // Every operation in it is in parentheses, as everywhere: "(a // b) if ((a ^ b) >= 0) else (-((-a) // b))".
        Py a = operands.Name(l);
        string negated = "(-" + P(a, PrecAtom) + ")";
        if (right.Constant is long constant && constant > 0)
        {
            string c = P(operands[r], PrecMul + 1);
            return Plain(new Py($"({P(a, PrecMul)} {symbol} {c}) if ({P(a, PrecCompare + 1)} >= 0) else (-({negated} {symbol} {c}))", PrecConditional));
        }
        if (left.NonNegative)
        {
            Py d = operands.Name(r);
            return Plain(new Py($"({P(a, PrecMul)} {symbol} {P(d, PrecMul + 1)}) if ({P(d, PrecCompare + 1)} >= 0) else (-({negated} {symbol} {P(d, PrecMul + 1)}))", PrecConditional));
        }

        Py b = operands.Name(r);
        return Plain(new Py($"({P(a, PrecMul)} {symbol} {P(b, PrecMul + 1)}) if (({P(a, PrecBitXor)} ^ {P(b, PrecBitXor + 1)}) >= 0) else (-({negated} {symbol} {P(b, PrecMul + 1)}))", PrecConditional));
    }

    /// <summary>
    /// An integer of one kind as one of another kind. Only a cast the program wrote
    /// (<paramref name="wraps"/>) brings the value into the range of the new type; any other
    /// conversion is the same number.
    /// </summary>
    private static Raw IntConvert(Raw raw, Number from, Number to, bool wraps)
    {
        if (raw.Constant is long constant) return ConstantValue(to, Constant(to, constant));
        if (!wraps) return raw;
        bool unsigned = !IsSigned(to);
        return new Raw { Value = Wrap(raw.Value, to), NonNegative = unsigned, Top = unsigned && Bits(to) < 64 ? Most(to) : null };
    }

    private Raw IntCast(IRCast cast, PBlock pre)
    {
        Number to = Kind(cast.Type);
        Number from = Kind(cast.Operand.Type);

        if (cast.Operand is IRLiteral { Value: not null and not string } literal && from != Number.None)
        {
            long constant = IsReal(from) ? (long)Math.Truncate(ToDouble(literal.Value!)) : ToInt64(literal.Value!);
            return ConstantValue(to, Constant(to, constant));
        }

        if (IsReal(from))
        {
            // Towards zero, as C# converts. A cast to a type smaller than int brings the number into its range; see the top of the file for int and long.
            Py whole = new Py($"int({Expr(cast.Operand, pre).Text})", PrecAtom);
            return cast.IsWritten && Bits(to) < 32 ? new Raw { Value = Wrap(whole, to), NonNegative = !IsSigned(to) } : Plain(whole);
        }
        if (from == Number.Bool)
        {
            return new Raw { Value = new Py($"int({Expr(cast.Operand, pre).Text})", PrecAtom), NonNegative = true, Top = 1 };
        }
        if (!IsInteger(from)) return Plain(ExprCore(cast.Operand, pre));

        Raw operand = Int(cast.Operand, pre);
        if (cast.IsWritten && operand.Constant == null && Fits(from, to) && !CanLeaveRange(cast.Operand))
        {
            // The cast cannot change the value: "(long)k" of an int, "(int)c", "(int)color" (see the top of the file).
            return new Raw { Value = Atom($"int({operand.Value.Text})"), NonNegative = operand.NonNegative, Top = operand.Top };
        }
        return IntConvert(operand, from, to, cast.IsWritten);
    }

    /// <summary>
    /// True when an integer expression can give a number outside the range of its C# type
    /// although everything it reads holds a value of its type: Python computes the number
    /// itself where C# wraps it around. A cast of one brings the number back, so it is not a
    /// cast that cannot change the value.
    /// </summary>
    private static bool CanLeaveRange(IRExpression expression)
    {
        switch (expression)
        {
            case IRSequence sequence:
                return CanLeaveRange(sequence.Value);
            case IRConditional conditional:
                return CanLeaveRange(conditional.WhenTrue) || CanLeaveRange(conditional.WhenFalse);
            case IRAssignment assignment:
                return CanLeaveRange(assignment.Value);
            case IRCompoundAssignment or IRIncrement:
                return true;
            case IRCast { Kind: IRCastKind.Numeric } cast:
                // A cast the program wrote gives a value of its type. A conversion of C# is the same number.
                return !cast.IsWritten && CanLeaveRange(cast.Operand);
            case IRUnary unary:
                return unary.Operator == IRUnaryOperator.Negate || CanLeaveRange(unary.Operand);
            case IRBinary binary:
                switch (binary.Operator)
                {
                    case IRBinaryOperator.Add:
                    case IRBinaryOperator.Subtract:
                    case IRBinaryOperator.Multiply:
                    case IRBinaryOperator.Divide:
                    case IRBinaryOperator.ShiftLeft:
                        return true;
                    case IRBinaryOperator.Remainder:
                        // Smaller than the divisor.
                        return CanLeaveRange(binary.Right);
                    case IRBinaryOperator.ShiftRight:
                        return CanLeaveRange(binary.Left);
                    case IRBinaryOperator.BitwiseAnd:
                    case IRBinaryOperator.BitwiseOr:
                    case IRBinaryOperator.ExclusiveOr:
                        return CanLeaveRange(binary.Left) || CanLeaveRange(binary.Right);
                    default:
                        return false;
                }
            default:
                return false;
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Operators on everything else
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// An operand of a floating point operation. An integer that C# converts first is written
    /// as it is where the other operand is a float: Python converts it then, to the same number.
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
        if (operand is not IRCast { Kind: IRCastKind.Numeric, IsWritten: false } cast || !IsReal(Kind(cast.Type))) return false;
        if (cast.Operand is IRLiteral) return false;
        return IsInteger(Kind(cast.Operand.Type));
    }

    private Py Binary(IRBinary binary, PBlock pre)
    {
        IRBinaryOperator op = binary.Operator;
        if (IsLogical(op)) return Logical(binary, pre);

        Number leftKind = Kind(binary.Left.Type);
        Number rightKind = Kind(binary.Right.Type);
        Number kind = Kind(binary.Type);
        bool real = IsReal(leftKind) || IsReal(rightKind);
        if (!IsComparison(op) && IsInteger(kind) && IsInteger(leftKind) && IsInteger(rightKind)) return Int(binary, pre).Value;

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

    /// <summary>The operand of a sign. One that begins with a sign itself is in parentheses: "-(-x)", which reads as what it is.</summary>
    private static string Signed(Py operand)
    {
        string text = P(operand, PrecUnary);
        return text.StartsWith('-') || text.StartsWith('+') ? "(" + text + ")" : text;
    }

    private Py Unary(IRUnary unary, PBlock pre)
    {
        Py operand = Expr(unary.Operand, pre);
        switch (unary.Operator)
        {
            case IRUnaryOperator.Plus:
                return new Py("+" + Signed(operand), PrecUnary);
            case IRUnaryOperator.LogicalNot:
                return new Py("not " + P(operand, PrecNot), PrecNot);
            case IRUnaryOperator.Negate:
                return new Py("-" + Signed(operand), PrecUnary);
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

        // float and double are one type, and a bool stays what it is: only a cast the program wrote is written.
        if (cast.IsWritten && IsReal(to)) return new Py($"float({Expr(cast.Operand, pre).Text})", PrecAtom);
        if (cast.IsWritten && to == Number.Bool) return new Py($"bool({Expr(cast.Operand, pre).Text})", PrecAtom);
        return Expr(cast.Operand, pre);
    }
}

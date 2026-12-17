using System.Globalization;
using System.Text;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.BrightScript;

// Numbers.
//
// BrightScript has four kinds of number and a Boolean, and a value says which kind it is:
//
//   bool                                      Boolean
//   sbyte, byte, short, ushort, char, int     Integer       32 bits, signed, wraps around
//   uint, long, ulong                         LongInteger   64 bits, signed, wraps around
//   float                                     Float         single precision
//   double                                    Double
//   an enum                                   the number of its underlying type
//
// StoredAs is the one place that says so. A uint is a LongInteger, which holds every value of
// it: it compares, divides and prints as in C#, and it does not wrap around at 32 bits by
// itself. A ulong is the signed 64-bit integer, since BrightScript has nothing wider: a value
// from 2^63 up is a negative number there (SPEC.md, "Numbers on each target").
//
// Every number is used as BrightScript has it. No code brings the result of an operation back
// into the range of its C# type: a byte counted up from 255 is 256, and a uint counted up from
// 4294967295 is 4294967296. A cast the program wrote (IRCast.IsWritten) is what brings a number
// into a type:
//
//     (byte)x, (ushort)x, (char)x        x and 255, x and &hFFFF
//     (sbyte)x, (short)x                 ((x + 128) and 255) - 128
//     (uint)x                            x and &hFFFFFFFF&
//     (int)x of a uint, long or ulong    cs2x_i32(x), a function of the runtime
//     (int)x, (long)x of a float         Fix(x), cs2x_i64(x)
//     (long)x of an int                  x + 0&
//     (float)x, (double)x                x + 0!, x + 0#, and cs2x_f32(x) of a double
//
// BrightScript has no text for a cast, so a cast that cannot change the value and does not
// change the kind of number has none: "(int)c" of a char, "(int)(a + b)" of two int (the sum
// has wrapped around already), "(Color)n", "(long)u" of a uint. A cast to the type the value
// has already is written where a value of that type can have left its range: "(byte)b" of a
// byte and "(uint)u" of a uint.
//
// The kind of an operation is the kind of its most precise operand, as in C#, but a value
// keeps its own kind when it is stored: a variable that is given an Integer is an Integer, also
// where C# declared it as a long. So a conversion C# makes by itself (an int stored in a long
// or a double) is written where the value is stored ("x + 0&", "x + 0#"), and nowhere else:
// not on an operand whose other operand has the kind already, and not on an argument or a
// returned value, because a parameter and a result of a function are declared with their kind
// ("as longinteger") and BrightScript converts there.
//
// The operators are those of BrightScript: "\" divides whole numbers and "mod" is the
// remainder, both towards zero as in C#; "and", "or" and "not" are bitwise on numbers; there
// is no exclusive or, which is "(a or b) - (a and b)", and "~" of a uint is "&hFFFFFFFF& - x",
// its value with 32 bits turned ("not" turns 64). "<<" and ">>" work on 32 bits and shift
// zeros in (">>" of a negative int is a large number, not the arithmetic shift of C#), and a
// count of 32 or more is an error of BrightScript. A LongInteger is shifted by multiplying or
// dividing by a power of two (a constant count), or by a function of the runtime.
public sealed partial class BrightScriptEmitter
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

    /// <summary>The kinds of value of BrightScript a number of C# is, from the least precise to the most.</summary>
    private enum Stored
    {
        None,
        Bool,
        Integer,
        Long,
        Float,
        Double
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

    /// <summary>
    /// What a number of C# is in BrightScript. This is the one place that decides it: a uint is
    /// a LongInteger and a ulong the signed LongInteger, and everything else follows from here.
    /// </summary>
    private static Stored StoredAs(Number kind)
    {
        return kind switch
        {
            Number.Bool => Stored.Bool,
            Number.I8 or Number.U8 or Number.I16 or Number.U16 or Number.I32 => Stored.Integer,
            Number.U32 or Number.I64 or Number.U64 => Stored.Long,
            Number.F32 => Stored.Float,
            Number.F64 => Stored.Double,
            _ => Stored.None
        };
    }

    private static Stored StoredAs(IRType type) => StoredAs(Kind(type));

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

    /// <summary>True when every value of <paramref name="from"/> is a value of <paramref name="to"/>.</summary>
    private static bool Fits(Number from, Number to)
    {
        if (from == to) return true;
        if (IsSigned(from)) return IsSigned(to) && Bits(to) >= Bits(from);
        return IsSigned(to) ? Bits(to) > Bits(from) : Bits(to) >= Bits(from);
    }

    /// <summary>The type a parameter or a result of a function is declared with; null for one that has none (a reference, a struct, a string).</summary>
    private static string? DeclaredAs(IRType type)
    {
        return StoredAs(type) switch
        {
            Stored.Bool => "boolean",
            Stored.Integer => "integer",
            Stored.Long => "longinteger",
            Stored.Float => "float",
            Stored.Double => "double",
            _ => null
        };
    }

    /// <summary>Zero as a value of a kind.</summary>
    private static string Zero(Stored stored)
    {
        return stored switch
        {
            Stored.Bool => "false",
            Stored.Integer => "0",
            Stored.Long => "0&",
            Stored.Float => "0!",
            Stored.Double => "0#",
            _ => "invalid"
        };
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
            _ => throw new BrightScriptEmitException($"Internal error: a constant of type '{value.GetType().Name}' is no integer.")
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

    /// <summary>The value of an integer constant in the range of <paramref name="kind"/>.</summary>
    private static long Constant(Number kind, long number)
    {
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

    /// <summary>
    /// An integer constant. A number of ten digits is a Double to BrightScript, whatever its
    /// value, so an Integer that long is written in hexadecimal, which is an Integer.
    /// </summary>
    private static Brs IntegerLiteral(Number kind, long value)
    {
        CultureInfo culture = CultureInfo.InvariantCulture;
        long number = Constant(kind, value);
        if (StoredAs(kind) == Stored.Long)
        {
            if (number == long.MinValue) return Atom("&h8000000000000000&");
            return new Brs(number.ToString(culture) + "&", number < 0 ? PrecUnary : PrecAtom);
        }
        if (number > -1000000000 && number < 1000000000) return new Brs(number.ToString(culture), number < 0 ? PrecUnary : PrecAtom);
        return Atom("&h" + unchecked((uint)number).ToString("X8", culture));
    }

    private static Brs RealLiteral(Number kind, double value)
    {
        if (double.IsNaN(value)) return Atom("cs2x_nan()");
        if (double.IsPositiveInfinity(value)) return Atom("cs2x_infinity()");
        if (double.IsNegativeInfinity(value)) return new Brs("-cs2x_infinity()", PrecUnary);

        // The shortest text that gives the value back. An exponent with "D" makes a Double and one
        // with "E" a Float; without an exponent the mark at the end says which ("#", "!").
        string text;
        if (kind == Number.F32)
        {
            text = ((float)value).ToString("R", CultureInfo.InvariantCulture);
            if (text.IndexOf('E') < 0) text += "!";
        }
        else
        {
            text = value.ToString("R", CultureInfo.InvariantCulture);
            text = text.IndexOf('E') < 0 ? text + "#" : text.Replace('E', 'D');
        }
        return new Brs(text, text[0] == '-' ? PrecUnary : PrecAtom);
    }

    /// <summary>
    /// A string as a literal, in ASCII. BrightScript has no escape in a string but "" for a
    /// quotation mark: every character that is not printable ASCII is Chr() of its number,
    /// joined to the text around it. A character above U+FFFF is one character in BrightScript
    /// (two in C#).
    /// </summary>
    internal static Brs StringLiteral(string text)
    {
        var parts = new List<string>();
        var run = new StringBuilder();

        void EndRun()
        {
            if (run.Length == 0) return;
            parts.Add("\"" + run + "\"");
            run.Clear();
        }

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (c == '"')
            {
                run.Append("\"\"");
            }
            else if (c >= ' ' && c <= '~')
            {
                run.Append(c);
            }
            else
            {
                int code = c;
                if (char.IsHighSurrogate(c) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
                {
                    code = char.ConvertToUtf32(c, text[i + 1]);
                    i++;
                }
                EndRun();
                parts.Add("Chr(" + code.ToString(CultureInfo.InvariantCulture) + ")");
            }
        }
        EndRun();
        if (parts.Count == 0) return Atom("\"\"");
        return parts.Count == 1 ? Atom(parts[0]) : new Brs(string.Join(" + ", parts), PrecAdd);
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
    private static Brs Literal(IRType type, object? value)
    {
        if (value == null) return Atom("invalid");
        if (value is string text) return StringLiteral(text);
        return NumberLiteral(LiteralKind(type, value), value);
    }

    private static Brs NumberLiteral(Number kind, object value)
    {
        if (kind == Number.Bool) return Atom(ToInt64(value) != 0 ? "true" : "false");
        if (IsReal(kind)) return RealLiteral(kind, ToDouble(value));
        if (value is float or double) return IntegerLiteral(kind, (long)Math.Truncate(ToDouble(value)));
        return IntegerLiteral(kind, ToInt64(value));
    }

    // ---------------------------------------------------------------------------------------------
    // Conversions
    // ---------------------------------------------------------------------------------------------

    private static bool IsComparison(IRBinaryOperator op)
    {
        return op is IRBinaryOperator.Equal or IRBinaryOperator.NotEqual or IRBinaryOperator.LessThan or IRBinaryOperator.LessThanOrEqual
            or IRBinaryOperator.GreaterThan or IRBinaryOperator.GreaterThanOrEqual;
    }

    private static bool IsLogical(IRBinaryOperator op) => op is IRBinaryOperator.LogicalAnd or IRBinaryOperator.LogicalOr;

    /// <summary>
    /// True for a conversion C# made by itself that BrightScript makes as well wherever a value of
    /// the wider kind is asked for: the number is the same, only its kind is narrower.
    /// </summary>
    private static bool IsWidening(IRExpression expression)
    {
        if (expression is not IRCast { Kind: IRCastKind.Numeric, IsWritten: false } cast || cast.Operand is IRLiteral) return false;
        Stored from = StoredAs(cast.Operand.Type);
        Stored to = StoredAs(cast.Type);
        return from >= Stored.Integer && to > from;
    }

    /// <summary>
    /// What is written for a number where BrightScript converts by itself: the other operand of
    /// an operation has the kind, or the value is passed to a parameter or returned as a result
    /// that is declared with it.
    /// </summary>
    private static IRExpression Bare(IRExpression expression)
    {
        while (IsWidening(expression)) expression = ((IRCast)expression).Operand;
        return expression;
    }

    /// <summary>A number where a value of its kind or of a narrower one will do.</summary>
    private Brs Loose(IRExpression expression, PBlock pre) => Expr(Bare(expression), pre);

    /// <summary>A value brought into the range of a type of 8 or 16 bits: what a cast the program wrote does.</summary>
    private static Brs Wrap(Brs value, Number kind)
    {
        switch (kind)
        {
            case Number.U8: return new Brs($"{P(value, PrecAnd)} and 255", PrecAnd);
            case Number.U16: return new Brs($"{P(value, PrecAnd)} and &hFFFF", PrecAnd);
            case Number.I8: return new Brs($"(({P(value, PrecAdd)} + 128) and 255) - 128", PrecAdd);
            case Number.I16: return new Brs($"(({P(value, PrecAdd)} + 32768) and &hFFFF) - 32768", PrecAdd);
            default: return value;
        }
    }

    /// <summary>A conversion between numbers.</summary>
    private Brs NumericCast(IRCast cast, PBlock pre)
    {
        Number from = Kind(cast.Operand.Type);
        Number to = Kind(cast.Type);
        if (from == Number.None || to == Number.None) return Expr(cast.Operand, pre);

        if (cast.Operand is IRLiteral { Value: not null and not string } literal)
        {
            // A constant is written as the type it is converted to.
            object value = literal.Value!;
            if (to == Number.Bool || from == Number.Bool) return NumberLiteral(to, value);
            if (IsReal(to)) return RealLiteral(to, from == Number.U64 && value is ulong large ? large : ToDouble(value));
            return IntegerLiteral(to, IsReal(from) ? (long)Math.Truncate(ToDouble(value)) : ToInt64(value));
        }

        Brs operand = Expr(cast.Operand, pre);
        Stored source = StoredAs(from);
        Stored target = StoredAs(to);
        if (source == Stored.Bool || target == Stored.Bool) return operand;

        switch (target)
        {
            case Stored.Integer:
                {
                    Brs whole = source switch
                    {
                        Stored.Integer => operand,
                        Stored.Long => Atom($"cs2x_i32({operand.Text})"),
                        _ => Atom($"Fix({operand.Text})")
                    };
                    // Only a cast the program wrote brings a number into a type of 8 or 16 bits.
                    // One to a type that holds every value of the type it is cast from changes nothing; one to the type the value has already brings it back into it.
                    bool narrows = cast.IsWritten && Bits(to) < 32 && !(source == Stored.Integer && from != to && Fits(from, to));
                    return narrows ? Wrap(whole, to) : whole;
                }

            case Stored.Long:
                switch (source)
                {
                    case Stored.Integer:
                        // "(uint)x" of a signed number is its 32 bits.
                        if (to == Number.U32 && cast.IsWritten && IsSigned(from)) return new Brs($"{P(operand, PrecAnd)} and &hFFFFFFFF&", PrecAnd);
                        return new Brs($"{P(operand, PrecAdd)} + 0&", PrecAdd);
                    case Stored.Long:
                        // "(uint)x" of a uint as well: the cast to the type a value has already is what brings it back into the type.
                        if (to == Number.U32 && cast.IsWritten) return new Brs($"{P(operand, PrecAnd)} and &hFFFFFFFF&", PrecAnd);
                        return operand;
                    default:
                        return Atom($"cs2x_i64({operand.Text})");
                }

            case Stored.Float:
                if (source == Stored.Float) return operand;
                if (source == Stored.Double) return Atom($"cs2x_f32({operand.Text})");
                return new Brs($"{P(operand, PrecAdd)} + 0!", PrecAdd);

            default:
                if (source == Stored.Double) return operand;
                return new Brs($"{P(operand, PrecAdd)} + 0#", PrecAdd);
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Operators
    // ---------------------------------------------------------------------------------------------

    private Brs Binary(IRBinary binary, PBlock pre)
    {
        IRBinaryOperator op = binary.Operator;
        if (IsLogical(op)) return Logical(binary, pre);

        Number leftKind = Kind(binary.Left.Type);
        Number rightKind = Kind(binary.Right.Type);

        if (leftKind == Number.None || rightKind == Number.None)
        {
            if (op is not (IRBinaryOperator.Equal or IRBinaryOperator.NotEqual))
            {
                throw new BrightScriptEmitException($"Operator '{op}' on '{binary.Left.Type.FullName}' and '{binary.Right.Type.FullName}' is not handled by the BrightScript emitter (in '{_fn.Method.DisplayName}').");
            }
            return ReferenceEquality(binary, pre);
        }

        var operands = new Operands(this, pre);
        Brs Infix(string symbol, int prec, int l, int r) => new Brs($"{P(operands[l], prec)} {symbol} {P(operands[r], prec + 1)}", prec);

        if (IsComparison(op))
        {
            // BrightScript compares two numbers of different kinds by their values.
            int l = operands.Add(binary.Left, Loose);
            int r = operands.Add(binary.Right, Loose);
            string symbol = op switch
            {
                IRBinaryOperator.Equal => "=",
                IRBinaryOperator.NotEqual => "<>",
                IRBinaryOperator.LessThan => "<",
                IRBinaryOperator.LessThanOrEqual => "<=",
                IRBinaryOperator.GreaterThan => ">",
                _ => ">="
            };
            return Infix(symbol, PrecCompare, l, r);
        }

        if (leftKind == Number.Bool && rightKind == Number.Bool)
        {
            int l = operands.Add(binary.Left);
            int r = operands.Add(binary.Right);
            switch (op)
            {
                case IRBinaryOperator.BitwiseAnd:
                case IRBinaryOperator.BitwiseOr:
                    // "and" and "or" of BrightScript leave the right side out where the left one decides. "&" and
                    // "|" of C# evaluate both: a right side that does something is evaluated first.
                    if (IRAnalysis.HasSideEffects(binary.Right))
                    {
                        operands.Name(l);
                        operands.Name(r);
                    }
                    return op == IRBinaryOperator.BitwiseAnd ? Infix("and", PrecAnd, l, r) : Infix("or", PrecOr, l, r);
                case IRBinaryOperator.ExclusiveOr:
                    return Infix("<>", PrecCompare, l, r);
                default:
                    throw new BrightScriptEmitException($"Operator '{op}' on a bool is not handled by the BrightScript emitter.");
            }
        }

        Number kind = Kind(binary.Type);
        Stored stored = StoredAs(kind);
        if (op is IRBinaryOperator.ShiftLeft or IRBinaryOperator.ShiftRight) return Shift(binary, operands);

        // One operand may keep a narrower kind: the operation has the kind of the other one.
        bool leftBare = IsWidening(binary.Left) && !IsWidening(binary.Right) && StoredAs(binary.Right.Type) == stored;
        bool rightBare = !leftBare && IsWidening(binary.Right) && StoredAs(binary.Left.Type) == stored;
        int left = leftBare ? operands.Add(binary.Left, Loose) : operands.Add(binary.Left);
        int right = rightBare ? operands.Add(binary.Right, Loose) : operands.Add(binary.Right);

        if (IsReal(kind))
        {
            switch (op)
            {
                case IRBinaryOperator.Add: return Infix("+", PrecAdd, left, right);
                case IRBinaryOperator.Subtract: return Infix("-", PrecAdd, left, right);
                case IRBinaryOperator.Multiply: return Infix("*", PrecMul, left, right);
                case IRBinaryOperator.Divide: return Infix("/", PrecMul, left, right);
                case IRBinaryOperator.Remainder: return Atom($"{(stored == Stored.Float ? "cs2x_fmod32" : "cs2x_fmod")}({operands[left].Text}, {operands[right].Text})");
                default: throw new BrightScriptEmitException($"Operator '{op}' on a floating point number is not handled by the BrightScript emitter.");
            }
        }

        switch (op)
        {
            case IRBinaryOperator.Add: return Infix("+", PrecAdd, left, right);
            case IRBinaryOperator.Subtract: return Infix("-", PrecAdd, left, right);
            case IRBinaryOperator.Multiply: return Infix("*", PrecMul, left, right);
            case IRBinaryOperator.BitwiseAnd: return Infix("and", PrecAnd, left, right);
            case IRBinaryOperator.BitwiseOr: return Infix("or", PrecOr, left, right);

            case IRBinaryOperator.ExclusiveOr:
                {
                    // BrightScript has no exclusive or: the bits either has, without the bits both have.
                    Brs a = operands.Name(left);
                    Brs b = operands.Name(right);
                    return new Brs($"({a.Text} or {b.Text}) - ({a.Text} and {b.Text})", PrecAdd);
                }

            case IRBinaryOperator.Divide:
            case IRBinaryOperator.Remainder:
                {
                    if (_options.ArithmeticChecks && !(binary.Right is IRLiteral { Value: not null } divisor && ToInt64(divisor.Value!) is not (0 or -1)))
                    {
                        // A statement of its own tests the divisor: zero, and for a division the smallest number divided by -1.
                        Brs dividend = operands.Name(left);
                        Brs by = operands.Name(right);
                        bool overflows = IsSigned(kind) && op == IRBinaryOperator.Divide;
                        string smallest = !overflows ? "invalid" : stored == Stored.Long ? "&h8000000000000000&" : "&h80000000";
                        operands.Pre.Add($"cs2x_divide_check({by.Text}, {dividend.Text}, {smallest})");
                    }
                    return op == IRBinaryOperator.Divide ? Infix("\\", PrecMul, left, right) : Infix("mod", PrecMul, left, right);
                }

            default:
                throw new BrightScriptEmitException($"Operator '{op}' on an integer is not handled by the BrightScript emitter.");
        }
    }

    /// <summary>
    /// "&lt;&lt;" and "&gt;&gt;". An Integer has both in BrightScript, on its 32 bits and with zeros shifted
    /// in. C# uses the lowest five or six bits of the count, which is done here for a constant;
    /// any other count is used as it is. A LongInteger has no shift: one by a constant is a
    /// multiplication or, for a uint, which is never negative, a division by a power of two; any
    /// other one is a function of the runtime.
    /// </summary>
    private Brs Shift(IRBinary binary, Operands operands)
    {
        bool left = binary.Operator == IRBinaryOperator.ShiftLeft;
        Number kind = Kind(binary.Left.Type);
        if (kind is Number.I8 or Number.U8 or Number.I16 or Number.U16) kind = Number.I32;
        int value = operands.Add(binary.Left);
        IRExpression counted = Bare(binary.Right);
        long? constant = counted is IRLiteral { Value: not null and not string } literal ? ToInt64(literal.Value!) : null;

        if (StoredAs(kind) == Stored.Integer)
        {
            string count = constant is long known
                ? (known & 31).ToString(CultureInfo.InvariantCulture)
                : P(operands[operands.Add(counted)], PrecShift + 1);
            return new Brs($"{P(operands[value], PrecShift)} {(left ? "<<" : ">>")} {count}", PrecShift);
        }

        if (constant is long by)
        {
            int bits = (int)(by & 63);
            if (bits == 0) return operands[value];
            if (left && bits < 63) return new Brs($"{P(operands[value], PrecMul)} * {(1L << bits).ToString(CultureInfo.InvariantCulture)}&", PrecMul);
            if (!left && kind == Number.U32 && bits < 63) return new Brs($"{P(operands[value], PrecMul)} \\ {(1L << bits).ToString(CultureInfo.InvariantCulture)}&", PrecMul);
            string function = left ? "cs2x_shl64" : kind == Number.U64 ? "cs2x_shru64" : "cs2x_shr64";
            return Atom($"{function}({operands[value].Text}, {bits.ToString(CultureInfo.InvariantCulture)})");
        }

        int other = operands.Add(counted);
        string name = left ? "cs2x_shl64" : kind == Number.U64 ? "cs2x_shru64" : "cs2x_shr64";
        return Atom($"{name}({operands[value].Text}, {operands[other].Text})");
    }

    /// <summary>
    /// "==" and "!=" of two references. Null is invalid, which "=" compares with anything. Two
    /// objects are the same object when a key that is set in one is found in the other, which a
    /// function of the runtime tests: BrightScript has no operator for it.
    /// </summary>
    private Brs ReferenceEquality(IRBinary binary, PBlock pre)
    {
        bool equal = binary.Operator == IRBinaryOperator.Equal;
        var operands = new Operands(this, pre);
        int l = operands.Add(binary.Left);
        int r = operands.Add(binary.Right);

        bool IsNull(IRExpression side)
        {
            side = StripSequences(side);
            while (side is IRCast { Kind: IRCastKind.Upcast } cast) side = StripSequences(cast.Operand);
            return side is IRLiteral { Value: null };
        }

        if (IsNull(binary.Left) || IsNull(binary.Right))
        {
            return new Brs($"{P(operands[l], PrecCompare + 1)} {(equal ? "=" : "<>")} {P(operands[r], PrecCompare + 1)}", PrecCompare);
        }

        IRType leftType = binary.Left.Type;
        IRType rightType = binary.Right.Type;
        string function;
        if (IsString(leftType) && IsString(rightType)) function = "cs2x_same_string";
        else if (IsDelegate(leftType) || IsDelegate(rightType)) function = "cs2x_delegate_eq";
        else if (IsEmittedClass(leftType) && IsEmittedClass(rightType) && !ReferenceEquals(leftType, _program.ObjectType) && !ReferenceEquals(rightType, _program.ObjectType)) function = "cs2x_same_object";
        else function = "cs2x_same";

        string same = $"{function}({operands[l].Text}, {operands[r].Text})";
        return equal ? Atom(same) : new Brs("not " + same, PrecNot);
    }

    /// <summary>The operand of a sign. One that begins with a sign itself is in parentheses: "-(-x)", which reads as what it is.</summary>
    private static string Signed(Brs operand)
    {
        string text = P(operand, PrecUnary);
        return text.StartsWith('-') || text.StartsWith('+') ? "(" + text + ")" : text;
    }

    private Brs Unary(IRUnary unary, PBlock pre)
    {
        if (unary.Operator == IRUnaryOperator.Negate && unary.Operand is IRLiteral { Value: not null and not string and not bool } literal)
        {
            // A negative constant is that number.
            Number kind = Kind(unary.Type);
            if (IsReal(kind)) return RealLiteral(kind, -ToDouble(literal.Value!));
            if (IsInteger(kind)) return IntegerLiteral(kind, unchecked(-ToInt64(literal.Value!)));
        }

        Brs operand = Expr(unary.Operand, pre);
        switch (unary.Operator)
        {
            case IRUnaryOperator.Plus:
                // "+x" does nothing to a number, and BrightScript has no such sign in every place: the number itself.
                return operand;
            case IRUnaryOperator.LogicalNot:
                return new Brs("not " + P(operand, PrecNot), PrecNot);
            case IRUnaryOperator.Negate:
                return new Brs("-" + Signed(operand), PrecUnary);
            case IRUnaryOperator.BitwiseNot:
                // "not" of a LongInteger turns all 64 bits, which is below zero for a uint. The value of
                // a uint with its 32 bits turned is this difference, which costs what "not" costs.
                if (Kind(unary.Type) == Number.U32) return new Brs($"&hFFFFFFFF& - {P(operand, PrecMul)}", PrecAdd);
                return new Brs("not " + P(operand, PrecNot), PrecNot);
            default:
                throw new BrightScriptEmitException($"Operator '{unary.Operator}' is not handled by the BrightScript emitter.");
        }
    }
}

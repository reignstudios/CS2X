using System.Globalization;
using System.Text;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.Java;

// Numbers.
//
// Java has the primitives boolean, byte, short, char, int, long, float and double, and of the
// integers only char is unsigned. A C# integer is the Java primitive of its size:
//
//   sbyte, byte      byte          int, uint        int
//   short            short         long, ulong      long         (nint and nuint are 64 bits)
//   ushort, char     char          float, double    float, double
//
// The bits are the same, so +, -, *, &, |, ^, <<, == and != give the right bits whatever the
// sign. What differs is written out: an unsigned value is divided, compared and shifted right
// with the unsigned operations of Java, and it is widened without its sign ("b & 0xFF").
//
// Java computes with int where an operand is smaller, as C# does, so the result of an operation
// on small types is converted back to the type C# gives it. What Java does where C# leaves the
// result open is kept: a floating point value out of range converts to the nearest integer,
// and an integer division by zero is an error of Java (ArithmeticException).
public sealed partial class JavaEmitter
{
    /// <summary>The kinds of number: what a primitive is in Java, and whether it has a sign.</summary>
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

    private static string JavaName(Number kind)
    {
        return kind switch
        {
            Number.Bool => "boolean",
            Number.I8 or Number.U8 => "byte",
            Number.I16 => "short",
            Number.U16 => "char",
            Number.I32 or Number.U32 => "int",
            Number.I64 or Number.U64 => "long",
            Number.F32 => "float",
            Number.F64 => "double",
            _ => throw new JavaEmitException("Internal error: a type that is no number was asked for as a Java primitive.")
        };
    }

    private static bool IsReal(Number kind) => kind is Number.F32 or Number.F64;

    private static bool IsSmall(Number kind) => kind is Number.I8 or Number.U8 or Number.I16 or Number.U16;

    /// <summary>The kind Java computes in: int for everything smaller.</summary>
    private static Number Promote(Number kind) => IsSmall(kind) ? Number.I32 : kind;

    private static string CastTo(string type, string text) => $"(({type}) {text})";

    /// <summary>An operand of an operation that depends on the value: a byte of C# has no sign, the byte of Java has.</summary>
    private static string Operand(Number kind, string text) => kind == Number.U8 ? $"({text} & 0xFF)" : text;

    /// <summary>
    /// Converts a number. The text that comes back has the Java type of <paramref name="to"/>,
    /// so a conversion Java would make by itself is written as well.
    /// </summary>
    private static string Convert(Number from, Number to, string text)
    {
        if (from == to || from == Number.None || to == Number.None || from == Number.Bool || to == Number.Bool) return text;

        if (IsReal(from))
        {
            if (IsReal(to)) return CastTo(JavaName(to), text);

            // Java converts to int and long by itself; what is above the range of the signed type goes through long.
            if (to == Number.U32) return $"((int) (long) {text})";
            if (to == Number.U64) return $"{Runtime}.Numbers.doubleToUInt64({(from == Number.F32 ? "(double) " + text : Unwrap(text))})";
            return CastTo(JavaName(to), text);
        }

        if (IsReal(to))
        {
            if (from == Number.U32) return CastTo(JavaName(to), $"({text} & 0xFFFFFFFFL)");
            if (from == Number.U64) return $"{Runtime}.Numbers.{(to == Number.F64 ? "uint64ToDouble" : "uint64ToSingle")}({Unwrap(text)})";
            return CastTo(JavaName(to), Operand(from, text));
        }

        switch (to)
        {
            case Number.I8:
            case Number.U8:
                return from is Number.I8 or Number.U8 ? text : CastTo("byte", text);
            case Number.I16:
                return CastTo("short", Operand(from, text));
            case Number.U16:
                return CastTo("char", Operand(from, text));
            case Number.I32:
            case Number.U32:
                if (from is Number.I32 or Number.U32) return text;
                return from == Number.U8 ? Operand(from, text) : CastTo("int", text);
            default:
                if (from is Number.I64 or Number.U64) return text;
                if (from == Number.U32) return $"({text} & 0xFFFFFFFFL)";
                return CastTo("long", Operand(from, text));
        }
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
            _ => throw new JavaEmitException($"Internal error: a constant of type '{value.GetType().Name}' is no integer.")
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

    private static string Signed(string text) => text.Length > 0 && text[0] == '-' ? $"({text})" : text;

    private static string IntegerLiteral(Number kind, long value)
    {
        CultureInfo culture = CultureInfo.InvariantCulture;
        switch (kind)
        {
            case Number.I8:
            case Number.U8:
                return $"((byte) {unchecked((sbyte)value).ToString(culture)})";
            case Number.I16:
                return $"((short) {unchecked((short)value).ToString(culture)})";
            case Number.U16:
                return CharLiteral(unchecked((char)value));
            case Number.I32:
            case Number.U32:
                return Signed(unchecked((int)value).ToString(culture));
            default:
                return Signed(value.ToString(culture) + "L");
        }
    }

    private static string CharLiteral(char value)
    {
        if (value >= ' ' && value <= '~' && value != '\'' && value != '\\') return "'" + value + "'";
        return $"((char) {((int)value).ToString(CultureInfo.InvariantCulture)})";
    }

    private static string RealLiteral(Number kind, double value)
    {
        string type = kind == Number.F32 ? "java.lang.Float" : "java.lang.Double";
        if (double.IsNaN(value)) return type + ".NaN";
        if (double.IsPositiveInfinity(value)) return type + ".POSITIVE_INFINITY";
        if (double.IsNegativeInfinity(value)) return type + ".NEGATIVE_INFINITY";

        // The shortest text that gives the value back; Java reads "1E+20d" and "-0d".
        string text = kind == Number.F32
            ? ((float)value).ToString("R", CultureInfo.InvariantCulture) + "f"
            : value.ToString("R", CultureInfo.InvariantCulture) + "d";
        return Signed(text);
    }

    /// <summary>
    /// A string as a Java literal, in ASCII. A Java compiler reads "\uXXXX" before anything
    /// else, so an escape of that form may not stand for a line end, a quote or a backslash:
    /// characters below 256 are written with the escapes that are read later.
    /// </summary>
    internal static string StringLiteral(string text)
    {
        var builder = new StringBuilder(text.Length + 2);
        builder.Append('"');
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
                    else if (c < 256) builder.Append('\\').Append(System.Convert.ToString(c, 8).PadLeft(3, '0'));
                    else builder.Append("\\u").Append(((int)c).ToString("X4", CultureInfo.InvariantCulture));
                    break;
            }
        }
        builder.Append('"');
        return builder.ToString();
    }

    /// <summary>A constant as an expression of the Java type of <paramref name="type"/>.</summary>
    private static string Literal(IRType type, object? value)
    {
        if (value == null) return "null";
        if (value is string text) return StringLiteral(text);

        Number kind = Kind(type);
        if (kind == Number.None)
        {
            // The type says nothing (a constant typed as object): the value does.
            kind = value switch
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

        if (kind == Number.Bool) return ToInt64(value) != 0 ? "true" : "false";
        if (IsReal(kind)) return RealLiteral(kind, ToDouble(value));
        return IntegerLiteral(kind, ToInt64(value));
    }

    private static string Literal(IRLiteral literal) => Literal(literal.Type, literal.Value);

    /// <summary>The value a variable starts with, where the place it is written says its type: a declaration, a return.</summary>
    private static string ZeroText(IRType type)
    {
        Number kind = Kind(type);
        return kind == Number.None ? "null" : kind == Number.Bool ? "false" : "0";
    }

    /// <summary>default(T) as an expression of the Java type of T.</summary>
    private string DefaultValue(IRType type)
    {
        if (type.Kind == IRTypeKind.Struct) return $"new {_names.Type(type)}()";
        return Kind(type) switch
        {
            Number.None => "null",
            Number.Bool => "false",
            Number.I8 or Number.U8 => "((byte) 0)",
            Number.I16 => "((short) 0)",
            Number.U16 => "((char) 0)",
            Number.I32 or Number.U32 => "0",
            Number.I64 or Number.U64 => "0L",
            Number.F32 => "0f",
            _ => "0d"
        };
    }

    // ---------------------------------------------------------------------------------------------
    // Operators
    // ---------------------------------------------------------------------------------------------

    private static string Symbol(IRBinaryOperator op)
    {
        return op switch
        {
            IRBinaryOperator.Add => "+",
            IRBinaryOperator.Subtract => "-",
            IRBinaryOperator.Multiply => "*",
            IRBinaryOperator.Divide => "/",
            IRBinaryOperator.Remainder => "%",
            IRBinaryOperator.ShiftLeft => "<<",
            IRBinaryOperator.ShiftRight => ">>",
            IRBinaryOperator.BitwiseAnd => "&",
            IRBinaryOperator.BitwiseOr => "|",
            IRBinaryOperator.ExclusiveOr => "^",
            IRBinaryOperator.LogicalAnd => "&&",
            IRBinaryOperator.LogicalOr => "||",
            IRBinaryOperator.Equal => "==",
            IRBinaryOperator.NotEqual => "!=",
            IRBinaryOperator.LessThan => "<",
            IRBinaryOperator.LessThanOrEqual => "<=",
            IRBinaryOperator.GreaterThan => ">",
            IRBinaryOperator.GreaterThanOrEqual => ">=",
            _ => throw new JavaEmitException($"Operator '{op}' is not handled by the Java emitter.")
        };
    }

    private static bool IsComparison(IRBinaryOperator op)
    {
        return op is IRBinaryOperator.Equal or IRBinaryOperator.NotEqual or IRBinaryOperator.LessThan or IRBinaryOperator.LessThanOrEqual
            or IRBinaryOperator.GreaterThan or IRBinaryOperator.GreaterThanOrEqual;
    }

    /// <summary>
    /// A binary operation on two operands that are already Java expressions of the types
    /// <paramref name="leftType"/> and <paramref name="rightType"/>. The text that comes back
    /// has the Java type of <paramref name="resultType"/>.
    /// </summary>
    private static string BinaryText(IRBinaryOperator op, IRType resultType, IRType leftType, IRType rightType, string left, string right)
    {
        Number leftKind = Kind(leftType);
        Number rightKind = Kind(rightType);
        string symbol = Symbol(op);

        if (op is IRBinaryOperator.LogicalAnd or IRBinaryOperator.LogicalOr) return $"({left} {symbol} {right})";

        // References, and bool: Java's operators are those of C#.
        if (leftKind is Number.None or Number.Bool || rightKind is Number.None or Number.Bool) return $"({left} {symbol} {right})";

        Number kind = Promote(leftKind);
        bool is32 = kind == Number.U32 || Promote(rightKind) == Number.U32;
        bool is64 = kind == Number.U64 || Promote(rightKind) == Number.U64;

        if (op is IRBinaryOperator.Equal or IRBinaryOperator.NotEqual)
        {
            // Two values of one small type have the same bits above them.
            if (leftKind == rightKind) return $"({left} {symbol} {right})";
            return $"({Operand(leftKind, left)} {symbol} {Operand(rightKind, right)})";
        }

        left = Operand(leftKind, left);
        right = Operand(rightKind, right);

        if (IsComparison(op))
        {
            if (is64 && !IsReal(kind)) return $"(java.lang.Long.compareUnsigned({Unwrap(left)}, {Unwrap(right)}) {symbol} 0)";
            if (is32 && !IsReal(kind)) return $"(java.lang.Integer.compareUnsigned({Unwrap(left)}, {Unwrap(right)}) {symbol} 0)";
            return $"({left} {symbol} {right})";
        }

        string raw;
        switch (op)
        {
            case IRBinaryOperator.Divide when kind == Number.U32:
                raw = $"java.lang.Integer.divideUnsigned({Unwrap(left)}, {Unwrap(right)})";
                break;
            case IRBinaryOperator.Divide when kind == Number.U64:
                raw = $"java.lang.Long.divideUnsigned({Unwrap(left)}, {Unwrap(right)})";
                break;
            case IRBinaryOperator.Remainder when kind == Number.U32:
                raw = $"java.lang.Integer.remainderUnsigned({Unwrap(left)}, {Unwrap(right)})";
                break;
            case IRBinaryOperator.Remainder when kind == Number.U64:
                raw = $"java.lang.Long.remainderUnsigned({Unwrap(left)}, {Unwrap(right)})";
                break;
            case IRBinaryOperator.ShiftRight when kind is Number.U32 or Number.U64:
                raw = $"({left} >>> {right})";
                break;
            default:
                raw = $"({left} {symbol} {right})";
                break;
        }

        // A shift has the type of its left operand; every other operation the wider of the two.
        Number computed = kind;
        if (op is not (IRBinaryOperator.ShiftLeft or IRBinaryOperator.ShiftRight))
        {
            Number other = Promote(rightKind);
            if (IsReal(other) || IsReal(computed)) computed = other == Number.F64 || computed == Number.F64 ? Number.F64 : Number.F32;
            else if (other is Number.I64 or Number.U64 && computed is not (Number.I64 or Number.U64)) computed = other;
        }
        return Convert(computed, Kind(resultType), raw);
    }

    private static string UnaryText(IRUnaryOperator op, IRType resultType, IRType operandType, string operand)
    {
        Number kind = Kind(operandType);
        switch (op)
        {
            case IRUnaryOperator.Plus:
                return Convert(kind, Kind(resultType), operand);
            case IRUnaryOperator.LogicalNot:
                return $"(!{operand})";
            case IRUnaryOperator.Negate:
                return Convert(Promote(kind), Kind(resultType), $"(-{Operand(kind, operand)})");
            case IRUnaryOperator.BitwiseNot:
                return Convert(Promote(kind), Kind(resultType), $"(~{Operand(kind, operand)})");
            default:
                throw new JavaEmitException($"Operator '{op}' is not handled by the Java emitter.");
        }
    }
}

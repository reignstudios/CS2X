using System.Globalization;
using System.Text;
using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.JS;

public sealed partial class JSEmitter
{
    // ---------------------------------------------------------------------------------------------
    // Text
    //
    // The text of every expression can be an operand of any operator as it is: it is a name, a
    // literal, a call, a member of one of those, or it is in parentheses. Unwrap takes the
    // parentheses off where the text is used as a whole (an argument, the right side of "=").
    // So an operation that is an operand of another is always in parentheses, whatever the two
    // bind like, also in the forms this emitter makes itself ("((a | 0) + (b | 0)) | 0"): that
    // is how C# reads its own code, every target writes it so, and nobody has to know the
    // precedence of JavaScript to check the order of operations against the program.
    // ---------------------------------------------------------------------------------------------

    /// <summary>True when the whole text is inside one pair of parentheses. <paramref name="hasComma"/>: it is a comma expression.</summary>
    private static bool IsWrapped(string text, out bool hasComma)
    {
        hasComma = false;
        if (text.Length < 2 || text[0] != '(' || text[^1] != ')') return false;
        int depth = 0;
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (c is '"' or '\'')
            {
                for (i++; i < text.Length && text[i] != c; i++)
                {
                    if (text[i] == '\\') i++;
                }
                continue;
            }
            if (c is '(' or '[' or '{')
            {
                depth++;
            }
            else if (c is ')' or ']' or '}')
            {
                depth--;
                if (depth == 0 && i < text.Length - 1) return false;
            }
            else if (c == ',' && depth == 1)
            {
                hasComma = true;
            }
        }
        return true;
    }

    /// <summary>Without its parentheses, for a place where the text is one whole operand and a comma would mean something else.</summary>
    private static string Unwrap(string text)
    {
        return IsWrapped(text, out bool hasComma) && !hasComma ? text.Substring(1, text.Length - 2) : text;
    }

    /// <summary>Without its parentheses, for a place where a comma expression may stand: a statement.</summary>
    private static string UnwrapAll(string text)
    {
        return IsWrapped(text, out _) ? text.Substring(1, text.Length - 2) : text;
    }

    private static string Comma(List<string> effects, string value)
    {
        if (effects.Count == 0) return value;
        return "(" + string.Join(", ", effects.Select(UnwrapAll)) + ", " + UnwrapAll(value) + ")";
    }

    private static bool IsIdentifier(string text)
    {
        if (text.Length == 0 || char.IsAsciiDigit(text[0])) return false;
        foreach (char c in text)
        {
            if (!(char.IsAsciiLetterOrDigit(c) || c == '_' || c == '$')) return false;
        }
        return true;
    }

    private static IRExpression StripSequences(IRExpression expression)
    {
        while (expression is IRSequence sequence) expression = sequence.Value;
        return expression;
    }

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
                    if (c < ' ' || c > '~') builder.Append("\\u").Append(((int)c).ToString("X4", CultureInfo.InvariantCulture));
                    else builder.Append(c);
                    break;
            }
        }
        builder.Append('"');
        return builder.ToString();
    }

    // ---------------------------------------------------------------------------------------------
    // Numbers
    //
    //   bool                      boolean
    //   int                       number, always a 32-bit integer
    //   sbyte ... ushort, char,   number, an integer. Nothing brings it back into the range of
    //   uint                      its type: a byte counted up from 255 is 256, a uint can pass
    //                             4294967295 or fall below 0, and "&", "|", "^", "~" and "<<" of
    //                             uint give the signed 32-bit integer JavaScript gives
    //   nint, nuint               as int and uint: a JavaScript program has no addresses
    //   long, ulong               two numbers, the low and the high 32 bits (JSEmitter.Wide.cs)
    //   float, double             number. A float is a double inside: nothing rounds it to
    //                             single precision but a cast the program wrote and an array
    //                             of float, so its last digits can differ from those of .NET
    //
    // No code makes a number overflow as the C# type does, with one exception that is there for
    // speed and not for C#: the forms that keep a number a 32-bit integer for the engine. They
    // were measured in node.js 24 (artifacts\og\math, best of 9 runs, 100 to 200 million rounds),
    // with the form and without it:
    //
    //   "| 0" after + and - of int      152 and 193 ms in range, 115 and 517 ms where sums wrap
    //   Math.imul for * of int          125 and 127 ms in range, 115 and 530 ms where products wrap
    //   Math.imul for * of uint         113 and 486 ms where products wrap
    //   "| 0" after the unary - of int  159 and 481 ms
    //   "| 0" after % of int            159 and 159 ms: kept, as "%" alone gives -0 and NaN
    //   ">>> 0" after + and - of uint   193 and 193 ms below 2^31, 1051 and 422 ms above: left out
    //   ">>> 0" after & | ^ ~ << of     315 and 96 ms in a generator of shifts and exclusive ors,
    //   uint                            116 and 100 ms for flags: left out
    //   "& 255", "<< 16 >> 16" after    352 and 220 ms: left out
    //   += and ++ of a small type
    //   Math.fround after an            874 and 294 ms: left out
    //   operation on float
    //
    // So int wraps as in C#, and so does the product of two uint. The bitwise operators are the
    // ones of JavaScript, whose result is a signed 32-bit integer: for int that is the value of
    // C#, and for uint it is below zero where the highest bit is set ("x >> n" of uint is ">>>",
    // which reads its operand as a uint and gives one). A program that needs another
    // value in the range of its type says so with a cast: a cast the program wrote
    // (IRCast.IsWritten) always gives a value of its type. What follows is for the types that
    // are one number; an expression of a 64-bit type never reaches it.
    // ---------------------------------------------------------------------------------------------

    private static IRPrimitive Canon(IRPrimitive primitive)
    {
        return primitive switch
        {
            IRPrimitive.IntPtr => IRPrimitive.Int32,
            IRPrimitive.UIntPtr => IRPrimitive.UInt32,
            IRPrimitive.Char => IRPrimitive.UInt16,
            _ => primitive
        };
    }


    private static bool IsReal(IRPrimitive primitive) => primitive is IRPrimitive.Single or IRPrimitive.Double;

    private static bool IsSigned(IRPrimitive primitive) => primitive is IRPrimitive.SByte or IRPrimitive.Int16 or IRPrimitive.Int32 or IRPrimitive.Int64;

    private static int Bits(IRPrimitive primitive)
    {
        return primitive switch
        {
            IRPrimitive.Boolean or IRPrimitive.SByte or IRPrimitive.Byte => 8,
            IRPrimitive.Int16 or IRPrimitive.UInt16 or IRPrimitive.Char => 16,
            IRPrimitive.Int64 or IRPrimitive.UInt64 or IRPrimitive.Double => 64,
            _ => 32
        };
    }

    /// <summary>
    /// Brings a number into the range of a type. <paramref name="operand"/> is text that can be
    /// an operand as it is: an operation is in its parentheses.
    /// </summary>
    private static string Fit(IRPrimitive primitive, string operand)
    {
        return primitive switch
        {
            IRPrimitive.SByte => $"(({operand} << 24) >> 24)",
            IRPrimitive.Byte => $"({operand} & 255)",
            IRPrimitive.Int16 => $"(({operand} << 16) >> 16)",
            IRPrimitive.UInt16 => $"({operand} & 65535)",
            IRPrimitive.Int32 => $"({operand} | 0)",
            IRPrimitive.UInt32 => $"({operand} >>> 0)",
            IRPrimitive.Single => $"Math.fround({Unwrap(operand)})",
            _ => operand
        };
    }

    /// <summary>
    /// An operand of + or - on int, in the form in which an engine sees a 32-bit integer: what
    /// is read (a name, a field, an element, the result of a call) gets "| 0". Its value stays
    /// what it is: an int is a 32-bit integer already. A number and the result of an operation
    /// stay as they are.
    ///
    /// Without it an engine that cannot tell what a read gives computes the sum as a double, and
    /// V8 goes on doing so once a sum has left 32 bits. Measured (the report of the JavaScript
    /// target has the table): sums that wrap were up to 17 times slower in node.js and Chrome,
    /// sums of fields 3.5 times slower in Firefox. Division, remainder, comparisons and the unary
    /// minus gained nothing from the same form, so they read their operands as they are.
    /// </summary>
    private static string Int32Operand(IRPrimitive primitive, string text)
    {
        if (primitive != IRPrimitive.Int32) return text;
        char first = text[0];
        bool read = (char.IsAsciiLetter(first) || first is '_' or '$') && !text.StartsWith("Math.imul(", StringComparison.Ordinal);
        return read ? $"({text} | 0)" : text;
    }

    private static long ToInt64(object value)
    {
        return value switch
        {
            char c => c,
            bool b => b ? 1 : 0,
            ulong u => unchecked((long)u),
            float f => (long)f,
            double d => (long)d,
            _ => System.Convert.ToInt64(value, CultureInfo.InvariantCulture)
        };
    }

    private static double ToDouble(object value)
    {
        return value switch
        {
            char c => c,
            bool b => b ? 1 : 0,
            float f => f,
            double d => d,
            ulong u => u,
            _ => System.Convert.ToDouble(value, CultureInfo.InvariantCulture)
        };
    }

    private static string IntegerText(long value)
    {
        string text = value.ToString(CultureInfo.InvariantCulture);
        return value < 0 ? "(" + text + ")" : text;
    }

    private static string RealText(double value)
    {
        if (double.IsNaN(value)) return "NaN";
        if (double.IsPositiveInfinity(value)) return "Infinity";
        if (double.IsNegativeInfinity(value)) return "(-Infinity)";
        if (value == 0) return double.IsNegative(value) ? "(-0)" : "0";
        string text = value.ToString("R", CultureInfo.InvariantCulture);
        return text[0] == '-' ? "(" + text + ")" : text;
    }

    private string Literal(IRLiteral literal)
    {
        object? value = literal.Value;
        IRType type = literal.Type;
        if (value == null) return ZeroValue(type);
        if (value is string text) return StringLiteral(text);

        switch (Canon(type.ScalarPrimitive))
        {
            case IRPrimitive.Boolean:
                return ToInt64(value) != 0 ? "true" : "false";
            case IRPrimitive.Single:
                // The digits of the double that is this float, so the number is exactly the float.
                return RealText((float)ToDouble(value));
            case IRPrimitive.Double:
                return RealText(ToDouble(value));
            case IRPrimitive.SByte:
                return IntegerText(unchecked((sbyte)ToInt64(value)));
            case IRPrimitive.Byte:
                return IntegerText(unchecked((byte)ToInt64(value)));
            case IRPrimitive.Int16:
                return IntegerText(unchecked((short)ToInt64(value)));
            case IRPrimitive.UInt16:
                return IntegerText(unchecked((ushort)ToInt64(value)));
            case IRPrimitive.Int32:
                return IntegerText(unchecked((int)ToInt64(value)));
            case IRPrimitive.UInt32:
                return IntegerText(unchecked((uint)ToInt64(value)));
            default:
                return ZeroValue(type);
        }
    }

    /// <summary>True when every value of <paramref name="from"/> is a value of <paramref name="to"/> (both integer types of at most 32 bits).</summary>
    private static bool Fits(IRPrimitive from, IRPrimitive to)
    {
        if (IsSigned(from)) return IsSigned(to) && Bits(to) >= Bits(from);
        return IsSigned(to) ? Bits(to) > Bits(from) : Bits(to) >= Bits(from);
    }

    /// <summary>
    /// A cast the program wrote, to a type that is one number, in the form JavaScript has for
    /// it: the operation that gives a number of that type. It is written for every such cast,
    /// also where the number is of the type already ("(int)x" of an int is "(x | 0)"): the
    /// JavaScript says what the program says.
    ///
    ///     (int)x      (x | 0)             (uint)x     (x >>> 0)
    ///     (short)x    ((x << 16) >> 16)   (ushort)x   (x & 65535), and so (char)x
    ///     (sbyte)x    ((x << 24) >> 24)   (byte)x     (x & 255)
    ///     (float)x    Math.fround(x)      (double)x   (+x)
    ///     (bool)x     (!!x)
    ///
    /// An enum is its integer. A cast to long or ulong has no text of its own: the value is two
    /// numbers. A cast between classes has none either, since JavaScript has no such cast.
    /// </summary>
    private static string WrittenCast(IRPrimitive to, string text)
    {
        return to switch
        {
            IRPrimitive.Boolean => $"(!!{text})",
            IRPrimitive.Double => $"(+{text})",
            IRPrimitive.Single => $"Math.fround({Unwrap(text)})",
            IRPrimitive.None => text,
            _ => Fit(to, text)
        };
    }

    /// <summary>
    /// A conversion between numeric types. A cast the program wrote (<paramref name="written"/>)
    /// is always written and gives a value of its type: an integer in range, a float a float can
    /// hold (WrittenCast). A conversion of C# itself (a widening one, the one around "x += y" of
    /// a small type) leaves the number as it is.
    /// </summary>
    private static string NumericConvert(IRType fromType, IRType toType, string text, bool written)
    {
        IRPrimitive from = Canon(fromType.ScalarPrimitive);
        IRPrimitive to = Canon(toType.ScalarPrimitive);
        if (written && !IsWide(from) && !IsWide(to)) return WrittenCast(to, text);
        if (from is IRPrimitive.None or IRPrimitive.Boolean || to is IRPrimitive.None or IRPrimitive.Boolean) return text;
        if (from == to) return text;
        if (IsWide(from) || IsWide(to)) throw new JSEmitException($"Internal error: a conversion from '{fromType.FullName}' to '{toType.FullName}' as one number.");
        if (IsReal(to)) return text;

        // What is cut off a real number is its fraction; a value outside the range wraps (C# leaves that result open).
        if (IsReal(from)) return Fit(to, text);
        if (to == IRPrimitive.Int32) return Fits(from, to) ? text : Fit(to, text);
        return text;
    }

    private string Unary(IRUnary unary)
    {
        string operand = Val(unary.Operand);
        IRPrimitive primitive = Canon(unary.Type.ScalarPrimitive);
        switch (unary.Operator)
        {
            case IRUnaryOperator.Negate:
                return IsReal(primitive) ? $"(-{operand})" : Fit(primitive, $"(-{operand})");
            case IRUnaryOperator.LogicalNot:
                return $"(!{operand})";
            case IRUnaryOperator.BitwiseNot:
                // The operator of JavaScript, which gives a signed 32-bit integer: of a uint too (see "Numbers" above).
                return $"(~{operand})";
            case IRUnaryOperator.Plus:
                // "+x" does nothing to a number, in JavaScript as in C#, and is written because the program wrote it.
                return primitive is IRPrimitive.None or IRPrimitive.Boolean ? operand : $"(+{operand})";
            default:
                return operand;
        }
    }

    private string Binary(IRBinary binary)
    {
        if (binary.Operator is IRBinaryOperator.LogicalAnd or IRBinaryOperator.LogicalOr)
        {
            string op = binary.Operator == IRBinaryOperator.LogicalAnd ? "&&" : "||";
            return $"({Val(binary.Left)} {op} {Val(binary.Right)})";
        }

        // A comparison of 64-bit values is the only operation on them whose result is one number.
        if (IsWide(binary.Left.Type) || IsWide(binary.Right.Type)) return WideCompare(binary.Operator, binary.Left, binary.Right);

        IRType type = binary.Operator is IRBinaryOperator.ShiftLeft or IRBinaryOperator.ShiftRight ? binary.Left.Type : binary.Type;
        return BinaryText(binary.Operator, type, binary.Left.Type, Val(binary.Left), Val(binary.Right), binary.Right);
    }

    /// <summary>
    /// A binary operation on JavaScript text. <paramref name="type"/> is the type the operation
    /// computes in (for a shift: the type of the left operand); <paramref name="operandType"/>
    /// says what is compared.
    /// </summary>
    private string BinaryText(IRBinaryOperator op, IRType type, IRType operandType, string left, string right, IRExpression? rightExpression)
    {
        IRPrimitive primitive = Canon(type.ScalarPrimitive);
        switch (op)
        {
            // Only an int is kept a 32-bit integer after + and -: that is the faster form (see "Numbers" above).
            case IRBinaryOperator.Add:
                if (primitive != IRPrimitive.Int32) return $"({left} + {right})";
                return Fit(primitive, $"({Int32Operand(primitive, left)} + {Int32Operand(primitive, right)})");
            case IRBinaryOperator.Subtract:
                if (primitive != IRPrimitive.Int32) return $"({left} - {right})";
                return Fit(primitive, $"({Int32Operand(primitive, left)} - {Int32Operand(primitive, right)})");

            case IRBinaryOperator.Multiply:
                // The product of two 32-bit integers has more digits than a number holds: Math.imul gives its low 32 bits.
                if (IsReal(primitive)) return $"({left} * {right})";
                string product = $"Math.imul({Unwrap(left)}, {Unwrap(right)})";
                return primitive == IRPrimitive.Int32 ? product : Fit(primitive, product);

            case IRBinaryOperator.Divide:
                // Without arithmetic checks nothing is tested: dividing an integer by zero gives 0,
                // where C# raises DivideByZeroException.
                if (CheckedDivision(true, primitive, left, right, rightExpression) is string quotient) return quotient;
                return IsReal(primitive) ? $"({left} / {right})" : Fit(primitive, $"({left} / {right})");

            case IRBinaryOperator.Remainder:
                // "%" takes the sign of the left operand in JavaScript as in C#.
                if (CheckedDivision(false, primitive, left, right, rightExpression) is string remainder) return remainder;
                return IsReal(primitive) ? $"({left} % {right})" : Fit(primitive, $"({left} % {right})");

            case IRBinaryOperator.BitwiseAnd:
            case IRBinaryOperator.BitwiseOr:
            case IRBinaryOperator.ExclusiveOr:
                {
                    string symbol = op == IRBinaryOperator.BitwiseAnd ? "&" : op == IRBinaryOperator.BitwiseOr ? "|" : "^";
                    if (primitive == IRPrimitive.Boolean)
                    {
                        // Both operands are evaluated: these are not && and ||.
                        return op == IRBinaryOperator.ExclusiveOr ? $"({left} !== {right})" : $"(({left} {symbol} {right}) !== 0)";
                    }

                    // The operator of JavaScript, which gives a signed 32-bit integer: of two uint too (see "Numbers" above).
                    return $"({left} {symbol} {right})";
                }

            case IRBinaryOperator.ShiftLeft:
            case IRBinaryOperator.ShiftRight:
                {
                    // C# uses the low 5 bits of the count, and so does JavaScript.
                    string count = rightExpression is IRLiteral { Value: not null } literal
                        ? (ToInt64(literal.Value) & 31).ToString(CultureInfo.InvariantCulture)
                        : right;
                    if (op == IRBinaryOperator.ShiftRight)
                    {
                        return primitive == IRPrimitive.UInt32 ? $"({left} >>> {count})" : $"({left} >> {count})";
                    }
                    return $"({left} << {count})";
                }

            default:
                {
                    string symbol = op switch
                    {
                        IRBinaryOperator.Equal => "===",
                        IRBinaryOperator.NotEqual => "!==",
                        IRBinaryOperator.LessThan => "<",
                        IRBinaryOperator.LessThanOrEqual => "<=",
                        IRBinaryOperator.GreaterThan => ">",
                        IRBinaryOperator.GreaterThanOrEqual => ">=",
                        _ => throw new JSEmitException($"Operator '{op}' is not handled by the JS emitter.")
                    };
                    return $"({left} {symbol} {right})";
                }
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Values
    // ---------------------------------------------------------------------------------------------

    /// <summary>The JavaScript expression for the value of an IR expression. A 64-bit value is not one expression: <see cref="Wide"/>.</summary>
    private string Val(IRExpression expression)
    {
        if (IsWide(expression.Type))
        {
            throw new JSEmitException($"Internal error: the 64-bit expression '{expression.GetType().Name}' was asked for as one value (in '{_fn.Method.DisplayName}').");
        }

        switch (expression)
        {
            case IRLiteral literal:
                return Literal(literal);

            case IRDefault defaultValue:
                return defaultValue.Type.Kind == IRTypeKind.Struct ? ZeroInto(defaultValue.Type, Temporary(defaultValue)) : ZeroValue(defaultValue.Type);

            case IRFieldAccess { Instance: { } owner } access when IsArrayLength(access.Field):
                return LengthOf(owner);

            case IRLocalReference:
            case IRParameterReference:
            case IRThis:
            case IRFieldAccess:
            case IRArrayElement:
                {
                    var pre = new List<string>();
                    string place = Place(expression, pre);
                    return Comma(pre, Read(expression, place));
                }

            case IRCall call:
                return ReturnsStruct(call.Method) ? Call(call, Temporary(call)) : Call(call);

            case IRNewObject creation:
                return NewObject(creation);

            case IRNewArray array:
                return NewArray(array);

            case IRUnary unary:
                return Unary(unary);

            case IRBinary binary:
                return Binary(binary);

            case IRAssignment assignment:
                return Assignment(assignment);

            case IRCompoundAssignment compound:
                return CompoundAssignment(compound);

            case IRIncrement increment:
                return Increment(increment, valueUsed: true);

            case IRConditional conditional:
                if (conditional.Type.IsVoid)
                {
                    // Evaluated for what it does, where a statement cannot go (a for increment): either side can be of any type.
                    return $"({Val(conditional.Condition)} ? ({EffectText(conditional.WhenTrue)}) : ({EffectText(conditional.WhenFalse)}))";
                }
                return $"({Val(conditional.Condition)} ? {Val(conditional.WhenTrue)} : {Val(conditional.WhenFalse)})";

            case IRCast cast:
                return Cast(cast);

            case IRIsInstance isInstance:
                return TypeTest(Val(isInstance.Operand), isInstance.TargetType);

            case IRAsInstance asInstance:
                {
                    string operand = Val(asInstance.Operand);
                    if (IRAnalysis.IsRepeatable(asInstance.Operand)) return $"({TypeTest(operand, asInstance.Type)} ? {operand} : null)";
                    string temporary = NewTemporary();
                    return $"({TypeTest($"({temporary} = {Unwrap(operand)})", asInstance.Type)} ? {temporary} : null)";
                }

            case IRDelegateCreation creation:
                return DelegateCreation(creation);

            case IRSequence sequence:
                {
                    var effects = new List<string>();
                    foreach (IRExpression effect in sequence.Effects) AddEffect(effect, effects);
                    return Comma(effects, Val(sequence.Value));
                }

            default:
                throw new JSEmitException($"Expression '{expression.GetType().Name}' is not handled by the JS emitter.");
        }
    }

    /// <summary>True for Array.Length, which is the "length" of the JavaScript array.</summary>
    private bool IsArrayLength(IRField field)
    {
        return field.NativeName == "length" && ReferenceEquals(field.DeclaringType, _program.ArrayType);
    }

    /// <summary>
    /// Array.Length. An array of long or ulong has two numbers for each element. Where the
    /// element type is not known (a System.Array), the runtime tells such an array from the
    /// others, in a program that has one.
    /// </summary>
    private string LengthOf(IRExpression array)
    {
        IRExpression bare = StripSequences(array);
        while (bare is IRCast { Kind: IRCastKind.Upcast } cast) bare = StripSequences(cast.Operand);
        string text = NotNull(array);
        if (bare.Type.Kind == IRTypeKind.Array) return IsWide(bare.Type.ElementType!) ? $"({text}.length >> 1)" : $"{text}.length";
        return _wideArrays ? $"cs2x_array_length({Unwrap(text)})" : $"{text}.length";
    }

    /// <summary>
    /// True when a struct expression makes its value: a new value or the result of a call. Any
    /// other struct value is the object of a variable, a field or an element.
    /// </summary>
    private static bool IsFresh(IRExpression expression)
    {
        switch (expression)
        {
            case IRNewObject:
            case IRDefault:
            case IRCall:
            case IRLiteral:
                return true;
            case IRConditional conditional:
                return IsFresh(conditional.WhenTrue) && IsFresh(conditional.WhenFalse);
            case IRSequence sequence:
                return IsFresh(sequence.Value);
            default:
                return false;
        }
    }

    /// <summary>
    /// A value that is kept by what it is handed to (a boxed value, an element of a new array, an
    /// argument of native code): a struct as a new object, a 64-bit value as its two halves
    /// (two arguments, two elements).
    /// </summary>
    private string Own(IRExpression expression)
    {
        if (IsWide(expression.Type))
        {
            var parts = new List<string>();
            WideParts(expression, expression.Type, parts);
            return string.Join(", ", parts);
        }
        if (expression.Type.Kind != IRTypeKind.Struct) return Unwrap(Val(expression));
        return Unwrap(StructInto(expression, $"new {_names.Type(expression.Type)}()", exclusive: true));
    }

    // ---------------------------------------------------------------------------------------------
    // Storage locations
    // ---------------------------------------------------------------------------------------------

    private string LocalPlace(IRLocal local)
    {
        string name = _fn.Locals[local];
        return _fn.Held.Contains(local) ? name + "$h.v" : name;
    }

    /// <summary>
    /// The JavaScript expression that is a storage location: it can stand left of "=". What has
    /// to happen before the location is used goes to <paramref name="pre"/>.
    /// </summary>
    private string Place(IRExpression expression, List<string> pre)
    {
        switch (expression)
        {
            case IRLocalReference local:
                return LocalPlace(local.Local);

            case IRParameterReference reference:
                {
                    IRParameter parameter = reference.Parameter;
                    string name = _fn.Parameters[parameter];
                    if (parameter.IsByReference) return parameter.Type.Kind == IRTypeKind.Struct ? name : $"{name}$o[{name}$k]";
                    return _fn.Held.Contains(parameter) ? name + "$h.v" : name;
                }

            case IRThis:
                return "$this";

            case IRFieldAccess access:
                {
                    IRField field = access.Field;
                    if (access.Instance == null)
                    {
                        return _heldStatics.Contains(field) ? StaticName(field) + ".v" : StaticName(field);
                    }
                    return $"{NotNull(access.Instance)}.{_names.Field(field)}";
                }

            case IRArrayElement element:
                {
                    if (!ElementChecks(element)) return $"{Val(element.Array)}[{Index(element.Index)}]";

                    // The array is written twice: for the element and for the test of the index.
                    string array = Val(element.Array);
                    if (IsStable(element.Array, element.Index)) return CheckedElement(array, array, Index(element.Index));
                    string temporary = NewTemporary();
                    return CheckedElement($"({temporary} = {Unwrap(array)})", temporary, Index(element.Index));
                }

            case IRSequence sequence:
                foreach (IRExpression effect in sequence.Effects) AddEffect(effect, pre);
                return Place(sequence.Value, pre);

            default:
                throw new JSEmitException($"Expression '{expression.GetType().Name}' is not a storage location (in '{_fn.Method.DisplayName}').");
        }
    }

    /// <summary>An index or a length: a number, also where C# gives a long.</summary>
    private string Index(IRExpression expression) => Unwrap(IndexOperand(expression));

    /// <summary>
    /// The value read from a storage location. A bool is a boolean everywhere but in an array of
    /// bool, which is an array of bytes; what a by-reference parameter refers to can be such an
    /// element.
    /// </summary>
    private static string Read(IRExpression source, string place)
    {
        source = StripSequences(source);
        if (Canon(source.Type.ScalarPrimitive) != IRPrimitive.Boolean) return place;
        if (source is IRArrayElement) return $"({place} !== 0)";
        if (source is IRParameterReference { Parameter.IsByReference: true }) return $"(!!{place})";
        return place;
    }

    /// <summary>
    /// True when the expression gives the same value before and after <paramref name="between"/>
    /// is evaluated, and can be written twice.
    /// </summary>
    private static bool IsStable(IRExpression expression, IRExpression? between)
    {
        // "this" is a reference in JavaScript, of a struct too.
        if (expression is IRThis) return true;
        if (expression is IRCast { Kind: IRCastKind.Numeric or IRCastKind.Upcast } cast) return IsStable(cast.Operand, between);

        // What IntermediateSyntax says nothing in "between" changes; a field read is safe as well while nothing is done between.
        if (between != null && IRAnalysis.IsUnchangedBy(expression, between)) return true;
        return IRAnalysis.IsRepeatable(expression) && (between == null || !IRAnalysis.HasSideEffects(between));
    }

    /// <summary>
    /// A storage location that is read and then written (x += y, x++): its text is used twice,
    /// so whatever it is reached through is evaluated once, into temporaries, unless that is
    /// free of effects and <paramref name="between"/> (what is evaluated between the read and
    /// the write) cannot change it.
    /// </summary>
    private string StablePlace(IRExpression target, List<string> pre, IRExpression? between)
    {
        switch (target)
        {
            case IRFieldAccess { Instance: { } instance } access:
                {
                    if (!NeedsNullCheck(instance)) return $"{StableValue(instance, pre, between)}.{_names.Field(access.Field)}";

                    // Tested once, before the location is read.
                    string owner = NewTemporary();
                    pre.Add($"{owner} = {NotNull(instance)}");
                    return $"{owner}.{_names.Field(access.Field)}";
                }

            case IRArrayElement element when ElementChecks(element):
                {
                    string array = StableValue(element.Array, pre, between);
                    string index = NewTemporary();
                    pre.Add($"{index} = {IndexHelper}({Unwrap(array)}, {Index(element.Index)})");
                    return $"{array}[{index}]";
                }

            case IRArrayElement element:
                {
                    string array = StableValue(element.Array, pre, between);
                    if (IsStable(element.Index, between)) return $"{array}[{Index(element.Index)}]";
                    string index = NewTemporary();
                    pre.Add($"{index} = {Index(element.Index)}");
                    return $"{array}[{index}]";
                }

            case IRSequence sequence:
                foreach (IRExpression effect in sequence.Effects) AddEffect(effect, pre);
                return StablePlace(sequence.Value, pre, between);

            default:
                return Place(target, pre);
        }
    }

    private string StableValue(IRExpression expression, List<string> pre, IRExpression? between)
    {
        if (IsStable(expression, between)) return Val(expression);
        string temporary = NewTemporary();
        pre.Add($"{temporary} = {Unwrap(Val(expression))}");
        return temporary;
    }

    // ---------------------------------------------------------------------------------------------
    // Assignment
    // ---------------------------------------------------------------------------------------------

    private string Assignment(IRAssignment assignment)
    {
        if (CheckedStore(assignment) is string tested) return tested;

        var pre = new List<string>();
        IRExpression target = assignment.Target;
        string place = Place(target, pre);

        if (assignment.Type.Kind == IRTypeKind.Struct)
        {
            IRExpression bare = StripSequences(target);

            // A local that takes over new objects gets one with the value in it.
            if (bare is IRLocalReference local && _fn.Adopting.Contains(local.Local)) return Comma(pre, $"({place} = {Own(assignment.Value)})");

            // The object of the location stays; the value is written into it. The result is that object.
            return Comma(pre, StructInto(assignment.Value, place, IsExclusive(bare, assignment.Value)));
        }
        return Comma(pre, $"({place} = {Unwrap(Val(assignment.Value))})");
    }

    private string CompoundAssignment(IRCompoundAssignment compound)
    {
        IRExpression target = compound.Target;
        IRExpression value = compound.Value;
        IRType targetType = target.Type;
        IRBinaryOperator op = compound.Operator;
        bool isShift = op is IRBinaryOperator.ShiftLeft or IRBinaryOperator.ShiftRight;

        // The operation is computed in the type of the (already converted) right operand, then converted back.
        IRType operationType = value.Type.IsScalar && targetType.IsScalar && !isShift ? value.Type : targetType;

        // JavaScript reads the location, then evaluates the right operand, then stores: the order of C#.
        var pre = new List<string>();
        string place = StablePlace(target, pre, value);
        string current = NumericConvert(targetType, operationType, Read(target, place), written: false);
        string right = Val(value);
        string combined = BinaryText(op, operationType, operationType, current, right, value);
        string stored = NumericConvert(operationType, targetType, combined, written: false);

        // "x op= y", as the program wrote it, where the operation is the operator of JavaScript and no more: of
        // floating point numbers, the bitwise operators and the shifts. (An int that is added to is kept a 32-bit
        // integer by more than the operator; see "Numbers" above.)
        if (stored == combined && current == place)
        {
            string[] symbols = op switch
            {
                IRBinaryOperator.Add => new[] { "+" },
                IRBinaryOperator.Subtract => new[] { "-" },
                IRBinaryOperator.Multiply => new[] { "*" },
                IRBinaryOperator.Divide => new[] { "/" },
                IRBinaryOperator.Remainder => new[] { "%" },
                IRBinaryOperator.BitwiseAnd => new[] { "&" },
                IRBinaryOperator.BitwiseOr => new[] { "|" },
                IRBinaryOperator.ExclusiveOr => new[] { "^" },
                IRBinaryOperator.ShiftLeft => new[] { "<<" },
                IRBinaryOperator.ShiftRight => new[] { ">>", ">>>" },
                _ => Array.Empty<string>()
            };
            foreach (string symbol in symbols)
            {
                if (combined == $"({place} {symbol} {right})") return Comma(pre, $"({place} {symbol}= {Unwrap(right)})");
            }
        }
        return Comma(pre, $"({place} = {Unwrap(stored)})");
    }

    private string Increment(IRIncrement increment, bool valueUsed)
    {
        if (IsWide(increment.Type))
        {
            if (valueUsed) throw new JSEmitException($"Internal error: a 64-bit increment was asked for as one value (in '{_fn.Method.DisplayName}').");
            var effects = new List<string>();
            WideIncrement(increment, effects, valueUsed: false);
            return "(" + Join(effects) + ")";
        }

        var pre = new List<string>();
        string place = StablePlace(increment.Target, pre, null);
        IRPrimitive primitive = Canon(increment.Type.ScalarPrimitive);
        const string one = "1";
        string op = increment.IsDecrement ? "-" : "+";
        string read = Read(increment.Target, place);

        if (primitive != IRPrimitive.Int32)
        {
            // Only an int is kept a 32-bit integer (see "Numbers" above): any other number is stepped by the
            // operator of JavaScript, written as the program wrote it.
            if (read == place) return Comma(pre, increment.IsWrittenPostfix ? $"({place}{op}{op})" : $"({op}{op}{place})");
            if (!(increment.IsPostfix && valueUsed)) return Comma(pre, $"({place} = {Unwrap(read)} {op} {one})");
            string before = NewTemporary();
            return Comma(pre, $"({before} = {Unwrap(read)}, {place} = {before} {op} {one}, {before})");
        }
        if (!(increment.IsPostfix && valueUsed)) return Comma(pre, $"({place} = {Unwrap(Fit(primitive, $"({Int32Operand(primitive, read)} {op} {one})"))})");

        string old = NewTemporary();
        return Comma(pre, $"({old} = {Unwrap(read)}, {place} = {Unwrap(Fit(primitive, $"({Int32Operand(primitive, old)} {op} {one})"))}, {old})");
    }

    // ---------------------------------------------------------------------------------------------
    // Calls and object creation
    // ---------------------------------------------------------------------------------------------

    /// <summary>A call. <paramref name="destination"/>: the object the result of a struct type goes into (JSEmitter.Results.cs).</summary>
    private string Call(IRCall call, string? destination = null)
    {
        IRMethod method = call.Method;
        if (method.Kind == IRMethodKind.DelegateInvoke)
        {
            // A delegate is a function.
            var parts = new List<string>();
            var pre = new List<string>();
            if (destination != null && !IsTrivial(call.Instance!)) destination = Early(destination, pre);
            string function = Val(call.Instance!);
            if (destination != null) parts.Add(destination);
            Arguments(method, call.Arguments, parts);
            if (NeedsNullCheck(call.Instance!))
            {
                // The delegate is tested after its arguments were evaluated.
                parts.Insert(0, Unwrap(function));
                CheckReceiverLast(call.Instance!, call.Arguments, parts, 0);
                function = $"({parts[0]})";
                parts.RemoveAt(0);
            }
            return Comma(pre, $"{function}({string.Join(", ", parts)})");
        }

        bool hasReceiver = call.Instance != null && method.HasThis;
        return CallText(method, hasReceiver ? call.Instance : null, null, call.Arguments, call.IsVirtual, destination);
    }

    /// <summary>
    /// The method a call on a receiver of a static type runs, and whether it must be looked up in
    /// the object (<paramref name="dispatch"/>). The implementation is known at compile time
    /// when the call is not virtual, and also when the receiver's class is sealed.
    /// </summary>
    private static IRMethod BindCall(IRMethod method, IRType? receiverType, bool isVirtual, out bool dispatch)
    {
        dispatch = false;
        if (receiverType == null || !isVirtual || method.VirtualSlot < 0 || !receiverType.IsReferenceType) return method;

        IRMethod? known = receiverType.IsSealed && method.VirtualSlot < receiverType.VirtualTable.Count ? receiverType.VirtualTable[method.VirtualSlot] : null;
        if (known != null && (HasBody(known) || known.IsExtern) && known.DeclaringType.IsReferenceType) return known;
        dispatch = true;
        return method;
    }

    /// <summary>
    /// Emits a call. The receiver is an expression or, for an object that was just created, text
    /// (<paramref name="rawReceiver"/>). JavaScript evaluates the receiver and the arguments from
    /// left to right, as C# does, so they are written where they are used.
    /// <paramref name="destination"/> is the object the result of a struct type goes into: the
    /// argument after the receiver. C# evaluates the target of an assignment before the value,
    /// so that object is taken first when something that can be seen comes before it.
    /// </summary>
    private string CallText(IRMethod method, IRExpression? receiver, string? rawReceiver, IReadOnlyList<IRExpression> arguments, bool isVirtual, string? destination = null)
    {
        IRMethod target = BindCall(method, receiver?.Type, isVirtual, out bool dispatch);
        var pre = new List<string>();
        if (destination != null && receiver != null && !IsTrivial(receiver)) destination = Early(destination, pre);

        if (target.IsExtern && !dispatch)
        {
            // Native code makes the object of its result itself.
            string native = NativeCall(target, receiver, rawReceiver, arguments);
            return Comma(pre, destination != null ? CopyInto(method.ReturnType, destination, native) : native);
        }

        var parts = new List<string>();
        string function = _names.Method(target);
        bool testReceiver = receiver != null && NeedsNullCheck(receiver);
        if (dispatch)
        {
            string self = Val(receiver!);
            if (testReceiver && !IsOpaque(receiver!.Type))
            {
                // The function tests the object after the arguments were evaluated, and calls.
                function = CheckedVirtualHelper(target);
                parts.Add(Unwrap(self));
            }
            else if (IsOpaque(receiver!.Type))
            {
                function = VirtualHelper(target);
                parts.Add(Unwrap(self));
            }
            else if (IRAnalysis.IsRepeatable(receiver))
            {
                function = $"{self}.{SlotName(target)}";
                parts.Add(Unwrap(self));
            }
            else
            {
                // The function is read from the object before the arguments are evaluated.
                string temporary = NewTemporary();
                function = $"({temporary} = {Unwrap(self)}).{SlotName(target)}";
                parts.Add(temporary);
            }
        }
        else if (receiver != null)
        {
            // A method of long or ulong takes its value as two parameters.
            if (IsWide(receiver.Type)) WideParts(receiver, receiver.Type, parts);
            else parts.Add(Unwrap(Val(receiver)));
        }
        else if (rawReceiver != null)
        {
            parts.Add(rawReceiver);
        }
        if (destination != null) parts.Add(destination);

        Arguments(target, arguments, parts, direct: !dispatch);
        if (testReceiver && !dispatch) CheckReceiverLast(receiver!, arguments, parts, 0);
        return Comma(pre, $"{function}({string.Join(", ", parts)})");
    }

    /// <summary>The call of an extern method: a function of the runtime file, or its JavaScript text with the operands in it.</summary>
    private string NativeCall(IRMethod target, IRExpression? receiver, string? rawReceiver, IReadOnlyList<IRExpression> arguments)
    {
        string native = NativeText(target);
        if (IsIdentifierText(native))
        {
            var parts = new List<string>();
            if (receiver != null && IsWide(receiver.Type)) WideParts(receiver, receiver.Type, parts);
            else if (receiver != null) parts.Add(Unwrap(Val(receiver)));
            else if (rawReceiver != null) parts.Add(rawReceiver);
            Arguments(target, arguments, parts);
            if (receiver != null && NeedsNullCheck(receiver)) CheckReceiverLast(receiver, arguments, parts, 0);
            return $"{RuntimeFunctionName(target, native)}({string.Join(", ", parts)})";
        }

        RefuseWideText(target);
        int first = receiver != null || rawReceiver != null ? 1 : 0;
        if (receiver != null && NeedsNullCheck(receiver))
        {
            // The receiver is tested after the arguments: all operands are evaluated first, in order.
            if (arguments.Count == 0)
            {
                string tested = $"{NotNullHelper}({Unwrap(Val(receiver))})";
                return ExpandNative(target, native, 1, (index, asString) => tested);
            }

            var operands = new List<string>();
            var before = new List<string>();
            for (int i = 0; i <= arguments.Count; i++)
            {
                IRExpression operand = i == 0 ? receiver : arguments[i - 1];
                if (i > 0 && i - 1 < target.Parameters.Count && target.Parameters[i - 1].IsByReference)
                {
                    throw new JSEmitException($"Internal error: '{target.DisplayName}' is JavaScript text and takes a parameter by reference.");
                }
                string temporary = NewTemporary();
                before.Add($"{temporary} = {(i > 0 && operand.Type.Kind == IRTypeKind.Struct ? Own(operand) : Unwrap(Val(operand)))}");
                operands.Add(temporary);
            }
            before.Add($"{NotNullHelper}({operands[0]})");
            return Comma(before, ExpandNative(target, native, operands.Count, (index, asString) => asString ? $"(({operands[index]} === null) ? \"\" : {operands[index]})" : operands[index]));
        }
        return ExpandNative(target, native, first + arguments.Count, (index, asString) =>
        {
            if (index < first) return rawReceiver ?? (asString ? StringOperand(receiver!) : Val(receiver!));
            IRExpression argument = arguments[index - first];
            IRParameter? parameter = index - first < target.Parameters.Count ? target.Parameters[index - first] : null;
            if (parameter is { IsByReference: true })
            {
                throw new JSEmitException($"Internal error: '{target.DisplayName}' is JavaScript text and takes a parameter by reference.");
            }
            if (asString) return StringOperand(argument);
            return argument.Type.Kind == IRTypeKind.Struct ? Own(argument) : Val(argument);
        });
    }

    /// <summary>True when the expression is a string that is never null: a literal, or the result of native text marked with "!".</summary>
    private static bool IsNeverNull(IRExpression expression)
    {
        switch (expression)
        {
            case IRLiteral { Value: string }:
                return true;
            case IRCall { Method: { IsExtern: true, NativeName: { Length: > 0 } name } }:
                return name[0] == '!';
            case IRSequence sequence:
                return IsNeverNull(sequence.Value);
            default:
                return false;
        }
    }

    /// <summary>A string operand where null counts as the empty string ("$s0" in native text).</summary>
    private string StringOperand(IRExpression expression)
    {
        string text = Val(expression);
        if (IsNeverNull(expression)) return text;
        if (IRAnalysis.IsRepeatable(expression)) return $"(({text} === null) ? \"\" : {text})";
        string temporary = NewTemporary();
        return $"((({temporary} = {Unwrap(text)}) === null) ? \"\" : {temporary})";
    }

    /// <summary>
    /// The arguments of a call, as JavaScript arguments: one each, two for a long or ulong and
    /// for one passed by reference that is not a struct, three for a long or ulong passed by
    /// reference. <paramref name="direct"/> says that <paramref name="target"/> is the function
    /// that runs, so what is known about its parameters holds.
    /// </summary>
    private void Arguments(IRMethod target, IReadOnlyList<IRExpression> arguments, List<string> parts, bool direct = false)
    {
        for (int i = 0; i < arguments.Count; i++)
        {
            IRExpression argument = arguments[i];
            IRParameter? parameter = i < target.Parameters.Count ? target.Parameters[i] : null;
            if (parameter is { IsByReference: true })
            {
                // A struct is passed as its object: the callee works on the caller's value.
                if (parameter.Type.Kind == IRTypeKind.Struct) parts.Add(Unwrap(Val(argument)));
                else ReferenceArgument(argument, parts);
            }
            else if (IsWide(parameter?.Type ?? argument.Type))
            {
                WideParts(argument, parameter?.Type ?? argument.Type, parts);
            }
            else if (argument.Type.Kind != IRTypeKind.Struct)
            {
                parts.Add(Unwrap(Val(argument)));
            }
            else if (target.IsExtern)
            {
                // Native code may keep the object.
                parts.Add(Own(argument));
            }
            else if (direct && CanBorrow(target, arguments, i))
            {
                // The callee only reads it: the caller's object, not a copy.
                parts.Add(Unwrap(Val(argument)));
            }
            else
            {
                // The callee may change its parameter: an object that is the callee's for the call.
                parts.Add(Unwrap(StructInto(argument, Temporary(argument), exclusive: true)));
            }
        }
    }

    /// <summary>
    /// A storage location passed by reference, as an object and a key: (owner, "field"),
    /// (array, index), (holder, "v") for a variable. The callee reads and writes object[key].
    /// </summary>
    private void ReferenceArgument(IRExpression argument, List<string> parts)
    {
        var pre = new List<string>();
        IRExpression expression = argument;
        while (expression is IRSequence sequence)
        {
            foreach (IRExpression effect in sequence.Effects) AddEffect(effect, pre);
            expression = sequence.Value;
        }
        if (IsWide(expression.Type))
        {
            WideReferenceArgument(expression, pre, parts);
            return;
        }

        string owner;
        string key = "\"v\"";
        switch (expression)
        {
            case IRLocalReference local when _fn.Held.Contains(local.Local):
                owner = _fn.Locals[local.Local] + "$h";
                break;

            case IRParameterReference { Parameter.IsByReference: true } reference:
                owner = _fn.Parameters[reference.Parameter] + "$o";
                key = _fn.Parameters[reference.Parameter] + "$k";
                break;

            case IRParameterReference reference when _fn.Held.Contains(reference.Parameter):
                owner = _fn.Parameters[reference.Parameter] + "$h";
                break;

            case IRFieldAccess { Instance: null } access when _heldStatics.Contains(access.Field):
                owner = StaticName(access.Field);
                break;

            case IRFieldAccess { Instance: { } instance } access:
                owner = NotNull(instance);
                key = StringLiteral(_names.Field(access.Field));
                break;

            case IRArrayElement element when ElementChecks(element):
                {
                    // A location passed by reference is tested at once.
                    owner = Val(element.Array);
                    string again = owner;
                    if (!IsStable(element.Array, element.Index))
                    {
                        again = NewTemporary();
                        owner = $"({again} = {Unwrap(owner)})";
                    }
                    key = $"{IndexHelper}({Unwrap(again)}, {Index(element.Index)})";
                    break;
                }

            case IRArrayElement element:
                owner = Val(element.Array);
                key = Index(element.Index);
                break;

            default:
                // A value that has no storage ("in" with a constant or a result): a holder of its own.
                owner = $"{{ v: {Unwrap(Val(expression))} }}";
                break;
        }

        parts.Add(Unwrap(Comma(pre, owner)));
        parts.Add(key);
    }

    private string NewObject(IRNewObject creation)
    {
        IRType type = creation.Type;
        IRMethod? constructor = creation.Constructor;
        if (constructor == null)
        {
            if (type.Kind == IRTypeKind.Struct) return ZeroInto(type, Temporary(creation));
            return type.IsValueType ? ZeroValue(type) : $"new {_names.Type(type)}()";
        }

        // An extern constructor is a function that makes the object itself (a string from characters).
        if (constructor.IsNativeFactory) return CallText(constructor, null, null, creation.Arguments, false);

        // A constructor returns the object it was given. A struct that is not assigned is in a temporary (JSEmitter.Results.cs).
        if (type.IsValueType && type.Kind != IRTypeKind.Struct) return CallText(constructor, null, ZeroValue(type), creation.Arguments, false);
        if (type.Kind == IRTypeKind.Struct) return CallText(constructor, null, Temporary(creation), creation.Arguments, false);
        return CallText(constructor, null, $"new {_names.Type(type)}()", creation.Arguments, false);
    }

    /// <summary>
    /// The typed array that holds the elements of an array of numbers, or null for an array of
    /// references or structs. An array of long or ulong is not asked for here: it is an
    /// Int32Array with two numbers for each element, which the runtime makes.
    /// </summary>
    private static string? TypedArray(IRType element)
    {
        if (!element.IsScalar) return null;
        return Canon(element.ScalarPrimitive) switch
        {
            IRPrimitive.Boolean or IRPrimitive.Byte => "Uint8Array",
            IRPrimitive.SByte => "Int8Array",
            IRPrimitive.Int16 => "Int16Array",
            IRPrimitive.UInt16 => "Uint16Array",
            IRPrimitive.Int32 => "Int32Array",
            IRPrimitive.UInt32 => "Uint32Array",
            IRPrimitive.Single => "Float32Array",
            IRPrimitive.Double => "Float64Array",
            _ => null
        };
    }

    private string NewArray(IRNewArray array)
    {
        IRType element = array.Type.ElementType!;
        string? typed = TypedArray(element);
        string text;
        if (IsWide(element))
        {
            string kind = Canon(element.ScalarPrimitive) == IRPrimitive.Int64 ? "1" : "2";
            text = array.Elements is { Count: > 0 } halves
                ? $"cs2x_array_wide([{string.Join(", ", halves.Select(Own))}], {kind})"
                : $"cs2x_array_new_wide({ArrayLength(array.Length!)}, {kind})";
        }
        else if (array.Elements is { Count: > 0 } elements)
        {
            string list = "[" + string.Join(", ", elements.Select(Own)) + "]";
            text = typed != null ? $"new {typed}({list})" : list;
        }
        else
        {
            string length = ArrayLength(array.Length!);
            text = typed != null ? $"new {typed}({length})"
                : element.Kind == IRTypeKind.Struct ? $"cs2x_array_new_struct({length}, {_names.Type(element)})"
                : $"cs2x_array_new({length})";
        }
        return _tagged.Contains(array.Type) ? $"cs2x_tag({text}, {StringLiteral(array.Type.FullName)})" : text;
    }

    private string DelegateCreation(IRDelegateCreation creation)
    {
        IRMethod method = creation.Method;
        int count = JSParameterCount(method);
        var pre = new List<string>();
        string text;

        if (creation.Target == null)
        {
            text = FunctionReference(method);

            // A delegate that carries the name of its type is a function of its own, not the method.
            if (_tagged.Contains(creation.Type)) text = $"{Wrapper(count)}({text})";
        }
        else
        {
            IRMethod target = BindCall(method, creation.Target.Type, creation.IsVirtual, out bool dispatch);
            string instance = NotNull(creation.Target);
            if (!dispatch)
            {
                text = $"{Binder(count)}({FunctionReference(target)}, {Unwrap(instance)})";
            }
            else if (IsOpaque(creation.Target.Type))
            {
                text = $"{Binder(count)}({VirtualHelper(target)}, {Unwrap(instance)})";
            }
            else if (IRAnalysis.IsRepeatable(creation.Target))
            {
                text = $"{Binder(count)}({instance}.{SlotName(target)}, {Unwrap(instance)})";
            }
            else
            {
                string temporary = NewTemporary();
                text = $"{Binder(count)}(({temporary} = {Unwrap(instance)}).{SlotName(target)}, {temporary})";
            }
        }

        if (_tagged.Contains(creation.Type)) text = $"cs2x_tag({text}, {StringLiteral(creation.Type.FullName)})";
        return Comma(pre, text);
    }

    // ---------------------------------------------------------------------------------------------
    // Conversions and type tests
    // ---------------------------------------------------------------------------------------------

    private string Cast(IRCast cast)
    {
        IRExpression operand = cast.Operand;
        switch (cast.Kind)
        {
            case IRCastKind.Numeric:
                if (IsWide(operand.Type)) return FromWide(operand, cast.Type, cast.IsWritten);
                return NumericConvert(operand.Type, cast.Type, Val(operand), cast.IsWritten);

            case IRCastKind.Upcast:
                return Val(operand);

            case IRCastKind.Downcast:
                // Without cast checks a cast to a derived class tests nothing.
                return _options.CastChecks ? CheckedCast(cast) : Val(operand);

            case IRCastKind.Box:
                return $"new {_names.Box(operand.Type)}({Own(operand)})";

            case IRCastKind.Unbox:
                return UnboxedFrom(cast) + ".v";

            default:
                throw new JSEmitException($"Cast kind '{cast.Kind}' is not handled by the JS emitter.");
        }
    }

    /// <summary>"is": whether the object <paramref name="value"/> (text that is used once) is an instance of a type.</summary>
    private string TypeTest(string value, IRType type)
    {
        if (ReferenceEquals(type, _program.ObjectType)) return $"({value} !== null)";
        if (IsString(type)) return $"((typeof {value}) === \"string\")";
        if (type.IsValueType) return $"({value} instanceof {_names.Box(type)})";
        if (type.Kind is IRTypeKind.Array or IRTypeKind.Delegate) return $"cs2x_has_tag({Unwrap(value)}, {StringLiteral(type.FullName)})";
        if (ReferenceEquals(type, _program.ArrayType)) return $"cs2x_is_array({Unwrap(value)})";
        if (_delegateBases.Contains(type)) return $"((typeof {value}) === \"function\")";
        return $"({value} instanceof {_names.Type(type)})";
    }
}

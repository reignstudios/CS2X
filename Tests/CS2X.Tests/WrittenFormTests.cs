using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Emitter.C;
using CS2X.IntermediateSyntax;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of the rule that an emitter writes what the program wrote (AGENTS.md, "What the
/// program wrote"): a cast is the cast of the target, also where the target does not need it,
/// a conversion C# made is not written where the target makes the same one, and a statement
/// the target has ("x++", "x += y", "x &lt;&lt;= 1", "for (i = 0; ...)", "+x", "x = y = z",
/// "while (true)", "continue") is that statement.
///
/// The program is Tests/Apps/WrittenForms, which every target runs with the output of .NET
/// (the application tests). The first part reads what IntermediateSyntax records for it:
/// how a literal and a step were written, and the conversions C# made with the use each has
/// (<see cref="IRConversions"/>), from which each emitter decides for its own target. The
/// second part reads what each emitter writes.
/// </summary>
public sealed class WrittenFormTests
{
    private const string App = "Apps/WrittenForms";
    private static readonly string Source = Path.Combine(TestEnvironment.AppDirectory("WrittenForms"), "Program.cs");

    private static readonly Lazy<IRProgram> Loaded = new(Load);

    private static IRProgram Load()
    {
        ProjectInfo coreLib = ProjectLoader.Load(TestEnvironment.CoreLibProject);
        ProjectInfo project = ProjectLoader.FromSources("WrittenForms", Path.GetDirectoryName(Source)!, new[] { Source }, new[] { coreLib });
        FrontEndResult result = FrontEnd.Load(project, CCompiler.Analyzers?.Invoke());
        Assert.True(result.Success, "Loading failed:\n" + string.Join("\n", result.Diagnostics));
        Assert.Empty(result.Errors);
        return result.Program!;
    }

    private static IRMethod Method(string name)
    {
        return Assert.Single(Loaded.Value.AllMethods, method => method.Name == name && method.DeclaringType.Name == "Program");
    }

    // ---- What the loader records ----------------------------------------------------------------

    [Fact]
    public void A_literal_that_CSharp_converted_keeps_the_type_the_program_wrote_it_in()
    {
        List<IRLiteral> literals = IRWalk.AllExpressions(Method("Literals").Body).OfType<IRLiteral>().ToList();

        // "long x = 5", "wide + 1", "x += 2", "wide == 0", "x = -1": an int the program wrote, a long where it is used.
        Assert.Equal(5, literals.Count(literal => literal.Type.Name == "Int64" && literal.WrittenType?.Name == "Int32"));
        // "u + 1": a uint. "d * 2" and "e = 1": a double. "f / 2": a float.
        Assert.Single(literals, literal => literal.Type.Name == "UInt32" && literal.WrittenType?.Name == "Int32");
        Assert.Equal(2, literals.Count(literal => literal.Type.Name == "Double" && literal.WrittenType?.Name == "Int32"));
        Assert.Single(literals, literal => literal.Type.Name == "Single" && literal.WrittenType?.Name == "Int32");
        // "b + 1": the literal is an int, and nothing was converted.
        Assert.Single(literals, literal => literal.Type.Name == "Int32" && literal.WrittenType == null);

        // "c >= '0'": a char the program wrote, an int where it is compared.
        List<IRLiteral> letters = IRWalk.AllExpressions(Method("Chars").Body).OfType<IRLiteral>().Where(literal => literal.WrittenType?.Name == "Char").ToList();
        Assert.Equal(4, letters.Count);
        Assert.All(letters, literal => Assert.Equal("Int32", literal.Type.Name));
    }

    [Fact]
    public void A_step_keeps_the_side_the_program_wrote_its_operator_on()
    {
        List<IRIncrement> steps = IRWalk.AllExpressions(Method("Statements").Body).OfType<IRIncrement>().Take(3).ToList();

        // "i++;", "++i;", "i--;": no value is used, so none is a postfix step for the value it has.
        Assert.Equal(new[] { true, false, true }, steps.Select(step => step.IsWrittenPostfix));
        Assert.Equal(new[] { false, false, true }, steps.Select(step => step.IsDecrement));
        Assert.All(steps, step => Assert.False(step.IsPostfix));
    }

    private static string[] Conversions(string method)
    {
        return IRConversions.Implicit(Method(method))
            .Select(conversion => $"{conversion.Use}: {IRShape.Of(conversion.Expression is IRCast cast ? cast.Operand : conversion.Expression)} from {conversion.From.Name} to {conversion.To.Name}")
            .ToArray();
    }

    [Fact]
    public void The_conversions_CSharp_made_are_reported_with_the_use_each_has()
    {
        // In the order of the method: what is converted, from which type to which, and what the result is used for.
        Assert.Equal(
            new[]
            {
                "Stored: a from Int32 to Int64",
                "Stored: u from UInt32 to Int64",
                "Operand: a from Int32 to Int64",
                "Operand: u from UInt32 to Int64",
                "Operand: s from Int16 to Int32",
                "Operand: b from Byte to Int32",
                "Stored: c from Char to Int32",
                "Operand: a from Int32 to Int64",
                "Operand: u from UInt32 to Int64",
                "Operand: a from Int32 to Int64",
                "Operand: u from UInt32 to Int64",
                "Operand: s from Int16 to Int32",
                "Operand: b from Byte to Int32",
                "Argument: a from Int32 to Int64",
                "Argument: b from Byte to Int32",
                "Argument: c from Char to Int32"
            },
            Conversions("Widths").Take(16));

        // A cast the program wrote is not among them, and a literal that was converted is.
        Assert.Equal(
            new[]
            {
                "Stored: a from Int32 to Double",
                "Operand: a from Int32 to Double",
                "Operand: 2 from Int32 to Double",
                "Stored: a from Int32 to Single",
                "Stored: f from Single to Double",
                "Stored: wide from Int64 to Double",
                "Operand: g from Single to Double",
                "Operand: n from Single to Double",
                "Operand: back from Int32 to Double",
                "Operand: far from Int64 to Double"
            },
            Conversions("Reals"));

        // The other operand is reported with an operand: an emitter asks what its target makes of the two.
        IRImplicitConversion first = IRConversions.Implicit(Method("Widths")).First(conversion => conversion.Use == IRConversionUse.Operand);
        IRBinary sum = Assert.IsType<IRBinary>(first.Parent);
        Assert.Same(sum.Left, first.Expression);
        Assert.Same(sum.Right, first.Other);
        Assert.Equal("UInt32", IRConversions.Unconverted(first.Other!)!.Name);
    }

    [Theory]
    [InlineData(IRPrimitive.Int32, IRPrimitive.Int64, true)]
    [InlineData(IRPrimitive.Int32, IRPrimitive.Double, true)]
    [InlineData(IRPrimitive.UInt32, IRPrimitive.Int64, true)]
    [InlineData(IRPrimitive.Char, IRPrimitive.Int32, true)]
    [InlineData(IRPrimitive.Char, IRPrimitive.UInt16, true)]
    [InlineData(IRPrimitive.Byte, IRPrimitive.Int16, true)]
    [InlineData(IRPrimitive.Int64, IRPrimitive.Single, true)]
    [InlineData(IRPrimitive.UInt64, IRPrimitive.Double, true)]
    [InlineData(IRPrimitive.Single, IRPrimitive.Double, true)]
    [InlineData(IRPrimitive.Int32, IRPrimitive.Int32, false)]
    [InlineData(IRPrimitive.Int64, IRPrimitive.Int32, false)]
    [InlineData(IRPrimitive.Int32, IRPrimitive.UInt32, false)]
    [InlineData(IRPrimitive.SByte, IRPrimitive.UInt16, false)]
    [InlineData(IRPrimitive.Byte, IRPrimitive.Char, false)]
    [InlineData(IRPrimitive.Double, IRPrimitive.Single, false)]
    [InlineData(IRPrimitive.Boolean, IRPrimitive.Int32, false)]
    public void A_widening_conversion_is_one_CSharp_makes_by_itself(IRPrimitive from, IRPrimitive to, bool widening)
    {
        Assert.Equal(widening, IRConversions.IsWidening(from, to));
    }

    // ---- What the emitters write ----------------------------------------------------------------

    private static string Joined(IEnumerable<string> lines) => string.Join("\n", lines.Select(line => line.Trim()).Where(line => line.Length > 0)) + "\n";

    private static void AssertLines(string text, params string[] lines) => Assert.Contains(string.Join("\n", lines) + "\n", text);

    private static readonly Lazy<string> CSource = new(() =>
    {
        CCompileResult compiled = TestEnvironment.Transpile(App, COutputMode.SingleFile, BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(compiled.Emit!.SourceFiles, source => Path.GetFileName(source) == "WrittenForms.c")));
    });

    /// <summary>"cs2x_int32 x;" and "Bird* bird;": the declaration of a local, which C89 has at the start of a function.</summary>
    private static readonly System.Text.RegularExpressions.Regex Declaration = new(@"^    (?!return )[A-Za-z_]\w*\*? [A-Za-z_]\w*;$");

    /// <summary>The statements of a function of the C program, one line each, without the declarations of its locals.</summary>
    private static string C(string function)
    {
        string[] lines = CSource.Value.Split('\n');
        int start = Array.FindLastIndex(lines, line => line.StartsWith("static ", StringComparison.Ordinal) && !line.EndsWith(';') && line.Contains(" Program_" + function + "(", StringComparison.Ordinal));
        Assert.True(start >= 0 && lines[start + 1] == "{", $"The definition of {function} was not found.");
        int end = Array.IndexOf(lines, "}", start);
        return Joined(lines[(start + 2)..end].Where(line => !Declaration.IsMatch(line)));
    }

    [Fact]
    public void C_writes_a_cast_of_the_program_and_no_conversion_that_C_makes_itself()
    {
        // The five statements. A cast the program wrote is there, also "(int)" around an int. "c" in a sum of int,
        // "31" in a product of long and "a * b" in a long are converted by C as C# converts them.
        AssertLines(C("One"), "hash = (cs2x_int32)((hash * 31) + c);");
        AssertLines(C("Two"), "hash = (cs2x_int32)((((cs2x_uint32)hash) * 31) + ((cs2x_uint32)c));");
        AssertLines(C("Three"), "hash = (hash * 31) + c;");
        AssertLines(C("Four"), "lhash = (cs2x_int64)((lhash * 31) + c);");
        AssertLines(C("Five"), "total = (cs2x_int64)(a * b);");

        // A literal is the one the program wrote: C converts it where it is stored and where the other operand is wider.
        Assert.Equal(
            Joined(new[]
            {
                "x = 5;",
                "x = wide + 1;",
                "x += 2;",
                "if (wide == 0)",
                "{",
                "x = -1;",
                "}",
                "v = u + 1;",
                "e = d * 2;",
                "g = f / 2;",
                "e = 1;",
                "small_ = b + 1;",
                "x = (((x + small_) + v) + ((cs2x_int64)e)) + ((cs2x_int64)g);",
                "return x;"
            }),
            C("Literals"));

        // Stored, an operand of a wider type, an argument: converted by C. "a + u" and "a < u" are long in C# and
        // unsigned in C, so both conversions are written. Every cast of the program is written.
        Assert.Equal(
            Joined(new[]
            {
                "x = a;",
                "y = u;",
                "z = ((cs2x_int64)a) + ((cs2x_int64)u);",
                "w = s + b;",
                "v = c;",
                "t = wide + a;",
                "r = wide * u;",
                "less = ((cs2x_int64)a) < ((cs2x_int64)u);",
                "same = s == b;",
                "q = (cs2x_int32)a;",
                "p = (cs2x_int64)a;",
                "o = (cs2x_int32)c;",
                "n = (cs2x_uint32)a;",
                "m = (cs2x_int16)a;",
                "l = (cs2x_uint8)a;",
                "Program_Take(a, b, c);",
                "return (((((((((((((x + y) + z) + w) + v) + t) + r) + q) + p) + o) + n) + m) + l) + (less ? 1 : 0)) + (same ? 1 : 0);"
            }),
            C("Widths"));
        Assert.Equal(
            Joined(new[]
            {
                "x = a;",
                "y = a + d;",
                "z = ((cs2x_double)a) / 2;",
                "g = a;",
                "h = f;",
                "k = wide;",
                "m = (cs2x_double)d;",
                "n = (cs2x_single)d;",
                "back = (cs2x_int32)d;",
                "far_ = (cs2x_int64)d;",
                "return ((((((((x + y) + z) + g) + h) + k) + m) + n) + back) + far_;"
            }),
            C("Reals"));

        // A cast between classes, also to the class a value has, and a comparison with null without the
        // conversion to object that C# made for it.
        string objects = C("Objects");
        AssertLines(objects, "if (animal == NULL)");
        AssertLines(objects, "if (bird != NULL)");
        AssertLines(objects, "same = (Animal*)animal;", "up = (Animal*)bird;", "down = (Bird*)animal;", "s = (cs2x_string*)text;");
    }

    [Fact]
    public void C_writes_the_statement_the_program_wrote()
    {
        AssertLines(
            C("Statements"),
            "i = 0;",
            "i++;",
            "++i;",
            "i--;",
            "i += 2;",
            "i -= a;",
            "i <<= 1;",
            "i = i + 1;",
            "node->Count++;",
            "node->Count += b;",
            "node->Wide += a;",
            "node->Real += a;");
        AssertLines(C("Statements"), "for (k = 0; k < 3; k++)", "{", "i += k;", "}");
        AssertLines(C("Chars"), "for (i = 0; i < text->length; i++)");
        Assert.Equal(
            Joined(new[]
            {
                "r = 0;",
                "r += a;",
                "r += f;",
                "r -= u;",
                "r *= 2;",
                "r /= 4;",
                "b += 1;",
                "b <<= 1;",
                "s -= 2;",
                "u += 3;",
                "u >>= 1;",
                "u /= 2;",
                "a /= 2;",
                "a %= 3;",
                "a >>= 1;",
                "a &= 255;",
                "a |= 1;",
                "a ^= 2;",
                "d++;",
                "++d;",
                "u++;",
                "b++;",
                "return ((((r + b) + s) + u) + a) + d;"
            }),
            C("Mixed"));

        string flow = C("Flow");
        AssertLines(flow, "while (1)", "{", "r++;", "if (r > 5)", "{", "break;", "}", "if (r == 4)", "{", "continue;", "}", "}");
        AssertLines(flow, "x = y = a;", "r += x + y;", "r = -(-r);", "r = +r;", "return (r > 0) ? r : (-r);");
        AssertLines(C("Objects"), "p.Y += 4;", "p.X++;");
        AssertLines(C("Objects"), "items->items[1] += 2;", "items->items[2]++;");
    }

    private static readonly Lazy<string> JavaSource = new(() => JavaTestEnvironment.Source(JavaTestEnvironment.Transpile(App, BuildOptions.Default), "program/Program.java"));

    /// <summary>The lines of a method of the Java program.</summary>
    private static string Java(string method)
    {
        string[] lines = JavaSource.Value.Split('\n');
        int start = Array.FindIndex(lines, line => line.StartsWith("    public static ", StringComparison.Ordinal) && line.Contains(" " + method + "(", StringComparison.Ordinal));
        Assert.True(start >= 0, $"The definition of {method} was not found.");
        int end = Array.IndexOf(lines, "    }", start);
        return Joined(lines[(start + 1)..end]);
    }

    [Fact]
    public void Java_writes_a_cast_of_the_program_and_no_conversion_that_Java_makes_itself()
    {
        // The five statements. "(uint)x" is "(int) x": a uint of C# is an int of Java with the same bits.
        AssertLines(Java("One"), "hash = (int) ((hash * 31) + c);");
        AssertLines(Java("Two"), "hash = (int) ((((int) hash) * 31) + ((int) c));");
        AssertLines(Java("Three"), "hash = (hash * 31) + c;");
        AssertLines(Java("Four"), "lhash = (long) ((lhash * 31) + c);");
        AssertLines(Java("Five"), "total = (long) (a * b);");

        // A literal is the one the program wrote, a char as a char. A byte of C# is read with its mask.
        AssertLines(Java("Chars"), "if ((c >= '0') && (c <= '9')) {", "digits = (digits * 10) + (c - '0');", "}", "if (c == 'x') {", "digits++;", "}");
        AssertLines(
            Java("Literals"),
            "long x = 5;",
            "x = wide + 1;",
            "x += 2;",
            "if (wide == 0) {",
            "x = -1;",
            "}",
            "int v = u + 1;",
            "double e = d * 2;",
            "float g = f / 2;",
            "e = 1;",
            "int small = (b & 0xFF) + 1;",
            "x = (((x + small) + (v & 0xFFFFFFFFL)) + ((long) e)) + ((long) g);");

        // Java widens an int, a short, a char and a float as C# does. A uint and a byte are signed in Java: what
        // makes the value of C# from one (a mask) is written where it is read as a wider number, and no cast with it.
        AssertLines(
            Java("Widths"),
            "x = a;",
            "long y = u & 0xFFFFFFFFL;",
            "long z = a + (u & 0xFFFFFFFFL);",
            "int w = s + (b & 0xFF);",
            "int v = c;",
            "long t = wide + a;",
            "long r = wide * (u & 0xFFFFFFFFL);",
            "boolean less = a < (u & 0xFFFFFFFFL);",
            "boolean same = s == (b & 0xFF);",
            "int q = (int) a;",
            "long p = (long) a;",
            "int o = (int) c;",
            "int n = (int) a;",
            "short m = (short) a;",
            "byte l = (byte) a;",
            "program.Program.Take(a, b & 0xFF, c);");
        AssertLines(
            Java("Reals"),
            "x = a;",
            "double y = a + d;",
            "double z = ((double) a) / 2;",
            "float g = a;",
            "double h = f;",
            "double k = wide;",
            "double m = (double) d;",
            "float n = (float) d;",
            "int back = (int) d;",
            "long far = (long) d;",
            "return ((((((((x + y) + z) + g) + h) + k) + m) + n) + back) + far;");

        // A cast between classes, also to the class a value has; "is" and "as" of a subclass without a cast to Object.
        string objects = Java("Objects");
        AssertLines(objects, "if (animal instanceof program.Bird) {");
        AssertLines(objects, "program.Bird bird = animal instanceof program.Bird $p1 ? $p1 : null;");
        AssertLines(objects, "program.Animal same = (program.Animal) animal;", "program.Animal up = (program.Animal) bird;", "program.Bird down = (program.Bird) animal;", "java.lang.String s = (java.lang.String) text;");
    }

    [Fact]
    public void Java_writes_the_statement_the_program_wrote()
    {
        AssertLines(
            Java("Statements"),
            "int i = 0;",
            "i++;",
            "++i;",
            "i--;",
            "i += 2;",
            "i -= a;",
            "i <<= 1;",
            "i = i + 1;",
            "node.Count++;",
            "node.Count += b;",
            "node.Wide += a;",
            "node.Real += a;");
        AssertLines(Java("Statements"), "for (int k = 0; k < 3; k++) {", "i += k;", "}");
        AssertLines(Java("Chars"), "for (int i = 0; i < text.length(); i++) {");

        // "u /= 2" of a uint is a method in Java, and "r -= u" reads the uint with its mask.
        AssertLines(
            Java("Mixed"),
            "r = 0;",
            "r += a;",
            "r += f;",
            "r -= (double) (u & 0xFFFFFFFFL);",
            "r *= 2;",
            "r /= 4;",
            "b += 1;",
            "b <<= 1;",
            "s -= 2;",
            "u += 3;",
            "u >>>= 1;",
            "u = java.lang.Integer.divideUnsigned(u, 2);",
            "a /= 2;",
            "a %= 3;",
            "a >>= 1;",
            "a &= 255;",
            "a |= 1;",
            "a ^= 2;",
            "d++;",
            "++d;",
            "u++;",
            "b++;");

        string flow = Java("Flow");
        AssertLines(flow, "while (true) {", "r++;", "if (r > 5) {", "break;", "}", "if (r == 4) {", "continue;", "}", "}");
        AssertLines(flow, "x = y = a;", "r += x + y;", "r = -(-r);", "r = +r;", "return (r > 0) ? r : (-r);");
        AssertLines(Java("Objects"), "p.Y += 4;", "p.X++;");
        AssertLines(Java("Objects"), "items[1] += 2;", "items[2]++;");
    }

    private static readonly Lazy<string> Script = new(() => JSTestEnvironment.Script(JSTestEnvironment.Transpile(App, BuildOptions.Default)));

    private static string JS(string function) => Joined(JSTestEnvironment.Function(Script.Value, "Program_" + function).Split('\n'));

    [Fact]
    public void JavaScript_writes_a_cast_of_the_program_as_what_brings_a_number_into_the_type()
    {
        // The five statements. "(int)x" is "x | 0", also around an int, and "(uint)x" is "x >>> 0". An int that is
        // read in a sum is "(c | 0)": that is how an int is written there, and no conversion (SPEC.md, "Numbers on each target").
        AssertLines(JS("One"), "hash = ((Math.imul(hash, 31) + (c | 0)) | 0) | 0;");
        AssertLines(JS("Two"), "hash = ((Math.imul(hash >>> 0, 31) >>> 0) + (c >>> 0)) | 0;");
        AssertLines(JS("Three"), "hash = (Math.imul(hash, 31) + (c | 0)) | 0;");
        // A long is two numbers: a cast to it is the two assignments, with no text of its own.
        AssertLines(JS("Five"), "$t1 = Math.imul(a, b);", "total = $t1;", "total$hi = $t1 >> 31;");

        string widths = JS("Widths");
        AssertLines(widths, "var q = a | 0;");
        AssertLines(widths, "var o = c | 0;", "var n = a >>> 0;", "var m = (a << 16) >> 16;", "var l = a & 255;");
        AssertLines(widths, "var w = ((s | 0) + (b | 0)) | 0;", "var v = c;");

        // "(double)x" is "+x" and "(float)x" is Math.fround. A conversion C# made to a double is no text: every number is one.
        AssertLines(JS("Reals"), "var x = a;", "var y = a + d;", "var z = (+a) / 2;", "var g = a;", "var h = f;");
        AssertLines(JS("Reals"), "var m = +d;", "var n = Math.fround(d);", "var back = d | 0;");

        // An enum is its number: a cast between the two is the cast to that number.
        AssertLines(JS("Statements"), "var color = 1;", "var code = color | 0;", "color = a | 0;");
    }

    [Fact]
    public void JavaScript_writes_the_statement_the_program_wrote_where_the_operator_of_JavaScript_is_the_one_of_CSharp()
    {
        // A sum of int is written as a 32-bit integer, which "+=" and "++" of JavaScript are not. "<<=", "&=" and
        // the operators of a double are the ones of C#.
        AssertLines(
            JS("Statements"),
            "var i = 0;",
            "i = ((i | 0) + 1) | 0;",
            "i = ((i | 0) + 1) | 0;",
            "i = ((i | 0) - 1) | 0;",
            "i = ((i | 0) + 2) | 0;",
            "i = ((i | 0) - (a | 0)) | 0;",
            "i <<= 1;",
            "i = ((i | 0) + 1) | 0;");
        AssertLines(JS("Statements"), "node.Real += a;");
        AssertLines(JS("Statements"), "for (var k = 0; k < 3; k = ((k | 0) + 1) | 0) {");
        AssertLines(
            JS("Mixed"),
            "var r = 0;",
            "r += a;",
            "r += f;",
            "r -= u;",
            "r *= 2;",
            "r /= 4;",
            "b = ((b | 0) + 1) | 0;",
            "b <<= 1;",
            "s = ((s | 0) - 2) | 0;",
            "u += 3;",
            "u >>>= 1;",
            "u = (u / 2) >>> 0;",
            "a = (a / 2) | 0;",
            "a = (a % 3) | 0;",
            "a >>= 1;",
            "a &= 255;",
            "a |= 1;",
            "a ^= 2;",
            "d++;",
            "++d;",
            "u++;",
            "b++;");

        string flow = JS("Flow");
        AssertLines(flow, "while (true) {", "r = ((r | 0) + 1) | 0;", "if (r > 5) {", "break;", "}", "if (r === 4) {", "continue;", "}", "}");
        AssertLines(flow, "x = y = a;");
        AssertLines(flow, "r = +r;");
    }

    private static string Python(string function, string platform)
    {
        string text = PythonTestEnvironment.Program(PythonTestEnvironment.Transpile(App, BuildOptions.Default, platform));
        int start = text.IndexOf("\ndef Program_" + function + "(", StringComparison.Ordinal);
        Assert.True(start >= 0, $"No function {function}.");
        int end = text.IndexOf("\n#", start + 1, StringComparison.Ordinal);
        return Joined(text[(start + 1)..end].Split('\n').Skip(1));
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void Python_writes_a_cast_of_the_program_as_what_brings_a_number_into_the_type(string platform)
    {
        // The five statements. A cast that can change the value is what brings it into the type: the low bits moved
        // to both sides of zero for a signed type, a mask for an unsigned one. A cast that cannot ("(uint)c" of a
        // char) is "int(c)": the cast of Python, which keeps the value.
        AssertLines(Python("One", platform), "hash_2 = ((((hash_2 * 31) + c) + 0x80000000) & 0xFFFFFFFF) - 0x80000000");
        AssertLines(Python("Two", platform), "hash_2 = (((((hash_2 & 0xFFFFFFFF) * 31) + int(c)) + 0x80000000) & 0xFFFFFFFF) - 0x80000000");
        AssertLines(Python("Three", platform), "hash_2 = (hash_2 * 31) + c");
        AssertLines(Python("Four", platform), "lhash = ((((lhash * 31) + c) + 0x8000000000000000) & 0xFFFFFFFFFFFFFFFF) - 0x8000000000000000");
        AssertLines(Python("Five", platform), "total = (((a * b) + 0x8000000000000000) & 0xFFFFFFFFFFFFFFFF) - 0x8000000000000000");

        // No conversion C# made between whole numbers is written: an int of Python has every width. A cast the
        // program wrote to a type that holds every value of the operand ("(int)a" and "(long)a" of an int, "(int)c"
        // of a char) is "int(x)"; "(uint)a", "(short)a" and "(byte)a" of an int can change the value.
        Assert.Equal(
            Joined(new[]
            {
                "x = a",
                "y = u",
                "z = a + u",
                "w = s + b",
                "v = c",
                "t = wide + a",
                "r = wide * u",
                "less = a < u",
                "same = s == b",
                "q = int(a)",
                "p = int(a)",
                "o = int(c)",
                "n = a & 0xFFFFFFFF",
                "m = ((a + 0x8000) & 0xFFFF) - 0x8000",
                "l = a & 0xFF",
                "Program_Take(a, b, c)",
                "return (((((((((((((x + y) + z) + w) + v) + t) + r) + q) + p) + o) + n) + m) + l) + (1 if less else 0)) + (1 if same else 0)"
            }),
            Python("Widths", platform));

        // A whole number that is stored as a floating point number is made one: Python keeps an int an int. As an
        // operand next to a float it is written as it is. "(double)x" and "(float)x" are float(x), "(int)x" of a double int(x).
        Assert.Equal(
            Joined(new[]
            {
                "x = float(a)",
                "y = a + d",
                "z = float(a) / 2.0",
                "g = float(a)",
                "h = f",
                "k = float(wide)",
                "m = float(d)",
                "n = float(d)",
                "back = int(d)",
                "far = int(d)",
                "return ((((((((x + y) + z) + g) + h) + k) + m) + n) + back) + far"
            }),
            Python("Reals", platform));
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void Python_writes_the_statement_the_program_wrote_where_Python_has_it(string platform)
    {
        // "x++" is "x += 1": Python has no "++". "/=" and "%=" of whole numbers round differently in Python. A field
        // of an object, an element and a whole number added to a floating-point variable stay plain assignments:
        // "+=" is slower there in Python (measured), and the plain assignment is the form the user chose.
        AssertLines(
            Python("Statements", platform),
            "i = 0",
            "i += 1",
            "i += 1",
            "i -= 1",
            "i += 2",
            "i -= a",
            "i <<= 1",
            "i = i + 1",
            "node.Count = node.Count + 1",
            "node.Count = node.Count + b",
            "node.Wide = node.Wide + a",
            "node.Real = node.Real + a");
        Assert.Equal(
            Joined(new[]
            {
                "r = 0.0",
                "r = r + a",
                "r += f",
                "r = r - u",
                "r *= 2.0",
                "r /= 4.0",
                "b += 1",
                "b <<= 1",
                "s -= 2",
                "u += 3",
                "u >>= 1",
                "u = u // 2",
                "a = (a // 2) if (a >= 0) else (-((-a) // 2))",
                "a = (a % 3) if (a >= 0) else (-((-a) % 3))",
                "a >>= 1",
                "a &= 255",
                "a |= 1",
                "a ^= 2",
                "d += 1",
                "d += 1",
                "u += 1",
                "b += 1",
                "return ((((r + b) + s) + u) + a) + d"
            }),
            Python("Mixed", platform));

        string flow = Python("Flow", platform);
        AssertLines(flow, "while True:", "r += 1", "if r > 5:", "break", "if r == 4:", "continue");
        AssertLines(flow, "x = y = a", "r += x + y", "r = -(-r)", "r = +r", "return r if (r > 0) else (-r)");

        // A field of a struct in a variable, an element of an array, and a sum with calls in it.
        AssertLines(Python("Objects", platform), "p.X = 3", "p.Y = p.Y + 4", "p.X = p.X + 1");
        AssertLines(Python("Objects", platform), "items[1] = items[1] + 2", "items[2] = items[2] + 1");
        AssertLines(Python("Objects", platform), "r += ((((((items[1] + items[2]) + p.X) + p.Y) + same.Legs_v3()) + up.Legs_v3()) + down.Legs_v3()) + len(s)");
    }
}
using CS2X.Emitter.C;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of the rule that an operation which is the operand of another operation is written in
/// parentheses on every target (AGENTS.md, "What the program wrote"): the C# compiler has grouped
/// the operations of the program, and the parentheses say that grouping in the target, so no
/// target's own order of operations decides what is computed. What stands alone (the right side
/// of an assignment, an argument, an index, a condition) has none.
///
/// The program is Tests/Apps/Parentheses, which every target runs with the output of .NET (the
/// application tests): each line it prints changes when two operations are grouped the other
/// way. These tests pin what each emitter writes for it.
/// </summary>
public sealed class ParenthesesTests
{
    private const string App = "Apps/Parentheses";

    /// <summary>The lines of a function, from the text its definition starts with to the text it ends with, without indentation.</summary>
    private static string[] Lines(string text, string start, string end, bool last = false)
    {
        int from = last ? text.LastIndexOf(start, StringComparison.Ordinal) : text.IndexOf(start, StringComparison.Ordinal);
        Assert.True(from >= 0, $"'{start.Trim()}' was not found.");
        int to = text.IndexOf(end, from, StringComparison.Ordinal);
        Assert.True(to > from, $"'{start.Trim()}' does not end.");
        return text.Substring(from, to + end.Length - from).Split('\n').Select(line => line.Trim()).Where(line => line.Length > 0).ToArray();
    }

    private static readonly Lazy<string> CSource = new(() =>
    {
        CCompileResult compiled = TestEnvironment.Transpile(App, COutputMode.SingleFile, BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(compiled.Emit!.SourceFiles, source => Path.GetFileName(source) == "Parentheses.c")));
    });

    /// <summary>The definition of a function of the C program: the last place its name is declared.</summary>
    private static string[] C(string name) => Lines(CSource.Value, "static cs2x_int32 Program_" + name + "(", "\n}\n", last: true);

    private static readonly Lazy<string> JavaSource = new(() => JavaTestEnvironment.Source(JavaTestEnvironment.Transpile(App, BuildOptions.Default), "program/Program.java"));

    private static string[] Java(string name) => Lines(JavaSource.Value, "    public static int " + name + "(", "\n    }\n");

    private static readonly Lazy<string> Script = new(() => JSTestEnvironment.Script(JSTestEnvironment.Transpile(App, BuildOptions.Default)));

    private static string[] JS(string name) => Lines(JSTestEnvironment.Function(Script.Value, "Program_" + name), "function ", "\n}\n");

    /// <summary>A function of the Python program: it ends where the comment of the next one begins.</summary>
    private static string[] Python(string text, string name) => Lines(text, "def Program_" + name + "(", "\n#")[..^1];

    [Fact]
    public void C_writes_an_operation_that_is_an_operand_in_parentheses()
    {
        Assert.Equal(
            new[]
            {
                "static cs2x_int32 Program_Tests(cs2x_int32 a, cs2x_int32 b, cs2x_int32 c, cs2x_bool f, cs2x_bool g)",
                "{",
                "System_Console_WriteLine__Int32(Program_Bit((f && g) || (!f)));",
                "System_Console_WriteLine__Int32(Program_Bit(f || (g && (!f))));",
                "System_Console_WriteLine__Int32(Program_Bit((f || g) && (!f)));",
                "System_Console_WriteLine__Int32(Program_Bit(!(f && g)));",
                "System_Console_WriteLine__Int32(Program_Bit((!f) && g));",
                "System_Console_WriteLine__Int32(Program_Bit((a < b) == (b < c)));",
                "System_Console_WriteLine__Int32(Program_Bit((a < b) != (b > c)));",
                "System_Console_WriteLine__Int32(Program_Bit(((a + b) > c) && ((a - b) < c)));",
                "System_Console_WriteLine__Int32(Program_Bit((f == g) == 0));",
                "System_Console_WriteLine__Int32(Program_Bit(f == (g == 0)));",
                "System_Console_WriteLine__Int32(Program_Bit(f ^ (g & f)));",
                "System_Console_WriteLine__Int32(Program_Bit((f ^ g) & f));",
                "System_Console_WriteLine__Int32(Program_Bit(f | (g & (!f))));",
                "System_Console_WriteLine__Int32(Program_Bit((a & b) == c));",
                "System_Console_WriteLine__Int32(Program_Bit((a == (b + 1)) || (c != (a - b))));",
                "System_Console_WriteLine__Int32(Program_Bit((!(a > b)) == (c > b)));",
                "return Program_Bit(((a > b) && (b > c)) || (f != g));",
                "}"
            },
            C("Tests"));

        Assert.Equal(
            new[]
            {
                "static cs2x_int32 Program_Choices(cs2x_int32 a, cs2x_int32 b, cs2x_bool f, cs2x_bool g)",
                "{",
                "System_Console_WriteLine__Int32((a > b) ? (a - b) : (b - a));",
                "System_Console_WriteLine__Int32(f ? (g ? 1 : 2) : 3);",
                "System_Console_WriteLine__Int32(f ? 1 : (g ? 2 : 3));",
                "System_Console_WriteLine__Int32((f ? 1 : 2) + (g ? 3 : 4));",
                "System_Console_WriteLine__Int32(-(f ? a : b));",
                "System_Console_WriteLine__Int32((g ? a : b) * 2);",
                "System_Console_WriteLine__Int32(g ? a : (b * 2));",
                "System_Console_WriteLine__Int32(((f ? a : b) > (g ? a : b)) ? 10 : 20);",
                "System_Console_WriteLine__Int32((f && g) ? (a + 1) : (b - 1));",
                "System_Console_WriteLine__Int32((f || g) ? (a + 1) : (b - 1));",
                "return (f ? a : b) - (g ? a : b);",
                "}"
            },
            C("Choices"));
    }

    [Fact]
    public void Java_writes_an_operation_that_is_an_operand_in_parentheses()
    {
        Assert.Equal(
            new[]
            {
                "public static int Tests(int a, int b, int c, boolean f, boolean g) {",
                "system.Console.WriteLine__Int32(program.Program.Bit((f && g) || (!f)));",
                "system.Console.WriteLine__Int32(program.Program.Bit(f || (g && (!f))));",
                "system.Console.WriteLine__Int32(program.Program.Bit((f || g) && (!f)));",
                "system.Console.WriteLine__Int32(program.Program.Bit(!(f && g)));",
                "system.Console.WriteLine__Int32(program.Program.Bit((!f) && g));",
                "system.Console.WriteLine__Int32(program.Program.Bit((a < b) == (b < c)));",
                "system.Console.WriteLine__Int32(program.Program.Bit((a < b) != (b > c)));",
                "system.Console.WriteLine__Int32(program.Program.Bit(((a + b) > c) && ((a - b) < c)));",
                "system.Console.WriteLine__Int32(program.Program.Bit((f == g) == false));",
                "system.Console.WriteLine__Int32(program.Program.Bit(f == (g == false)));",
                "system.Console.WriteLine__Int32(program.Program.Bit(f ^ (g & f)));",
                "system.Console.WriteLine__Int32(program.Program.Bit((f ^ g) & f));",
                "system.Console.WriteLine__Int32(program.Program.Bit(f | (g & (!f))));",
                "system.Console.WriteLine__Int32(program.Program.Bit((a & b) == c));",
                "system.Console.WriteLine__Int32(program.Program.Bit((a == (b + 1)) || (c != (a - b))));",
                "system.Console.WriteLine__Int32(program.Program.Bit((!(a > b)) == (c > b)));",
                "return program.Program.Bit(((a > b) && (b > c)) || (f != g));",
                "}"
            },
            Java("Tests"));

        Assert.Equal(
            new[]
            {
                "public static int Choices(int a, int b, boolean f, boolean g) {",
                "system.Console.WriteLine__Int32((a > b) ? (a - b) : (b - a));",
                "system.Console.WriteLine__Int32(f ? (g ? 1 : 2) : 3);",
                "system.Console.WriteLine__Int32(f ? 1 : (g ? 2 : 3));",
                "system.Console.WriteLine__Int32((f ? 1 : 2) + (g ? 3 : 4));",
                "system.Console.WriteLine__Int32(-(f ? a : b));",
                "system.Console.WriteLine__Int32((g ? a : b) * 2);",
                "system.Console.WriteLine__Int32(g ? a : (b * 2));",
                "system.Console.WriteLine__Int32(((f ? a : b) > (g ? a : b)) ? 10 : 20);",
                "system.Console.WriteLine__Int32((f && g) ? (a + 1) : (b - 1));",
                "system.Console.WriteLine__Int32((f || g) ? (a + 1) : (b - 1));",
                "return (f ? a : b) - (g ? a : b);",
                "}"
            },
            Java("Choices"));
    }

    [Fact]
    public void JavaScript_writes_an_operation_that_is_an_operand_in_parentheses()
    {
        // "x | 0" and "(x + y) | 0" are operations of JavaScript like any other: each is in parentheses where it is an operand.
        Assert.Equal(
            new[]
            {
                "function Program_Tests(a, b, c, f, g) {",
                "System_Console_WriteLine__Int32(Program_Bit((f && g) || (!f)));",
                "System_Console_WriteLine__Int32(Program_Bit(f || (g && (!f))));",
                "System_Console_WriteLine__Int32(Program_Bit((f || g) && (!f)));",
                "System_Console_WriteLine__Int32(Program_Bit(!(f && g)));",
                "System_Console_WriteLine__Int32(Program_Bit((!f) && g));",
                "System_Console_WriteLine__Int32(Program_Bit((a < b) === (b < c)));",
                "System_Console_WriteLine__Int32(Program_Bit((a < b) !== (b > c)));",
                "System_Console_WriteLine__Int32(Program_Bit(((((a | 0) + (b | 0)) | 0) > c) && ((((a | 0) - (b | 0)) | 0) < c)));",
                "System_Console_WriteLine__Int32(Program_Bit((f === g) === false));",
                "System_Console_WriteLine__Int32(Program_Bit(f === (g === false)));",
                "System_Console_WriteLine__Int32(Program_Bit(f !== ((g & f) !== 0)));",
                "System_Console_WriteLine__Int32(Program_Bit(((f !== g) & f) !== 0));",
                "System_Console_WriteLine__Int32(Program_Bit((f | ((g & (!f)) !== 0)) !== 0));",
                "System_Console_WriteLine__Int32(Program_Bit((a & b) === c));",
                "System_Console_WriteLine__Int32(Program_Bit((a === (((b | 0) + 1) | 0)) || (c !== (((a | 0) - (b | 0)) | 0))));",
                "System_Console_WriteLine__Int32(Program_Bit((!(a > b)) === (c > b)));",
                "return Program_Bit(((a > b) && (b > c)) || (f !== g));",
                "}"
            },
            JS("Tests"));

        Assert.Equal(
            new[]
            {
                "function Program_Choices(a, b, f, g) {",
                "System_Console_WriteLine__Int32((a > b) ? (((a | 0) - (b | 0)) | 0) : (((b | 0) - (a | 0)) | 0));",
                "System_Console_WriteLine__Int32(f ? (g ? 1 : 2) : 3);",
                "System_Console_WriteLine__Int32(f ? 1 : (g ? 2 : 3));",
                "System_Console_WriteLine__Int32(((f ? 1 : 2) + (g ? 3 : 4)) | 0);",
                "System_Console_WriteLine__Int32((-(f ? a : b)) | 0);",
                "System_Console_WriteLine__Int32(Math.imul(g ? a : b, 2));",
                "System_Console_WriteLine__Int32(g ? a : Math.imul(b, 2));",
                "System_Console_WriteLine__Int32(((f ? a : b) > (g ? a : b)) ? 10 : 20);",
                "System_Console_WriteLine__Int32((f && g) ? (((a | 0) + 1) | 0) : (((b | 0) - 1) | 0));",
                "System_Console_WriteLine__Int32((f || g) ? (((a | 0) + 1) | 0) : (((b | 0) - 1) | 0));",
                "return ((f ? a : b) - (g ? a : b)) | 0;",
                "}"
            },
            JS("Choices"));

        Assert.Equal(
            new[]
            {
                "function Program_Bits(a, b, c) {",
                "System_Console_WriteLine__Int32(a << ((2 + (b | 0)) | 0));",
                "System_Console_WriteLine__Int32(((a << 2) + (b | 0)) | 0);",
                "System_Console_WriteLine__Int32((a & b) | c);",
                "System_Console_WriteLine__Int32(a & (b | c));",
                "System_Console_WriteLine__Int32(a ^ (b & (~c)));",
                "System_Console_WriteLine__Int32((a ^ b) & (~c));",
                "System_Console_WriteLine__Int32(a | (b ^ c));",
                "System_Console_WriteLine__Int32((a | b) ^ c);",
                "System_Console_WriteLine__Int32(((~a) + 1) | 0);",
                "System_Console_WriteLine__Int32(~(((a | 0) + 1) | 0));",
                "System_Console_WriteLine__Int32((a >> 1) << 2);",
                "System_Console_WriteLine__Int32(a >> 4);",
                "System_Console_WriteLine__Int32((((a | 0) + (b | 0)) | 0) >> 1);",
                "System_Console_WriteLine__Int32(((a | 0) + (b >> 1)) | 0);",
                "System_Console_WriteLine__Int32(a & (((b | 0) + (c | 0)) | 0));",
                "System_Console_WriteLine__Int32(((a & b) + (c | 0)) | 0);",
                "return (a << 1) | ((b & c) ^ a);",
                "}"
            },
            JS("Bits"));
    }

    [Fact]
    public void JavaScript_writes_a_condition_and_a_header_without_parentheses_of_their_own()
    {
        Assert.Equal(
            new[]
            {
                "function Program_Statements(a, b, c, f, g) {",
                "var r = 0;",
                "if (((((a | 0) + (b | 0)) | 0) > c) || (f && (!g))) {",
                "r = ((r | 0) + 1) | 0;",
                "}",
                "if ((!((((a | 0) + (b | 0)) | 0) > c)) || (f && g)) {",
                "r = ((r | 0) + 10) | 0;",
                "}",
                "while ((Math.imul(a, 2) < (((b | 0) + (c | 0)) | 0)) && (!g)) {",
                "a = ((a | 0) + 1) | 0;",
                "}",
                "for (var i = 0; i < (((a | 0) + (b | 0)) | 0); i = ((i | 0) + 2) | 0) {",
                "r = ((r | 0) + ((Math.imul(i, 2) - 1) | 0)) | 0;",
                "}",
                "do {",
                "r = ((r | 0) - (((((a | 0) - (b | 0)) | 0) + 1) | 0)) | 0;",
                "} while (r > ((Math.imul(a, b) + (c | 0)) | 0));",
                "switch (((((a | 0) - (b | 0)) | 0) + (c | 0)) | 0) {",
                "case 3:",
                "r = ((r | 0) + 100) | 0;",
                "break;",
                "default:",
                "r = ((r | 0) + 1000) | 0;",
                "break;",
                "}",
                "return (((-r) | 0) + Math.imul(a, ((b | 0) - (c | 0)) | 0)) | 0;",
                "}"
            },
            JS("Statements"));
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void Python_writes_an_operation_that_is_an_operand_in_parentheses(string platform)
    {
        // "not", a comparison in a comparison and the three parts of "x if c else y" are the places where the order
        // of Python is not the one of C#: "not a == b" and "a < b == b < c" mean something else there.
        string text = PythonTestEnvironment.Program(PythonTestEnvironment.Transpile(App, BuildOptions.Default, platform));
        Assert.Equal(
            new[]
            {
                "def Program_Tests(a, b, c, f, g):",
                "System_Console_WriteLine__Int32(Program_Bit((f and g) or (not f)))",
                "System_Console_WriteLine__Int32(Program_Bit(f or (g and (not f))))",
                "System_Console_WriteLine__Int32(Program_Bit((f or g) and (not f)))",
                "System_Console_WriteLine__Int32(Program_Bit(not (f and g)))",
                "System_Console_WriteLine__Int32(Program_Bit((not f) and g))",
                "System_Console_WriteLine__Int32(Program_Bit((a < b) == (b < c)))",
                "System_Console_WriteLine__Int32(Program_Bit((a < b) != (b > c)))",
                "System_Console_WriteLine__Int32(Program_Bit(((a + b) > c) and ((a - b) < c)))",
                "System_Console_WriteLine__Int32(Program_Bit((f == g) == False))",
                "System_Console_WriteLine__Int32(Program_Bit(f == (g == False)))",
                "System_Console_WriteLine__Int32(Program_Bit(f ^ (g & f)))",
                "System_Console_WriteLine__Int32(Program_Bit((f ^ g) & f))",
                "System_Console_WriteLine__Int32(Program_Bit(f | (g & (not f))))",
                "System_Console_WriteLine__Int32(Program_Bit((a & b) == c))",
                "System_Console_WriteLine__Int32(Program_Bit((a == (b + 1)) or (c != (a - b))))",
                "System_Console_WriteLine__Int32(Program_Bit((not (a > b)) == (c > b)))",
                "return Program_Bit(((a > b) and (b > c)) or (f != g))"
            },
            Python(text, "Tests"));

        Assert.Equal(
            new[]
            {
                "def Program_Choices(a, b, f, g):",
                "System_Console_WriteLine__Int32((a - b) if (a > b) else (b - a))",
                "System_Console_WriteLine__Int32((1 if g else 2) if f else 3)",
                "System_Console_WriteLine__Int32(1 if f else (2 if g else 3))",
                "System_Console_WriteLine__Int32((1 if f else 2) + (3 if g else 4))",
                "System_Console_WriteLine__Int32(-(a if f else b))",
                "System_Console_WriteLine__Int32((a if g else b) * 2)",
                "System_Console_WriteLine__Int32(a if g else (b * 2))",
                "System_Console_WriteLine__Int32(10 if ((a if f else b) > (a if g else b)) else 20)",
                "System_Console_WriteLine__Int32((a + 1) if (f and g) else (b - 1))",
                "System_Console_WriteLine__Int32((a + 1) if (f or g) else (b - 1))",
                "return (a if f else b) - (a if g else b)"
            },
            Python(text, "Choices"));

        Assert.Equal(
            new[]
            {
                "def Program_Bits(a, b, c):",
                "System_Console_WriteLine__Int32(a << (2 + b))",
                "System_Console_WriteLine__Int32((a << 2) + b)",
                "System_Console_WriteLine__Int32((a & b) | c)",
                "System_Console_WriteLine__Int32(a & (b | c))",
                "System_Console_WriteLine__Int32(a ^ (b & (~c)))",
                "System_Console_WriteLine__Int32((a ^ b) & (~c))",
                "System_Console_WriteLine__Int32(a | (b ^ c))",
                "System_Console_WriteLine__Int32((a | b) ^ c)",
                "System_Console_WriteLine__Int32((~a) + 1)",
                "System_Console_WriteLine__Int32(~(a + 1))",
                "System_Console_WriteLine__Int32((a >> 1) << 2)",
                "System_Console_WriteLine__Int32(a >> 4)",
                "System_Console_WriteLine__Int32((a + b) >> 1)",
                "System_Console_WriteLine__Int32(a + (b >> 1))",
                "System_Console_WriteLine__Int32(a & (b + c))",
                "System_Console_WriteLine__Int32((a & b) + c)",
                "return (a << 1) | ((b & c) ^ a)"
            },
            Python(text, "Bits"));

        Assert.Equal(
            new[]
            {
                "def Program_Wide(wide, a, b):",
                "System_Console_WriteLine__Int64((wide * 31) + a)",
                "System_Console_WriteLine__Int64(wide + (a * b))",
                "System_Console_WriteLine__Int64(wide - (wide - 1))",
                "System_Console_WriteLine__Int64((wide - a) - b)",
                "System_Console_WriteLine__Int64(wide - (a - b))",
                "System_Console_WriteLine__Int64((-wide) * 2)",
                "System_Console_WriteLine__Int64(-(wide + 2))",
                "_t1 = (wide // 3) if (wide >= 0) else (-((-wide) // 3))",
                "System_Console_WriteLine__Int64((_t1 % 5) if (_t1 >= 0) else (-((-_t1) % 5)))",
                "System_Console_WriteLine__Int64((wide // 2) if (wide >= 0) else (-((-wide) // 2)))",
                "System_Console_WriteLine__Int64((wide << 3) | (wide >> 2))",
                "System_Console_WriteLine__Int64(wide << (3 + a))",
                "mask = a",
                "System_Console_WriteLine__Int64((wide & 12) | mask)",
                "System_Console_WriteLine__Int64(wide & (12 | mask))",
                "System_Console_WriteLine__Int32(Program_Bit(wide < (a + b)))",
                "System_Console_WriteLine__Int32(Program_Bit(((wide - 1) == (a * b)) or ((wide + 1) > 0)))",
                "System_Console_WriteLine__Int64((wide - a) if (wide > a) else (a - wide))",
                "_t2 = a - b",
                "return (wide * (a + b)) - ((wide // _t2) if ((wide ^ _t2) >= 0) else (-((-wide) // _t2)))"
            },
            Python(text, "Wide"));
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void Python_writes_a_condition_without_parentheses_of_its_own(string platform)
    {
        string text = PythonTestEnvironment.Program(PythonTestEnvironment.Transpile(App, BuildOptions.Default, platform));
        Assert.Equal(
            new[]
            {
                "def Program_Statements(a, b, c, f, g):",
                "r = 0",
                "if ((a + b) > c) or (f and (not g)):",
                "r += 1",
                "if (not ((a + b) > c)) or (f and g):",
                "r += 10",
                "while ((a * 2) < (b + c)) and (not g):",
                "a += 1",
                "i = 0",
                "while i < (a + b):",
                "r += (i * 2) - 1",
                "i += 2",
                "while True:",
                "r -= (a - b) + 1",
                "if not (r > ((a * b) + c)):",
                "break",
                "selector0 = (a - b) + c",
                "if selector0 == 3:",
                "r += 100",
                "else:",
                "r += 1000",
                "return (-r) + (a * (b - c))"
            },
            Python(text, "Statements"));
    }
}

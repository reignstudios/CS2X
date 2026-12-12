using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Emitter.C;
using CS2X.IntermediateSyntax;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of <c>throw</c> where a value stands (<c>a ?? throw e</c>, <c>c ? a : throw e</c>), by
/// reading the IntermediateSyntax of Tests/Lowering/ThrowExpression.cs and the code the emitters
/// write. Nothing is run here: Tests/Apps/ThrowExpressions is the program every target runs
/// against the output of .NET, and Tests/Threads/ThreadThrowExpressions the one with threads.
///
/// No target has a throw expression. IntermediateSyntax has two forms for it, and chooses by
/// where it stands, not by target: where the "??" or "?:" is the whole value of a declaration, a
/// return or an assignment whose target takes nothing to find, the test is a statement before
/// it ("if (!c) throw e;"), which is the same code written without a throw expression; anywhere
/// else it is the call of a method the loader makes, which throws what it is given and never
/// returns. Each is one form that every emitter can write as it stands: no emitter is asked
/// anything.
/// </summary>
public sealed class ThrowExpressionTests
{
    private static readonly string Source = Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Lowering", "ThrowExpression.cs");

    private static readonly Lazy<IRProgram> Loaded = new(Load);

    private static IRProgram Load()
    {
        ProjectInfo coreLib = ProjectLoader.Load(TestEnvironment.CoreLibProject);
        ProjectInfo project = ProjectLoader.FromSources("ThrowExpression", Path.GetDirectoryName(Source)!, new[] { Source }, new[] { coreLib });
        FrontEndResult result = FrontEnd.Load(project, CCompiler.Analyzers?.Invoke());
        Assert.True(result.Success, "Loading failed:\n" + string.Join("\n", result.Diagnostics));
        Assert.Empty(result.Errors);
        return result.Program!;
    }

    private static IRMethod Method(string name, string type = "Program")
    {
        return Assert.Single(Loaded.Value.AllMethods, method => method.Name == name && method.DeclaringType.Name == type);
    }

    /// <summary>A statement as one line of text: "var x = v;" declares a local, and the rest reads as C#.</summary>
    private static string Shape(IRStatement statement)
    {
        return statement switch
        {
            IRBlock block => "{ " + string.Concat(block.Statements.Select(inner => Shape(inner) + " ")) + "}",
            IRLocalDeclaration declaration => "var " + declaration.Local.Name + (declaration.Initializer != null ? " = " + IRShape.Of(declaration.Initializer) : "") + ";",
            IRExpressionStatement expression => IRShape.Of(expression.Expression) + ";",
            IRIf { WhenFalse: null } test => "if " + IRShape.Of(test.Condition) + " " + Shape(test.WhenTrue),
            IRThrow thrown => "throw" + (thrown.Value != null ? " " + IRShape.Of(thrown.Value) : "") + ";",
            IRReturn returned => "return" + (returned.Value != null ? " " + IRShape.Of(returned.Value) : "") + ";",
            IRFor loop => "for (" + string.Concat(loop.Initializers.Select(inner => Shape(inner) + " ")) + "...)",
            _ => statement.GetType().Name
        };
    }

    private static List<IRCall> Throwers(IRMethod method)
    {
        return IRWalk.AllExpressions(method.Body).OfType<IRCall>().Where(call => call.Method.NeverReturns).ToList();
    }

    private const string Throw = "{ throw (Exception)new Missing(\"m\"); }";
    private const string Call = "Of((Exception)new Missing(\"m\"))";

    // ---- A statement that tests first -----------------------------------------------------------

    [Theory]
    // "T x = a ?? throw e;" for a local of the type of "a": the local is declared with "a" and tested.
    [InlineData("Declared", "{ var kept = text; if (kept == null) " + Throw + " return kept; }")]
    [InlineData("DeclaredFromField", "{ var kept = node.Name; if (kept == null) " + Throw + " return kept; }")]
    // Any other declaration: the test, then the declaration with the side that does not throw.
    [InlineData("DeclaredConverted", "{ if (text == null) " + Throw + " var kept = (Object)text; return kept; }")]
    [InlineData("DeclaredWhenFalse", "{ if LogicalNot((value GreaterThan 0)) " + Throw + " var kept = value; return kept; }")]
    // A return. What is tested is read once: a variable of the method where it is, anything else into a temporary.
    [InlineData("Returned", "{ if (text == null) " + Throw + " return text; }")]
    [InlineData("ReturnedFromField", "{ temp0 = node.Name; if (temp0 == null) " + Throw + " return temp0; }")]
    [InlineData("ReturnedFromCall", "{ temp0 = Text(); if (temp0 == null) " + Throw + " return temp0; }")]
    [InlineData("WhenFalse", "{ if LogicalNot((value GreaterThan 0)) " + Throw + " return value; }")]
    [InlineData("WhenTrue", "{ if (value LessThan 0) " + Throw + " return (value + 1); }")]
    // The conversion of the whole value stays around the side that is kept.
    [InlineData("Converted", "{ if LogicalNot((value GreaterThan 0)) " + Throw + " return (Int64)value; }")]
    [InlineData("Cast", "{ if LogicalNot((value GreaterThan 0)) " + Throw + " return (Int32)value; }")]
    // An assignment to a variable of the method: it is written only when nothing is thrown.
    [InlineData("Assigned", "{ var kept = \"a\"; if (text == null) " + Throw + " kept = text; return kept; }")]
    [InlineData("ByReference", "{ if (text == null) " + Throw + " place = text; }")]
    [InlineData("Discarded", "{ if (text == null) " + Throw + " text; }")]
    public void A_statement_that_takes_its_value_from_the_test_has_the_test_before_it(string name, string shape)
    {
        IRMethod method = Method(name);
        Assert.Equal(shape, Shape(method.Body!));
        Assert.Empty(Throwers(method));
        Assert.False(method.HasLowerings);
        Assert.DoesNotContain(IRWalk.AllExpressions(method.Body), expression => expression.Lowering != null);
    }

    [Theory]
    [InlineData("SetName", "{ if (name == null) { throw (Exception)new Missing(\"name\"); } this.Name = name; }")]
    [InlineData("SetAuto", "{ if (name == null) { throw (Exception)new Missing(\"auto\"); } this.Auto = name; }")]
    [InlineData("NameOrThrow", "{ temp0 = this.Name; if (temp0 == null) { throw (Exception)new Missing(\"no name\"); } return temp0; }")]
    public void A_member_of_this_is_a_target_that_takes_nothing_to_find(string name, string shape)
    {
        IRMethod method = Method(name, "Node");
        Assert.Equal(shape, Shape(method.Body!));
        Assert.Empty(Throwers(method));
        Assert.False(method.HasLowerings);
    }

    [Theory]
    [InlineData("Whole")]
    [InlineData("WholeVoid")]
    public void A_throw_that_is_the_whole_body_is_a_throw_statement(string name)
    {
        IRMethod method = Method(name);
        Assert.Equal(Throw, Shape(method.Body!));
        Assert.False(method.NeverReturns);
    }

    // ---- The call of a method that throws -------------------------------------------------------

    [Theory]
    // In an argument, and next to something that is evaluated before it.
    [InlineData("Argument", "Int32", "{ return Twice(((value GreaterThan 0) ? value : " + Call + ")); }")]
    [InlineData("Sum", "Int32", "{ return (Next() + ((value GreaterThan 0) ? value : " + Call + ")); }")]
    [InlineData("Wide", "Int64", "{ return (1 + ((value GreaterThan 0) ? value : " + Call + ")); }")]
    [InlineData("Struct", "Pair", "{ return Same(((pair.A != 0) ? pair : " + Call + ")); }")]
    // A target that takes something to find is found before the value is evaluated, and a static
    // field may run a static constructor.
    [InlineData("Element", "Int32", "{ items[Next()] = ((value GreaterThan 0) ? value : " + Call + "); }")]
    [InlineData("Member", "String", "{ node.Name = ((text != null) ? text : " + Call + "); }")]
    [InlineData("Static", "String", "{ Node.Shared = ((text != null) ? text : " + Call + "); }")]
    // The throw is not a side of the "??" the statement takes its value from.
    [InlineData("Nested", "String", "{ return ((first != null) ? first : ((second != null) ? second : " + Call + ")); }")]
    // No statement can come before the first part of "for".
    [InlineData("InFor", "String", "{ for (var each = ((text != null) ? text : " + Call + "); ...) }")]
    public void Anywhere_else_it_is_the_call_of_a_method_that_throws(string name, string type, string shape)
    {
        IRMethod method = Method(name);
        Assert.Equal(shape, Shape(method.Body!));
        Assert.False(method.HasLowerings);

        // The method the loader made for values of this type.
        IRCall call = Assert.Single(Throwers(method));
        IRMethod thrower = call.Method;
        Assert.Null(call.Instance);
        Assert.False(call.IsVirtual);
        Assert.Equal("Of", thrower.Name);
        Assert.Equal("CS2X.ThrowExpression", thrower.DeclaringType.FullName);
        Assert.True(thrower.IsStatic);
        Assert.True(thrower.NeverReturns);
        Assert.Equal(type, thrower.ReturnType.Name);
        Assert.Same(thrower.ReturnType, call.Type);
        Assert.Same(thrower.ReturnType, Assert.Single(thrower.TypeArguments));

        // It throws what it is given, which the caller evaluates only on the side that throws.
        IRParameter parameter = Assert.Single(thrower.Parameters);
        Assert.Same(Loaded.Value.ExceptionType, parameter.Type);
        IRThrow thrown = Assert.IsType<IRThrow>(Assert.Single(thrower.Body!.Statements));
        Assert.Same(parameter, Assert.IsType<IRParameterReference>(thrown.Value).Parameter);
    }

    [Fact]
    public void There_is_one_method_that_throws_for_each_type_of_value()
    {
        IRType owner = Assert.Single(Loaded.Value.Types, type => type.FullName == "CS2X.ThrowExpression");
        Assert.True(owner.IsStatic);
        Assert.Equal(new[] { "Int32", "Int64", "Pair", "String" }, owner.Methods.Select(method => method.ReturnType.Name).OrderBy(name => name, StringComparer.Ordinal));
        Assert.All(owner.Methods, method => Assert.True(method.NeverReturns));

        // Every call for a type is a call of the same method.
        Assert.Same(Assert.Single(Throwers(Method("Argument"))).Method, Assert.Single(Throwers(Method("Sum"))).Method);
        Assert.Same(Assert.Single(Throwers(Method("Member"))).Method, Assert.Single(Throwers(Method("Nested"))).Method);

        // No other method of the program never returns, and nothing here has two forms.
        Assert.DoesNotContain(Loaded.Value.AllMethods, method => method.NeverReturns && !ReferenceEquals(method.DeclaringType, owner));
        Assert.DoesNotContain(Loaded.Value.AllMethods, method => method.HasLowerings && method.DeclaringType.Name is "Program" or "Node");
    }

    // ---- The four emitters -----------------------------------------------------------------------
    //
    // Throws.PositiveWide, "return value > 0 ? value : throw ...;", is a statement that tests first,
    // and Throws.Values has "1L + (wide > 0 ? wide : throw ...)", a call. Every emitter writes
    // both as it writes any statement and any call; the C emitter also tells the compiler that
    // the method never returns, where the C standard of the platform can say so.

    private const string App = "Apps/ThrowExpressions";

    private static string[] CLines(COutputMode mode, string file)
    {
        CCompileResult compiled = TestEnvironment.Transpile(App, mode, BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        IEnumerable<string> files = compiled.Emit!.SourceFiles.Concat(compiled.Emit.HeaderFiles);
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(files, source => Path.GetFileName(source) == file))).Split('\n');
    }

    [Fact]
    public void The_C_emitter_writes_the_test_as_a_statement_and_marks_the_method_that_throws()
    {
        string[] lines = CLines(COutputMode.SingleFile, "ThrowExpressions.c");
        int start = Array.IndexOf(lines, "static cs2x_int64 Throws_PositiveWide(cs2x_int64 value)");
        Assert.True(start >= 0, "The definition of Throws_PositiveWide was not found.");
        int end = Array.IndexOf(lines, "}", start);
        Assert.Equal(
            new[]
            {
                "Missing* t1;",
                "if (!(value > ((cs2x_int64)0)))",
                "{",
                "t1 = (Missing*)cs2x_object_new(((const cs2x_type*)&Missing__vt));",
                "Missing__ctor(t1, cs2x_string_concat((cs2x_string*)&String_N, System_Int64_ToString(value)), 7);",
                "cs2x_throw(((cs2x_object*)((System_Exception*)t1)));",
                "}",
                "return value;"
            },
            lines[(start + 2)..end].Where(line => line.Length > 0).Select(line => System.Text.RegularExpressions.Regex.Replace(line.Trim(), @"&String_\d+", "&String_N")));

        // The method that throws: declared and defined as one that never returns.
        const string signature = "CS2X_NORETURN static cs2x_int64 m_CS2X_ThrowExpression_Of_Int64(System_Exception* exception)";
        Assert.Contains(signature + ";", lines);
        int thrower = Array.IndexOf(lines, signature);
        Assert.True(thrower >= 0, "The definition of the method that throws was not found.");
        Assert.Equal(new[] { "{", "    cs2x_throw(((cs2x_object*)exception));", "}" }, lines[(thrower + 1)..(thrower + 4)]);
        Assert.Contains(lines, line => line.Contains("wideSum = ((cs2x_int64)1) + ((wide > ((cs2x_int64)0)) ? wide : (", StringComparison.Ordinal)
            && line.EndsWith("m_CS2X_ThrowExpression_Of_Int64((System_Exception*)t3)));", StringComparison.Ordinal));

        // No other function of the program is marked.
        Assert.All(lines.Where(line => line.StartsWith("CS2X_NORETURN static ", StringComparison.Ordinal)), line => Assert.Contains(" m_CS2X_ThrowExpression_Of_", line));
    }

    [Fact]
    public void With_several_files_the_header_says_that_the_method_never_returns()
    {
        // The callers are in other files than the method: only its declaration tells their compiler.
        Assert.Contains("CS2X_NORETURN cs2x_int64 m_CS2X_ThrowExpression_Of_Int64(System_Exception* exception);", CLines(COutputMode.MultipleFiles, "ThrowExpressions.h"));
        Assert.Contains("CS2X_NORETURN cs2x_int64 m_CS2X_ThrowExpression_Of_Int64(System_Exception* exception)", CLines(COutputMode.MultipleFiles, "CS2X_ThrowExpression.c"));
    }

    [Fact]
    public void The_JavaScript_emitter_writes_a_statement_and_a_call()
    {
        string script = JSTestEnvironment.Script(JSTestEnvironment.Transpile(App, BuildOptions.Default));
        Assert.Equal(
            "function Throws_PositiveWide(value, value$hi) {\n" +
            "    var $t1;\n" +
            "    if (!(0 < value$hi || (0 === value$hi && 0 < (value >>> 0)))) {\n" +
            "        throw Missing__ctor(new Missing(), \"not positive \" + (($t1 = System_Int64_ToString(value, value$hi)) === null ? \"\" : $t1), 7);\n" +
            "    }\n" +
            "    return (cs2x_hi = value$hi, value);\n" +
            "}\n",
            JSTestEnvironment.Function(script, "Throws_PositiveWide"));
        Assert.Equal(
            "function m_CS2X_ThrowExpression_Of_Int64(exception) {\n" +
            "    throw exception;\n" +
            "}\n",
            JSTestEnvironment.Function(script, "m_CS2X_ThrowExpression_Of_Int64"));
        Assert.Contains("m_CS2X_ThrowExpression_Of_Int64(Missing__ctor(new Missing(), \"wide\", 90))", script);
    }

    [Fact]
    public void The_Java_emitter_writes_a_statement_and_a_call()
    {
        var compiled = JavaTestEnvironment.Transpile(App, BuildOptions.Default);
        string source = JavaTestEnvironment.Source(compiled, "program/Throws.java");
        Assert.Contains(
            "    public static long PositiveWide(long value) {\n" +
            "        if (!(value > 0L)) {\n" +
            "            throw program.Missing.$ctor(new program.Missing(), \"not positive \" + cs2x.runtime.Strings.text(system.Int64.ToString(value)), 7);\n" +
            "        }\n" +
            "        return value;\n" +
            "    }\n",
            source);
        Assert.Contains("wideSum = 1L + ((wide > 0L) ? wide : cs2x_.ThrowExpression.Of_Int64(program.Missing.$ctor(new program.Missing(), \"wide\", 90)));", source);
        Assert.Contains(
            "    public static long Of_Int64(system.Exception exception) {\n" +
            "        throw exception;\n" +
            "    }\n",
            JavaTestEnvironment.Source(compiled, "cs2x_/ThrowExpression.java"));
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void The_Python_emitter_writes_a_statement_and_a_call(string platform)
    {
        string text = PythonTestEnvironment.Program(PythonTestEnvironment.Transpile(App, BuildOptions.Default, platform));
        Assert.Contains(
            "def Throws_PositiveWide(value):\n" +
            "    if not value > 0:\n" +
            "        raise Missing__ctor(Missing(), u\"not positive \" + (System_Int64_ToString(value) or u\"\"), 7)\n" +
            "    return value\n",
            text);
        Assert.Contains(
            "def CS2X_ThrowExpression_Of_Int64(exception):\n" +
            "    raise exception\n",
            text);
        Assert.Contains("wideSum = 1 + (wide if wide > 0 else CS2X_ThrowExpression_Of_Int64(Missing__ctor(Missing(), u\"wide\", 90)))\n", text);
    }
}

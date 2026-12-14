using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Emitter.C;
using CS2X.IntermediateSyntax;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of <see cref="IRChoice"/> and <see cref="IRWhileForm"/>: "&amp;&amp;", "||" and "?:" as
/// a test and what it chooses, and a loop as a loop that tests before each round. Both name the
/// parts of a form that stays in the method body, for the emitters whose language cannot write
/// it in one piece (Python and BrightScript); C, JavaScript and Java write the form itself.
///
/// These tests read the parts from Tests/Lowering/Choices.cs and run nothing. What the emitters
/// write from them runs on every target as the test application Tests/Apps/Choices, with the
/// output of .NET (the application tests).
/// </summary>
public sealed class ChoiceTests
{
    private static readonly string Source = Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Lowering", "Choices.cs");
    private static readonly Lazy<IRProgram> Loaded = new(Load);

    private static IRProgram Load()
    {
        ProjectInfo coreLib = ProjectLoader.Load(TestEnvironment.CoreLibProject);
        ProjectInfo project = ProjectLoader.FromSources("Choices", Path.GetDirectoryName(Source)!, new[] { Source }, new[] { coreLib });
        FrontEndResult result = FrontEnd.Load(project, CCompiler.Analyzers?.Invoke());
        Assert.True(result.Success, "Loading failed:\n" + string.Join("\n", result.Diagnostics));
        Assert.Empty(result.Errors);
        return result.Program!;
    }

    private static IRMethod Method(string name)
    {
        return Assert.Single(Loaded.Value.AllMethods, method => method.Name == name && method.DeclaringType.Name == "Program");
    }

    /// <summary>What a method that is one "return" returns.</summary>
    private static IRExpression Returned(string name)
    {
        return Assert.IsType<IRReturn>(Assert.Single(Method(name).Body!.Statements)).Value!;
    }

    private static T Loop<T>(string name) where T : IRStatement
    {
        return Assert.Single(IRWalk.StatementsAndSelf(Method(name).Body).OfType<T>());
    }

    private static string Parameter(IRExpression expression)
    {
        return Assert.IsType<IRParameterReference>(expression).Parameter.Name;
    }

    // ---- "&&", "||" and "?:" ------------------------------------------------------------------------

    [Fact]
    public void And_is_its_left_operand_and_the_right_one_only_when_that_is_true()
    {
        IRExpression expression = Returned("And");
        IRChoice choice = IRChoice.Of(expression)!;

        Assert.Same(expression, choice.Expression);
        Assert.Equal("a", Parameter(choice.Test));
        Assert.True(choice.TestIsValue);
        Assert.True(choice.ChosenWhen);
        Assert.Equal("b", Parameter(choice.Chosen));
        Assert.Null(choice.Otherwise);
    }

    [Fact]
    public void Or_is_its_left_operand_and_the_right_one_only_when_that_is_false()
    {
        IRChoice choice = IRChoice.Of(Returned("Or"))!;

        Assert.Equal("a", Parameter(choice.Test));
        Assert.True(choice.TestIsValue);
        Assert.False(choice.ChosenWhen);
        Assert.Equal("b", Parameter(choice.Chosen));
        Assert.Null(choice.Otherwise);
    }

    [Fact]
    public void A_conditional_is_a_test_that_only_decides_and_one_of_two_values()
    {
        IRChoice choice = IRChoice.Of(Returned("Pick"))!;

        Assert.Equal("c", Parameter(choice.Test));
        Assert.False(choice.TestIsValue);
        Assert.True(choice.ChosenWhen);
        Assert.Equal("a", Parameter(choice.Chosen));
        Assert.Equal("b", Parameter(choice.Otherwise!));
    }

    [Fact]
    public void The_parts_are_the_nodes_of_the_method_body_and_nothing_is_added_to_the_method()
    {
        IRMethod method = Method("Pick");
        var conditional = Assert.IsType<IRConditional>(Returned("Pick"));
        int locals = method.Locals.Count;
        IRChoice choice = IRChoice.Of(conditional)!;

        Assert.Same(conditional.Condition, choice.Test);
        Assert.Same(conditional.WhenTrue, choice.Chosen);
        Assert.Same(conditional.WhenFalse, choice.Otherwise);
        Assert.Equal(locals, method.Locals.Count);
        Assert.Same(conditional, Returned("Pick"));
    }

    [Fact]
    public void Another_expression_is_no_choice()
    {
        Assert.Null(IRChoice.Of(Returned("None")));
    }

    // ---- Loops --------------------------------------------------------------------------------------

    [Fact]
    public void A_while_is_its_test_before_each_round_and_its_body()
    {
        var loop = Loop<IRWhile>("While");
        IRWhileForm form = IRWhileForm.Of(loop)!;

        Assert.Same(loop, form.Loop);
        Assert.True(form.Runs);
        Assert.Empty(form.Before);
        Assert.Same(loop.Condition, form.Test);
        Assert.Same(loop.Body, form.Body);
        Assert.Empty(form.Step);
        Assert.Null(form.Again);
        Assert.False(form.LeavesAtEnd);
    }

    [Fact]
    public void A_for_is_its_initializers_once_its_test_before_each_round_and_its_step_at_the_end()
    {
        var loop = Loop<IRFor>("For");
        IRWhileForm form = IRWhileForm.Of(loop)!;

        Assert.True(form.Runs);
        Assert.Equal(loop.Initializers, form.Before);
        Assert.NotEmpty(form.Before);
        Assert.Same(loop.Condition, form.Test);
        Assert.Same(loop.Body, form.Body);
        Assert.Equal(2, form.Step.Count);
        Assert.Equal(loop.Increments, form.Step);
        Assert.Null(form.Again);
        Assert.False(form.LeavesAtEnd);
    }

    [Fact]
    public void A_do_is_its_body_and_its_test_at_the_end_of_each_round()
    {
        var loop = Loop<IRDoWhile>("Do");
        IRWhileForm form = IRWhileForm.Of(loop)!;

        Assert.True(form.Runs);
        Assert.Empty(form.Before);
        Assert.Null(form.Test);
        Assert.Same(loop.Body, form.Body);
        Assert.Empty(form.Step);
        Assert.Same(loop.Condition, form.Again);
        Assert.False(form.LeavesAtEnd);
    }

    [Fact]
    public void A_do_whose_test_is_false_leaves_at_the_end_of_its_one_round()
    {
        IRWhileForm form = IRWhileForm.Of(Loop<IRDoWhile>("DoOnce"))!;

        Assert.True(form.Runs);
        Assert.Null(form.Test);
        Assert.Null(form.Again);
        Assert.True(form.LeavesAtEnd);
    }

    [Theory]
    [InlineData("WhileEver")]
    [InlineData("ForEver")]
    [InlineData("DoEver")]
    public void A_loop_without_a_test_or_with_the_test_true_has_no_test(string name)
    {
        IRStatement loop = Assert.Single(IRWalk.StatementsAndSelf(Method(name).Body), statement => statement is IRWhile or IRFor or IRDoWhile);
        IRWhileForm form = IRWhileForm.Of(loop)!;

        Assert.True(form.Runs);
        Assert.Null(form.Test);
        Assert.Null(form.Again);
        Assert.False(form.LeavesAtEnd);
        Assert.Empty(form.Step);
    }

    [Fact]
    public void A_loop_whose_test_before_the_first_round_is_false_does_not_run()
    {
        var body = new IRBlock();
        IRWhileForm never = IRWhileForm.Of(new IRWhile(new IRLiteral(Loop<IRWhile>("While").Condition.Type, false), body))!;

        Assert.False(never.Runs);
        Assert.Same(body, never.Body);
    }

    [Fact]
    public void Another_statement_is_no_loop()
    {
        Assert.Null(IRWhileForm.Of(Method("None").Body!.Statements[0]));
    }

    // ---- What the emitters write --------------------------------------------------------------------

    private const string App = "Apps/Choices";

    private static string[] Lines(string text, string start, string end)
    {
        int from = text.IndexOf(start, StringComparison.Ordinal);
        Assert.True(from >= 0, "Not found: " + start);
        int to = text.IndexOf(end, from, StringComparison.Ordinal);
        Assert.True(to >= 0, "Not found after " + start + ": " + end);
        return text.Substring(from, to - from).Split('\n').Select(line => line.Trim()).Where(line => line.Length > 0).ToArray();
    }

    [Fact]
    public void The_C_emitter_writes_the_forms_themselves()
    {
        CCompileResult compiled = TestEnvironment.Transpile(App, COutputMode.SingleFile, BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        string code = TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(compiled.Emit!.SourceFiles, source => Path.GetFileName(source) == "Choices.c")));

        Assert.Contains(" && ", code);
        Assert.Contains(" || ", code);
        Assert.Contains(" ? ", code);
        Assert.Contains("for (", code);
        Assert.Contains("while (0);", code);
    }

    [Fact]
    public void BrightScript_writes_the_statements_of_a_choice_and_every_loop_as_a_while()
    {
        string text = BrightScriptTestEnvironment.Program(BrightScriptTestEnvironment.Transpile(App, BuildOptions.Default));

        // "Count(false) && (n = Next()) > 0": the right operand stores, which is a statement.
        Assert.Equal(
            new[]
            {
                "t1 = Program_Count(false)",
                "if t1 then",
                "n = Program_Next()",
                "t1 = n > 0",
                "end if",
                "both = t1",
            },
            Lines(text, "t1 = Program_Count(false)", "Program_Show(\"false && store\""));

        // "for (int a = 0, b = 10; a < b; a++, b--)" with a "continue": the step is written in front of it as well.
        Assert.Equal(
            new[]
            {
                "a = 0",
                "b = 10",
                "while a < b",
                "if (a and 1) = 1 then",
                "a++",
                "b--",
                "continue while",
                "end if",
                "sum += a * b",
                "a++",
                "b--",
                "end while",
            },
            Lines(text, "a = 0\n", "cs2x_console_write_line(\"for with two steps: \""));

        // "do { ... } while (k < 10)": the test stands at the end of a round and in front of "continue".
        Assert.Equal(
            new[]
            {
                "while true",
                "k++",
                "if (k mod 3) = 0 then",
                "if not (k < 10) then",
                "exit while",
                "end if",
                "continue while",
                "end if",
                "rounds++",
                "if not (k < 10) then",
                "exit while",
                "end if",
                "end while",
            },
            Lines(text, "while true\n        k++", "cs2x_console_write_line(((\"do with continue: \""));
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void Python_writes_a_choice_as_an_expression_where_it_can_and_as_statements_where_a_part_stores(string platform)
    {
        string text = PythonTestEnvironment.Program(PythonTestEnvironment.Transpile(App, BuildOptions.Default, platform));

        Assert.Equal(
            new[]
            {
                "_t1 = Program_Count(False)",
                "if _t1:",
                "n = Program_Next()",
                "_t1 = n > 0",
                "both = _t1",
            },
            Lines(text, "_t1 = Program_Count(False)", "Program_Show(u\"false && store\""));

        // Nothing in it stores: the expression of Python.
        Assert.Contains("text = u\"more\" if (n > 10) else u\"less\"", text);
    }
}
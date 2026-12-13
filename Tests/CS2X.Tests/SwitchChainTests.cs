using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Emitter.C;
using CS2X.IntermediateSyntax;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of <see cref="IRSwitchChain"/>: a switch in the direct form (the switch, which C and
/// JavaScript write, and Java for the types its switch takes) and in the lowered form (a chain
/// of tests in a block that "break" leaves), which the Python emitter takes for every switch
/// and the Java emitter for a switch over a type Java has no switch for.
///
/// The first part reads both forms from Tests/Lowering/Switches.cs and runs nothing. The second
/// part reads what each emitter writes for Tests/Apps/Switches, which every target runs with
/// the output of .NET (the application tests).
/// </summary>
public sealed class SwitchChainTests
{
    private const string App = "Apps/Switches";
    private static readonly string Source = Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Lowering", "Switches.cs");

    /// <summary>A program of its own for each test: taking the lowered form changes the method bodies.</summary>
    private static IRProgram Load()
    {
        ProjectInfo coreLib = ProjectLoader.Load(TestEnvironment.CoreLibProject);
        ProjectInfo project = ProjectLoader.FromSources("Switches", Path.GetDirectoryName(Source)!, new[] { Source }, new[] { coreLib });
        FrontEndResult result = FrontEnd.Load(project, CCompiler.Analyzers?.Invoke());
        Assert.True(result.Success, "Loading failed:\n" + string.Join("\n", result.Diagnostics));
        Assert.Empty(result.Errors);
        return result.Program!;
    }

    private static IRMethod Method(IRProgram program, string name)
    {
        return Assert.Single(program.AllMethods, method => method.Name == name && method.DeclaringType.Name == "Program");
    }

    private static List<T> All<T>(IRMethod method) where T : IRStatement => IRWalk.StatementsAndSelf(method.Body).OfType<T>().ToList();

    /// <summary>The tests of a chain, each with its branch, and what is left for "default".</summary>
    private static (List<IRIf> Tests, IRStatement? Last) Chain(IRJumpBlock block)
    {
        var tests = new List<IRIf>();
        IRStatement? rest = block.Statements.Count == 0 ? null : Assert.Single(block.Statements);
        while (rest is IRIf test)
        {
            tests.Add(test);
            rest = test.WhenFalse;
        }
        return (tests, rest);
    }

    /// <summary>"value == constant": what is read and the constant.</summary>
    private static (IRExpression Read, object? Constant) Test(IRExpression condition)
    {
        var test = Assert.IsType<IRBinary>(condition);
        Assert.Equal(IRBinaryOperator.Equal, test.Operator);
        Assert.Equal(IRPrimitive.Boolean, test.Type.Primitive);
        return (test.Left, Assert.IsType<IRLiteral>(test.Right).Value);
    }

    // ---- The two forms ------------------------------------------------------------------------------

    [Fact]
    public void A_method_without_a_switch_has_no_place()
    {
        IRProgram program = Load();
        Assert.Empty(Method(program, "None").SwitchChains);
        Assert.Equal(0, IRSwitchChain.UseLowered(Method(program, "None"), chain => true));
    }

    [Fact]
    public void Both_forms_exist_and_the_body_keeps_the_switch_until_an_emitter_takes_the_chain()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "Plain");
        IRSwitchChain chain = Assert.Single(method.SwitchChains);
        IRSwitch switchStatement = Assert.Single(All<IRSwitch>(method));

        Assert.False(chain.IsLowered);
        Assert.Same(switchStatement, chain.Switch);
        Assert.Same(switchStatement, chain.Direct);
        Assert.Same(chain, switchStatement.Chain);
        Assert.Same(switchStatement, method.Body!.Statements[1]);

        // The other form can be read before it is taken: nothing in the body changes for it.
        Assert.Same(chain.Block, chain.Lowered);
        Assert.Null(chain.Loop);
        Assert.Empty(chain.Locals);
        Assert.All(All<IRBreak>(method), leave => Assert.Null(leave.Target));

        // An emitter that names no switch changes nothing.
        Assert.Equal(0, IRSwitchChain.UseLowered(program, each => false));
        Assert.Same(switchStatement, method.Body.Statements[1]);
        Assert.All(All<IRBreak>(method), leave => Assert.Null(leave.Target));

        Assert.Equal(1, IRSwitchChain.UseLowered(method, each => true));
        Assert.True(chain.IsLowered);
        Assert.Same(chain.Lowered, method.Body.Statements[1]);
        Assert.Empty(All<IRSwitch>(method));
        Assert.Same(switchStatement, chain.Direct);

        // Once only.
        Assert.Equal(0, IRSwitchChain.UseLowered(method, each => true));
    }

    [Fact]
    public void The_chain_is_one_test_for_each_section_with_default_last_and_the_sections_are_its_branches()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "Plain");
        IRSwitchChain chain = Assert.Single(method.SwitchChains);
        IRSwitch switchStatement = chain.Switch;
        Assert.Equal(1, IRSwitchChain.UseLowered(method, each => true));

        // block: { if ((value == 1) || (value == 2)) { ... } else if (value == 5) { ... } else { ... } }
        var block = Assert.IsType<IRJumpBlock>(method.Body!.Statements[1]);
        Assert.False(block.IsLoop);
        (List<IRIf> tests, IRStatement? rest) = Chain(block);
        Assert.Equal(2, tests.Count);

        // Several values of a section: "||" of the tests, in the order of the values.
        var either = Assert.IsType<IRBinary>(tests[0].Condition);
        Assert.Equal(IRBinaryOperator.LogicalOr, either.Operator);
        Assert.Equal(1, Test(either.Left).Constant);
        Assert.Equal(2, Test(either.Right).Constant);
        Assert.Equal(5, Test(tests[1].Condition).Constant);

        // A parameter that is passed by value is read by every test, each with a node of its own.
        IRExpression[] reads = { Test(either.Left).Read, Test(either.Right).Read, Test(tests[1].Condition).Read };
        Assert.All(reads, read => Assert.Same(method.Parameters[0], Assert.IsType<IRParameterReference>(read).Parameter));
        Assert.Equal(3, reads.Distinct(ReferenceEqualityComparer.Instance).Count());
        Assert.Null(chain.Selector);
        Assert.DoesNotContain(method.Locals, local => local.Name.StartsWith("selector", StringComparison.Ordinal));

        // A branch is the list of statements of its section, not a copy.
        Assert.Same(switchStatement.Sections[0].Body, Assert.IsType<IRBlock>(tests[0].WhenTrue).Statements);
        Assert.Same(switchStatement.Sections[1].Body, Assert.IsType<IRBlock>(tests[1].WhenTrue).Statements);
        Assert.Same(switchStatement.Sections[2].Body, Assert.IsType<IRBlock>(rest).Statements);

        // Every "break" of the switch names the block around the chain.
        List<IRBreak> breaks = All<IRBreak>(method);
        Assert.Equal(3, breaks.Count);
        Assert.All(breaks, leave => Assert.Same(block, leave.Target));
    }

    [Fact]
    public void Each_test_says_which_values_belong_to_its_section()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "Plain");
        IRSwitchChain chain = Assert.Single(method.SwitchChains);
        IRSwitch switchStatement = chain.Switch;

        // The shown form has them already, and taking the form makes them again with the chain.
        Assert.Equal(2, chain.Tests.Count);
        Assert.Equal(1, IRSwitchChain.UseLowered(method, each => true));
        (List<IRIf> tests, _) = Chain(chain.Block);

        // One for each section that has a value, in the order of the chain, and each on its "if". "default" has none.
        Assert.Equal(2, chain.Tests.Count);
        Assert.Equal(tests, chain.Tests.Select(test => test.If));
        Assert.All(tests, test => Assert.Same(test, test.SwitchTest!.If));
        Assert.Equal(new[] { switchStatement.Sections[0], switchStatement.Sections[1] }, chain.Tests.Select(test => test.Section));

        // "case 1: case 2:" is the values 1 and 2 and "(value == 1) || (value == 2)": the same nodes, said twice.
        IRSwitchTest two = chain.Tests[0];
        var either = Assert.IsType<IRBinary>(tests[0].Condition);
        Assert.Equal(new object?[] { 1, 2 }, two.Values.Select(constant => constant.Value));
        Assert.Same(Test(either.Left).Read, two.Value);
        Assert.Same(((IRBinary)either.Left).Right, two.Values[0]);
        Assert.Same(((IRBinary)either.Right).Right, two.Values[1]);
        Assert.All(two.Values, constant => Assert.Same(switchStatement.Value.Type, constant.Type));

        // A section with one value has one.
        IRSwitchTest one = chain.Tests[1];
        Assert.Equal(5, Assert.Single(one.Values).Value);
        Assert.Same(Test(tests[1].Condition).Read, one.Value);
        Assert.Same(((IRBinary)tests[1].Condition).Right, one.Values[0]);

        // An "if" of the program is the test of no section.
        Assert.Null(Assert.Single(All<IRIf>(Method(program, "None"))).SwitchTest);
        IRMethod inLoop = Method(program, "InLoop");
        IRSwitchChain inner = Assert.Single(inLoop.SwitchChains);
        Assert.Equal(1, IRSwitchChain.UseLowered(inLoop, each => true));
        List<IRIf> all = All<IRIf>(inLoop);
        Assert.Equal(2, all.Count(test => test.SwitchTest == null));
        Assert.Equal(inner.Tests.Count, all.Count(test => test.SwitchTest != null));
        Assert.All(inner.Tests, test => Assert.Contains(test.If, all));
    }

    [Fact]
    public void A_test_reads_the_local_that_holds_the_value_also_in_a_switch_that_runs_again()
    {
        IRProgram program = Load();
        IRMethod held = Method(program, "Held");
        IRSwitchChain chain = Assert.Single(held.SwitchChains);
        Assert.Equal(1, IRSwitchChain.UseLowered(held, each => true));
        Assert.NotEmpty(chain.Tests);
        Assert.All(chain.Tests, test => Assert.Same(chain.Selector, Assert.IsType<IRLocalReference>(test.Value).Local));

        // The tests shown before the jumps were lowered read the parameter; the chain that is taken reads the local.
        IRMethod reentered = Method(program, "Reentered");
        chain = Assert.Single(reentered.SwitchChains);
        Assert.All(chain.Tests, test => Assert.IsType<IRParameterReference>(test.Value));
        Assert.Equal(1, IRJumps.UseLowered(reentered, jumps => true));
        Assert.Equal(1, IRSwitchChain.UseLowered(reentered, each => true));
        (List<IRIf> tests, _) = Chain(chain.Block);
        Assert.Equal(tests, chain.Tests.Select(test => test.If));
        Assert.All(chain.Tests, test => Assert.Same(chain.Selector, Assert.IsType<IRLocalReference>(test.Value).Local));
    }

    [Fact]
    public void Default_is_the_last_else_wherever_it_stood_and_a_local_is_read_by_every_test()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "Local");
        IRSwitchChain chain = Assert.Single(method.SwitchChains);
        Assert.Equal(1, IRSwitchChain.UseLowered(method, each => true));

        (List<IRIf> tests, IRStatement? rest) = Chain(chain.Block);
        Assert.Equal(new object?[] { 2L, 4L }, tests.Select(test => Convert.ToInt64(Test(test.Condition).Constant)).Cast<object?>().ToArray());
        Assert.All(tests, test => Assert.Equal("kind", Assert.IsType<IRLocalReference>(Test(test.Condition).Read).Local.Name));
        Assert.True(chain.Switch.Sections[1].IsDefault);
        Assert.Same(chain.Switch.Sections[1].Body, Assert.IsType<IRBlock>(rest).Statements);
        Assert.Null(chain.Selector);
    }

    [Fact]
    public void A_value_that_is_no_local_and_no_parameter_passed_by_value_is_read_once_into_a_local()
    {
        IRProgram program = Load();
        foreach (string name in new[] { "Held", "ByReference" })
        {
            IRMethod method = Method(program, name);
            IRSwitchChain chain = Assert.Single(method.SwitchChains);
            IRExpression value = chain.Switch.Value;

            // The local belongs to the lowered form: the method does not have it until that form is taken.
            IRLocal selector = Assert.Single(chain.Locals);
            Assert.Same(selector, chain.Selector);
            Assert.Equal("selector0", selector.Name);
            Assert.True(selector.IsTemporary);
            Assert.Same(value.Type, selector.Type);
            Assert.DoesNotContain(selector, method.Locals);

            Assert.Equal(1, IRSwitchChain.UseLowered(method, each => true));
            Assert.Contains(selector, method.Locals);

            // { selector0 = value; block: { if (selector0 == ...) ... } }
            var held = Assert.IsType<IRBlock>(chain.Lowered);
            Assert.False(held.IsWritten);
            Assert.Equal(2, held.Statements.Count);
            var store = Assert.IsType<IRAssignment>(Assert.IsType<IRExpressionStatement>(held.Statements[0]).Expression);
            Assert.Same(selector, Assert.IsType<IRLocalReference>(store.Target).Local);
            Assert.Same(value, store.Value);
            Assert.Same(chain.Block, held.Statements[1]);
            (List<IRIf> tests, _) = Chain(chain.Block);
            Assert.NotEmpty(tests);
            Assert.All(tests, test => Assert.Same(selector, Assert.IsType<IRLocalReference>(Test(test.Condition).Read).Local));
        }
    }

    [Fact]
    public void A_break_or_continue_of_a_loop_keeps_its_loop()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "InLoop");
        IRSwitchChain chain = Assert.Single(method.SwitchChains);
        IRSwitch switchStatement = chain.Switch;
        Assert.Equal(1, IRSwitchChain.UseLowered(method, each => true));

        // The breaks of the switch: the one after the loop of the second section, and the two of "default".
        IRStatement inner = Assert.Single(switchStatement.Sections[1].Body.OfType<IRWhile>());
        List<IRBreak> ofInner = IRWalk.StatementsAndSelf(inner).OfType<IRBreak>().ToList();
        Assert.Single(ofInner);
        List<IRBreak> breaks = All<IRBreak>(method);
        Assert.Equal(5, breaks.Count);
        Assert.Equal(3, breaks.Count(leave => ReferenceEquals(leave.Target, chain.Block)));

        // The break of the loop in the section and the one of the loop around the switch name nothing: they mean their loop.
        Assert.Null(ofInner[0].Target);
        Assert.Null(breaks[^1].Target);
        Assert.Single(All<IRContinue>(method));
    }

    [Fact]
    public void A_switch_in_a_section_of_another_is_taken_on_its_own_and_each_break_names_its_own_block()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "Nested");
        Assert.Equal(2, method.SwitchChains.Count);
        IRSwitchChain outer = method.SwitchChains.Single(chain => chain.Switch.Value.Type.Primitive == IRPrimitive.Int32);
        IRSwitchChain inner = method.SwitchChains.Single(chain => chain.Switch.Value.Type.Primitive == IRPrimitive.Int64);

        // The way the Java emitter chooses: only the switch over a long.
        Assert.Equal(1, IRSwitchChain.UseLowered(method, chain => chain.Switch.Value.Type.Primitive == IRPrimitive.Int64));
        Assert.True(inner.IsLowered);
        Assert.False(outer.IsLowered);
        Assert.Same(outer.Switch, Assert.Single(All<IRSwitch>(method)));
        Assert.Same(inner.Lowered, outer.Switch.Sections[0].Body[0]);

        // The breaks of the switch that is still a switch name nothing.
        List<IRBreak> breaks = All<IRBreak>(method);
        Assert.Equal(4, breaks.Count);
        Assert.Equal(2, breaks.Count(leave => ReferenceEquals(leave.Target, inner.Block)));
        Assert.Equal(2, breaks.Count(leave => leave.Target == null));

        // Then the other one: its breaks name its block, and the ones of the inner chain keep theirs.
        Assert.Equal(1, IRSwitchChain.UseLowered(method, chain => true));
        Assert.Empty(All<IRSwitch>(method));
        Assert.Equal(2, breaks.Count(leave => ReferenceEquals(leave.Target, inner.Block)));
        Assert.Equal(2, breaks.Count(leave => ReferenceEquals(leave.Target, outer.Block)));
    }

    [Fact]
    public void Goto_case_and_goto_default_store_a_value_of_the_section_and_start_a_loop_around_the_chain_again()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "Reentered");
        IRSwitchChain chain = Assert.Single(method.SwitchChains);
        IRSwitch switchStatement = chain.Switch;

        // Until the jumps are lowered the switch does not run again, and the value is read by every test.
        Assert.Null(chain.Loop);
        Assert.Null(chain.Selector);

        Assert.Equal(1, IRJumps.UseLowered(method, jumps => true));
        Assert.True(switchStatement.IsReentered);
        IRLocal selector = Assert.IsType<IRLocal>(chain.Selector);
        Assert.Equal(1, IRSwitchChain.UseLowered(method, each => true));

        // { selector0 = n; loop: { block: { if ... } } }
        var held = Assert.IsType<IRBlock>(method.Body!.Statements[1]);
        var loop = Assert.IsType<IRJumpBlock>(held.Statements[1]);
        Assert.True(loop.IsLoop);
        Assert.Same(loop, chain.Loop);
        Assert.Same(chain.Block, Assert.Single(loop.Statements));
        Assert.False(chain.Block.IsLoop);
        Assert.Contains(selector, method.Locals);

        // Each jump stands in a block behind a store to the local, and starts the loop again.
        List<IRGoto> gotos = All<IRGoto>(method);
        Assert.Equal(2, gotos.Count);
        Assert.All(gotos, jump => Assert.Same(loop, jump.Target));
        var first = Assert.IsType<IRBlock>(switchStatement.Sections[0].Body[^1]);
        var second = Assert.IsType<IRBlock>(switchStatement.Sections[1].Body[^1]);
        Assert.Same(gotos[0], first.Statements[1]);
        Assert.Same(gotos[1], second.Statements[1]);

        // "goto case 2" stores 2. "goto default" stores a value no section has: 0, 1 and 2 are taken.
        var toCase = Assert.IsType<IRAssignment>(Assert.IsType<IRExpressionStatement>(first.Statements[0]).Expression);
        var toDefault = Assert.IsType<IRAssignment>(Assert.IsType<IRExpressionStatement>(second.Statements[0]).Expression);
        Assert.Same(selector, Assert.IsType<IRLocalReference>(toCase.Target).Local);
        Assert.Same(selector, Assert.IsType<IRLocalReference>(toDefault.Target).Local);
        Assert.Equal(2, Assert.IsType<IRLiteral>(toCase.Value).Value);
        Assert.Equal(3, Assert.IsType<IRLiteral>(toDefault.Value).Value);
        Assert.Same(switchStatement.Value.Type, toDefault.Value.Type);

        // The breaks leave the block, not the loop: what follows the block ends the loop.
        Assert.All(All<IRBreak>(method), leave => Assert.Same(chain.Block, leave.Target));
    }

    [Fact]
    public void The_jumps_of_a_method_are_lowered_before_its_switches()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "Reentered");
        Assert.Equal(1, IRSwitchChain.UseLowered(method, each => true));

        // The switch was taken as it stood: its labels and its gotos are in the branches, for a target that has goto.
        Assert.Equal(2, All<IRLabel>(method).Count);
        Assert.All(All<IRGoto>(method), jump => Assert.Null(jump.Target));
        Assert.Null(Assert.Single(method.SwitchChains).Loop);

        // Its jumps cannot name the switch any more.
        Assert.Throws<InvalidOperationException>(() => IRJumps.UseLowered(method, jumps => true));
    }

    [Fact]
    public void Goto_default_in_a_switch_with_a_section_for_every_value_keeps_the_switch_as_its_target()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "Full");
        IRSwitchChain chain = Assert.Single(method.SwitchChains);
        Assert.Equal(1, IRJumps.UseLowered(method, jumps => true));
        Assert.Equal(1, IRSwitchChain.UseLowered(method, each => true));

        // No value of bool reaches "default": the jump is left as it was, and an emitter that took the chain refuses it.
        IRGoto jump = Assert.Single(All<IRGoto>(method));
        Assert.Same(chain.Switch, jump.Target);
        Assert.True(jump.Section!.IsDefault);
        Assert.True(chain.Switch.Chain!.IsLowered);
    }

    [Fact]
    public void A_switch_that_is_the_body_of_a_statement_is_replaced_where_it_stands()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "AsBody");
        Assert.Equal(3, method.SwitchChains.Count);
        Assert.Equal(3, IRSwitchChain.UseLowered(method, each => true));
        Assert.Empty(All<IRSwitch>(method));

        // The body of a statement is a block, and the chain is the statement of that block the switch was.
        var conditional = Assert.Single(method.Body!.Statements.OfType<IRIf>());
        var loop = Assert.Single(method.Body.Statements.OfType<IRWhile>());
        IRStatement[] bodies = { conditional.WhenTrue, conditional.WhenFalse!, loop.Body };
        Assert.Equal(method.SwitchChains.Select(chain => chain.Lowered), bodies.Select(body => Assert.Single(Assert.IsType<IRBlock>(body).Statements)));
    }

    [Fact]
    public void The_helper_of_every_kind_takes_the_switches_as_well()
    {
        IRProgram program = Load();
        int places = program.AllMethods.Sum(method => method.SwitchChains.Count);
        Assert.Equal(12, program.AllMethods.Where(method => method.DeclaringType.Name == "Program").Sum(method => method.SwitchChains.Count));
        Assert.Equal(places, IRLowering.UseLowered(program, lowering => lowering is IRSwitchChain));
        foreach (IRMethod method in program.AllMethods)
        {
            if (method.Body == null) continue;
            Assert.Empty(IRWalk.StatementsAndSelf(method.Body).OfType<IRSwitch>());
        }
    }

    // ---- What each emitter writes -----------------------------------------------------------------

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
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(compiled.Emit!.SourceFiles, source => Path.GetFileName(source) == "Switches.c")));
    });

    /// <summary>The definition of a function of the C program: the last place its name is declared.</summary>
    private static string[] C(string name) => Lines(CSource.Value, "static cs2x_int32 Program_" + name + "(", "\n}\n", last: true);

    private static readonly Lazy<string> JavaSource = new(() => JavaTestEnvironment.Source(JavaTestEnvironment.Transpile(App, BuildOptions.Default), "program/Program.java"));

    private static string[] Java(string name) => Lines(JavaSource.Value, " " + name + "(", "\n    }\n");

    private static readonly Lazy<string> Script = new(() => JSTestEnvironment.Script(JSTestEnvironment.Transpile(App, BuildOptions.Default)));

    private static string[] JS(string name) => Lines(JSTestEnvironment.Function(Script.Value, "Program_" + name), "function ", "\n}\n");

    /// <summary>A function of the Python program: it ends where the comment of the next one begins.</summary>
    private static string[] Python(string text, string name) => Lines(text, "def Program_" + name + "(", "\n#")[..^1];

    [Fact]
    public void C_writes_every_switch_as_a_switch()
    {
        Assert.Equal(
            new[]
            {
                "static cs2x_int32 Program_WideKind(cs2x_int64 value)",
                "{",
                "cs2x_int32 result;",
                "switch (value)",
                "{",
                "case (cs2x_int64)1:",
                "case (cs2x_int64)2:",
                "{",
                "result = 10;",
                "break;",
                "}",
                "case CS2X_INT64(0x00000001ul, 0x2A05F200ul):",
                "{",
                "result = 50;",
                "break;",
                "}",
                "default:",
                "{",
                "result = -1;",
                "break;",
                "}",
                "}",
                "return result;",
                "}"
            },
            C("WideKind"));

        Assert.Equal(
            new[]
            {
                "static cs2x_int32 Program_Truth(cs2x_bool flag)",
                "{",
                "switch (flag)",
                "{",
                "case 1:",
                "{",
                "return 1;",
                "}",
                "default:",
                "{",
                "return 0;",
                "}",
                "}",
                "}"
            },
            C("Truth"));
    }

    [Fact]
    public void JavaScript_writes_every_switch_as_a_switch()
    {
        Assert.Equal(
            new[]
            {
                "function Program_Kind(value) {",
                "var result;",
                "switch (value) {",
                "case 1:",
                "case 2:",
                "result = 10;",
                "break;",
                "case 5:",
                "result = 50;",
                "break;",
                "default:",
                "result = -1;",
                "break;",
                "}",
                "return result;",
                "}"
            },
            JS("Kind"));

        Assert.Equal(
            new[]
            {
                "function Program_Truth(flag) {",
                "switch (flag) {",
                "case true:",
                "return 1;",
                "default:",
                "return 0;",
                "}",
                "}"
            },
            JS("Truth"));

        // A switch over a long is a switch over the place of its value among the cases: the two halves are compared.
        string[] wide = JS("WideKind");
        Assert.StartsWith("switch (((value === 1) && (value$hi === 0)) ? 0 : ", wide[2]);
        Assert.Equal(new[] { "case 0:", "case 1:", "result = 10;", "break;", "case 2:" }, wide[3..8]);
    }

    [Fact]
    public void Java_writes_its_switch_for_the_types_it_has_one_for()
    {
        Assert.Equal(
            new[]
            {
                "Kind(int value) {",
                "int result = 0;",
                "switch (value) {",
                "case 1, 2 -> {",
                "result = 10;",
                "break;",
                "}",
                "case 5 -> {",
                "result = 50;",
                "break;",
                "}",
                "default -> {",
                "result = -1;",
                "break;",
                "}",
                "}",
                "return result;",
                "}"
            },
            Java("Kind"));

        Assert.Equal(
            new[]
            {
                "Letter(char c) {",
                "switch (c) {",
                "case 'a', 'e' -> {",
                "return 1;",
                "}",
                "case 'z' -> {",
                "return 26;",
                "}",
                "default -> {",
                "return 0;",
                "}",
                "}",
                "}"
            },
            Java("Letter"));
    }

    [Fact]
    public void Java_writes_the_chain_for_a_switch_over_long_and_bool()
    {
        // The parameter is read by every test, and "break" leaves the block around the chain.
        Assert.Equal(
            new[]
            {
                "WideKind(long value) {",
                "int result = 0;",
                "$j1: {",
                "if ((value == 1L) || (value == 2L)) {",
                "result = 10;",
                "break $j1;",
                "} else if (value == 5000000000L) {",
                "result = 50;",
                "break $j1;",
                "} else {",
                "result = -1;",
                "break $j1;",
                "}",
                "}",
                "return result;",
                "}"
            },
            Java("WideKind"));

        // "default" is the last "else", wherever it stood.
        Assert.Equal(
            new[]
            {
                "Many(long value) {",
                "if (value == (-1L)) {",
                "return 1;",
                "} else if ((((value == 10L) || (value == 20L)) || (value == 30L)) || (value == 40000000000L)) {",
                "return 4;",
                "} else {",
                "return 0;",
                "}",
                "}"
            },
            Java("Many"));

        Assert.Equal(
            new[]
            {
                "Truth(boolean flag) {",
                "if (flag == true) {",
                "return 1;",
                "} else {",
                "return 0;",
                "}",
                "}"
            },
            Java("Truth"));

        // A switch over a long in a section of a switch over an int: each "break" leaves its own.
        Assert.Equal(
            new[]
            {
                "switch (a) {",
                "case 1 -> {",
                "$j1: {",
                "if (b == 1L) {",
                "result = 11;",
                "break $j1;",
                "} else if (b == 2L) {",
                "result = 12;",
                "break $j1;",
                "} else {",
                "result = 19;",
                "break $j1;",
                "}",
                "}",
                "result += 100;",
                "break;",
                "}"
            },
            Java("Nested")[2..19]);

        // Several values of a section are tests joined with "||", whatever else the chain says about them.
        Assert.Equal(
            new[]
            {
                "UnsignedGroup(long value) {",
                "if (((value == 0L) || (value == (-1L))) || (value == (-9223372036854775808L))) {",
                "return 1;",
                "} else if (value == 7L) {",
                "return 2;",
                "} else {",
                "return 0;",
                "}",
                "}"
            },
            Java("UnsignedGroup"));
        Assert.Equal("if ((flag == true) || (flag == false)) {", Java("Either")[3]);
        Assert.Equal("if (((selector0 == 1L) || (selector0 == 2L)) || (selector0 == 3L)) {", Java("Rounds")[6]);
        Assert.Equal("} else if ((selector0 == 7L) || (selector0 == 8L)) {", Java("Rounds")[10]);

        // A switch Java has is its own switch, with the values of a section in one "case".
        Assert.Equal(new[] { "switch (value) {", "case 1, 2, 3, 4, 6 -> {", "return 10;", "}", "case -1, -2 -> {" }, Java("Group")[1..6]);
    }

    [Fact]
    public void Java_holds_a_value_that_is_no_variable_in_a_local_and_runs_the_chain_again_for_goto_case()
    {
        string[] once = Java("Once");
        Assert.Equal(new[] { "long selector0 = 0;", "long selector1 = 0;", "long selector2 = 0;", "int result = 0;", "selector0 = counter.Next();", "$j1: {", "if (selector0 == 7L) {" }, once[1..8]);
        Assert.Contains("selector1 = counter.Wide;", once);
        Assert.Contains("selector2 = values[at++];", once);

        Assert.Equal(
            new[]
            {
                "Jumps(long value) {",
                "long selector0 = 0;",
                "java.lang.String text = \"\";",
                "selector0 = value;",
                "while (true) {",
                "$j1: {",
                "if (selector0 == 0L) {",
                "text = cs2x.runtime.Strings.text(text) + \"zero \";",
                "selector0 = 2L;",
                "continue;",
                "} else if (selector0 == 1L) {",
                "text = cs2x.runtime.Strings.text(text) + \"one \";",
                "selector0 = 4L;",
                "continue;",
                "} else if (selector0 == 2L) {",
                "text = cs2x.runtime.Strings.text(text) + \"two \";",
                "if (text.length() < 12) {",
                "selector0 = 1L;",
                "continue;",
                "}",
                "break $j1;",
                "} else if (selector0 == 3L) {",
                "text = cs2x.runtime.Strings.text(text) + \"three \";",
                "break $j1;",
                "} else {",
                "text = cs2x.runtime.Strings.text(text) + \"other \";",
                "if (value == 9) {",
                "selector0 = 3L;",
                "continue;",
                "}",
                "break $j1;",
                "}",
                "}",
                "break;",
                "}",
                "return text;",
                "}"
            },
            Java("Jumps"));
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void Python_writes_the_chain_for_every_switch(string platform)
    {
        string text = PythonTestEnvironment.Program(PythonTestEnvironment.Transpile(App, BuildOptions.Default, platform));
        Assert.Equal(
            new[]
            {
                "def Program_Kind(value):",
                "if value in (1, 2):",
                "result = 10",
                "elif value == 5:",
                "result = 50",
                "else:",
                "result = -1",
                "return result"
            },
            Python(text, "Kind"));

        Assert.Equal(
            new[]
            {
                "def Program_Many(value):",
                "if value == (-1):",
                "return 1",
                "elif value in (10, 20, 30, 40000000000):",
                "return 4",
                "else:",
                "return 0"
            },
            Python(text, "Many"));

        Assert.Equal(
            new[]
            {
                "def Program_Nested(a, b):",
                "result = 0",
                "if a == 1:",
                "if b == 1:",
                "result = 11",
                "elif b == 2:",
                "result = 12",
                "else:",
                "result = 19",
                "result += 100",
                "else:",
                "result = 5",
                "if b == 2:",
                "if a == 1:",
                "result += 1000",
                "result += 2000",
                "return result"
            },
            Python(text, "Nested"));
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void Python_tests_a_section_of_two_values_or_more_with_in_and_a_section_of_one_value_with_equals(string platform)
    {
        string text = PythonTestEnvironment.Program(PythonTestEnvironment.Transpile(App, BuildOptions.Default, platform));

        // Five values, two values that are negative, and one value.
        Assert.Equal(
            new[]
            {
                "def Program_Group(value):",
                "if value in (1, 2, 3, 4, 6):",
                "return 10",
                "elif value in (-1, -2):",
                "return 20",
                "elif value == 5:",
                "return 50",
                "else:",
                "return -1"
            },
            Python(text, "Group"));

        // Every type a switch is over: ulong, bool, char, an enumeration over long and one over int.
        Assert.Equal(
            new[]
            {
                "def Program_UnsignedGroup(value):",
                "if value in (0, 18446744073709551615, 9223372036854775808):",
                "return 1",
                "elif value == 7:",
                "return 2",
                "else:",
                "return 0"
            },
            Python(text, "UnsignedGroup"));

        Assert.Equal(
            new[]
            {
                "def Program_Either(flag, other):",
                "result = 0",
                "if flag in (True, False):",
                "result = 1",
                "if other == False:",
                "result += 10",
                "elif other == True:",
                "result += 20",
                "return result"
            },
            Python(text, "Either"));

        Assert.Equal("if c in (97, 101):", Python(text, "Letter")[1]);
        Assert.Equal("elif c == 122:", Python(text, "Letter")[3]);
        Assert.Equal("elif level in (5000000000, 9000000000):", Python(text, "LevelName")[3]);
        Assert.Equal("if color in (0, 1):", Python(text, "Warm")[1]);

        // A switch over strings is one over the number of the string that matched.
        string[] word = Python(text, "Word");
        Assert.StartsWith("selector0 = 0 if (word == u\"one\") else (1 if (word == u\"two\") else (2 if (word == u\"zwei\") else ", word[1]);
        Assert.Equal(new[] { "if selector0 == 0:", "return 1", "elif selector0 in (1, 2):", "return 2", "elif selector0 == 3:" }, word[2..7]);

        // The value held in a local and "goto case" to a section of several values: a value of the section is stored.
        Assert.Equal(
            new[]
            {
                "def Program_Rounds(counter):",
                "text = u\"\"",
                "selector0 = Counter_Next(counter)",
                "while True:",
                "if selector0 in (1, 2, 3):",
                "text = (text or u\"\") + u\"low \"",
                "selector0 = 7",
                "continue",
                "elif selector0 in (7, 8):",
                "text = (text or u\"\") + u\"high \"",
                "if len(text) < 8:",
                "selector0 = 1",
                "continue",
                "else:",
                "text = (text or u\"\") + u\"none \"",
                "selector0 = 7",
                "continue",
                "break",
                "return text"
            },
            Python(text, "Rounds"));

        // No test of a section is written with "or".
        Assert.DoesNotContain(") or (", string.Join("\n", new[] { "Kind", "WideKind", "Many", "Letter", "LevelName", "Word", "Group", "UnsignedGroup", "Either", "Warm", "Rounds" }.SelectMany(name => Python(text, name))));
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void Python_holds_a_value_that_is_no_variable_in_a_local_and_runs_the_chain_again_for_goto_case(string platform)
    {
        string text = PythonTestEnvironment.Program(PythonTestEnvironment.Transpile(App, BuildOptions.Default, platform));
        Assert.Equal(
            new[]
            {
                "def Program_Once(counter, values, at):",
                "result = 0",
                "selector0 = Counter_Next(counter)",
                "if selector0 == 7:",
                "result += 1",
                "elif selector0 == 8:",
                "result += 2",
                "selector1 = counter.Wide",
                "if selector1 == 7:",
                "counter.Wide = 8",
                "result += 10",
                "elif selector1 == 8:",
                "result += 20",
                "old0 = at",
                "at = old0 + 1",
                "selector2 = values[old0]",
                "if selector2 == 3:",
                "result += 100",
                "else:",
                "result += 200",
                "return (result + (at * 1000)) + (counter.Reads * 10000)"
            },
            Python(text, "Once"));

        Assert.Equal(
            new[]
            {
                "def Program_JumpsFlag(flag):",
                "count = 0",
                "selector0 = flag",
                "while True:",
                "if selector0 == True:",
                "count += 1",
                "selector0 = False",
                "continue",
                "else:",
                "count += 10",
                "break",
                "return count"
            },
            Python(text, "JumpsFlag"));
    }
}

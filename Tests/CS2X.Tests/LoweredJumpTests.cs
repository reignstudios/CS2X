using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Emitter.C;
using CS2X.IntermediateSyntax;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of <see cref="IRJumps"/>: the labels of a list of statements and the jumps to them, in
/// the direct form (labels and gotos, which C writes) and in the lowered form (blocks and loops
/// that a jump leaves or repeats, parts, and a switch that runs again), which the JavaScript, the
/// Java and the Python emitter take for every jump. Nothing is run here: Tests/Apps/Goto is the
/// program every target runs, and the tests of each target pin what it writes for it.
/// </summary>
public sealed class LoweredJumpTests
{
    private static readonly string Source = Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Lowering", "Jumps.cs");

    /// <summary>A program of its own for each test: taking the lowered form changes the method bodies.</summary>
    private static IRProgram Load()
    {
        ProjectInfo coreLib = ProjectLoader.Load(TestEnvironment.CoreLibProject);
        ProjectInfo project = ProjectLoader.FromSources("Jumps", Path.GetDirectoryName(Source)!, new[] { Source }, new[] { coreLib });
        FrontEndResult result = FrontEnd.Load(project, CCompiler.Analyzers?.Invoke());
        Assert.True(result.Success, "Loading failed:\n" + string.Join("\n", result.Diagnostics));
        Assert.Empty(result.Errors);
        return result.Program!;
    }

    private static IRMethod Method(IRProgram program, string name)
    {
        return Assert.Single(program.AllMethods, method => method.Name == name && method.DeclaringType.Name == "Program");
    }

    private static List<IRGoto> Gotos(IRMethod method) => IRWalk.StatementsAndSelf(method.Body).OfType<IRGoto>().ToList();

    private static List<IRLabel> Labels(IRMethod method) => IRWalk.StatementsAndSelf(method.Body).OfType<IRLabel>().ToList();

    [Fact]
    public void A_method_without_goto_has_no_place()
    {
        IRProgram program = Load();
        Assert.Empty(Method(program, "None").Jumps);
        Assert.Equal(0, IRJumps.UseLowered(Method(program, "None"), jumps => true));
    }

    [Fact]
    public void Both_forms_exist_and_the_body_keeps_the_direct_one_until_an_emitter_takes_the_other()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "Forward");
        IRJumps jumps = Assert.Single(method.Jumps);

        Assert.False(jumps.IsLowered);
        Assert.Same(method.Body!.Statements, jumps.Statements);
        Assert.Equal(jumps.Direct, method.Body.Statements);
        Assert.Equal(2, Labels(method).Count);
        Assert.All(Gotos(method), jump => Assert.Null(jump.Target));
        Assert.Empty(jumps.Locals);

        // An emitter that names no place changes nothing.
        Assert.Equal(0, IRJumps.UseLowered(program, each => false));
        Assert.Equal(jumps.Direct, method.Body.Statements);
        Assert.Equal(2, Labels(method).Count);

        Assert.Equal(1, IRJumps.UseLowered(method, each => true));
        Assert.True(jumps.IsLowered);
        Assert.Same(method.Body.Statements, jumps.Statements);
        Assert.Equal(jumps.Lowered, method.Body.Statements);

        // Once only.
        Assert.Equal(0, IRJumps.UseLowered(method, each => true));
    }

    [Fact]
    public void Jumps_forward_are_blocks_that_nest_and_each_jump_leaves_its_block()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "Forward");
        IRJumps jumps = Assert.Single(method.Jumps);
        Assert.Equal(1, IRJumps.UseLowered(method, each => true));

        // int result = 0; { { if; result += 1; if; result += 10; } result += 100; } return result;
        Assert.Equal(3, method.Body!.Statements.Count);
        var done = Assert.IsType<IRJumpBlock>(method.Body.Statements[1]);
        var negative = Assert.IsType<IRJumpBlock>(done.Statements[0]);
        Assert.False(done.IsLoop);
        Assert.False(negative.IsLoop);
        Assert.Equal(2, done.Statements.Count);
        Assert.Equal(4, negative.Statements.Count);
        Assert.IsType<IRReturn>(method.Body.Statements[2]);

        // In the order of their first jump: the inner one is first.
        Assert.Equal(new[] { negative, done }, jumps.Blocks);
        Assert.Null(jumps.States);
        Assert.Null(jumps.Switch);

        // No label is left, and each jump says which block it leaves.
        Assert.Empty(Labels(method));
        List<IRGoto> gotos = Gotos(method);
        Assert.Equal(2, gotos.Count);
        Assert.Same(negative, gotos[0].Target);
        Assert.Same(done, gotos[1].Target);
        Assert.Equal(gotos, jumps.Gotos);
    }

    [Fact]
    public void A_jump_backward_is_a_loop_that_the_jump_starts_again()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "Backward");
        IRJumps jumps = Assert.Single(method.Jumps);
        Assert.Equal(1, IRJumps.UseLowered(method, each => true));

        // int sum = 0; int i = 0; loop { sum += i; i++; if (i <= count) goto; } return sum;
        Assert.Equal(4, method.Body!.Statements.Count);
        var again = Assert.IsType<IRJumpBlock>(method.Body.Statements[2]);
        Assert.True(again.IsLoop);
        Assert.Equal(3, again.Statements.Count);
        Assert.Equal(new[] { again }, jumps.Blocks);
        Assert.Empty(Labels(method));
        Assert.Same(again, Assert.Single(Gotos(method)).Target);
    }

    [Fact]
    public void Jumps_that_do_not_nest_make_the_list_parts_and_each_jump_names_its_part()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "Crossing");
        IRJumps jumps = Assert.Single(method.Jumps);
        Assert.Equal(1, IRJumps.UseLowered(method, each => true));

        var states = Assert.IsType<IRJumpStates>(Assert.Single(method.Body!.Statements));
        Assert.Same(states, jumps.States);
        Assert.Empty(jumps.Blocks);

        // Before "again", from "again" to "middle", from "middle" on.
        Assert.Equal(new[] { 2, 1, 4 }, states.Parts.Select(part => part.Statements.Count));
        Assert.Empty(Labels(method));

        List<IRGoto> gotos = Gotos(method);
        Assert.Equal(2, gotos.Count);
        Assert.All(gotos, jump => Assert.Same(states, jump.Target));
        Assert.Equal(2, gotos[0].Part);
        Assert.Equal(1, gotos[1].Part);
    }

    [Fact]
    public void A_label_belongs_to_the_list_it_stands_in_and_the_outer_list_comes_first()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "Nested");
        Assert.Equal(2, method.Jumps.Count);
        IRJumps outer = method.Jumps[0];
        IRJumps inner = method.Jumps[1];
        Assert.Same(method.Body!.Statements, outer.Statements);
        Assert.NotSame(method.Body.Statements, inner.Statements);

        // One place alone: the other keeps its label and its goto.
        Assert.Equal(1, IRJumps.UseLowered(method, each => ReferenceEquals(each, inner)));
        Assert.False(outer.IsLowered);
        IRLabel left = Assert.Single(Labels(method));
        Assert.StartsWith("finish", left.Name);
        List<IRGoto> gotos = Gotos(method);
        Assert.Null(gotos[0].Target);
        Assert.True(Assert.IsType<IRJumpBlock>(gotos[1].Target).IsLoop);

        Assert.Equal(1, IRJumps.UseLowered(method, each => true));
        Assert.Empty(Labels(method));

        // The jump out of the loop of C# leaves a block around that loop.
        var block = Assert.IsType<IRJumpBlock>(method.Body.Statements[1]);
        Assert.False(block.IsLoop);
        Assert.IsType<IRWhile>(Assert.Single(block.Statements));
        Assert.Same(block, gotos[0].Target);
    }

    [Fact]
    public void Goto_case_and_goto_default_name_the_switch_and_the_section_they_enter()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "Cases");
        IRJumps jumps = Assert.Single(method.Jumps);
        IRSwitch switchStatement = IRWalk.StatementsAndSelf(method.Body).OfType<IRSwitch>().Single();
        Assert.Same(switchStatement, jumps.Switch);
        Assert.Null(jumps.Statements);
        Assert.False(switchStatement.IsReentered);

        Assert.Equal(1, IRJumps.UseLowered(method, each => true));
        Assert.True(switchStatement.IsReentered);
        List<IRGoto> gotos = Gotos(method);
        Assert.Equal(2, gotos.Count);
        Assert.All(gotos, jump => Assert.Same(switchStatement, jump.Target));
        Assert.Same(switchStatement.Sections[2], gotos[0].Section);
        Assert.Same(switchStatement.Sections[3], gotos[1].Section);
        Assert.True(gotos[1].Section!.IsDefault);

        // The list around the switch is no place: nothing jumps to its label, which stays.
        Assert.Contains(Labels(method), label => label.Name.StartsWith("unused", StringComparison.Ordinal));
    }

    [Fact]
    public void The_helper_of_every_kind_takes_the_jumps_as_well()
    {
        IRProgram program = Load();
        int places = program.AllMethods.Sum(method => method.Jumps.Count);
        Assert.Equal(6, program.AllMethods.Where(method => method.DeclaringType.Name == "Program").Sum(method => method.Jumps.Count));
        Assert.Equal(places, IRLowering.UseLowered(program, lowering => lowering is IRJumps));
        Assert.All(program.AllMethods.SelectMany(method => method.Jumps), jumps => Assert.True(jumps.IsLowered));

        // Every jump of the program has a target now.
        foreach (IRMethod method in program.AllMethods)
        {
            if (method.Body == null) continue;
            Assert.All(IRWalk.StatementsAndSelf(method.Body).OfType<IRGoto>(), jump => Assert.NotNull(jump.Target));
        }
    }
}

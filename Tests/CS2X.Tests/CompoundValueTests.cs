using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Emitter.C;
using CS2X.IntermediateSyntax;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of compound assignments and of <c>++</c> and <c>--</c> with a built-in operator whose
/// value is used (<c>x = node.Count += v;</c>, <c>x = ++node.Count;</c>, <c>x = node.Count++;</c>),
/// by reading the IntermediateSyntax and the code the emitters write. Nothing is run here:
/// Tests/Apps/CompoundValues is the program every target runs against the output of .NET, and
/// Tests/Threads/ThreadCompoundValues the one that runs with a second thread.
///
/// In C# the value of <c>place += v</c> and of <c>++place</c> is the value that was written, and
/// the value of <c>place++</c> the one the new value was made from: the place is read once.
/// IntermediateSyntax gives such a write to a place another thread can reach (a field, an array
/// element, what a by-reference parameter refers to) whose value is used two forms
/// (<see cref="IRAssignedValue"/>, as it does for a plain assignment): the direct one, which is
/// what the method body holds and is the one node, and the lowered one, which reads the place
/// once and whose value comes from a local. It chooses no form; an emitter chooses, for each
/// write. The tests of the first part read Tests/Lowering/CompoundValue.cs as IntermediateSyntax;
/// those of the last part read what each emitter writes for a method of each application.
/// </summary>
public sealed class CompoundValueTests
{
    private static readonly string Source = Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Lowering", "CompoundValue.cs");

    /// <summary>The program as the loader gives it, with every write in its direct form. Not for a test that chooses a form.</summary>
    private static readonly Lazy<IRProgram> Loaded = new(Load);

    private static IRProgram Load()
    {
        ProjectInfo coreLib = ProjectLoader.Load(TestEnvironment.CoreLibProject);
        ProjectInfo project = ProjectLoader.FromSources("CompoundValue", Path.GetDirectoryName(Source)!, new[] { Source }, new[] { coreLib });
        FrontEndResult result = FrontEnd.Load(project, CCompiler.Analyzers?.Invoke());
        Assert.True(result.Success, "Loading failed:\n" + string.Join("\n", result.Diagnostics));
        Assert.Empty(result.Errors);
        return result.Program!;
    }

    private static IRMethod Method(IRProgram program, string name)
    {
        return Assert.Single(program.AllMethods, method => method.Name == name && method.DeclaringType.Name == "Program");
    }

    /// <summary>The expression of the last statement of the method: what it returns, or what it does.</summary>
    private static IRExpression Body(IRMethod method)
    {
        IRStatement statement = method.Body!.Statements[^1];
        return statement is IRReturn returned ? returned.Value! : Assert.IsType<IRExpressionStatement>(statement).Expression;
    }

    private static List<IRExpression> Nodes(IRMethod method) => IRWalk.AllExpressions(method.Body).ToList();

    // ---- What the loader gives ------------------------------------------------------------------

    [Theory]
    [InlineData("Statement", "node.Count += value")]
    [InlineData("StatementUp", "++node.Count")]
    [InlineData("Local", "local += value")]
    [InlineData("Parameter", "++place")]
    [InlineData("StructLocal", "pair.A += 3")]
    [InlineData("Loop", null)]
    public void A_write_whose_value_nothing_uses_or_whose_place_no_other_thread_reaches_is_not_one_of_these(string name, string? shape)
    {
        // A statement, what a "for" does after each round, a variable of the method and a field
        // of a struct that is one: no emitter is asked about a value that is held. They are
        // writes of the other kind (IRCompoundWrite, CompoundWriteTests), which an emitter of a
        // language without the operator takes apart.
        IRMethod method = Method(Loaded.Value, name);
        Assert.Empty(method.AssignedValues);
        Assert.NotEmpty(method.CompoundWrites);
        Assert.All(Nodes(method), expression => Assert.True(expression.Lowering is null or IRCompoundWrite));
        if (shape != null) Assert.Equal(shape, IRShape.Of(Body(method)));
    }

    [Theory]
    [InlineData("Field", "node.Count += value", "{ node.Count = written0 = (node.Count + value); => written0 }")]
    [InlineData("Constant", "node.Count -= 5", "{ node.Count = written0 = (node.Count - 5); => written0 }")]
    [InlineData("Static", "Node.Total *= value", "{ Node.Total = written0 = (Node.Total * value); => written0 }")]
    [InlineData("Element", "items[index] BitwiseOr= value", "{ items[index] = written0 = (items[index] BitwiseOr value); => written0 }")]
    [InlineData("ByReference", "place ExclusiveOr= value", "{ place = written0 = (place ExclusiveOr value); => written0 }")]
    [InlineData("Narrow", "node.Tiny += 10", "{ node.Tiny = written0 = (Byte)((Int32)node.Tiny + 10); => written0 }")]
    [InlineData("Widened", "node.Wide += (Int64)value", "{ node.Wide = written0 = (node.Wide + (Int64)value); => written0 }")]
    [InlineData("Shift", "node.Tiny ShiftLeft= 3", "{ node.Tiny = written0 = (node.Tiny ShiftLeft 3); => written0 }")]
    [InlineData("Divided", "node.Single Divide= 4", "{ node.Single = written0 = (node.Single Divide 4); => written0 }")]
    [InlineData("Either", "node.Flag BitwiseOr= flag", "{ node.Flag = written0 = (node.Flag BitwiseOr flag); => written0 }")]
    [InlineData("Enum", "node.Mode BitwiseOr= 2", "{ node.Mode = written0 = (node.Mode BitwiseOr 2); => written0 }")]
    [InlineData("StructField", "node.Pair.A += 3", "{ node.Pair.A = written0 = (node.Pair.A + 3); => written0 }")]
    public void A_compound_assignment_reads_the_place_once_and_holds_what_it_writes_in_the_lowered_form(string name, string direct, string lowered)
    {
        IRMethod method = Method(Loaded.Value, name);
        IRAssignedValue value = Assert.Single(method.AssignedValues);
        Assert.Equal(direct, IRShape.Of(Body(method)));
        Assert.Equal(lowered, IRShape.Of(value.Lowered));

        // The place is the one node, which is the direct form and what the body holds.
        IRCompoundAssignment compound = Assert.IsType<IRCompoundAssignment>(Body(method));
        Assert.Same(value.Direct, compound);
        Assert.Same(value, compound.AssignedValue);
        Assert.Equal(IRAssignedValueKind.CompoundAssignment, value.Kind);
        Assert.Null(value.Assignment);
        Assert.Same(compound.Target, value.Target);
        Assert.False(value.IsPostfix);
        Assert.Same(method, value.Method);
        Assert.False(value.IsLowered);
        Assert.Single(Nodes(method), expression => expression.Lowering != null);
        Assert.Empty(method.CompoundWrites);

        CheckWritten(method, value, compound.Target);

        // The right-hand value is the same node in both forms: it is lowered once.
        Assert.Contains(compound.Value, IRWalk.DescendantsAndSelf(value.Lowered));
    }

    [Theory]
    [InlineData("Prefix", "++node.Count", "{ node.Count = written0 = (node.Count + 1); => written0 }")]
    [InlineData("PrefixDown", "--node.Wide", "{ node.Wide = written0 = (node.Wide - 1); => written0 }")]
    [InlineData("PrefixLetter", "++node.Letter", "{ node.Letter = written0 = (Char)((Int32)node.Letter + 1); => written0 }")]
    [InlineData("PrefixEnum", "++node.Mode", "{ node.Mode = written0 = (Mode)((Int32)node.Mode + 1); => written0 }")]
    [InlineData("StructElement", "++pairs[index].B", "{ pairs[index].B = written0 = (pairs[index].B + 1); => written0 }")]
    public void A_prefix_increment_reads_the_place_once_and_holds_what_it_writes_in_the_lowered_form(string name, string direct, string lowered)
    {
        IRMethod method = Method(Loaded.Value, name);
        IRAssignedValue value = Assert.Single(method.AssignedValues);
        Assert.Equal(direct, IRShape.Of(Body(method)));
        Assert.Equal(lowered, IRShape.Of(value.Lowered));

        IRIncrement increment = Assert.IsType<IRIncrement>(Body(method));
        Assert.Same(value.Direct, increment);
        Assert.Equal(IRAssignedValueKind.Increment, value.Kind);
        Assert.Null(value.Assignment);
        Assert.Same(increment.Target, value.Target);
        Assert.False(value.IsPostfix);
        Assert.False(value.IsLowered);

        CheckWritten(method, value, increment.Target);
    }

    /// <summary>"place = written0 = made": one assignment, the place written once and read once inside what is made.</summary>
    private static void CheckWritten(IRMethod method, IRAssignedValue value, IRExpression target)
    {
        IRSequence sequence = Assert.IsType<IRSequence>(value.Lowered);
        IRAssignment write = Assert.IsType<IRAssignment>(Assert.Single(sequence.Effects));
        Assert.Same(target, write.Target);
        IRAssignment hold = Assert.IsType<IRAssignment>(write.Value);
        Assert.Same(value.Held, Assert.IsType<IRLocalReference>(hold.Target).Local);
        Assert.Same(value.Held, Assert.IsType<IRLocalReference>(sequence.Value).Local);

        // The read is a node of its own, and the only other mention of the place. The offer
        // names the two accesses, for an emitter whose target may otherwise make more of them.
        string place = IRShape.Of(target);
        List<IRExpression> mentions = IRWalk.DescendantsAndSelf(hold.Value).Where(expression => IRShape.Of(expression) == place).ToList();
        Assert.NotSame(target, Assert.Single(mentions));
        Assert.Same(mentions[0], value.Read);
        Assert.Same(write, value.Write);

        Assert.Equal(new[] { value.Held! }, value.Locals);
        Assert.Equal("written0", value.Held!.Name);
        Assert.True(value.Held.IsTemporary);
        Assert.Same(value.Direct.Type, value.Held.Type);
        Assert.Same(target.Type, value.Held.Type);
        Assert.DoesNotContain(value.Held, method.Locals);

        // One thread cannot tell the two forms apart.
        Assert.False(value.OrderCanBeObserved);
    }

    [Theory]
    [InlineData("Postfix", "node.Count++", "{ read0 = node.Count; node.Count = (read0 + 1); => read0 }")]
    [InlineData("PostfixElement", "items[index]--", "{ read0 = items[index]; items[index] = (read0 - 1); => read0 }")]
    [InlineData("PostfixNarrow", "node.Tiny++", "{ read0 = node.Tiny; node.Tiny = (Byte)((Int32)read0 + 1); => read0 }")]
    [InlineData("PostfixSingle", "node.Single--", "{ read0 = node.Single; node.Single = (read0 - 1); => read0 }")]
    public void A_postfix_increment_holds_the_value_it_read_and_makes_the_new_one_from_it_in_the_lowered_form(string name, string direct, string lowered)
    {
        IRMethod method = Method(Loaded.Value, name);
        IRAssignedValue value = Assert.Single(method.AssignedValues);
        Assert.Equal(direct, IRShape.Of(Body(method)));
        Assert.Equal(lowered, IRShape.Of(value.Lowered));

        IRIncrement increment = Assert.IsType<IRIncrement>(Body(method));
        Assert.Same(value.Direct, increment);
        Assert.Equal(IRAssignedValueKind.Increment, value.Kind);
        Assert.True(value.IsPostfix);
        Assert.Same(increment.Target, value.Target);

        // The read into the local, then the write of what is made from the local.
        IRSequence sequence = Assert.IsType<IRSequence>(value.Lowered);
        Assert.Equal(2, sequence.Effects.Count);
        IRAssignment read = Assert.IsType<IRAssignment>(sequence.Effects[0]);
        Assert.Same(value.Held, Assert.IsType<IRLocalReference>(read.Target).Local);
        Assert.NotSame(increment.Target, read.Value);
        Assert.Same(read.Value, value.Read);
        IRAssignment write = Assert.IsType<IRAssignment>(sequence.Effects[1]);
        Assert.Same(write, value.Write);
        Assert.Same(increment.Target, write.Target);
        Assert.DoesNotContain(IRWalk.DescendantsAndSelf(write.Value), expression => expression is IRFieldAccess or IRArrayElement);
        Assert.Same(value.Held, Assert.IsType<IRLocalReference>(sequence.Value).Local);

        Assert.Equal(new[] { value.Held! }, value.Locals);
        Assert.Equal("read0", value.Held!.Name);
        Assert.True(value.Held.IsTemporary);
        Assert.Same(increment.Type, value.Held.Type);
        Assert.DoesNotContain(value.Held, method.Locals);
        Assert.False(value.OrderCanBeObserved);
    }

    [Theory]
    [InlineData("Found", "Find().Count += value", "{ part0 = Find(); part0.Count = written0 = (part0.Count + value); => written0 }", "part0,written0")]
    [InlineData("Through", "node.Next.Count += value", "{ part0 = node.Next; part0.Count = written0 = (part0.Count + value); => written0 }", "part0,written0")]
    [InlineData("Ordered", "items[at++] += at", "{ part0 = at++; items[part0] = written0 = (items[part0] + at); => written0 }", "part0,written0")]
    [InlineData("Changed", "node.Count += node = other.Count", "{ part0 = node; part0.Count = written0 = (part0.Count + node = other.Count); => written0 }", "part0,written0")]
    [InlineData("ElementOfField", "node.Items[Next()]++", "{ part0 = node.Items; part1 = Next(); read0 = part0[part1]; part0[part1] = (read0 + 1); => read0 }", "part0,part1,read0")]
    public void What_the_place_is_found_with_is_evaluated_once_ahead_of_the_read_and_the_write(string name, string direct, string lowered, string locals)
    {
        // An object or an index that is not a variable, and a variable the right-hand value
        // writes, are held in locals of the lowered form: it names the place twice.
        IRMethod method = Method(Loaded.Value, name);
        IRAssignedValue value = Assert.Single(method.AssignedValues);
        Assert.Equal(direct, IRShape.Of(Body(method)));
        Assert.Equal(lowered, IRShape.Of(value.Lowered));
        Assert.Same(value.Direct, Body(method));

        Assert.Equal(locals.Split(','), value.Locals.Select(local => local.Name));
        Assert.Same(value.Held, value.Locals[^1]);
        Assert.All(value.Locals, local => Assert.True(local.IsTemporary));
        Assert.All(value.Locals, local => Assert.DoesNotContain(local, method.Locals));
        Assert.False(value.OrderCanBeObserved);
    }

    [Fact]
    public void An_operator_a_type_declares_is_an_assignment_of_what_it_gives()
    {
        IRMethod method = Method(Loaded.Value, "Operator");
        IRAssignedValue value = Assert.Single(method.AssignedValues);
        Assert.Equal(IRAssignedValueKind.Assignment, value.Kind);
        Assert.Equal("node.Money = op_Addition(node.Money, money)", IRShape.Of(Body(method)));
        Assert.Equal("{ node.Money = written0 = op_Addition(node.Money, money); => written0 }", IRShape.Of(value.Lowered));
        Assert.Same(value.Direct, value.Assignment);
        Assert.Same(value.Assignment!.Target, value.Target);
    }

    // ---- UseLowered -----------------------------------------------------------------------------

    [Theory]
    [InlineData("Field", "{ node.Count = written0 = (node.Count + value); => written0 }", 1)]
    [InlineData("Prefix", "{ node.Count = written0 = (node.Count + 1); => written0 }", 1)]
    [InlineData("Postfix", "{ read0 = node.Count; node.Count = (read0 + 1); => read0 }", 1)]
    [InlineData("Ordered", "{ part0 = at++; items[part0] = written0 = (items[part0] + at); => written0 }", 2)]
    [InlineData("ElementOfField", "{ part0 = node.Items; part1 = Next(); read0 = part0[part1]; part0[part1] = (read0 + 1); => read0 }", 3)]
    public void UseLowered_puts_the_lowered_form_in_the_body(string name, string shape, int locals)
    {
        IRProgram program = Load();
        IRMethod method = Method(program, name);
        IRAssignedValue value = Assert.Single(method.AssignedValues);
        int before = method.Locals.Count;

        Assert.Equal(1, IRAssignedValue.UseLowered(method, _ => true));
        Assert.True(value.IsLowered);
        Assert.Equal(shape, IRShape.Of(Body(method)));
        Assert.Same(value.Lowered, Body(method));
        Assert.DoesNotContain(value.Direct, Nodes(method));
        Assert.DoesNotContain(Nodes(method), expression => expression is IRCompoundAssignment || expression is IRIncrement { Target: not (IRLocalReference or IRParameterReference) });
        Assert.Equal(before + locals, method.Locals.Count);
        Assert.All(value.Locals, local => Assert.Contains(local, method.Locals));

        // A second call finds nothing to do.
        Assert.Equal(0, IRAssignedValue.UseLowered(method, _ => true));
        Assert.Equal(shape, IRShape.Of(Body(method)));
        Assert.Equal(before + locals, method.Locals.Count);
    }

    [Fact]
    public void A_write_that_is_not_named_stays_as_it_is_with_no_local_added()
    {
        IRProgram program = Load();
        var before = program.AllMethods.Where(method => method.AssignedValues.Count > 0).ToDictionary(method => method, method => (IRShape.Of(Body(method)), method.Locals.Count));
        Assert.Equal(29, before.Count);

        var asked = new List<IRAssignedValue>();
        Assert.Equal(0, IRAssignedValue.UseLowered(program, value => { asked.Add(value); return false; }));
        // Every one was asked about, once.
        var all = program.AllMethods.SelectMany(method => method.AssignedValues).ToList();
        Assert.Equal(30, all.Count);
        Assert.Equal(all.Count, asked.Count);
        Assert.All(all, value => Assert.Single(asked, one => ReferenceEquals(one, value)));
        foreach ((IRMethod method, (string shape, int locals)) in before)
        {
            Assert.Equal(shape, IRShape.Of(Body(method)));
            Assert.Equal(locals, method.Locals.Count);
            Assert.All(method.AssignedValues, value => Assert.False(value.IsLowered));
        }

        // The other kinds of helper do not name it either.
        Assert.Equal(0, IRAccessorWrite.UseLowered(program, _ => true));
        Assert.Equal(0, IRWrittenOrder.UseLowered(program, _ => true));
        Assert.Equal(0, IRDeconstruction.UseLowered(program, _ => true));
        Assert.Equal(0, IRNullTest.UseLowered(program, _ => true));
        Assert.All(asked, value => Assert.False(value.IsLowered));
    }

    [Theory]
    [InlineData(false, "a.Count += b.Count += 2")]
    [InlineData(true, "a.Count += { b.Count = written0 = (b.Count + 2); => written0 }")]
    public void A_compound_assignment_that_is_a_statement_is_not_one_of_these_and_the_one_it_adds_is(bool inner, string shape)
    {
        // "a.Count += b.Count += 2;": the first is a statement, the one after it is a value.
        IRProgram program = Load();
        IRMethod method = Method(program, "Both");
        IRAssignedValue value = Assert.Single(method.AssignedValues);
        Assert.Null(Body(method).AssignedValue);
        Assert.Same(Assert.Single(method.CompoundWrites), Body(method).Lowering);
        Assert.Same(value.Direct, Assert.IsType<IRCompoundAssignment>(Body(method)).Value);

        Assert.Equal(inner ? 1 : 0, IRAssignedValue.UseLowered(method, _ => inner));
        Assert.Equal(shape, IRShape.Of(Body(method)));
    }

    [Theory]
    [InlineData(false, false, "a.Count = b.Count++")]
    [InlineData(true, false, "a.Count = { read0 = b.Count; b.Count = (read0 + 1); => read0 }")]
    [InlineData(false, true, "{ a.Count = written0 = b.Count++; => written0 }")]
    [InlineData(true, true, "{ a.Count = written0 = { read0 = b.Count; b.Count = (read0 + 1); => read0 }; => written0 }")]
    public void An_assignment_and_the_increment_it_stores_are_chosen_apart(bool inner, bool outer, string shape)
    {
        // "return a.Count = b.Count++;": two writes whose values are used, one inside the other.
        IRProgram program = Load();
        IRMethod method = Method(program, "Mixed");
        Assert.Equal(2, method.AssignedValues.Count);
        IRAssignedValue increment = Assert.Single(method.AssignedValues, value => value.Kind == IRAssignedValueKind.Increment);
        IRAssignedValue assignment = Assert.Single(method.AssignedValues, value => value.Kind == IRAssignedValueKind.Assignment);
        Assert.Same(increment.Direct, assignment.Assignment!.Value);

        int count = IRAssignedValue.UseLowered(method, value => ReferenceEquals(value, increment) ? inner : outer);
        Assert.Equal((inner ? 1 : 0) + (outer ? 1 : 0), count);
        Assert.Equal(shape, IRShape.Of(Body(method)));
        Assert.Equal(inner, method.Locals.Contains(increment.Held!));
        Assert.Equal(outer, method.Locals.Contains(assignment.Held!));
        foreach (IRLocalReference reference in Nodes(method).OfType<IRLocalReference>()) Assert.Contains(reference.Local, method.Locals);
    }

    [Fact]
    public void With_every_lowered_form_taken_no_place_another_thread_reaches_is_written_for_a_value_in_one_node()
    {
        IRProgram program = Load();
        var values = program.AllMethods.SelectMany(method => method.AssignedValues).ToList();
        Assert.Equal(30, values.Count);
        Assert.Equal(values.Count, IRLowering.UseLowered(program, lowering => lowering is IRAssignedValue));

        foreach (IRMethod method in program.AllMethods.Where(method => method.AssignedValues.Count > 0))
        {
            List<IRExpression> nodes = Nodes(method);
            Assert.DoesNotContain(nodes, expression => expression.Lowering is IRAssignedValue);
            foreach (IRAssignedValue value in method.AssignedValues)
            {
                Assert.True(value.IsLowered);
                Assert.Contains(value.Lowered, nodes);
                Assert.All(value.Locals, local => Assert.Contains(local, method.Locals));
            }
        }
        Assert.Equal(0, IRAssignedValue.UseLowered(program, _ => true));
    }

    // ---- The four emitters -----------------------------------------------------------------------
    //
    // Holder.Add, "return Number += value;", Holder.Up, "return ++Count;", and Holder.Later,
    // "return Count++;", are in Tests/Apps/CompoundValues, which has one thread, and in
    // Tests/Threads/ThreadCompoundValues, a program that can start a thread. With one thread every
    // emitter but Python's keeps the direct form, which is the code it wrote before there were two forms. With
    // threads the C emitter takes the lowered form. Java gives the value it stored or read without
    // reading the field again, so it keeps the direct form. Python has no compound assignment
    // that is a value and no "++": its emitter takes the lowered form always, which is the three
    // statements it wrote itself before. A JavaScript program has one thread, always.

    private const string App = "Apps/CompoundValues";
    private const string ThreadApp = "Threads/ThreadCompoundValues";

    private static string[] CBody(string app, string file, string function, ThreadSetup? threads = null)
    {
        CCompileResult compiled = TestEnvironment.Transpile(app, COutputMode.SingleFile, BuildOptions.Default, threads: threads);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        string[] lines = TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(compiled.Emit!.SourceFiles, source => Path.GetFileName(source) == file))).Split('\n');
        int start = Array.FindIndex(lines, line => !line.StartsWith(' ') && !line.EndsWith(';') && line.Contains(" " + function + "(", StringComparison.Ordinal));
        Assert.True(start >= 0 && lines[start + 1] == "{", $"The definition of {function} was not found.");
        int end = Array.IndexOf(lines, "}", start);
        return lines[(start + 2)..end].Where(line => line.Length > 0).Select(line => line.Trim()).ToArray();
    }

    [Fact]
    public void The_C_emitter_takes_the_lowered_form_only_in_a_program_that_can_start_a_thread()
    {
        Assert.Equal(new[] { "return self->Number += value;" }, CBody(App, "CompoundValues.c", "Holder_Add"));
        Assert.Equal(new[] { "return ++self->Count;" }, CBody(App, "CompoundValues.c", "Holder_Up"));
        Assert.Equal(new[] { "return self->Count++;" }, CBody(App, "CompoundValues.c", "Holder_Later"));

        // With real threads the one read and the one write are accesses the C compiler has to
        // make once each: an optimizing compiler otherwise adds to the place where it is and
        // reads the sum back from it (Visual C++ 14.44 does).
        Assert.Equal(
            new[]
            {
                "cs2x_int32 written0;",
                "CS2X_WRITE_ONCE(cs2x_int32, self->Number, written0 = CS2X_READ_ONCE(cs2x_int32, self->Number) + value);",
                "return written0;"
            },
            CBody(ThreadApp, "ThreadCompoundValues.c", "Holder_Add", ThreadSetup.Native));
        Assert.Equal(
            new[]
            {
                "cs2x_int32 written0;",
                "CS2X_WRITE_ONCE(cs2x_int32, self->Count, written0 = CS2X_READ_ONCE(cs2x_int32, self->Count) + 1);",
                "return written0;"
            },
            CBody(ThreadApp, "ThreadCompoundValues.c", "Holder_Up", ThreadSetup.Native));
        Assert.Equal(
            new[]
            {
                "cs2x_int32 read0;",
                "read0 = CS2X_READ_ONCE(cs2x_int32, self->Count);",
                "CS2X_WRITE_ONCE(cs2x_int32, self->Count, read0 + 1);",
                "return read0;"
            },
            CBody(ThreadApp, "ThreadCompoundValues.c", "Holder_Later", ThreadSetup.Native));

        // What a by-reference parameter refers to: "return place |= bits;".
        Assert.Equal(
            new[]
            {
                "cs2x_int32 written0;",
                "CS2X_WRITE_ONCE(cs2x_int32, *place, written0 = CS2X_READ_ONCE(cs2x_int32, *place) | bits);",
                "return written0;"
            },
            CBody(ThreadApp, "ThreadCompoundValues.c", "Reader_Or", ThreadSetup.Native));

        // Among the statements of Reader.Run: an element of an array that a field holds, found once.
        string[] run = CBody(ThreadApp, "ThreadCompoundValues.c", "Reader_Run", ThreadSetup.Native);
        int at = Array.IndexOf(run, "part0 = holder->Wides;");
        Assert.True(at >= 0, string.Join("\n", run));
        Assert.StartsWith("CS2X_WRITE_ONCE(cs2x_int64, part0->items[1], written9 = CS2X_READ_ONCE(cs2x_int64, part0->items[1]) + ", run[at + 1]);
        Assert.StartsWith("if (written9 < ", run[at + 2]);

        // A statement keeps its one form there as well: "Rounds++;". And an assignment, which
        // does not read the place, is written as it was: "if ((holder.Number = 5) != 5)" is not
        // in this application, and ThreadAssignedValues has none of the two macros.
        Assert.Contains("self->Rounds++;", run);
        string assigned = string.Join("\n", File.ReadAllLines(Assert.Single(
            TestEnvironment.Transpile("Threads/ThreadAssignedValues", COutputMode.SingleFile, BuildOptions.Default, threads: ThreadSetup.Native).Emit!.SourceFiles,
            source => Path.GetFileName(source) == "ThreadAssignedValues.c")).Where(line => !line.StartsWith("#define", StringComparison.Ordinal) && !line.StartsWith(" *", StringComparison.Ordinal)));
        Assert.DoesNotContain("CS2X_READ_ONCE", assigned);
        Assert.DoesNotContain("CS2X_WRITE_ONCE", assigned);
    }

    [Theory]
    [InlineData("stackful")]
    [InlineData("nested")]
    public void With_emulated_threads_the_lowered_form_keeps_ordinary_accesses(string threads)
    {
        // One thread runs at a time and none runs between the read and the write.
        Assert.Equal(
            new[]
            {
                "cs2x_int32 written0;",
                "self->Number = written0 = self->Number + value;",
                "return written0;"
            },
            CBody(ThreadApp, "ThreadCompoundValues.c", "Holder_Add", ThreadSetup.Parse(threads)));
        Assert.Equal(
            new[]
            {
                "cs2x_int32 read0;",
                "read0 = self->Count;",
                "self->Count = read0 + 1;",
                "return read0;"
            },
            CBody(ThreadApp, "ThreadCompoundValues.c", "Holder_Later", ThreadSetup.Parse(threads)));
        Assert.Equal(
            new[]
            {
                "cs2x_int32 written0;",
                "(*place) = written0 = (*place) | bits;",
                "return written0;"
            },
            CBody(ThreadApp, "ThreadCompoundValues.c", "Reader_Or", ThreadSetup.Parse(threads)));
    }

    [Fact]
    public void The_JavaScript_emitter_keeps_the_direct_form()
    {
        string script = JSTestEnvironment.Script(JSTestEnvironment.Transpile(App, BuildOptions.Default));
        Assert.Equal(
            "function Holder_Add($this, value) {\n" +
            "    return $this.Number = (($this.Number | 0) + (value | 0)) | 0;\n" +
            "}\n",
            JSTestEnvironment.Function(script, "Holder_Add"));
        Assert.Equal(
            "function Holder_Up($this) {\n" +
            "    return $this.Count = (($this.Count | 0) + 1) | 0;\n" +
            "}\n",
            JSTestEnvironment.Function(script, "Holder_Up"));
        Assert.Equal(
            "function Holder_Later($this) {\n" +
            "    var $t1;\n" +
            "    return ($t1 = $this.Count, $this.Count = (($t1 | 0) + 1) | 0, $t1);\n" +
            "}\n",
            JSTestEnvironment.Function(script, "Holder_Later"));
        Assert.DoesNotContain("written0", script);
        Assert.DoesNotContain("read0", script);
    }

    [Theory]
    [InlineData(App)]
    [InlineData(ThreadApp)]
    public void The_Java_emitter_keeps_the_direct_form_with_and_without_threads(string app)
    {
        // The class file keeps the value on the stack and stores a copy: the field is read once.
        string source = JavaTestEnvironment.Source(JavaTestEnvironment.Transpile(app, BuildOptions.Default), "program/Holder.java");
        Assert.Contains(
            "    public int Add(int value) {\n" +
            "        return this.Number += value;\n" +
            "    }\n",
            source);
        Assert.Contains(
            "    public int Up() {\n" +
            "        return ++this.Count;\n" +
            "    }\n",
            source);
        Assert.Contains(
            "    public int Later() {\n" +
            "        return this.Count++;\n" +
            "    }\n",
            source);
        Assert.DoesNotContain("written0", source);
        Assert.DoesNotContain("read0", source);
    }

    [Theory]
    [InlineData(App, "python-3.4")]
    [InlineData(ThreadApp, "python-3.4")]
    [InlineData(App, "python-2.7")]
    [InlineData(ThreadApp, "python-2.7")]
    public void The_Python_emitter_takes_the_lowered_form_with_and_without_threads(string app, string platform)
    {
        // Python has no compound assignment that is a value and no "++": the read, the new value
        // in the local of the lowered form and the write are three statements, and that is all
        // the emitter has for such a write.
        string text = PythonTestEnvironment.Program(PythonTestEnvironment.Transpile(app, BuildOptions.Default, platform));
        Assert.Contains(
            "def Holder_Add(self, value):\n" +
            "    written0 = self.Number + value\n" +
            "    self.Number = written0\n" +
            "    return written0\n",
            text);
        Assert.Contains(
            "def Holder_Up(self):\n" +
            "    written0 = self.Count + 1\n" +
            "    self.Count = written0\n" +
            "    return written0\n",
            text);
        Assert.Contains(
            "def Holder_Later(self):\n" +
            "    read0 = self.Count\n" +
            "    self.Count = read0 + 1\n" +
            "    return read0\n",
            text);
    }
}

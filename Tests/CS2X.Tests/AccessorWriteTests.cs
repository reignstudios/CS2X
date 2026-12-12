using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Emitter.C;
using CS2X.IntermediateSyntax;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of writes through an indexer or a property with accessors that are more than one call (a
/// compound assignment, <c>++</c>, <c>--</c>, an assignment whose value is used), by reading the
/// IntermediateSyntax and the code the emitters write. Nothing is run here:
/// Tests/Apps/AccessorWrites is the program every target runs against the output of .NET.
///
/// C# evaluates the receiver, the index arguments in the order they are written, the current
/// value, the right-hand value, and writes last. IntermediateSyntax gives every such write two
/// forms (<see cref="IRAccessorWrite"/>): the direct one, which is what the method body holds and
/// which reads what can be read twice where it is, and the lowered one, where the receiver and
/// the index arguments are separated into locals in the order of C#. It chooses no form; an
/// emitter chooses, for each write. The tests of the first part read Tests/Lowering/AccessorWrite.cs
/// as IntermediateSyntax; those of the last part read what each emitter writes for two methods of
/// the application, one whose writes keep the direct form and one whose write needs the lowered one.
/// </summary>
public sealed class AccessorWriteTests
{
    private static readonly string Source = Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Lowering", "AccessorWrite.cs");

    /// <summary>The program as the loader gives it, with every write in its direct form. Not for a test that chooses a form.</summary>
    private static readonly Lazy<IRProgram> Loaded = new(Load);

    private static IRProgram Load()
    {
        ProjectInfo coreLib = ProjectLoader.Load(TestEnvironment.CoreLibProject);
        ProjectInfo project = ProjectLoader.FromSources("AccessorWrite", Path.GetDirectoryName(Source)!, new[] { Source }, new[] { coreLib });
        FrontEndResult result = FrontEnd.Load(project, CCompiler.Analyzers?.Invoke());
        Assert.True(result.Success, "Loading failed:\n" + string.Join("\n", result.Diagnostics));
        Assert.Empty(result.Errors);
        return result.Program!;
    }

    private static IRMethod Method(IRProgram program, string name, string type = "Program")
    {
        return Assert.Single(program.AllMethods, method => method.Name == name && method.DeclaringType.Name == type);
    }

    private static IRAccessorWrite Only(IRProgram program, string name) => Assert.Single(Method(program, name).AccessorWrites);

    private static IRExpression Returned(IRMethod method)
    {
        return Assert.Single(method.Body!.Statements.OfType<IRReturn>()).Value!;
    }

    private static IRExpression Statement(IRMethod method)
    {
        return Assert.Single(method.Body!.Statements.OfType<IRExpressionStatement>()).Expression;
    }

    private static IRLocal Held(IRExpression effect, IRExpression value)
    {
        IRAssignment assignment = Assert.IsType<IRAssignment>(effect);
        Assert.Same(value, assignment.Value);
        return Assert.IsType<IRLocalReference>(assignment.Target).Local;
    }

    private static void AssertPasses(IRLocal local, IRExpression argument)
    {
        Assert.Same(local, Assert.IsType<IRLocalReference>(argument).Local);
    }

    private static IRCall Call(IRExpression expression, string name)
    {
        IRCall call = Assert.IsType<IRCall>(expression);
        Assert.Equal(name, call.Method.Name);
        return call;
    }

    // ---- What the loader gives ------------------------------------------------------------------

    [Fact]
    public void A_compound_assignment_has_a_direct_form_in_the_body_and_a_lowered_form_with_its_parts_in_locals()
    {
        // "box[column: Next(), row: Next()] += Next();"
        IRMethod method = Method(Loaded.Value, "Compound");
        IRAccessorWrite write = Assert.Single(method.AccessorWrites);
        IRSequence direct = Assert.IsType<IRSequence>(Statement(method));
        Assert.Same(direct, write.Direct);
        Assert.Same(write, direct.AccessorWrite);
        Assert.Same(write, direct.Lowering);
        Assert.Same(method, write.Method);
        Assert.False(write.IsLowered);

        // What was written.
        Assert.Equal(IRAccessorWriteKind.CompoundAssignment, write.Kind);
        Assert.False(write.IsResultUsed);
        Assert.Equal("get_Item", write.Getter!.Name);
        Assert.Equal("set_Item", write.Setter.Name);
        Assert.IsType<IRParameterReference>(write.Receiver);
        Assert.Equal(new[] { 1, 0 }, write.Arguments.Select(argument => argument.Position));
        Call(write.Value!, "Next");

        // It is the only helper here: the set call inside it is no call in two forms of its own.
        Assert.Empty(method.WrittenOrders);
        Assert.Single(IRWalk.AllExpressions(method.Body), expression => expression.Lowering != null);

        // The direct form: temporaries for the two arguments in parameter order, row first.
        Assert.Equal(2, direct.Effects.Count);
        IRLocal row = Held(direct.Effects[0], write.Arguments[1].Value);
        IRLocal column = Held(direct.Effects[1], write.Arguments[0].Value);
        IRCall set = Call(direct.Value, "set_Item");
        Assert.Same(write.Receiver, set.Instance);
        AssertPasses(row, set.Arguments[0]);
        AssertPasses(column, set.Arguments[1]);
        IRBinary sum = Assert.IsType<IRBinary>(set.Arguments[2]);
        IRCall get = Call(sum.Left, "get_Item");
        AssertPasses(row, get.Arguments[0]);
        AssertPasses(column, get.Arguments[1]);
        Assert.Same(write.Value, sum.Right);

        // The lowered form: the same read and write, with locals given the arguments as they are
        // written, column first. The receiver is a parameter nothing changes, so it stays.
        IRSequence lowered = Assert.IsType<IRSequence>(write.Lowered);
        Assert.Equal(2, lowered.Effects.Count);
        IRLocal first = Held(lowered.Effects[0], write.Arguments[0].Value);
        IRLocal second = Held(lowered.Effects[1], write.Arguments[1].Value);
        IRCall loweredSet = Call(lowered.Value, "set_Item");
        Assert.Same(write.Receiver, loweredSet.Instance);
        AssertPasses(second, loweredSet.Arguments[0]);
        AssertPasses(first, loweredSet.Arguments[1]);
        IRBinary loweredSum = Assert.IsType<IRBinary>(loweredSet.Arguments[2]);
        IRCall loweredGet = Call(loweredSum.Left, "get_Item");
        AssertPasses(second, loweredGet.Arguments[0]);
        AssertPasses(first, loweredGet.Arguments[1]);
        Assert.Same(write.Value, loweredSum.Right);

        // Its locals are compiler-generated ones of its own, and no locals of the method until the form is used.
        Assert.Equal(new[] { first, second }, write.Locals);
        Assert.Equal(new[] { "part0", "part1" }, write.Locals.Select(local => local.Name));
        Assert.All(write.Locals, local => Assert.True(local.IsTemporary));
        Assert.All(write.Locals, local => Assert.DoesNotContain(local, method.Locals));
        Assert.True(write.OrderCanBeObserved);
    }

    [Fact]
    public void An_increment_whose_value_is_used_reads_into_the_same_temporary_in_both_forms()
    {
        // "return box[column: Next(), row: Next()]++;"
        IRMethod method = Method(Loaded.Value, "Postfix");
        IRAccessorWrite write = Assert.Single(method.AccessorWrites);
        Assert.Equal(IRAccessorWriteKind.Increment, write.Kind);
        Assert.True(write.IsResultUsed);
        Assert.Null(write.Value);
        Assert.NotNull(write.Getter);

        IRSequence direct = Assert.IsType<IRSequence>(Returned(method));
        Assert.Same(direct, write.Direct);
        IRSequence lowered = Assert.IsType<IRSequence>(write.Lowered);
        Assert.Equal(4, direct.Effects.Count);
        Assert.Equal(4, lowered.Effects.Count);

        // The value of both is the temporary the read is stored in.
        IRLocal old = Assert.IsType<IRLocalReference>(direct.Value).Local;
        Assert.Same(old, Assert.IsType<IRLocalReference>(lowered.Value).Local);
        Assert.Contains(old, method.Locals);
        foreach (IRSequence form in new[] { direct, lowered })
        {
            IRAssignment read = Assert.IsType<IRAssignment>(form.Effects[2]);
            Assert.Same(old, Assert.IsType<IRLocalReference>(read.Target).Local);
            Call(read.Value, "get_Item");
            IRBinary step = Assert.IsType<IRBinary>(Call(form.Effects[3], "set_Item").Arguments[2]);
            Assert.Same(old, Assert.IsType<IRLocalReference>(step.Left).Local);
        }

        // Stored in parameter order in the one, in written order in the other.
        Held(direct.Effects[0], write.Arguments[1].Value);
        Held(direct.Effects[1], write.Arguments[0].Value);
        Assert.Same(write.Locals[0], Held(lowered.Effects[0], write.Arguments[0].Value));
        Assert.Same(write.Locals[1], Held(lowered.Effects[1], write.Arguments[1].Value));
    }

    [Fact]
    public void An_assignment_whose_value_is_used_computes_the_value_first_in_the_direct_form_and_last_in_the_lowered_one()
    {
        // "return box[Next(), Next()] = Next();"
        IRMethod method = Method(Loaded.Value, "Assignment");
        IRAccessorWrite write = Assert.Single(method.AccessorWrites);
        Assert.Equal(IRAccessorWriteKind.Assignment, write.Kind);
        Assert.True(write.IsResultUsed);
        Assert.Null(write.Getter);
        Assert.Equal(new[] { 0, 1 }, write.Arguments.Select(argument => argument.Position));
        Assert.True(write.OrderCanBeObserved);

        // Direct: the value, then the set call with the arguments where they are.
        IRSequence direct = Assert.IsType<IRSequence>(Returned(method));
        Assert.Same(direct, write.Direct);
        Assert.Equal(2, direct.Effects.Count);
        IRLocal stored = Held(direct.Effects[0], write.Value!);
        IRCall set = Call(direct.Effects[1], "set_Item");
        Assert.Same(write.Arguments[0].Value, set.Arguments[0]);
        Assert.Same(write.Arguments[1].Value, set.Arguments[1]);
        AssertPasses(stored, set.Arguments[2]);
        AssertPasses(stored, direct.Value);

        // Lowered: the two arguments, then the value, then the set call.
        IRSequence lowered = Assert.IsType<IRSequence>(write.Lowered);
        Assert.Equal(4, lowered.Effects.Count);
        IRLocal first = Held(lowered.Effects[0], write.Arguments[0].Value);
        IRLocal second = Held(lowered.Effects[1], write.Arguments[1].Value);
        Assert.Same(stored, Held(lowered.Effects[2], write.Value!));
        IRCall loweredSet = Call(lowered.Effects[3], "set_Item");
        AssertPasses(first, loweredSet.Arguments[0]);
        AssertPasses(second, loweredSet.Arguments[1]);
        AssertPasses(stored, loweredSet.Arguments[2]);
        AssertPasses(stored, lowered.Value);
    }

    [Fact]
    public void An_assignment_that_is_a_statement_a_read_and_a_field_have_one_form()
    {
        IRProgram program = Loaded.Value;

        // The call of the set accessor, and nothing else.
        IRMethod method = Method(program, "Statement");
        Assert.Empty(method.AccessorWrites);
        Assert.Empty(method.WrittenOrders);
        Assert.Null(Call(Statement(method), "set_Item").Lowering);

        // With its index arguments named out of parameter order it is a call in two forms.
        method = Method(program, "StatementNamed");
        Assert.Empty(method.AccessorWrites);
        IRWrittenOrder order = Assert.Single(method.WrittenOrders);
        Assert.Same(order.Direct, Call(Statement(method), "set_Item"));
        Assert.Equal(new[] { 1, 0, 2 }, order.Arguments.Select(argument => argument.Position));

        foreach (string name in new[] { "Read", "Field" })
        {
            method = Method(program, name);
            Assert.Empty(method.AccessorWrites);
            Assert.All(IRWalk.AllExpressions(method.Body), expression => Assert.Null(expression.Lowering));
        }
        Assert.IsType<IRCompoundAssignment>(Statement(Method(program, "Field")));
    }

    [Theory]
    [InlineData("Plain", false, false)]                   // box[at, 1] += 2: nothing changes anything
    [InlineData("IndexThenIncrement", true, true)]        // box[at, at++] += 3: "at" is read after "at++"
    [InlineData("IncrementThenIndex", false, true)]       // box[at++, at] += 3: "at" is read after "at++", as written
    [InlineData("ValueChangesIndex", false, true)]        // box[at, 1] += at++; the index is read once, before the value
    [InlineData("ValueChangesIndexUsed", true, true)]     // x = box[at, 1] += at++: the set call reads the index again
    [InlineData("FieldReceiver", true, true)]             // shared[Next(), 1] += 1: a call may replace the field
    [InlineData("FieldReceiverLocalIndex", false, true)]  // shared[at++, 1] += 1: "at++" cannot
    [InlineData("QuietRead", false, true)]                // x = shared[1, 2]++: a get accessor that changes nothing
    [InlineData("GuardedRead", false, true)]              // the same with one that can throw and that calls a method
    [InlineData("CountingRead", true, true)]              // x = counting[1]++: a get accessor that changes something
    [InlineData("CountingReadStatement", false, true)]    // counting[1]++; the receiver is read once
    [InlineData("CountingLocal", false, false)]           // x = box[1]++: no accessor reaches a parameter
    [InlineData("VirtualRead", true, true)]               // x = counting.Level++: an override is not known to change nothing
    [InlineData("AssignmentUsed", true, true)]            // x = box[Next(), 1] = Next(): the value is computed first
    [InlineData("AssignmentUsedQuiet", false, false)]     // x = box[at, 1] = 5
    [InlineData("AssignmentUsedValueOnly", false, false)] // x = box[at, 1] = Next(): the call cannot change "at"
    [InlineData("PropertyUsed", true, true)]              // x = Make().Total = Next(): the value before the receiver
    [InlineData("PropertyCompound", false, true)]         // Make().Total += Next();
    public void Whether_the_direct_form_can_be_told_from_the_order_of_C_sharp(string name, bool observed, bool holdsSomething)
    {
        IRAccessorWrite write = Only(Loaded.Value, name);
        Assert.Equal(observed, write.OrderCanBeObserved);

        // Where nothing needs a local the lowered form is the direct form itself.
        Assert.Equal(holdsSomething, !ReferenceEquals(write.Lowered, write.Direct));
        Assert.Equal(holdsSomething, write.Locals.Count > 0);
    }

    [Fact]
    public void A_get_accessor_changes_nothing_when_all_it_writes_is_its_own()
    {
        IRProgram program = Loaded.Value;
        Assert.True(IRAnalysis.ChangesNothing(Method(program, "get_Item", "Box")));
        Assert.True(IRAnalysis.ChangesNothing(Method(program, "get_Total", "Box")));
        // "throw new ArgumentException(...)" and a call of a method of the same kind.
        Assert.True(IRAnalysis.ChangesNothing(Method(program, "get_Item", "Guarded")));
        Assert.True(IRAnalysis.ChangesNothing(Method(program, "Two")));

        // A field of the object, a static field, an object that is made, a method that calls itself.
        Assert.False(IRAnalysis.ChangesNothing(Method(program, "set_Item", "Box")));
        Assert.False(IRAnalysis.ChangesNothing(Method(program, "get_Item", "Counting")));
        Assert.False(IRAnalysis.ChangesNothing(Method(program, "Next")));
        Assert.False(IRAnalysis.ChangesNothing(Method(program, "Again", "Counting")));
    }

    [Fact]
    public void A_receiver_that_is_a_struct_is_not_copied_what_its_storage_is_found_with_is_held()
    {
        // "return cells[at][at++]++;": the struct is the element, and "at" finds it before "at++".
        IRMethod method = Method(Loaded.Value, "ElementReceiver");
        IRAccessorWrite write = Assert.Single(method.AccessorWrites);
        Assert.True(write.OrderCanBeObserved);
        IRArrayElement receiver = Assert.IsType<IRArrayElement>(write.Receiver);

        IRSequence lowered = Assert.IsType<IRSequence>(write.Lowered);
        Assert.Equal(2, write.Locals.Count);
        Assert.All(write.Locals, local => Assert.Equal("Int32", local.Type.Name));
        IRLocal index = Held(lowered.Effects[0], receiver.Index);
        IRLocal argument = Held(lowered.Effects[1], Assert.Single(write.Arguments).Value);
        foreach (IRCall call in IRWalk.DescendantsAndSelf(lowered).OfType<IRCall>())
        {
            IRArrayElement element = Assert.IsType<IRArrayElement>(call.Instance);
            Assert.Same(receiver.Array, element.Array);
            AssertPasses(index, element.Index);
            AssertPasses(argument, call.Arguments[0]);
        }

        // A struct in a field of an object in a variable: the same storage, with nothing to hold for it.
        write = Only(Loaded.Value, "FieldOfObjectReceiver");
        lowered = Assert.IsType<IRSequence>(write.Lowered);
        Assert.Single(write.Locals);
        Assert.All(IRWalk.DescendantsAndSelf(lowered).OfType<IRCall>().Where(call => call.Method.Name != "Next"), call => Assert.Same(write.Receiver, call.Instance));
    }

    [Fact]
    public void Every_write_of_the_program_has_both_forms_and_only_the_direct_one_is_in_the_body()
    {
        IRProgram program = Loaded.Value;
        int count = 0;
        foreach (IRMethod method in program.AllMethods)
        {
            if (method.AccessorWrites.Count == 0) continue;
            var body = new HashSet<IRExpression>(IRWalk.AllExpressions(method.Body), ReferenceEqualityComparer.Instance);
            foreach (IRAccessorWrite write in method.AccessorWrites)
            {
                count++;
                Assert.Contains(write.Direct, body);
                Assert.Same(write, write.Direct.AccessorWrite);
                Assert.Null(write.Direct.WrittenOrder);
                Assert.NotNull(write.Lowered);
                Assert.False(write.IsLowered);
                if (!ReferenceEquals(write.Lowered, write.Direct)) Assert.DoesNotContain(write.Lowered, body);
                Assert.All(write.Locals, local => Assert.DoesNotContain(local, method.Locals));
            }
        }

        // One for each write of Tests/Lowering/AccessorWrite.cs that is more than one call.
        Assert.Equal(28, count);
    }

    // ---- The choice ------------------------------------------------------------------------------

    [Fact]
    public void An_emitter_takes_the_lowered_form_for_the_writes_it_names_and_for_no_other()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "TwoWrites");
        Assert.Equal(2, method.AccessorWrites.Count);
        IRAccessorWrite first = method.AccessorWrites[0];
        IRAccessorWrite second = method.AccessorWrites[1];
        int locals = method.Locals.Count;

        // Named by nobody: nothing changes.
        Assert.Equal(0, IRAccessorWrite.UseLowered(method, _ => false));
        IRBinary sum = Assert.IsType<IRBinary>(Returned(method));
        Assert.Same(first.Direct, sum.Left);
        Assert.Same(second.Direct, sum.Right);
        Assert.Equal(locals, method.Locals.Count);

        // The first one only.
        Assert.Equal(1, IRAccessorWrite.UseLowered(method, write => ReferenceEquals(write, first)));
        Assert.Same(sum, Returned(method));
        Assert.Same(first.Lowered, sum.Left);
        Assert.Same(second.Direct, sum.Right);
        Assert.True(first.IsLowered);
        Assert.False(second.IsLowered);
        Assert.Equal(method.Locals.Skip(locals), first.Locals);

        // Then the other one, and after that there is nothing left to choose.
        Assert.Equal(1, IRAccessorWrite.UseLowered(method, _ => true));
        Assert.Same(second.Lowered, sum.Right);
        Assert.Equal(method.Locals.Skip(locals), first.Locals.Concat(second.Locals));
        Assert.Equal(0, IRAccessorWrite.UseLowered(method, _ => true));
        Assert.Equal(new[] { "part0", "part1", "part2", "part3" }, method.Locals.Skip(locals).Select(local => local.Name));
    }

    [Fact]
    public void A_write_inside_a_write_is_chosen_on_its_own()
    {
        // "box[box[Next(), 1] += 1, Next()] += 1;"
        foreach (bool outerOnly in new[] { true, false })
        {
            IRProgram program = Load();
            IRMethod method = Method(program, "Nested");
            Assert.Equal(2, method.AccessorWrites.Count);
            IRAccessorWrite inner = method.AccessorWrites[0];
            IRAccessorWrite outer = method.AccessorWrites[1];
            Assert.Same(inner.Direct, outer.Arguments[0].Value);

            Assert.Equal(outerOnly ? 1 : 2, IRAccessorWrite.UseLowered(method, write => !outerOnly || ReferenceEquals(write, outer)));
            IRSequence lowered = Assert.IsType<IRSequence>(Statement(method));
            Assert.Same(outer.Lowered, lowered);
            IRAssignment held = Assert.IsType<IRAssignment>(lowered.Effects[0]);
            Assert.Same(outerOnly ? inner.Direct : inner.Lowered, held.Value);
            Assert.Equal(!outerOnly, inner.IsLowered);
        }
    }

    [Fact]
    public void A_write_among_named_arguments_and_the_call_are_two_helpers_chosen_apart()
    {
        // "return Two(second: box[at, at++] += 1, first: Next());"
        IRProgram program = Load();
        IRMethod method = Method(program, "InsideCall");
        IRWrittenOrder order = Assert.Single(method.WrittenOrders);
        IRAccessorWrite write = Assert.Single(method.AccessorWrites);
        Assert.Same(write.Direct, order.Arguments[0].Value);

        // Each kind is asked about its own places only.
        Assert.Equal(1, IRWrittenOrder.UseLowered(method, _ => true));
        Assert.True(order.IsLowered);
        Assert.False(write.IsLowered);
        Assert.Contains(write.Direct, IRWalk.AllExpressions(method.Body));

        Assert.Equal(1, IRAccessorWrite.UseLowered(method, _ => true));
        Assert.True(write.IsLowered);
        Assert.DoesNotContain(write.Direct, IRWalk.AllExpressions(method.Body));
        Assert.Contains(write.Lowered, IRWalk.AllExpressions(method.Body));

        // And both kinds at once, as places of whatever kind.
        program = Load();
        method = Method(program, "InsideCall");
        var asked = new List<IRLowering>();
        Assert.Equal(2, IRLowering.UseLowered(method, lowering => { asked.Add(lowering); return true; }));
        Assert.Equal(new IRLowering[] { method.WrittenOrders[0], method.AccessorWrites[0] }, asked);
        Assert.Equal(new[] { "arg0", "part0", "part1" }, method.WrittenOrders[0].Locals.Concat(method.AccessorWrites[0].Locals).Select(local => local.Name));
    }

    [Fact]
    public void With_every_lowered_form_taken_no_direct_form_is_left_in_a_body()
    {
        IRProgram program = Load();
        var writes = program.AllMethods.SelectMany(method => method.AccessorWrites).ToList();
        int different = writes.Count(write => !ReferenceEquals(write.Lowered, write.Direct));
        Assert.Equal(24, different);
        Assert.Equal(different, IRAccessorWrite.UseLowered(program, _ => true));

        foreach (IRMethod method in program.AllMethods)
        {
            var body = new HashSet<IRExpression>(IRWalk.AllExpressions(method.Body), ReferenceEqualityComparer.Instance);
            foreach (IRAccessorWrite write in method.AccessorWrites)
            {
                Assert.Contains(write.Lowered, body);
                if (ReferenceEquals(write.Lowered, write.Direct)) continue;
                Assert.True(write.IsLowered);
                Assert.DoesNotContain(write.Direct, body);
                Assert.All(write.Locals, local => Assert.Contains(local, method.Locals));
            }
        }
        Assert.Equal(0, IRAccessorWrite.UseLowered(program, _ => true));
    }

    // ---- The four emitters -----------------------------------------------------------------------
    //
    // Program.Still of Tests/Apps/AccessorWrites has three writes whose parts do nothing to each
    // other; Program.Moved has one whose value changes the index between the read and the write.
    // Each emitter keeps the direct form for the first three, which is the code it wrote before
    // there were two forms, and takes the lowered form, with its local "part0", for the last.

    private const string App = "Apps/AccessorWrites";

    [Fact]
    public void The_C_emitter_takes_the_lowered_form_only_for_a_write_that_needs_it()
    {
        CCompileResult compiled = TestEnvironment.Transpile(App, COutputMode.SingleFile, BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        string[] lines = TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(compiled.Emit!.SourceFiles, file => Path.GetFileName(file) == "AccessorWrites.c"))).Split('\n');

        string[] Body(string function)
        {
            int start = Array.FindIndex(lines, line => !line.StartsWith(' ') && !line.EndsWith(';') && line.Contains(" " + function + "(", StringComparison.Ordinal));
            Assert.True(start >= 0 && lines[start + 1] == "{", $"The definition of {function} was not found.");
            int end = Array.IndexOf(lines, "}", start);
            return lines[(start + 2)..end].Where(line => line.Length > 0).Select(line => line.Trim()).ToArray();
        }

        Assert.Equal(
            new[]
            {
                "cs2x_int32 temp0;",
                "Quiet_set_Item__Int32_Int32(box, at, Quiet_get_Item__Int32(box, at) + 2);",
                "Quiet_set_Item__Int32_Int32(box, at, Quiet_get_Item__Int32(box, at) + 1);",
                "temp0 = at;",
                "Quiet_set_Item__Int32_Int32(box, at + 1, temp0);",
                "return temp0;"
            },
            Body("Program_Still"));
        Assert.Equal(
            new[]
            {
                "cs2x_int32 temp0;",
                "cs2x_int32 part0;",
                "cs2x_int32 t1;",
                "part0 = at;",
                "t1 = Quiet_get_Item__Int32(box, part0);",
                "temp0 = t1 + (at++);",
                "Quiet_set_Item__Int32_Int32(box, part0, temp0);",
                "return temp0;"
            },
            Body("Program_Moved"));
    }

    [Fact]
    public void The_JavaScript_emitter_takes_the_lowered_form_only_for_a_write_that_needs_it()
    {
        string script = JSTestEnvironment.Script(JSTestEnvironment.Transpile(App, BuildOptions.Default));
        Assert.Equal(
            "function Program_Still(box, at) {\n" +
            "    var temp0;\n" +
            "    Quiet_set_Item__Int32_Int32(box, at, (Quiet_get_Item__Int32(box, at) | 0) + 2 | 0);\n" +
            "    Quiet_set_Item__Int32_Int32(box, at, (Quiet_get_Item__Int32(box, at) | 0) + 1 | 0);\n" +
            "    return (temp0 = at, Quiet_set_Item__Int32_Int32(box, (at | 0) + 1 | 0, temp0), temp0);\n" +
            "}\n",
            JSTestEnvironment.Function(script, "Program_Still"));
        Assert.Equal(
            "function Program_Moved(box, at) {\n" +
            "    var temp0, part0, $t1;\n" +
            "    return (part0 = at, temp0 = (Quiet_get_Item__Int32(box, part0) | 0) + ($t1 = at, at = ($t1 | 0) + 1 | 0, $t1) | 0, Quiet_set_Item__Int32_Int32(box, part0, temp0), temp0);\n" +
            "}\n",
            JSTestEnvironment.Function(script, "Program_Moved"));
    }

    [Fact]
    public void The_Java_emitter_takes_the_lowered_form_only_for_a_write_that_needs_it()
    {
        string source = JavaTestEnvironment.Source(JavaTestEnvironment.Transpile(App, BuildOptions.Default), "program/Program.java");
        Assert.Contains(
            "    public static int Still(program.Quiet box, int at) {\n" +
            "        int temp0 = 0;\n" +
            "        box.set_Item__Int32_Int32(at, box.get_Item__Int32(at) + 2);\n" +
            "        box.set_Item__Int32_Int32(at, box.get_Item__Int32(at) + 1);\n" +
            "        temp0 = at;\n" +
            "        box.set_Item__Int32_Int32(at + 1, temp0);\n" +
            "        return temp0;\n" +
            "    }\n",
            source);
        Assert.Contains(
            "    public static int Moved(program.Quiet box, int at) {\n" +
            "        int temp0 = 0;\n" +
            "        int part0 = 0;\n" +
            "        part0 = at;\n" +
            "        temp0 = box.get_Item__Int32(part0) + (at++);\n" +
            "        box.set_Item__Int32_Int32(part0, temp0);\n" +
            "        return temp0;\n" +
            "    }\n",
            source);
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void The_Python_emitter_takes_the_lowered_form_only_for_a_write_that_needs_it(string platform)
    {
        string text = PythonTestEnvironment.Program(PythonTestEnvironment.Transpile(App, BuildOptions.Default, platform));
        Assert.Contains(
            "def Program_Still(box, at):\n" +
            "    Quiet_set_Item__Int32_Int32(box, at, (Quiet_get_Item__Int32(box, at) + 2 + 0x80000000 & 0xFFFFFFFF) - 0x80000000)\n" +
            "    Quiet_set_Item__Int32_Int32(box, at, (Quiet_get_Item__Int32(box, at) + 1 + 0x80000000 & 0xFFFFFFFF) - 0x80000000)\n" +
            "    temp0 = at\n" +
            "    Quiet_set_Item__Int32_Int32(box, (at + 1 + 0x80000000 & 0xFFFFFFFF) - 0x80000000, temp0)\n" +
            "    return temp0\n",
            text);
        Assert.Contains(
            "def Program_Moved(box, at):\n" +
            "    part0 = at\n" +
            "    _t2 = Quiet_get_Item__Int32(box, part0)\n" +
            "    _t1 = at\n" +
            "    at = _t1 + 1\n" +
            "    if at > 2147483647 or at < -2147483648: at = (at + 0x80000000 & 0xFFFFFFFF) - 0x80000000\n" +
            "    temp0 = _t2 + _t1\n" +
            "    if temp0 > 2147483647 or temp0 < -2147483648: temp0 = (temp0 + 0x80000000 & 0xFFFFFFFF) - 0x80000000\n" +
            "    Quiet_set_Item__Int32_Int32(box, part0, temp0)\n" +
            "    return temp0\n",
            text);
    }
}

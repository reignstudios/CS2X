using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Emitter.C;
using CS2X.IntermediateSyntax;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of calls whose arguments are written in another order than the parameters (named
/// arguments), by reading the IntermediateSyntax and the code the emitters write. Nothing is run
/// here: Tests/Apps/NamedArguments is the program every target runs against the output of .NET.
///
/// C# evaluates the arguments in the order they are written. IntermediateSyntax gives every such
/// call two forms (<see cref="IRWrittenOrder"/>): the direct one, an ordinary call with its
/// arguments in parameter order, which is what the method body holds, and the lowered one, where
/// locals hold what is evaluated ahead of the call. It refuses no call and chooses no form; an
/// emitter chooses, for each call. The tests of the first part read Tests/Lowering/WrittenOrder.cs
/// as IntermediateSyntax; those of the second part read what each emitter writes for two methods
/// of the application, one whose calls need the lowered form and one whose calls do not.
/// </summary>
public sealed class WrittenOrderTests
{
    private static readonly string Source = Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Lowering", "WrittenOrder.cs");

    /// <summary>The program as the loader gives it, with every call in its direct form. Not for a test that chooses a form.</summary>
    private static readonly Lazy<IRProgram> Loaded = new(Load);

    private static IRProgram Load()
    {
        ProjectInfo coreLib = ProjectLoader.Load(TestEnvironment.CoreLibProject);
        ProjectInfo project = ProjectLoader.FromSources("WrittenOrder", Path.GetDirectoryName(Source)!, new[] { Source }, new[] { coreLib });
        FrontEndResult result = FrontEnd.Load(project, CCompiler.Analyzers?.Invoke());

        // No call is refused, whatever its arguments do and however many of them do it.
        Assert.True(result.Success, "Loading failed:\n" + string.Join("\n", result.Diagnostics));
        Assert.Empty(result.Errors);
        return result.Program!;
    }

    private static IRMethod Method(IRProgram program, string name)
    {
        return Assert.Single(program.AllMethods, method => method.Name == name && method.DeclaringType.Name == "Program");
    }

    private static IRExpression Returned(IRMethod method)
    {
        return Assert.Single(method.Body!.Statements.OfType<IRReturn>()).Value!;
    }

    private static IRWrittenOrder Only(IRProgram program, string name) => Assert.Single(Method(program, name).WrittenOrders);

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

    // ---- What the loader gives ------------------------------------------------------------------

    [Fact]
    public void A_call_written_out_of_parameter_order_stays_an_ordinary_call_and_has_a_lowered_form()
    {
        IRMethod method = Method(Loaded.Value, "Swapped");
        IRWrittenOrder order = Assert.Single(method.WrittenOrders);

        // The body holds the direct form: the call, with its arguments in parameter order.
        IRCall direct = Assert.IsType<IRCall>(Returned(method));
        Assert.Same(direct, order.Direct);
        Assert.Same(order, direct.WrittenOrder);
        Assert.Same(method, order.Method);
        Assert.Equal("Two", direct.Method.Name);
        Assert.False(order.IsLowered);

        // What was written: "second" first, "first" second.
        Assert.Equal(new[] { 1, 0 }, order.Arguments.Select(argument => argument.Position));
        Assert.Same(direct.Arguments[1], order.Arguments[0].Value);
        Assert.Same(direct.Arguments[0], order.Arguments[1].Value);

        // The lowered form: a local is given the argument written first, and the call passes it second.
        IRSequence lowered = Assert.IsType<IRSequence>(order.Lowered);
        IRLocal local = Held(Assert.Single(lowered.Effects), direct.Arguments[1]);
        IRCall call = Assert.IsType<IRCall>(lowered.Value);
        Assert.Same(direct.Method, call.Method);
        Assert.Same(direct.Arguments[0], call.Arguments[0]);
        AssertPasses(local, call.Arguments[1]);
        Assert.Null(call.WrittenOrder);

        // Its local is a compiler-generated one of its own, and no local of the method until the form is used.
        Assert.Same(local, Assert.Single(order.Locals));
        Assert.True(local.IsTemporary);
        Assert.Equal("arg0", local.Name);
        Assert.DoesNotContain(local, method.Locals);
    }

    [Fact]
    public void A_call_written_in_parameter_order_has_one_form()
    {
        // Named or not, with or without arguments left out.
        IRMethod method = Method(Loaded.Value, "InOrder");
        Assert.Empty(method.WrittenOrders);
        Assert.All(IRWalk.AllExpressions(method.Body), expression => Assert.Null(expression.WrittenOrder));
        Assert.Equal(4, IRWalk.AllExpressions(method.Body).OfType<IRCall>().Count(call => call.Method.Name is "Two" or "Optional"));
    }

    [Fact]
    public void Every_call_of_the_program_has_both_forms_and_only_the_direct_one_is_in_the_body()
    {
        IRProgram program = Loaded.Value;
        int count = 0;
        foreach (IRMethod method in program.AllMethods)
        {
            if (method.WrittenOrders.Count == 0) continue;
            var body = new HashSet<IRExpression>(IRWalk.AllExpressions(method.Body), ReferenceEqualityComparer.Instance);
            foreach (IRWrittenOrder order in method.WrittenOrders)
            {
                count++;
                Assert.Contains(order.Direct, body);
                Assert.Same(order, order.Direct.WrittenOrder);
                Assert.NotNull(order.Lowered);
                Assert.False(order.IsLowered);
                if (!ReferenceEquals(order.Lowered, order.Direct)) Assert.DoesNotContain(order.Lowered, body);
                Assert.All(order.Locals, local => Assert.DoesNotContain(local, method.Locals));
            }
        }

        // One for each call of Tests/Lowering/WrittenOrder.cs that is written out of parameter order.
        Assert.Equal(34, count);
    }

    [Theory]
    [InlineData("ThreeBackwards", new[] { 2, 1, 0 }, new[] { 2, 1 })] // c, b, a: c and b are held, a stays in the call
    [InlineData("ThreeRotated", new[] { 1, 2, 0 }, new[] { 1, 2 })]   // b, c, a: b and c are held
    [InlineData("ThreeLastTwo", new[] { 0, 2, 1 }, new[] { 0, 2 })]   // a, c, b: a is written before c, so it is held as well
    [InlineData("LeftOut", new[] { 2, 0 }, new[] { 2 })]              // c, a: the argument left out is not written
    public void Any_number_of_arguments_with_side_effects_is_held_in_written_order(string name, int[] written, int[] held)
    {
        IRMethod method = Method(Loaded.Value, name);
        IRWrittenOrder order = Assert.Single(method.WrittenOrders);
        IRCall direct = Assert.IsType<IRCall>(order.Direct);
        Assert.Equal(written, order.Arguments.Select(argument => argument.Position));
        Assert.True(order.ParameterOrderCanBeObserved);

        IRSequence lowered = Assert.IsType<IRSequence>(order.Lowered);
        IRCall call = Assert.IsType<IRCall>(lowered.Value);
        Assert.Equal(held.Length, lowered.Effects.Count);
        Assert.Equal(held.Length, order.Locals.Count);
        for (int i = 0; i < held.Length; i++)
        {
            IRLocal local = Held(lowered.Effects[i], direct.Arguments[held[i]]);
            Assert.Same(order.Locals[i], local);
            AssertPasses(local, call.Arguments[held[i]]);
        }

        // Every other argument is the one of the direct form, where it was.
        for (int i = 0; i < direct.Arguments.Count; i++)
        {
            if (!held.Contains(i)) Assert.Same(direct.Arguments[i], call.Arguments[i]);
        }
    }

    [Theory]
    [InlineData("Constant", false, false)]       // a constant and a call
    [InlineData("Local", false, false)]          // a variable the call does not change
    [InlineData("LocalWritten", true, true)]     // a variable the other argument changes
    [InlineData("Field", true, true)]            // a field, which a call may change
    [InlineData("Sum", false, true)]             // arithmetic on variables of the method
    [InlineData("Quotient", true, true)]         // a division can fail, and then the call was not made
    [InlineData("TwoFields", false, true)]       // two reads that can only fail the same way
    [InlineData("FieldAndElement", true, true)]  // two reads that can fail in different ways
    [InlineData("OutLocal", false, false)]       // a variable passed by reference: nothing is evaluated
    [InlineData("OutElement", true, true)]       // an element passed by reference: its index is
    public void Whether_parameter_order_can_be_told_from_written_order(string name, bool observed, bool holdsSomething)
    {
        IRWrittenOrder order = Only(Loaded.Value, name);
        Assert.Equal(observed, order.ParameterOrderCanBeObserved);

        // Where nothing needs a local the lowered form is the call itself.
        Assert.Equal(holdsSomething, !ReferenceEquals(order.Lowered, order.Direct));
        Assert.Equal(holdsSomething, order.Locals.Count > 0);
    }

    [Fact]
    public void The_receiver_is_held_before_the_arguments_unless_it_is_a_variable_that_stays()
    {
        // "Make().Take(second: Next(), first: Next())": Make() runs first in C#, so it is stored first.
        IRWrittenOrder order = Only(Loaded.Value, "Receiver");
        IRCall direct = Assert.IsType<IRCall>(order.Direct);
        IRSequence lowered = Assert.IsType<IRSequence>(order.Lowered);
        IRCall call = Assert.IsType<IRCall>(lowered.Value);
        Assert.Equal(2, lowered.Effects.Count);
        AssertPasses(Held(lowered.Effects[0], direct.Instance!), call.Instance!);
        AssertPasses(Held(lowered.Effects[1], direct.Arguments[1]), call.Arguments[1]);
        Assert.Equal(direct.IsVirtual, call.IsVirtual);

        // A parameter that no argument changes, a struct in a variable, and "this" stay where they are.
        foreach ((string name, string type) in new[] { ("ReceiverLocal", "Program"), ("ReceiverStruct", "Program"), ("Own", "Box") })
        {
            IRMethod method = Assert.Single(Loaded.Value.AllMethods, candidate => candidate.Name == name && candidate.DeclaringType.Name == type);
            order = Assert.Single(method.WrittenOrders);
            direct = Assert.IsType<IRCall>(order.Direct);
            lowered = Assert.IsType<IRSequence>(order.Lowered);
            Assert.Single(lowered.Effects);
            Assert.Same(direct.Instance, Assert.IsType<IRCall>(lowered.Value).Instance);
        }
    }

    [Fact]
    public void An_argument_passed_by_reference_is_the_same_storage_found_with_what_is_held()
    {
        // "Swap(b: ref items[Next()], a: ref items[Next()])": the index of b is evaluated first.
        IRWrittenOrder order = Only(Loaded.Value, "References");
        IRCall direct = Assert.IsType<IRCall>(order.Direct);
        Assert.All(order.Arguments, argument => Assert.True(argument.IsByReference));
        IRArrayElement written = Assert.IsType<IRArrayElement>(direct.Arguments[1]);
        Assert.Equal(new[] { written.Array, written.Index }, order.Arguments[0].Evaluated);

        IRSequence lowered = Assert.IsType<IRSequence>(order.Lowered);
        IRCall call = Assert.IsType<IRCall>(lowered.Value);
        IRLocal index = Held(Assert.Single(lowered.Effects), written.Index);
        IRArrayElement passed = Assert.IsType<IRArrayElement>(call.Arguments[1]);
        Assert.Same(written.Array, passed.Array);
        AssertPasses(index, passed.Index);
        Assert.Same(direct.Arguments[0], call.Arguments[0]);

        // A variable passed by reference evaluates nothing where it is written.
        Assert.Empty(Only(Loaded.Value, "OutLocal").Arguments[0].Evaluated);
    }

    [Fact]
    public void Every_form_of_call_that_takes_named_arguments_has_both_forms()
    {
        IRProgram program = Loaded.Value;

        // Object creation.
        IRWrittenOrder order = Only(program, "Creation");
        IRNewObject creation = Assert.IsType<IRNewObject>(order.Direct);
        IRNewObject loweredCreation = Assert.IsType<IRNewObject>(Assert.IsType<IRSequence>(order.Lowered).Value);
        Assert.Same(creation.Constructor, loweredCreation.Constructor);
        Assert.Same(creation.Type, loweredCreation.Type);

        // A constructor initializer: ": this(b: ..., a: ...)".
        IRMethod constructor = Assert.Single(program.AllMethods, method => method.Kind == IRMethodKind.Constructor && method.DeclaringType.Name == "Box" && method.Parameters.Count == 1);
        order = Assert.Single(constructor.WrittenOrders);
        IRCall initializer = Assert.IsType<IRCall>(order.Direct);
        Assert.Equal(IRMethodKind.Constructor, initializer.Method.Kind);
        Assert.IsType<IRThis>(initializer.Instance);
        Assert.IsType<IRThis>(Assert.IsType<IRCall>(Assert.IsType<IRSequence>(order.Lowered).Value).Instance);

        // A delegate, a local function, and an extension method, whose first argument is the value before the dot.
        Assert.Equal(IRMethodKind.DelegateInvoke, Assert.IsType<IRCall>(Only(program, "Delegate").Direct).Method.Kind);
        Assert.Contains("Inner", Assert.IsType<IRCall>(Only(program, "LocalFunction").Direct).Method.Name);
        order = Only(program, "Extension");
        Assert.Equal("Scale", Assert.IsType<IRCall>(order.Direct).Method.Name);
        Assert.Equal(new[] { 0, 2, 1 }, order.Arguments.Select(argument => argument.Position));
        Assert.Equal(2, Assert.IsType<IRSequence>(order.Lowered).Effects.Count);

        // An indexer that is read, and one that is written: the value is the last argument of the setter.
        order = Only(program, "IndexerRead");
        Assert.Equal(2, Assert.IsType<IRCall>(order.Direct).Arguments.Count);
        Assert.Equal(new[] { 1, 0 }, order.Arguments.Select(argument => argument.Position));
        order = Only(program, "IndexerWrite");
        IRCall setter = Assert.IsType<IRCall>(order.Direct);
        Assert.Equal(3, setter.Arguments.Count);
        Assert.Equal(new[] { 1, 0, 2 }, order.Arguments.Select(argument => argument.Position));
        IRSequence loweredSetter = Assert.IsType<IRSequence>(order.Lowered);
        Held(Assert.Single(loweredSetter.Effects), setter.Arguments[1]);
        Assert.Same(setter.Arguments[2], Assert.IsType<IRCall>(loweredSetter.Value).Arguments[2]);
    }

    [Theory]
    [InlineData("IndexerCompound")]
    [InlineData("IndexerIncrement")]
    public void An_indexer_that_is_read_and_written_has_its_temporaries_filled_in_either_order(string name)
    {
        // The receiver and the arguments are evaluated once, into temporaries, for the read and
        // the write. That sequence is what has two forms: the same temporaries, the same read and
        // write, and the two arguments stored in parameter order or in written order.
        IRMethod method = Method(Loaded.Value, name);
        IRWrittenOrder order = Assert.Single(method.WrittenOrders);
        IRSequence direct = Assert.IsType<IRSequence>(order.Direct);
        IRSequence lowered = Assert.IsType<IRSequence>(order.Lowered);
        Assert.NotSame(direct, lowered);
        Assert.Empty(order.Locals);
        Assert.True(order.ParameterOrderCanBeObserved);
        Assert.Equal(new[] { 1, 0 }, order.Arguments.Select(argument => argument.Position));

        Assert.Same(direct.Value, lowered.Value);
        Assert.Equal(direct.Effects.Count, lowered.Effects.Count);
        Assert.Same(direct.Effects[0], lowered.Effects[1]);
        Assert.Same(direct.Effects[1], lowered.Effects[0]);
        for (int i = 2; i < direct.Effects.Count; i++) Assert.Same(direct.Effects[i], lowered.Effects[i]);

        // In parameter order "row" is stored first; it is written second.
        Assert.Same(order.Arguments[1].Value, Assert.IsType<IRAssignment>(direct.Effects[0]).Value);
        Assert.Same(order.Arguments[0].Value, Assert.IsType<IRAssignment>(lowered.Effects[0]).Value);
    }

    [Fact]
    public void A_variable_that_is_an_argument_of_such_an_indexer_gets_a_temporary_when_its_turn_matters()
    {
        // "box[column: at, row: at++] += 1". Written in parameter order, "at" would be read by the
        // two calls where it is. Here it is written before "at++", so it has a temporary, which
        // the lowered form fills first.
        IRMethod method = Method(Loaded.Value, "IndexerCompoundLocal");
        IRWrittenOrder order = Assert.Single(method.WrittenOrders);
        IRSequence direct = Assert.IsType<IRSequence>(order.Direct);
        IRSequence lowered = Assert.IsType<IRSequence>(order.Lowered);
        Assert.True(order.ParameterOrderCanBeObserved);
        Assert.Empty(order.Locals);

        Assert.IsType<IRIncrement>(Assert.IsType<IRAssignment>(direct.Effects[0]).Value);
        Assert.IsType<IRParameterReference>(Assert.IsType<IRAssignment>(direct.Effects[1]).Value);
        Assert.Same(direct.Effects[1], lowered.Effects[0]);
        Assert.Same(direct.Effects[0], lowered.Effects[1]);

        // The read passes the two temporaries, not the variable.
        IRCall read = Assert.Single(IRWalk.AllExpressions(method.Body).OfType<IRCall>(), call => call.Method.Name == "get_Item");
        Assert.All(read.Arguments, argument => Assert.True(Assert.IsType<IRLocalReference>(argument).Local.IsTemporary));
    }

    // ---- The choice ------------------------------------------------------------------------------

    [Fact]
    public void An_emitter_takes_the_lowered_form_for_the_calls_it_names_and_for_no_other()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "TwoCalls");
        Assert.Equal(2, method.WrittenOrders.Count);
        IRWrittenOrder first = method.WrittenOrders[0];
        IRWrittenOrder second = method.WrittenOrders[1];
        int locals = method.Locals.Count;

        // Named by nobody: nothing changes.
        Assert.Equal(0, IRWrittenOrder.UseLowered(method, _ => false));
        IRBinary sum = Assert.IsType<IRBinary>(Returned(method));
        Assert.Same(first.Direct, sum.Left);
        Assert.Same(second.Direct, sum.Right);
        Assert.Equal(locals, method.Locals.Count);

        // The first one only.
        Assert.Equal(1, IRWrittenOrder.UseLowered(method, order => ReferenceEquals(order, first)));
        Assert.Same(sum, Returned(method));
        Assert.Same(first.Lowered, sum.Left);
        Assert.Same(second.Direct, sum.Right);
        Assert.True(first.IsLowered);
        Assert.False(second.IsLowered);
        Assert.Equal(method.Locals.Skip(locals), first.Locals);

        // Then the other one, and after that there is nothing left to choose.
        Assert.Equal(1, IRWrittenOrder.UseLowered(method, _ => true));
        Assert.Same(second.Lowered, sum.Right);
        Assert.Equal(method.Locals.Skip(locals), first.Locals.Concat(second.Locals));
        Assert.Equal(0, IRWrittenOrder.UseLowered(method, _ => true));
        Assert.Equal(locals + first.Locals.Count + second.Locals.Count, method.Locals.Count);
    }

    [Fact]
    public void A_call_inside_a_call_is_chosen_on_its_own()
    {
        // "Two(second: Two(second: Next(), first: Next()), first: Next())"
        foreach (bool outerOnly in new[] { true, false })
        {
            IRProgram program = Load();
            IRMethod method = Method(program, "Nested");
            Assert.Equal(2, method.WrittenOrders.Count);
            IRWrittenOrder inner = method.WrittenOrders[0];
            IRWrittenOrder outer = method.WrittenOrders[1];
            Assert.Same(inner.Direct, Assert.IsType<IRCall>(outer.Direct).Arguments[1]);

            Assert.Equal(outerOnly ? 1 : 2, IRWrittenOrder.UseLowered(method, order => !outerOnly || ReferenceEquals(order, outer)));
            IRSequence lowered = Assert.IsType<IRSequence>(Returned(method));
            Assert.Same(outer.Lowered, lowered);
            IRAssignment held = Assert.IsType<IRAssignment>(Assert.Single(lowered.Effects));
            Assert.Same(outerOnly ? inner.Direct : inner.Lowered, held.Value);
            Assert.Equal(!outerOnly, inner.IsLowered);
        }
    }

    [Fact]
    public void With_every_lowered_form_taken_no_direct_form_is_left_in_a_body()
    {
        IRProgram program = Load();
        var orders = program.AllMethods.SelectMany(method => method.WrittenOrders).ToList();
        int different = orders.Count(order => !ReferenceEquals(order.Lowered, order.Direct));
        Assert.Equal(31, different);
        Assert.Equal(different, IRWrittenOrder.UseLowered(program, _ => true));

        foreach (IRMethod method in program.AllMethods)
        {
            var body = new HashSet<IRExpression>(IRWalk.AllExpressions(method.Body), ReferenceEqualityComparer.Instance);
            foreach (IRWrittenOrder order in method.WrittenOrders)
            {
                Assert.Contains(order.Lowered, body);
                if (ReferenceEquals(order.Lowered, order.Direct)) continue;
                Assert.True(order.IsLowered);
                Assert.DoesNotContain(order.Direct, body);
                Assert.All(order.Locals, local => Assert.Contains(local, method.Locals));
            }
        }
        Assert.Equal(0, IRWrittenOrder.UseLowered(program, _ => true));
    }

    // ---- The four emitters -----------------------------------------------------------------------
    //
    // Program.Quiet of Tests/Apps/NamedArguments has four calls written out of parameter order that
    // no program can tell from calls in parameter order; Program.Loud has one that a program can.
    // Each emitter keeps the direct form for the first four, which is the code it writes for
    // arguments in parameter order, and takes the lowered form, with its local "arg0", for the last.

    private const string App = "Apps/NamedArguments";

    [Fact]
    public void The_C_emitter_takes_the_lowered_form_only_for_a_call_that_needs_it()
    {
        CCompileResult compiled = TestEnvironment.Transpile(App, COutputMode.SingleFile, BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        string[] lines = TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(compiled.Emit!.SourceFiles, file => Path.GetFileName(file) == "NamedArguments.c"))).Split('\n');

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
                "cs2x_int32 result;",
                "cs2x_int32 t1;",
                "result = Program_Two(Program_Next(), 1);",
                "result = result + Program_Two(Program_Next(), local);",
                "result = result + (t1 = Program_Next(), Program_Two(t1, local + (other * 2)));",
                "result = result + Program_Two(other, local);",
                "return result;"
            },
            Body("Program_Quiet"));
        Assert.Equal(
            new[]
            {
                "cs2x_int32 arg0;",
                "arg0 = Program_position;",
                "return Program_Two(Program_Next(), arg0);"
            },
            Body("Program_Loud"));
    }

    [Fact]
    public void The_JavaScript_emitter_takes_the_lowered_form_only_for_a_call_that_needs_it()
    {
        string script = JSTestEnvironment.Script(JSTestEnvironment.Transpile(App, BuildOptions.Default));
        Assert.Equal(
            "function Program_Quiet(local, other) {\n" +
            "    var result;\n" +
            "    result = Program_Two(Program_Next(), 1);\n" +
            "    result = (result | 0) + (Program_Two(Program_Next(), local) | 0) | 0;\n" +
            "    result = (result | 0) + (Program_Two(Program_Next(), (local | 0) + Math.imul(other, 2) | 0) | 0) | 0;\n" +
            "    result = (result | 0) + (Program_Two(other, local) | 0) | 0;\n" +
            "    return result;\n" +
            "}\n",
            JSTestEnvironment.Function(script, "Program_Quiet"));
        Assert.Equal(
            "function Program_Loud() {\n" +
            "    var arg0;\n" +
            "    return (arg0 = Program_position, Program_Two(Program_Next(), arg0));\n" +
            "}\n",
            JSTestEnvironment.Function(script, "Program_Loud"));
    }

    [Fact]
    public void The_Java_emitter_takes_the_lowered_form_only_for_a_call_that_needs_it()
    {
        string source = JavaTestEnvironment.Source(JavaTestEnvironment.Transpile(App, BuildOptions.Default), "program/Program.java");
        Assert.Contains(
            "    public static int Quiet(int local, int other) {\n" +
            "        int result = 0;\n" +
            "        result = program.Program.Two(program.Program.Next(), 1);\n" +
            "        result = result + program.Program.Two(program.Program.Next(), local);\n" +
            "        result = result + program.Program.Two(program.Program.Next(), local + (other * 2));\n" +
            "        result = result + program.Program.Two(other, local);\n" +
            "        return result;\n" +
            "    }\n",
            source);
        Assert.Contains(
            "    public static int Loud() {\n" +
            "        int arg0 = 0;\n" +
            "        arg0 = program.Program.position;\n" +
            "        return program.Program.Two(program.Program.Next(), arg0);\n" +
            "    }\n",
            source);
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void The_Python_emitter_takes_the_lowered_form_only_for_a_call_that_needs_it(string platform)
    {
        string text = PythonTestEnvironment.Program(PythonTestEnvironment.Transpile(App, BuildOptions.Default, platform));
        Assert.Contains(
            "def Program_Quiet(local, other):\n" +
            "    result = Program_Two(Program_Next(), 1)\n" +
            "    result = result + Program_Two(Program_Next(), local)\n" +
            "    if result > 2147483647 or result < -2147483648: result = (result + 0x80000000 & 0xFFFFFFFF) - 0x80000000\n" +
            "    result = result + Program_Two(Program_Next(), (local + other * 2 + 0x80000000 & 0xFFFFFFFF) - 0x80000000)\n" +
            "    if result > 2147483647 or result < -2147483648: result = (result + 0x80000000 & 0xFFFFFFFF) - 0x80000000\n" +
            "    result = result + Program_Two(other, local)\n" +
            "    if result > 2147483647 or result < -2147483648: result = (result + 0x80000000 & 0xFFFFFFFF) - 0x80000000\n" +
            "    return result\n",
            text);
        Assert.Contains(
            "def Program_Loud():\n" +
            "    arg0 = Program_position\n" +
            "    return Program_Two(Program_Next(), arg0)\n",
            text);
    }
}

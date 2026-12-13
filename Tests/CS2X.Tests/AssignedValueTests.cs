using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Emitter.C;
using CS2X.IntermediateSyntax;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of assignments whose value is used (<c>x = node.Count = v;</c>), by reading the
/// IntermediateSyntax and the code the emitters write. Nothing is run here:
/// Tests/Apps/AssignedValues is the program every target runs against the output of .NET, and
/// Tests/Threads/ThreadAssignedValues the one that runs with a second thread.
///
/// In C# the value of an assignment is the value that was written. IntermediateSyntax gives an
/// assignment to a place another thread can reach (a field, an array element, what a
/// by-reference parameter refers to) whose value is used two forms (<see cref="IRAssignedValue"/>):
/// the direct one, which is what the method body holds and is the assignment itself, and the
/// lowered one, whose value comes from a local or from the constant or variable that was written.
/// It chooses no form; an emitter chooses, for each assignment. The tests of the first part read
/// Tests/Lowering/AssignedValue.cs as IntermediateSyntax; those of the last part read what each
/// emitter writes for a method of each application.
/// </summary>
public sealed class AssignedValueTests
{
    private static readonly string Source = Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Lowering", "AssignedValue.cs");

    /// <summary>The program as the loader gives it, with every assignment in its direct form. Not for a test that chooses a form.</summary>
    private static readonly Lazy<IRProgram> Loaded = new(Load);

    private static IRProgram Load()
    {
        ProjectInfo coreLib = ProjectLoader.Load(TestEnvironment.CoreLibProject);
        ProjectInfo project = ProjectLoader.FromSources("AssignedValue", Path.GetDirectoryName(Source)!, new[] { Source }, new[] { coreLib });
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
    [InlineData("Statement", "node.Count = value")]
    [InlineData("Local", "local = value")]
    [InlineData("Parameter", "place = value")]
    [InlineData("StructLocal", "pair.A = 3")]
    [InlineData("Initializer", null)]
    public void An_assignment_whose_value_nothing_uses_or_whose_place_no_other_thread_reaches_has_one_form(string name, string? shape)
    {
        // A statement, the assignment of a member in an object initializer, a variable of the
        // method and a field of a struct that is one: no emitter is asked anything.
        IRMethod method = Method(Loaded.Value, name);
        Assert.Empty(method.AssignedValues);
        Assert.False(method.HasLowerings);
        Assert.DoesNotContain(Nodes(method), expression => expression.Lowering != null);
        if (shape != null) Assert.Equal(shape, IRShape.Of(Body(method)));
    }

    [Theory]
    [InlineData("Field", "node.Count = value", "{ node.Count = value; => value }")]
    [InlineData("Constant", "node.Count = 5", "{ node.Count = 5; => 5 }")]
    [InlineData("Static", "Node.Total = value", "{ Node.Total = value; => value }")]
    [InlineData("Element", "items[index] = value", "{ items[index] = value; => value }")]
    [InlineData("ByReference", "place = value", "{ place = value; => value }")]
    [InlineData("This", "node.Next = node", "{ node.Next = node; => node }")]
    [InlineData("Ordered", "items[at++] = at", "{ items[at++] = at; => at }")]
    public void A_constant_or_a_variable_of_the_method_that_is_written_is_read_again_in_the_lowered_form(string name, string direct, string lowered)
    {
        IRMethod method = Method(Loaded.Value, name);
        IRAssignedValue value = Assert.Single(method.AssignedValues);
        Assert.Equal(direct, IRShape.Of(Body(method)));
        Assert.Equal(lowered, IRShape.Of(value.Lowered));

        // The place is the assignment, which is the direct form and what the body holds.
        Assert.Same(value.Direct, Body(method));
        Assert.Same(value.Assignment, value.Direct);
        Assert.Same(value, value.Direct.AssignedValue);
        Assert.Same(method, value.Method);
        Assert.False(value.IsLowered);
        Assert.Single(Nodes(method), expression => expression.AssignedValue != null);

        // No local: the lowered form makes the same assignment and reads the value where it is.
        Assert.Null(value.Held);
        Assert.Empty(value.Locals);
        IRSequence sequence = Assert.IsType<IRSequence>(value.Lowered);
        IRAssignment write = Assert.IsType<IRAssignment>(Assert.Single(sequence.Effects));
        Assert.Same(value.Target, write.Target);
        Assert.Same(value.Assignment!.Value, write.Value);
        Assert.NotSame(value.Assignment!.Value, sequence.Value);

        // An assignment writes the place and does not read it.
        Assert.Same(write, value.Write);
        Assert.Null(value.Read);

        // One thread cannot tell the two forms apart.
        Assert.False(value.OrderCanBeObserved);
    }

    [Theory]
    [InlineData("Computed", "node.Count = Next()", "{ node.Count = written0 = Next(); => written0 }")]
    [InlineData("FromField", "node.Count = other.Count", "{ node.Count = written0 = other.Count; => written0 }")]
    [InlineData("Widened", "node.Wide = (Int64)value", "{ node.Wide = written0 = (Int64)value; => written0 }")]
    [InlineData("FromReference", "node.Count = value", "{ node.Count = written0 = value; => written0 }")]
    [InlineData("Struct", "pairs[0] = default", "{ pairs[0] = written0 = default; => written0 }")]
    [InlineData("Concat", "node.Name = Concat(node.Name, \"x\")", "{ node.Name = written0 = Concat(node.Name, \"x\"); => written0 }")]
    public void Any_other_value_is_held_in_a_local_of_the_lowered_form(string name, string direct, string lowered)
    {
        IRMethod method = Method(Loaded.Value, name);
        IRAssignedValue value = Assert.Single(method.AssignedValues);
        Assert.Equal(direct, IRShape.Of(Body(method)));
        Assert.Equal(lowered, IRShape.Of(value.Lowered));
        Assert.Same(value.Direct, Body(method));

        // The assignment stays in one piece: the same target, and the same value stored in the local on the way.
        IRSequence sequence = Assert.IsType<IRSequence>(value.Lowered);
        IRAssignment write = Assert.IsType<IRAssignment>(Assert.Single(sequence.Effects));
        Assert.Same(value.Target, write.Target);
        IRAssignment hold = Assert.IsType<IRAssignment>(write.Value);
        Assert.Same(value.Held, Assert.IsType<IRLocalReference>(hold.Target).Local);
        Assert.Same(value.Assignment!.Value, hold.Value);
        Assert.Same(write, value.Write);
        Assert.Null(value.Read);
        Assert.Same(value.Held, Assert.IsType<IRLocalReference>(sequence.Value).Local);

        Assert.Equal(new[] { value.Held! }, value.Locals);
        Assert.Equal("written0", value.Held!.Name);
        Assert.True(value.Held.IsTemporary);
        Assert.Same(value.Direct.Type, value.Held.Type);
        Assert.DoesNotContain(value.Held, method.Locals);
        Assert.False(value.OrderCanBeObserved);
    }

    // ---- UseLowered -----------------------------------------------------------------------------

    [Theory]
    [InlineData("Field", "{ node.Count = value; => value }", 0)]
    [InlineData("Ordered", "{ items[at++] = at; => at }", 0)]
    [InlineData("Computed", "{ node.Count = written0 = Next(); => written0 }", 1)]
    [InlineData("Widened", "{ node.Wide = written0 = (Int64)value; => written0 }", 1)]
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
        Assert.Equal(before + locals, method.Locals.Count);
        if (value.Held != null) Assert.Contains(value.Held, method.Locals);

        // A second call finds nothing to do.
        Assert.Equal(0, IRAssignedValue.UseLowered(method, _ => true));
        Assert.Equal(shape, IRShape.Of(Body(method)));
        Assert.Equal(before + locals, method.Locals.Count);
    }

    [Fact]
    public void An_assignment_that_is_not_named_stays_as_it_is_with_no_local_added()
    {
        IRProgram program = Load();
        var before = program.AllMethods.Where(method => method.AssignedValues.Count > 0).ToDictionary(method => method, method => (IRShape.Of(Body(method)), method.Locals.Count));
        Assert.Equal(15, before.Count);

        var asked = new List<IRAssignedValue>();
        Assert.Equal(0, IRAssignedValue.UseLowered(program, value => { asked.Add(value); return false; }));
        // Every one was asked about, once.
        var all = program.AllMethods.SelectMany(method => method.AssignedValues).ToList();
        Assert.Equal(16, all.Count);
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
        Assert.All(asked, value => Assert.False(value.IsLowered));
    }

    [Theory]
    [InlineData(false, false, "a.Count = b.Count = c.Count = 0")]
    [InlineData(true, false, "a.Count = b.Count = { c.Count = 0; => 0 }")]
    [InlineData(false, true, "a.Count = { b.Count = written0 = c.Count = 0; => written0 }")]
    [InlineData(true, true, "a.Count = { b.Count = written0 = { c.Count = 0; => 0 }; => written0 }")]
    public void The_assignments_of_a_chain_are_chosen_apart(bool inner, bool middle, string shape)
    {
        // "a.Count = b.Count = c.Count = 0;": the first is a statement, the two after it are values.
        IRProgram program = Load();
        IRMethod method = Method(program, "Chain");
        Assert.Equal(2, method.AssignedValues.Count);
        IRAssignedValue last = Assert.Single(method.AssignedValues, value => value.Held == null);
        IRAssignedValue second = Assert.Single(method.AssignedValues, value => value.Held != null);
        Assert.Same(last.Direct, second.Assignment!.Value);
        Assert.Null(Body(method).Lowering);

        int count = IRAssignedValue.UseLowered(method, value => ReferenceEquals(value, last) ? inner : middle);
        Assert.Equal((inner ? 1 : 0) + (middle ? 1 : 0), count);
        Assert.Equal(shape, IRShape.Of(Body(method)));
        Assert.Equal(middle, method.Locals.Contains(second.Held!));
        foreach (IRLocalReference reference in Nodes(method).OfType<IRLocalReference>()) Assert.Contains(reference.Local, method.Locals);
    }

    [Theory]
    [InlineData(false, false, "((node.Next != null) ? node.Next : node.Next = other)")]
    [InlineData(true, false, "({ held0 = node.Next; => (held0 != null) } ? held0 : node.Next = other)")]
    [InlineData(false, true, "((node.Next != null) ? node.Next : { node.Next = other; => other })")]
    [InlineData(true, true, "({ held0 = node.Next; => (held0 != null) } ? held0 : { node.Next = other; => other })")]
    public void The_write_of_a_coalescing_assignment_is_chosen_apart_from_its_test(bool test, bool write, string shape)
    {
        // "return node.Next ??= other;": the test of the value that is there, and the write for null.
        IRProgram program = Load();
        IRMethod method = Method(program, "CoalesceAssign");
        IRNullTest tested = Assert.Single(method.NullTests);
        IRAssignedValue written = Assert.Single(method.AssignedValues);
        Assert.Same(written.Direct, Assert.IsType<IRConditional>(Body(method)).WhenFalse);

        Assert.Equal(test ? 1 : 0, IRNullTest.UseLowered(method, _ => test));
        Assert.Equal(write ? 1 : 0, IRAssignedValue.UseLowered(method, _ => write));
        Assert.Equal(shape, IRShape.Of(Body(method)));
        Assert.Equal(test, tested.IsLowered);
        Assert.Equal(write, written.IsLowered);
    }

    [Fact]
    public void With_every_lowered_form_taken_no_assignment_is_used_as_a_value_where_another_thread_writes()
    {
        IRProgram program = Load();
        var values = program.AllMethods.SelectMany(method => method.AssignedValues).ToList();
        Assert.Equal(16, values.Count);
        Assert.Equal(values.Count, IRLowering.UseLowered(program, lowering => lowering is IRAssignedValue));

        foreach (IRMethod method in program.AllMethods.Where(method => method.AssignedValues.Count > 0))
        {
            List<IRExpression> nodes = Nodes(method);
            Assert.DoesNotContain(nodes, expression => expression.Lowering is IRAssignedValue);
            foreach (IRAssignedValue value in method.AssignedValues)
            {
                Assert.True(value.IsLowered);
                Assert.Contains(value.Lowered, nodes);
                if (value.Held != null) Assert.Contains(value.Held, method.Locals);
            }
        }
        Assert.Equal(0, IRAssignedValue.UseLowered(program, _ => true));
    }

    // ---- The four emitters -----------------------------------------------------------------------
    //
    // Holder.PutCount, "return Number = box.Count;", and Reader.Run, which has
    // "Pair pair = holder.Pair = both;", are in Tests/Threads/ThreadAssignedValues, a program that
    // can start a thread; Holder.PutCount is also in Tests/Apps/AssignedValues, which has one
    // thread. With one thread every emitter keeps the direct form, which is the code it wrote
    // before there were two forms. With threads the C emitter takes the lowered form for every
    // such assignment, and the Java and the Python emitter for the assignment of a struct, which
    // is an object there. A JavaScript program has one thread, always.

    private const string App = "Apps/AssignedValues";
    private const string ThreadApp = "Threads/ThreadAssignedValues";

    private static string[] CBody(string app, string file, string function)
    {
        CCompileResult compiled = TestEnvironment.Transpile(app, COutputMode.SingleFile, BuildOptions.Default);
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
        Assert.Equal(
            new[] { "return self->Number = box->Count;" },
            CBody(App, "AssignedValues.c", "Holder_PutCount"));
        Assert.Equal(
            new[]
            {
                "cs2x_int32 written0;",
                "self->Number = written0 = box->Count;",
                "return written0;"
            },
            CBody(ThreadApp, "ThreadAssignedValues.c", "Holder_PutCount"));

        // A variable that is written is read again, with no local: "return Box = box;".
        Assert.Equal(new[] { "return self->Box = box;" }, CBody(App, "AssignedValues.c", "Holder_Put"));
        Assert.Equal(new[] { "self->Box = box;", "return box;" }, CBody(ThreadApp, "ThreadAssignedValues.c", "Holder_Put"));

        // Among the statements of Reader.Run: the struct is written, and the local is given the variable.
        string[] run = CBody(ThreadApp, "ThreadAssignedValues.c", "Reader_Run");
        int at = Array.IndexOf(run, "holder->Pair = both;");
        Assert.True(at >= 0, string.Join("\n", run));
        Assert.Equal("pair = both;", run[at + 1]);
    }

    [Fact]
    public void The_JavaScript_emitter_keeps_the_direct_form()
    {
        string script = JSTestEnvironment.Script(JSTestEnvironment.Transpile(App, BuildOptions.Default));
        Assert.Equal(
            "function Holder_PutCount($this, box) {\n" +
            "    return $this.Number = box.Count;\n" +
            "}\n",
            JSTestEnvironment.Function(script, "Holder_PutCount"));
        Assert.DoesNotContain("written0", script);
    }

    [Fact]
    public void The_Java_emitter_takes_the_lowered_form_for_a_struct_in_a_program_that_can_start_a_thread()
    {
        string source = JavaTestEnvironment.Source(JavaTestEnvironment.Transpile(App, BuildOptions.Default), "program/Holder.java");
        Assert.Contains(
            "    public int PutCount(program.Box box) {\n" +
            "        return this.Number = box.Count;\n" +
            "    }\n",
            source);
        Assert.Contains("pair.$set(holder.Pair.$set(", JavaTestEnvironment.Source(JavaTestEnvironment.Transpile(App, BuildOptions.Default), "program/Values.java"));

        // With threads: a number keeps the direct form, whose value Java does not read from the field.
        var threads = JavaTestEnvironment.Transpile(ThreadApp, BuildOptions.Default);
        Assert.Contains(
            "    public int PutCount(program.Box box) {\n" +
            "        return this.Number = box.Count;\n" +
            "    }\n",
            JavaTestEnvironment.Source(threads, "program/Holder.java"));

        // A struct is copied into the object of the place, and the local is given the variable, not the place.
        Assert.Contains(
            "            holder.Pair.$set(both);\n" +
            "            pair.$set(both);\n",
            JavaTestEnvironment.Source(threads, "program/Reader.java"));
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void The_Python_emitter_takes_the_lowered_form_for_a_struct_in_a_program_that_can_start_a_thread(string platform)
    {
        string text = PythonTestEnvironment.Program(PythonTestEnvironment.Transpile(App, BuildOptions.Default, platform));
        Assert.DoesNotContain("written", text);

        // With threads: a number is stored from a temporary of the emitter, in the direct form.
        text = PythonTestEnvironment.Program(PythonTestEnvironment.Transpile(ThreadApp, BuildOptions.Default, platform));
        Assert.Contains(
            "def Holder_PutCount(self, box):\n" +
            "    _t1 = box.Count\n" +
            "    self.Number = _t1\n" +
            "    return _t1\n",
            text);

        // A struct is copied into the object of the place, and the local is given the variable, not the place.
        Assert.Contains(
            "        Pair_copy(holder.Pair, both)\n" +
            "        Pair_copy(pair, both)\n",
            text);
    }
}

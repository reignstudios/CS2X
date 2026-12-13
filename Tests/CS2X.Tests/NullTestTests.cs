using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Emitter.C;
using CS2X.IntermediateSyntax;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of values that are tested for null and then used (<c>??</c>, <c>?.</c>, <c>?[]</c>,
/// <c>??=</c>), by reading the IntermediateSyntax and the code the emitters write. Nothing is run
/// here: Tests/Apps/NullOperators is the program every target runs against the output of .NET,
/// and Tests/Threads/ThreadNullOperators the one that runs with a second thread.
///
/// C# reads such a value once. IntermediateSyntax gives the test of a value another thread can
/// reach (a field, an array element, what a by-reference parameter refers to) two forms
/// (<see cref="IRNullTest"/>): the direct one, which is what the method body holds and which
/// reads the value where it is for the test and again for the use, and the lowered one, which
/// reads it once into a local. It chooses no form; an emitter chooses, for each test. A variable
/// of the method and a value that is computed have one form. The tests of the first part read
/// Tests/Lowering/NullTest.cs as IntermediateSyntax; those of the last part read what each
/// emitter writes for a method of each application.
/// </summary>
public sealed class NullTestTests
{
    private static readonly string Source = Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Lowering", "NullTest.cs");

    /// <summary>The program as the loader gives it, with every test in its direct form. Not for a test that chooses a form.</summary>
    private static readonly Lazy<IRProgram> Loaded = new(Load);

    private static IRProgram Load()
    {
        ProjectInfo coreLib = ProjectLoader.Load(TestEnvironment.CoreLibProject);
        ProjectInfo project = ProjectLoader.FromSources("NullTest", Path.GetDirectoryName(Source)!, new[] { Source }, new[] { coreLib });
        FrontEndResult result = FrontEnd.Load(project, CCompiler.Analyzers?.Invoke());
        Assert.True(result.Success, "Loading failed:\n" + string.Join("\n", result.Diagnostics));
        Assert.Empty(result.Errors);
        return result.Program!;
    }

    private static IRMethod Method(IRProgram program, string name)
    {
        return Assert.Single(program.AllMethods, method => method.Name == name && method.DeclaringType.Name == "Program");
    }

    /// <summary>The one expression of the method: what it returns, or its only statement.</summary>
    private static IRExpression Body(IRMethod method)
    {
        IRStatement statement = Assert.Single(method.Body!.Statements);
        return statement is IRReturn returned ? returned.Value! : Assert.IsType<IRExpressionStatement>(statement).Expression;
    }

    private static List<IRExpression> Nodes(IRMethod method) => IRWalk.AllExpressions(method.Body).ToList();

    // ---- What the loader gives ------------------------------------------------------------------

    [Theory]
    [InlineData("Local", "((text != null) ? text : \"none\")")]
    [InlineData("Computed", "{ temp0 = Find(); => ((temp0 != null) ? temp0 : \"none\") }")]
    [InlineData("Element", "{ temp0 = texts[index]; => ((temp0 != null) ? temp0 : \"none\") }")]
    [InlineData("CallLocal", "((node != null) ? node.Bump() : 0)")]
    [InlineData("AssignLocal", "((text != null) ? text : text = \"set\")")]
    [InlineData("AssignStatement", "((node.Name == null) ? node.Name = \"set\" : 0)")]
    public void A_value_no_other_thread_can_change_between_the_test_and_the_use_has_one_form(string name, string shape)
    {
        // A variable of the method is read where it is, a value that is computed is held in a
        // temporary, and "??=" as a statement reads its target once: no emitter is asked anything.
        IRMethod method = Method(Loaded.Value, name);
        Assert.Empty(method.NullTests);
        Assert.DoesNotContain(Nodes(method), expression => expression.Lowering != null);
        Assert.Equal(shape, IRShape.Of(Body(method)));
    }

    [Fact]
    public void A_null_operator_that_is_a_statement_is_a_conditional_without_a_value()
    {
        foreach (string name in new[] { "CallLocal", "AssignStatement", "Call" })
        {
            IRConditional conditional = Assert.IsType<IRConditional>(Body(Method(Loaded.Value, name)));
            Assert.True(conditional.Type.IsVoid);
            Assert.IsType<IRLiteral>(conditional.WhenFalse);
        }
    }

    [Fact]
    public void A_field_that_is_tested_has_a_direct_form_in_the_body_and_a_lowered_form_that_reads_it_once()
    {
        // "return node.Name ?? "none";"
        IRMethod method = Method(Loaded.Value, "Field");
        IRNullTest test = Assert.Single(method.NullTests);
        IRConditional conditional = Assert.IsType<IRConditional>(Body(method));
        Assert.Equal("((node.Name != null) ? node.Name : \"none\")", IRShape.Of(conditional));

        // The place is the test, and the use belongs to it.
        Assert.Same(test.Direct, conditional.Condition);
        Assert.Same(test, conditional.Condition.NullTest);
        Assert.Same(test, test.Direct.Lowering);
        Assert.Same(method, test.Method);
        Assert.False(test.IsLowered);
        Assert.Equal(IRNullTestKind.Coalesce, test.Kind);

        // The direct form reads the field for the test and, in a node of its own, for the use.
        Assert.Same(test.Tested, Assert.IsType<IRBinary>(test.Direct).Left);
        Assert.Same(test.Use, conditional.WhenTrue);
        Assert.NotSame(test.Tested, test.Use);
        Assert.Same(test, test.Use.Lowering);
        Assert.Equal(2, Nodes(method).Count(expression => expression.Lowering != null));

        // The lowered form reads it once, into a local of its own.
        Assert.Equal("{ held0 = node.Name; => (held0 != null) }", IRShape.Of(test.Lowered));
        IRSequence lowered = Assert.IsType<IRSequence>(test.Lowered);
        Assert.Same(test.Tested, Assert.IsType<IRAssignment>(lowered.Effects[0]).Value);
        Assert.Equal(new[] { test.Held }, test.Locals);
        Assert.Equal("held0", test.Held.Name);
        Assert.True(test.Held.IsTemporary);
        Assert.DoesNotContain(test.Held, method.Locals);

        // One thread cannot tell the two forms apart.
        Assert.False(test.OrderCanBeObserved);
    }

    [Theory]
    [InlineData("Static", IRNullTestKind.Coalesce, "((Node.Root != null) ? Node.Root : new Node())", "{ held0 = Node.Root; => (held0 != null) }")]
    [InlineData("ByReference", IRNullTestKind.Coalesce, "((text != null) ? text : \"none\")", "{ held0 = text; => (held0 != null) }")]
    [InlineData("Call", IRNullTestKind.ConditionalAccess, "((node.Next != null) ? node.Next.Bump() : 0)", "{ held0 = node.Next; => (held0 != null) }")]
    [InlineData("Member", IRNullTestKind.ConditionalAccess, "((node.Next != null) ? node.Next.Name : null)", "{ held0 = node.Next; => (held0 != null) }")]
    [InlineData("UnderCoalesce", IRNullTestKind.ConditionalAccess, "((node.Next != null) ? node.Next.Count : -1)", "{ held0 = node.Next; => (held0 != null) }")]
    [InlineData("Index", IRNullTestKind.ConditionalAccess, "((node.Items != null) ? node.Items[1] : -1)", "{ held0 = node.Items; => (held0 != null) }")]
    [InlineData("AssignUsed", IRNullTestKind.CoalesceAssignment, "((node.Name != null) ? node.Name : node.Name = \"set\")", "{ held0 = node.Name; => (held0 != null) }")]
    [InlineData("AssignElementUsed", IRNullTestKind.CoalesceAssignment, "{ temp0 = Next(); => ((texts[temp0] != null) ? texts[temp0] : texts[temp0] = \"set\") }", "{ held0 = texts[temp0]; => (held0 != null) }")]
    public void Every_value_another_thread_can_reach_has_the_two_forms(string name, IRNullTestKind kind, string direct, string lowered)
    {
        IRMethod method = Method(Loaded.Value, name);
        IRNullTest test = Assert.Single(method.NullTests);
        Assert.Equal(kind, test.Kind);
        Assert.Equal(direct, IRShape.Of(Body(method)));
        Assert.Equal(lowered, IRShape.Of(test.Lowered));
        Assert.Contains(test.Direct, Nodes(method));
        Assert.Contains(test.Use, Nodes(method));
        Assert.False(test.OrderCanBeObserved);
        Assert.DoesNotContain(test.Held, method.Locals);
    }

    // ---- UseLowered -----------------------------------------------------------------------------

    [Theory]
    [InlineData("Field", "({ held0 = node.Name; => (held0 != null) } ? held0 : \"none\")")]
    [InlineData("ByReference", "({ held0 = text; => (held0 != null) } ? held0 : \"none\")")]
    [InlineData("Call", "({ held0 = node.Next; => (held0 != null) } ? held0.Bump() : 0)")]
    [InlineData("Member", "({ held0 = node.Next; => (held0 != null) } ? held0.Name : null)")]
    [InlineData("UnderCoalesce", "({ held0 = node.Next; => (held0 != null) } ? held0.Count : -1)")]
    [InlineData("Index", "({ held0 = node.Items; => (held0 != null) } ? held0[1] : -1)")]
    [InlineData("AssignUsed", "({ held0 = node.Name; => (held0 != null) } ? held0 : node.Name = \"set\")")]
    [InlineData("AssignElementUsed", "{ temp0 = Next(); => ({ held0 = texts[temp0]; => (held0 != null) } ? held0 : texts[temp0] = \"set\") }")]
    public void UseLowered_changes_the_test_and_the_use_together(string name, string shape)
    {
        IRProgram program = Load();
        IRMethod method = Method(program, name);
        IRNullTest test = Assert.Single(method.NullTests);

        Assert.Equal(1, IRNullTest.UseLowered(method, _ => true));
        Assert.True(test.IsLowered);
        Assert.Equal(shape, IRShape.Of(Body(method)));
        Assert.Contains(test.Held, method.Locals);
        Assert.Contains(test.Lowered, Nodes(method));
        Assert.DoesNotContain(test.Direct, Nodes(method));
        Assert.DoesNotContain(test.Use, Nodes(method));

        // A second call finds nothing to do.
        Assert.Equal(0, IRNullTest.UseLowered(method, _ => true));
        Assert.Equal(shape, IRShape.Of(Body(method)));
        Assert.Single(method.Locals, local => ReferenceEquals(local, test.Held));
    }

    [Fact]
    public void A_test_that_is_not_named_stays_as_it_is_with_no_local_added()
    {
        IRProgram program = Load();
        var before = program.AllMethods.Where(method => method.NullTests.Count > 0).ToDictionary(method => method, method => (IRShape.Of(Body(method)), method.Locals.Count));
        Assert.NotEmpty(before);

        var asked = new List<IRNullTest>();
        Assert.Equal(0, IRNullTest.UseLowered(program, test => { asked.Add(test); return false; }));
        Assert.Equal(program.AllMethods.SelectMany(method => method.NullTests), asked);
        foreach ((IRMethod method, (string shape, int locals)) in before)
        {
            Assert.Equal(shape, IRShape.Of(Body(method)));
            Assert.Equal(locals, method.Locals.Count);
            Assert.All(method.NullTests, test => Assert.False(test.IsLowered));
        }
    }

    [Theory]
    [InlineData(false, false, "(((node.Next != null) && (node.Next.Next != null)) ? node.Next.Next.Name : null)")]
    [InlineData(true, false, "(({ held0 = node.Next; => (held0 != null) } && (held0.Next != null)) ? held0.Next.Name : null)")]
    [InlineData(false, true, "(((node.Next != null) && { held1 = node.Next.Next; => (held1 != null) }) ? held1.Name : null)")]
    [InlineData(true, true, "(({ held0 = node.Next; => (held0 != null) } && { held1 = held0.Next; => (held1 != null) }) ? held1.Name : null)")]
    public void The_tests_of_a_chain_are_chosen_apart(bool first, bool second, string shape)
    {
        // "return node.Next?.Next?.Name;": the second test reads the value of the first.
        IRProgram program = Load();
        IRMethod method = Method(program, "Chain");
        Assert.Equal(2, method.NullTests.Count);
        IRNullTest outer = method.NullTests[0];
        IRNullTest inner = method.NullTests[1];
        Assert.Same(outer.Use, Assert.IsType<IRFieldAccess>(inner.Tested).Instance);

        int count = IRNullTest.UseLowered(method, test => ReferenceEquals(test, outer) ? first : second);
        Assert.Equal((first ? 1 : 0) + (second ? 1 : 0), count);
        Assert.Equal(shape, IRShape.Of(Body(method)));
        Assert.Equal(first, method.Locals.Contains(outer.Held));
        Assert.Equal(second, method.Locals.Contains(inner.Held));

        // Whatever was chosen, nothing reads a local that was not stored.
        foreach (IRLocalReference reference in Nodes(method).OfType<IRLocalReference>()) Assert.Contains(reference.Local, method.Locals);
    }

    [Fact]
    public void With_every_lowered_form_taken_no_value_is_read_twice()
    {
        IRProgram program = Load();
        var tests = program.AllMethods.SelectMany(method => method.NullTests).ToList();
        Assert.Equal(11, tests.Count);
        Assert.Equal(tests.Count, IRLowering.UseLowered(program, lowering => lowering is IRNullTest));

        foreach (IRMethod method in program.AllMethods.Where(method => method.NullTests.Count > 0))
        {
            List<IRExpression> nodes = Nodes(method);
            Assert.DoesNotContain(nodes, expression => expression.Lowering is IRNullTest);
            foreach (IRNullTest test in method.NullTests)
            {
                Assert.True(test.IsLowered);
                Assert.Contains(test.Lowered, nodes);
                Assert.Contains(test.Held, method.Locals);
            }
        }
        Assert.Equal(0, IRNullTest.UseLowered(program, _ => true));
    }

    // ---- "??=" on accessors ---------------------------------------------------------------------

    [Fact]
    public void A_coalescing_assignment_to_a_property_with_accessors_is_a_write_through_accessors()
    {
        // "node.Label ??= Find();": the get accessor, and the value and the set accessor only for null.
        IRMethod method = Method(Loaded.Value, "AssignProperty");
        Assert.Empty(method.NullTests);
        IRAccessorWrite write = Assert.Single(method.AccessorWrites);
        Assert.Equal(IRAccessorWriteKind.CoalesceAssignment, write.Kind);
        Assert.False(write.IsResultUsed);
        Assert.Equal("get_Label", write.Getter!.Name);
        Assert.Equal("set_Label", write.Setter.Name);
        Assert.Equal("Find()", IRShape.Of(write.Value!));
        Assert.Same(write.Direct, Body(method));
        Assert.Equal("((node.get_Label() == null) ? node.set_Label(Find()) : 0)", IRShape.Of(write.Direct));
        Assert.True(Assert.IsType<IRConditional>(write.Direct).Type.IsVoid);

        // Nothing here needs a local: the receiver is a parameter nothing changes.
        Assert.Same(write.Direct, write.Lowered);
        Assert.False(write.OrderCanBeObserved);
    }

    [Fact]
    public void A_coalescing_assignment_to_an_indexer_whose_value_is_used_reads_once_and_writes_only_for_null()
    {
        // "return node[at] ??= Find();"
        IRMethod method = Method(Loaded.Value, "AssignIndexerUsed");
        IRAccessorWrite write = Assert.Single(method.AccessorWrites);
        Assert.Equal(IRAccessorWriteKind.CoalesceAssignment, write.Kind);
        Assert.True(write.IsResultUsed);
        Assert.Same(write.Direct, Body(method));
        Assert.Equal(
            "{ temp0 = node.get_Item(at); => ((temp0 != null) ? temp0 : { temp0 = Find(); node.set_Item(at, temp0); => temp0 }) }",
            IRShape.Of(write.Direct));
    }

    // ---- The four emitters -----------------------------------------------------------------------
    //
    // Leaf.NameOr of Tests/Apps/NullOperators and Holder.TextOr of Tests/Threads/ThreadNullOperators
    // are the same method, "return Name ?? other;" on a field. The first program has one thread
    // and each emitter keeps the direct form, which is the code it wrote for "??" before there
    // were two forms. The second can start a thread and each emitter takes the lowered form, with
    // its local "held0". A JavaScript program has one thread, always.

    private const string App = "Apps/NullOperators";
    private const string ThreadApp = "Threads/ThreadNullOperators";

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
            new[] { "return (self->Name != NULL) ? self->Name : other;" },
            CBody(App, "NullOperators.c", "Leaf_NameOr"));
        Assert.Equal(
            new[]
            {
                "cs2x_string* held0;",
                "held0 = self->Text;",
                "return (held0 != NULL) ? held0 : other;"
            },
            CBody(ThreadApp, "ThreadNullOperators.c", "Holder_TextOr"));

        // "?." under "??": the object is read once, and its member from what was read.
        Assert.Equal(
            new[]
            {
                "cs2x_string* temp0;",
                "Box* held0;",
                "held0 = self->Box;",
                "temp0 = (held0 != NULL) ? held0->Text : NULL;",
                "return (temp0 != NULL) ? temp0 : other;"
            },
            CBody(ThreadApp, "ThreadNullOperators.c", "Holder_BoxTextOr"));
    }

    [Fact]
    public void The_JavaScript_emitter_keeps_the_direct_form()
    {
        string script = JSTestEnvironment.Script(JSTestEnvironment.Transpile(App, BuildOptions.Default));
        Assert.Equal(
            "function Leaf_NameOr($this, other) {\n" +
            "    return ($this.Name !== null) ? $this.Name : other;\n" +
            "}\n",
            JSTestEnvironment.Function(script, "Leaf_NameOr"));
        Assert.DoesNotContain("held0", script);
    }

    [Fact]
    public void The_Java_emitter_takes_the_lowered_form_only_in_a_program_that_can_start_a_thread()
    {
        string source = JavaTestEnvironment.Source(JavaTestEnvironment.Transpile(App, BuildOptions.Default), "program/Leaf.java");
        Assert.Contains(
            "    public java.lang.String NameOr(java.lang.String other) {\n" +
            "        return (this.Name != null) ? this.Name : other;\n" +
            "    }\n",
            source);

        source = JavaTestEnvironment.Source(JavaTestEnvironment.Transpile(ThreadApp, BuildOptions.Default), "program/Holder.java");
        Assert.Contains(
            "    public java.lang.String TextOr(java.lang.String other) {\n" +
            "        java.lang.String held0 = null;\n" +
            "        held0 = this.Text;\n" +
            "        return (held0 != null) ? held0 : other;\n" +
            "    }\n",
            source);
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void The_Python_emitter_takes_the_lowered_form_only_in_a_program_that_can_start_a_thread(string platform)
    {
        string text = PythonTestEnvironment.Program(PythonTestEnvironment.Transpile(App, BuildOptions.Default, platform));
        Assert.Contains(
            "def Leaf_NameOr(self, other):\n" +
            "    return self.Name if (self.Name is not None) else other\n",
            text);

        text = PythonTestEnvironment.Program(PythonTestEnvironment.Transpile(ThreadApp, BuildOptions.Default, platform));
        Assert.Contains(
            "def Holder_TextOr(self, other):\n" +
            "    held0 = self.Text\n" +
            "    return held0 if (held0 is not None) else other\n",
            text);
    }
}

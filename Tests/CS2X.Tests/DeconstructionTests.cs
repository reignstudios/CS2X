using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Emitter.C;
using CS2X.IntermediateSyntax;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of deconstructions into targets that are found with something (a field of an object, an
/// array element, an indexer, a property with accessors), by reading the IntermediateSyntax and
/// the code the emitters write. Nothing is run here: Tests/Apps/DeconstructionTargets is the
/// program every target runs against the output of .NET.
///
/// C# evaluates what every target is found with, target by target from the left, then the value,
/// and then it writes the targets from the left. IntermediateSyntax gives every such
/// deconstruction two forms (<see cref="IRDeconstruction"/>): the direct one, which is what the
/// method body holds and which reads what can be read twice when its target is written, and the
/// lowered one, where what the targets are found with is separated into locals in the order of
/// C#. It chooses no form; an emitter chooses, for each deconstruction. The tests of the first
/// part read Tests/Lowering/Deconstruction.cs as IntermediateSyntax; those of the last part read
/// what each emitter writes for two methods of the application, one whose deconstructions keep
/// the direct form and one whose deconstruction needs the lowered one.
/// </summary>
public sealed class DeconstructionTests
{
    private static readonly string Source = Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Lowering", "Deconstruction.cs");

    /// <summary>The program as the loader gives it, with every deconstruction in its direct form. Not for a test that chooses a form.</summary>
    private static readonly Lazy<IRProgram> Loaded = new(Load);

    private static IRProgram Load()
    {
        ProjectInfo coreLib = ProjectLoader.Load(TestEnvironment.CoreLibProject);
        ProjectInfo project = ProjectLoader.FromSources("Deconstruction", Path.GetDirectoryName(Source)!, new[] { Source }, new[] { coreLib });
        FrontEndResult result = FrontEnd.Load(project, CCompiler.Analyzers?.Invoke());
        Assert.True(result.Success, "Loading failed:\n" + string.Join("\n", result.Diagnostics));
        Assert.Empty(result.Errors);
        return result.Program!;
    }

    private static IRMethod Method(IRProgram program, string name)
    {
        return Assert.Single(program.AllMethods, method => method.Name == name && method.DeclaringType.Name == "Program");
    }

    /// <summary>The deconstruction of the method: its first statement.</summary>
    private static IRExpression First(IRMethod method)
    {
        return Assert.IsType<IRExpressionStatement>(method.Body!.Statements[0]).Expression;
    }

    private static List<IRExpression> Nodes(IRMethod method) => IRWalk.AllExpressions(method.Body).ToList();

    // ---- What the loader gives ------------------------------------------------------------------

    [Fact]
    public void A_deconstruction_into_variables_has_one_form()
    {
        // "(a, b) = (b, a);" and "var (a, b) = Pair();": the targets are found with nothing.
        foreach (string name in new[] { "Variables", "Declared" })
        {
            IRMethod method = Method(Loaded.Value, name);
            Assert.Empty(method.Deconstructions);
            Assert.DoesNotContain(Nodes(method), expression => expression.Lowering != null);
        }
        Assert.Equal("{ temp0 = b; temp1 = a; a = temp0; b = temp1; => 0 }", IRShape.Of(First(Method(Loaded.Value, "Variables"))));
    }

    [Fact]
    public void A_deconstruction_into_array_elements_has_a_direct_form_in_the_body_and_a_lowered_form_with_its_parts_in_locals()
    {
        // "(at, items[at]) = (5, 7);"
        IRMethod method = Method(Loaded.Value, "IndexWritten");
        IRDeconstruction deconstruction = Assert.Single(method.Deconstructions);
        IRSequence direct = Assert.IsType<IRSequence>(First(method));
        Assert.Same(direct, deconstruction.Direct);
        Assert.Same(deconstruction, direct.Deconstruction);
        Assert.Same(deconstruction, direct.Lowering);
        Assert.Same(method, deconstruction.Method);
        Assert.False(deconstruction.IsLowered);
        Assert.Single(Nodes(method), expression => expression.Lowering != null);

        // What was written: two targets, and the second is found with an array and an index.
        Assert.Equal(2, deconstruction.TargetCount);
        Assert.Equal(new[] { "items", "at" }, deconstruction.Parts.Select(IRShape.Of));

        // The direct form reads the index when the element is written, after "at" was.
        Assert.Equal("{ at = 5; items[at] = 7; => 0 }", IRShape.Of(direct));

        // The lowered form holds the index first. The array is a parameter nothing here changes, so it stays.
        Assert.Equal("{ part0 = at; at = 5; items[part0] = 7; => 0 }", IRShape.Of(deconstruction.Lowered));
        IRLocal part = Assert.Single(deconstruction.Locals);
        Assert.Equal("part0", part.Name);
        Assert.True(part.IsTemporary);
        Assert.DoesNotContain(part, method.Locals);
        Assert.True(deconstruction.OrderCanBeObserved);
    }

    [Theory]
    // Nothing changes what a target is found with: no local, and the lowered form is the direct one.
    [InlineData("Elements", false, "{ items[at] = 1; items[0] = 2; => 0 }", null)]
    [InlineData("Fields", false, "{ temp0 = node; node.Value = 1; node.Other = temp0; => 0 }", null)]
    [InlineData("Property", false, "{ node.set_Total(1); node.Value = 2; => 0 }", null)]
    // The value changes the index of a target.
    [InlineData("ValueChangesIndex", true,
        "{ temp0 = at++; items[at] = temp0; items[0] = 2; => 0 }",
        "{ part0 = at; temp0 = at++; items[part0] = temp0; items[0] = 2; => 0 }")]
    // What cannot be evaluated twice is held by both forms, in the order of C#: nothing to tell apart.
    [InlineData("Computed", false,
        "{ temp0 = Next(); temp1 = Next(); temp2 = Next(); temp3 = Next(); items[temp0] = temp2; items[temp1] = temp3; => 0 }",
        "{ part0 = Next(); part1 = Next(); temp2 = Next(); temp3 = Next(); items[part0] = temp2; items[part1] = temp3; => 0 }")]
    // An earlier target is the object a later target is a field of.
    [InlineData("ObjectWritten", true,
        "{ temp0 = other; node = temp0; node.Value = 6; => 0 }",
        "{ part0 = node; temp0 = other; node = temp0; part0.Value = 6; => 0 }")]
    // A static field is read where it is by the direct form, and the value is a call that can write it.
    [InlineData("SharedField", true,
        "{ temp0 = Next(); temp1 = new Node(); Program.shared.Value = temp0; Program.shared = temp1; => 0 }",
        "{ part0 = Program.shared; temp0 = Next(); temp1 = new Node(); part0.Value = temp0; Program.shared = temp1; => 0 }")]
    // An indexer with named arguments: the arguments are held as they are written, and passed in parameter order.
    [InlineData("Indexer", true,
        "{ temp0 = Next(); at = 4; node.set_Item(temp0, at, 40); => 0 }",
        "{ part0 = at; part1 = Next(); at = 4; node.set_Item(part1, part0, 40); => 0 }")]
    // A value that is not a tuple literal is evaluated after the parts and taken apart.
    [InlineData("FromCall", true,
        "{ temp0 = Pair(); at = temp0.Item1; items[at] = temp0.Item2; => 0 }",
        "{ part0 = at; temp0 = Pair(); at = temp0.Item1; items[part0] = temp0.Item2; => 0 }")]
    // A discard is evaluated and not written.
    [InlineData("Discard", true,
        "{ Next(); temp0 = at = 2; items[at] = temp0; => 0 }",
        "{ part0 = at; Next(); temp0 = at = 2; items[part0] = temp0; => 0 }")]
    // Nested targets are written from the left like any others.
    [InlineData("Nested", true,
        "{ at = 3; node.Value = 4; items[at] = 5; => 0 }",
        "{ part0 = at; at = 3; node.Value = 4; items[part0] = 5; => 0 }")]
    public void Every_deconstruction_into_targets_that_are_found_with_something_has_the_two_forms(string name, bool observable, string direct, string? lowered)
    {
        IRMethod method = Method(Loaded.Value, name);
        IRDeconstruction deconstruction = Assert.Single(method.Deconstructions);
        Assert.Same(deconstruction.Direct, First(method));
        Assert.Equal(direct, IRShape.Of(deconstruction.Direct));
        if (lowered == null)
        {
            Assert.Same(deconstruction.Direct, deconstruction.Lowered);
            Assert.Empty(deconstruction.Locals);
        }
        else
        {
            Assert.Equal(lowered, IRShape.Of(deconstruction.Lowered));
            Assert.All(deconstruction.Locals, local => Assert.StartsWith("part", local.Name));
            Assert.All(deconstruction.Locals, local => Assert.DoesNotContain(local, method.Locals));
        }
        Assert.Equal(observable, deconstruction.OrderCanBeObserved);
    }

    // ---- UseLowered -----------------------------------------------------------------------------

    [Fact]
    public void UseLowered_puts_the_lowered_form_in_the_body_and_adds_its_locals()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "IndexWritten");
        IRDeconstruction deconstruction = Assert.Single(method.Deconstructions);

        Assert.Equal(1, IRDeconstruction.UseLowered(method, _ => true));
        Assert.True(deconstruction.IsLowered);
        Assert.Same(deconstruction.Lowered, First(method));
        Assert.Contains(deconstruction.Locals[0], method.Locals);
        Assert.DoesNotContain(deconstruction.Direct, Nodes(method));

        Assert.Equal(0, IRDeconstruction.UseLowered(method, _ => true));
        Assert.Single(method.Locals, local => ReferenceEquals(local, deconstruction.Locals[0]));
    }

    [Fact]
    public void A_deconstruction_that_is_not_named_stays_as_it_is_with_no_local_added()
    {
        IRProgram program = Load();
        var before = program.AllMethods.Where(method => method.Deconstructions.Count > 0).ToDictionary(method => method, method => (IRShape.Of(First(method)), method.Locals.Count));
        Assert.Equal(12, before.Count);

        // Only what a program can tell apart, as the emitters choose.
        int observable = before.Keys.Count(method => method.Deconstructions[0].OrderCanBeObserved);
        Assert.Equal(8, observable);
        Assert.Equal(observable, IRDeconstruction.UseLowered(program, deconstruction => deconstruction.OrderCanBeObserved));
        foreach ((IRMethod method, (string shape, int locals)) in before)
        {
            IRDeconstruction deconstruction = method.Deconstructions[0];
            Assert.Equal(deconstruction.OrderCanBeObserved, deconstruction.IsLowered);
            if (deconstruction.IsLowered)
            {
                Assert.Same(deconstruction.Lowered, First(method));
                Assert.Equal(locals + deconstruction.Locals.Count, method.Locals.Count);
            }
            else
            {
                Assert.Equal(shape, IRShape.Of(First(method)));
                Assert.Equal(locals, method.Locals.Count);
            }
        }
    }

    [Fact]
    public void Each_kind_of_helper_is_asked_about_its_own_places_only()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "Indexer");
        Assert.Empty(method.AccessorWrites);
        Assert.Empty(method.NullTests);
        Assert.Equal(0, IRAccessorWrite.UseLowered(program, _ => true));
        Assert.Equal(0, IRNullTest.UseLowered(program, _ => true));
        Assert.Equal(0, IRWrittenOrder.UseLowered(program, _ => true));
        Assert.False(method.Deconstructions[0].IsLowered);

        // And as places of whatever kind.
        var asked = new List<IRLowering>();
        Assert.Equal(1, IRLowering.UseLowered(method, lowering => { asked.Add(lowering); return true; }));
        Assert.Equal(new IRLowering[] { method.Deconstructions[0] }, asked);
    }

    // ---- The four emitters -----------------------------------------------------------------------
    //
    // Program.Still of Tests/Apps/DeconstructionTargets has two deconstructions whose parts do
    // nothing to each other; Program.Moved has one whose first target is the index of its second.
    // Each emitter keeps the direct form for the first two, which is the code it wrote before
    // there were two forms, and takes the lowered form, with its local "part0", for the last.

    private const string App = "Apps/DeconstructionTargets";

    [Fact]
    public void The_C_emitter_takes_the_lowered_form_only_for_a_deconstruction_that_needs_it()
    {
        CCompileResult compiled = TestEnvironment.Transpile(App, COutputMode.SingleFile, BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        string[] lines = TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(compiled.Emit!.SourceFiles, file => Path.GetFileName(file) == "DeconstructionTargets.c"))).Split('\n');

        string[] Body(string function)
        {
            int start = Array.FindIndex(lines, line => !line.StartsWith(' ') && !line.EndsWith(';') && line.Contains(" " + function + "(", StringComparison.Ordinal));
            Assert.True(start >= 0 && lines[start + 1] == "{", $"The definition of {function} was not found.");
            int end = Array.IndexOf(lines, "}", start);
            return lines[(start + 2)..end].Where(line => line.Length > 0).Select(line => line.Trim()).ToArray();
        }

        string[] still = Body("Program_Still");
        Assert.Equal(
            new[]
            {
                "cs2x_int32 temp0;",
                "cs2x_int32 temp1;",
                "temp0 = at + 1;",
                "items->items[at] = 1;",
                "items->items[temp0] = 2;",
                "temp1 = items->items[at];",
                "node->Value = temp1;"
            },
            still[..7]);
        Assert.StartsWith("node->Name = ", still[7]);
        Assert.Equal(8, still.Length);
        Assert.Equal(
            new[]
            {
                "cs2x_int32 temp0;",
                "cs2x_int32 part0;",
                "part0 = at;",
                "temp0 = at + 2;",
                "at = temp0;",
                "items->items[part0] = 7;",
                "return at;"
            },
            Body("Program_Moved"));
    }

    [Fact]
    public void The_JavaScript_emitter_takes_the_lowered_form_only_for_a_deconstruction_that_needs_it()
    {
        string script = JSTestEnvironment.Script(JSTestEnvironment.Transpile(App, BuildOptions.Default));
        Assert.Equal(
            "function Program_Still(items, at, node) {\n" +
            "    var temp0, temp1;\n" +
            "    temp0 = (at | 0) + 1 | 0;\n" +
            "    items[at] = 1;\n" +
            "    items[temp0] = 2;\n" +
            "    temp1 = items[at];\n" +
            "    node.Value = temp1;\n" +
            "    node.Name = \"still\";\n" +
            "}\n",
            JSTestEnvironment.Function(script, "Program_Still"));
        Assert.Equal(
            "function Program_Moved(items, at) {\n" +
            "    var temp0, part0;\n" +
            "    part0 = at;\n" +
            "    temp0 = (at | 0) + 2 | 0;\n" +
            "    at = temp0;\n" +
            "    items[part0] = 7;\n" +
            "    return at;\n" +
            "}\n",
            JSTestEnvironment.Function(script, "Program_Moved"));
    }

    [Fact]
    public void The_Java_emitter_takes_the_lowered_form_only_for_a_deconstruction_that_needs_it()
    {
        string source = JavaTestEnvironment.Source(JavaTestEnvironment.Transpile(App, BuildOptions.Default), "program/Program.java");
        Assert.Contains(
            "    public static void Still(int[] items, int at, program.Node node) {\n" +
            "        int temp0 = 0;\n" +
            "        int temp1 = 0;\n" +
            "        temp0 = at + 1;\n" +
            "        items[at] = 1;\n" +
            "        items[temp0] = 2;\n" +
            "        temp1 = items[at];\n" +
            "        node.Value = temp1;\n" +
            "        node.Name = \"still\";\n" +
            "    }\n",
            source);
        Assert.Contains(
            "    public static int Moved(int[] items, int at) {\n" +
            "        int temp0 = 0;\n" +
            "        int part0 = 0;\n" +
            "        part0 = at;\n" +
            "        temp0 = at + 2;\n" +
            "        at = temp0;\n" +
            "        items[part0] = 7;\n" +
            "        return at;\n" +
            "    }\n",
            source);
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void The_Python_emitter_takes_the_lowered_form_only_for_a_deconstruction_that_needs_it(string platform)
    {
        string text = PythonTestEnvironment.Program(PythonTestEnvironment.Transpile(App, BuildOptions.Default, platform));
        Assert.Contains(
            "def Program_Still(items, at, node):\n" +
            "    temp0 = at + 1\n" +
            "    if temp0 > 2147483647 or temp0 < -2147483648: temp0 = (temp0 + 0x80000000 & 0xFFFFFFFF) - 0x80000000\n" +
            "    items[at] = 1\n" +
            "    items[temp0] = 2\n" +
            "    temp1 = items[at]\n" +
            "    node.Value = temp1\n" +
            "    node.Name = u\"still\"\n",
            text);
        Assert.Contains(
            "def Program_Moved(items, at):\n" +
            "    part0 = at\n" +
            "    temp0 = at + 2\n" +
            "    if temp0 > 2147483647 or temp0 < -2147483648: temp0 = (temp0 + 0x80000000 & 0xFFFFFFFF) - 0x80000000\n" +
            "    at = temp0\n" +
            "    items[part0] = 7\n" +
            "    return at\n",
            text);
    }
}

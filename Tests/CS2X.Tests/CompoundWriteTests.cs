using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Emitter.C;
using CS2X.IntermediateSyntax;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of compound assignments and of <c>++</c> and <c>--</c> with a built-in operator
/// (<c>node.Count += v;</c>, <c>items[i]++;</c>, <c>x = local++;</c>), by reading the
/// IntermediateSyntax and the code the emitters write. Nothing is run here:
/// Tests/Apps/CompoundWrites is the program every target runs against the output of .NET.
///
/// A target language that has the operator writes such a write with it. One that has not (Python
/// has no <c>++</c> and no assignment that is a value), or whose operator computes something
/// else (Java has no unsigned division), writes the read, the operation and the write itself,
/// and names the place twice. IntermediateSyntax gives every such write two forms
/// (<see cref="IRCompoundWrite"/>): the direct one, which is what the method body holds, and the
/// lowered one, a plain assignment with what the place is found with held once in locals. It
/// chooses no form; an emitter chooses, for each write. A write to a place another thread can
/// reach whose value is used is not one of these (<see cref="IRAssignedValue"/>,
/// CompoundValueTests). The tests of the first part read Tests/Lowering/CompoundWrite.cs as
/// IntermediateSyntax; those of the last part read what each emitter writes for the application.
/// </summary>
public sealed class CompoundWriteTests
{
    private static readonly string Source = Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Lowering", "CompoundWrite.cs");

    /// <summary>The program as the loader gives it, with every write in its direct form. Not for a test that chooses a form.</summary>
    private static readonly Lazy<IRProgram> Loaded = new(Load);

    private static IRProgram Load()
    {
        ProjectInfo coreLib = ProjectLoader.Load(TestEnvironment.CoreLibProject);
        ProjectInfo project = ProjectLoader.FromSources("CompoundWrite", Path.GetDirectoryName(Source)!, new[] { Source }, new[] { coreLib });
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

    private static int Reads(IRExpression expression, IRLocal local) => IRWalk.DescendantsAndSelf(expression).Count(node => node is IRLocalReference reference && reference.Local == local);

    // ---- What the loader gives ------------------------------------------------------------------

    [Theory]
    [InlineData("Local", "local += value", "local = (local + value)")]
    [InlineData("Counter", "++i", "i = (i + 1)")]
    [InlineData("Down", "--place", "place = (place - 1)")]
    [InlineData("Field", "node.Count += value", "node.Count = (node.Count + value)")]
    [InlineData("FieldUp", "++node.Count", "node.Count = (node.Count + 1)")]
    [InlineData("Static", "Node.Total *= value", "Node.Total = (Node.Total * value)")]
    [InlineData("Element", "items[index] -= value", "items[index] = (items[index] - value)")]
    [InlineData("ByReference", "place ExclusiveOr= value", "place = (place ExclusiveOr value)")]
    [InlineData("Narrow", "node.Tiny += 10", "node.Tiny = (Byte)((Int32)node.Tiny + 10)")]
    [InlineData("Shift", "node.Tiny ShiftRight= 2", "node.Tiny = (node.Tiny ShiftRight 2)")]
    [InlineData("Unsigned", "node.Unsigned Divide= by", "node.Unsigned = (node.Unsigned Divide by)")]
    [InlineData("Widened", "node.Wide += (Int64)value", "node.Wide = (node.Wide + (Int64)value)")]
    [InlineData("StructLocal", "pair.A += 3", "pair.A = (pair.A + 3)")]
    [InlineData("StructField", "node.Pair.A += 3", "node.Pair.A = (node.Pair.A + 3)")]
    [InlineData("LocalValue", "local += value", "local = (local + value)")]
    [InlineData("LocalUp", "++local", "local = (local + 1)")]
    public void A_write_to_a_place_that_is_found_with_nothing_is_one_assignment_in_the_lowered_form(string name, string direct, string lowered)
    {
        IRMethod method = Method(Loaded.Value, name);
        IRCompoundWrite write = Assert.Single(method.CompoundWrites);
        Assert.Empty(method.AssignedValues);
        Assert.True(method.HasLowerings);
        Assert.Equal(direct, IRShape.Of(Body(method)));
        Assert.Equal(lowered, IRShape.Of(write.Lowered));

        // The write is the one node, which is the direct form and what the body holds.
        Assert.Same(write.Direct, Body(method));
        Assert.Same(write, write.Direct.CompoundWrite);
        Assert.Same(write, write.Direct.Lowering);
        Assert.Same(method, write.Method);
        Assert.False(write.IsLowered);
        Assert.False(write.OrderCanBeObserved);
        Assert.Equal(write.Direct is IRIncrement, write.IsIncrement);
        Assert.Equal(name is "LocalValue" or "LocalUp", write.IsValueUsed);
        Assert.Single(Nodes(method), expression => expression.Lowering != null);

        // No local: a plain assignment to the place, which is read once inside what is stored.
        Assert.Empty(write.Locals);
        Assert.Null(write.Old);
        Assert.Same(write.Write, write.Lowered);
        IRExpression target = write.Direct is IRIncrement increment ? increment.Target : ((IRCompoundAssignment)write.Direct).Target;
        Assert.Same(target, write.Target);
        Assert.Same(target, write.Write.Target);
        Assert.NotSame(target, write.Read);
        Assert.Equal(IRShape.Of(target), IRShape.Of(write.Read));
        Assert.Single(IRWalk.DescendantsAndSelf(write.Write.Value), node => ReferenceEquals(node, write.Read));

        // The right-hand value is the same node in both forms: it is lowered once.
        if (write.Direct is IRCompoundAssignment compound) Assert.Contains(compound.Value, IRWalk.DescendantsAndSelf(write.Lowered));
    }

    [Theory]
    [InlineData("Through", "node.Next.Count += 2", "{ place0 = node.Next; => place0.Count = (place0.Count + 2) }", 1)]
    [InlineData("Found", "Find().Count += value", "{ place0 = Find(); => place0.Count = (place0.Count + value) }", 1)]
    [InlineData("ElementOfField", "++node.Items[Next()]", "{ place0 = node.Items; place1 = Next(); => place0[place1] = (place0[place1] + 1) }", 2)]
    [InlineData("Moved", "items[at] += at++", "{ place0 = at; => items[place0] = (items[place0] + at++) }", 1)]
    [InlineData("Changed", "node.Count += node = other.Count", "{ place0 = node; => place0.Count = (place0.Count + node = other.Count) }", 1)]
    [InlineData("StructElement", "--node.Pairs[index].B", "{ place0 = node.Pairs; => place0[index].B = (place0[index].B - 1) }", 1)]
    public void What_the_place_is_found_with_is_held_once_before_the_right_hand_value(string name, string direct, string lowered, int locals)
    {
        // A call, a field of another object, and a variable the right-hand value writes: each is
        // evaluated once, into a local of the lowered form, ahead of the read. A constant and a
        // variable that nothing in the write changes are written where they are used.
        IRMethod method = Method(Loaded.Value, name);
        IRCompoundWrite write = Assert.Single(method.CompoundWrites, one => !one.IsValueUsed);
        Assert.Equal(direct, IRShape.Of(Body(method)));
        Assert.Equal(lowered, IRShape.Of(write.Lowered));
        Assert.Same(write.Direct, Body(method));

        Assert.Equal(locals, write.Locals.Count);
        Assert.All(write.Locals, local => Assert.True(local.IsTemporary));
        Assert.All(write.Locals, local => Assert.DoesNotContain(local, method.Locals));
        Assert.Equal(Enumerable.Range(0, locals).Select(index => "place" + index), write.Locals.Select(local => local.Name));
        Assert.Null(write.Old);

        // Each local is filled once, in the order C# evaluates what it holds, and the write follows.
        IRSequence sequence = Assert.IsType<IRSequence>(write.Lowered);
        Assert.Equal(write.Locals, sequence.Effects.Select(effect => Assert.IsType<IRLocalReference>(Assert.IsType<IRAssignment>(effect).Target).Local));
        Assert.Same(write.Write, sequence.Value);
        Assert.Contains(write.Read, IRWalk.DescendantsAndSelf(write.Write.Value));
        Assert.Equal(IRShape.Of(write.Write.Target), IRShape.Of(write.Read));
    }

    [Theory]
    [InlineData("LocalLater", "local++", "{ old0 = local; local = (old0 + 1); => old0 }")]
    [InlineData("ParameterLater", "place--", "{ old0 = place; place = (old0 - 1); => old0 }")]
    [InlineData("StructLater", "pair.B++", "{ old0 = pair.B; pair.B = (old0 + 1); => old0 }")]
    public void A_postfix_increment_whose_value_is_used_reads_the_place_into_a_local(string name, string direct, string lowered)
    {
        IRMethod method = Method(Loaded.Value, name);
        IRCompoundWrite write = Assert.Single(method.CompoundWrites);
        Assert.Equal(direct, IRShape.Of(Body(method)));
        Assert.Equal(lowered, IRShape.Of(write.Lowered));
        Assert.True(write.IsValueUsed);
        Assert.True(write.IsIncrement);

        // "old0 = place; place = old0 + 1": the value is the local, and the new value is made from it.
        IRLocal old = Assert.Single(write.Locals);
        Assert.Same(old, write.Old);
        Assert.Equal(write.Target.Type, old.Type);
        IRSequence sequence = Assert.IsType<IRSequence>(write.Lowered);
        Assert.Equal(2, sequence.Effects.Count);
        IRAssignment hold = Assert.IsType<IRAssignment>(sequence.Effects[0]);
        Assert.Same(old, Assert.IsType<IRLocalReference>(hold.Target).Local);
        Assert.Same(write.Read, hold.Value);
        Assert.Same(write.Write, sequence.Effects[1]);
        Assert.Same(old, Assert.IsType<IRLocalReference>(sequence.Value).Local);
        Assert.Equal(1, Reads(write.Write.Value, old));
    }

    [Theory]
    [InlineData("Shared", "node.Count += 1")]
    [InlineData("Operator", "node.Money = op_Addition(node.Money, money)")]
    [InlineData("Text", "node.Name = Concat(node.Name, \"x\")")]
    public void A_value_that_is_used_from_a_place_another_thread_reaches_an_operator_of_a_type_and_a_string_are_not_these(string name, string shape)
    {
        // The first is an IRAssignedValue, whose lowered form takes the value from a local. The
        // other two are assignments of what the operator gives: the loader writes them so.
        IRMethod method = Method(Loaded.Value, name);
        Assert.Empty(method.CompoundWrites);
        Assert.Equal(shape, IRShape.Of(Body(method)));
        Assert.DoesNotContain(Nodes(method), expression => expression.Lowering is IRCompoundWrite);
        Assert.Equal(name == "Shared" ? 1 : 0, method.AssignedValues.Count);
    }

    // ---- UseLowered -----------------------------------------------------------------------------

    [Theory]
    [InlineData("Field", "node.Count = (node.Count + value)", 0)]
    [InlineData("Counter", "i = (i + 1)", 0)]
    [InlineData("Narrow", "node.Tiny = (Byte)((Int32)node.Tiny + 10)", 0)]
    [InlineData("Through", "{ place0 = node.Next; => place0.Count = (place0.Count + 2) }", 1)]
    [InlineData("ElementOfField", "{ place0 = node.Items; place1 = Next(); => place0[place1] = (place0[place1] + 1) }", 2)]
    [InlineData("LocalLater", "{ old0 = local; local = (old0 + 1); => old0 }", 1)]
    public void UseLowered_puts_the_lowered_form_in_the_body(string name, string shape, int locals)
    {
        IRProgram program = Load();
        IRMethod method = Method(program, name);
        IRCompoundWrite write = Assert.Single(method.CompoundWrites);
        int before = method.Locals.Count;

        Assert.Equal(1, IRCompoundWrite.UseLowered(method, _ => true));
        Assert.True(write.IsLowered);
        Assert.Equal(shape, IRShape.Of(Body(method)));
        Assert.Same(write.Lowered, Body(method));
        Assert.DoesNotContain(Nodes(method), expression => expression is IRCompoundAssignment or IRIncrement);
        Assert.Equal(before + locals, method.Locals.Count);
        Assert.All(write.Locals, local => Assert.Contains(local, method.Locals));

        // A second call finds nothing to do.
        Assert.Equal(0, IRCompoundWrite.UseLowered(method, _ => true));
        Assert.Equal(shape, IRShape.Of(Body(method)));
        Assert.Equal(before + locals, method.Locals.Count);
    }

    [Fact]
    public void A_write_that_is_not_named_stays_as_it_is_with_no_local_added()
    {
        IRProgram program = Load();
        var methods = program.AllMethods.Where(method => method.DeclaringType.Name == "Program" && method.CompoundWrites.Count > 0).ToList();
        var before = methods.ToDictionary(method => method, method => (string.Join("; ", Nodes(method).Select(IRShape.Of)), method.Locals.Count));
        Assert.Equal(27, before.Count);

        var asked = new List<IRCompoundWrite>();
        Assert.Equal(0, IRCompoundWrite.UseLowered(program, write => { asked.Add(write); return false; }));

        // Every one was asked about, once.
        var all = program.AllMethods.SelectMany(method => method.CompoundWrites).ToList();
        Assert.Equal(all.Count, asked.Count);
        Assert.All(all, write => Assert.Single(asked, one => ReferenceEquals(one, write)));
        Assert.Equal(31, all.Count(write => write.Method.DeclaringType.Name == "Program"));
        foreach ((IRMethod method, (string shape, int locals)) in before)
        {
            Assert.Equal(shape, string.Join("; ", Nodes(method).Select(IRShape.Of)));
            Assert.Equal(locals, method.Locals.Count);
            Assert.All(method.CompoundWrites, write => Assert.False(write.IsLowered));
        }

        // The other kinds of helper do not name it either.
        Assert.Equal(0, IRAccessorWrite.UseLowered(program, _ => true));
        Assert.Equal(0, IRWrittenOrder.UseLowered(program, _ => true));
        Assert.Equal(0, IRDeconstruction.UseLowered(program, _ => true));
        Assert.Equal(0, IRNullTest.UseLowered(program, _ => true));
        IRAssignedValue.UseLowered(program, _ => true);
        Assert.All(asked, write => Assert.False(write.IsLowered));
    }

    [Theory]
    [InlineData(false, false, "items[at++] += at++")]
    [InlineData(true, false, "{ place0 = at++; => items[place0] = (items[place0] + at++) }")]
    [InlineData(false, true, "items[{ old0 = at; at = (old0 + 1); => old0 }] += { old1 = at; at = (old1 + 1); => old1 }")]
    [InlineData(true, true, "{ place0 = { old0 = at; at = (old0 + 1); => old0 }; => items[place0] = (items[place0] + { old1 = at; at = (old1 + 1); => old1 }) }")]
    public void A_write_and_the_writes_inside_it_are_chosen_apart(bool outer, bool inner, string shape)
    {
        // "items[at++] += at++;": the index and the right-hand value are writes of their own.
        IRProgram program = Load();
        IRMethod method = Method(program, "Inside");
        Assert.Equal(3, method.CompoundWrites.Count);
        IRCompoundWrite statement = Assert.Single(method.CompoundWrites, write => !write.IsValueUsed);
        Assert.Same(statement.Direct, Body(method));

        int count = IRCompoundWrite.UseLowered(method, write => ReferenceEquals(write, statement) ? outer : inner);
        Assert.Equal((outer ? 1 : 0) + (inner ? 2 : 0), count);
        Assert.Equal(shape, IRShape.Of(Body(method)));
        foreach (IRLocalReference reference in Nodes(method).OfType<IRLocalReference>()) Assert.Contains(reference.Local, method.Locals);
    }

    [Fact]
    public void With_every_lowered_form_taken_no_compound_assignment_or_increment_is_left_in_a_body()
    {
        IRProgram program = Load();
        var writes = program.AllMethods.SelectMany(method => method.CompoundWrites).ToList();
        Assert.Equal(writes.Count, IRLowering.UseLowered(program, lowering => lowering is IRCompoundWrite));
        IRAssignedValue.UseLowered(program, _ => true);

        foreach (IRMethod method in program.AllMethods)
        {
            List<IRExpression> nodes = Nodes(method);
            Assert.DoesNotContain(nodes, expression => expression is IRCompoundAssignment or IRIncrement);
            foreach (IRCompoundWrite write in method.CompoundWrites)
            {
                Assert.True(write.IsLowered);
                Assert.Contains(write.Lowered, nodes);
                Assert.All(write.Locals, local => Assert.Contains(local, method.Locals));
            }
        }
        Assert.Equal(0, IRCompoundWrite.UseLowered(program, _ => true));
    }

    // ---- The four emitters -----------------------------------------------------------------------
    //
    // Holder.Step of Tests/Apps/CompoundWrites is "Number += by; Wide -= by; Tiny++; Pair.A *= 2;
    // Auto += by;" and Program.Bump "place += by; place++; place <<= 1;" on a by-reference
    // parameter. C, Java and JavaScript keep the direct form: C and Java have the operators, and
    // the JavaScript emitter writes the place twice itself, with what its own checks and its
    // 64-bit numbers need. Java takes the lowered form where it has no operator that computes
    // what C# does, and Python, which has no "++" and no assignment that is a value, everywhere
    // but for the statements Python has on a variable ("+=" and the like, and "+= 1" for "++").

    private const string App = "Apps/CompoundWrites";

    private static string[] CBody(string function)
    {
        CCompileResult compiled = TestEnvironment.Transpile(App, COutputMode.SingleFile, BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        string[] lines = TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(compiled.Emit!.SourceFiles, source => Path.GetFileName(source) == "CompoundWrites.c"))).Split('\n');
        int start = Array.FindIndex(lines, line => !line.StartsWith(' ') && !line.EndsWith(';') && line.Contains(" " + function + "(", StringComparison.Ordinal));
        Assert.True(start >= 0 && lines[start + 1] == "{", $"The definition of {function} was not found.");
        int end = Array.IndexOf(lines, "}", start);
        return lines[(start + 2)..end].Where(line => line.Length > 0).Select(line => line.Trim()).ToArray();
    }

    [Fact]
    public void The_C_emitter_keeps_the_direct_form()
    {
        Assert.Equal(
            new[]
            {
                "self->Number += by;",
                "self->Wide -= by;",
                "self->Tiny++;",
                "self->Pair.A *= 2;",
                "self->Auto += by;"
            },
            CBody("Holder_Step"));
        Assert.Equal(new[] { "(*place) += by;", "(*place)++;", "(*place) <<= 1;" }, CBody("Program_Bump"));

        // No local of a lowered form anywhere in the program.
        CCompileResult compiled = TestEnvironment.Transpile(App, COutputMode.SingleFile, BuildOptions.Default);
        string text = File.ReadAllText(Assert.Single(compiled.Emit!.SourceFiles, source => Path.GetFileName(source) == "CompoundWrites.c"));
        Assert.DoesNotContain(" place0", text);
        Assert.DoesNotContain(" old0", text);
    }

    [Fact]
    public void The_JavaScript_emitter_keeps_the_direct_form()
    {
        string script = JSTestEnvironment.Script(JSTestEnvironment.Transpile(App, BuildOptions.Default));
        Assert.Equal(
            "function Program_Bump(place$o, place$k, by) {\n" +
            "    place$o[place$k] = ((place$o[place$k] | 0) + (by | 0)) | 0;\n" +
            "    place$o[place$k] = ((place$o[place$k] | 0) + 1) | 0;\n" +
            "    place$o[place$k] <<= 1;\n" +
            "}\n",
            JSTestEnvironment.Function(script, "Program_Bump"));
        Assert.DoesNotContain("place0", script);
        Assert.DoesNotContain("old0", script);
    }

    [Fact]
    public void The_Java_emitter_takes_the_lowered_form_only_where_Java_has_no_operator_for_it()
    {
        var compiled = JavaTestEnvironment.Transpile(App, BuildOptions.Default);
        Assert.Contains(
            "    public void Step(int by) {\n" +
            "        this.Number += by;\n" +
            "        this.Wide -= by;\n" +
            "        this.Tiny++;\n" +
            "        this.Pair.A *= 2;\n" +
            "        this.Auto += by;\n" +
            "    }\n",
            JavaTestEnvironment.Source(compiled, "program/Holder.java"));

        string source = JavaTestEnvironment.Source(compiled, "program/Program.java");
        Assert.Contains(
            "    public static void Bump(cs2x.runtime.RefInt place, int by) {\n" +
            "        place.v += by;\n" +
            "        place.v++;\n" +
            "        place.v <<= 1;\n" +
            "    }\n",
            source);

        // A division and a remainder of unsigned numbers are methods in Java, and a byte of C#
        // is a signed byte there: the plain assignment of the lowered form.
        Assert.Contains("        big = java.lang.Integer.divideUnsigned(big, 3);\n", source);
        Assert.Contains("        bigRest = java.lang.Integer.remainderUnsigned(bigRest, 7);\n", source);
        Assert.Contains("        most = java.lang.Long.divideUnsigned(most, 7);\n", source);
        Assert.Contains("        part = (byte) ((part & 0xFF) >> 2);\n", source);
        Assert.Contains("        quarter = (byte) ((quarter & 0xFF) / 4);\n", source);
        Assert.Contains("        tail = (byte) ((tail & 0xFF) % 7);\n", source);

        // Where Java has the operator the direct form stays, for these types as well.
        Assert.Contains("        bigDown >>>= 3;\n", source);
        Assert.Contains("        lowBy /= 3;\n", source);
        Assert.Contains("        unsigned += 500000000;\n", source);
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void The_Python_emitter_keeps_the_statement_of_Python_on_a_variable_and_takes_the_lowered_form_elsewhere(string platform)
    {
        string text = PythonTestEnvironment.Program(PythonTestEnvironment.Transpile(App, BuildOptions.Default, platform));

        // A field of an object, an element and a "ref" parameter are the lowered form, one assignment each: "+=" is
        // slower there in Python. The object of a struct in a field is taken once.
        Assert.Contains(
            "def Holder_Step(self, by):\n" +
            "    self.Number = self.Number + by\n" +
            "    self.Wide = self.Wide - by\n" +
            "    self.Tiny = self.Tiny + 1\n" +
            "    _t1 = self.Pair\n" +
            "    _t1.A = _t1.A * 2\n" +
            "    self.Auto = self.Auto + by\n",
            text);
        Assert.Contains(
            "def Program_Bump(place, by):\n" +
            "    place[0] = place[0] + by\n" +
            "    place[0] = place[0] + 1\n" +
            "    place[0] = place[0] << 1\n",
            text);

        // What the place is found with, once, in the locals of the lowered form.
        Assert.Contains(
            "    place17 = Program_Next()\n" +
            "    items[place17] = items[place17] + (Program_Next() * 10)\n",
            text);
        Assert.Contains(
            "    place20 = Program_Pick(holder, u\"h\").Items\n" +
            "    place21 = Program_Say(u\"at\", 5)\n" +
            "    place20[place21] = place20[place21] + Program_Say(u\"by\", 2)\n",
            text);

        // The object of a struct that is an element is taken where the array and the index are found.
        Assert.Contains(
            "    _t7 = Program_Pick(holder, u\"i\").Pairs[Program_Say(u\"pair\", 0)]\n" +
            "    _t7.A = _t7.A - 1\n",
            text);

        // "sum += items[k++]" in a loop: the value of "k++" is the local of the lowered form.
        Assert.Contains(
            "    while k < len(items):\n" +
            "        old4 = k\n" +
            "        k = old4 + 1\n" +
            "        sum_2 += items[old4]\n",
            text);

        // "steps++;" and "i++" of a "for" on a whole number that is a variable: Python's own "+= 1".
        Assert.Contains("        steps += 1\n", text);
        Assert.Contains("    counter += 1\n", text);
        Assert.Contains("    counter -= 1\n", text);
    }
}

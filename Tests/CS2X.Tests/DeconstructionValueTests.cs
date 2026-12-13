using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Emitter.C;
using CS2X.IntermediateSyntax;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of deconstructions whose value is used (<c>x = (a, b) = t;</c>), by reading the
/// IntermediateSyntax of Tests/Lowering/DeconstructionValue.cs. Nothing is run here:
/// Tests/Apps/DeconstructionValues is the program every target runs against the output of .NET.
///
/// In C# the value of a deconstruction is a tuple of the values that were written, with the
/// types of the targets. IntermediateSyntax holds every value until the writes are done and
/// then makes that tuple from what it holds: no target is read again. That is the same in the
/// one form of a deconstruction into variables and in both forms of one into targets that are
/// found with something (<see cref="IRDeconstruction"/>, DeconstructionTests): the value adds
/// no choice, and no emitter is asked anything for it.
/// </summary>
public sealed class DeconstructionValueTests
{
    private static readonly string Source = Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Lowering", "DeconstructionValue.cs");

    private static readonly Lazy<IRProgram> Loaded = new(Load);

    private static IRProgram Load()
    {
        ProjectInfo coreLib = ProjectLoader.Load(TestEnvironment.CoreLibProject);
        ProjectInfo project = ProjectLoader.FromSources("DeconstructionValue", Path.GetDirectoryName(Source)!, new[] { Source }, new[] { coreLib });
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

    [Theory]
    // Constants are written and are the value.
    [InlineData("Constants", "{ a = 1; b = 2; temp0.Item1 = 1; temp0.Item2 = 2; => temp0 }")]
    // The values are held before the first write, as they are without a value, and read again for it.
    [InlineData("Swap", "{ temp0 = b; temp1 = a; a = temp0; b = temp1; temp2.Item1 = temp0; temp2.Item2 = temp1; => temp2 }")]
    // A tuple that is taken apart is held once; its elements are written and are the value.
    [InlineData("FromCall", "{ temp0 = Both(); a = temp0.Item1; b = temp0.Item2; temp1.Item1 = temp0.Item1; temp1.Item2 = temp0.Item2; => temp1 }")]
    [InlineData("FromTuple", "{ temp0 = pair; a = temp0.Item1; b = temp0.Item2; temp1.Item1 = temp0.Item1; temp1.Item2 = temp0.Item2; => temp1 }")]
    // The value has the types of the targets: what is held is the converted value.
    [InlineData("Widened", "{ temp0 = (Int64)c; a = temp0; b = 2; temp1.Item1 = temp0; temp1.Item2 = 2; => temp1 }")]
    // A box is made once: the object that is written is the one in the value.
    [InlineData("Boxed", "{ temp0 = pair; temp1 = (Object)temp0.Item1; a = temp1; b = temp0.Item2; temp2.Item1 = temp1; temp2.Item2 = temp0.Item2; => temp2 }")]
    // The value of a discard is part of the value.
    [InlineData("Discard", "{ temp0 = Next(); b = 2; temp1.Item1 = temp0; temp1.Item2 = 2; => temp1 }")]
    [InlineData("Discards", "{ temp0 = Both(); temp1.Item1 = temp0.Item1; temp1.Item2 = temp0.Item2; => temp1 }")]
    // Nested targets give a nested tuple.
    [InlineData("InNested", "{ temp0 = Nested(); a = temp0.Item1; b = temp0.Item2.Item1; c = temp0.Item2.Item2; temp1.Item1 = temp0.Item2.Item1; temp1.Item2 = temp0.Item2.Item2; temp2.Item1 = temp0.Item1; temp2.Item2 = temp1; => temp2 }")]
    // The value of one deconstruction is what the next one takes apart.
    [InlineData("Chain", "{ c = 5; d = 6; temp0.Item1 = 5; temp0.Item2 = 6; a = temp0.Item1; b = temp0.Item2; temp1.Item1 = temp0.Item1; temp1.Item2 = temp0.Item2; => temp1 }")]
    public void The_value_of_a_deconstruction_into_variables_is_the_tuple_of_what_was_written_in_one_form(string name, string shape)
    {
        IRMethod method = Method(Loaded.Value, name);
        IRExpression body = Body(method);
        Assert.Equal(shape, IRShape.Of(body));

        // A tuple of the type the method returns, in a temporary of the method.
        IRSequence sequence = Assert.IsType<IRSequence>(body);
        IRLocal tuple = Assert.IsType<IRLocalReference>(sequence.Value).Local;
        Assert.Same(method.ReturnType, tuple.Type);
        Assert.Contains(tuple, method.Locals);

        Assert.Empty(method.Deconstructions);
        Assert.False(method.HasLowerings);
        Assert.DoesNotContain(IRWalk.AllExpressions(method.Body), expression => expression.Lowering != null);
    }

    [Fact]
    public void A_deconstruction_whose_value_nothing_uses_makes_no_tuple()
    {
        IRMethod method = Method(Loaded.Value, "Statement");
        Assert.Equal("{ temp0 = b; temp1 = a; a = temp0; b = temp1; => 0 }", IRShape.Of(Body(method)));
        Assert.DoesNotContain(method.Locals, local => local.Type.Kind == IRTypeKind.Struct);
    }

    [Theory]
    [InlineData("Field", false,
        "{ node.Value = 1; a = 2; temp0.Item1 = 1; temp0.Item2 = 2; => temp0 }",
        "{ node.Value = 1; a = 2; temp0.Item1 = 1; temp0.Item2 = 2; => temp0 }")]
    // "(at, items[at]) = (2, 7)": the lowered form finds the element before "at" is written. The value is the same.
    [InlineData("Element", true,
        "{ at = 2; items[at] = 7; temp0.Item1 = 2; temp0.Item2 = 7; => temp0 }",
        "{ part0 = at; at = 2; items[part0] = 7; temp0.Item1 = 2; temp0.Item2 = 7; => temp0 }")]
    // A set accessor is called with the value; the property is not read for the value of the deconstruction.
    [InlineData("Property", false,
        "{ temp0 = Next(); node.set_Total(temp0); a = 2; temp1.Item1 = temp0; temp1.Item2 = 2; => temp1 }",
        "{ temp0 = Next(); node.set_Total(temp0); a = 2; temp1.Item1 = temp0; temp1.Item2 = 2; => temp1 }")]
    public void Both_forms_of_a_deconstruction_into_other_targets_end_with_the_same_tuple(string name, bool observable, string direct, string lowered)
    {
        IRProgram program = Load();
        IRMethod method = Method(program, name);
        IRDeconstruction deconstruction = Assert.Single(method.Deconstructions);
        Assert.Same(deconstruction.Direct, Body(method));
        Assert.Equal(direct, IRShape.Of(deconstruction.Direct));
        Assert.Equal(lowered, IRShape.Of(deconstruction.Lowered));
        Assert.Equal(observable, deconstruction.OrderCanBeObserved);
        Assert.Same(method.ReturnType, deconstruction.Direct.Type);
        Assert.Same(method.ReturnType, deconstruction.Lowered.Type);

        // The tuple is one temporary of the method, whichever form is taken, and is not one of the locals of the lowered form.
        IRLocal tuple = Assert.IsType<IRLocalReference>(Assert.IsType<IRSequence>(deconstruction.Direct).Value).Local;
        Assert.Same(tuple, Assert.IsType<IRLocalReference>(Assert.IsType<IRSequence>(deconstruction.Lowered).Value).Local);
        Assert.Contains(tuple, method.Locals);
        Assert.DoesNotContain(tuple, deconstruction.Locals);

        // Where nothing has to be held to find the targets, the lowered form is the direct one.
        Assert.Equal(direct == lowered, ReferenceEquals(deconstruction.Direct, deconstruction.Lowered));
        Assert.Equal(direct == lowered ? 0 : 1, IRDeconstruction.UseLowered(method, _ => true));
        Assert.Equal(lowered, IRShape.Of(Body(method)));
        foreach (IRLocalReference reference in IRWalk.AllExpressions(method.Body).OfType<IRLocalReference>()) Assert.Contains(reference.Local, method.Locals);
    }

    [Fact]
    public void No_target_is_read_for_the_value()
    {
        // Nothing reads a field, an element or a property of what is written: the only reads of
        // "node" and "items" are those that find the targets.
        foreach (string name in new[] { "Field", "Element", "Property" })
        {
            IRMethod method = Method(Loaded.Value, name);
            IRDeconstruction deconstruction = Assert.Single(method.Deconstructions);
            foreach (IRExpression form in new[] { deconstruction.Direct, deconstruction.Lowered })
            {
                IRSequence sequence = Assert.IsType<IRSequence>(form);
                var made = sequence.Effects.OfType<IRAssignment>().Where(effect => effect.Target is IRFieldAccess { Field.Name: "Item1" or "Item2", Instance: IRLocalReference }).ToList();
                Assert.Equal(2, made.Count);
                Assert.All(made, effect => Assert.True(effect.Value is IRLiteral or IRLocalReference { Local.IsTemporary: true }, IRShape.Of(effect)));
                Assert.DoesNotContain(IRWalk.DescendantsAndSelf(form), node => node is IRCall { Method.Name: "get_Total" });
            }
        }
    }
}
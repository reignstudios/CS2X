using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Emitter.C;
using CS2X.IntermediateSyntax;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of <see cref="IRAnalysis.IsUnchangedBy(IRExpression, IRExpression)"/>: whether a later
/// part of an expression can change what an earlier part gives. It is the question behind
/// "operand order when one operand changes what another reads", and the loader and every emitter
/// ask it here: the lowered forms hold a part in a local only where the answer is no, and an
/// emitter moves an earlier operand in front of a statement only then. Nothing is run:
/// Tests/Apps/EvaluationOrder and Tests/Apps/OperandOrder are the programs every target runs.
/// </summary>
public sealed class UnchangedByTests
{
    private static readonly string Source = Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Lowering", "Unchanged.cs");

    private static readonly Lazy<IRProgram> Loaded = new(Load);

    private static IRProgram Load()
    {
        ProjectInfo coreLib = ProjectLoader.Load(TestEnvironment.CoreLibProject);
        ProjectInfo project = ProjectLoader.FromSources("Unchanged", Path.GetDirectoryName(Source)!, new[] { Source }, new[] { coreLib });
        FrontEndResult result = FrontEnd.Load(project, CCompiler.Analyzers?.Invoke());
        Assert.True(result.Success, "Loading failed:\n" + string.Join("\n", result.Diagnostics));
        Assert.Empty(result.Errors);
        return result.Program!;
    }

    /// <summary>The outermost call of Two, Three, Take or Describe in a method: the one the test asks about.</summary>
    private static IRCall Call(string type, string name)
    {
        IRMethod method = Assert.Single(Loaded.Value.AllMethods, method => method.Name == name && method.DeclaringType.Name == type);
        return IRWalk.AllExpressions(method.Body).OfType<IRCall>()
            .Last(call => call.Method.Name is "Two" or "Three" or "Take" or "Describe" && call.Arguments.Count >= 2 && !IsArgument(method, call));
    }

    private static bool IsArgument(IRMethod method, IRCall inner)
    {
        return IRWalk.AllExpressions(method.Body).OfType<IRCall>().Any(call => call != inner && call.Arguments.Any(argument => IRWalk.DescendantsAndSelf(argument).Contains(inner)));
    }

    [Theory]
    [InlineData("Literal", true)]
    [InlineData("Default", true)]
    [InlineData("Local", true)]
    [InlineData("LocalAssigned", false)]
    [InlineData("LocalCompound", false)]
    [InlineData("LocalUp", false)]
    [InlineData("LocalByRef", false)]
    [InlineData("LocalOut", false)]
    [InlineData("LocalDeep", false)]
    [InlineData("Parameter", true)]
    [InlineData("ParameterAssigned", false)]
    [InlineData("ByReference", false)]
    [InlineData("Field", false)]
    [InlineData("Element", false)]
    [InlineData("Converted", true)]
    [InlineData("ConvertedAssigned", false)]
    [InlineData("StructRead", true)]
    [InlineData("StructMethod", false)]
    [InlineData("StructField", false)]
    [InlineData("FieldOfLocal", false)]
    public void A_part_is_unchanged_by_a_later_one_that_does_not_write_its_variable(string name, bool unchanged)
    {
        IRCall call = Call("Program", name);
        Assert.Equal(unchanged, IRAnalysis.IsUnchangedBy(call.Arguments[0], call.Arguments[1]));
        Assert.Equal(unchanged, IRAnalysis.IsUnchangedBy(call.Arguments[0], new[] { call.Arguments[1] }));
    }

    [Theory]
    [InlineData("LocalLater", false)]
    [InlineData("LocalNotLater", true)]
    public void Every_later_part_is_asked(string name, bool unchanged)
    {
        IRCall call = Call("Program", name);
        Assert.True(IRAnalysis.IsUnchangedBy(call.Arguments[0], call.Arguments[1]));
        Assert.Equal(unchanged, IRAnalysis.IsUnchangedBy(call.Arguments[0], call.Arguments.Skip(1).ToList()));
        Assert.True(IRAnalysis.IsUnchangedBy(call.Arguments[0], Array.Empty<IRExpression>()));
    }

    [Fact]
    public void An_upcast_of_a_variable_is_the_variable()
    {
        IRCall call = Call("Program", "Upcast");
        IRCast cast = Assert.IsType<IRCast>(call.Arguments[0]);
        Assert.Equal(IRCastKind.Upcast, cast.Kind);
        Assert.True(IRAnalysis.IsUnchangedBy(cast, call.Arguments[1]));
    }

    [Fact]
    public void This_of_a_class_is_a_reference_and_this_of_a_struct_is_storage_of_the_caller()
    {
        // "Weigh(this)" in a class: nothing changes which object "this" is.
        IRCall inClass = IRWalk.AllExpressions(Assert.Single(Loaded.Value.AllMethods, method => method.Name == "Self" && method.DeclaringType.Name == "Node").Body)
            .OfType<IRCall>().Single(call => call.Method.Name == "Weigh");
        Assert.IsType<IRThis>(inClass.Arguments[0]);
        Assert.True(IRAnalysis.IsUnchangedBy(inClass.Arguments[0], inClass.Arguments[0]));

        // "Take(this, other)" in a struct: what "this" holds can be written through another name for it.
        IRCall inStruct = IRWalk.AllExpressions(Assert.Single(Loaded.Value.AllMethods, method => method.Name == "Self" && method.DeclaringType.Name == "Counter").Body)
            .OfType<IRCall>().Single(call => call.Method.Name == "Take");
        Assert.IsType<IRThis>(inStruct.Arguments[0]);
        Assert.False(IRAnalysis.IsUnchangedBy(inStruct.Arguments[0], inStruct.Arguments[1]));
        Assert.False(IRAnalysis.IsUnchangedBy(inStruct.Arguments[0], new[] { inStruct.Arguments[1] }));
    }

    [Fact]
    public void The_question_is_about_the_value_and_not_about_side_effects()
    {
        // "Two(a, a + Other())": the call changes a field, and no local of the method.
        IRCall call = Call("Program", "Local");
        Assert.True(IRAnalysis.HasSideEffects(call.Arguments[1]));
        Assert.True(IRAnalysis.IsUnchangedBy(call.Arguments[0], call.Arguments[1]));

        // "Two(_field, Other())": a field can be changed by a call, whatever the call is.
        call = Call("Program", "Field");
        Assert.True(IRAnalysis.IsRepeatable(call.Arguments[0]));
        Assert.False(IRAnalysis.IsUnchangedBy(call.Arguments[0], call.Arguments[1]));
    }
}

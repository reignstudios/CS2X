using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Emitter.C;
using CS2X.IntermediateSyntax;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of object initializers inside object initializers (<c>new Outer { Inner = { A = 1 } }</c>),
/// by reading the IntermediateSyntax of Tests/Lowering/NestedInitializer.cs. Nothing is run here:
/// Tests/Apps/NestedInitializers is the program every target runs against the output of .NET.
///
/// A nested initializer writes the members of the object a member already holds, and C# reads
/// that member again for every one of them. IntermediateSyntax takes it apart into those reads
/// and writes on the temporary that holds the new object, in the order they are written. That is
/// one form, which every emitter can write as it stands: no emitter is asked anything.
/// </summary>
public sealed class NestedInitializerTests
{
    private static readonly string Source = Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Lowering", "NestedInitializer.cs");

    private static readonly Lazy<IRProgram> Loaded = new(Load);

    private static IRProgram Load()
    {
        ProjectInfo coreLib = ProjectLoader.Load(TestEnvironment.CoreLibProject);
        ProjectInfo project = ProjectLoader.FromSources("NestedInitializer", Path.GetDirectoryName(Source)!, new[] { Source }, new[] { coreLib });
        FrontEndResult result = FrontEnd.Load(project, CCompiler.Analyzers?.Invoke());
        Assert.True(result.Success, "Loading failed:\n" + string.Join("\n", result.Diagnostics));
        Assert.Empty(result.Errors);
        return result.Program!;
    }

    [Theory]
    // A field is read where it is.
    [InlineData("InField", "{ temp0 = new Outer(); temp0.Field.A = 1; temp0.Field.B = Next(); => temp0 }")]
    // A property with a get accessor is read by a call for every member, as C# does.
    [InlineData("InProperty", "{ temp0 = new Outer(); temp0.get_Logged().A = 1; temp0.get_Logged().B = 2; => temp0 }")]
    // The arguments of an indexer are evaluated once, the indexer is read for every member.
    [InlineData("InIndexer", "{ temp0 = new Outer(); temp1 = Next(); temp0.get_Item(temp1).A = 1; temp0.get_Item(temp1).B = 2; => temp0 }")]
    // A new object inside a nested initializer, and a nested initializer inside a nested one.
    [InlineData("TwoLevels", "{ temp0 = new Outer(); temp0.Field.Deep = { temp1 = new Inner(); temp1.A = 1; => temp1 }; temp0.get_Logged().Deep.B = 2; => temp0 }")]
    public void A_nested_initializer_is_the_writes_of_its_members_in_one_form(string name, string shape)
    {
        IRMethod method = Assert.Single(Loaded.Value.AllMethods, candidate => candidate.Name == name && candidate.DeclaringType.Name == "Program");
        Assert.Equal(shape, IRShape.Of(Assert.IsType<IRReturn>(Assert.Single(method.Body!.Statements)).Value!));
        Assert.False(method.HasLowerings);
        Assert.DoesNotContain(IRWalk.AllExpressions(method.Body), expression => expression.Lowering != null);
    }
}

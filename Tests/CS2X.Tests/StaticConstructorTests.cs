using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Emitter.C;
using CS2X.IntermediateSyntax;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The order in which a program runs its static constructors (IRStartup), read from the
/// IntermediateSyntax of Tests/Lowering/StaticOrder.cs. Nothing is run here: the programs that
/// every target runs are Tests/Runtime/StaticConstructorOrder and the test applications.
///
/// Every static constructor runs once when the program starts, before Main, in one order for
/// every target. The loader computes it (IRProgram.StaticConstructorOrder) and the emitters
/// write the calls in that order: JSTargetTests, JavaTargetTests, PythonTargetTests and
/// ThreadEmitTests show what each writes.
/// </summary>
public sealed class StaticConstructorTests
{
    private static readonly string Folder = Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Lowering");

    private static readonly Lazy<IRProgram> Loaded = new(Load);

    private static IRProgram Load()
    {
        // The second file is listed first: the order of the files is the order of their paths, not of the list.
        string[] sources = { Path.Combine(Folder, "StaticOrderSecond.cs"), Path.Combine(Folder, "StaticOrder.cs") };
        ProjectInfo coreLib = ProjectLoader.Load(TestEnvironment.CoreLibProject);
        ProjectInfo project = ProjectLoader.FromSources("StaticOrder", Folder, sources, new[] { coreLib });
        FrontEndResult result = FrontEnd.Load(project, CCompiler.Analyzers?.Invoke());
        Assert.True(result.Success, "Loading failed:\n" + string.Join("\n", result.Diagnostics));
        Assert.Empty(result.Errors);
        return result.Program!;
    }

    /// <summary>The types of the test program in the order their static constructors run; those of the core library come before them.</summary>
    private static List<string> Order()
    {
        IRProgram program = Loaded.Value;
        return program.StaticConstructorOrder.Where(type => !type.FullName.StartsWith("System.", StringComparison.Ordinal) && !type.FullName.StartsWith("CS2X.", StringComparison.Ordinal))
            .Select(type => type.FullName).ToList();
    }

    private static void AssertBefore(string first, string second)
    {
        List<string> order = Order();
        Assert.Contains(first, order);
        Assert.Contains(second, order);
        Assert.True(order.IndexOf(first) < order.IndexOf(second), $"{first} must run before {second}: {string.Join(", ", order)}");
    }

    [Fact]
    public void The_order_is_the_documented_one()
    {
        Assert.Equal(
            new[]
            {
                "Plain", "Later", "Needs", "Deep", "ViaCall", "Sides", "ViaVirtual", "Target", "ViaDelegate", "Right", "Left",
                "Cell<System.Int32>", "Cell<System.String>", "Made", "ViaNew", "Unused", "Zero"
            },
            Order());
    }

    [Fact]
    public void Types_run_in_the_order_they_are_declared_whatever_Main_uses_first()
    {
        // Main uses them in the opposite order.
        AssertBefore("Plain", "Later");
        AssertBefore("Later", "Deep");
        AssertBefore("Deep", "Sides");
        AssertBefore("Sides", "Target");
        AssertBefore("Made", "Unused");
    }

    [Fact]
    public void The_files_of_a_project_are_taken_by_path()
    {
        Assert.Equal("Zero", Order()[^1]);
    }

    [Theory]
    [InlineData("Later", "Needs")]            // a static field
    [InlineData("Deep", "ViaCall")]           // through a method of another type
    [InlineData("Sides", "ViaVirtual")]       // through an override of a virtual method
    [InlineData("Target", "ViaDelegate")]     // a delegate of a static method
    [InlineData("Made", "ViaNew")]            // a new object
    public void A_type_that_a_static_constructor_uses_runs_before_it(string used, string user)
    {
        AssertBefore(used, user);
    }

    [Fact]
    public void In_a_circle_the_type_declared_first_runs_last()
    {
        AssertBefore("Right", "Left");
    }

    [Fact]
    public void The_types_made_from_a_generic_type_run_in_the_order_of_their_names()
    {
        // Main makes Cell<string> first.
        AssertBefore("Cell<System.Int32>", "Cell<System.String>");
    }

    [Fact]
    public void A_type_with_constants_only_and_a_type_without_statics_have_nothing_to_run()
    {
        IRProgram program = Loaded.Value;
        foreach (string name in new[] { "Constant", "Helper", "Square", "Program" })
        {
            IRType type = Assert.Single(program.Types, type => type.FullName == name);
            Assert.False(IRStartup.HasStaticConstructor(type));
            Assert.DoesNotContain(type, program.StaticConstructorOrder);
        }
    }

    [Fact]
    public void Every_type_with_a_static_constructor_runs_once_also_one_the_program_never_uses_when_it_runs()
    {
        IRProgram program = Loaded.Value;
        Assert.Equal(program.Types.Where(IRStartup.HasStaticConstructor).OrderBy(type => type.FullName, StringComparer.Ordinal),
            program.StaticConstructorOrder.OrderBy(type => type.FullName, StringComparer.Ordinal));
        Assert.Equal(program.StaticConstructorOrder.Count, program.StaticConstructorOrder.Distinct().Count());
        Assert.Contains("Unused", Order());
    }

    [Fact]
    public void The_types_of_the_core_library_run_before_those_of_the_program()
    {
        IRProgram program = Loaded.Value;
        List<IRType> order = program.StaticConstructorOrder;
        int firstOfProgram = order.FindIndex(type => type.FullName == "Plain");
        Assert.All(order.Take(firstOfProgram), type => Assert.True(type.FullName.StartsWith("System.", StringComparison.Ordinal) || type.FullName.StartsWith("CS2X.", StringComparison.Ordinal), type.FullName));
        Assert.All(order.Skip(firstOfProgram), type => Assert.False(type.FullName.StartsWith("System.", StringComparison.Ordinal), type.FullName));
    }

    [Fact]
    public void A_static_field_is_read_as_it_is_written_and_no_expression_runs_a_static_constructor()
    {
        // Nothing can run between the operands of an expression that reads a static field, so its order needs no lowering.
        IRProgram program = Loaded.Value;
        IRMethod main = Assert.Single(program.AllMethods, method => method.Name == "Main" && method.DeclaringType.FullName == "Program");
        // (What it has in two forms are its compound assignments, which are not a matter of order: IRCompoundWrite.)
        Assert.All(IRWalk.AllExpressions(main.Body), expression => Assert.True(expression.Lowering is null or IRCompoundWrite));
    }
}
using System.Text.RegularExpressions;
using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Emitter.C;
using CS2X.Emitter.Java;
using CS2X.Emitter.JS;
using CS2X.Emitter.Python;
using CS2X.IntermediateSyntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of nullable types, by reading the IntermediateSyntax and the code the emitters write.
/// Nothing is run here: Tests/Apps/Nullables is the program every target runs against the output
/// of .NET.
///
/// A nullable value type (<c>int?</c>) is a boxing type: null is no value, and a value is the box
/// of the target, the one <c>object o = 5;</c> makes. IntermediateSyntax has no type for it. The
/// loader gives it the type <c>object</c> and writes every use with the nodes that existed before:
/// a boxing, an unboxing, a test for null, a conditional. No emitter knows a nullable type.
///
/// A nullable reference type (<c>string?</c>) does not exist in CS2X, and a program that asks for
/// one is refused: in its project file, in a directive, in an annotation and with <c>!</c>.
/// </summary>
public sealed class NullableTests
{
    private static readonly string Source = Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Lowering", "Nullable.cs");

    private static readonly Lazy<IRProgram> Loaded = new(Load);

    private static IRProgram Load()
    {
        ProjectInfo coreLib = ProjectLoader.Load(TestEnvironment.CoreLibProject);
        ProjectInfo project = ProjectLoader.FromSources("Nullable", Path.GetDirectoryName(Source)!, new[] { Source }, new[] { coreLib });
        FrontEndResult result = FrontEnd.Load(project, CCompiler.Analyzers?.Invoke());
        Assert.True(result.Success, "Loading failed:\n" + string.Join("\n", result.Diagnostics));
        Assert.Empty(result.Errors);
        return result.Program!;
    }

    private static IRMethod Method(string name)
    {
        return Assert.Single(Loaded.Value.AllMethods, method => method.Name == name && method.DeclaringType.Name == "Program");
    }

    /// <summary>The body of a method on one line: <c>return x;</c> or <c>x;</c> for each statement.</summary>
    private static string Body(IRMethod method)
    {
        return string.Join(" ", method.Body!.Statements.Select(statement => statement switch
        {
            IRReturn returned => "return " + IRShape.Of(returned.Value!) + ";",
            IRExpressionStatement expression => IRShape.Of(expression.Expression) + ";",
            _ => statement.GetType().Name
        }));
    }

    // ---- What the loader gives ------------------------------------------------------------------

    [Fact]
    public void A_nullable_value_type_has_no_type_of_its_own()
    {
        IRProgram program = Loaded.Value;
        Assert.DoesNotContain(program.Types, type => type.Name.Contains("Nullable", StringComparison.Ordinal));

        // "int? Add(int? a, int? b)", and the field "int? Limit".
        IRMethod add = Method("Add");
        Assert.Equal("Object", add.ReturnType.Name);
        Assert.All(add.Parameters, parameter => Assert.Equal("Object", parameter.Type.Name));
        IRType leaf = Assert.Single(program.Types, type => type.Name == "Leaf");
        Assert.Equal("Object", Assert.Single(leaf.Fields, field => field.Name == "Limit").Type.Name);
    }

    [Theory]
    // A value becomes a box, and no value is null.
    [InlineData("Box", "return (Object)value;")]
    [InlineData("Nothing", "return null;")]
    [InlineData("Created", "return (Object)value;")]
    [InlineData("WidenValue", "return (Object)(Int64)value;")]
    // The value of a nullable is what is in the box: nothing is tested.
    [InlineData("Unbox", "return (Int32)value;")]
    [InlineData("Cast", "return (Int32)value;")]
    [InlineData("CastWide", "return (Int64)(Int32)value;")]
    // Whether there is a value is a test for null.
    [InlineData("Has", "return (value != null);")]
    [InlineData("IsNull", "return (value == null);")]
    [InlineData("IsNotNull", "return (null != value);")]
    // To another nullable type the value is converted and boxed again; to object and back it is the same box.
    [InlineData("Widen", "return ((value != null) ? (Object)(Int64)(Int32)value : null);")]
    [InlineData("AsObject", "return value;")]
    [InlineData("FromObject", "return value;")]
    [InlineData("As", "return ((value is Int32) ? value : null);")]
    [InlineData("Is", "return (value is Int32);")]
    [InlineData("IsValue", "return (value is Int32);")]
    public void A_value_is_a_box_and_no_value_is_null(string name, string body)
    {
        Assert.Equal(body, Body(Method(name)));
    }

    [Theory]
    // An operator gives no value when an operand has none.
    [InlineData("Add", "return (((a != null) && (b != null)) ? (Object)((Int32)a + (Int32)b) : null);")]
    [InlineData("AddOne", "return ((a != null) ? (Object)((Int32)a + 1) : null);")]
    [InlineData("AddWide", "return (((a != null) && (b != null)) ? (Object)((Int64)(Int32)a + (Int64)b) : null);")]
    [InlineData("Negate", "return ((a != null) ? (Object)Negate((Int32)a) : null);")]
    // A comparison is false then, and "==" compares having a value first.
    [InlineData("Less", "return (((a != null) && (b != null)) && ((Int32)a LessThan (Int32)b));")]
    [InlineData("LessValue", "return ((a != null) && ((Int32)a LessThan b));")]
    [InlineData("Equal", "return ((a != null) ? ((b != null) && ((Int32)a == (Int32)b)) : (b == null));")]
    [InlineData("EqualValue", "return ((a != null) && ((Int32)a == b));")]
    [InlineData("NotEqual", "return ((a != null) ? ((b == null) || ((Int32)a != (Int32)b)) : (b != null));")]
    [InlineData("NotEqualValue", "return ((b == null) || (a != (Int32)b));")]
    public void A_lifted_operator_tests_its_operands_and_works_on_the_values(string name, string body)
    {
        Assert.Equal(body, Body(Method(name)));
    }

    [Theory]
    // Under "??" nothing is boxed: the value is used where it is.
    [InlineData("Or", "return ((a != null) ? (Int32)a : 0);")]
    [InlineData("OrOther", "return ((a != null) ? a : b);")]
    [InlineData("SumOr", "return ((a != null) ? ((Int32)a + 1) : -1);")]
    [InlineData("CountOr", "return ((leaf != null) ? leaf.Count : -1);")]
    [InlineData("LimitOr", "return { temp0 = ((leaf != null) ? leaf.Limit : null); => ((temp0 != null) ? (Int32)temp0 : -1) };")]
    // The members of Nullable<T> are a test and the value.
    [InlineData("Default", "return ((a != null) ? (Int32)a : default);")]
    [InlineData("DefaultOf", "return ((a != null) ? (Int32)a : other);")]
    [InlineData("Text", "return ((a != null) ? a.ToString() : \"\");")]
    // "?." that ends in a member of a value type gives a nullable value: the member in a box, or null.
    [InlineData("Count", "return ((leaf != null) ? (Object)leaf.Count : null);")]
    [InlineData("Limit", "return ((leaf != null) ? leaf.Limit : null);")]
    [InlineData("X", "return ((point != null) ? (Object)(Point)point.X : null);")]
    public void Coalescing_members_and_conditional_access(string name, string body)
    {
        Assert.Equal(body, Body(Method(name)));
    }

    [Theory]
    // An operand that is not a variable of the method is read once, into a temporary.
    [InlineData("Field", "return { temp0 = leaf.Limit; => ((temp0 != null) ? (Object)((Int32)temp0 + 1) : null) };")]
    [InlineData("Computed", "return { temp0 = Find(); => ((temp0 != null) ? (Object)((Int32)temp0 + 1) : null) };")]
    // "++" and "+=" write a new box, or null.
    [InlineData("Increment", "a = ((a != null) ? (Object)((Int32)a + 1) : null);")]
    [InlineData("IncrementField", "{ temp0 = leaf.Limit; => leaf.Limit = ((temp0 != null) ? (Object)((Int32)temp0 + 1) : null) };")]
    [InlineData("PostIncrement", "return { temp0 = leaf.Limit; leaf.Limit = ((temp0 != null) ? (Object)((Int32)temp0 + 1) : null); => temp0 };")]
    [InlineData("Compound", "{ temp0 = leaf.Limit; => leaf.Limit = (((temp0 != null) && (step != null)) ? (Object)((Int32)temp0 + (Int32)step) : null) };")]
    [InlineData("Coalesced", "return (Int32)((leaf.Limit != null) ? leaf.Limit : leaf.Limit = (Object)5);")]
    public void An_operand_is_read_once_and_a_write_makes_a_new_box(string name, string body)
    {
        Assert.Equal(body, Body(Method(name)));
    }

    [Fact]
    public void The_boxing_and_unboxing_are_the_casts_every_emitter_already_writes()
    {
        IRCast box = Assert.IsType<IRCast>(Assert.IsType<IRReturn>(Assert.Single(Method("Box").Body!.Statements)).Value);
        Assert.Equal(IRCastKind.Box, box.Kind);
        Assert.Equal("Object", box.Type.Name);

        IRCast unbox = Assert.IsType<IRCast>(Assert.IsType<IRReturn>(Assert.Single(Method("Unbox").Body!.Statements)).Value);
        Assert.Equal(IRCastKind.Unbox, unbox.Kind);
        Assert.Equal("Int32", unbox.Type.Name);

        // Nothing of Nullable<T> is called: its members are declared for C# to bind to, and not compiled.
        Assert.DoesNotContain(Loaded.Value.AllMethods, method => method.DeclaringType.Name.Contains("Nullable", StringComparison.Ordinal));
    }

    // ---- The four emitters -----------------------------------------------------------------------
    //
    // Program.Find and Program.Or of Tests/Apps/Nullables:
    //
    //     private static int? Find(int[] values, int wanted) { ... return i; ... return null; }
    //     private static int Or(int? value, int otherwise = -1) { return value ?? otherwise; }

    private const string App = "Apps/Nullables";

    [Fact]
    public void The_C_emitter_writes_the_box_of_the_collector()
    {
        CCompileResult compiled = TestEnvironment.Transpile(App, COutputMode.SingleFile, BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        string source = TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(compiled.Emit!.SourceFiles, file => Path.GetFileName(file) == "Nullables.c")));
        Assert.Contains(
            "static cs2x_int32 Program_Or(cs2x_object* value, cs2x_int32 otherwise)\n" +
            "{\n" +
            "    return (value != NULL) ? (*(cs2x_int32*)CS2X_BOX_VALUE(value, ((const cs2x_type*)&System_Int32__vt))) : otherwise;\n" +
            "}\n",
            source);
        Assert.Contains("            return cs2x_box(((const cs2x_type*)&System_Int32__vt), &i);\n", source);
        // Nullable<T> itself is no type of the program; only a generic type or a tuple made with one carries the name.
        Assert.DoesNotMatch(@"\bSystem_Nullable_\w+", source);
    }

    [Fact]
    public void The_JavaScript_emitter_writes_its_box_object()
    {
        string script = JSTestEnvironment.Script(JSTestEnvironment.Transpile(App, BuildOptions.Default));
        Assert.Equal(
            "function Program_Or(value, otherwise) {\n" +
            "    return (value !== null) ? value.v : otherwise;\n" +
            "}\n",
            JSTestEnvironment.Function(script, "Program_Or"));
        Assert.Contains("            return new System_Int32$box(i);\n", JSTestEnvironment.Function(script, "Program_Find"));
    }

    [Fact]
    public void The_Java_emitter_writes_its_box_class()
    {
        string source = JavaTestEnvironment.Source(JavaTestEnvironment.Transpile(App, BuildOptions.Default), "program/Program.java");
        Assert.Contains(
            "    public static int Or(java.lang.Object value, int otherwise) {\n" +
            "        return (value != null) ? ((system.Int32) value).v : otherwise;\n" +
            "    }\n",
            source);
        Assert.Contains("                return new system.Int32(i);\n", source);
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void The_Python_emitter_writes_its_box_class(string platform)
    {
        string text = PythonTestEnvironment.Program(PythonTestEnvironment.Transpile(App, BuildOptions.Default, platform));
        Assert.Contains(
            "def Program_Or(value, otherwise):\n" +
            "    return value.v if (value is not None) else otherwise\n",
            text);
        Assert.Contains("            return System_Int32(i)\n", text);
    }

    // ---- Nullable reference types are refused ----------------------------------------------------

    public static IEnumerable<TheoryDataRow<string>> Targets()
    {
        foreach (string target in new[] { "c", "js", "java", "python" }) yield return new TheoryDataRow<string>(target);
    }

    private static (string CoreLib, IEnumerable<DiagnosticAnalyzer>? Analyzers, string Name) Target(string target)
    {
        string CoreLib(string name) => Path.Combine(TestEnvironment.RepositoryRoot, "CS2X.CoreLib." + name, "CS2X.CoreLib." + name + ".csproj");
        return target switch
        {
            "c" => (CoreLib("C"), CCompiler.Analyzers?.Invoke(), "C"),
            "js" => (CoreLib("JS"), JSCompiler.Analyzers?.Invoke(), "JS"),
            "java" => (CoreLib("Java"), JavaCompiler.Analyzers?.Invoke(), "Java"),
            _ => (CoreLib("Python"), PythonCompiler.Analyzers?.Invoke(), "Python")
        };
    }

    [Theory]
    [MemberData(nameof(Targets))]
    public void A_project_that_turns_nullable_reference_types_on_is_refused_before_anything_is_compiled(string target)
    {
        string project = TestEnvironment.ProgramDirectory("Diagnostics/NullableProject");
        string directory = Path.Combine(TestEnvironment.RepositoryRoot, "artifacts", "tests", "refused-nullable-" + target);
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);

        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(project, "--target", target, "-o", directory);
        Assert.Equal(1, refused.ExitCode);
        Assert.Contains(
            "error CS2X1009: '<Nullable>enable</Nullable>' in project 'NullableProject' is not supported by CS2X: there are no nullable reference types, " +
            "every reference can be null and only a value type takes '?'. Remove the property, or set it to 'disable'.",
            refused.Error);
        Assert.Contains("1 error(s). No ", refused.Error);
        Assert.False(Directory.Exists(directory) && Directory.EnumerateFiles(directory, "*", SearchOption.AllDirectories).Any(), "A refused program must not be written.");
    }

    [Theory]
    [InlineData("enable")]
    [InlineData("annotations")]
    [InlineData("warnings")]
    public void Every_setting_but_disable_is_refused_and_a_referenced_project_counts(string setting)
    {
        ProjectInfo coreLib = ProjectLoader.Load(TestEnvironment.CoreLibProject);
        ProjectInfo library = ProjectLoader.FromSources("Library", Path.GetDirectoryName(Source)!, Array.Empty<string>(), new[] { coreLib });
        library.NullableSetting = setting;
        ProjectInfo project = ProjectLoader.FromSources("Nullable", Path.GetDirectoryName(Source)!, new[] { Source }, new[] { coreLib, library });

        FrontEndResult result = FrontEnd.Load(project, CCompiler.Analyzers?.Invoke());
        Assert.False(result.Success);
        Assert.Null(result.Program);
        CompilerDiagnostic error = Assert.Single(result.Errors);
        Assert.Equal(FrontEnd.NullableReferenceId, error.Id);
        Assert.Contains($"'<Nullable>{setting}</Nullable>' in project 'Library'", error.ToString());
    }

    [Fact]
    public void A_project_that_says_disable_or_nothing_is_compiled()
    {
        // The test applications say "disable" (Tests/Apps/Directory.Build.props) and the core libraries say nothing.
        Assert.Null(ProjectLoader.Load(Path.Combine(TestEnvironment.ProgramDirectory(App), "Nullables.csproj")).NullableSetting);
        Assert.Null(ProjectLoader.Load(TestEnvironment.CoreLibProject).NullableSetting);
        Assert.Equal("enable", ProjectLoader.Load(Path.Combine(TestEnvironment.ProgramDirectory("Diagnostics/NullableProject"), "NullableProject.csproj")).NullableSetting);
    }

    [Theory]
    [MemberData(nameof(Targets))]
    public void Every_target_refuses_an_annotation_a_directive_and_the_operator_and_takes_a_nullable_value_type(string target)
    {
        // Tests/Diagnostics/NullableReferences.cs marks each line that must be reported, as DiagnosticTests reads it for C.
        (string coreLibProject, IEnumerable<DiagnosticAnalyzer>? analyzers, string name) = Target(target);
        string file = Path.Combine(TestEnvironment.DiagnosticsDirectory, "NullableReferences.cs");
        string[] lines = File.ReadAllLines(file);
        var expected = new SortedSet<int>();
        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].Contains("// expect: CS2X1009", StringComparison.Ordinal)) expected.Add(i + 1);
        }
        Assert.Equal(11, expected.Count);

        ProjectInfo coreLib = ProjectLoader.Load(coreLibProject);
        ProjectInfo project = ProjectLoader.FromSources("NullableReferences", TestEnvironment.DiagnosticsDirectory, new[] { file }, new[] { coreLib });
        FrontEndResult result = FrontEnd.Load(project, analyzers);
        Assert.Null(result.Program);
        Assert.All(result.Errors, error => Assert.Equal("CS2X1009", error.Id));
        Assert.All(result.Errors, error => Assert.Contains($"is not supported by the CS2X {name} target: there are no nullable reference types", error.ToString()));
        Assert.Equal(expected, new SortedSet<int>(result.Errors.Select(error => error.Line)));

        // What each of them says it found.
        string all = string.Join("\n", result.Errors);
        Assert.Contains("'#nullable enable' is not supported", all);
        Assert.Contains("'string?' is not supported", all);
        Assert.Contains("'Node?' is not supported", all);
        Assert.Contains("'int[]?' is not supported", all);
        Assert.Contains("'T?' is not supported", all);
        Assert.Contains("The '!' operator after a value is not supported", all);
    }
}

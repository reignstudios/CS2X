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
/// A nullable value type (<c>int?</c>) is a value and a flag: the struct <c>System.Nullable</c>
/// of the core library, made once for each type it is used with like every generic struct. It is
/// kept where it is declared, nothing is allocated for it, and it is never an object: CS2X has no
/// boxing. The loader reads its two fields for <c>x == null</c>, <c>x.Value</c>, <c>x ?? y</c>
/// and the lifted operators, so every emitter sees an ordinary struct and knows no nullable type.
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
    public void A_nullable_value_type_is_a_struct_of_a_flag_and_a_value()
    {
        IRProgram program = Loaded.Value;

        // "int? Add(int? a, int? b)", and the field "int? Limit".
        IRMethod add = Method("Add");
        IRType nullable = add.ReturnType;
        Assert.Equal("System.Nullable<System.Int32>", nullable.FullName);
        Assert.Equal(IRTypeKind.Struct, nullable.Kind);
        Assert.True(nullable.IsNullable);
        Assert.Equal("Int32", nullable.NullableUnderlying!.Name);
        Assert.All(add.Parameters, parameter => Assert.Same(nullable, parameter.Type));
        IRType leaf = Assert.Single(program.Types, type => type.Name == "Leaf");
        Assert.Same(nullable, Assert.Single(leaf.Fields, field => field.Name == "Limit").Type);

        // The flag, then the value, and nothing else: no type record, no base type, no virtual method.
        Assert.Equal(new[] { "Boolean hasValue", "Int32 value" }, nullable.Fields.Select(field => field.Type.Name + " " + field.Name));
        Assert.Same(nullable.Fields[0], nullable.NullableHasValue);
        Assert.Same(nullable.Fields[1], nullable.NullableValue);
        Assert.Null(nullable.BaseType);

        // One struct for each type it is used with.
        Assert.Equal(
            new[] { "System.Nullable<Point>", "System.Nullable<System.Int32>", "System.Nullable<System.Int64>" },
            program.Types.Where(type => type.IsNullable).Select(type => type.FullName).OrderBy(name => name, StringComparer.Ordinal));
    }

    [Theory]
    // A value becomes the struct with its flag set, and no value is the default of the struct.
    [InlineData("Wrap", "return new Nullable<System.Int32>(value);")]
    [InlineData("Nothing", "return default;")]
    [InlineData("Created", "return new Nullable<System.Int32>(value);")]
    [InlineData("WidenValue", "return new Nullable<System.Int64>((Int64)value);")]
    // The value of a nullable is its second field: nothing is tested.
    [InlineData("Value", "return value.value;")]
    [InlineData("Cast", "return value.value;")]
    [InlineData("CastWide", "return (Int64)value.value;")]
    // Whether there is a value is its first field.
    [InlineData("Has", "return value.hasValue;")]
    [InlineData("IsNull", "return LogicalNot(value.hasValue);")]
    [InlineData("IsNotNull", "return value.hasValue;")]
    // To another nullable type the value is converted and the struct is made again.
    [InlineData("Widen", "return (value.hasValue ? new Nullable<System.Int64>((Int64)value.value) : default);")]
    // "is" asks whether there is a value where the type fits, and is known where it does not.
    [InlineData("IsValue", "return value.hasValue;")]
    [InlineData("IsNullable", "return value.hasValue;")]
    [InlineData("IsObject", "return value.hasValue;")]
    [InlineData("IsOther", "return false;")]
    public void A_value_is_the_struct_and_no_value_is_its_default(string name, string body)
    {
        Assert.Equal(body, Body(Method(name)));
    }

    [Theory]
    // An operator gives no value when an operand has none.
    [InlineData("Add", "return ((a.hasValue && b.hasValue) ? new Nullable<System.Int32>((a.value + b.value)) : default);")]
    [InlineData("AddOne", "return (a.hasValue ? new Nullable<System.Int32>((a.value + 1)) : default);")]
    [InlineData("AddWide", "return ((a.hasValue && b.hasValue) ? new Nullable<System.Int64>(((Int64)a.value + b.value)) : default);")]
    [InlineData("Negate", "return (a.hasValue ? new Nullable<System.Int32>(Negate(a.value)) : default);")]
    // A comparison is false then, and "==" compares having a value first.
    [InlineData("Less", "return ((a.hasValue && b.hasValue) && (a.value LessThan b.value));")]
    [InlineData("LessValue", "return (a.hasValue && (a.value LessThan b));")]
    [InlineData("Equal", "return (a.hasValue ? (b.hasValue && (a.value == b.value)) : LogicalNot(b.hasValue));")]
    [InlineData("EqualValue", "return (a.hasValue && (a.value == b));")]
    [InlineData("NotEqual", "return (a.hasValue ? (LogicalNot(b.hasValue) || (a.value != b.value)) : b.hasValue);")]
    [InlineData("NotEqualValue", "return (LogicalNot(b.hasValue) || (a != b.value));")]
    public void A_lifted_operator_tests_its_operands_and_works_on_the_values(string name, string body)
    {
        Assert.Equal(body, Body(Method(name)));
    }

    [Theory]
    // Under "??" no struct is made: the value is used where it is.
    [InlineData("Or", "return (a.hasValue ? a.value : 0);")]
    [InlineData("OrOther", "return (a.hasValue ? a : b);")]
    [InlineData("SumOr", "return (a.hasValue ? (a.value + 1) : -1);")]
    [InlineData("CountOr", "return ((leaf != null) ? leaf.Count : -1);")]
    [InlineData("LimitOr", "return { temp0 = ((leaf != null) ? leaf.Limit : default); => (temp0.hasValue ? temp0.value : -1) };")]
    // GetValueOrDefault() is the value field, which is the default where there is no value. The
    // other members of Nullable<T> are methods of the struct.
    [InlineData("Default", "return a.value;")]
    [InlineData("DefaultOf", "return a.GetValueOrDefault(other);")]
    [InlineData("Text", "return a.ToString();")]
    // "?." that ends in a member of a value type gives a nullable value: the member in the struct, or its default.
    [InlineData("Count", "return ((leaf != null) ? new Nullable<System.Int32>(leaf.Count) : default);")]
    [InlineData("Limit", "return ((leaf != null) ? leaf.Limit : default);")]
    [InlineData("X", "return (point.hasValue ? new Nullable<System.Int32>(point.value.X) : default);")]
    public void Coalescing_members_and_conditional_access(string name, string body)
    {
        Assert.Equal(body, Body(Method(name)));
    }

    [Theory]
    // An operand that is not a variable of the method is read once, into a temporary.
    [InlineData("Field", "return { temp0 = leaf.Limit; => (temp0.hasValue ? new Nullable<System.Int32>((temp0.value + 1)) : default) };")]
    [InlineData("Computed", "return { temp0 = Find(); => (temp0.hasValue ? new Nullable<System.Int32>((temp0.value + 1)) : default) };")]
    // "++" and "+=" write a new value, or none.
    [InlineData("Increment", "a = (a.hasValue ? new Nullable<System.Int32>((a.value + 1)) : default);")]
    [InlineData("IncrementField", "{ temp0 = leaf.Limit; => leaf.Limit = (temp0.hasValue ? new Nullable<System.Int32>((temp0.value + 1)) : default) };")]
    [InlineData("PostIncrement", "return { temp0 = leaf.Limit; leaf.Limit = (temp0.hasValue ? new Nullable<System.Int32>((temp0.value + 1)) : default); => temp0 };")]
    [InlineData("Compound", "{ temp0 = leaf.Limit; => leaf.Limit = ((temp0.hasValue && step.hasValue) ? new Nullable<System.Int32>((temp0.value + step.value)) : default) };")]
    [InlineData("Coalesced", "return (leaf.Limit.hasValue ? leaf.Limit : leaf.Limit = new Nullable<System.Int32>(5)).value;")]
    public void An_operand_is_read_once_and_a_write_makes_a_new_value(string name, string body)
    {
        Assert.Equal(body, Body(Method(name)));
    }

    [Fact]
    public void Nothing_is_boxed_and_no_cast_stands_for_a_nullable()
    {
        // The only casts IntermediateSyntax has are between numbers and between classes.
        Assert.Equal(new[] { "Downcast", "Numeric", "Upcast" }, Enum.GetNames<IRCastKind>().OrderBy(name => name, StringComparer.Ordinal));

        // Of Nullable<T> only what the program calls is compiled, and never an Equals(object).
        Assert.DoesNotContain(Loaded.Value.AllMethods, method => method.DeclaringType.IsNullable && method.Name == "Equals");
        Assert.All(Loaded.Value.AllMethods.Where(method => method.DeclaringType.IsNullable), method => Assert.Contains(method.Name, new[] { ".ctor", "ToString", "GetValueOrDefault" }));
    }

    // ---- The four emitters -----------------------------------------------------------------------
    //
    // Program.Find and Program.Or of Tests/Apps/Nullables:
    //
    //     private static int? Find(int[] values, int wanted) { ... return i; ... return null; }
    //     private static int Or(int? value, int otherwise = -1) { return value ?? otherwise; }

    private const string App = "Apps/Nullables";

    [Fact]
    public void The_C_emitter_writes_a_struct_held_by_value()
    {
        CCompileResult compiled = TestEnvironment.Transpile(App, COutputMode.SingleFile, BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        string source = TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(compiled.Emit!.SourceFiles, file => Path.GetFileName(file) == "Nullables.c")));
        Assert.Contains(
            "struct System_Nullable_System_Int32\n" +
            "{\n" +
            "    cs2x_bool hasValue;\n" +
            "    cs2x_int32 value;\n" +
            "};\n",
            source);
        Assert.Contains(
            "static cs2x_int32 Program_Or(System_Nullable_System_Int32 value, cs2x_int32 otherwise)\n" +
            "{\n" +
            "    return value.hasValue ? value.value : otherwise;\n" +
            "}\n",
            source);
        Assert.Contains(
            "            t1 = System_Nullable_System_Int32__default;\n" +
            "            System_Nullable_System_Int32__ctor__Int32(&t1, i);\n" +
            "            return t1;\n",
            source);
        Assert.Contains("    return System_Nullable_System_Int32__default;\n", source);

        // Nothing is allocated for a value type, and none has a type record: there is no box.
        Assert.DoesNotContain("cs2x_box", source);
        Assert.DoesNotContain("cs2x_unbox", source);
        Assert.DoesNotMatch(@"\bSystem_Int32__vt\b", source);
        Assert.DoesNotMatch(@"\bSystem_Nullable_System_Int32__vt\b", source);
    }

    [Fact]
    public void The_JavaScript_emitter_writes_the_object_of_a_struct()
    {
        // JavaScript has no value types: a struct is an object with its fields, and so is this one.
        // The caller of a method that returns one passes the object to fill ($r).
        string script = JSTestEnvironment.Script(JSTestEnvironment.Transpile(App, BuildOptions.Default));
        Assert.Equal(
            "function Program_Or(value, otherwise) {\n" +
            "    return value.hasValue ? value.value : otherwise;\n" +
            "}\n",
            JSTestEnvironment.Function(script, "Program_Or"));
        string find = JSTestEnvironment.Function(script, "Program_Find");
        Assert.Contains("            return System_Nullable_System_Int32__ctor__Int32($r, i);\n", find);
        Assert.Contains("    return System_Nullable_System_Int32$zero($r);\n", find);
        Assert.Contains(
            "function System_Nullable_System_Int32() {\n" +
            "    this.hasValue = false;\n" +
            "    this.value = 0;\n" +
            "}\n",
            script);
        Assert.DoesNotContain("$box", script);
    }

    [Fact]
    public void The_Java_emitter_writes_the_class_of_a_struct()
    {
        // Java has no value types: a struct is a final class with its fields, and so is this one.
        JavaCompileResult compiled = JavaTestEnvironment.Transpile(App, BuildOptions.Default);
        string source = JavaTestEnvironment.Source(compiled, "program/Program.java");
        Assert.Contains(
            "    public static int Or(system.Nullable_Int32 value, int otherwise) {\n" +
            "        return value.hasValue ? value.value : otherwise;\n" +
            "    }\n",
            source);
        Assert.Contains("                return system.Nullable_Int32.$ctor__Int32(new system.Nullable_Int32(), i);\n", source);
        Assert.Contains("        return new system.Nullable_Int32();\n", source);
        string nullable = JavaTestEnvironment.Source(compiled, "system/Nullable_Int32.java");
        Assert.Contains("public final class Nullable_Int32 implements cs2x.runtime.Value {\n", nullable);
        Assert.Contains("    public boolean hasValue;\n    public int value;\n", nullable);
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void The_Python_emitter_writes_the_class_of_a_struct(string platform)
    {
        // Python has no value types: a struct is an object with slots for its fields, and so is this one.
        string text = PythonTestEnvironment.Program(PythonTestEnvironment.Transpile(App, BuildOptions.Default, platform));
        Assert.Contains(
            "def Program_Or(value, otherwise):\n" +
            "    return value.value if value.hasValue else otherwise\n",
            text);
        Assert.Contains("            return System_Nullable_System_Int32__ctor__Int32(System_Nullable_System_Int32(), i)\n", text);
        Assert.Contains("    return System_Nullable_System_Int32_new()\n", text);
        Assert.Contains(
            "class System_Nullable_System_Int32(object):\n" +
            "    __slots__ = (\"hasValue\", \"value\")\n",
            text);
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

        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(new[] { project }.Concat(TestEnvironment.CompilerArguments(target)).Concat(new[] { "-o", directory }).ToArray());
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

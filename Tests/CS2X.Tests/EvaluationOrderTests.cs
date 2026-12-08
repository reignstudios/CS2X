using CS2X.Emitter.C;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of what the C# evaluation order costs in the generated C, by reading it. No C compiler is
/// needed.
///
/// C# evaluates the operands of a store or a call from left to right and makes the null or range
/// check of the store or call afterwards; C leaves that order to the compiler. With the checks on,
/// the emitter therefore copies an operand with side effects to a temporary before a checked store
/// or call. The three applications Tests/Apps/EvaluationOrder* show at run time that the order is
/// the one of .NET, on every C compiler and with every option combination (AppTests,
/// OptionAppTests). These tests pin down the other half: a default build, which has no checks,
/// pays nothing for it, and neither does code without side effects in those positions.
/// </summary>
public sealed class EvaluationOrderTests
{
    public static IEnumerable<TheoryDataRow<string>> Combinations()
    {
        foreach (BuildOptions options in BuildOptions.Matrix) yield return new TheoryDataRow<string>(options.Name);
    }

    /// <summary>The body of one generated function of Tests/Apps/EvaluationOrder/Program.cs: the lines between its braces.</summary>
    private static string[] Body(string function, BuildOptions options)
    {
        CCompileResult compiled = TestEnvironment.Transpile("Apps/EvaluationOrder", COutputMode.MultipleFiles, options);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        string path = Assert.Single(compiled.Emit!.SourceFiles, file => Path.GetFileName(file) == "Program.c");
        string[] lines = TestEnvironment.NormalizeNewlines(File.ReadAllText(path)).Split('\n');

        int start = Array.FindIndex(lines, line => !line.StartsWith(' ') && !line.EndsWith(';') && line.Contains(" " + function + "(", StringComparison.Ordinal));
        Assert.True(start >= 0 && lines[start + 1] == "{", $"The definition of {function} was not found in Program.c.");
        int end = Array.IndexOf(lines, "}", start);
        return lines[(start + 2)..end].Where(line => line.Length > 0).Select(line => line.Trim()).ToArray();
    }

    [Theory]
    [MemberData(nameof(Combinations))]
    public void Stores_and_calls_without_side_effects_have_no_temporaries(string optionsName)
    {
        // Program.Plain: six lines of C# that store to elements and fields and call a method, with
        // nothing but variables, element reads and field reads as operands.
        string[] body = Body("Program_Plain", BuildOptions.Parse(optionsName));
        Assert.Equal(6, body.Length);
        Assert.DoesNotContain(body, line => line.Contains("t1", StringComparison.Ordinal));
    }

    [Fact]
    public void Stores_and_calls_without_side_effects_are_one_statement_each()
    {
        Assert.Equal(
            new[]
            {
                "a->items[i] = b->items[j];",
                "a->items[j] = i + j;",
                "box->Value = other->Value;",
                "box->Corner.X = a->items[i];",
                "Box_Take(box, a->items[i], other->Value);",
                "return a->items[i] + box->Value;"
            },
            Body("Program_Plain", BuildOptions.Default));

        Assert.Equal(
            new[]
            {
                "a->items[CS2X_INDEX(a, i)] = b->items[CS2X_INDEX(b, j)];",
                "a->items[CS2X_INDEX(a, j)] = i + j;",
                "CS2X_NOT_NULL(box)->Value = CS2X_NOT_NULL(other)->Value;",
                "CS2X_NOT_NULL(box)->Corner.X = a->items[CS2X_INDEX(a, i)];",
                "Box_Take(CS2X_NOT_NULL(box), a->items[CS2X_INDEX(a, i)], CS2X_NOT_NULL(other)->Value);",
                "return a->items[CS2X_INDEX(a, i)] + CS2X_NOT_NULL(box)->Value;"
            },
            Body("Program_Plain", BuildOptions.Checks));
    }

    [Fact]
    public void A_default_build_has_nothing_to_put_in_order()
    {
        // Program.Ordered: "a[i] = Next(); box.Value = Next(); box.Take(Next(), i);"
        Assert.Equal(
            new[]
            {
                "a->items[i] = Program_Next();",
                "box->Value = Program_Next();",
                "Box_Take(box, Program_Next(), i);"
            },
            Body("Program_Ordered", BuildOptions.Default));
    }

    [Fact]
    public void A_value_with_side_effects_is_complete_before_a_checked_store_or_call()
    {
        Assert.Equal(
            new[]
            {
                "cs2x_int32 t1;",
                "cs2x_int32 t2;",
                "cs2x_int32 t3;",
                "t1 = Program_Next();",
                "a->items[CS2X_INDEX(a, i)] = t1;",
                "t2 = Program_Next();",
                "CS2X_NOT_NULL(box)->Value = t2;",
                "t3 = Program_Next();",
                "Box_Take(CS2X_NOT_NULL(box), t3, i);"
            },
            Body("Program_Ordered", BuildOptions.Checks));

        // Each option brings the temporaries of its own check: the element store is checked for
        // null and for range, the field store and the call for null only.
        Assert.Equal(
            new[]
            {
                "cs2x_int32 t1;",
                "t1 = Program_Next();",
                "a->items[CS2X_INDEX(a, i)] = t1;",
                "box->Value = Program_Next();",
                "Box_Take(box, Program_Next(), i);"
            },
            Body("Program_Ordered", BuildOptions.BoundsChecksOnly));
        Assert.Equal(
            new[]
            {
                "cs2x_int32 t1;",
                "cs2x_int32 t2;",
                "cs2x_int32 t3;",
                "t1 = Program_Next();",
                "CS2X_NOT_NULL(a)->items[i] = t1;",
                "t2 = Program_Next();",
                "CS2X_NOT_NULL(box)->Value = t2;",
                "t3 = Program_Next();",
                "Box_Take(CS2X_NOT_NULL(box), t3, i);"
            },
            Body("Program_Ordered", BuildOptions.NullChecksOnly));
    }

    [Fact]
    public void The_applications_that_fail_checks_on_purpose_require_them()
    {
        Assert.Equal(BuildOptions.Default, TestEnvironment.RequiredOptions("Apps/EvaluationOrder"));
        Assert.Equal(BuildOptions.NullChecksOnly, TestEnvironment.RequiredOptions("Apps/EvaluationOrderNull"));
        Assert.Equal(BuildOptions.BoundsChecksOnly, TestEnvironment.RequiredOptions("Apps/EvaluationOrderRange"));

        // EvaluationOrder runs with every combination; the other two always have their own check on.
        Assert.Equal(BuildOptions.Matrix, TestEnvironment.Combinations("Apps/EvaluationOrder"));
        Assert.All(TestEnvironment.Combinations("Apps/EvaluationOrderNull"), options => Assert.True(options.NullChecks));
        Assert.All(TestEnvironment.Combinations("Apps/EvaluationOrderRange"), options => Assert.True(options.BoundsChecks));
        Assert.Contains(TestEnvironment.Combinations("Apps/EvaluationOrderNull"), options => !options.BoundsChecks);
        Assert.Contains(TestEnvironment.Combinations("Apps/EvaluationOrderRange"), options => !options.NullChecks);
    }
}

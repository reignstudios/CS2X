using CS2X.Emitter.C;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// A build carries the machinery of a run-time check only when the check is on. The machinery is
/// what raises the exception when a check fails: a hook function the native runtime calls
/// (cs2x_throw_null_reference and its relatives), the method of CS2X.RuntimeHooks behind it, and
/// the exception class that method creates. A default build has no checks, so its generated C has
/// none of this; each option brings back exactly the hooks its checks raise.
///
/// These tests read the generated C. No C compiler is needed; that every build links, which shows
/// that no hook the runtime calls is missing, is covered by AppTests and OptionAppTests.
/// </summary>
public sealed class CheckMachineryTests
{
    /// <summary>The hooks: the function the native runtime calls, the method of CS2X.RuntimeHooks, the exception class.</summary>
    private static readonly (string Function, string Method, string Exception)[] Hooks =
    {
        ("cs2x_throw_null_reference", "ThrowNullReference", "NullReferenceException"),
        ("cs2x_throw_index_out_of_range", "ThrowIndexOutOfRange", "IndexOutOfRangeException"),
        ("cs2x_throw_invalid_cast", "ThrowInvalidCast", "InvalidCastException"),
        ("cs2x_throw_divide_by_zero", "ThrowDivideByZero", "DivideByZeroException"),
        ("cs2x_throw_overflow", "ThrowOverflow", "OverflowException")
    };

    /// <summary>
    /// The hooks each option needs, read off the checks of that option in cs2x_runtime.c and
    /// cs2x_runtime.h. It repeats what the conditions in CS2X.RuntimeHooks say, on purpose.
    /// </summary>
    private static readonly Dictionary<string, string[]> HooksOfOption = new()
    {
        ["--null-checks"] = new[] { "cs2x_throw_null_reference" },
        ["--bounds-checks"] = new[] { "cs2x_throw_index_out_of_range", "cs2x_throw_overflow" },
        ["--cast-checks"] = new[] { "cs2x_throw_invalid_cast" },
        ["--arithmetic-checks"] = new[] { "cs2x_throw_divide_by_zero", "cs2x_throw_overflow" },
        ["--argument-checks"] = new[] { "cs2x_throw_null_reference", "cs2x_throw_index_out_of_range", "cs2x_throw_invalid_cast" },
        ["--stack-nulling"] = Array.Empty<string>()
    };

    /// <summary>More that only exists for a check: the helper and the exception of argument checks written in C#.</summary>
    private static readonly string[] ArgumentCheckTexts = { "ArgumentChecks_", "ArgumentNullException" };

    public static IEnumerable<TheoryDataRow<string>> Programs()
    {
        foreach (string app in TestEnvironment.AppNames()) yield return new TheoryDataRow<string>("Apps/" + app);
        foreach (string program in OptionAppTests.OptionPrograms()) yield return new TheoryDataRow<string>(program);
    }

    public static IEnumerable<TheoryDataRow<string>> ProgramsWithoutRequiredOptions()
    {
        foreach (TheoryDataRow<string> row in Programs())
        {
            if (TestEnvironment.RequiredOptions(row.Data).IsDefault) yield return row;
        }
    }

    /// <summary>Everything generated from C#, as one text: the program header and every .c file except the native runtime, which is copied.</summary>
    private static string Generated(string program, BuildOptions options)
    {
        CCompileResult compiled = TestEnvironment.Transpile(program, COutputMode.MultipleFiles, options);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        var text = new System.Text.StringBuilder();
        foreach (string path in compiled.Emit!.HeaderFiles.Concat(compiled.Emit.SourceFiles))
        {
            string name = Path.GetFileName(path);
            if (name.StartsWith("cs2x_", StringComparison.Ordinal)) continue;
            text.Append("/* file ").Append(name).Append(" */\n").Append(TestEnvironment.NormalizeNewlines(File.ReadAllText(path)));
        }
        Assert.True(text.Length > 0);
        return text.ToString();
    }

    /// <summary>The C# source of a program and of the test libraries beside it, to see which exception classes it names itself.</summary>
    private static string OwnSource(string program)
    {
        var text = new System.Text.StringBuilder();
        string directory = TestEnvironment.ProgramDirectory(program);
        var directories = new List<string> { directory };
        if (program.StartsWith("Options/", StringComparison.Ordinal)) directories.AddRange(Directory.GetDirectories(Path.GetDirectoryName(directory)!));
        foreach (string source in directories.Distinct().SelectMany(d => Directory.GetFiles(d, "*.cs"))) text.Append(File.ReadAllText(source));
        return text.ToString();
    }

    private static bool Defines(string generated, string function) => generated.Contains("\nvoid " + function + "(void)\n{", StringComparison.Ordinal);

    [Theory]
    [MemberData(nameof(ProgramsWithoutRequiredOptions))]
    public void A_default_build_has_no_check_helpers_and_no_check_exception_classes(string program)
    {
        string generated = Generated(program, BuildOptions.Default);
        string own = OwnSource(program);

        foreach ((string function, string method, string exception) in Hooks)
        {
            Assert.False(generated.Contains(function, StringComparison.Ordinal), $"{program}: a default build contains {function}.");
            Assert.False(generated.Contains("RuntimeHooks_" + method, StringComparison.Ordinal), $"{program}: a default build contains CS2X.RuntimeHooks.{method}.");

            // The class is there only when the program names it itself (to throw or to catch it).
            if (!own.Contains(exception, StringComparison.Ordinal))
            {
                Assert.False(generated.Contains(exception, StringComparison.Ordinal), $"{program}: a default build contains {exception}.");
            }
        }

        foreach (string text in ArgumentCheckTexts)
        {
            if (!own.Contains(text, StringComparison.Ordinal))
            {
                Assert.False(generated.Contains(text, StringComparison.Ordinal), $"{program}: a default build contains {text}.");
            }
        }

        // What every build keeps: the report of an exception that nothing caught.
        Assert.Contains("\nvoid cs2x_unhandled_exception(cs2x_object* exception)\n{", generated);
    }

    [Fact]
    public void A_default_build_of_the_smallest_program_has_no_file_for_a_check_exception()
    {
        CCompileResult compiled = TestEnvironment.Transpile("Apps/HelloWorld", COutputMode.MultipleFiles, BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        string[] files = compiled.Emit!.SourceFiles.Select(file => Path.GetFileName(file)!).ToArray();

        // The only exception class left is System.Exception itself, which the unhandled-exception report takes.
        Assert.Equal(new[] { "System_Exception.c" }, files.Where(file => file.Contains("Exception", StringComparison.Ordinal)).ToArray());
        Assert.Contains("CS2X_RuntimeHooks.c", files);
    }

    [Theory]
    [MemberData(nameof(Programs))]
    public void Each_option_brings_back_exactly_the_hooks_its_checks_raise(string program)
    {
        string own = OwnSource(program);
        foreach (BuildOptions options in TestEnvironment.Combinations(program))
        {
            var needed = new HashSet<string>(options.Arguments().SelectMany(argument =>
                argument == "--checks" ? BuildOptions.Checks.CheckArguments().SelectMany(check => HooksOfOption[check]) : HooksOfOption[argument]));
            string generated = Generated(program, options);

            foreach ((string function, string method, string exception) in Hooks)
            {
                bool expected = needed.Contains(function);
                string where = $"{program} with options '{options}'";
                Assert.True(Defines(generated, function) == expected, $"{where}: {function} is {(expected ? "missing" : "defined")}.");
                Assert.True(generated.Contains("RuntimeHooks_" + method, StringComparison.Ordinal) == expected, $"{where}: CS2X.RuntimeHooks.{method} is {(expected ? "missing" : "there")}.");
                if (expected) Assert.True(generated.Contains(exception, StringComparison.Ordinal), $"{where}: {exception} is missing.");
                else if (!own.Contains(exception, StringComparison.Ordinal)) Assert.False(generated.Contains(exception, StringComparison.Ordinal), $"{where}: {exception} is there.");
            }

            if (!options.ArgumentChecks)
            {
                foreach (string text in ArgumentCheckTexts)
                {
                    if (!own.Contains(text, StringComparison.Ordinal)) Assert.False(generated.Contains(text, StringComparison.Ordinal), $"{program} with options '{options}': {text} is there.");
                }
            }
        }
    }

    [Fact]
    public void The_native_runtime_calls_a_hook_under_exactly_the_options_that_provide_it()
    {
        // Every call of a hook in the native runtime sits inside "#if defined(...)" blocks. The
        // options of the innermost block that names options must all provide the hook; otherwise a
        // build with one of them alone would not link. And an option provides no hook that none of
        // its checks calls.
        var called = new HashSet<(string Option, string Function)>();
        string[] macros = { "CS2X_NULL_CHECKS", "CS2X_BOUNDS_CHECKS", "CS2X_CAST_CHECKS", "CS2X_ARITHMETIC_CHECKS", "CS2X_ARGUMENT_CHECKS" };
        string[] switches = { "--null-checks", "--bounds-checks", "--cast-checks", "--arithmetic-checks", "--argument-checks" };
        string native = Path.Combine(TestEnvironment.RepositoryRoot, "CS2X.CoreLib.C", "Native");
        int calls = 0;

        foreach (string file in new[] { "cs2x_runtime.c", "cs2x_runtime.h" })
        {
            var conditions = new Stack<string>();
            foreach (string line in File.ReadAllLines(Path.Combine(native, file)))
            {
                string trimmed = line.Trim();
                if (trimmed.StartsWith("#if", StringComparison.Ordinal)) conditions.Push(trimmed);
                else if (trimmed.StartsWith("#else", StringComparison.Ordinal) || trimmed.StartsWith("#elif", StringComparison.Ordinal)) conditions.Push("not " + conditions.Pop());
                else if (trimmed.StartsWith("#endif", StringComparison.Ordinal)) conditions.Pop();

                foreach ((string function, _, _) in Hooks)
                {
                    if (!trimmed.Contains(function + "()", StringComparison.Ordinal)) continue;
                    calls++;

                    // The nearest enclosing condition that names a check option decides.
                    string? condition = conditions.FirstOrDefault(c => macros.Any(m => c.Contains(m, StringComparison.Ordinal)));
                    Assert.True(condition != null && condition.StartsWith("#if", StringComparison.Ordinal), $"{file}: {function} is called outside a check option: {trimmed}");
                    for (int i = 0; i < macros.Length; i++)
                    {
                        if (!condition!.Contains(macros[i], StringComparison.Ordinal)) continue;
                        Assert.True(HooksOfOption[switches[i]].Contains(function), $"{file}: {function} is called under {macros[i]}, which does not provide it.");
                        called.Add((switches[i], function));
                    }
                }
            }
            Assert.Empty(conditions);
        }

        Assert.True(calls >= 15, $"Only {calls} hook calls were found in the native runtime.");
        foreach (KeyValuePair<string, string[]> option in HooksOfOption)
        {
            foreach (string function in option.Value)
            {
                Assert.True(called.Contains((option.Key, function)), $"{option.Key} provides {function}, but no check of that option calls it.");
            }
        }
    }
}

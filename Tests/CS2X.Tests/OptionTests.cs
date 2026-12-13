using System.Text.RegularExpressions;
using CS2X.Emitter.C;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests that the build-wide options change the generated C, by reading it. No C compiler is
/// needed; OptionAppTests builds and runs the same output.
///
/// Maximum performance is the default: without options the generated C contains no check that
/// exists to raise an exception, and locals are not zeroed. What these tests look for:
///   null checks         CS2X_NOT_NULL(pointer) around a reference before it is used.
///   bounds checks       array[CS2X_INDEX(array, index)] instead of array[index]. The string
///                       indexer is the native cs2x_string_get_char either way; its range check
///                       is compiled in by the CS2X_BOUNDS_CHECKS macro.
///   cast checks         cs2x_cast(...) instead of a C cast, cs2x_unbox(...) instead of CS2X_BOX_VALUE(...).
///   arithmetic checks   cs2x_int32_divide(...) and its relatives instead of the C operators / and %.
///   argument checks     calls of CS2X.ArgumentChecks in library code written in C#, which is inside
///                       "#if CS2X_ARGUMENT_CHECKS" there, and the CS2X_ARGUMENT_CHECKS macro for
///                       the native part.
///   stack nulling       every local and temporary of a generated function is declared with "= 0",
///                       "= NULL" or "= {0}", and without an initializer by default.
/// </summary>
public sealed class OptionTests
{
    /// <summary>
    /// A declaration of a local in a generated function, at the top of the function or of a block
    /// in it: a type, a name, and maybe an initializer. Statements are assignments, calls and
    /// keywords, which do not have the shape "word word"; "return x;" and "goto x;" are the two
    /// that do and are excluded. So are the frame of a "try" or a "using" and the exception a
    /// "finally" holds while it runs, which are the runtime's and not locals of the program: they
    /// are the same in every build.
    /// </summary>
    private static readonly Regex Declaration = new(
        @"^(?:    )+(?!return |goto |cs2x_try_frame |cs2x_using_frame |cs2x_object\* volatile pending(?:_[0-9]+)? = NULL;)[A-Za-z_][A-Za-z0-9_]*\**(?: volatile)? [A-Za-z_][A-Za-z0-9_]*(?<initializer> = [^;]+)?;$",
        RegexOptions.Multiline | RegexOptions.CultureInvariant);

    /// <summary>
    /// The struct that holds the struct locals of a function with "try": its members are declared
    /// inside it, and the whole of it starts as zero with the option ("} kept = {0};").
    /// </summary>
    private static readonly Regex KeptMembers = new(
        @"^    struct\n    \{\n(?:        [^\n]*\n)+(?=    \} kept)",
        RegexOptions.Multiline | RegexOptions.CultureInvariant);

    private static readonly string[] ZeroInitializers = { " = 0", " = NULL", " = {0}" };

    /// <summary>What a check looks like in generated C, by the option that puts it there.</summary>
    private static readonly (string Option, string[] Texts)[] CheckTexts =
    {
        ("--null-checks", new[] { "CS2X_NOT_NULL(" }),
        ("--bounds-checks", new[] { "CS2X_INDEX(" }),
        ("--cast-checks", new[] { "cs2x_cast(" }),
        ("--arithmetic-checks", new[] { "_divide(", "32_remainder(", "64_remainder(" })
    };

    private static readonly string[] OptionDefines =
    {
        CEmitter.NullChecksDefine, CEmitter.BoundsChecksDefine, CEmitter.CastChecksDefine,
        CEmitter.ArithmeticChecksDefine, CEmitter.ArgumentChecksDefine, CEmitter.StackNullingDefine
    };

    public static IEnumerable<TheoryDataRow<string>> Programs()
    {
        foreach (string app in TestEnvironment.AppNames()) yield return new TheoryDataRow<string>("Apps/" + app);
        foreach (string program in OptionAppTests.OptionPrograms()) yield return new TheoryDataRow<string>(program);
    }

    private static CEmitResult Emit(string program, COutputMode mode, BuildOptions options)
    {
        CCompileResult compiled = TestEnvironment.Transpile(program, mode, options);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        return compiled.Emit!;
    }

    /// <summary>The .c files generated from C#, by file name: everything except the native runtime, which is copied.</summary>
    private static Dictionary<string, string> GeneratedSources(CEmitResult emit)
    {
        var sources = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (string path in emit.SourceFiles)
        {
            string name = Path.GetFileName(path);
            if (name.StartsWith("cs2x_", StringComparison.Ordinal)) continue;
            sources.Add(name, TestEnvironment.NormalizeNewlines(File.ReadAllText(path)));
        }
        Assert.NotEmpty(sources);
        return sources;
    }

    private static string ProgramHeader(CEmitResult emit)
    {
        string path = Assert.Single(emit.HeaderFiles, file => !Path.GetFileName(file).StartsWith("cs2x_", StringComparison.Ordinal));
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(path));
    }

    private static int Count(string text, string value)
    {
        int count = 0;
        for (int at = text.IndexOf(value, StringComparison.Ordinal); at >= 0; at = text.IndexOf(value, at + value.Length, StringComparison.Ordinal)) count++;
        return count;
    }

    private static int Count(Dictionary<string, string> sources, string[] values)
    {
        return sources.Values.Sum(source => values.Sum(value => Count(source, value)));
    }

    /// <summary>Counts the declarations of a file that start as zero and the ones that have no initializer.</summary>
    private static (int Zeroed, int Uninitialized) CountDeclarations(string source)
    {
        int zeroed = 0;
        int uninitialized = 0;
        foreach (Match match in Declaration.Matches(KeptMembers.Replace(source, "")))
        {
            Group initializer = match.Groups["initializer"];
            if (!initializer.Success) uninitialized++;
            else if (ZeroInitializers.Contains(initializer.Value)) zeroed++;
        }
        return (zeroed, uninitialized);
    }

    [Fact]
    public void Every_option_is_off_unless_it_is_turned_on()
    {
        var options = new CEmitterOptions();
        Assert.False(options.NullChecks);
        Assert.False(options.BoundsChecks);
        Assert.False(options.CastChecks);
        Assert.False(options.ArithmeticChecks);
        Assert.False(options.ArgumentChecks);
        Assert.False(options.StackNulling);

        options.EnableAllChecks();
        Assert.True(options.NullChecks && options.BoundsChecks && options.CastChecks && options.ArithmeticChecks && options.ArgumentChecks);
        Assert.False(options.StackNulling);

        // A default build defines nothing but the garbage collector, and says nothing about options.
        CEmitResult emit = Emit("Apps/Arrays", COutputMode.MultipleFiles, BuildOptions.Default);
        Assert.Equal(Sorted(TestEnvironment.CollectorDefines), Sorted(emit.Defines));
        string header = ProgramHeader(emit);
        foreach (string define in OptionDefines) Assert.DoesNotContain(define, header);
        Assert.DoesNotContain("Built with:", header);
    }

    /// <summary>
    /// The macros a build defines, without the one that names the thread runtime of a program that
    /// uses System.Threading (Options/LockMisuse): that one comes from the program, not from an option.
    /// </summary>
    private static List<string> DefinesOfOptions(CEmitResult emit)
    {
        return emit.Defines.Where(define => !define.StartsWith("CS2X_THREADS_", StringComparison.Ordinal)).ToList();
    }

    /// <summary>The macros in one order: which macros a build defines is what the tests compare, not their order.</summary>
    private static string[] Sorted(IEnumerable<string> defines) => defines.OrderBy(define => define, StringComparer.Ordinal).ToArray();

    [Theory]
    [MemberData(nameof(Programs))]
    public void A_default_build_has_no_checks_and_does_not_zero_locals(string program)
    {
        CEmitResult emit = Emit(program, COutputMode.MultipleFiles, BuildOptions.Default);
        Assert.Equal(Sorted(TestEnvironment.CollectorDefines), Sorted(DefinesOfOptions(emit)));

        foreach (KeyValuePair<string, string> source in GeneratedSources(emit))
        {
            foreach ((string option, string[] texts) in CheckTexts)
            {
                foreach (string text in texts)
                {
                    Assert.True(!source.Value.Contains(text, StringComparison.Ordinal), $"{source.Key} contains '{text}', a check of {option}, in a default build.");
                }
            }
            Assert.True(!source.Value.Contains("cs2x_unbox(", StringComparison.Ordinal), $"{source.Key} unboxes with a check in a default build.");
            Assert.True(CountDeclarations(source.Value).Zeroed == 0, $"{source.Key} zeroes locals in a default build.");
        }
    }

    [Theory]
    [MemberData(nameof(Programs))]
    public void Each_check_option_adds_its_own_checks_and_only_those(string program)
    {
        Dictionary<string, string> plain = GeneratedSources(Emit(program, COutputMode.MultipleFiles, BuildOptions.Default));
        Dictionary<string, string> all = GeneratedSources(Emit(program, COutputMode.MultipleFiles, BuildOptions.Checks));

        foreach ((string option, string[] texts) in CheckTexts)
        {
            BuildOptions options = BuildOptions.FromArguments(new[] { option });
            CEmitResult emit = Emit(program, COutputMode.MultipleFiles, options);
            Dictionary<string, string> sources = GeneratedSources(emit);

            // The option does not add or remove code of the program: the same files and the same
            // element accesses. What it adds are the classes of the exceptions its checks raise
            // (CheckMachineryTests says which).
            Assert.Empty(plain.Keys.Except(sources.Keys));
            foreach (string added in sources.Keys.Except(plain.Keys))
            {
                Assert.True(added.StartsWith("System_", StringComparison.Ordinal) && added.EndsWith("Exception.c", StringComparison.Ordinal), $"{option} added {added}.");
            }
            Assert.True(Count(plain, new[] { "->items[" }) == Count(sources, new[] { "->items[" }), $"{option} changed the number of array element accesses.");

            // Its define reaches the C compiler and the program header, and no other option's does.
            string define = "CS2X_" + option.TrimStart('-').Replace('-', '_').ToUpperInvariant();
            Assert.Equal(Sorted(TestEnvironment.CollectorDefines.Append(define)), Sorted(DefinesOfOptions(emit)));
            Assert.Contains("#define " + define + " 1\n", ProgramHeader(emit));

            // Its checks are there as often as with every check on, and no other option's are. (Null
            // checks alone are more: with bounds checks, CS2X_INDEX also checks the array for null.)
            foreach ((string other, string[] otherTexts) in CheckTexts)
            {
                int count = Count(sources, otherTexts);
                int withAll = Count(all, otherTexts);
                if (other != option) Assert.True(count == 0, $"{option} added {count} checks of {other}.");
                else if (option == "--null-checks") Assert.True(count >= withAll, $"{option}: {count} checks, but {withAll} with --checks.");
                else Assert.True(count == withAll, $"{option}: {count} checks, but {withAll} with --checks.");
            }
        }

        // Every program has null and bounds checks to add: the core library code it uses indexes arrays.
        Assert.True(Count(all, new[] { "CS2X_NOT_NULL(" }) > 0, "The output with --checks has no null check at all.");
        Assert.True(Count(all, new[] { "CS2X_INDEX(" }) > 0, "The output with --checks has no bounds check at all.");
    }

    [Fact]
    public void An_index_is_used_directly_by_default_and_checked_with_the_options()
    {
        // Program.Largest reads values[index]; values is a parameter.
        Dictionary<string, string> Sources(BuildOptions options) => GeneratedSources(Emit("Options/SolutionWide", COutputMode.MultipleFiles, options));

        string plain = Sources(BuildOptions.Default)["Program.c"];
        Assert.Contains("largest = values->items[index];", plain);
        Assert.DoesNotContain("CS2X_INDEX", plain);
        Assert.DoesNotContain("CS2X_NOT_NULL", plain);

        string bounds = Sources(BuildOptions.BoundsChecksOnly)["Program.c"];
        Assert.Contains("largest = values->items[CS2X_INDEX(values, index)];", bounds);
        Assert.DoesNotContain("->items[index]", bounds);
        Assert.DoesNotContain("CS2X_NOT_NULL", bounds);

        string nulls = Sources(BuildOptions.NullChecksOnly)["Program.c"];
        Assert.Contains("largest = CS2X_NOT_NULL(values)->items[index];", nulls);
        Assert.DoesNotContain("CS2X_INDEX", nulls);

        // With both, CS2X_INDEX makes the null check as well (cs2x_runtime.h).
        Assert.Contains("largest = values->items[CS2X_INDEX(values, index)];", Sources(BuildOptions.Checks)["Program.c"]);
    }

    [Fact]
    public void Casts_and_divisions_are_plain_C_by_default_and_checked_with_the_options()
    {
        Dictionary<string, string> Sources(string program, BuildOptions options) => GeneratedSources(Emit(program, COutputMode.MultipleFiles, options));

        // Apps/Inheritance casts objects to classes and unboxes; Apps/Arithmetic divides.
        Assert.True(Count(Sources("Apps/Inheritance", BuildOptions.CastChecksOnly), new[] { "cs2x_cast(" }) > 0);
        Assert.True(Count(Sources("Apps/Inheritance", BuildOptions.CastChecksOnly), new[] { "cs2x_unbox(" }) > 0);
        Assert.True(Count(Sources("Apps/Inheritance", BuildOptions.Default), new[] { "CS2X_BOX_VALUE(" }) > 0);
        Assert.Equal(
            Count(Sources("Apps/Inheritance", BuildOptions.CastChecksOnly), new[] { "cs2x_unbox(" }),
            Count(Sources("Apps/Inheritance", BuildOptions.Default), new[] { "CS2X_BOX_VALUE(" }));

        Assert.True(Count(Sources("Apps/Arithmetic", BuildOptions.ArithmeticChecksOnly), new[] { "cs2x_int32_divide(", "cs2x_int32_remainder(" }) > 0);
        Assert.Equal(0, Count(Sources("Apps/Arithmetic", BuildOptions.Default), new[] { "cs2x_int32_divide(", "cs2x_int32_remainder(" }));

        // Library argument validation written in C# is inside "#if CS2X_ARGUMENT_CHECKS": String.Format
        // and Parse, which Apps/Strings uses, only test their arguments in a build with the option.
        Assert.Equal(0, Count(Sources("Apps/Strings", BuildOptions.Default), new[] { "ArgumentChecks_ThrowNull(" }));
        Assert.True(Count(Sources("Apps/Strings", BuildOptions.ArgumentChecksOnly), new[] { "ArgumentChecks_ThrowNull(" }) > 0);
    }

    [Fact]
    public void Single_file_output_defines_the_option_macros_before_the_native_runtime()
    {
        CEmitResult emit = Emit("Options/StringEnd", COutputMode.SingleFile, BuildOptions.Everything);
        string source = TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(emit.SourceFiles)));

        int firstUse = source.IndexOf("#if defined(CS2X_", StringComparison.Ordinal);
        Assert.True(firstUse >= 0, "The native runtime does not test an option macro.");
        foreach (string define in OptionDefines)
        {
            int at = source.IndexOf("#define " + define + " 1\n", StringComparison.Ordinal);
            Assert.True(at >= 0, "The single file does not define " + define + ".");
            Assert.True(at < firstUse, "The native runtime must come after the definition of " + define + ".");
        }

        // And none of them in a default build, where the only CS2X_INDEX( and CS2X_NOT_NULL( left are
        // the macros' own definitions, which the preprocessor skips.
        string plain = TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(Emit("Options/StringEnd", COutputMode.SingleFile, BuildOptions.Default).SourceFiles)));
        foreach (string define in OptionDefines) Assert.DoesNotContain("#define " + define + " 1\n", plain);
        foreach (string line in plain.Split('\n'))
        {
            if (line.Contains("CS2X_INDEX(", StringComparison.Ordinal)) Assert.StartsWith("#define CS2X_INDEX(", line);
            if (line.Contains("CS2X_NOT_NULL(", StringComparison.Ordinal)) Assert.StartsWith("#define CS2X_NOT_NULL(", line);
        }
    }

    [Theory]
    [MemberData(nameof(Programs))]
    public void Locals_are_left_alone_by_default_and_start_as_zero_with_the_option(string program)
    {
        Dictionary<string, string> bare = GeneratedSources(Emit(program, COutputMode.MultipleFiles, BuildOptions.Default));
        Dictionary<string, string> nulled = GeneratedSources(Emit(program, COutputMode.MultipleFiles, BuildOptions.StackNullingOnly));
        Assert.Equal(bare.Keys.OrderBy(name => name, StringComparer.Ordinal), nulled.Keys.OrderBy(name => name, StringComparer.Ordinal));

        int total = 0;
        foreach (KeyValuePair<string, string> source in nulled)
        {
            (int zeroed, int uninitialized) = CountDeclarations(source.Value);
            (int bareZeroed, int bareUninitialized) = CountDeclarations(bare[source.Key]);

            Assert.True(bareZeroed == 0, $"{source.Key}: {bareZeroed} local(s) are zeroed by default.");
            Assert.True(uninitialized == 0, $"{source.Key}: {uninitialized} local(s) are not zeroed with --stack-nulling.");
            Assert.True(bareUninitialized == zeroed, $"{source.Key}: {bareUninitialized} plain declaration(s) by default but {zeroed} zeroed local(s) with --stack-nulling.");
            total += zeroed;
        }
        Assert.True(total > 0, "The output with --stack-nulling has no zeroed local at all.");
    }

    [Fact]
    public void The_options_reach_every_project_and_no_project_can_change_them()
    {
        // Options/SolutionWide is three projects: the program, the Shapes library and the core library.
        // Shapes carries [module: SkipLocalsInit] and a [SkipLocalsInit] method, which is how a .NET
        // project turns the zeroing of locals off for itself. CS2X has one switch for the whole build.
        string shapes = File.ReadAllText(Path.Combine(TestEnvironment.OptionsDirectory, "Shapes", "Geometry.cs"));
        Assert.Contains("[module: System.Runtime.CompilerServices.SkipLocalsInit]", shapes);

        string bareReference(string declaration) => "    " + declaration + ";\n";
        string zeroedReference(string declaration) => "    " + declaration + " = NULL;\n";
        const string buffer = "buffer";

        var expected = new (string File, string Project, string Bare, string Zeroed, string Unchecked, string Checked)[]
        {
            ("Program.c", "the program",
                "    cs2x_int32 largest;\n", "    cs2x_int32 largest = 0;\n",
                "values->items[index]", "values->items[CS2X_INDEX(values, index)]"),
            ("Shapes_Geometry.c", "the Shapes library",
                "    Shapes_Size current;\n", "    Shapes_Size current = {0};\n",
                "current = sizes->items[i];", "current = sizes->items[CS2X_INDEX(sizes, i)];"),
            ("Shapes_Geometry.c", "the [SkipLocalsInit] method of the Shapes library",
                bareReference("cs2x_string* text"), zeroedReference("cs2x_string* text"),
                "->items[i]", "CS2X_INDEX("),
            ("System_Number.c", "the core library",
                bareReference("System_Char_Array* buffer"), zeroedReference("System_Char_Array* buffer"),
                buffer + "->items[position]", buffer + "->items[CS2X_INDEX(" + buffer + ", position)]"),
        };

        // Shapes.csproj also defines the conditional compilation symbols of two options itself.
        // Geometry.OptionsSeen adds 1 under "#if CS2X_STACK_NULLING" and 2 under "#if CS2X_BOUNDS_CHECKS".
        string project = File.ReadAllText(Path.Combine(TestEnvironment.OptionsDirectory, "Shapes", "Shapes.csproj"));
        Assert.Contains("CS2X_STACK_NULLING;CS2X_BOUNDS_CHECKS", project);

        foreach (BuildOptions options in new[] { BuildOptions.Default, BuildOptions.BoundsChecksOnly, BuildOptions.StackNullingOnly, BuildOptions.Everything })
        {
            Dictionary<string, string> sources = GeneratedSources(Emit("Options/SolutionWide", COutputMode.MultipleFiles, options));
            string geometry = sources["Shapes_Geometry.c"];
            Assert.True(geometry.Contains("seen = seen + 1;", StringComparison.Ordinal) == options.StackNulling, $"'#if CS2X_STACK_NULLING' in the Shapes library with options '{options}'");
            Assert.True(geometry.Contains("seen = seen + 2;", StringComparison.Ordinal) == options.BoundsChecks, $"'#if CS2X_BOUNDS_CHECKS' in the Shapes library with options '{options}'");
            foreach (var entry in expected)
            {
                string source = sources[entry.File];
                string where = $"{entry.File} ({entry.Project}) with options '{options}'";

                Assert.True(source.Contains(entry.Zeroed, StringComparison.Ordinal) == options.StackNulling, where + ": zeroed declaration");
                Assert.True(source.Contains(entry.Bare, StringComparison.Ordinal) == !options.StackNulling, where + ": plain declaration");
                Assert.True(source.Contains(entry.Checked, StringComparison.Ordinal) == options.BoundsChecks, where + ": checked element access");
                Assert.True(source.Contains(entry.Unchecked, StringComparison.Ordinal) == !options.BoundsChecks, where + ": unchecked element access");
            }
        }
    }

    [Fact]
    public void The_command_line_switches_select_the_options()
    {
        string project = TestEnvironment.ProgramDirectory("Options/SolutionWide");
        foreach (BuildOptions options in BuildOptions.Matrix)
        {
            string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "cli", options.Name);
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);

            var arguments = new List<string> { project, "-o", directory, "--multi-file", "--quiet" };
            arguments.AddRange(options.Arguments());
            Assert.Equal(0, TestEnvironment.CommandLine(arguments.ToArray()).ExitCode);

            string header = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "SolutionWide.h")));
            string source = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "Shapes_Geometry.c")));
            bool Defined(string define) => header.Contains("#define " + define + " 1\n", StringComparison.Ordinal);

            Assert.Equal(options.NullChecks, Defined(CEmitter.NullChecksDefine));
            Assert.Equal(options.BoundsChecks, Defined(CEmitter.BoundsChecksDefine));
            Assert.Equal(options.CastChecks, Defined(CEmitter.CastChecksDefine));
            Assert.Equal(options.ArithmeticChecks, Defined(CEmitter.ArithmeticChecksDefine));
            Assert.Equal(options.ArgumentChecks, Defined(CEmitter.ArgumentChecksDefine));
            Assert.Equal(options.StackNulling, Defined(CEmitter.StackNullingDefine));

            Assert.Equal(options.BoundsChecks, source.Contains("CS2X_INDEX(", StringComparison.Ordinal));
            Assert.Equal(options.NullChecks, source.Contains("CS2X_NOT_NULL(", StringComparison.Ordinal));
            Assert.Equal(options.StackNulling, source.Contains("    cs2x_int32 area = 0;\n", StringComparison.Ordinal));
        }
    }

    [Theory]
    [InlineData("--no-null-checks")]
    [InlineData("--no-bounds-checks")]
    [InlineData("--no-stack-nulling")]
    public void There_is_no_switch_that_turns_an_option_off(string argument)
    {
        // Off is the default, and the only switches are the ones that turn something on.
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "cli", "rejected");
        TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(TestEnvironment.ProgramDirectory("Options/SolutionWide"), "-o", directory, argument);
        Assert.Equal(2, refused.ExitCode);
        Assert.Contains($"cs2x: unknown option '{argument}'.", refused.Error);
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }
}

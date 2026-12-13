using CS2X.Core.Platforms;
using CS2X.Emitter.BrightScript;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of the BrightScript target on the Roku platforms before roku-11.5 and of a program
/// built without try and catch (AGENTS.md, "BrightScript target"; DOCS.md, "A program without
/// try and catch").
///
/// A Roku platform is Roku OS from a version on, and a program for it has only the BrightScript
/// of that version: "continue for" and "continue while" from Roku OS 11.5, and "try", "catch"
/// and "throw" from Roku OS 9.4. A program for an older platform is built without them, and
/// --no-try-catch builds a program for any platform without try and catch: nothing that is
/// thrown is caught, a finally block and the Dispose of a using statement run on every way out
/// of the body that is no error, and something thrown is reported and ends the program with
/// exit code 1. The form is the one of IntermediateSyntax (IRWithoutCatch, WithoutCatchTests).
///
/// The simulator reports Roku OS 16 and has the whole language whatever the platform is, so a
/// run does not show that a program has nothing its platform lacks. These tests read the
/// program for that (BrightScriptTestEnvironment.StatementsWith), and run it for what it does.
/// Without the simulator the tests that run a program report as skipped.
/// </summary>
public sealed class BrightScriptNoTryCatchTests
{
    private const string Program = "BrightScript/NoTryCatch";
    private const string Newest = BrightScriptTestEnvironment.PlatformName;
    private const string WithoutContinue = BrightScriptTestEnvironment.WithoutContinue;
    private const string WithoutTryCatch = BrightScriptTestEnvironment.WithoutTryCatch;

    private static readonly string[] TryWords = { "try", "catch", "throw", "endtry" };
    private static readonly string[] ContinueWords = { "continue" };

    /// <summary>True when the applications are run as BrightScript in this test run (TheoryWhen).</summary>
    public static bool InThisRun => BrightScriptTestEnvironment.InThisRun;

    private static string FreshDirectory(string name)
    {
        string directory = Path.Combine(BrightScriptTestEnvironment.ArtifactsDirectory, "cli", name);
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        return directory;
    }

    private static BrightScriptCompileResult Build(string platform, bool noTryCatch = false)
    {
        return BrightScriptTestEnvironment.Transpile(Program, BuildOptions.Default, platform: platform, noTryCatch: noTryCatch);
    }

    /// <summary>The lines of a function of the program, from its first line to its "end function" or "end sub".</summary>
    private static string[] Function(BrightScriptCompileResult compiled, string name)
    {
        string[] lines = BrightScriptTestEnvironment.Program(compiled).Split('\n');
        int start = Array.FindIndex(lines, line => line.StartsWith("function " + name + "(", StringComparison.Ordinal) || line.StartsWith("sub " + name + "(", StringComparison.Ordinal));
        Assert.True(start >= 0, "The program has no function '" + name + "'.");
        int end = Array.FindIndex(lines, start, line => line is "end function" or "end sub");
        return lines[start..(end + 1)];
    }

    // ---- The platforms ------------------------------------------------------------------------------

    [Fact]
    public void A_Roku_platform_is_Roku_OS_from_a_version_on_and_the_version_says_what_its_BrightScript_has()
    {
        RokuPlatform[] platforms = PlatformCatalog.All.OfType<RokuPlatform>().ToArray();
        Assert.Equal(new[] { "roku-11.5", "roku-9.4", "roku-7.0" }, platforms.Select(platform => platform.Name));
        Assert.Equal(new[] { (11, 5), (9, 4), (7, 0) }, platforms.Select(platform => (platform.Major, platform.Minor)));
        Assert.Same(platforms[0], BrightScriptCompiler.DefaultPlatform);
        Assert.Equal(new[] { Newest, WithoutContinue, WithoutTryCatch }, platforms.Select(platform => platform.Name));

        // "continue for" and "continue while": Roku OS 11.5. "try", "catch" and "throw": Roku OS 9.4.
        Assert.Equal(new[] { true, false, false }, platforms.Select(BrightScriptEmitter.HasContinue));
        Assert.Equal(new[] { true, true, false }, platforms.Select(BrightScriptEmitter.HasTryCatch));
        Assert.All(platforms, platform => Assert.False(PlatformCatalog.AllowsBoehm(platform)));

        // A build has try and catch when its platform has them and it was not asked to do without.
        foreach (RokuPlatform platform in platforms)
        {
            Assert.Equal(BrightScriptEmitter.HasTryCatch(platform), BrightScriptEmitter.WritesTryCatch(new BrightScriptEmitterOptions { Platform = platform }));
            Assert.False(BrightScriptEmitter.WritesTryCatch(new BrightScriptEmitterOptions { Platform = platform, NoTryCatch = true }));
        }
        Assert.True(BrightScriptEmitter.WritesTryCatch(null));
        Assert.True(BrightScriptEmitter.WritesTryCatch(new BrightScriptEmitterOptions()));
        Assert.False(BrightScriptEmitter.WritesTryCatch(new BrightScriptEmitterOptions { NoTryCatch = true }));
    }

    [Fact]
    public void Every_project_of_a_build_without_try_and_catch_has_a_symbol_that_says_so()
    {
        Assert.Equal("CS2X_NO_TRY_CATCH", BrightScriptEmitter.NoTryCatchSymbol);
        Assert.False(BrightScriptEmitter.BuildSymbols(null)["CS2X_NO_TRY_CATCH"]);
        Assert.False(BrightScriptEmitter.BuildSymbols(new BrightScriptEmitterOptions { Platform = BrightScriptTestEnvironment.Find(Newest) })["CS2X_NO_TRY_CATCH"]);
        Assert.False(BrightScriptEmitter.BuildSymbols(new BrightScriptEmitterOptions { Platform = BrightScriptTestEnvironment.Find(WithoutContinue) })["CS2X_NO_TRY_CATCH"]);
        Assert.True(BrightScriptEmitter.BuildSymbols(new BrightScriptEmitterOptions { Platform = BrightScriptTestEnvironment.Find(WithoutTryCatch) })["CS2X_NO_TRY_CATCH"]);
        Assert.True(BrightScriptEmitter.BuildSymbols(new BrightScriptEmitterOptions { NoTryCatch = true })["CS2X_NO_TRY_CATCH"]);
    }

    // ---- What a program has ---------------------------------------------------------------------------

    [Theory]
    [InlineData(Newest, false, true, true)]
    [InlineData(WithoutContinue, false, true, false)]
    [InlineData(WithoutTryCatch, false, false, false)]
    [InlineData(Newest, true, false, true)]
    [InlineData(WithoutContinue, true, false, false)]
    [InlineData(WithoutTryCatch, true, false, false)]
    public void A_program_has_only_the_BrightScript_of_its_platform_and_no_try_and_catch_when_built_without(string platform, bool noTryCatch, bool hasTry, bool hasContinue)
    {
        BrightScriptCompileResult compiled = Build(platform, noTryCatch);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        Assert.Equal(platform, compiled.Emit!.Platform.Name);
        BrightScriptTestEnvironment.AssertFiles(compiled.Emit);
        Assert.StartsWith(
            "' NoTryCatch: generated by CS2X (BrightScript emitter). Do not edit; change the C# source instead.\n" +
            $"' Platform: {platform} ({compiled.Emit.Platform.Description}).\n",
            BrightScriptTestEnvironment.Source(compiled));

        // The whole file, runtime included. The program has try, catch, finally, using, throw and continue in every kind of loop.
        List<string> tries = BrightScriptTestEnvironment.StatementsWith(compiled, TryWords);
        List<string> continues = BrightScriptTestEnvironment.StatementsWith(compiled, ContinueWords);
        if (hasTry)
        {
            Assert.Contains("try", tries);
            Assert.Contains("end try", tries);
            Assert.Contains(tries, statement => statement.StartsWith("catch ", StringComparison.Ordinal));
            Assert.Contains(tries, statement => statement.StartsWith("throw ", StringComparison.Ordinal));
        }
        else
        {
            Assert.Empty(tries);
        }
        if (hasContinue) Assert.Contains("continue while", continues);
        else Assert.Empty(continues);

        // What it prints is what .NET prints: no error is thrown in this run.
        BrightScriptTestEnvironment.SkipWithoutSimulator();
        ProcessResult run = BrightScriptTestEnvironment.Run(compiled);
        Assert.Equal(BrightScriptTestEnvironment.ExpectedOutput(Program, BuildOptions.Default), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.Equal("", run.StandardError);
        Assert.Equal(0, run.ExitCode);
    }

    [Fact]
    public void The_program_of_the_default_build_is_the_one_it_was_before_the_older_platforms()
    {
        // roku-11.5 without the option: try, catch and continue as BrightScript has them.
        BrightScriptCompileResult compiled = Build(Newest);
        Assert.Equal(
            new[]
            {
                "function Program_ContinueWhile() as integer",
                "    i = 0",
                "    sum = 0",
                "    while i < 10",
                "        i++",
                "        if i = 3 then",
                "            continue while",
                "        end if",
                "        if i = 5 then",
                "            sum += 1000",
                "            continue while",
                "        end if",
                "        sum += i",
                "    end while",
                "    return sum",
                "end function"
            },
            Function(compiled, "Program_ContinueWhile"));
        Assert.Equal(
            new[]
            {
                "function Program_UsingAtEnd(value as integer) as integer",
                "    only = Resource__ctor(Resource_new(), \"only\")",
                "    f1 = 0",
                "    try",
                "        cs2x_console_write_line(\"using \" + cs2x_str(System_Int32_ToString(value)))",
                "        t3 = value * 3",
                "        f1 = 2",
                "    catch e2",
                "        f1 = 1",
                "    end try",
                "    Resource_Dispose(only)",
                "    if f1 = 1 then",
                "        throw e2",
                "    else if f1 = 2 then",
                "        return t3",
                "    end if",
                "end function"
            },
            Function(compiled, "Program_UsingAtEnd"));

        // The platform before it differs in "continue" alone.
        BrightScriptCompileResult older = Build(WithoutContinue);
        foreach (string name in new[] { "Program_UsingAtEnd", "Program_Classify", "Program_Throw", "Program_Plain", "Program_Lock", "Main" })
        {
            Assert.Equal(Function(compiled, name), Function(older, name));
        }
        Assert.NotEqual(Function(compiled, "Program_ContinueWhile"), Function(older, "Program_ContinueWhile"));
    }

    // ---- continue -------------------------------------------------------------------------------------

    [Theory]
    [InlineData(WithoutContinue)]
    [InlineData(WithoutTryCatch)]
    public void A_platform_without_continue_ends_the_round_where_continue_stands(string platform)
    {
        BrightScriptCompileResult compiled = Build(platform);

        // What follows an "if" that continues is the other branch of that "if".
        Assert.Equal(
            new[]
            {
                "function Program_ContinueWhile() as integer",
                "    i = 0",
                "    sum = 0",
                "    while i < 10",
                "        i++",
                "        if not (i = 3) then",
                "            if i = 5 then",
                "                sum += 1000",
                "            else",
                "                sum += i",
                "            end if",
                "        end if",
                "    end while",
                "    return sum",
                "end function"
            },
            Function(compiled, "Program_ContinueWhile"));

        // The end part of a "for" runs after the round, also after a round that "continue" ended.
        Assert.Equal(
            new[]
            {
                "function Program_ContinueFor() as integer",
                "    sum = 0",
                "    i = 0",
                "    while i < 10",
                "        if not ((i and 1) = 1) then",
                "            sum += i",
                "        end if",
                "        i++",
                "    end while",
                "    return sum",
                "end function"
            },
            Function(compiled, "Program_ContinueFor"));

        // A continue that statements follow which are not in its own "if": the round is a loop of one round, which the continue leaves.
        Assert.Equal(
            new[]
            {
                "function Program_ContinueDeep() as integer",
                "    sum = 0",
                "    i = 0",
                "    while i < 6",
                "        while true",
                "            if i > 1 then",
                "                if i = 3 then",
                "                    exit while",
                "                end if",
                "                sum += 10",
                "            end if",
                "            sum += 1",
                "            exit while",
                "        end while",
                "        i++",
                "    end while",
                "    return sum",
                "end function"
            },
            Function(compiled, "Program_ContinueDeep"));
    }

    // ---- try, catch, finally and using ----------------------------------------------------------------

    [Theory]
    [InlineData(WithoutTryCatch, false)]
    [InlineData(Newest, true)]
    public void Without_try_and_catch_a_finally_block_and_a_Dispose_run_on_every_way_out_that_is_no_error(string platform, bool noTryCatch)
    {
        BrightScriptCompileResult compiled = Build(platform, noTryCatch);

        // Returns anywhere in the body: each says that it left the body and leaves the block around it; the finally block
        // follows the block, and then the return is carried out.
        Assert.Equal(
            new[]
            {
                "function Program_Classify(value as integer)",
                "    left0 = 0",
                "    while true",
                "        if value < 0 then",
                "            result0 = \"negative\"",
                "            left0 = 1",
                "            exit while",
                "        end if",
                "        if value = 0 then",
                "            result0 = \"zero\"",
                "            left0 = 1",
                "            exit while",
                "        end if",
                "        cs2x_console_write_line(\"positive \" + cs2x_str(System_Int32_ToString(value)))",
                "        exit while",
                "    end while",
                "    cs2x_console_write_line(\"classified \" + cs2x_str(System_Int32_ToString(value)))",
                "    if left0 = 1 then",
                "        return result0",
                "    end if",
                "    return \"positive\"",
                "end function"
            },
            Function(compiled, "Program_Classify"));

        // A return that ends the body: its value is evaluated in the body, and returned after the Dispose.
        Assert.Equal(
            new[]
            {
                "function Program_UsingAtEnd(value as integer) as integer",
                "    only = Resource__ctor(Resource_new(), \"only\")",
                "    cs2x_console_write_line(\"using \" + cs2x_str(System_Int32_ToString(value)))",
                "    result0 = value * 3",
                "    Resource_Dispose(only)",
                "    return result0",
                "end function"
            },
            Function(compiled, "Program_UsingAtEnd"));

        // No jump leaves the body: the body, then the finally block. The catch clause is gone.
        Assert.Equal(
            new[]
            {
                "function Program_Plain(value as integer) as integer",
                "    result = 0",
                "    result = value * 2",
                "    m.Program_finally++",
                "    return result",
                "end function"
            },
            Function(compiled, "Program_Plain"));

        // "throw" reports the exception and ends the program: the catch clause and the finally block are not reached by it.
        Assert.Equal(
            new[]
            {
                "sub Program_Throw(what)",
                "    cs2x_console_write_line(\"before\")",
                "    if Len(what) > 0 then",
                "        cs2x_unhandled(System_InvalidOperationException__ctor__String(System_InvalidOperationException_new(), what))",
                "    end if",
                "    cs2x_console_write_line(\"not thrown\")",
                "    cs2x_console_write_line(\"finally\")",
                "end sub"
            },
            Function(compiled, "Program_Throw"));

        // The program starts without a try of its own.
        Assert.DoesNotContain("try", Function(compiled, "Main").Select(line => line.Trim()));
        Assert.Contains("\nsub cs2x_unhandled(ex as object)\n", BrightScriptTestEnvironment.Source(compiled));
    }

    [Theory]
    [InlineData(Newest, false, true)]
    [InlineData(WithoutContinue, false, true)]
    [InlineData(WithoutTryCatch, false, false)]
    [InlineData(Newest, true, false)]
    [InlineData(WithoutContinue, true, false)]
    public void Something_thrown_is_caught_in_a_build_with_try_and_ends_the_program_in_a_build_without(string platform, bool noTryCatch, bool caught)
    {
        BrightScriptCompileResult compiled = Build(platform, noTryCatch);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        BrightScriptTestEnvironment.SkipWithoutSimulator();

        // With an argument the program throws an exception in a try statement with a catch clause for it and a finally block.
        string expected = BrightScriptTestEnvironment.ExpectedOutput(Program, BuildOptions.Default);
        ProcessResult run = BrightScriptTestEnvironment.Run(compiled, "boom");
        if (caught)
        {
            Assert.Equal(expected + "before\ncaught boom\nfinally\nafter the throw\n", TestEnvironment.NormalizeNewlines(run.StandardOutput));
            Assert.Equal("", run.StandardError);
            Assert.Equal(0, run.ExitCode);
        }
        else
        {
            // Nothing catches it: it is reported as an exception no code caught, and the program ends there with exit code 1.
            Assert.Equal(expected + "before\n", TestEnvironment.NormalizeNewlines(run.StandardOutput));
            Assert.Equal("Unhandled exception. System.InvalidOperationException: boom\n", TestEnvironment.NormalizeNewlines(run.StandardError));
            Assert.Equal(1, run.ExitCode);
        }
    }

    // ---- The command line -------------------------------------------------------------------------------

    [Fact]
    public void The_command_line_builds_without_try_and_catch_for_an_older_platform_and_with_the_option()
    {
        string project = TestEnvironment.ProgramDirectory(Program);

        string older = FreshDirectory("no-try-catch-" + WithoutTryCatch);
        Assert.Equal(0, TestEnvironment.CommandLine(project, "--target", "brightscript", "--platform", WithoutTryCatch, "-o", older, "-q").ExitCode);
        Assert.Equal(BrightScriptTestEnvironment.Source(Build(WithoutTryCatch)), TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(older, "source", "NoTryCatch.brs"))));

        string option = FreshDirectory("no-try-catch-option");
        Assert.Equal(0, TestEnvironment.CommandLine(project, "--no-try-catch", "--target", "brightscript", "-o", option, "-q").ExitCode);
        Assert.Equal(BrightScriptTestEnvironment.Source(Build(Newest, noTryCatch: true)), TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(option, "source", "NoTryCatch.brs"))));

        // On a platform that has no try and catch the option changes nothing.
        string both = FreshDirectory("no-try-catch-both");
        Assert.Equal(0, TestEnvironment.CommandLine(project, "--target", "brightscript", "--platform", WithoutTryCatch, "--no-try-catch", "-o", both, "-q").ExitCode);
        Assert.Equal(File.ReadAllText(Path.Combine(older, "source", "NoTryCatch.brs")), File.ReadAllText(Path.Combine(both, "source", "NoTryCatch.brs")));

        // --run gives the exit code of the program: 1 for something thrown.
        BrightScriptTestEnvironment.SkipWithoutSimulator();
        string run = FreshDirectory("no-try-catch-run");
        TestEnvironment.CommandLineResult thrown = TestEnvironment.CommandLine(project, "--target", "brightscript", "--no-try-catch", "-o", run, "--run", "--quiet", "--", "boom");
        Assert.Equal(1, thrown.ExitCode);
        Assert.EndsWith("\nfinally\nbefore\n", thrown.Output);
        Assert.Contains("Unhandled exception. System.InvalidOperationException: boom\n", thrown.Error);
    }

    [Theory]
    [InlineData(null, "c")]
    [InlineData("c", "c")]
    [InlineData("js", "js")]
    [InlineData("java", "java")]
    [InlineData("python", "python")]
    public void The_option_is_for_the_BrightScript_target_only(string? target, string name)
    {
        // C has setjmp, and JavaScript, Java and Python have exceptions of their own. A C program without try and catch is
        // for embedded platforms, which do not exist yet: nothing of it is built.
        foreach (bool targetFirst in new[] { true, false })
        {
            string directory = FreshDirectory("no-try-catch-" + (target ?? "none") + (targetFirst ? "" : "-after"));
            var arguments = new List<string> { TestEnvironment.ProgramDirectory(Program), "-o", directory };
            if (targetFirst && target != null) arguments.AddRange(new[] { "--target", target });
            arguments.Add("--no-try-catch");
            if (!targetFirst && target != null) arguments.AddRange(new[] { "--target", target });

            TestEnvironment.CommandLineResult refused = TestEnvironment.CommandLine(arguments.ToArray());
            Assert.Equal(2, refused.ExitCode);
            Assert.Equal($"cs2x: option '--no-try-catch' is not for target '{name}': a program without try and catch can only be built for the target brightscript.\n", refused.Error);
            Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
        }
    }
}

/// <summary>
/// The applications of Tests/Apps on the Roku platforms before roku-11.5, built without any
/// run-time check but the ones an application requires, as BrightScriptAppTests builds them for
/// roku-11.5.
///
/// roku-9.4 has try and catch, and every application prints what it prints on roku-11.5. A
/// program for roku-7.0 is built without try and catch: an application that never throws
/// prints the same, and one that throws prints the same up to its first throw and ends there
/// with the exception as one nothing caught and exit code 1 (<see cref="EndsAtItsFirstThrow"/>).
/// No program has a statement its platform lacks: the simulator would run it all the same, so
/// the program is read for it.
/// </summary>
public sealed class BrightScriptPlatformAppTests
{
    /// <summary>True when the applications are run as BrightScript in this test run (TheoryWhen).</summary>
    public static bool InThisRun => BrightScriptTestEnvironment.InThisRun;

    /// <summary>
    /// The applications that throw, each with the first exception it throws: built without try
    /// and catch such an application ends there. Every other application runs to its end.
    /// </summary>
    public static readonly IReadOnlyDictionary<string, string> EndsAtItsFirstThrow = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["AccessorWrites"] = "System.InvalidOperationException: thrown",
        ["ArgumentChecks"] = "System.IndexOutOfRangeException: Index was outside the bounds of the array.",
        ["BoundsChecks"] = "System.IndexOutOfRangeException: Index was outside the bounds of the array.",
        ["EvaluationOrderNull"] = "System.NullReferenceException: Object reference not set to an instance of an object.",
        ["EvaluationOrderRange"] = "System.IndexOutOfRangeException: Index was outside the bounds of the array.",
        ["Exceptions"] = "AppException: failure 3",
        ["Indexing"] = "System.NullReferenceException: Object reference not set to an instance of an object.",
        ["Lists"] = "System.InvalidOperationException: T-2",
        ["Long"] = "System.InvalidOperationException: thrown",
        ["NamedArguments"] = "System.InvalidOperationException: second",
        ["NullableChecks"] = "System.InvalidOperationException: Nullable object must have a value.",
        ["Nullables"] = "System.Exception: no value",
        ["Scopes"] = "System.Exception: out",
        ["StructAliases"] = "System.InvalidOperationException: stop",
        ["StructResults"] = "System.InvalidOperationException: bottom",
        ["ThrowExpressions"] = "Missing: empty name",
        ["TryCollect"] = "System.InvalidOperationException: fail 1",
        ["TryStructs"] = "System.InvalidOperationException: no",
        ["Unwinding"] = "System.ArgumentNullException: Value cannot be null. (Parameter 'values')",
        ["Using"] = "System.InvalidOperationException: with null"
    };

    public static IEnumerable<TheoryDataRow<string>> Apps()
    {
        foreach (string app in BrightScriptTestEnvironment.AppNames()) yield return new TheoryDataRow<string>(app);
    }

    [Fact]
    public void The_applications_that_end_at_their_first_throw_are_applications()
    {
        Assert.Empty(EndsAtItsFirstThrow.Keys.Except(BrightScriptTestEnvironment.AppNames()));
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Apps))]
    public void Runs_on_a_platform_without_continue_and_prints_the_expected_output(string app)
    {
        string program = "Apps/" + app;
        BuildOptions options = TestEnvironment.RequiredOptions(program);
        BrightScriptCompileResult compiled = BrightScriptTestEnvironment.Transpile(program, options, platform: BrightScriptTestEnvironment.WithoutContinue);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        Assert.Empty(BrightScriptTestEnvironment.StatementsWith(compiled, "continue"));

        BrightScriptTestEnvironment.AssertRuns(program, options, platform: BrightScriptTestEnvironment.WithoutContinue);
    }

    [TheoryWhen(nameof(InThisRun))]
    [MemberData(nameof(Apps))]
    public void Runs_on_a_platform_without_try_and_catch_to_its_end_or_to_its_first_throw(string app)
    {
        string program = "Apps/" + app;
        BuildOptions options = TestEnvironment.RequiredOptions(program);
        BrightScriptCompileResult compiled = BrightScriptTestEnvironment.Transpile(program, options, platform: BrightScriptTestEnvironment.WithoutTryCatch);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        Assert.Equal(BrightScriptTestEnvironment.WithoutTryCatch, compiled.Emit!.Platform.Name);
        Assert.Empty(BrightScriptTestEnvironment.StatementsWith(compiled, "try", "catch", "throw", "endtry", "continue"));

        if (!EndsAtItsFirstThrow.TryGetValue(app, out string? exception))
        {
            BrightScriptTestEnvironment.AssertRuns(program, options, platform: BrightScriptTestEnvironment.WithoutTryCatch);
            return;
        }

        BrightScriptTestEnvironment.SkipWithoutSimulator();
        ProcessResult run = BrightScriptTestEnvironment.Run(compiled);
        string expected = BrightScriptTestEnvironment.ExpectedOutput(program, options);
        string printed = TestEnvironment.NormalizeNewlines(run.StandardOutput);
        Assert.True(printed.Length < expected.Length, "The application printed everything: it does not end at a throw.");
        Assert.StartsWith(printed, expected);
        Assert.Equal("Unhandled exception. " + exception + "\n", TestEnvironment.NormalizeNewlines(run.StandardError));
        Assert.Equal(1, run.ExitCode);
    }
}

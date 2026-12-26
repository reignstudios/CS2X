using System.Globalization;
using CS2X.Core.Tools;
using CS2X.Emitter.BrightScript;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// What the core libraries of JavaScript, Java, Python and BrightScript have of the members
/// CoreLibraryTests tests on C (DOCS.md, "The core library: differences from .NET"):
/// System.Diagnostics.Stopwatch with System.TimeSpan, Environment.ProcessorCount and Array.Clone.
/// Each target has them in the form that is native to it, and these tests say which.
///
/// The clock and the number of processors are the programs of the C target, Tests/C/Stopwatch
/// and Tests/C/Processors, run on each of these targets as well. Array.Clone is the program
/// Tests/Apps/ArrayClone, which the tests of every target run with every option; here is what
/// the generated code of it is.
/// </summary>
public sealed class CoreLibraryTargetTests
{
    private const string Stopwatch = "C/Stopwatch";
    private const string Processors = "C/Processors";
    private const string ArrayClone = "Apps/ArrayClone";

    // ---- Stopwatch and TimeSpan ----------------------------------------------------------------------

    [Theory]
    [InlineData(null)] // --compiler js: a program for every engine
    [InlineData("node-4")] // --compiler js-node-4
    public void JavaScript_measures_time_and_prints_a_TimeSpan_as_dotnet_does(string? engine)
    {
        JSTestEnvironment.SkipWithoutNode();
        JSTestEnvironment.AssertRuns(Stopwatch, BuildOptions.Default, engine);
    }

    [Fact]
    public void JavaScript_takes_the_finest_clock_the_engine_has()
    {
        string script = JSTestEnvironment.Script(JSTestEnvironment.Transpile(Stopwatch, BuildOptions.Default));

        // The clock is chosen once, and a count is ticks of 100 nanoseconds in the two halves of a long.
        Assert.Contains(
            "var cs2x_clock = typeof performance === \"object\" && performance !== null && typeof performance.now === \"function\" ? 1 : cs2x_node && typeof process.hrtime === \"function\" ? 2 : 0;",
            script);
        string timestamp = JSTestEnvironment.Function(script, "cs2x_stopwatch_timestamp");
        Assert.Contains("ticks = Math.floor(performance.now() * 10000);", timestamp);
        Assert.Contains("ticks = time[0] * 10000000 + Math.floor(time[1] / 100);", timestamp);
        Assert.Contains("ticks = Date.now() * 10000;", timestamp);
        Assert.Contains("cs2x_hi = Math.floor(ticks / 4294967296) | 0;", timestamp);
    }

    [Fact]
    public void Java_measures_time_and_prints_a_TimeSpan_as_dotnet_does()
    {
        JavaTestEnvironment.SkipWithoutJdk();
        JavaTestEnvironment.AssertRuns(Stopwatch, BuildOptions.Default);
    }

    [Fact]
    public void Java_reads_the_clock_of_the_virtual_machine_where_the_Stopwatch_reads_it()
    {
        string source = JavaTestEnvironment.Source(JavaTestEnvironment.Transpile(Stopwatch, BuildOptions.Default), "system/diagnostics/Stopwatch.java");
        Assert.Contains("java.lang.System.nanoTime()", source);
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void Python_measures_time_and_prints_a_TimeSpan_as_dotnet_does(string platform)
    {
        PythonTestEnvironment.SkipWithoutPython(platform);
        PythonTestEnvironment.AssertRuns(Stopwatch, BuildOptions.Default, platform);
    }

    [Theory]
    [InlineData("python-3.4", "cs2x_clock = time.perf_counter\n", "time.clock")]
    [InlineData("python-2.7", "cs2x_clock = time.clock if sys.platform == \"win32\" else time.time\n", "perf_counter")]
    public void Python_has_the_clock_of_its_version_and_not_the_one_of_the_other(string platform, string has, string lacks)
    {
        string runtime = PythonTestEnvironment.Runtime(PythonTestEnvironment.Transpile(Stopwatch, BuildOptions.Default, platform));
        Assert.Contains(has, runtime);
        Assert.DoesNotContain(lacks, runtime);
        Assert.Contains("def cs2x_stopwatch_timestamp():\n    return int(cs2x_clock() * 10000000.0)\n", runtime);
    }

    [Theory]
    [InlineData("roku-11.5")]
    [InlineData("roku-7.1")]
    public void BrightScript_measures_time_in_milliseconds_and_prints_a_TimeSpan_with_its_own_numbers(string platform)
    {
        // expected.brightscript.txt: a double is printed with six digits, and the clock is not a fine one.
        BrightScriptTestEnvironment.AssertRuns(Stopwatch, BuildOptions.Default, platform: platform);
    }

    [Fact]
    public void BrightScript_keeps_one_roTimespan_and_only_for_a_program_that_reads_the_clock()
    {
        string runtime = BrightScriptTestEnvironment.Runtime(BrightScriptTestEnvironment.Transpile(Stopwatch, BuildOptions.Default));
        Assert.Contains("if g.cs2x_clock = invalid then g.cs2x_clock = CreateObject(\"roTimespan\")", runtime);
        Assert.Contains("count& = g.cs2x_clock.TotalMilliseconds()", runtime);

        // Nothing is made when a program starts: the clock is made by the first reading, there and nowhere else.
        Assert.Equal(runtime.IndexOf("roTimespan", StringComparison.Ordinal), runtime.LastIndexOf("roTimespan", StringComparison.Ordinal));
    }

    // ---- Environment.ProcessorCount ------------------------------------------------------------------

    private static int Count(ProcessResult run)
    {
        Assert.True(run.ExitCode == 0, $"Exit code {run.ExitCode}.\nStandard error:\n{run.StandardError}");
        int count = int.Parse(TestEnvironment.NormalizeNewlines(run.StandardOutput).Trim(), CultureInfo.InvariantCulture);
        Assert.True(count >= 1 && count <= 4096, $"{count} processors.");
        return count;
    }

    [Fact]
    public void JavaScript_says_how_many_processors_nodejs_has()
    {
        JSTestEnvironment.SkipWithoutNode();

        // node.js takes from the number what an affinity mask takes, as .NET does, and not the quota of a container.
        int count = Count(JSTestEnvironment.Run(JSTestEnvironment.Transpile(Processors, BuildOptions.Default)));
        Assert.True(count >= Environment.ProcessorCount, $"{count} processors, and .NET says {Environment.ProcessorCount}.");
    }

    [Fact]
    public void Java_says_how_many_processors_the_virtual_machine_has()
    {
        JavaTestEnvironment.SkipWithoutJdk();

        // The Java virtual machine takes from the number what .NET takes; the two round the quota of a container
        // in their own way, so they are compared where there is none.
        int count = Count(JavaTestEnvironment.Run(JavaTestEnvironment.Build(JavaTestEnvironment.Transpile(Processors, BuildOptions.Default))));
        if (OperatingSystem.IsWindows()) Assert.Equal(Environment.ProcessorCount, count);
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void Python_says_how_many_processors_the_machine_has(string platform)
    {
        PythonTestEnvironment.SkipWithoutPython(platform);

        // Python counts the processors of the machine, whatever limit the process has: never below what .NET says.
        int count = Count(PythonTestEnvironment.Run(PythonTestEnvironment.Transpile(Processors, BuildOptions.Default, platform)));
        Assert.True(count >= Environment.ProcessorCount, $"{count} processors, and .NET says {Environment.ProcessorCount}.");
    }

    [Fact]
    public void BrightScript_says_one_processor()
    {
        BrightScriptCompileResult compiled = BrightScriptTestEnvironment.Transpile(Processors, BuildOptions.Default);
        BrightScriptTestEnvironment.SkipWithoutSimulator();
        Assert.Equal(1, Count(BrightScriptTestEnvironment.Run(compiled)));
    }

    // ---- Array.Clone ---------------------------------------------------------------------------------

    [Fact]
    public void JavaScript_clones_an_array_by_its_kind()
    {
        string clone = JSTestEnvironment.Function(JSTestEnvironment.Script(JSTestEnvironment.Transpile(ArrayClone, BuildOptions.Default)), "cs2x_array_clone");

        // Numbers as one block, structs value by value, references with slice.
        Assert.Contains("result = new array.constructor(array);", clone);
        Assert.Contains("result[i] = first.$copy(new first.constructor(), array[i]);", clone);
        Assert.Contains("result = array.slice();", clone);
    }

    [Fact]
    public void Java_clones_an_array_with_the_clone_of_the_Java_array()
    {
        string arrays = JavaTestEnvironment.Source(JavaTestEnvironment.Transpile(ArrayClone, BuildOptions.Default), "cs2x/runtime/Arrays.java");
        Assert.Contains("if (array instanceof int[] values) return values.clone();", arrays);
        Assert.Contains("for (int i = 0; i < result.length; i++) result[i] = (Value)result[i].$copy();", arrays);
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void Python_writes_the_slice_where_the_call_says_what_the_array_holds(string platform)
    {
        string program = PythonTestEnvironment.Program(PythonTestEnvironment.Transpile(ArrayClone, BuildOptions.Default, platform));

        // Numbers and references: the slice of the whole list. Structs: a new object each, by the function of the struct.
        Assert.Contains("    copy = numbers[:]\n", program);
        Assert.Contains("    same = nodes[:]\n", program);
        Assert.Contains("    rowsCopy = rows[:]\n", program);
        Assert.Contains("    moved = cs2x_array_clone_structs(lights, Light_clone)\n", program);
        Assert.Contains("    spotsCopy = cs2x_array_clone_structs(spots, Spot_clone)\n", program);

        // An array that is known as an Array only: the function of the runtime finds out what it holds.
        Assert.Contains("    cloned = cs2x_array_clone(array)\n", program);
        Assert.Contains("    through = cs2x_array_clone(plain)\n", program);
    }

    [Fact]
    public void Python_keeps_the_class_of_an_array_that_says_what_it_is()
    {
        // With cast checks an array is an object of a class that derives from list, and a slice of it would be a list.
        string program = PythonTestEnvironment.Program(PythonTestEnvironment.Transpile(ArrayClone, BuildOptions.CastChecksOnly));
        Assert.Contains("cs2x_array_clone(numbers)", program);
        Assert.Contains("cs2x_array_clone(lights)", program);
        Assert.DoesNotContain("[:]", program);
        Assert.DoesNotContain("cs2x_array_clone_structs", program);
    }

    [Fact]
    public void BrightScript_names_the_function_for_what_the_array_holds()
    {
        BrightScriptCompileResult compiled = BrightScriptTestEnvironment.Transpile(ArrayClone, BuildOptions.Default);
        string program = BrightScriptTestEnvironment.Program(compiled);
        Assert.Contains("copy = cs2x_array_clone_plain(numbers)\n", program);
        Assert.Contains("same = cs2x_array_clone_plain(nodes)\n", program);
        Assert.Contains("moved = cs2x_array_clone_structs(lights, Light_clone)\n", program);
        Assert.Contains("spotsCopy = cs2x_array_clone_structs(spots, Spot_clone)\n", program);
        Assert.Contains("cloned = cs2x_array_clone(array)\n", program);
        Assert.Contains("through = cs2x_array_clone(plain)\n", program);

        // Numbers and references are appended to the new array in one call of BrightScript.
        Assert.Contains("    made.Append(source)\n", BrightScriptTestEnvironment.Runtime(compiled));
    }
}

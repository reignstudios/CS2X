using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// What a CS2X program does differently from .NET at run time, as DOCS.md says under "Runtime
/// differences from .NET": the programs under Tests/Runtime, on every target. Their
/// expected.txt is what CS2X prints and dotnet.txt is what .NET prints, so a change to either
/// is noticed here.
///
/// StaticConstructorOrder: CS2X runs every static constructor of the program once, before
/// Main, in an order the text of the program decides, and .NET runs each when its type is
/// first used.
///
/// StaticConstructorThread: a static constructor that starts a thread and waits for it, while
/// the thread needs the type. .NET hangs; in CS2X no thread waits for a static constructor.
///
/// Numbers: what a number does when it leaves the range of its type (DOCS.md, "Numbers on each
/// target"). No target makes its numbers overflow as those of C# do. Java prints what .NET
/// prints, the JavaScript target has its own output (expected.js.txt) and so have the Python
/// target (expected.python.txt) and the BrightScript target (expected.brightscript.txt). In C a signed integer that leaves its range is undefined
/// behaviour, so C has no output to expect for the numbers as they come and is built without
/// that part (Runtime/NumbersByHand). With the cast or the mask the program writes by hand
/// every target prints what .NET prints.
/// </summary>
public sealed class RuntimeDifferenceTests
{
    private const string StaticConstructorOrder = "Runtime/StaticConstructorOrder";
    private const string StaticConstructorThread = "Runtime/StaticConstructorThread";
    private const string Numbers = "Runtime/Numbers";
    private const string NumbersByHand = "Runtime/NumbersByHand";

    private static string Text(string program, string file)
    {
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(TestEnvironment.ProgramDirectory(program), file)));
    }

    [Theory]
    [InlineData("gcc", false)]
    [InlineData("clang", false)]
    [InlineData("msvc", false)]
    [InlineData("gcc", true)]
    [InlineData("clang", true)]
    [InlineData("msvc", true)]
    public void C_runs_every_static_constructor_before_Main_in_the_documented_order(string compiler, bool multiFile)
    {
        AssertRunsOnC(StaticConstructorOrder, compiler, multiFile);
    }

    private static void AssertRunsOnC(string program, string compiler, bool multiFile, string? expected = null)
    {
        CToolchain? toolchain = CToolchainLocator.Find(compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");

        CCompileResult compiled = TestEnvironment.Transpile(program, multiFile ? COutputMode.MultipleFiles : COutputMode.SingleFile, BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));

        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain!);
        Assert.True(built.Success, $"Building with {compiler} failed:\n{built.Log}");
        // No compiler is told that a signed integer wraps around: an overflow is undefined behaviour in generated C.
        Assert.DoesNotContain("wrapv", built.Log);

        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
        Assert.Equal(expected ?? Text(program, "expected.txt"), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.True(run.ExitCode == 0, $"Exit code {run.ExitCode}.\nStandard error:\n{run.StandardError}");
    }

    [Fact]
    public void JavaScript_runs_every_static_constructor_before_Main_in_the_documented_order()
    {
        JSTestEnvironment.SkipWithoutNode();
        JSTestEnvironment.AssertRuns(StaticConstructorOrder, BuildOptions.Default);
    }

    [Fact]
    public void Java_runs_every_static_constructor_before_Main_in_the_documented_order()
    {
        JavaTestEnvironment.SkipWithoutJdk();
        JavaTestEnvironment.AssertRuns(StaticConstructorOrder, BuildOptions.Default);
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void Python_runs_every_static_constructor_before_Main_in_the_documented_order(string platform)
    {
        PythonTestEnvironment.SkipWithoutPython(platform);
        PythonTestEnvironment.AssertRuns(StaticConstructorOrder, BuildOptions.Default, platform);
    }

    [Fact]
    public void BrightScript_runs_every_static_constructor_before_Main_in_the_documented_order()
    {
        BrightScriptTestEnvironment.AssertRuns(StaticConstructorOrder, BuildOptions.Default);
    }

    [Fact]
    public void The_order_that_is_documented_as_different_is_different_from_the_one_of_dotnet()
    {
        string cs2x = Text(StaticConstructorOrder, "expected.txt");
        string dotnet = Text(StaticConstructorOrder, "dotnet.txt");
        Assert.NotEqual(dotnet, cs2x);

        // CS2X: all of them before Main, as they are declared; what one uses first (Later before Needs); the type of a
        // circle that is declared first last (Right before Left); and the one the program never uses as well.
        Assert.StartsWith(
            "static constructor of First\nstatic constructor of Later\nstatic constructor of Needs\nstatic constructor of Unused\n" +
            "static constructor of Right\nstatic constructor of Left\nstatic constructor of Item\nMain begins\n", cs2x);
        Assert.Contains("Right, then Left: 10 11\n", cs2x);

        // .NET: each at the first use of its type, and never for a type that is not used.
        Assert.StartsWith("Main begins\nstatic constructor of Left\nstatic constructor of Right\nRight, then Left: 11 1\nstatic constructor of Item\n", dotnet);
        Assert.DoesNotContain("Unused", dotnet);

        // Apart from that the two print the same lines.
        string[] Lines(string text) => text.Split('\n').Where(line => !line.Contains("Unused") && !line.StartsWith("Right, then Left")).Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(Lines(dotnet), Lines(cs2x));
    }

    // ---- A static constructor that waits for a thread which needs its type ------------------------------

    [Theory]
    [InlineData("gcc", "native")]
    [InlineData("clang", "native")]
    [InlineData("msvc", "native")]
    [InlineData("gcc", "stackful")]
    [InlineData("clang", "nested")]
    [InlineData("msvc", "stackful-interleaved")]
    [InlineData("msvc", "nested-interleaved")]
    public void C_does_not_hang_when_a_static_constructor_waits_for_a_thread_that_needs_its_type(string compiler, string threads)
    {
        CToolchain? toolchain = CToolchainLocator.Find(compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Real threads and thread emulation with a stack per thread need Windows, and the other kind is tested together with them.");

        ThreadSetup.BuildRunAndCompare(StaticConstructorThread, ThreadSetup.Parse(threads), BuildOptions.Default, COutputMode.SingleFile, toolchain!);
    }

    [Fact]
    public void Java_does_not_hang_when_a_static_constructor_waits_for_a_thread_that_needs_its_type()
    {
        JavaTestEnvironment.SkipWithoutJdk();
        JavaTestEnvironment.AssertRuns(StaticConstructorThread, BuildOptions.Default);
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void Python_does_not_hang_when_a_static_constructor_waits_for_a_thread_that_needs_its_type(string platform)
    {
        PythonTestEnvironment.SkipWithoutPython(platform);
        PythonTestEnvironment.AssertRuns(StaticConstructorThread, BuildOptions.Default, platform);
    }

    // ---- Numbers that leave the range of their type -----------------------------------------------------

    [Theory]
    [InlineData("gcc", false)]
    [InlineData("clang", false)]
    [InlineData("msvc", false)]
    [InlineData("gcc", true)]
    [InlineData("clang", true)]
    [InlineData("msvc", true)]
    public void C_has_the_numbers_of_dotnet_by_hand(string compiler, bool multiFile)
    {
        // A signed integer that leaves its range and a shift count outside the width of its type are undefined
        // behaviour in C: nothing is written to make them what they are in C# (no -fwrapv, no mask on a count), so
        // the part of the program that prints the numbers as they come has no expected output there. NumbersByHand
        // is the same source without that part, and what is left prints what .NET prints.
        var dotnet = NumberParts("dotnet.txt");
        AssertRunsOnC(NumbersByHand, compiler, multiFile, string.Join("\n", dotnet.ByHand.Concat(dotnet.FloatByHand)));
    }

    [Fact]
    public void Java_has_the_numbers_of_dotnet()
    {
        JavaTestEnvironment.SkipWithoutJdk();
        Assert.Equal(Text(Numbers, "dotnet.txt"), Text(Numbers, "expected.txt"));
        JavaTestEnvironment.AssertRuns(Numbers, BuildOptions.Default);
    }

    [Fact]
    public void JavaScript_has_its_own_numbers_and_those_of_dotnet_by_hand()
    {
        JSTestEnvironment.SkipWithoutNode();
        Assert.Equal(Text(Numbers, "expected.js.txt"), JSTestEnvironment.ExpectedOutput(Numbers, BuildOptions.Default));
        JSTestEnvironment.AssertRuns(Numbers, BuildOptions.Default);
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void Python_has_its_own_numbers_and_those_of_dotnet_by_hand(string platform)
    {
        PythonTestEnvironment.SkipWithoutPython(platform);
        Assert.Equal(Text(Numbers, "expected.python.txt"), PythonTestEnvironment.ExpectedOutput(Numbers, BuildOptions.Default));
        PythonTestEnvironment.AssertRuns(Numbers, BuildOptions.Default, platform);
    }

    [Fact]
    public void BrightScript_has_its_own_numbers_and_those_of_dotnet_by_hand_but_for_a_large_ulong_and_the_text_of_a_float()
    {
        var dotnet = NumberParts("dotnet.txt");
        string[] own = Text(Numbers, "expected.brightscript.txt").Split('\n');
        Assert.Equal(Text(Numbers, "expected.brightscript.txt"), BrightScriptTestEnvironment.ExpectedOutput(Numbers, BuildOptions.Default));

        // As they come. An int and a long are the Integer and the LongInteger of BrightScript, which wrap around as
        // those of .NET do. A uint is a LongInteger, and a byte, a short and a char are an Integer: the number as it is.
        Assert.Equal(Section(dotnet.AsItIs, "int", "uint"), Section(own, "int", "uint"));
        Assert.Equal("-1 4294967296 12884901885 4294967300 -1 0", Section(own, "uint", "byte, sbyte, short, ushort, char"));
        Assert.Equal("260 130 32770 65540 65540 256 -32769", Section(own, "byte, sbyte, short, ushort, char", "long, ulong"));
        // A ulong is the signed LongInteger: it wraps around as in .NET, and from 2^63 up it is printed as the negative number it is there.
        Assert.Equal("-9223372036854775808 9223372036854775807 -10 -9223372036854775806 18446744073709551615 4", Section(dotnet.AsItIs, "long, ulong", "shifts"));
        Assert.Equal("-9223372036854775808 9223372036854775807 -10 -9223372036854775806 -1 4", Section(own, "long, ulong", "shifts"));
        // A shift by a count of 32 or more ("1 << 40" with the count in a variable) is an error of BrightScript, which
        // ends the program: the output ends after the first shift, with exit code 1.
        Assert.Equal(new[] { "shifts", "-2147483648", "" }, own[^3..]);
        Assert.Equal(1, BrightScriptTestEnvironment.ExpectedExitCode(Numbers, BuildOptions.Default));
        ProcessResult run = BrightScriptTestEnvironment.AssertRuns(Numbers, BuildOptions.Default);
        Assert.Contains("Invalid Bitwise Shift.", run.StandardError);

        // By hand: what .NET prints, with two exceptions that no cast changes. A ulong from 2^63 up is printed as a
        // negative number, and the text of a float or a double is the one of BrightScript, which has six digits.
        string[] byHand = dotnet.ByHand.Concat(dotnet.FloatByHand).ToArray();
        (string Dotnet, string Here)[] differences =
        {
            ("18446744073709551615", "-1"), ("11137785971502799556", "-7308958102206752060"),
            ("0.33333334", "0.333333"), ("0.3333333432674408", "0.333333"), ("1.0000001", "1")
        };
        foreach ((string was, string here) in differences)
        {
            int line = Array.IndexOf(byHand, was);
            Assert.True(line >= 0 && Array.LastIndexOf(byHand, was) == line, $"dotnet.txt has '{was}' once in its part by hand.");
            byHand[line] = here;
        }
        ProcessResult byHandRun = BrightScriptTestEnvironment.Run(BrightScriptTestEnvironment.Transpile(NumbersByHand, BuildOptions.Default));
        Assert.Equal(string.Join("\n", byHand), TestEnvironment.NormalizeNewlines(byHandRun.StandardOutput));
        Assert.Equal(0, byHandRun.ExitCode);
    }

    /// <summary>The three parts of the output of Runtime/Numbers: as it is, by hand, float by hand.</summary>
    private static (string[] AsItIs, string[] ByHand, string[] FloatByHand) NumberParts(string file)
    {
        string[] lines = Text(Numbers, file).Split('\n');
        int byHand = Array.IndexOf(lines, "-- by hand");
        int floatByHand = Array.IndexOf(lines, "-- float by hand");
        Assert.True(byHand > 0 && floatByHand > byHand);
        return (lines[..byHand], lines[byHand..floatByHand], lines[floatByHand..]);
    }

    private static string Section(string[] lines, string name, string next)
    {
        int from = Array.IndexOf(lines, name);
        int to = Array.IndexOf(lines, next);
        Assert.True(from >= 0 && to > from);
        return string.Join(" ", lines[(from + 1)..to]);
    }

    [Fact]
    public void The_numbers_that_are_documented_as_different_are_different_and_those_by_hand_are_not()
    {
        var dotnet = NumberParts("dotnet.txt");
        var js = NumberParts("expected.js.txt");
        var python = NumberParts("expected.python.txt");

        // What the program casts or masks by hand is what .NET has, on every target.
        Assert.Equal(dotnet.ByHand, js.ByHand);
        Assert.Equal(dotnet.ByHand, python.ByHand);
        // On .NET the casts change nothing: the part by hand prints what the part without them prints.
        Assert.Equal(dotnet.AsItIs[1..^6], dotnet.ByHand[1..(dotnet.AsItIs.Length - 6)]);

        // JavaScript: an int wraps around (the fast form of a number there) and so do long and ulong, which are two
        // ints each; a uint, a byte, a short and a char are the number as it is.
        Assert.Equal(Section(dotnet.AsItIs, "int", "uint"), Section(js.AsItIs, "int", "uint"));
        Assert.Equal(Section(dotnet.AsItIs, "long, ulong", "shifts"), Section(js.AsItIs, "long, ulong", "shifts"));
        Assert.Equal(Section(dotnet.AsItIs, "shifts", "float"), Section(js.AsItIs, "shifts", "float"));
        Assert.Equal("4294967295 0 4294967293 4 4294967295 2147483647", Section(dotnet.AsItIs, "uint", "byte, sbyte, short, ushort, char"));
        Assert.Equal("-1 4294967296 4294967293 4294967300 -1 0", Section(js.AsItIs, "uint", "byte, sbyte, short, ushort, char"));
        Assert.Equal("4 -126 -32766 4 4 0 32767", Section(dotnet.AsItIs, "byte, sbyte, short, ushort, char", "long, ulong"));
        Assert.Equal("260 130 32770 65540 65540 256 -32769", Section(js.AsItIs, "byte, sbyte, short, ushort, char", "long, ulong"));

        // Python: every integer is the number as it is, and a shift count is not taken modulo the size of the type.
        Assert.Equal("-2147483648 2147483647 -10 -2147483648 -2147483646 -2147483648", Section(dotnet.AsItIs, "int", "uint"));
        Assert.Equal("2147483648 -2147483649 21474836470 2147483648 2147483650 2147483648", Section(python.AsItIs, "int", "uint"));
        Assert.Equal("-1 4294967296 12884901885 4294967300 -1 -1", Section(python.AsItIs, "uint", "byte, sbyte, short, ushort, char"));
        Assert.Equal(Section(js.AsItIs, "byte, sbyte, short, ushort, char", "long, ulong"), Section(python.AsItIs, "byte, sbyte, short, ushort, char", "long, ulong"));
        Assert.Equal("-9223372036854775808 9223372036854775807 -10 -9223372036854775806 18446744073709551615 4", Section(dotnet.AsItIs, "long, ulong", "shifts"));
        Assert.Equal("9223372036854775808 -9223372036854775809 92233720368547758070 9223372036854775810 -1 18446744073709551620", Section(python.AsItIs, "long, ulong", "shifts"));
        Assert.Equal("-2147483648 256 4 -9223372036854775808 64", Section(dotnet.AsItIs, "shifts", "float"));
        Assert.Equal("2147483648 1099511627776 0 9223372036854775808 1180591620717411303424", Section(python.AsItIs, "shifts", "float"));

        // A float is a double inside on both: it is printed as a float, and computed with as a double. A cast to float
        // gives a number a float can hold on JavaScript, and does nothing on Python.
        Assert.Equal(new[] { "float", "0.33333334", "0.3333333432674408", "1.0000001", "False", "True" }, dotnet.AsItIs[^6..]);
        Assert.Equal(new[] { "float", "0.33333334", "0.3333333333333333", "1", "False", "False" }, js.AsItIs[^6..]);
        Assert.Equal(js.AsItIs[^6..], python.AsItIs[^6..]);
        Assert.Equal(dotnet.FloatByHand, js.FloatByHand);
        Assert.Equal(new[] { "-- float by hand", "0.33333334", "0.3333333333333333", "1", "False", "" }, python.FloatByHand);
    }

    [Fact]
    public void Dotnet_prints_one_line_of_that_program_and_then_hangs()
    {
        // dotnet.txt is what .NET printed before it was ended: the line of the static constructor, and nothing of the thread or of Main.
        string cs2x = Text(StaticConstructorThread, "expected.txt");
        string dotnet = Text(StaticConstructorThread, "dotnet.txt");
        Assert.Equal("the static constructor starts a thread and waits for it\n", dotnet);
        Assert.Equal(dotnet + "the thread reads the value as it is then: 0\nMain reads the value: 1\n", cs2x);
    }
}
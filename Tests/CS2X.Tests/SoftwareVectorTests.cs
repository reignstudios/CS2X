using System.Text.RegularExpressions;
using CS2X.Core;
using CS2X.Emitter.BrightScript;
using CS2X.Emitter.C;
using CS2X.Emitter.Java;
using CS2X.Emitter.JS;
using CS2X.Emitter.Python;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// The vector types of System.Numerics and System.Runtime.Intrinsics on the targets that
/// compute them in their own language: JavaScript, Java, Python and BrightScript (DOCS.md,
/// "Vectors on the other targets"). Each of those core libraries has the types as C# code of
/// its own; there is no SIMD, and the options of the C target for it are refused
/// (JSTargetTests and the classes of the other targets).
///
/// The programs are the ones of Tests/Simd:
///
///   Portable    every vector type with every element type, in the numbers that every target
///               has. One expected output for all five targets, the C target included
///               (SimdTests runs it there).
///   FloatBits   the operators on bits of vectors of float and double elements: every target
///               but BrightScript, which cannot read the bits of a float and refuses the
///               program where it is built.
///   Vectors, Fixed, Geometry, Checks
///               the programs of the C target. Java prints what C prints. JavaScript and
///               Python compute a float in double precision, so a sum whose digits do not fit
///               a float differs (expected.js.txt, expected.python.txt), and Python ends where
///               a float is divided by zero (Vectors: expected.python.txt, exitcode.python.txt).
///   Elements    element types a vector cannot have: an error on every target.
///
/// Without the tool that runs a target (node, a JDK, Python, brs-node) its tests report as
/// skipped, never as passed. A test run with BoehmGC has none of them.
/// </summary>
public sealed class SoftwareVectorTests
{
    /// <summary>True when programs of these targets are run in this test run (TheoryWhen).</summary>
    public static bool InThisRun => JSTestEnvironment.InThisRun;

    private const string Accelerated = "Simd/Accelerated";
    private const string Elements = "Simd/Elements";
    private const string FloatBits = "Simd/FloatBits";
    private const string NotAccelerated = "accelerated: False\ndot: 30\n";

    private static BuildOptions OptionsOf(string program) => TestEnvironment.RequiredOptions(program);

    [TheoryWhen(nameof(InThisRun))]
    [InlineData("Simd/Portable")]
    [InlineData("Simd/FloatBits")]
    [InlineData("Simd/Vectors")]
    [InlineData("Simd/Fixed")]
    [InlineData("Simd/Geometry")]
    [InlineData("Simd/Checks")]
    public void JavaScript_computes_the_vector_types(string program)
    {
        JSTestEnvironment.SkipWithoutNode();
        JSTestEnvironment.AssertRuns(program, OptionsOf(program));
    }

    [TheoryWhen(nameof(InThisRun))]
    [InlineData("Simd/Portable")]
    [InlineData("Simd/FloatBits")]
    [InlineData("Simd/Vectors")]
    [InlineData("Simd/Fixed")]
    [InlineData("Simd/Geometry")]
    [InlineData("Simd/Checks")]
    public void Java_computes_the_vector_types(string program)
    {
        JavaTestEnvironment.SkipWithoutJdk();
        JavaTestEnvironment.AssertRuns(program, OptionsOf(program));
    }

    /// <summary>
    /// Fixed and Checks divide a float by zero before they have printed much, which is an error
    /// of Python (SPEC.md, "Numbers on each target"): Portable and FloatBits are their part for
    /// this target, and Vectors runs up to that division.
    /// </summary>
    [TheoryWhen(nameof(InThisRun))]
    [InlineData("Simd/Portable", "python-3.4")]
    [InlineData("Simd/Portable", "python-2.7")]
    [InlineData("Simd/FloatBits", "python-3.4")]
    [InlineData("Simd/FloatBits", "python-2.7")]
    [InlineData("Simd/Vectors", "python-3.4")]
    [InlineData("Simd/Vectors", "python-2.7")]
    [InlineData("Simd/Geometry", "python-3.4")]
    [InlineData("Simd/Geometry", "python-2.7")]
    public void Python_computes_the_vector_types(string program, string platform)
    {
        PythonTestEnvironment.AssertRuns(program, OptionsOf(program), platform);
    }

    /// <summary>
    /// Portable is written in the numbers BrightScript has (no ulong from 2^63 up, no float of
    /// more than six digits), so it has the expected output of every target. Without brs-node
    /// the program is written and the run is reported as skipped.
    /// </summary>
    [TheoryWhen(nameof(InThisRun))]
    [InlineData("Simd/Portable")]
    public void BrightScript_computes_the_vector_types(string program)
    {
        BrightScriptTestEnvironment.AssertRuns(program, OptionsOf(program));
    }

    /// <summary>The programs of the C target that BrightScript can be given: they are written as BrightScript without an error.</summary>
    [TheoryWhen(nameof(InThisRun))]
    [InlineData("Simd/Geometry")]
    [InlineData("Simd/Checks")]
    [InlineData(Accelerated)]
    public void BrightScript_is_written_for_the_other_programs(string program)
    {
        BrightScriptCompileResult compiled = BrightScriptTestEnvironment.Transpile(program, OptionsOf(program));
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        BrightScriptTestEnvironment.AssertFiles(compiled.Emit!);
    }

    /// <summary>
    /// BrightScript has nothing that gives the bits of a Float or a Double, so "&amp;", "|", "^"
    /// and "~" of a vector of such elements are an error where the program is built, and
    /// nothing is written. The integer vectors have them (Portable).
    /// </summary>
    [TheoryWhen(nameof(InThisRun))]
    [InlineData(FloatBits)]
    [InlineData("Simd/Vectors")]
    [InlineData("Simd/Fixed")]
    public void BrightScript_refuses_the_bits_of_float_vectors(string program)
    {
        BrightScriptCompileResult compiled = BrightScriptTestEnvironment.Transpile(program, OptionsOf(program));
        Assert.False(compiled.Success);
        Assert.Null(compiled.Emit);

        List<CompilerDiagnostic> errors = compiled.Diagnostics.Where(diagnostic => diagnostic.IsError).ToList();
        Assert.NotEmpty(errors);
        Assert.All(errors, error =>
        {
            Assert.Equal("CS2X2001", error.Id);
            Assert.Matches(@"^'CS2X\.Numeric<(float|double)>\.(And|Or|Xor|Not)': a '(float|double)' has no operators on its bits\. "
                + @"'&', '\|', '\^' and '~' of a vector of float or double elements are not available for this target\.$", error.Message);
        });
        Assert.Contains(errors, error => error.Message.StartsWith("'CS2X.Numeric<float>.And'", StringComparison.Ordinal));
        Assert.Contains(errors, error => error.Message.StartsWith("'CS2X.Numeric<double>.Not'", StringComparison.Ordinal));
    }

    /// <summary>No target but C has SIMD: IsHardwareAccelerated is false, and a Vector&lt;T&gt; is 128 bits wide.</summary>
    [TheoryWhen(nameof(InThisRun))]
    [InlineData(Accelerated)]
    public void JavaScript_says_that_nothing_is_accelerated(string program)
    {
        JSTestEnvironment.SkipWithoutNode();
        JSCompileResult compiled = JSTestEnvironment.Transpile(program, BuildOptions.Default);
        Assert.Equal(NotAccelerated, TestEnvironment.NormalizeNewlines(JSTestEnvironment.Run(compiled).StandardOutput));
    }

    [TheoryWhen(nameof(InThisRun))]
    [InlineData(Accelerated)]
    public void Java_says_that_nothing_is_accelerated(string program)
    {
        JavaTestEnvironment.SkipWithoutJdk();
        JavaCompileResult compiled = JavaTestEnvironment.Transpile(program, BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        Assert.Equal(NotAccelerated, TestEnvironment.NormalizeNewlines(JavaTestEnvironment.Run(JavaTestEnvironment.Build(compiled)).StandardOutput));
    }

    [TheoryWhen(nameof(InThisRun))]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void Python_says_that_nothing_is_accelerated(string platform)
    {
        PythonCompileResult compiled = PythonTestEnvironment.Transpile(Accelerated, BuildOptions.Default, platform);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        PythonTestEnvironment.SkipWithoutPython(platform);
        Assert.Equal(NotAccelerated, TestEnvironment.NormalizeNewlines(PythonTestEnvironment.Run(compiled).StandardOutput));
    }

    private static readonly Regex Expectation = new(@"//\s*expect:\s*(?<id>[A-Z0-9]+)\s*$", RegexOptions.Compiled);

    /// <summary>
    /// A vector of bool, char or a struct is an error where the program is built, on every
    /// target that has the vector types and whatever the program does with the vector. For the C
    /// target the types are native code for the number types; for the others their code
    /// computes with the elements ([CS2X.NumericTypeArguments]).
    /// </summary>
    [Theory]
    [InlineData("c")]
    [InlineData("js")]
    [InlineData("java")]
    [InlineData("python")]
    [InlineData("brightscript")]
    public void A_vector_has_elements_of_a_number_type_on_every_target(string target)
    {
        string file = Path.Combine(TestEnvironment.ProgramDirectory(Elements), "Program.cs");
        string[] lines = File.ReadAllLines(file);
        var expected = new SortedSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < lines.Length; i++)
        {
            Match match = Expectation.Match(lines[i]);
            if (match.Success) expected.Add($"line {i + 1}: {match.Groups["id"].Value}");
        }
        Assert.Equal(5, expected.Count);

        IReadOnlyList<CompilerDiagnostic> diagnostics = target switch
        {
            "c" => TestEnvironment.Transpile(Elements, COutputMode.SingleFile, BuildOptions.Default).Diagnostics,
            "js" => JSTestEnvironment.Transpile(Elements, BuildOptions.Default).Diagnostics,
            "java" => JavaTestEnvironment.Transpile(Elements, BuildOptions.Default).Diagnostics,
            "python" => PythonTestEnvironment.Transpile(Elements, BuildOptions.Default).Diagnostics,
            _ => BrightScriptTestEnvironment.Transpile(Elements, BuildOptions.Default).Diagnostics
        };

        var actual = new SortedSet<string>(StringComparer.Ordinal);
        foreach (CompilerDiagnostic diagnostic in diagnostics.Where(diagnostic => diagnostic.IsError))
        {
            bool inFile = diagnostic.File != null && string.Equals(Path.GetFullPath(diagnostic.File), file, StringComparison.OrdinalIgnoreCase);
            actual.Add(inFile ? $"line {diagnostic.Line}: {diagnostic.Id}" : $"{diagnostic.File}({diagnostic.Line}): {diagnostic.Id}");
        }
        Assert.True(expected.SetEquals(actual),
            $"Missing: {string.Join(", ", expected.Except(actual))}\nUnexpected: {string.Join(", ", actual.Except(expected))}\nAll diagnostics:\n{string.Join("\n", diagnostics)}");
    }

    /// <summary>
    /// The vector types of a target are C# code of its own core library: no file is shared
    /// between two core libraries, and the HLSL core library has none of the types (the vectors
    /// of a shader are the ones of HLSL).
    /// </summary>
    [Fact]
    public void Every_core_library_has_the_vector_types_as_files_of_its_own()
    {
        string[] files =
        {
            "System/Numerics/Vector.cs", "System/Numerics/Vector2.cs", "System/Numerics/Vector3.cs", "System/Numerics/Vector4.cs",
            "System/Numerics/Quaternion.cs", "System/Numerics/Matrix4x4.cs", "System/MathF.cs",
            "System/Runtime/Intrinsics/Vector64.cs", "System/Runtime/Intrinsics/Vector128.cs",
            "System/Runtime/Intrinsics/Vector256.cs", "System/Runtime/Intrinsics/Vector512.cs"
        };
        foreach (string library in new[] { "CS2X.CoreLib.C", "CS2X.CoreLib.JS", "CS2X.CoreLib.Java", "CS2X.CoreLib.Python", "CS2X.CoreLib.BrightScript" })
        {
            string directory = Path.Combine(TestEnvironment.RepositoryRoot, library);
            Assert.All(files, file => Assert.True(File.Exists(Path.Combine(directory, file)), $"{library} has no {file}."));

            // A project of a core library compiles its own folder and nothing of another one.
            string project = File.ReadAllText(Path.Combine(directory, library + ".csproj"));
            Assert.DoesNotMatch(@"Include\s*=\s*""[^""]*CS2X\.CoreLib\.", project);
        }

        // The source of the core libraries of the shader targets, HLSL among them.
        string hlsl = Path.Combine(TestEnvironment.RepositoryRoot, "CS2X.CoreLib.Shaders");
        Assert.False(Directory.Exists(Path.Combine(hlsl, "System", "Numerics")));
        Assert.False(Directory.Exists(Path.Combine(hlsl, "System", "Runtime")));
        Assert.DoesNotContain(Directory.GetFiles(hlsl, "*.cs", SearchOption.AllDirectories), file => File.ReadAllText(file).Contains("namespace System.Numerics", StringComparison.Ordinal)
            || File.ReadAllText(file).Contains("namespace System.Runtime.Intrinsics", StringComparison.Ordinal));
    }
}

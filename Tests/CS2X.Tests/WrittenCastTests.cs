using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Emitter.C;
using CS2X.IntermediateSyntax;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of <see cref="IRCast.IsWritten"/>: which conversions between numbers IntermediateSyntax
/// marks as written by the program, and what the emitters write for them. Nothing of the first
/// part is run: Tests/Runtime/Numbers is the program every target runs (RuntimeDifferenceTests),
/// and the second part reads what the emitters write for it.
///
/// No target makes its numbers overflow as those of C# do (AGENTS.md, "Numbers"). A cast the
/// program wrote is how it asks for a value in the range of a type (for a signed number, around
/// a computation on the unsigned type, which is the form that is defined in C too), and every
/// target writes it as its own cast, also where the target does not need it (AGENTS.md, "What
/// the program wrote"; WrittenFormTests). So the loader marks every cast of the program, and
/// keeps the cast to the type a value has already ("(int)(a + b)", "(Node)node"), which C#
/// itself drops. A conversion C# made (a widening one, the narrowing one around "x += y" and
/// "++x" of a small type) is not marked, and no target brings a value into range for it.
/// </summary>
public sealed class WrittenCastTests
{
    private static readonly string Source = Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Lowering", "WrittenCast.cs");
    private const string Numbers = "Runtime/Numbers";

    private static readonly Lazy<IRProgram> Loaded = new(Load);

    private static IRProgram Load()
    {
        ProjectInfo coreLib = ProjectLoader.Load(TestEnvironment.CoreLibProject);
        ProjectInfo project = ProjectLoader.FromSources("WrittenCast", Path.GetDirectoryName(Source)!, new[] { Source }, new[] { coreLib });
        FrontEndResult result = FrontEnd.Load(project, CCompiler.Analyzers?.Invoke());
        Assert.True(result.Success, "Loading failed:\n" + string.Join("\n", result.Diagnostics));
        Assert.Empty(result.Errors);
        return result.Program!;
    }

    private static IRMethod Method(string name)
    {
        return Assert.Single(Loaded.Value.AllMethods, method => method.Name == name && method.DeclaringType.Name == "Program");
    }

    private static List<IRCast> NumericCasts(IRMethod method)
    {
        return IRWalk.AllExpressions(method.Body).OfType<IRCast>().Where(cast => cast.Kind == IRCastKind.Numeric).ToList();
    }

    // ---- What the loader gives ------------------------------------------------------------------

    [Theory]
    [InlineData("Same", "Int32", "(a + b)")]
    [InlineData("SameUnsigned", "UInt32", "(a * b)")]
    [InlineData("SameWide", "Int64", "(a - b)")]
    [InlineData("SameSingle", "Single", "(a * b)")]
    [InlineData("SameRead", "Byte", "a")]
    [InlineData("SameDouble", "Double", "a")]
    [InlineData("SameFlag", "Boolean", "a")]
    [InlineData("SameEnum", "Color", "a")]
    public void A_cast_to_the_type_a_number_has_already_is_kept_and_is_written(string name, string type, string operand)
    {
        IRCast cast = Assert.Single(NumericCasts(Method(name)));
        Assert.True(cast.IsWritten);
        Assert.Equal(type, cast.Type.Name);
        Assert.Same(cast.Type, cast.Operand.Type);
        Assert.Equal(operand, IRShape.Of(cast.Operand));
    }

    [Theory]
    [InlineData("SameClass", "Node", true)]
    [InlineData("ToBase", "Object", true)]
    [InlineData("ToBaseUnwritten", "Object", false)]
    public void A_cast_between_classes_is_written_when_the_program_wrote_it_also_to_the_class_a_value_has(string name, string type, bool written)
    {
        IRCast cast = Assert.Single(IRWalk.AllExpressions(Method(name).Body).OfType<IRCast>());
        Assert.Equal(IRCastKind.Upcast, cast.Kind);
        Assert.Equal(written, cast.IsWritten);
        Assert.Equal(type, cast.Type.Name);
    }

    [Theory]
    [InlineData("SameLiteral")]
    [InlineData("SameStruct")]
    public void A_cast_of_a_constant_and_one_of_a_struct_to_its_own_type_leave_no_node(string name)
    {
        // C# gives a constant as its value, with no cast, and no target has a cast between structs.
        Assert.DoesNotContain(IRWalk.AllExpressions(Method(name).Body), expression => expression is IRCast);
    }

    [Theory]
    [InlineData("Narrow", true)]
    [InlineData("WidenWritten", true)]
    [InlineData("Whole", true)]
    [InlineData("FromEnum", true)]
    [InlineData("ToEnum", true)]
    [InlineData("Widen", false)]
    [InlineData("Real", false)]
    public void A_conversion_is_written_when_the_program_wrote_a_cast(string name, bool written)
    {
        IRCast cast = Assert.Single(NumericCasts(Method(name)));
        Assert.Equal(written, cast.IsWritten);
        Assert.NotSame(cast.Type, cast.Operand.Type);
    }

    [Fact]
    public void A_conversion_of_CSharp_around_a_cast_is_not_the_cast()
    {
        // "long x = (int)a;": the cast to int is the program's, and the widening to long around it is not.
        List<IRCast> casts = NumericCasts(Method("Inner"));
        Assert.Equal(2, casts.Count);
        IRCast outer = Assert.Single(casts, cast => cast.Type.Name == "Int64");
        IRCast inner = Assert.Single(casts, cast => cast.Type.Name == "Int32");
        Assert.Same(inner, outer.Operand);
        Assert.False(outer.IsWritten);
        Assert.True(inner.IsWritten);
    }

    [Theory]
    [InlineData("Compound")]
    [InlineData("Up")]
    [InlineData("Sum")]
    public void The_conversions_of_a_compound_assignment_an_increment_and_a_promotion_are_not_written(string name)
    {
        // In both forms of a write whose value is used, the direct one and the lowered one.
        IRMethod method = Method(name);
        List<IRCast> casts = NumericCasts(method);
        casts.AddRange(method.AssignedValues.SelectMany(value => IRWalk.DescendantsAndSelf(value.Lowered)).OfType<IRCast>().Where(cast => cast.Kind == IRCastKind.Numeric));
        if (name == "Sum") Assert.NotEmpty(casts);
        Assert.All(casts, cast => Assert.False(cast.IsWritten));
    }

    [Fact]
    public void A_cast_between_nullable_numbers_is_written_and_one_that_only_takes_the_value_is_no_cast()
    {
        // "(int?)a" of a long?: the conversion of the value is the program's cast.
        IRCast lifted = Assert.Single(NumericCasts(Method("Lifted")));
        Assert.True(lifted.IsWritten);
        Assert.Equal("Int32", lifted.Type.Name);

        // "(int)a" of an int?: the value is taken out of its box, and nothing is converted.
        Assert.Empty(NumericCasts(Method("Unwrapped")));
    }

    // ---- What the emitters write ----------------------------------------------------------------

    private static string CFunction(string text, string name)
    {
        int start = text.LastIndexOf("\nstatic void " + name + "(void)\n{", StringComparison.Ordinal);
        Assert.True(start >= 0, $"No function {name}.");
        int end = text.IndexOf("\n}\n", start, StringComparison.Ordinal);
        Assert.True(end > start);
        return text[start..end];
    }

    [Fact]
    public void C_writes_the_operators_of_C_and_computes_on_the_unsigned_type_where_the_program_does()
    {
        CCompileResult compiled = TestEnvironment.Transpile(Numbers, COutputMode.SingleFile, BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        string text = TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(compiled.Emit!.SourceFiles, path => Path.GetFileName(path) == "Numbers.c")));
        string asItIs = CFunction(text, "Program_AsItIs");
        string byHand = CFunction(text, "Program_ByHand");

        // As it comes: the operator of C on the type of C#, with no cast, no mask and no test. Where the result leaves
        // the range of a signed type, or the count of a shift the width of its type, that is undefined behaviour in C.
        Assert.Contains("    System_Console_WriteLine__Int32(max_ + Program_one);\n", asItIs);
        Assert.Contains("    System_Console_WriteLine__Int32(max_ * Program_ten);\n", asItIs);
        Assert.Contains("    System_Console_WriteLine__Int32(-min_);\n", asItIs);
        Assert.Contains("    max_++;\n", asItIs);
        Assert.Contains("    System_Console_WriteLine__Int32(bit << far_);\n", asItIs);
        Assert.Contains("    System_Console_WriteLine__Int32(1024 >> far_);\n", asItIs);
        Assert.Contains("    System_Console_WriteLine__Int64(wideBit << further);\n", asItIs);
        // A count that is a constant is the count C# uses, which costs nothing.
        Assert.Contains("    System_Console_WriteLine__Int32(bit << 31);\n", asItIs);
        Assert.DoesNotContain("& 31", asItIs);
        Assert.DoesNotContain("& 63", asItIs);

        // By hand: what the program computes on the unsigned type is unsigned arithmetic in C, which wraps around,
        // and the cast back to the signed type is around it.
        Assert.Contains("    System_Console_WriteLine__Int32((cs2x_int32)(((cs2x_uint32)max_) + ((cs2x_uint32)Program_one)));\n", byHand);
        Assert.Contains("    System_Console_WriteLine__Int32((cs2x_int32)(((cs2x_uint32)max_) * ((cs2x_uint32)Program_ten)));\n", byHand);
        Assert.Contains("    System_Console_WriteLine__Int32((cs2x_int32)(0 - ((cs2x_uint32)min_)));\n", byHand);
        Assert.Contains("    max_ = (cs2x_int32)(((cs2x_uint32)max_) + 1);\n", byHand);
        Assert.Contains("    System_Console_WriteLine__Int64((cs2x_int64)(((cs2x_uint64)most) + ((cs2x_uint64)Program_one)));\n", byHand);
        Assert.Contains("    System_Console_WriteLine__Int32((cs2x_int32)(((cs2x_uint32)bit) << 31));\n", byHand);
        Assert.Contains("    System_Console_WriteLine__Int32((cs2x_int32)(((cs2x_uint32)bit) << (far_ & 31)));\n", byHand);
        Assert.Contains("    System_Console_WriteLine__Int64((cs2x_int64)(((cs2x_uint64)wideBit) << (further & 63)));\n", byHand);
        Assert.Contains("hash = (cs2x_int32)((((cs2x_uint32)hash) * 31) + ((cs2x_uint32)Program_numbers->items[i]));\n", byHand);
    }

    private static string PythonFunction(string text, string name)
    {
        int start = text.IndexOf("\ndef " + name + "(", StringComparison.Ordinal);
        Assert.True(start >= 0, $"No function {name}.");
        int end = text.IndexOf("\ndef ", start + 1, StringComparison.Ordinal);
        return end < 0 ? text[start..] : text[start..end];
    }

    [Fact]
    public void Python_brings_a_number_into_range_for_a_written_cast_and_nowhere_else()
    {
        string text = PythonTestEnvironment.Program(PythonTestEnvironment.Transpile(Numbers, BuildOptions.Default, "python-3.4"));
        string asItIs = PythonFunction(text, "Program_AsItIs");
        string byHand = PythonFunction(text, "Program_ByHand");

        // The one cast the program wrote there, "(int)cell.Letter" of a char, cannot change the value: it is "int(x)", the cast of Python.
        const string letter = "    System_Console_WriteLine__Int32(int(cell.Letter))\n";
        Assert.Contains(letter, asItIs);
        asItIs = asItIs.Replace(letter, "");

        // No mask and no test after a sum, a product, a negation, "+=" or "++", whatever the type.
        Assert.DoesNotContain("0x", asItIs);
        Assert.DoesNotContain(" if ", asItIs);
        Assert.Contains("    System_Console_WriteLine__Int32(max_2 + Program_one)\n", asItIs);
        Assert.Contains("    System_Console_WriteLine__Int32(max_2 * Program_ten)\n", asItIs);
        Assert.Contains("    System_Console_WriteLine__Int32(-min_2)\n", asItIs);
        Assert.Contains("    System_Console_WriteLine__UInt32(none - 1)\n", asItIs);
        Assert.Contains("    cell.Level = cell.Level + 10\n", asItIs);
        Assert.Contains("    level += 1\n", asItIs);
        Assert.Contains("    System_Console_WriteLine__Int64(most + Program_one)\n", asItIs);
        // A shift count that is no constant is the count as it is.
        Assert.Contains("    System_Console_WriteLine__Int32(bit << far)\n", asItIs);

        // A signed type: the low bits, moved to both sides of zero. An unsigned type: one mask. The program computes
        // a signed number on the unsigned type, so each of its casts to uint is a mask too.
        Assert.Contains("    System_Console_WriteLine__Int32(((((max_2 & 0xFFFFFFFF) + (Program_one & 0xFFFFFFFF)) + 0x80000000) & 0xFFFFFFFF) - 0x80000000)\n", byHand);
        Assert.Contains("    System_Console_WriteLine__UInt32((none - 1) & 0xFFFFFFFF)\n", byHand);
        Assert.Contains("    cell.Level = (cell.Level + 10) & 0xFF\n", byHand);
        Assert.Contains("    cell.Small = (((cell.Small + 10) + 0x80) & 0xFF) - 0x80\n", byHand);
        Assert.Contains("    System_Console_WriteLine__Int64(((((most & 0xFFFFFFFFFFFFFFFF) + (Program_one & 0xFFFFFFFFFFFFFFFF)) + 0x8000000000000000) & 0xFFFFFFFFFFFFFFFF) - 0x8000000000000000)\n", byHand);
        Assert.Contains("    cell.Mask = (cell.Mask + 10) & 0xFFFFFFFFFFFFFFFF\n", byHand);
        // One cast around a sum of products: one mask at its end.
        Assert.Contains("    hash_2 = (((((hash_2 & 0xFFFFFFFF) * 31) + (Program_numbers[i] & 0xFFFFFFFF)) + 0x80000000) & 0xFFFFFFFF) - 0x80000000\n", byHand);
        Assert.Contains("    state = ((state * 6364136223846793005) + 1442695040888963407) & 0xFFFFFFFFFFFFFFFF\n", byHand);
        // A mask the program wrote is that mask, and nothing is added to it.
        Assert.Contains("    System_Console_WriteLine__Int32((total + Program_ten) & 255)\n", byHand);
        Assert.Contains("    System_Console_WriteLine__Int32(1024 >> (far & 31))\n", byHand);

        // Python 2.7 gets the same text.
        Assert.Equal(text, PythonTestEnvironment.Program(PythonTestEnvironment.Transpile(Numbers, BuildOptions.Default, "python-2.7")));
    }

    [Fact]
    public void JavaScript_keeps_an_int_a_32_bit_integer_and_brings_the_other_types_into_range_for_a_written_cast_only()
    {
        string script = JSTestEnvironment.Script(JSTestEnvironment.Transpile(Numbers, BuildOptions.Default));
        string asItIs = JSTestEnvironment.Function(script, "Program_AsItIs");
        string byHand = JSTestEnvironment.Function(script, "Program_ByHand");
        string floats = JSTestEnvironment.Function(script, "Program_FloatByHand");

        // An int: "| 0" and Math.imul are what make it fast in an engine.
        Assert.Contains("\n    System_Console_WriteLine__Int32(((max | 0) + (Program_one | 0)) | 0);\n", asItIs);
        Assert.Contains("\n    System_Console_WriteLine__Int32(Math.imul(max, Program_ten));\n", asItIs);
        Assert.Contains("\n    System_Console_WriteLine__Int32((-min) | 0);\n", asItIs);
        // What the program computes on the unsigned type is computed there, and its cast to int is "| 0".
        Assert.Contains("\n    System_Console_WriteLine__Int32(((max >>> 0) + (Program_one >>> 0)) | 0);\n", byHand);
        Assert.Contains("\n    System_Console_WriteLine__Int32((0 - (min >>> 0)) | 0);\n", byHand);
        // A product of uint is Math.imul as well: a double loses the low bits of a large product. The cast the
        // program wrote around it is one more ">>> 0": a cast is written wherever the program has one.
        Assert.Contains("\n    System_Console_WriteLine__UInt32(Math.imul(all, 3) >>> 0);\n", asItIs);
        Assert.Contains("\n    System_Console_WriteLine__UInt32((Math.imul(all, 3) >>> 0) >>> 0);\n", byHand);

        // A sum of uint is the sum as it is, and in range with the cast.
        Assert.Contains("\n    System_Console_WriteLine__UInt32(none - 1);\n", asItIs);
        Assert.Contains("\n    cell.Bits += 10;\n", asItIs);
        Assert.Contains("\n    none--;\n", asItIs);
        Assert.Contains("\n    System_Console_WriteLine__UInt32((none - 1) >>> 0);\n", byHand);
        Assert.Contains("\n    cell.Bits = (cell.Bits + 10) >>> 0;\n", byHand);

        // "+=" and "++" of a type smaller than int: an int sum, with nothing after it but where the program casts.
        Assert.Contains("\n    cell.Level = ((cell.Level | 0) + 10) | 0;\n", asItIs);
        Assert.Contains("\n    cell.Small = ((cell.Small | 0) + 10) | 0;\n", asItIs);
        Assert.Contains("\n    level++;\n", asItIs);
        Assert.Contains("\n    cell.Level = (((cell.Level | 0) + 10) | 0) & 255;\n", byHand);
        Assert.Contains("\n    cell.Small = ((((cell.Small | 0) + 10) | 0) << 24) >> 24;\n", byHand);
        Assert.Contains("\n    cell.Depth = ((((cell.Depth | 0) + 10) | 0) << 16) >> 16;\n", byHand);
        Assert.Contains("\n    cell.Word = (((cell.Word | 0) + 10) | 0) & 65535;\n", byHand);

        // "&", "|", "^", "~" and "<<" of uint are the operators of JavaScript, whose result is a signed 32-bit integer:
        // nothing is added to them, and the cast of the program is what makes the result a uint.
        Assert.Contains("\n    System_Console_WriteLine__Int32(bit << far);\n", asItIs);
        Assert.Contains("\n            rotated = ((rotated << 7) | (rotated >>> 25)) >>> 0;\n", byHand);
        Assert.Contains("\n            fnv = (Math.imul(fnv ^ (Program_numbers[i] >>> 0), 16777619) >>> 0) >>> 0;\n", byHand);

        // A float is a double inside: Math.fround only where the program casts.
        Assert.DoesNotContain("Math.fround", asItIs);
        Assert.Contains("\n        sum += cell.Ratio;\n", asItIs);
        Assert.Contains("\n    var third = Math.fround(1 / Program_three);\n", floats);
        Assert.Contains("\n        sum = Math.fround((+sum) + cell.Ratio);\n", floats);
    }
}
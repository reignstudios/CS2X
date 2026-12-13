using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Emitter.C;
using CS2X.IntermediateSyntax;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of the rule that a local is declared in the block the program declared it in, on every
/// target whose language allows that (AGENTS.md, "What the program wrote").
///
/// The first part reads what IntermediateSyntax offers for it and decides nothing: the place of
/// each declaration (<see cref="IRLocalScope"/>) and the blocks the program wrote as statements
/// of their own (<see cref="IRBlock.IsWritten"/>), from Tests/Lowering/Scopes.cs. The second
/// part reads what each emitter writes for Tests/Apps/Scopes, which every target runs with the
/// output of .NET (the application tests): Java declares a local where the program did, with
/// the names of the program; JavaScript writes "var" there; C declares it at the top of the
/// block, which is where C89 has declarations; Python has no declarations.
/// </summary>
public sealed class ScopeTests
{
    private const string App = "Apps/Scopes";
    private static readonly string Source = Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Lowering", "Scopes.cs");

    /// <summary>A program of its own for each test: taking the lowered form of a jump changes the method bodies.</summary>
    private static IRProgram Load()
    {
        ProjectInfo coreLib = ProjectLoader.Load(TestEnvironment.CoreLibProject);
        ProjectInfo project = ProjectLoader.FromSources("Scopes", Path.GetDirectoryName(Source)!, new[] { Source }, new[] { coreLib });
        FrontEndResult result = FrontEnd.Load(project, CCompiler.Analyzers?.Invoke());
        Assert.True(result.Success, "Loading failed:\n" + string.Join("\n", result.Diagnostics));
        Assert.Empty(result.Errors);
        return result.Program!;
    }

    private static IRMethod Method(IRProgram program, string name)
    {
        return Assert.Single(program.AllMethods, method => method.Name == name && method.DeclaringType.Name == "Program");
    }

    /// <summary>The names of the locals a method can declare where the program did, in the order of the method's locals.</summary>
    private static string[] Scoped(IRMethod method)
    {
        Dictionary<IRLocal, IRLocalScope> scopes = IRLocalScope.Of(method);
        return method.Locals.Where(scopes.ContainsKey).Select(local => local.Name).ToArray();
    }

    private static IRLocalScope Scope(IRMethod method, string name)
    {
        Dictionary<IRLocal, IRLocalScope> scopes = IRLocalScope.Of(method);
        return scopes[Assert.Single(scopes.Keys, local => local.Name == name)];
    }

    // ---- What IntermediateSyntax offers -----------------------------------------------------------

    [Fact]
    public void A_local_named_only_after_its_declaration_is_returned_with_the_statement_that_declares_it()
    {
        IRMethod method = Method(Load(), "Nested");
        Assert.Equal(new[] { "total", "i", "item", "over" }, Scoped(method));

        // "total" is declared in the list of the method, "item" in the body of the loop and "over" in the "if".
        IRLocalScope total = Scope(method, "total");
        Assert.Same(method.Body!.Statements[0], total.Declaration);
        Assert.Null(total.For);
        Assert.True(total.IsUsed);

        var loop = Assert.IsType<IRFor>(method.Body.Statements[1]);
        var body = Assert.IsType<IRBlock>(loop.Body);
        Assert.Same(body.Statements[0], Scope(method, "item").Declaration);
        var conditional = Assert.IsType<IRIf>(body.Statements[1]);
        Assert.Same(Assert.IsType<IRBlock>(conditional.WhenTrue).Statements[0], Scope(method, "over").Declaration);

        // The variable of the loop is declared in its header, and belongs to the loop.
        IRLocalScope i = Scope(method, "i");
        Assert.Same(loop, i.For);
        Assert.Same(loop.Initializers[0], i.Declaration);

        // The query changes nothing: every local is still a local of the method, for a target that declares it there.
        Assert.Equal(new[] { "total", "i", "item", "over" }, method.Locals.Select(local => local.Name).ToArray());
    }

    [Fact]
    public void Every_variable_of_a_header_belongs_to_its_loop_and_one_declared_before_the_loop_does_not()
    {
        IRMethod method = Method(Load(), "Header");
        Assert.Equal(new[] { "total", "i", "n", "k" }, Scoped(method));

        IRFor first = IRWalk.StatementsAndSelf(method.Body!).OfType<IRFor>().First();
        Assert.Same(first, Scope(method, "i").For);
        Assert.Same(first, Scope(method, "n").For);
        Assert.Equal(new IRStatement[] { Scope(method, "i").Declaration, Scope(method, "n").Declaration }, first.Initializers);

        // "int k;" stands in the list of the method and has no value: the loop only assigns to it.
        IRLocalScope k = Scope(method, "k");
        Assert.Null(k.For);
        Assert.Null(k.Declaration.Initializer);
        Assert.Contains(k.Declaration, method.Body!.Statements);
    }

    [Fact]
    public void A_local_that_only_its_declaration_names_is_reported_as_unused()
    {
        IRMethod method = Method(Load(), "Unused");
        Assert.Equal(new[] { "never", "later" }, Scoped(method));
        Assert.False(Scope(method, "never").IsUsed);
        Assert.True(Scope(method, "later").IsUsed);
    }

    [Fact]
    public void A_local_without_a_declaration_statement_is_not_returned()
    {
        // "out int high", "out var low", "(int a, int b) = ..." and "catch (Exception e)" declare a local inside
        // an expression or a clause: no statement of a list is its declaration, so it stays a local of the method.
        IRMethod method = Method(Load(), "Without");
        string[] names = method.Locals.Select(local => local.Name).ToArray();
        foreach (string name in new[] { "high", "low", "a", "b", "e", "result" }) Assert.Contains(name, names);
        Assert.Equal(new[] { "result" }, Scoped(method));
    }

    [Fact]
    public void A_local_that_a_lowered_jump_separates_from_its_declaration_is_not_returned()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "Separated");

        // With labels and gotos every statement is in the list of the method: both locals are named after their declaration only.
        Assert.Equal(new[] { "first", "second" }, Scoped(method));

        // Lowered, the jump leaves a block that ends where the label was. "second" is declared in that block and
        // named after it, so a target that takes this form declares it for the method.
        Assert.Equal(1, IRJumps.UseLowered(method, each => true));
        Assert.Equal(new[] { "first" }, Scoped(method));
    }

    [Fact]
    public void A_block_the_program_wrote_is_marked_and_the_body_of_a_statement_is_not()
    {
        IRMethod method = Method(Load(), "Written");
        IReadOnlyList<IRStatement> statements = method.Body!.Statements;
        Assert.False(method.Body.IsWritten);

        // "{ int inner = ...; total += inner; }" between two statements.
        var written = Assert.IsType<IRBlock>(statements[1]);
        Assert.True(written.IsWritten);
        Assert.Equal(new[] { "total", "inner" }, Scoped(method));
        Assert.Same(written.Statements[0], Scope(method, "inner").Declaration);

        // The braces of an "if" and of a loop are part of that statement.
        Assert.False(Assert.IsType<IRBlock>(Assert.IsType<IRIf>(statements[2]).WhenTrue).IsWritten);
        Assert.False(Assert.IsType<IRBlock>(Assert.IsType<IRWhile>(statements[3]).Body).IsWritten);

        // "case 1: { ... }": the braces are a statement of the section. A section without them has none.
        var choice = Assert.IsType<IRSwitch>(statements[4]);
        Assert.True(Assert.IsType<IRBlock>(Assert.Single(choice.Sections[0].Body)).IsWritten);
        Assert.DoesNotContain(choice.Sections[1].Body, statement => statement is IRBlock);
    }

    // ---- What the emitters write ----------------------------------------------------------------

    private static string CSource(BuildOptions options)
    {
        CCompileResult compiled = TestEnvironment.Transpile(App, COutputMode.SingleFile, options);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(compiled.Emit!.SourceFiles, source => Path.GetFileName(source) == "Scopes.c")));
    }

    /// <summary>The definition of a function of the C program, from its braces on.</summary>
    private static string CFunction(string source, string name)
    {
        int start = source.IndexOf(" Program_" + name + "(", StringComparison.Ordinal);
        while (start >= 0 && source[source.IndexOf('\n', start) - 1] == ';') start = source.IndexOf(" Program_" + name + "(", start + 1, StringComparison.Ordinal);
        Assert.True(start >= 0, $"The definition of {name} was not found.");
        int open = source.IndexOf("\n{\n", start, StringComparison.Ordinal);
        int end = source.IndexOf("\n}\n", open, StringComparison.Ordinal);
        return source.Substring(open + 1, end + 3 - (open + 1));
    }

    [Fact]
    public void C_declares_a_local_at_the_top_of_the_block_the_program_declared_it_in()
    {
        // C89 has declarations at the top of a block only, so that is where each one is, and the variable of a
        // "for" is in the block the loop is in. Nothing is given a value there: the statement of the program does.
        Assert.Equal(
            "{\n" +
            "    cs2x_int32 total;\n" +
            "    cs2x_int32 i;\n" +
            "\n" +
            "    total = 0;\n" +
            "    for (i = 0; i < items->base.length; i++)\n" +
            "    {\n" +
            "        cs2x_int32 item;\n" +
            "        item = items->items[i];\n" +
            "        if (item > limit)\n" +
            "        {\n" +
            "            cs2x_int32 over;\n" +
            "            over = item - limit;\n" +
            "            total += over * 2;\n" +
            "        }\n" +
            "        else\n" +
            "        {\n" +
            "            cs2x_int32 under;\n" +
            "            under = limit - item;\n" +
            "            total -= under;\n" +
            "        }\n" +
            "    }\n" +
            "    while (total > 100)\n" +
            "    {\n" +
            "        cs2x_int32 half;\n" +
            "        half = total / 2;\n" +
            "        total = half;\n" +
            "    }\n" +
            "    return total;\n" +
            "}\n",
            CFunction(CSource(BuildOptions.Default), "Sum"));
    }

    [Fact]
    public void C_keeps_the_braces_the_program_wrote_and_a_name_for_each_local()
    {
        string siblings = CFunction(CSource(BuildOptions.Default), "Siblings");

        // A name is one variable in a C function: two locals of the program with one name keep two names.
        Assert.Contains("    cs2x_int32 i;\n    cs2x_int32 i_2;\n", siblings);
        Assert.Contains(
            "    {\n" +
            "        cs2x_int32 extra;\n" +
            "        extra = total * 2;\n" +
            "        total += extra;\n" +
            "    }\n" +
            "    {\n" +
            "        cs2x_int32 extra_2;\n" +
            "        extra_2 = total - 1;\n" +
            "        total = extra_2;\n" +
            "    }\n",
            siblings);
    }

    [Fact]
    public void C_keeps_every_local_of_a_function_with_try_at_its_top()
    {
        // The safe form of exceptions on C (AGENTS.md, "Performance & Size Options"): the locals of such a function
        // are volatile and declared once, where no jump of the unwinding passes them.
        string guarded = CFunction(CSource(BuildOptions.Default), "Guarded");
        Assert.StartsWith(
            "{\n" +
            "    cs2x_int32 volatile result;\n" +
            "    cs2x_int32 volatile value;\n" +
            "    cs2x_int32 volatile fallback;\n" +
            "    cs2x_int32 volatile count;\n",
            guarded);
        Assert.DoesNotContain("        cs2x_int32", guarded);
    }

    [Fact]
    public void C_zeroes_a_local_where_it_is_declared_with_stack_nulling()
    {
        string source = CSource(BuildOptions.StackNullingOnly);
        string sum = CFunction(source, "Sum");
        Assert.Contains("    cs2x_int32 total = 0;\n    cs2x_int32 i = 0;\n", sum);
        Assert.Contains("    {\n        cs2x_int32 item = 0;\n        item = items->items[i];\n", sum);
        Assert.Contains("        {\n            cs2x_int32 over = 0;\n            over = item - limit;\n", sum);

        // A section of a switch is entered at its label, past the top of the switch, and "goto case" enters it at
        // its label as well. Its locals start as zero in the block the switch is in, which is entered at its top.
        // A block the program wrote inside a section is entered at its own top.
        Assert.StartsWith(
            "{\n" +
            "    cs2x_string* text = NULL;\n" +
            "    cs2x_int32 zero = 0;\n" +
            "    cs2x_int32 one = 0;\n" +
            "\n" +
            "    switch (kind)\n" +
            "    {\n" +
            "        case 0:\n" +
            "        {\n" +
            "            zero = 10;\n",
            CFunction(source, "Sections"));
        Assert.Contains(
            "        case 2:\n" +
            "        {\n" +
            "            {\n" +
            "                cs2x_int32 two = 0;\n" +
            "                two = 12;\n",
            CFunction(source, "Sections"));

        // Without the option the same locals are declared in their sections.
        string plain = CFunction(CSource(BuildOptions.Default), "Sections");
        Assert.Contains("        case 0:\n        {\n            cs2x_int32 zero;\n            zero = 10;\n", plain);
        Assert.Contains("        case 1:\n        {\n            cs2x_int32 one;\n            one = 11;\n", plain);
        Assert.DoesNotContain("    switch (kind)\n    {\n        cs2x_int32", plain);
    }

    private static readonly Lazy<string> JavaSource = new(() => JavaTestEnvironment.Source(JavaTestEnvironment.Transpile(App, BuildOptions.Default), "program/Program.java"));

    [Fact]
    public void Java_declares_a_local_where_the_program_declared_it()
    {
        Assert.Contains(
            "    public static int Sum(int[] items, int limit) {\n" +
            "        int total = 0;\n" +
            "        for (int i = 0; i < items.length; i++) {\n" +
            "            int item = items[i];\n" +
            "            if (item > limit) {\n" +
            "                int over = item - limit;\n" +
            "                total += over * 2;\n" +
            "            } else {\n" +
            "                int under = limit - item;\n" +
            "                total -= under;\n" +
            "            }\n" +
            "        }\n" +
            "        while (total > 100) {\n" +
            "            int half = total / 2;\n" +
            "            total = half;\n" +
            "        }\n" +
            "        return total;\n" +
            "    }\n",
            JavaSource.Value);
    }

    [Fact]
    public void Java_keeps_the_names_and_the_braces_of_the_program()
    {
        // "i", "step" and "extra" are each two or three locals of the program, in blocks side by side.
        Assert.Contains(
            "    public static int Siblings(int count) {\n" +
            "        int total = 0;\n" +
            "        for (int i = 0; i < count; i++) {\n" +
            "            int step = i * 2;\n" +
            "            total += step;\n" +
            "        }\n" +
            "        for (int i = count; i > 0; i--) {\n" +
            "            int step = i + 1;\n" +
            "            total -= step;\n" +
            "        }\n" +
            "        {\n" +
            "            int extra = total * 2;\n" +
            "            total += extra;\n" +
            "        }\n" +
            "        {\n" +
            "            int extra = total - 1;\n" +
            "            total = extra;\n" +
            "        }\n" +
            "        do {\n" +
            "            int step = total / 3;\n" +
            "            total -= step + 1;\n" +
            "        } while (total > 10);\n" +
            "        return total;\n" +
            "    }\n",
            JavaSource.Value);
    }

    [Fact]
    public void Java_declares_the_variables_of_a_header_in_the_header()
    {
        // A local the program declared without a value starts as the zero of its type: Java reads the lowered
        // forms of a method with its own rules for what is assigned, which are not the ones C# checked.
        Assert.Contains(
            "    public static int Headers(int[] items) {\n" +
            "        int total = 0;\n" +
            "        for (int i = 0, n = items.length; i < n; i++) {\n" +
            "            total += items[i];\n" +
            "        }\n" +
            "        for (int i = items.length - 1, last = 0; i >= 0; i--) {\n" +
            "            total += last;\n" +
            "            last = items[i];\n" +
            "        }\n" +
            "        int k = 0;\n" +
            "        k = 0;\n" +
            "        for (; k < 3; k++) {\n" +
            "            total += k;\n" +
            "        }\n" +
            "        return total + k;\n" +
            "    }\n",
            JavaSource.Value);
    }

    [Fact]
    public void Java_keeps_at_the_top_of_a_method_what_would_make_an_object_every_round()
    {
        // A struct local that owns one object for the whole method, and the holder of a local passed with "out":
        // declared in the loop, each would be made again in every round.
        Assert.Contains(
            "    public static int Structs(int count) {\n" +
            "        program.Pair copy = new program.Pair();\n" +
            "        int total = 0;\n" +
            "        for (int i = 0; i < count; i++) {\n" +
            "            program.Pair pair = program.Pair.$ctor__Int32_Int32(new program.Pair(), i, i + 1);\n",
            JavaSource.Value);
        Assert.Contains(
            "    public static int Outs(int count) {\n" +
            "        cs2x.runtime.RefInt high$h = new cs2x.runtime.RefInt();\n" +
            "        cs2x.runtime.RefInt low$h = new cs2x.runtime.RefInt();\n" +
            "        int total = 0;\n" +
            "        for (int i = 0; i < count; i++) {\n" +
            "            program.Program.Split(i * 37, high$h, low$h);\n",
            JavaSource.Value);
    }

    [Fact]
    public void Java_declares_a_local_in_the_block_a_lowered_jump_makes()
    {
        Assert.Contains(
            "    public static int Jumps(int value) {\n" +
            "        int result = 0;\n" +
            "        $j1: {\n" +
            "            $j2: {\n" +
            "                if (value < 0) {\n" +
            "                    break $j2;\n" +
            "                }\n" +
            "                int positive = value * 3;\n" +
            "                result = positive;\n" +
            "                break $j1;\n" +
            "            }\n" +
            "            int minus = -value;\n" +
            "            result = minus;\n" +
            "        }\n" +
            "        return result;\n" +
            "    }\n",
            JavaSource.Value);
    }

    private static readonly Lazy<string> Script = new(() => JSTestEnvironment.Script(JSTestEnvironment.Transpile(App, BuildOptions.Default)));

    [Fact]
    public void JavaScript_writes_var_where_the_program_declared_the_local()
    {
        Assert.Equal(
            "function Program_Sum(items, limit) {\n" +
            "    var total = 0;\n" +
            "    for (var i = 0; i < items.length; i = ((i | 0) + 1) | 0) {\n" +
            "        var item = items[i];\n" +
            "        if (item > limit) {\n" +
            "            var over = ((item | 0) - (limit | 0)) | 0;\n" +
            "            total = ((total | 0) + Math.imul(over, 2)) | 0;\n" +
            "        } else {\n" +
            "            var under = ((limit | 0) - (item | 0)) | 0;\n" +
            "            total = ((total | 0) - (under | 0)) | 0;\n" +
            "        }\n" +
            "    }\n" +
            "    while (total > 100) {\n" +
            "        var half = (total / 2) | 0;\n" +
            "        total = half;\n" +
            "    }\n" +
            "    return total;\n" +
            "}\n",
            JSTestEnvironment.Function(Script.Value, "Program_Sum"));
    }

    [Fact]
    public void JavaScript_keeps_the_braces_of_the_program_and_a_name_for_each_local()
    {
        // "var" belongs to the function, so two locals of the program with one name keep two names.
        string siblings = JSTestEnvironment.Function(Script.Value, "Program_Siblings");
        Assert.Contains("    for (var i = 0; i < count; i = ((i | 0) + 1) | 0) {\n        var step = Math.imul(i, 2);\n", siblings);
        Assert.Contains("    for (var i_2 = count; i_2 > 0; i_2 = ((i_2 | 0) - 1) | 0) {\n        var step_2 = ((i_2 | 0) + 1) | 0;\n", siblings);
        Assert.Contains(
            "    {\n" +
            "        var extra = Math.imul(total, 2);\n" +
            "        total = ((total | 0) + (extra | 0)) | 0;\n" +
            "    }\n" +
            "    {\n" +
            "        var extra_2 = ((total | 0) - 1) | 0;\n" +
            "        total = extra_2;\n" +
            "    }\n",
            siblings);

        // The file stays one that an engine too old for the program can read and refuse (DOCS.md): no "let".
        Assert.DoesNotMatch(@"\blet\b", JSTestEnvironment.Code(Script.Value));
    }

    [Fact]
    public void JavaScript_declares_the_variables_of_a_header_in_the_header_and_both_halves_of_a_long()
    {
        string headers = JSTestEnvironment.Function(Script.Value, "Program_Headers");
        Assert.Contains("    for (var i = 0, n = items.length; i < n; i = ((i | 0) + 1) | 0) {\n", headers);
        Assert.Contains("    for (var i_2 = ((items.length | 0) - 1) | 0, last = 0; i_2 >= 0; i_2 = ((i_2 | 0) - 1) | 0) {\n", headers);
        Assert.Contains("    var k;\n    k = 0;\n    for (; k < 3; k = ((k | 0) + 1) | 0) {\n", headers);

        string wide = JSTestEnvironment.Function(Script.Value, "Program_Wide");
        Assert.StartsWith(
            "function Program_Wide(count) {\n" +
            "    var $t1, $t2, $t3, $t4, $t5, $t6;\n" +
            "    var total = 0;\n" +
            "    var total$hi = 0;\n" +
            "    for (var i = 0; i < count; i = ((i | 0) + 1) | 0) {\n" +
            "        $t1 = cs2x_mul64(i, i >> 31, i, i >> 31);\n" +
            "        $t2 = cs2x_hi;\n" +
            "        var square = $t1;\n" +
            "        var square$hi = $t2;\n",
            wide);
    }

    [Fact]
    public void JavaScript_keeps_at_the_top_of_a_function_what_would_make_an_object_every_round()
    {
        Assert.StartsWith(
            "function Program_Outs(count) {\n" +
            "    var high$h = { v: 0 }, low$h = { v: 0 };\n" +
            "    var total = 0;\n" +
            "    for (var i = 0; i < count; i = ((i | 0) + 1) | 0) {\n" +
            "        Program_Split(Math.imul(i, 37), high$h, \"v\", low$h, \"v\");\n",
            JSTestEnvironment.Function(Script.Value, "Program_Outs"));
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void Python_has_no_declarations_and_writes_a_local_where_it_first_gets_a_value(string platform)
    {
        string text = PythonTestEnvironment.Program(PythonTestEnvironment.Transpile(App, BuildOptions.Default, platform));
        Assert.Contains(
            "def Program_Later(value):\n" +
            "    if value > 0:\n" +
            "        twice = value * 2\n" +
            "        result = twice\n" +
            "    else:\n" +
            "        result = -value\n" +
            "    i = 0\n" +
            "    while i < 3:\n" +
            "        if i == 1:\n" +
            "            kept = 100\n" +
            "        else:\n" +
            "            kept = i\n" +
            "        result += kept\n" +
            "        i += 1\n" +
            "    return result\n",
            text);
    }
}

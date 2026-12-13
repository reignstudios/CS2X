using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using CS2X.Emitter.Java;
using CS2X.Emitter.JS;
using CS2X.Emitter.Python;
using CS2X.IntermediateSyntax;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of collections: <c>List&lt;T&gt;</c>, <c>foreach</c> over a collection, the modified
/// <c>IEnumerable&lt;T&gt;</c> and <c>IEnumerator&lt;T&gt;</c>, and <c>[CS2X.NativeFieldName]</c>.
/// Tests/Apps/Collections is the program every target runs against the output of .NET; here the
/// IntermediateSyntax and the code of the emitters are read, and the two programs .NET cannot
/// stand for are run: Tests/Runtime/ListArrays (<c>GetBackingArray()</c> and
/// <c>[NativeFieldName]</c>, which .NET does not have) and Tests/Runtime/ListChanges (a list
/// changed while a foreach walks it, where .NET throws and CS2X checks nothing).
///
/// foreach over a collection calls the public <c>GetEnumerator()</c> of the collection and the
/// <c>MoveNext()</c> of its enumerator directly and reads <c>Current</c>, a field where the
/// enumerator declares it as one. Nothing is boxed and no interface is called: a parameter of the
/// type <c>IEnumerable&lt;T&gt;</c> has the type of its argument, and an array given for it is
/// walked by index.
///
/// How a list keeps its items is the core library's of each target. Where an array is resized in
/// place (C through the garbage collector, Python) the array is exactly as long as the list and
/// <c>Count</c> is its length field, by <c>[NativeFieldName]</c>. Where an array has a fixed size
/// (JavaScript's typed arrays, Java) the array has spare capacity and <c>Count</c> is a field.
/// </summary>
public sealed class CollectionTests
{
    private const string App = "Apps/Collections";
    private const string ListArrays = "Runtime/ListArrays";
    private const string ListChanges = "Runtime/ListChanges";

    private static readonly BuildOptions ArgumentChecks = BuildOptions.FromArguments(new[] { "--argument-checks" });

    private static readonly Lazy<IRProgram> Loaded = new(Load);

    private static IRProgram Load()
    {
        string source = Path.Combine(TestEnvironment.ProgramDirectory(App), "Program.cs");
        ProjectInfo coreLib = ProjectLoader.Load(TestEnvironment.CoreLibProject);
        ProjectInfo project = ProjectLoader.FromSources("Collections", Path.GetDirectoryName(source)!, new[] { source }, new[] { coreLib });
        FrontEndResult result = FrontEnd.Load(project, CCompiler.Analyzers?.Invoke());
        Assert.True(result.Success, "Loading failed:\n" + string.Join("\n", result.Diagnostics));
        Assert.Empty(result.Errors);
        return result.Program!;
    }

    private static string Text(string program, string file)
    {
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(TestEnvironment.ProgramDirectory(program), file)));
    }

    // ---- IntermediateSyntax ----------------------------------------------------------------------

    [Fact]
    public void A_property_with_NativeFieldName_has_no_storage_and_no_accessor()
    {
        IRType list = Assert.Single(Loaded.Value.Types, type => type.FullName == "System.Collections.Generic.List<System.Int32>");
        // The list of the C core library is its array and nothing else: Count is the length field of that array.
        Assert.Equal(new[] { "_items" }, list.Fields.Select(field => field.Name));
        Assert.DoesNotContain(list.Methods, method => method.Name == "get_Count");
    }

    [Fact]
    public void No_interface_of_a_collection_and_no_method_of_one_is_compiled()
    {
        Assert.DoesNotContain(Loaded.Value.Types, type => type.FullName.Contains("IEnumera"));
        Assert.DoesNotContain(Loaded.Value.AllMethods, method => method.Name.Contains("IEnumera"));
        // An enumerator is a struct or class of its own, with the two members foreach uses.
        IRType enumerator = Assert.Single(Loaded.Value.Types, type => type.FullName == "System.Collections.Generic.List<System.Int32>.Enumerator");
        Assert.Equal(IRTypeKind.Struct, enumerator.Kind);
        Assert.Equal(new[] { ".ctor", "MoveNext" }, enumerator.Methods.Select(method => method.Name).OrderBy(name => name, StringComparer.Ordinal));
        Assert.Contains(enumerator.Fields, field => field.Name == "Current" && field.IsProperty);
    }

    // ---- The four emitters -----------------------------------------------------------------------
    //
    // Program.Sum of Tests/Apps/Collections, called with a List<int> and with an int[]:
    //
    //     private static int Sum(IEnumerable<int> items)
    //     {
    //         int total = 0;
    //         foreach (int item in items) total += item;
    //         return total;
    //     }

    [Fact]
    public void The_C_emitter_writes_a_list_that_is_its_array()
    {
        CCompileResult compiled = TestEnvironment.Transpile(App, COutputMode.SingleFile, BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        string source = TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(compiled.Emit!.SourceFiles, file => Path.GetFileName(file) == "Collections.c")));

        // No count and no capacity: the array is exactly as long as the list.
        Assert.Contains(
            "struct System_Collections_Generic_List_System_Int32\n" +
            "{\n" +
            "    cs2x_object base;\n" +
            "    System_Int32_Array* items;\n" +
            "};\n",
            source);
        // Count is the length field of the array, read in place.
        Assert.Contains("System_Int32_ToString(numbers->items->base.length)", source);
        Assert.DoesNotContain("get_Count", source);
        // Add resizes the array by one item, which the collector does in place where the block has the room.
        Assert.Contains(
            "static void System_Collections_Generic_List_System_Int32_Add(System_Collections_Generic_List_System_Int32* self, cs2x_int32 item)\n" +
            "{\n" +
            "    cs2x_int32 count;\n" +
            "\n" +
            "    count = self->items->base.length;\n" +
            "    System_Array_Resize_Int32(&self->items, count + 1);\n" +
            "    self->items->items[count] = item;\n" +
            "}\n",
            source);

        // foreach over the list: the enumerator is a struct in a local, and its two members are used directly.
        Assert.Contains(
            "static cs2x_int32 Program_Sum_List_System_Int32(System_Collections_Generic_List_System_Int32* items)\n" +
            "{\n" +
            "    cs2x_int32 total;\n" +
            "    System_Collections_Generic_List_System_Int32_Enumerator temp0;\n" +
            "\n" +
            "    total = 0;\n" +
            "    temp0 = System_Collections_Generic_List_System_Int32_GetEnumerator(items);\n" +
            "    while (System_Collections_Generic_List_System_Int32_Enumerator_MoveNext(&temp0))\n" +
            "    {\n" +
            "        cs2x_int32 item;\n" +
            "        item = temp0.Current;\n" +
            "        total += item;\n" +
            "    }\n" +
            "    return total;\n" +
            "}\n",
            source);
        Assert.Contains(
            "struct System_Collections_Generic_List_System_Int32_Enumerator\n" +
            "{\n" +
            "    System_Collections_Generic_List_System_Int32* list;\n" +
            "    cs2x_int32 index;\n" +
            "    cs2x_int32 Current;\n" +
            "};\n",
            source);
        // The same method with an array is the index loop of an array.
        Assert.Contains(
            "    for (; temp1 < temp0->base.length; temp1++)\n" +
            "    {\n" +
            "        cs2x_int32 item;\n" +
            "        item = temp0->items[temp1];\n" +
            "        total += item;\n" +
            "    }\n",
            source);

        // Nothing of an interface is written, nothing is boxed, and an enumerator has no type record.
        Assert.DoesNotContain("IEnumera", source);
        Assert.DoesNotContain("cs2x_box", source);
        Assert.DoesNotMatch(@"\bSystem_Collections_Generic_List_System_Int32_Enumerator__vt\b", source);
    }

    [Fact]
    public void The_JavaScript_emitter_writes_a_list_with_spare_capacity()
    {
        string script = JSTestEnvironment.Script(JSTestEnvironment.Transpile(App, BuildOptions.Default));
        // An array of numbers is a typed array and has a fixed size, so the list counts its items.
        Assert.Contains(
            "function System_Collections_Generic_List_System_Int32() {\n" +
            "    this.items = null;\n" +
            "    this.Count = 0;\n" +
            "}\n",
            script);
        Assert.Equal(
            "function System_Collections_Generic_List_System_Int32_Add($this, item) {\n" +
            "    if ($this.Count === $this.items.length) {\n" +
            "        System_Array_Resize_Int32($this, \"items\", Math.imul($this.Count, 2));\n" +
            "    }\n" +
            "    $this.items[$this.Count] = item;\n" +
            "    $this.Count = (($this.Count | 0) + 1) | 0;\n" +
            "}\n",
            JSTestEnvironment.Function(script, "System_Collections_Generic_List_System_Int32_Add"));
        Assert.Contains("System_Int32_ToString(numbers.Count)", script);
        Assert.DoesNotContain("get_Count", script);

        Assert.Equal(
            "function Program_Sum_List_System_Int32(items) {\n" +
            "    var total = 0;\n" +
            "    System_Collections_Generic_List_System_Int32_GetEnumerator(items, Program_Sum_List_System_Int32$$temp0);\n" +
            "    while (System_Collections_Generic_List_System_Int32_Enumerator_MoveNext(Program_Sum_List_System_Int32$$temp0)) {\n" +
            "        var item = Program_Sum_List_System_Int32$$temp0.Current;\n" +
            "        total = ((total | 0) + (item | 0)) | 0;\n" +
            "    }\n" +
            "    return total;\n" +
            "}\n",
            JSTestEnvironment.Function(script, "Program_Sum_List_System_Int32"));
        Assert.Contains("    for (; temp1 < temp0.length; temp1 = ((temp1 | 0) + 1) | 0) {\n", JSTestEnvironment.Function(script, "Program_Sum_Int32_Array"));
        Assert.DoesNotContain("IEnumera", script);
        Assert.DoesNotContain("$box", script);
    }

    [Fact]
    public void The_Java_emitter_writes_a_list_with_spare_capacity()
    {
        JavaCompileResult compiled = JavaTestEnvironment.Transpile(App, BuildOptions.Default);
        string list = JavaTestEnvironment.Source(compiled, "system/collections/generic/List_Int32.java");
        // A Java array has a fixed size, so the list counts its items.
        Assert.Contains("    public int[] _items;\n    public int Count;\n", list);
        Assert.Contains(
            "    public void Add(int item) {\n" +
            "        cs2x.runtime.RefObject $t1 = null;\n" +
            "        if (this.Count == this._items.length) {\n",
            list);
        Assert.Contains(
            "        this._items[this.Count] = item;\n" +
            "        this.Count++;\n" +
            "    }\n",
            list);
        Assert.DoesNotContain("get_Count", list);
        Assert.DoesNotContain("implements system", list);

        string program = JavaTestEnvironment.Source(compiled, "program/Program.java");
        Assert.Contains("system.Int32.ToString(numbers.Count)", program);
        Assert.Contains(
            "    public static int Sum_List_Int32(system.collections.generic.List_Int32 items) {\n" +
            "        system.collections.generic.List_Int32_Enumerator temp0 = null;\n" +
            "        int total = 0;\n" +
            "        temp0 = items.GetEnumerator();\n" +
            "        while (temp0.MoveNext()) {\n" +
            "            int item = temp0.Current;\n" +
            "            total += item;\n" +
            "        }\n" +
            "        return total;\n" +
            "    }\n",
            program);
        Assert.Contains("        for (; temp1 < temp0.length; temp1++) {\n", program);
        Assert.DoesNotContain(compiled.Emit!.SourceFiles, file => Path.GetFileName(file).Contains("IEnumera"));
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void The_Python_emitter_writes_a_list_that_is_its_array(string platform)
    {
        string text = PythonTestEnvironment.Program(PythonTestEnvironment.Transpile(App, BuildOptions.Default, platform));
        // An array is a Python list, which grows in place: no count, and Add is its append.
        Assert.Contains(
            "class System_Collections_Generic_List_System_Int32(System_Object):\n" +
            "    __slots__ = (\"items\",)\n",
            text);
        Assert.Contains(
            "def System_Collections_Generic_List_System_Int32_Add(self, item):\n" +
            "    self.items.append(item)\n",
            text);
        Assert.Contains("System_Int32_ToString(len(numbers.items))", text);
        Assert.DoesNotContain("get_Count", text);

        Assert.Contains(
            "def Program_Sum_List_System_Int32(items):\n" +
            "    total = 0\n" +
            "    temp0 = System_Collections_Generic_List_System_Int32_GetEnumerator(items)\n" +
            "    while System_Collections_Generic_List_System_Int32_Enumerator_MoveNext(temp0):\n" +
            "        item = temp0.Current\n" +
            "        total += item\n" +
            "    return total\n",
            text);
        Assert.Contains(
            "    while temp1 < len(temp0):\n" +
            "        item = temp0[temp1]\n",
            text);
        Assert.DoesNotContain("IEnumera", text);
    }

    // ---- GetBackingArray() and [NativeFieldName] in a program ------------------------------------

    private static ProcessResult RunOnC(string program, string compiler, BuildOptions options, string? variant = null)
    {
        CToolchain? toolchain = CToolchainLocator.Find(compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");

        CCompileResult compiled = TestEnvironment.Transpile(program, COutputMode.SingleFile, options, variant);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain!);
        Assert.True(built.Success, $"Building with {compiler} failed:\n{built.Log}");

        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(5));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
        Assert.True(run.ExitCode == 0, $"Exit code {run.ExitCode}.\nStandard error:\n{run.StandardError}");
        return run;
    }

    /// <summary>What Runtime/ListArrays prints where the array of a list has spare capacity.</summary>
    private static string WithSpareCapacity(string expected)
    {
        const string line = "the array is as long as the list: ";
        Assert.Contains(line + "True\n", expected);
        return expected.Replace(line + "True\n", line + "False\n");
    }

    [Theory]
    [InlineData("gcc", false)]
    [InlineData("clang", true)]
    [InlineData("msvc", false)]
    [InlineData("msvc", true)]
    public void On_C_the_backing_array_is_the_list_itself_and_exactly_as_long(string compiler, bool argumentChecks)
    {
        BuildOptions options = argumentChecks ? ArgumentChecks : BuildOptions.Default;
        ProcessResult run = RunOnC(ListArrays, compiler, options);
        Assert.Equal(TestEnvironment.ExpectedOutput(ListArrays, options), TestEnvironment.NormalizeNewlines(run.StandardOutput));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void On_JavaScript_the_backing_array_is_the_list_itself_and_has_spare_capacity(bool argumentChecks)
    {
        JSTestEnvironment.SkipWithoutNode();
        BuildOptions options = argumentChecks ? ArgumentChecks : BuildOptions.Default;
        JSCompileResult compiled = JSTestEnvironment.Transpile(ListArrays, options);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        ProcessResult run = JSTestEnvironment.Run(compiled);
        Assert.Equal(WithSpareCapacity(TestEnvironment.ExpectedOutput(ListArrays, options)), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.True(run.ExitCode == 0, $"Exit code {run.ExitCode}.\nStandard error:\n{run.StandardError}");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void On_Java_the_backing_array_is_the_list_itself_and_has_spare_capacity(bool argumentChecks)
    {
        JavaTestEnvironment.SkipWithoutJdk();
        BuildOptions options = argumentChecks ? ArgumentChecks : BuildOptions.Default;
        JavaCompileResult compiled = JavaTestEnvironment.Transpile(ListArrays, options);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        ProcessResult run = JavaTestEnvironment.Run(JavaTestEnvironment.Build(compiled));
        Assert.Equal(WithSpareCapacity(TestEnvironment.ExpectedOutput(ListArrays, options)), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.True(run.ExitCode == 0, $"Exit code {run.ExitCode}.\nStandard error:\n{run.StandardError}");
    }

    [Theory]
    [InlineData("python-3.4", false)]
    [InlineData("python-3.4", true)]
    [InlineData("python-2.7", false)]
    [InlineData("python-2.7", true)]
    public void On_Python_the_backing_array_is_the_list_itself_and_exactly_as_long(string platform, bool argumentChecks)
    {
        PythonTestEnvironment.SkipWithoutPython(platform);
        PythonTestEnvironment.AssertRuns(ListArrays, argumentChecks ? ArgumentChecks : BuildOptions.Default, platform);
    }

    // ---- A list that is changed while a foreach walks it ------------------------------------------

    [Theory]
    [InlineData("gcc")]
    [InlineData("clang")]
    [InlineData("msvc")]
    public void On_C_a_list_changed_while_it_is_walked_is_walked_as_it_now_is(string compiler)
    {
        ProcessResult run = RunOnC(ListChanges, compiler, BuildOptions.Default);
        Assert.Equal(Text(ListChanges, "expected.txt"), TestEnvironment.NormalizeNewlines(run.StandardOutput));
    }

    [Fact]
    public void On_JavaScript_a_list_changed_while_it_is_walked_is_walked_as_it_now_is()
    {
        JSTestEnvironment.SkipWithoutNode();
        JSTestEnvironment.AssertRuns(ListChanges, BuildOptions.Default);
    }

    [Fact]
    public void On_Java_a_list_changed_while_it_is_walked_is_walked_as_it_now_is()
    {
        JavaTestEnvironment.SkipWithoutJdk();
        JavaTestEnvironment.AssertRuns(ListChanges, BuildOptions.Default);
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void On_Python_a_list_changed_while_it_is_walked_is_walked_as_it_now_is(string platform)
    {
        PythonTestEnvironment.SkipWithoutPython(platform);
        PythonTestEnvironment.AssertRuns(ListChanges, BuildOptions.Default, platform);
    }

    [Fact]
    public void What_is_documented_as_different_is_different_from_dotnet()
    {
        string cs2x = Text(ListChanges, "expected.txt");
        string dotnet = Text(ListChanges, "dotnet.txt");
        // .NET stops the loop with InvalidOperationException at its next step.
        Assert.Equal(
            "added while walking: stopped after 1 \n" +
            "removed while walking: stopped after 1 2 \n" +
            "by index: walked 2 3 10 4 of 4\n",
            dotnet);
        // CS2X checks nothing: the loop goes on over the list as it now is.
        Assert.Equal(
            "added while walking: walked 1 2 3 10 20 of 5\n" +
            "removed while walking: walked 1 2 10 20 of 4\n" +
            "by index: walked 2 3 10 20 4 of 5\n",
            cs2x);
    }

    // ---- The collector --------------------------------------------------------------------------

    [Theory]
    [InlineData("gcc")]
    [InlineData("clang")]
    [InlineData("msvc")]
    public void Lists_and_their_enumerators_survive_a_collection_at_every_allocation(string compiler)
    {
        // The array of a list is resized through the collector, and an enumerator is a struct in a
        // local that holds the list: PortableGC in its stress mode frees whatever it is not shown.
        ProcessResult run = RunOnC(App, compiler, BuildOptions.Default, TestEnvironment.StressVariant);
        Assert.Equal(TestEnvironment.ExpectedOutput(App, BuildOptions.Default), TestEnvironment.NormalizeNewlines(run.StandardOutput));
    }
}

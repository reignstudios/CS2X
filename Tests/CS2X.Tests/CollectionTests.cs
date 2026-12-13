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
/// Tests/Apps/Lists is the program every target runs against the output of .NET; here the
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
/// How a list keeps its items is the core library's of each target. Python resizes an array in
/// place: the array is exactly as long as the list and <c>Count</c> is its length, by
/// <c>[NativeFieldName]</c>. JavaScript's typed arrays and the arrays of Java have a fixed size:
/// the array has spare capacity and <c>Count</c> is a field. C has both layouts, each a file of
/// its own in the core library (List.cs and List.Memory.cs): the one with spare capacity is the
/// default of every platform so far (speed), and <c>--collections memory</c> builds the one
/// whose array is exactly as long as the list. Every test of a C program here runs both.
/// </summary>
public sealed class CollectionTests
{
    private const string App = "Apps/Lists";
    private const string ListArrays = "Runtime/ListArrays";
    private const string ListChanges = "Runtime/ListChanges";

    private static readonly BuildOptions ArgumentChecks = BuildOptions.FromArguments(new[] { "--argument-checks" });

    /// <summary>Tests/Apps/Lists in the layout a build has by default (speed), and in the memory layout.</summary>
    private static readonly Lazy<IRProgram> Loaded = new(() => Load(null));
    private static readonly Lazy<IRProgram> LoadedForMemory = new(() => Load(CCollectionLayout.Memory));

    private static IRProgram Load(CCollectionLayout? collections)
    {
        string source = Path.Combine(TestEnvironment.ProgramDirectory(App), "Program.cs");
        ProjectInfo coreLib = ProjectLoader.Load(TestEnvironment.CoreLibProject);
        ProjectInfo project = ProjectLoader.FromSources("Lists", Path.GetDirectoryName(source)!, new[] { source }, new[] { coreLib });
        FrontEndResult result = FrontEnd.Load(project, CCompiler.Analyzers?.Invoke(), CEmitter.BuildSymbols(new CEmitterOptions { Collections = collections }));
        Assert.True(result.Success, "Loading failed:\n" + string.Join("\n", result.Diagnostics));
        Assert.Empty(result.Errors);
        return result.Program!;
    }

    private static CCollectionLayout Layout(string name) => name == "memory" ? CCollectionLayout.Memory : CCollectionLayout.Speed;

    private static string Text(string program, string file)
    {
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(TestEnvironment.ProgramDirectory(program), file)));
    }

    // ---- IntermediateSyntax ----------------------------------------------------------------------

    [Fact]
    public void A_property_with_NativeFieldName_has_no_storage_and_no_accessor()
    {
        IRType list = Assert.Single(LoadedForMemory.Value.Types, type => type.FullName == "System.Collections.Generic.List<System.Int32>");
        // The list of the memory layout is its array and nothing else: Count is the length field of that array.
        Assert.Equal(new[] { "_items" }, list.Fields.Select(field => field.Name));
        Assert.DoesNotContain(list.Methods, method => method.Name == "get_Count");
    }

    [Fact]
    public void The_list_of_the_speed_layout_counts_its_items_in_a_field()
    {
        IRType list = Assert.Single(Loaded.Value.Types, type => type.FullName == "System.Collections.Generic.List<System.Int32>");
        Assert.Equal(new[] { "_items", "Count" }, list.Fields.Select(field => field.Name));
        Assert.Contains(list.Fields, field => field.Name == "Count" && field.IsProperty);
        Assert.DoesNotContain(list.Methods, method => method.Name is "get_Count" or "set_Count");
    }

    [Theory]
    [InlineData("speed")]
    [InlineData("memory")]
    public void No_interface_of_a_collection_and_no_method_of_one_is_compiled(string layout)
    {
        IRProgram program = (layout == "memory" ? LoadedForMemory : Loaded).Value;
        Assert.DoesNotContain(program.Types, type => type.FullName.Contains("IEnumera"));
        Assert.DoesNotContain(program.AllMethods, method => method.Name.Contains("IEnumera"));
        // An enumerator is a struct or class of its own, with the two members foreach uses.
        IRType enumerator = Assert.Single(program.Types, type => type.FullName == "System.Collections.Generic.List<System.Int32>.Enumerator");
        Assert.Equal(IRTypeKind.Struct, enumerator.Kind);
        Assert.Equal(new[] { ".ctor", "MoveNext" }, enumerator.Methods.Select(method => method.Name).OrderBy(name => name, StringComparer.Ordinal));
        Assert.Contains(enumerator.Fields, field => field.Name == "Current" && field.IsProperty);
    }

    // ---- The layout of a build -------------------------------------------------------------------

    [Fact]
    public void The_platform_decides_the_layout_and_the_option_overrides_it()
    {
        // Every platform so far favors speed. A platform that is short of memory says so in CPlatformSettings.Collections.
        foreach (CS2X.Core.Platforms.Platform platform in CS2X.Core.Platforms.PlatformCatalog.All.Where(CPlatformSettings.Supports))
        {
            Assert.Equal(CCollectionLayout.Speed, CPlatformSettings.For(platform).Collections);
            Assert.Equal(CCollectionLayout.Speed, CEmitter.CollectionLayout(new CEmitterOptions { Platform = platform }));
            Assert.Equal(CCollectionLayout.Memory, CEmitter.CollectionLayout(new CEmitterOptions { Platform = platform, Collections = CCollectionLayout.Memory }));
            Assert.Equal(CCollectionLayout.Speed, CEmitter.CollectionLayout(new CEmitterOptions { Platform = platform, Collections = CCollectionLayout.Speed }));
        }
        Assert.Null(new CEmitterOptions().Collections);
        Assert.Equal(CCollectionLayout.Speed, CEmitter.CollectionLayout(null));

        // The layout reaches the core library as a symbol, and only the memory layout defines one.
        Assert.False(CEmitter.BuildSymbols(null)[CEmitter.CollectionsMemoryDefine]);
        Assert.False(CEmitter.BuildSymbols(new CEmitterOptions { Collections = CCollectionLayout.Speed })[CEmitter.CollectionsMemoryDefine]);
        Assert.True(CEmitter.BuildSymbols(new CEmitterOptions { Collections = CCollectionLayout.Memory })[CEmitter.CollectionsMemoryDefine]);

        CCompileResult speed = TestEnvironment.Transpile(App, COutputMode.SingleFile, BuildOptions.Default);
        CCompileResult asked = TestEnvironment.Transpile(App, COutputMode.SingleFile, BuildOptions.Default, collections: CCollectionLayout.Speed);
        CCompileResult memory = TestEnvironment.Transpile(App, COutputMode.SingleFile, BuildOptions.Default, collections: CCollectionLayout.Memory);
        Assert.DoesNotContain(CEmitter.CollectionsMemoryDefine, speed.Emit!.Defines);
        Assert.DoesNotContain(CEmitter.CollectionsMemoryDefine, asked.Emit!.Defines);
        Assert.Contains(CEmitter.CollectionsMemoryDefine, memory.Emit!.Defines);

        // "--collections speed" is the default written out: the same C.
        string Source(CCompileResult compiled) => File.ReadAllText(Assert.Single(compiled.Emit!.SourceFiles, file => Path.GetFileName(file) == "Lists.c"));
        Assert.Equal(Source(speed), Source(asked));
        Assert.DoesNotContain("collections that favor memory", Source(speed));
        Assert.Contains("collections that favor memory", Source(memory));
    }

    [Theory]
    [InlineData("speed")]
    [InlineData("memory")]
    public void The_command_line_takes_the_layout_for_the_C_target(string layout)
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "collections", "cli-" + layout);
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        TestEnvironment.CommandLineResult written = TestEnvironment.CommandLine(TestEnvironment.ProgramDirectory(App), "--collections", layout, "-o", directory, "-q");
        Assert.True(written.ExitCode == 0, written.Error);
        string source = TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(directory, "Lists.c")));
        Assert.Equal(layout == "memory", source.Contains("#define " + CEmitter.CollectionsMemoryDefine + " 1\n", StringComparison.Ordinal));
        Assert.Equal(layout == "speed", source.Contains("    System_Int32_Array* items;\n    cs2x_int32 Count;\n};\n", StringComparison.Ordinal));
    }

    [Fact]
    public void The_command_line_refuses_a_layout_it_does_not_know()
    {
        string directory = Path.Combine(TestEnvironment.ArtifactsDirectory, "collections", "cli-refused");
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);

        TestEnvironment.CommandLineResult unknown = TestEnvironment.CommandLine(TestEnvironment.ProgramDirectory(App), "--collections", "small", "-o", directory);
        Assert.Equal(2, unknown.ExitCode);
        Assert.Equal("cs2x: unknown layout of collections 'small'. It is --collections speed or --collections memory.\n", TestEnvironment.NormalizeNewlines(unknown.Error));

        TestEnvironment.CommandLineResult missing = TestEnvironment.CommandLine(TestEnvironment.ProgramDirectory(App), "-o", directory, "--collections");
        Assert.Equal(2, missing.ExitCode);
        Assert.Equal("cs2x: option '--collections' needs a value.\n", TestEnvironment.NormalizeNewlines(missing.Error));
        Assert.False(Directory.Exists(directory), "A rejected command line must not write anything.");
    }

    // ---- The four emitters -----------------------------------------------------------------------
    //
    // Program.Sum of Tests/Apps/Lists, called with a List<int> and with an int[]:
    //
    //     private static int Sum(IEnumerable<int> items)
    //     {
    //         int total = 0;
    //         foreach (int item in items) total += item;
    //         return total;
    //     }

    private static string CSource(CCollectionLayout? collections)
    {
        CCompileResult compiled = TestEnvironment.Transpile(App, COutputMode.SingleFile, BuildOptions.Default, collections: collections);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(compiled.Emit!.SourceFiles, file => Path.GetFileName(file) == "Lists.c")));
    }

    [Fact]
    public void The_C_emitter_writes_a_list_with_spare_capacity_by_default()
    {
        string source = CSource(null);

        // The speed layout: the array has spare capacity, and the list counts its items.
        Assert.Contains(
            "struct System_Collections_Generic_List_System_Int32\n" +
            "{\n" +
            "    cs2x_object base;\n" +
            "    System_Int32_Array* items;\n" +
            "    cs2x_int32 Count;\n" +
            "};\n",
            source);
        // Count is that field, read in place.
        Assert.Contains("System_Int32_ToString(numbers->Count)", source);
        Assert.DoesNotContain("get_Count", source);
        // Add stores the item and counts. The array is resized only when it is full, to twice its length.
        Assert.Contains(
            "static void System_Collections_Generic_List_System_Int32_Add(System_Collections_Generic_List_System_Int32* self, cs2x_int32 item)\n" +
            "{\n" +
            "    if (self->Count == self->items->base.length)\n" +
            "    {\n" +
            "        System_Array_Resize_Int32(&self->items, self->Count * 2);\n" +
            "    }\n" +
            "    self->items->items[self->Count] = item;\n" +
            "    self->Count++;\n" +
            "}\n",
            source);
        AssertForEachInC(source);
    }

    [Fact]
    public void The_C_emitter_writes_a_list_that_is_its_array_in_the_memory_layout()
    {
        string source = CSource(CCollectionLayout.Memory);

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
        AssertForEachInC(source);
    }

    /// <summary>What both layouts of the C core library have in common: foreach.</summary>
    private static void AssertForEachInC(string source)
    {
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

    private static ProcessResult RunOnC(string program, string compiler, string layout, BuildOptions options, string? variant = null)
    {
        CToolchain? toolchain = CToolchainLocator.Find(compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");

        // The speed layout is asked for by name here, so that these tests run both layouts whatever a platform decides.
        CCompileResult compiled = TestEnvironment.Transpile(program, COutputMode.SingleFile, options, variant, collections: Layout(layout));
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
    [InlineData("gcc", "speed", false)]
    [InlineData("clang", "speed", true)]
    [InlineData("msvc", "speed", false)]
    [InlineData("msvc", "speed", true)]
    [InlineData("gcc", "memory", false)]
    [InlineData("clang", "memory", true)]
    [InlineData("msvc", "memory", false)]
    [InlineData("msvc", "memory", true)]
    public void On_C_the_backing_array_is_the_list_itself_and_as_long_as_the_layout_says(string compiler, string layout, bool argumentChecks)
    {
        BuildOptions options = argumentChecks ? ArgumentChecks : BuildOptions.Default;
        ProcessResult run = RunOnC(ListArrays, compiler, layout, options);
        // Exactly as long as the list in the memory layout, and longer in the speed layout.
        string expected = TestEnvironment.ExpectedOutput(ListArrays, options);
        Assert.Equal(layout == "memory" ? expected : WithSpareCapacity(expected), TestEnvironment.NormalizeNewlines(run.StandardOutput));
    }

    [Theory]
    [InlineData("gcc", "speed")]
    [InlineData("clang", "speed")]
    [InlineData("msvc", "speed")]
    [InlineData("gcc", "memory")]
    [InlineData("clang", "memory")]
    [InlineData("msvc", "memory")]
    public void On_C_lists_do_what_they_do_in_dotnet_in_both_layouts(string compiler, string layout)
    {
        ProcessResult run = RunOnC(App, compiler, layout, BuildOptions.Default);
        Assert.Equal(TestEnvironment.ExpectedOutput(App, BuildOptions.Default), TestEnvironment.NormalizeNewlines(run.StandardOutput));
    }

    [Theory]
    [InlineData("gcc", false)]
    [InlineData("gcc", true)]
    [InlineData("clang", false)]
    [InlineData("msvc", false)]
    [InlineData("msvc", true)]
    public void The_memory_layout_builds_as_strict_C89(string compiler, bool multiFile)
    {
        // StrictC89AppTests builds every application in the layout of the platform, which is speed.
        // The memory layout gets the same here: -std=c89 -pedantic-errors, and /Za for Visual C++.
        CToolchain? toolchain = CToolchainLocator.Find(compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");

        CCompileResult compiled = TestEnvironment.Transpile(
            App, multiFile ? COutputMode.MultipleFiles : COutputMode.SingleFile, BuildOptions.Default, "c89", collections: CCollectionLayout.Memory);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain!, new CBuildOptions { Standard = CStandard.C89 });
        Assert.True(built.Success, $"Building with {compiler} as C89 failed:\n{built.Log}");
        Assert.Contains(toolchain!.Kind == CCompilerKind.Msvc ? " /Za " : " -std=c89 -pedantic-errors ", built.Log);

        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(2));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
        Assert.Equal(TestEnvironment.ExpectedOutput(App, BuildOptions.Default), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.True(run.ExitCode == 0, $"Exit code {run.ExitCode}.\nStandard error:\n{run.StandardError}");
    }

    [Theory]
    [InlineData("msvc", "speed")]
    [InlineData("msvc", "memory")]
    public void On_C_lists_do_what_they_do_in_dotnet_with_every_check_on(string compiler, string layout)
    {
        ProcessResult run = RunOnC(App, compiler, layout, BuildOptions.Everything);
        Assert.Equal(TestEnvironment.ExpectedOutput(App, BuildOptions.Everything), TestEnvironment.NormalizeNewlines(run.StandardOutput));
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
    [InlineData("gcc", "speed")]
    [InlineData("clang", "speed")]
    [InlineData("msvc", "speed")]
    [InlineData("gcc", "memory")]
    [InlineData("clang", "memory")]
    [InlineData("msvc", "memory")]
    public void On_C_a_list_changed_while_it_is_walked_is_walked_as_it_now_is(string compiler, string layout)
    {
        ProcessResult run = RunOnC(ListChanges, compiler, layout, BuildOptions.Default);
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
    [InlineData("gcc", "speed")]
    [InlineData("clang", "speed")]
    [InlineData("msvc", "speed")]
    [InlineData("gcc", "memory")]
    [InlineData("clang", "memory")]
    [InlineData("msvc", "memory")]
    public void Lists_and_their_enumerators_survive_a_collection_at_every_allocation(string compiler, string layout)
    {
        // The array of a list is resized through the collector, and an enumerator is a struct in a
        // local that holds the list: PortableGC in its stress mode frees whatever it is not shown.
        ProcessResult run = RunOnC(App, compiler, layout, BuildOptions.Default, TestEnvironment.StressVariant);
        Assert.Equal(TestEnvironment.ExpectedOutput(App, BuildOptions.Default), TestEnvironment.NormalizeNewlines(run.StandardOutput));
    }
}

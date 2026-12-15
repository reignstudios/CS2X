using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Emitter.BrightScript;
using CS2X.Emitter.C;
using CS2X.Emitter.C.Toolchain;
using CS2X.Emitter.Java;
using CS2X.Emitter.JS;
using CS2X.Emitter.Python;
using CS2X.IntermediateSyntax;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of <c>Dictionary&lt;TKey, TValue&gt;</c> and <c>HashSet&lt;T&gt;</c>. Tests/Apps/Dictionaries
/// and Tests/Apps/HashSets are the programs every target runs against the output of .NET (the
/// application tests of each target). Here the code of the emitters is read, the C programs run
/// in the memory layout as well (<c>--collections memory</c>), and the program .NET cannot stand
/// for is run on every target: Tests/Runtime/Tables (a key that is not there, a key added twice,
/// removal while a foreach walks, the backing storage, null keys).
///
/// Each core library has its own table. C, JavaScript and Java have a hash table of their own,
/// with the entries in one array of structs (C) or in an array for each field (JavaScript, Java).
/// Python and BrightScript find an entry with the hash table of the language, a dict and an
/// roAssociativeArray: a key the language can hash itself is the key of that table, and any
/// other key is hashed and compared the way <c>EqualityComparer&lt;T&gt;.Default</c> says, with the
/// hash code as the key of the table. Which of the two a Dictionary type does is decided when it
/// is compiled (<c>CS2X.TypeTraits&lt;T&gt;</c>): the other branch is not part of the program.
/// </summary>
public sealed class DictionaryTests
{
    private const string Dictionaries = "Apps/Dictionaries";
    private const string HashSets = "Apps/HashSets";
    private const string Tables = "Runtime/Tables";

    private static readonly BuildOptions ArgumentChecks = BuildOptions.FromArguments(new[] { "--argument-checks" });

    private static CCollectionLayout Layout(string name) => name == "memory" ? CCollectionLayout.Memory : CCollectionLayout.Speed;

    private static IRProgram Load(CCollectionLayout? collections)
    {
        string source = Path.Combine(TestEnvironment.ProgramDirectory(Dictionaries), "Program.cs");
        ProjectInfo coreLib = ProjectLoader.Load(TestEnvironment.CoreLibProject);
        ProjectInfo project = ProjectLoader.FromSources("Dictionaries", Path.GetDirectoryName(source)!, new[] { source }, new[] { coreLib });
        FrontEndResult result = FrontEnd.Load(project, CCompiler.Analyzers?.Invoke(), CEmitter.BuildSymbols(new CEmitterOptions { Collections = collections }));
        Assert.True(result.Success, "Loading failed:\n" + string.Join("\n", result.Diagnostics));
        Assert.Empty(result.Errors);
        return result.Program!;
    }

    private static string CSource(string program, CCollectionLayout? collections)
    {
        CCompileResult compiled = TestEnvironment.Transpile(program, COutputMode.SingleFile, BuildOptions.Default, collections: collections);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        string name = program.Substring(program.IndexOf('/') + 1) + ".c";
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Assert.Single(compiled.Emit!.SourceFiles, file => Path.GetFileName(file) == name)));
    }

    private static ProcessResult RunOnC(string program, string compiler, string layout, BuildOptions options, string? variant = null)
    {
        CToolchain? toolchain = CToolchainLocator.Find(compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");

        CCompileResult compiled = TestEnvironment.Transpile(program, COutputMode.SingleFile, options, variant, collections: Layout(layout));
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain!);
        Assert.True(built.Success, $"Building with {compiler} failed:\n{built.Log}");

        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(10));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
        Assert.True(run.ExitCode == 0, $"Exit code {run.ExitCode}.\nStandard error:\n{run.StandardError}");
        return run;
    }

    // ---- IntermediateSyntax ----------------------------------------------------------------------

    [Theory]
    [InlineData("speed")]
    [InlineData("memory")]
    public void No_interface_no_comparer_and_no_trait_is_compiled(string layout)
    {
        IRProgram program = Load(Layout(layout));
        Assert.DoesNotContain(program.Types, type => type.FullName.Contains("IEnumera"));
        Assert.DoesNotContain(program.Types, type => type.FullName.Contains("EqualityComparer"));
        Assert.DoesNotContain(program.Types, type => type.FullName.Contains("TypeTraits"));
        Assert.DoesNotContain(program.AllMethods, method => method.Name.Contains("IEnumera"));

        // A dictionary type is compiled once for each pair of types it is used with, and its
        // enumerator is a struct with the two members foreach uses.
        Assert.Single(program.Types, type => type.FullName == "System.Collections.Generic.Dictionary<System.Int32, System.String>");
        Assert.Single(program.Types, type => type.FullName == "System.Collections.Generic.Dictionary<System.String, System.Int32>");
        IRType enumerator = Assert.Single(program.Types, type => type.FullName == "System.Collections.Generic.Dictionary<System.Int32, System.String>.Enumerator");
        Assert.Equal(IRTypeKind.Struct, enumerator.Kind);
        Assert.Equal(new[] { ".ctor", "MoveNext" }, enumerator.Methods.Select(method => method.Name).OrderBy(name => name, StringComparer.Ordinal));
        Assert.Contains(enumerator.Fields, field => field.Name == "Current" && field.IsProperty);
    }

    [Fact]
    public void The_dictionary_of_the_speed_layout_has_spare_entries_and_counts_them()
    {
        IRType dictionary = Assert.Single(Load(null).Types, type => type.FullName == "System.Collections.Generic.Dictionary<System.Int32, System.String>");
        Assert.Equal(new[] { "_buckets", "_entries", "_shift", "_used", "_freeList", "_keys", "_values", "Count" }, dictionary.Fields.Select(field => field.Name));
        Assert.DoesNotContain(dictionary.Methods, method => method.Name is "get_Count" or "set_Count");
    }

    [Fact]
    public void The_dictionary_of_the_memory_layout_has_exactly_its_entries()
    {
        IRType dictionary = Assert.Single(Load(CCollectionLayout.Memory).Types, type => type.FullName == "System.Collections.Generic.Dictionary<System.Int32, System.String>");
        // Count is the length field of the array of entries: no count, no free list.
        Assert.Equal(new[] { "_buckets", "_entries", "_shift", "_keys", "_values" }, dictionary.Fields.Select(field => field.Name));
        Assert.DoesNotContain(dictionary.Methods, method => method.Name is "get_Count" or "set_Count");
    }

    // ---- The five emitters -----------------------------------------------------------------------
    //
    // How Dictionary<int, string> and the other dictionaries of Tests/Apps/Dictionaries find the
    // entry of a key.

    [Fact]
    public void The_C_emitter_writes_a_table_over_an_array_of_entries()
    {
        string source = CSource(Dictionaries, null);
        Assert.Contains(
            "struct System_Collections_Generic_Dictionary_System_Int32_System_String_Entry\n" +
            "{\n" +
            "    cs2x_int32 hashCode;\n" +
            "    cs2x_int32 next;\n" +
            "    cs2x_int32 key;\n" +
            "    cs2x_string* value;\n" +
            "};\n",
            source);
        // The bucket is the top bits of the hash code times a constant, and a key is compared
        // with "==" after its hash code: no call, no comparer, nothing boxed.
        Assert.Contains(
            "    hashCode = System_Int32_GetHashCode(key);\n" +
            "    entries = self->entries;\n" +
            "    i = self->buckets->items[(cs2x_int32)((((cs2x_uint32)hashCode) * 2654435769u) >> self->shift)] - 1;\n" +
            "    while (i >= 0)\n" +
            "    {\n" +
            "        if ((entries->items[i].hashCode == hashCode) && (temp0 = entries->items[i].key, (temp0 == key)))\n" +
            "        {\n" +
            "            return i;\n" +
            "        }\n" +
            "        i = entries->items[i].next;\n" +
            "    }\n" +
            "    return -1;\n",
            source);
        // A struct is compared with the Equals(T) it declares.
        Assert.Contains("Point_Equals(", source);
        Assert.Contains("Point_GetHashCode(", source);
        Assert.DoesNotContain("IEnumera", source);
        Assert.DoesNotContain("EqualityComparer", source);
        Assert.DoesNotContain("cs2x_box", source);
    }

    [Fact]
    public void The_C_emitter_writes_a_table_that_is_exactly_its_entries_in_the_memory_layout()
    {
        string source = CSource(Dictionaries, CCollectionLayout.Memory);
        // An entry does not keep its hash code, and the dictionary has no count of its own.
        Assert.Contains(
            "struct System_Collections_Generic_Dictionary_System_Int32_System_String_Entry\n" +
            "{\n" +
            "    cs2x_int32 next;\n" +
            "    cs2x_int32 key;\n" +
            "    cs2x_string* value;\n" +
            "};\n",
            source);
        Assert.Contains(
            "struct System_Collections_Generic_Dictionary_System_Int32_System_String\n" +
            "{\n" +
            "    cs2x_object base;\n" +
            "    System_Int32_Array* buckets;\n" +
            "    System_Collections_Generic_Dictionary_System_Int32_System_String_Entry_Array* entries;\n" +
            "    cs2x_int32 shift;\n" +
            "    System_Collections_Generic_Dictionary_System_Int32_System_String_KeyCollection* keys;\n" +
            "    System_Collections_Generic_Dictionary_System_Int32_System_String_ValueCollection* values;\n" +
            "};\n",
            source);
        Assert.DoesNotContain("System_Collections_Generic_Dictionary_System_Int32_System_String_get_Count", source);
        Assert.DoesNotContain("cs2x_box", source);
    }

    [Fact]
    public void The_JavaScript_emitter_writes_a_table_over_an_array_for_each_field()
    {
        string script = JSTestEnvironment.Script(JSTestEnvironment.Transpile(Dictionaries, BuildOptions.Default));
        Assert.Equal(
            "function System_Collections_Generic_Dictionary_System_Int32_System_String_FindEntry($this, key) {\n" +
            "    var temp0;\n" +
            "    var hashCode = System_Int32_GetHashCode(key);\n" +
            "    var hashCodes = $this.hashCodes;\n" +
            "    var next = $this.next;\n" +
            "    var keys = $this.keys;\n" +
            "    var i = (($this.buckets[((Math.imul(hashCode >>> 0, 2654435769) >>> 0) >>> $this.shift) | 0] | 0) - 1) | 0;\n" +
            "    while (i >= 0) {\n" +
            "        if ((hashCodes[i] === hashCode) && (temp0 = keys[i], temp0 === key)) {\n" +
            "            return i;\n" +
            "        }\n" +
            "        i = next[i];\n" +
            "    }\n" +
            "    return -1;\n" +
            "}\n",
            JSTestEnvironment.Function(script, "System_Collections_Generic_Dictionary_System_Int32_System_String_FindEntry"));
        // The Map of JavaScript is not used.
        Assert.DoesNotContain("new Map(", script);
        Assert.DoesNotContain("new Set(", script);
        Assert.DoesNotContain("IEnumera", script);
        Assert.DoesNotContain("EqualityComparer", script);
        Assert.DoesNotContain("$box", script);
    }

    [Fact]
    public void The_Java_emitter_writes_a_table_over_an_array_for_each_field()
    {
        JavaCompileResult compiled = JavaTestEnvironment.Transpile(Dictionaries, BuildOptions.Default);
        string dictionary = JavaTestEnvironment.Source(compiled, "system/collections/generic/Dictionary_Int32_String.java");
        // The arrays are those of the key and value types: nothing is boxed, and HashMap is not used.
        Assert.Contains("    public int[] _keys;\n", dictionary);
        Assert.Contains("    public java.lang.String[] _values;\n", dictionary);
        Assert.Contains(
            "        int i = this._buckets[(int) ((((int) hashCode) * (-1640531527)) >>> this._shift)] - 1;\n" +
            "        while (i >= 0) {\n",
            dictionary);
        Assert.DoesNotContain("HashMap", dictionary);
        Assert.DoesNotContain("Integer", dictionary);
        Assert.DoesNotContain("implements system", dictionary);
        Assert.DoesNotContain(compiled.Emit!.SourceFiles, file => Path.GetFileName(file).Contains("IEnumera"));
        Assert.DoesNotContain(compiled.Emit!.SourceFiles, file => Path.GetFileName(file).Contains("EqualityComparer"));
    }

    [Theory]
    [InlineData("python-3.4")]
    [InlineData("python-2.7")]
    public void The_Python_emitter_writes_a_table_over_a_dict(string platform)
    {
        string text = PythonTestEnvironment.Program(PythonTestEnvironment.Transpile(Dictionaries, BuildOptions.Default, platform));
        // A string is the key of the dict itself: one lookup, and no hash code of CS2X.
        Assert.Contains(
            "def System_Collections_Generic_Dictionary_System_String_System_Int32_TryGetValue(self, key, value):\n" +
            "    i = self.f_map.get(key, -1)\n" +
            "    if i >= 0:\n" +
            "        value[0] = self.values[i]\n" +
            "        return True\n" +
            "    value[0] = 0\n" +
            "    return False\n",
            text);
        // The branch for other keys is not part of that dictionary type.
        Assert.DoesNotContain("def System_Collections_Generic_Dictionary_System_String_System_Int32_FindEntry(", text);
        // A struct is hashed and compared by the methods it declares, and the dict finds the chain of its hash code.
        Assert.Contains(
            "def System_Collections_Generic_Dictionary_Point_System_String_FindEntry(self, key):\n" +
            "    temp0 = Point_new()\n" +
            "    i = self.f_map.get(Point_GetHashCode(key), -1)\n" +
            "    while i >= 0:\n" +
            "        Point_copy(temp0, self.keys[i])\n" +
            "        if Point_Equals(temp0, key):\n" +
            "            return i\n" +
            "        i = self.f_next[i]\n" +
            "    return -1\n",
            text);
        Assert.DoesNotContain("TypeTraits", text);
        Assert.DoesNotContain("IEnumera", text);
        Assert.DoesNotContain("EqualityComparer", text);
    }

    [Fact]
    public void The_BrightScript_emitter_writes_a_table_over_an_associative_array()
    {
        BrightScriptCompileResult compiled = BrightScriptTestEnvironment.Transpile(Dictionaries, BuildOptions.Default);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        string text = BrightScriptTestEnvironment.Program(compiled);
        // A string is the key of the associative array itself.
        Assert.Contains(
            "function System_Collections_Generic_Dictionary_System_String_System_Int32_FindEntry(self, key) as integer\n" +
            "    i = self.map.Lookup(key)\n" +
            "    if i = invalid then\n" +
            "        return -1\n" +
            "    end if\n" +
            "    return i\n" +
            "end function\n",
            text);
        // A number is the key as its text.
        Assert.Contains(
            "function System_Collections_Generic_Dictionary_System_Int32_System_String_FindEntry(self, key as integer) as integer\n" +
            "    i = self.map.Lookup(key.ToStr())\n" +
            "    if i = invalid then\n" +
            "        return -1\n" +
            "    end if\n" +
            "    return i\n" +
            "end function\n",
            text);
        // A struct is hashed and compared by the methods it declares: the text of the hash code finds its chain.
        Assert.Contains(
            "function System_Collections_Generic_Dictionary_Point_System_String_FindEntry(self, key) as integer\n" +
            "    temp0 = Point_new()\n" +
            "    hashCode = Point_GetHashCode(key)\n" +
            "    i = self.map.Lookup(hashCode.ToStr())\n" +
            "    if i = invalid then\n" +
            "        return -1\n" +
            "    end if\n" +
            "    while i >= 0\n" +
            "        Point_copy(temp0, self.f_keys[i])\n" +
            "        if Point_Equals(temp0, key) then\n" +
            "            return i\n" +
            "        end if\n" +
            "        i = self.f_next[i]\n" +
            "    end while\n" +
            "    return -1\n" +
            "end function\n",
            text);
        Assert.DoesNotContain("TypeTraits", text);
        Assert.DoesNotContain("IEnumera", text);
        Assert.DoesNotContain("EqualityComparer", text);
    }

    // ---- The two layouts of C ---------------------------------------------------------------------

    [Theory]
    [InlineData("clang", Dictionaries)]
    [GccData(Dictionaries)]
    [InlineData("msvc", Dictionaries)]
    [InlineData("clang", HashSets)]
    [GccData(HashSets)]
    [InlineData("msvc", HashSets)]
    public void On_C_they_do_what_they_do_in_dotnet_in_the_memory_layout(string compiler, string program)
    {
        // The application tests run both programs in the layout of the platform, which is speed.
        ProcessResult run = RunOnC(program, compiler, "memory", BuildOptions.Default);
        Assert.Equal(TestEnvironment.ExpectedOutput(program, BuildOptions.Default), TestEnvironment.NormalizeNewlines(run.StandardOutput));
    }

    [Theory]
    [InlineData(Dictionaries)]
    [InlineData(HashSets)]
    public void On_C_they_do_what_they_do_in_dotnet_in_the_memory_layout_with_every_check_on(string program)
    {
        ProcessResult run = RunOnC(program, "msvc", "memory", BuildOptions.Everything);
        Assert.Equal(TestEnvironment.ExpectedOutput(program, BuildOptions.Everything), TestEnvironment.NormalizeNewlines(run.StandardOutput));
    }

    [Theory]
    [InlineData("clang", Dictionaries)]
    [GccData(Dictionaries)]
    [InlineData("msvc", Dictionaries)]
    [InlineData("clang", HashSets)]
    [GccData(HashSets)]
    [InlineData("msvc", HashSets)]
    public void The_memory_layout_builds_as_strict_C89(string compiler, string program)
    {
        CToolchain? toolchain = CToolchainLocator.Find(compiler);
        Assert.SkipWhen(toolchain == null, $"C compiler '{compiler}' was not found on this machine.");

        CCompileResult compiled = TestEnvironment.Transpile(program, COutputMode.SingleFile, BuildOptions.Default, "c89", collections: CCollectionLayout.Memory);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        CBuildResult built = CBuilder.Build(compiled.Emit!, toolchain!, new CBuildOptions { Standard = CStandard.C89 });
        Assert.True(built.Success, $"Building with {compiler} as C89 failed:\n{built.Log}");

        ProcessResult run = ProcessRunner.Run(built.ExecutablePath!, Array.Empty<string>(), timeout: TimeSpan.FromMinutes(5));
        Assert.False(run.TimedOut, "The program did not finish in time.\n" + run.Output);
        Assert.Equal(TestEnvironment.ExpectedOutput(program, BuildOptions.Default), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.True(run.ExitCode == 0, $"Exit code {run.ExitCode}.\nStandard error:\n{run.StandardError}");
    }

    // ---- What .NET cannot stand for ---------------------------------------------------------------

    private static string Replaced(string text, string line, string with)
    {
        Assert.Contains(line + "\n", text);
        return text.Replace(line + "\n", with + "\n");
    }

    /// <summary>
    /// What Runtime/Tables prints in the memory layout of C. A removal moves the last entry into
    /// the place of the removed one, so what is left is in another order, and there are no free
    /// entries: the array is exactly as long as the dictionary.
    /// </summary>
    private static string InTheMemoryLayout(string expected)
    {
        expected = Replaced(expected, "left: 1 3 5 7 ", "left: 1 5 3 7 ");
        expected = Replaced(expected, "with one more: n1 n3 n5 n7 n10 of 5", "with one more: n1 n5 n3 n7 n10 of 5");
        expected = Replaced(expected, "set cleared while walked: three of 0", "set cleared while walked: four of 0");
        return Replaced(expected, "free entries among them: 2", "free entries among them: 0");
    }

    [Theory]
    [InlineData("clang", "speed", true)]
    [GccData("speed", true)]
    [InlineData("msvc", "speed", false)]
    [InlineData("msvc", "speed", true)]
    [InlineData("clang", "memory", true)]
    [GccData("memory", true)]
    [InlineData("msvc", "memory", false)]
    [InlineData("msvc", "memory", true)]
    public void On_C_nothing_is_checked_and_the_backing_array_is_the_table_itself(string compiler, string layout, bool argumentChecks)
    {
        BuildOptions options = argumentChecks ? ArgumentChecks : BuildOptions.Default;
        ProcessResult run = RunOnC(Tables, compiler, layout, options);
        string expected = TestEnvironment.ExpectedOutput(Tables, options);
        Assert.Equal(layout == "memory" ? InTheMemoryLayout(expected) : expected, TestEnvironment.NormalizeNewlines(run.StandardOutput));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void On_JavaScript_nothing_is_checked_and_the_backing_arrays_are_the_table_itself(bool argumentChecks)
    {
        JSTestEnvironment.SkipWithoutNode();
        BuildOptions options = argumentChecks ? ArgumentChecks : BuildOptions.Default;
        JSCompileResult compiled = JSTestEnvironment.Transpile(Tables, options);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        ProcessResult run = JSTestEnvironment.Run(compiled);
        Assert.Equal(TestEnvironment.ExpectedOutput(Tables, options), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.True(run.ExitCode == 0, $"Exit code {run.ExitCode}.\nStandard error:\n{run.StandardError}");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void On_Java_nothing_is_checked_and_the_backing_arrays_are_the_table_itself(bool argumentChecks)
    {
        JavaTestEnvironment.SkipWithoutJdk();
        BuildOptions options = argumentChecks ? ArgumentChecks : BuildOptions.Default;
        JavaCompileResult compiled = JavaTestEnvironment.Transpile(Tables, options);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        ProcessResult run = JavaTestEnvironment.Run(JavaTestEnvironment.Build(compiled));
        Assert.Equal(TestEnvironment.ExpectedOutput(Tables, options), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.True(run.ExitCode == 0, $"Exit code {run.ExitCode}.\nStandard error:\n{run.StandardError}");
    }

    [Theory]
    [InlineData("python-3.4", false)]
    [InlineData("python-3.4", true)]
    [InlineData("python-2.7", false)]
    [InlineData("python-2.7", true)]
    public void On_Python_nothing_is_checked_and_the_backing_arrays_are_the_table_itself(string platform, bool argumentChecks)
    {
        PythonTestEnvironment.SkipWithoutPython(platform);
        PythonTestEnvironment.AssertRuns(Tables, argumentChecks ? ArgumentChecks : BuildOptions.Default, platform);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void On_BrightScript_nothing_is_checked_and_the_backing_arrays_are_the_table_itself(bool argumentChecks)
    {
        BuildOptions options = argumentChecks ? ArgumentChecks : BuildOptions.Default;
        BrightScriptCompileResult compiled = BrightScriptTestEnvironment.Transpile(Tables, options);
        Assert.True(compiled.Success, "Transpiling failed:\n" + string.Join("\n", compiled.Diagnostics));
        BrightScriptTestEnvironment.SkipWithoutSimulator();
        ProcessResult run = BrightScriptTestEnvironment.Run(compiled);

        // A null string is not a key on this target: the program leaves that line out.
        string expected = TestEnvironment.ExpectedOutput(Tables, options);
        int line = expected.IndexOf("a null text: ", StringComparison.Ordinal);
        Assert.True(line > 0 && expected.IndexOf('\n', line) == expected.Length - 1, "The line of the null text is the last one.");
        Assert.Equal(expected.Substring(0, line), TestEnvironment.NormalizeNewlines(run.StandardOutput));
        Assert.True(run.ExitCode == 0, $"Exit code {run.ExitCode}.\nStandard error:\n{run.StandardError}");
    }

    [Fact]
    public void What_is_documented_as_different_is_different_from_dotnet()
    {
        string plain = TestEnvironment.ExpectedOutput(Tables, BuildOptions.Default);
        string withChecks = TestEnvironment.ExpectedOutput(Tables, ArgumentChecks);
        // Nothing is checked by default: a key that is not there reads as the default of the
        // value type, and Add of a key that is there replaces its value.
        Assert.StartsWith(
            "a key it does not have: 0\n" +
            "a key it has: 32 of 2\n" +
            "a text it does not have: null\n" +
            "a struct it does not have: 0,0\n" +
            "asked for: False 0 0 -1 False 32\n",
            plain);
        // With --argument-checks both throw what .NET throws, and the dictionary is left as it was.
        Assert.StartsWith(
            "a key it does not have: KeyNotFoundException: The given key was not present in the dictionary.\n" +
            "a key it has: ArgumentException: An item with the same key has already been added. 31 of 2\n" +
            "a text it does not have: KeyNotFoundException: The given key was not present in the dictionary.\n" +
            "a struct it does not have: KeyNotFoundException: The given key was not present in the dictionary.\n" +
            "asked for: False 0 0 -1 False 31\n",
            withChecks);
        // The rest is the same with the checks and without them.
        string Rest(string text) => text.Substring(text.IndexOf("set: ", StringComparison.Ordinal));
        Assert.Equal(Rest(plain), Rest(withChecks));
    }

    // ---- The collector --------------------------------------------------------------------------

    [Theory]
    [InlineData("msvc", "speed", Dictionaries)]
    [InlineData("msvc", "memory", Dictionaries)]
    [InlineData("clang", "speed", HashSets)]
    [GccData("speed", HashSets)]
    [InlineData("msvc", "memory", HashSets)]
    public void Dictionaries_and_sets_survive_a_collection_at_every_allocation(string compiler, string layout, string program)
    {
        // The arrays of a table are resized through the collector, and an entry holds its key and
        // value inside an array of structs: PortableGC in its stress mode frees whatever it is not shown.
        ProcessResult run = RunOnC(program, compiler, layout, BuildOptions.Default, TestEnvironment.StressVariant);
        Assert.Equal(TestEnvironment.ExpectedOutput(program, BuildOptions.Default), TestEnvironment.NormalizeNewlines(run.StandardOutput));
    }
}

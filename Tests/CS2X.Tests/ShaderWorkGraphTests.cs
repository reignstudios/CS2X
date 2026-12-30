using CS2X.Core;
using CS2X.Core.Targets;
using CS2X.Emitter.GLSL;
using CS2X.Emitter.HLSL;
using CS2X.Emitter.Metal;
using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Work graphs: a shader whose functions are the nodes of a graph. A node is sent records and
/// sends records to other nodes, and a program starts the graph with records of its own. HLSL
/// has them from 6.8 on and Direct3D 12 alone runs them, on a device that has the feature, so
/// a build has them only with the extension "d3d-work-graphs". The types and attributes are
/// in the HLSL core library alone: the C# compiler refuses such a shader for GLSL and for
/// Metal, and a build of HLSL for Vulkan is an error of CS2X.
///
/// A shader of nodes is one library (profile lib_6_8), the one program of the file, which
/// every stage names; each node is a stage of the kind Node with its name.
///
/// Tests/Shaders/WorkGraphs has three shaders: Graph (a node of each launch), Deeper (Graph
/// with one node overridden) and Tree (a node that sends to itself, a record that says its
/// grid, records of a group and records without values). Tests/Shaders/Diagnostics/WorkGraphs
/// is what the analyzer refuses. Tests/Shaders/WorkGraphRun is the graph a device runs
/// (<see cref="ShaderDeviceTests"/>, <see cref="WorkGraphRun"/>).
/// </summary>
public class ShaderWorkGraphTests
{
    private const string Project = "WorkGraphs";
    private const string Hlsl = HlslTestEnvironment.WorkGraphStandardName;

    private static readonly string[] OfGraph = { "Entry", "Leaf", "Gather" };

    /// <summary>The nodes of each shader, in the order of the file: the order they are declared in.</summary>
    private static readonly (string Shader, string[] Nodes)[] All =
    {
        ("Graph", OfGraph),
        ("Deeper", OfGraph),
        ("Tree", new[] { "Grow", "Ripen", "Tally", "Sum" })
    };

    private static string Expected(string name)
    {
        return TestEnvironment.NormalizeNewlines(File.ReadAllText(Path.Combine(HlslTestEnvironment.ProjectDirectory(Project), name)));
    }

    public static IEnumerable<TheoryDataRow<string>> Shaders() => All.Select(each => new TheoryDataRow<string>(each.Shader));

    private static string[] NodesOf(string shader) => All.Single(each => each.Shader == shader).Nodes;

    // ---------------------------------------------------------------------------------------------
    // What is written, and what the metadata says
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// One source with every function: each node marked as one ("[shader("node")]") with what
    /// it says of itself, and every other function static, so that the library shows the
    /// nodes alone.
    /// </summary>
    [Theory]
    [MemberData(nameof(Shaders))]
    public void The_HLSL_of_a_work_graph_is_the_expected_one(string shader)
    {
        Assert.Equal(Expected($"{shader}.hlsl-6.8.hlsl"), HlslTestEnvironment.Source(Project, shader, Hlsl));
    }

    [Theory]
    [MemberData(nameof(Shaders))]
    public void The_metadata_says_the_nodes(string shader)
    {
        Assert.Equal(Expected($"{shader}.hlsl-6.8.metadata.txt"), ShaderText.Describe(HlslTestEnvironment.Metadata(Project, shader, Hlsl)));
    }

    /// <summary>
    /// A stage of the file is one node: its name in the C# of the shader, the name it has in
    /// the library, which is its name in the graph and what a program asks Direct3D for, and
    /// the one program of the file. A node with groups of threads says their size.
    /// </summary>
    [Theory]
    [MemberData(nameof(Shaders))]
    public void A_stage_of_the_file_is_one_node(string shader)
    {
        ShaderMetadata metadata = HlslTestEnvironment.Metadata(Project, shader, Hlsl);
        Assert.Equal((ShaderApi.Direct3D, 12), (metadata.Api, (int)metadata.ApiMajor));
        Assert.Equal(NodesOf(shader), metadata.Stages.Select(stage => stage.Name));
        Assert.Equal(NodesOf(shader), metadata.Stages.Select(stage => stage.EntryPoint));
        Assert.All(metadata.Stages, stage => Assert.Equal((ShaderStage.Node, "lib_6_8", "6.8"), (stage.Stage, stage.Profile, stage.LanguageVersion)));
        Assert.All(HlslTestEnvironment.Shader(Project, shader, Hlsl).Metadata.Stages, stage => Assert.Equal(0, stage.Program));
        Assert.Empty(metadata.HitGroups);

        (int, int, int)[] groups = metadata.Stages.Select(stage => (stage.GroupSizeX, stage.GroupSizeY, stage.GroupSizeZ)).ToArray();
        Assert.Equal(shader == "Tree" ? new[] { (1, 1, 1), (0, 0, 0), (0, 0, 0), (2, 1, 1) } : new[] { (2, 1, 1), (0, 0, 0), (1, 1, 1) }, groups);
    }

    /// <summary>What a program gives a shader of nodes is listed once, for the nodes: all of them read their resources by one set of registers.</summary>
    [Fact]
    public void What_a_shader_of_nodes_is_given_is_listed_for_the_nodes()
    {
        ShaderMetadata tree = HlslTestEnvironment.Metadata(Project, "Tree", Hlsl);
        Assert.Equal(0, tree.ConstantsSlot);
        Assert.Equal(new[] { ("Tint", ShaderStages.Node) }, tree.Constants.Select(constant => (constant.Name, constant.Stages)));
        Assert.Equal(new[] { ("Bark", 0, ShaderAccess.Read), ("Counted", 1, ShaderAccess.Write) }, tree.Textures.Select(texture => (texture.Name, texture.Slot, texture.Access)));
        Assert.All(tree.Textures, texture => Assert.Equal(ShaderStages.Node, texture.Stages));
        ShaderBufferInfo picked = Assert.Single(tree.Buffers);
        Assert.Equal(("Picked", 0, 16, ShaderStages.Node), (picked.Name, picked.Slot, picked.Stride, picked.Stages));
        Assert.Equal(ShaderStages.Node, Assert.Single(tree.Samplers).Stages);
    }

    /// <summary>
    /// What a node says of itself in HLSL: its launch, its grid, the threads of a group,
    /// whether a program may start the graph at it, and how many times it may send to itself.
    /// A parameter that sends records names the node by the name its function has, whatever
    /// the parameter is called, and a record says its grid with a semantic.
    /// </summary>
    [Fact]
    public void Each_node_says_its_launch_and_where_it_sends()
    {
        string graph = HlslTestEnvironment.Source(Project, "Graph", Hlsl);
        Assert.Contains("[shader(\"node\")]\n[NodeLaunch(\"broadcasting\")]\n[NodeDispatchGrid(4, 2, 1)]\n[numthreads(2, 1, 1)]\n[NodeIsProgramEntry]\nvoid Entry(DispatchNodeInputRecord<Asked> input, " +
            "[MaxRecords(2)] [NodeID(\"Leaf\")] NodeOutput<Item> Leaf_2, [MaxRecords(2)] [NodeID(\"Gather\")] NodeOutput<Item> gathered, uint3 thread : SV_DispatchThreadID)\n", graph);
        Assert.Contains("[shader(\"node\")]\n[NodeLaunch(\"thread\")]\nvoid Leaf(ThreadNodeInputRecord<Item> input)\n", graph);
        Assert.Contains("[shader(\"node\")]\n[NodeLaunch(\"coalescing\")]\n[numthreads(1, 1, 1)]\nvoid Gather([MaxRecords(4)] GroupNodeInputRecords<Item> items)\n", graph);
        // A function that is no node is static, so the library does not show it.
        Assert.Contains("static float Twice(float value)\n", graph);
        Assert.Contains("        ThreadNodeOutputRecords<Item> records = Leaf_2.GetThreadNodeOutputRecords(1u);\n        records[0] = item;\n        records.OutputComplete();\n", graph);
        Assert.Contains("    uint count = items.Count();\n", graph);
        Assert.Contains("        Item item = items[i];\n", graph);

        string tree = HlslTestEnvironment.Source(Project, "Tree", Hlsl);
        Assert.Contains("    uint2 Grid : SV_DispatchGrid;\n", tree);
        Assert.Contains("[NodeLaunch(\"broadcasting\")]\n[NodeMaxDispatchGrid(8, 8, 1)]\n[numthreads(1, 1, 1)]\n[NodeMaxRecursionDepth(4)]\nvoid Grow(DispatchNodeInputRecord<Branch> input, " +
            "[MaxRecords(1)] [NodeID(\"Grow\")] NodeOutput<Branch> Grow_2, [MaxRecords(1)] [NodeID(\"Ripen\")] NodeOutput<Fruit> fruit, " +
            "[MaxRecords(1)] [NodeID(\"Tally\")] EmptyNodeOutput Tally_2, [MaxRecords(1)] [NodeID(\"Sum\")] EmptyNodeOutput summed, uint3 thread : SV_DispatchThreadID, uint index : SV_GroupIndex)\n", tree);
        Assert.DoesNotContain("NodeIsProgramEntry", tree);
        Assert.Contains("    uint left = GetRemainingRecursionLevels();\n", tree);
        Assert.Contains("        GroupNodeOutputRecords<Branch> next = Grow_2.GetGroupNodeOutputRecords(1u);\n", tree);
        Assert.Contains("        Tally_2.ThreadIncrementOutputCount(1u);\n", tree);
        Assert.Contains("            summed.GroupIncrementOutputCount(1u);\n", tree);
        Assert.Contains("void Tally()\n", tree);
        Assert.Contains("void Sum([MaxRecords(8)] EmptyNodeInput given, uint3 thread : SV_GroupThreadID, uint index : SV_GroupIndex)\n", tree);
        Assert.Contains("    Counted[uint2(1u + thread.x, index)] = (float)(given.Count());\n", tree);
    }

    /// <summary>A shader that overrides a node of the shader it derives from has the override as the node, under the attributes of what it overrides.</summary>
    [Fact]
    public void An_override_is_the_node()
    {
        string graph = HlslTestEnvironment.Source(Project, "Graph", Hlsl);
        string deeper = HlslTestEnvironment.Source(Project, "Deeper", Hlsl);
        Assert.Contains("    made.Value = Twice(item.Value) + Offset;\n    made.Node = 1u;\n", graph);
        Assert.DoesNotContain("made.Node = 1u;", deeper);
        Assert.Contains("[shader(\"node\")]\n[NodeLaunch(\"thread\")]\nvoid Leaf(ThreadNodeInputRecord<Item> input)\n{\n    Item item = input.Get();\n    Made made = (Made)0;\n    made.Value = Twice(item.Value) * Depth;\n    made.Node = 3u;\n", deeper);
        Assert.Equal(new[] { "Offset", "Depth" }, HlslTestEnvironment.Metadata(Project, "Deeper", Hlsl).Constants.Select(constant => constant.Name));
    }

    // ---------------------------------------------------------------------------------------------
    // The compiler
    // ---------------------------------------------------------------------------------------------

    public static IEnumerable<TheoryDataRow<string, string>> Direct3D()
    {
        foreach ((string shader, _) in All)
        {
            foreach (string standard in new[] { "hlsl-6.8", "hlsl-6.9" }) yield return new TheoryDataRow<string, string>(shader, standard);
        }
    }

    /// <summary>dxc compiles the nodes of a shader for Direct3D 12 as one library, the one program of the file (a DXIL container), which every stage names.</summary>
    [Theory]
    [MemberData(nameof(Direct3D))]
    public void The_compiler_of_Direct3D_12_makes_one_library_of_the_nodes(string shader, string standard)
    {
        ShaderBinary binary = HlslTestEnvironment.Binary(Project, shader, standard);
        Assert.Equal((ShaderApi.Direct3D, 12), (binary.Metadata.Api, (int)binary.Metadata.ApiMajor));
        Assert.Equal(NodesOf(shader), binary.Metadata.Stages.Select(stage => stage.Name));
        ShaderProgram library = Assert.Single(binary.Programs);
        Assert.Equal("DXBC", System.Text.Encoding.ASCII.GetString(library.Code, 0, 4));
        Assert.All(binary.Metadata.Stages, stage => Assert.Equal((ShaderStage.Node, 0, "lib_" + standard.Substring(5).Replace('.', '_')), (stage.Stage, stage.Program, stage.Profile)));
        // The library names each node, which is how Direct3D 12 finds it.
        string text = System.Text.Encoding.Latin1.GetString(library.Code);
        Assert.All(binary.Metadata.Stages, stage => Assert.Contains(stage.EntryPoint, text));
    }

    // ---------------------------------------------------------------------------------------------
    // The command line
    // ---------------------------------------------------------------------------------------------

    [Theory]
    [InlineData("--arch hlsl-6.8 --target-extension d3d-work-graphs")]
    [InlineData("--arch hlsl-6.8 --target d3d-12 --target-extension D3D-Work-Graphs")]
    [InlineData("--arch hlsl-6.9 --target d3d-12 --target-extension d3d-work-graphs")]
    public void The_command_line_writes_the_source_of_a_work_graph(string more)
    {
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "work-graph-command-line" + more.Replace(' ', '-').Replace('.', '-'));
        if (Directory.Exists(output)) Directory.Delete(output, true);
        var arguments = new List<string> { HlslTestEnvironment.ProjectDirectory(Project), "-o", output, "--output-type", "source", "-q", "--compiler", "dxc" };
        arguments.AddRange(more.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        TestEnvironment.CommandLineResult result = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.True(result.ExitCode == 0, result.Output + result.Error);
        Assert.Equal(new[] { "Deeper.hlsl", "Graph.hlsl", "Tree.hlsl" }, Directory.GetFiles(output).Select(Path.GetFileName).OrderBy(name => name, StringComparer.Ordinal));
    }

    private const string EntryOfGraph = "Shader 'Demo.Graph': it has a node of a work graph ('Entry')";

    private const string ExtensionAllows = "It allows the nodes of a work graph ([Node]), which a Direct3D 12 device runs only where it has work graphs (WorkGraphsTier): " +
        "HLSL has no work graphs before 6.8, and Vulkan has none.";

    /// <summary>
    /// A build without work graphs says why: without the extension, for Vulkan, for a version
    /// of HLSL before 6.8, and in GLSL and the Metal Shading Language, whose core libraries
    /// have none of the types, so the C# compiler says it.
    /// </summary>
    [Theory]
    [InlineData("dxc", "--arch hlsl-6.8",
        EntryOfGraph + ". Direct3D 12 runs a work graph only on a device that has work graphs (WorkGraphsTier of D3D12_FEATURE_D3D12_OPTIONS21 is D3D12_WORK_GRAPHS_TIER_1_0 or more), which not all graphics hardware has. " +
        "To build it, add '--target-extension d3d-work-graphs', which builds it for the devices that have the feature: the program has to ask the device for it.")]
    [InlineData("dxc", "--arch hlsl-6.8 --target vulkan-1.3",
        EntryOfGraph + ", and the build is for Vulkan. Work graphs are of Direct3D 12 alone (--target d3d-12): Vulkan has none, and what dxc writes of a node for Vulkan is an experiment for the extension of one maker of graphics hardware.")]
    [InlineData("dxc", "--arch hlsl-6.8 --target vulkan-1.3 --target-extension d3d-work-graphs",
        "extension 'd3d-work-graphs' (--target-extension) is for Direct3D alone, and the build is for vulkan-1.3 (Vulkan 1.3). " + ExtensionAllows)]
    [InlineData("dxc", "--arch hlsl-6.7 --target-extension d3d-work-graphs",
        "extension 'd3d-work-graphs' (--target-extension) is for hlsl-6.8 and later alone, and the build is for hlsl-6.7. " + ExtensionAllows)]
    [InlineData("dxc", "--target-extension d3d-work-graphs",
        "extension 'd3d-work-graphs' (--target-extension) is for hlsl-6.8 and later alone, and the build is for hlsl-6.0. " + ExtensionAllows)]
    [InlineData("dxc", "--arch hlsl-6.7", "error CS2X1054: A node of a work graph ([Node]) needs HLSL 6.8, and the shaders are built for HLSL 6.7")]
    [InlineData("fxc", "--arch hlsl-5.0", "error CS2X1054: 'ThreadNodeInputRecord' needs HLSL 6.8, and the shaders are built for HLSL 5.0")]
    [InlineData("glslc", "--arch glsl-4.60 --target vulkan-1.3", "error CS0246: The type or namespace name 'Node' could not be found")]
    [InlineData("driver", "--arch glsl-4.60", "error CS0246: The type or namespace name 'ThreadNodeInputRecord<>' could not be found")]
    [InlineData("metal", "--arch msl-3.0", "error CS0246: The type or namespace name 'NodeAttribute' could not be found")]
    [InlineData("metal", "--arch msl-4.1 --target-extension d3d-work-graphs", "option '--target-extension d3d-work-graphs' is not for the target 'metal', which has no extensions")]
    public void The_command_line_refuses_a_work_graph_where_the_build_has_none(string compiler, string more, string message)
    {
        string output = Path.Combine(HlslTestEnvironment.ArtifactsDirectory, "work-graph-refused-" + compiler + more.Replace(' ', '-').Replace('.', '-'));
        if (Directory.Exists(output)) Directory.Delete(output, true);
        var arguments = new List<string> { HlslTestEnvironment.ProjectDirectory(Project), "-o", output, "--output-type", "source", "-q", "--compiler", compiler };
        arguments.AddRange(more.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        TestEnvironment.CommandLineResult result = TestEnvironment.CommandLine(arguments.ToArray());
        Assert.NotEqual(0, result.ExitCode);
        Assert.Contains(message, result.Output + result.Error);
        Assert.False(Directory.Exists(output) && Directory.GetFiles(output).Length > 0, "something was written");
    }

    // ---------------------------------------------------------------------------------------------
    // The versions, and the extension
    // ---------------------------------------------------------------------------------------------

    /// <summary>HLSL 6.8 is the first with work graphs: an older version is an error that says so, where an attribute or a type of them is named.</summary>
    [Fact]
    public void A_version_without_work_graphs_is_refused_with_the_first_that_has_them()
    {
        string[] named = { "A node of a work graph ([Node])", "[NodeDispatchGrid]", "[NodeMaxDispatchGrid]", "'DispatchNodeInputRecord'", "'ThreadNodeInputRecord'", "'GroupNodeInputRecords'", "'EmptyNodeInput'",
            "'NodeOutput'", "'EmptyNodeOutput'", "'ThreadNodeOutputRecords'", "'GroupNodeOutputRecords'", "'Shader.GetRemainingRecursionLevels()'" };
        foreach (string standard in new[] { "hlsl-6.0", "hlsl-6.5", "hlsl-6.7" })
        {
            HlslCompileResult hlsl = HlslTestEnvironment.Transpile(Project, standard);
            Assert.False(hlsl.Success);
            CompilerDiagnostic[] errors = hlsl.Diagnostics.Where(diagnostic => diagnostic.IsError).ToArray();
            string needs = " needs HLSL 6.8, and the shaders are built for HLSL " + standard.Substring(5);
            Assert.All(errors, error => Assert.Equal("CS2X1054", error.Id));
            Assert.All(errors, error => Assert.Contains(needs, error.Message));
            foreach (string name in named)
            {
                Assert.True(errors.Any(error => error.Message.StartsWith(name + needs, StringComparison.Ordinal)), name + needs + "\n" + string.Join("\n", errors.Select(error => error.Message).Distinct()));
            }
        }
    }

    /// <summary>Every version with work graphs writes the shaders, and the versions differ in the profile of the library alone.</summary>
    [Fact]
    public void Every_version_with_work_graphs_writes_the_shaders()
    {
        Assert.Equal(new[] { "hlsl-6.8", "hlsl-6.9" }, HlslTestEnvironment.StandardsFrom(6, 8));
        foreach (string standard in HlslTestEnvironment.StandardsFrom(6, 8))
        {
            HlslCompileResult written = HlslTestEnvironment.Transpile(Project, standard);
            Assert.True(written.Success, standard + "\n" + string.Join("\n", written.Diagnostics));
            Assert.Equal(All.Select(each => each.Shader), written.Emit!.Shaders.Select(shader => shader.Name));
            Assert.Equal(HlslTestEnvironment.Source(Project, "Tree", Hlsl).Replace("HLSL 6.8", "HLSL " + standard.Substring(5)).Replace("_6_8)", "_" + standard.Substring(5).Replace('.', '_') + ")"), HlslTestEnvironment.Source(Project, "Tree", standard));
        }
    }

    /// <summary>The extension is a row of HLSL, for Direct3D and from 6.8 on. GLSL and Metal have no such row.</summary>
    [Fact]
    public void The_extension_of_work_graphs_is_a_row_of_HLSL_alone()
    {
        Assert.Equal("d3d-work-graphs", HlslExtensions.Direct3DWorkGraphs);
        TargetExtension row = Assert.Single(HlslCompiler.Target.Extensions, extension => extension.Name == HlslExtensions.Direct3DWorkGraphs);
        Assert.Equal(new[] { "d3d" }, row.Apis);
        Assert.Equal(new[] { "hlsl-6.8", "hlsl-6.9" }, row.Standards.OrderBy(each => each, StringComparer.Ordinal));
        Assert.DoesNotContain(GlslCompiler.Target.Extensions, extension => extension.Name.Contains("work-graph", StringComparison.Ordinal));
        Assert.Empty(MetalCompiler.Target.Extensions);
    }

    // ---------------------------------------------------------------------------------------------
    // What the emitter refuses
    // ---------------------------------------------------------------------------------------------

    private const string Common = "using CS2X;\n\nnamespace Refused\n{\n" +
        "    public struct Item { public uint Number; public float Value; }\n" +
        "    public struct Other { public float Value; }\n";

    private const string Members = "        public RWStructuredBuffer<Item> Results;\n\n" +
        "        [Node(NodeLaunch.Thread)] public void Leaf(ThreadNodeInputRecord<Item> input) { Results[0] = input.Get(); }\n\n";

    /// <summary>A shader project of one shader, "Shown", that a test writes: the members of the shader behind its buffer and its node Leaf.</summary>
    private static string Shown(string name, string members)
    {
        string project = "WorkGraphs-" + name;
        HlslTestEnvironment.WrittenProject(project, Common + "\n    [ShaderEmit]\n    public class Shown : Shader\n    {\n" + Members + members + "    }\n}\n");
        return project;
    }

    private static void Refused(string project, string message)
    {
        HlslCompileResult hlsl = HlslTestEnvironment.Transpile(project, Hlsl);
        Assert.False(hlsl.Success, project + " was written as HLSL");
        CompilerDiagnostic error = Assert.Single(hlsl.Diagnostics, diagnostic => diagnostic.IsError);
        Assert.True(HlslCompiler.EmitErrorId == error.Id, error.ToString());
        Assert.Equal("Shader 'Refused.Shown': " + message, error.Message);
    }

    /// <summary>
    /// The emitter holds the nodes of a shader together: a parameter that sends records names
    /// a node of the shader, by its own name or with [NodeId], and that node is sent the same
    /// struct, or nothing where the records have no values.
    /// </summary>
    [Fact]
    public void A_node_sends_records_to_a_node_of_the_shader_that_is_sent_them()
    {
        Refused(Shown("no-such-node", "        [Node(NodeLaunch.Thread)] public void First(ThreadNodeInputRecord<Item> input, [MaxRecords(1)] NodeOutput<Item> Missing) { }\n"),
            "parameter 'Missing' of the node 'First' sends records to 'Missing', and the shader has no node of that name. " +
            "A NodeOutput is named as the node it sends to (the method marked [Node]), or says its name with [NodeId(\"...\")].");

        Refused(Shown("no-such-id", "        [Node(NodeLaunch.Thread)] public void First(ThreadNodeInputRecord<Item> input, [MaxRecords(1), NodeId(\"Leaves\")] NodeOutput<Item> Leaf) { }\n"),
            "parameter 'Leaf' of the node 'First' sends records to 'Leaves', and the shader has no node of that name. " +
            "A NodeOutput is named as the node it sends to (the method marked [Node]), or says its name with [NodeId(\"...\")].");

        Refused(Shown("other-struct", "        [Node(NodeLaunch.Thread)] public void First(ThreadNodeInputRecord<Item> input, [MaxRecords(1)] NodeOutput<Other> Leaf) { }\n"),
            "parameter 'Leaf' of the node 'First' sends records of the struct 'Other' to the node 'Leaf', which is sent records of the struct 'Item'. The two are one struct.");

        Refused(Shown("empty-to-record", "        [Node(NodeLaunch.Thread)] public void First(ThreadNodeInputRecord<Item> input, [MaxRecords(1)] EmptyNodeOutput Leaf) { }\n"),
            "parameter 'Leaf' of the node 'First' sends records without values (EmptyNodeOutput) to the node 'Leaf', which is sent records of the struct 'Item'. Such records go to a node that is sent none or takes an EmptyNodeInput.");

        Refused(Shown("record-to-empty", "        [Node(NodeLaunch.Thread)] public void Quiet() { }\n\n" +
            "        [Node(NodeLaunch.Thread)] public void First(ThreadNodeInputRecord<Item> input, [MaxRecords(1)] NodeOutput<Item> Quiet) { }\n"),
            "parameter 'Quiet' of the node 'First' sends records of the struct 'Item' to the node 'Quiet', which is sent no records with values. The two are one struct.");
    }

    /// <summary>A node that sends records to itself says how many times in a row it may, and a node that says so sends to itself.</summary>
    [Fact]
    public void A_node_that_sends_to_itself_says_how_deep()
    {
        Refused(Shown("self-unbounded", "        [Node(NodeLaunch.Thread)] public void Again(ThreadNodeInputRecord<Item> input, [MaxRecords(1)] NodeOutput<Item> Again) { }\n"),
            "the node 'Again' sends records to itself (parameter 'Again' of the node 'Again') and does not say how many times in a row it may. Write [Node(..., MaxRecursionDepth = n)].");

        Refused(Shown("depth-without-self", "        [Node(NodeLaunch.Thread, MaxRecursionDepth = 2)] public void Once(ThreadNodeInputRecord<Item> input, [MaxRecords(1)] NodeOutput<Item> Leaf) { }\n"),
            "the node 'Once' says MaxRecursionDepth = 2 and sends no records to itself. MaxRecursionDepth is for a node with a NodeOutput of its own name.");
    }

    /// <summary>What is for a node is refused in a shader without nodes.</summary>
    [Fact]
    public void A_function_of_work_graphs_is_for_a_shader_of_nodes()
    {
        const string source = "using CS2X;\n\nnamespace Refused\n{\n    [ShaderEmit]\n    public class Shown : Shader\n    {\n        public RWStructuredBuffer<uint> Seen;\n\n" +
            "        [Compute(1, 1, 1)] public void Cs() { Seen[0] = GetRemainingRecursionLevels(); }\n    }\n}\n";
        HlslTestEnvironment.WrittenProject("WorkGraphs-no-node", source);
        Refused("WorkGraphs-no-node", "in 'Shown.Cs': GetRemainingRecursionLevels is called, and the shader has no node of a work graph. It says how many more times a node may send records to itself.");
    }
}

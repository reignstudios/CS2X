using System.Globalization;
using System.Text;
using CS2X.IntermediateSyntax;
using CS2X.Shaders;

namespace CS2X.Emitter.HLSL;

/// <summary>
/// Work graphs: a shader whose functions are the nodes of a graph, which hand each other
/// records. HLSL has them from 6.8 on, and Direct3D 12 alone runs them.
///
/// A shader of nodes has no function of another stage. It is written as one library (the
/// profile "lib_6_8"), as a shader of the stages of ray tracing is: every node is marked
/// [shader("node")] with what it says of itself, and every other function is static. The
/// name of a node in the graph is the name of its function in the library, so the entry point
/// of a stage of the metadata is what a program asks Direct3D for.
///
/// A node names the nodes it sends records to by its parameters: a NodeOutput is named as the
/// node (the method in C#), or says the node with [NodeId]. The emitter writes [NodeID] with
/// the name of the function of that node in every case, so nothing depends on how a
/// parameter is named in the HLSL.
/// </summary>
internal sealed partial class HlslShaderWriter
{
    /// <summary>A node a node sends records to: a parameter of its function.</summary>
    private sealed class NodeTarget
    {
        public NodeTarget(IRParameter parameter, string node, IRType? record, int maxRecords)
        {
            Parameter = parameter;
            Node = node;
            Record = record;
            MaxRecords = maxRecords;
        }

        public IRParameter Parameter { get; }

        /// <summary>The name of the node in C#: the name of its method.</summary>
        public string Node { get; }

        /// <summary>The struct of a record, or null for records without values (EmptyNodeOutput).</summary>
        public IRType? Record { get; }

        public int MaxRecords { get; }
    }

    /// <summary>One node of a work graph.</summary>
    private sealed class NodeFunction
    {
        public NodeFunction(IRMethod method, IRMethod marked)
        {
            Method = method;
            Marked = marked;
        }

        public IRMethod Method { get; }

        /// <summary>The method that carries the attributes, which is the function or what it overrides.</summary>
        public IRMethod Marked { get; }

        /// <summary>0 broadcasting, 1 coalescing, 2 thread: the numbers of CS2X.NodeLaunch.</summary>
        public int Launch { get; set; }

        /// <summary>The threads of one group in each direction, or null for a thread node.</summary>
        public int[]? GroupSize { get; set; }

        /// <summary>The grid of groups a record starts ([NodeDispatchGrid]), or null.</summary>
        public int[]? Grid { get; set; }

        /// <summary>The largest grid a record may start ([NodeMaxDispatchGrid]), or null.</summary>
        public int[]? MaxGrid { get; set; }

        public bool IsProgramEntry { get; set; }
        public int MaxRecursionDepth { get; set; }
        public Function? Function { get; set; }

        /// <summary>The parameter the node is sent its records in, or null.</summary>
        public IRParameter? Input { get; set; }

        /// <summary>The struct of a record the node is sent, or null where it is sent none or records without values.</summary>
        public IRType? Record { get; set; }

        /// <summary>The most records one run of a coalescing node is given, or 0 where the parameter does not say.</summary>
        public int MaxInputRecords { get; set; }

        public List<NodeTarget> Targets { get; } = new();

        /// <summary>The parameters that are numbers of the thread, with their semantics.</summary>
        public Dictionary<IRParameter, string> ThreadValues { get; } = new();
    }

    private static readonly string[] LaunchWords = { "broadcasting", "coalescing", "thread" };

    private readonly List<NodeFunction> _nodes = new();

    /// <summary>The most threads of a group of a node in each direction and together: those of a compute function of Direct3D.</summary>
    private static readonly int[] NodeGroupLimits = { 1024, 1024, 64 };

    private const int NodeGroupThreads = 1024;

    /// <summary>The most of a dispatch grid in one direction, and of the three together (2^24): what Direct3D 12 takes of a broadcasting node.</summary>
    private const int NodeGridLimit = 65535;

    private const int NodeGridGroups = 1 << 24;

    /// <summary>The most records one run of a coalescing node is given.</summary>
    private const int NodeInputRecords = 256;

    /// <summary>True for a shader of nodes, which is a library.</summary>
    private bool IsWorkGraph => _nodes.Count > 0;

    /// <summary>True for a shader that is written as a library: one of nodes, or one of the stages of ray tracing.</summary>
    private bool IsLibrary => IsRayTracing || IsWorkGraph;

    private NodeFunction? NodeOf(IRMethod? method) => method == null ? null : _nodes.FirstOrDefault(each => ReferenceEquals(each.Method, method));

    private static bool IsNodeInput(IRType type) => type.Kind == IRTypeKind.Struct && type.NativeName is "DispatchNodeInputRecord" or "ThreadNodeInputRecord" or "GroupNodeInputRecords" or "EmptyNodeInput";

    private static bool IsNodeOutput(IRType type) => type.Kind == IRTypeKind.Struct && type.NativeName is "NodeOutput" or "EmptyNodeOutput";

    private static bool IsNodeRecords(IRType type) => type.Kind == IRTypeKind.Struct && type.NativeName is "ThreadNodeOutputRecords" or "GroupNodeOutputRecords";

    /// <summary>True for a type of work graphs that is written with the struct of its records: "NodeOutput&lt;Item&gt;".</summary>
    private static bool IsNodeGeneric(IRType type) => (IsNodeInput(type) || IsNodeOutput(type) || IsNodeRecords(type)) && type.TypeArguments.Count == 1;

    /// <summary>A method that is marked as a node: found while the stages are.</summary>
    private void FindNode(IRMethod marked, IRMethod method)
    {
        if (!Has(marked.Attributes, "Node") || NodeOf(method) != null) return;
        _nodes.Add(new NodeFunction(method, marked));
    }

    /// <summary>
    /// The nodes of a work graph: the version has them (HLSL 6.8), the graphics API is
    /// Direct3D 12, the build names the extension, since a device runs a work graph only
    /// where it has the feature, and each node has the parameters of its launch.
    /// </summary>
    private void ReadWorkGraph()
    {
        NodeFunction first = _nodes[0];
        string has = $"it has a node of a work graph ('{first.Method.Name}')";
        if (!_version.IsAtLeast(6, 8))
        {
            throw Error($"{has}. HLSL {_version.Name} has no work graphs: HLSL 6.8 is the first that has.");
        }
        if (_api == ShaderApi.Vulkan)
        {
            throw Error($"{has}, and the build is for Vulkan. Work graphs are of Direct3D 12 alone (--target d3d-12): Vulkan has none, and what dxc writes of a node for Vulkan is an experiment for the extension of one maker of graphics hardware.");
        }
        if (_apiVersion.Major != 12)
        {
            throw Error($"{has}, and the build is for Direct3D {_apiVersion.Major}. Direct3D 12 is the one that runs work graphs (--target d3d-12).");
        }
        if (!_extensions.Contains(HlslExtensions.Direct3DWorkGraphs))
        {
            throw Error($"{has}. Direct3D 12 runs a work graph only on a device that has work graphs (WorkGraphsTier of D3D12_FEATURE_D3D12_OPTIONS21 is D3D12_WORK_GRAPHS_TIER_1_0 or more), which not all graphics hardware has. To build it, {HlslExtensions.Hint(HlslExtensions.Direct3DWorkGraphs)}");
        }

        foreach (NodeFunction node in _nodes) ReadNode(node);

        // What a node sends goes to a node of the shader, which is sent that struct.
        foreach (NodeFunction node in _nodes)
        {
            foreach (NodeTarget target in node.Targets)
            {
                NodeFunction? to = _nodes.FirstOrDefault(each => each.Method.Name == target.Node);
                string parameter = $"parameter '{target.Parameter.Name}' of the node '{node.Method.Name}'";
                if (to == null)
                {
                    throw Error($"{parameter} sends records to '{target.Node}', and the shader has no node of that name. A NodeOutput is named as the node it sends to (the method marked [Node]), or says its name with [NodeId(\"...\")].");
                }
                if (target.Record == null)
                {
                    if (to.Record != null)
                    {
                        throw Error($"{parameter} sends records without values (EmptyNodeOutput) to the node '{to.Method.Name}', which is sent records of the struct '{to.Record.Name}'. Such records go to a node that is sent none or takes an EmptyNodeInput.");
                    }
                }
                else if (!ReferenceEquals(to.Record, target.Record))
                {
                    string sent = to.Record == null ? "no records with values" : $"records of the struct '{to.Record.Name}'";
                    throw Error($"{parameter} sends records of the struct '{target.Record.Name}' to the node '{to.Method.Name}', which is sent {sent}. The two are one struct.");
                }
                if (ReferenceEquals(to, node) && node.MaxRecursionDepth <= 0)
                {
                    throw Error($"the node '{node.Method.Name}' sends records to itself ({parameter}) and does not say how many times in a row it may. Write [Node(..., MaxRecursionDepth = n)].");
                }
            }
            if (node.MaxRecursionDepth > 0 && !node.Targets.Any(target => target.Node == node.Method.Name))
            {
                throw Error($"the node '{node.Method.Name}' says MaxRecursionDepth = {node.MaxRecursionDepth} and sends no records to itself. MaxRecursionDepth is for a node with a NodeOutput of its own name.");
            }
        }
    }

    private void ReadNode(NodeFunction node)
    {
        IRMethod method = node.Method;
        string words = $"the node '{method.Name}'";
        if (method.ReturnType.Kind != IRTypeKind.Void) throw Error($"{words} returns a value. A node returns nothing: what it makes it sends to other nodes or writes to a buffer or a texture.");

        IRAttribute attribute = Attribute(node.Marked.Attributes, "Node")!;
        node.Launch = attribute.Int32(0);
        if (node.Launch < 0 || node.Launch >= LaunchWords.Length) throw Error($"{words} has a launch that is none of NodeLaunch.Broadcasting, Coalescing and Thread.");
        string launch = LaunchWords[node.Launch];
        bool threads = attribute.Arguments.Count == 4;
        if (node.Launch == 2)
        {
            if (threads) throw Error($"{words} is a thread node and says the threads of a group. A thread node runs one thread for each record: write [Node(NodeLaunch.Thread)].");
        }
        else
        {
            if (!threads) throw Error($"{words} is a {launch} node and does not say the threads of a group. Write them behind the launch: [Node(NodeLaunch.{(node.Launch == 0 ? "Broadcasting" : "Coalescing")}, x, y, z)].");
            node.GroupSize = new[] { attribute.Int32(1), attribute.Int32(2), attribute.Int32(3) };
            long together = 1;
            for (int i = 0; i < 3; i++)
            {
                if (node.GroupSize[i] < 1 || node.GroupSize[i] > NodeGroupLimits[i])
                {
                    throw Error($"{words} has {node.GroupSize[i]} threads in the {"xyz"[i]} direction of a group. They are 1 to {NodeGroupLimits[i]}.");
                }
                together *= node.GroupSize[i];
            }
            if (together > NodeGroupThreads) throw Error($"{words} has {together} threads in a group. A group has {NodeGroupThreads} at most.");
        }
        node.IsProgramEntry = attribute.NamedArguments.TryGetValue("IsProgramEntry", out object? entry) && entry is true;
        node.MaxRecursionDepth = attribute.NamedArguments.TryGetValue("MaxRecursionDepth", out object? depth) ? Convert.ToInt32(depth, CultureInfo.InvariantCulture) : 0;
        if (node.MaxRecursionDepth < 0) throw Error($"{words} says MaxRecursionDepth = {node.MaxRecursionDepth}. It is 0 or more.");

        node.Grid = GridOf(node, "NodeDispatchGrid");
        node.MaxGrid = GridOf(node, "NodeMaxDispatchGrid");
        if (node.Launch != 0 && (node.Grid != null || node.MaxGrid != null))
        {
            throw Error($"{words} is a {launch} node and says a dispatch grid. Only a broadcasting node has one: its record starts a grid of groups.");
        }
        if (node.Launch == 0 && (node.Grid == null) == (node.MaxGrid == null))
        {
            throw Error(node.Grid == null
                ? $"{words} is a broadcasting node and says no dispatch grid. Write [NodeDispatchGrid(x, y, z)] for one grid for every record, or [NodeMaxDispatchGrid(x, y, z)] where the record says its grid ([DispatchGrid])."
                : $"{words} says [NodeDispatchGrid] and [NodeMaxDispatchGrid]. A broadcasting node has one of them.");
        }

        // The parameters, in their order: what the node is sent, the nodes it sends to, the numbers of its thread.
        int stage = 0;
        foreach (IRParameter parameter in method.Parameters)
        {
            IReadOnlyList<IRAttribute> attributes = parameter.Attributes;
            if (attributes.Count == 0 && !ReferenceEquals(node.Marked, method) && parameter.Index < node.Marked.Parameters.Count) attributes = node.Marked.Parameters[parameter.Index].Attributes;
            string named = $"parameter '{parameter.Name}' of {words}";
            if (parameter.RefKind != IRRefKind.None) throw Error($"{named} is passed with 'ref', 'out' or 'in'. The parameters of a node are passed by value.");

            if (IsNodeInput(parameter.Type))
            {
                if (stage > 0 || node.Input != null) throw Error($"{named} is what the node is sent, which is its first parameter, and a node has one.");
                string wanted = node.Launch == 0 ? "DispatchNodeInputRecord" : node.Launch == 2 ? "ThreadNodeInputRecord" : "GroupNodeInputRecords";
                bool empty = parameter.Type.NativeName == "EmptyNodeInput";
                if (empty ? node.Launch != 1 : parameter.Type.NativeName != wanted)
                {
                    throw Error($"{named} is {(empty ? "an" : "a")} {parameter.Type.NativeName}, and the node is a {launch} node, which is sent a {wanted}{(node.Launch == 1 ? " or an EmptyNodeInput" : "")}.");
                }
                node.Input = parameter;
                if (!empty)
                {
                    node.Record = parameter.Type.TypeArguments[0];
                    CheckRecord(node.Record, named);
                }
                IRAttribute? most = Attribute(attributes, "MaxRecords");
                if (most != null)
                {
                    if (node.Launch != 1) throw Error($"{named} has [MaxRecords], and the node is a {launch} node, which is given one record a run. Only a coalescing node is given several.");
                    node.MaxInputRecords = most.Int32(0);
                    if (node.MaxInputRecords < 1 || node.MaxInputRecords > NodeInputRecords) throw Error($"{named} has [MaxRecords({node.MaxInputRecords})]. A coalescing node is given 1 to {NodeInputRecords} records a run.");
                }
                continue;
            }
            if (IsNodeOutput(parameter.Type))
            {
                if (stage > 1) throw Error($"{named} is a node the node sends to, and stands behind a number of the thread. The nodes a node sends to stand in front of those.");
                stage = 1;
                IRAttribute? most = Attribute(attributes, "MaxRecords");
                if (most == null || most.Int32(0) < 1)
                {
                    throw Error($"{named} does not say how many records one run of the node sends there. Write [MaxRecords(n)] on it, with n from 1 on.");
                }
                string target = Attribute(attributes, "NodeId")?.Text(0) ?? parameter.Name;
                if (string.IsNullOrWhiteSpace(target)) throw Error($"{named} has [NodeId(\"\")]. The text is the name of the node the records go to.");
                IRType? record = parameter.Type.NativeName == "NodeOutput" ? parameter.Type.TypeArguments[0] : null;
                if (record != null) CheckRecord(record, named);
                node.Targets.Add(new NodeTarget(parameter, target, record, most.Int32(0)));
                continue;
            }

            stage = 2;
            string? semantic = null;
            foreach ((string name, string value, bool isNumber) in ThreadValues)
            {
                if (!Has(attributes, name)) continue;
                bool right = HlslLayout.TryValueType(parameter.Type, out ShaderValueType type) && type.Scalar == ShaderScalarType.UInt && !type.IsMatrix && (isNumber ? type.IsScalar : type.Columns == 3);
                if (!right) throw Error($"{named} is [{name}], which is a {(isNumber ? "uint" : "UInt3")}.");
                bool ofTheGrid = name is "DispatchThreadId" or "GroupId";
                if (node.Launch == 2 || (node.Launch == 1 && ofTheGrid))
                {
                    throw Error(node.Launch == 2
                        ? $"{named} is [{name}], and the node is a thread node, which has no groups of threads."
                        : $"{named} is [{name}], and the node is a coalescing node, which runs one group and no grid of them: it is told [GroupThreadId] and [GroupIndex].");
                }
                semantic = value;
                break;
            }
            if (semantic == null)
            {
                throw Error($"{named} is nothing a node is given: what it is sent (its first parameter: {(node.Launch == 0 ? "a DispatchNodeInputRecord" : node.Launch == 2 ? "a ThreadNodeInputRecord" : "GroupNodeInputRecords or an EmptyNodeInput")}), " +
                    "a node it sends records to (NodeOutput, EmptyNodeOutput), or a number of its thread ([DispatchThreadId], [GroupThreadId], [GroupId], [GroupIndex]).");
            }
            if (node.ThreadValues.ContainsValue(semantic)) throw Error($"more than one parameter of {words} is {semantic}.");
            node.ThreadValues.Add(parameter, semantic);
        }

        // A record that says its own grid is the record of a node with [NodeMaxDispatchGrid], and of no other.
        IRField? grid = node.Record?.Fields.FirstOrDefault(field => Has(field.Attributes, "DispatchGrid"));
        if (node.MaxGrid != null && grid == null)
        {
            throw Error(node.Record == null
                ? $"{words} says [NodeMaxDispatchGrid] and is sent no record. The record says the grid it starts, in a field marked [DispatchGrid]: give the node a DispatchNodeInputRecord of such a struct."
                : $"{words} says [NodeMaxDispatchGrid], and the record it is sent ('{node.Record.Name}') has no field marked [DispatchGrid]. The record says the grid it starts in such a field: a UInt3, a UInt2 or a uint.");
        }
    }

    private int[]? GridOf(NodeFunction node, string name)
    {
        IRAttribute? attribute = Attribute(node.Marked.Attributes, name);
        if (attribute == null) return null;
        var grid = new[] { attribute.Int32(0), attribute.Int32(1), attribute.Int32(2) };
        long together = 1;
        for (int i = 0; i < 3; i++)
        {
            if (grid[i] < 1 || grid[i] > NodeGridLimit) throw Error($"the node '{node.Method.Name}' has [{name}] with {grid[i]} in the {"xyz"[i]} direction. A dispatch grid has 1 to {NodeGridLimit} groups in a direction.");
            together *= grid[i];
        }
        if (together > NodeGridGroups) throw Error($"the node '{node.Method.Name}' has [{name}] with {together} groups. A dispatch grid has {NodeGridGroups} groups at most.");
        return grid;
    }

    /// <summary>A record is a struct of the shader, of numbers, vectors, matrices, and arrays and structs of those; one field at most says the grid it starts.</summary>
    private void CheckRecord(IRType record, string named)
    {
        if (!IsPlainStruct(record))
        {
            throw Error($"{named} has records of the type '{record.Name}'. A record is a struct of the shader.");
        }
        RaySizeOf(record, 0, record.Name, "a record of a work graph is");
        List<IRField> grids = record.Fields.Where(field => Has(field.Attributes, "DispatchGrid")).ToList();
        if (grids.Count > 1) throw Error($"the record '{record.Name}' has {grids.Count} fields marked [DispatchGrid] ('{grids[0].Name}', '{grids[1].Name}'). A record says one grid.");
        foreach (IRField field in grids)
        {
            bool right = HlslLayout.TryValueType(field.Type, out ShaderValueType type) && type.Scalar == ShaderScalarType.UInt && !type.IsMatrix && type.Columns <= 3;
            if (!right) throw Error($"field '{field.Name}' of the record '{record.Name}' is marked [DispatchGrid] and is a '{field.Type.Name}'. The grid a record starts is a UInt3, a UInt2 or a uint.");
        }
    }

    /// <summary>What stands in front of the function of a node: its stage, its launch and what else it says of itself.</summary>
    private void WriteNodeAttributes(NodeFunction node, StringBuilder signature)
    {
        signature.Append("[shader(\"node\")]\n");
        signature.Append("[NodeLaunch(\"").Append(LaunchWords[node.Launch]).Append("\")]\n");
        if (node.Grid != null) signature.Append("[NodeDispatchGrid(").Append(string.Join(", ", node.Grid.Select(Number))).Append(")]\n");
        if (node.MaxGrid != null) signature.Append("[NodeMaxDispatchGrid(").Append(string.Join(", ", node.MaxGrid.Select(Number))).Append(")]\n");
        if (node.GroupSize != null) signature.Append("[numthreads(").Append(string.Join(", ", node.GroupSize.Select(Number))).Append(")]\n");
        if (node.IsProgramEntry) signature.Append("[NodeIsProgramEntry]\n");
        if (node.MaxRecursionDepth > 0) signature.Append("[NodeMaxRecursionDepth(").Append(Number(node.MaxRecursionDepth)).Append(")]\n");
    }

    /// <summary>The name of the function of a node, which is its name in the graph: known before the function is written, so a node may name itself and a node that is written later.</summary>
    private string NameOfNode(string node) => _functions[_nodes.First(each => each.Method.Name == node).Method].Name;

    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

    /// <summary>A parameter of a node as HLSL has it: "[MaxRecords(2)] [NodeID("Leaf")] NodeOutput&lt;Item&gt; leaf", or a number of the thread with its semantic.</summary>
    private string NodeParameter(NodeFunction node, IRParameter parameter, string name)
    {
        if (ReferenceEquals(parameter, node.Input))
        {
            return (node.MaxInputRecords > 0 ? $"[MaxRecords({Number(node.MaxInputRecords)})] " : "") + $"{TypeName(parameter.Type)} {name}";
        }
        NodeTarget? target = node.Targets.FirstOrDefault(each => ReferenceEquals(each.Parameter, parameter));
        if (target != null)
        {
            // The name of a node in the graph is the name of its function in the library.
            string to = NameOfNode(target.Node);
            return $"[MaxRecords({Number(target.MaxRecords)})] [NodeID(\"{to}\")] {TypeName(parameter.Type)} {name}";
        }
        return $"{TypeName(parameter.Type)} {name} : {node.ThreadValues[parameter]}";
    }

    /// <summary>The nodes as the file of the shader lists them: every one names the one program of the file, the library, and its entry point is its name in the graph.</summary>
    private void AddNodes(List<ShaderStageInfo> stages)
    {
        foreach (NodeFunction node in _nodes)
        {
            stages.Add(new ShaderStageInfo
            {
                Stage = ShaderStage.Node,
                Program = 0,
                EntryPoint = node.Function!.Name,
                Name = node.Method.Name,
                Profile = _version.LibraryProfile,
                LanguageVersion = _version.Standard.Version,
                Literals = Array.Empty<ShaderLiteral>(),
                GroupSizeX = node.GroupSize?[0] ?? 0,
                GroupSizeY = node.GroupSize?[1] ?? 0,
                GroupSizeZ = node.GroupSize?[2] ?? 0
            });
        }
    }

    /// <summary>The lines at the head of the file that name the nodes.</summary>
    private void DescribeNodes(StringBuilder text)
    {
        foreach (NodeFunction node in _nodes)
        {
            text.Append("// Node: ").Append(node.Function!.Name).Append(", ").Append(LaunchWords[node.Launch]);
            if (node.Targets.Count > 0) text.Append(", sends to ").Append(string.Join(", ", node.Targets.Select(target => NameOfNode(target.Node))));
            text.Append(" (").Append(_version.LibraryProfile).Append(").\n");
        }
    }
}

using System;

namespace CS2X
{
    // Work graphs, which HLSL has from 6.8 on and Direct3D 12 alone runs. A work graph is a
    // set of functions, its nodes, that hand each other small structs, the records: a node runs
    // for the records it is sent and may send records to other nodes, and Direct3D runs the
    // nodes as their records arrive, on the graphics card and without the program in between.
    //
    // The types and the attributes are those of HLSL under its names, and only HLSL has them,
    // so they are a file of this library and not of the source the shader core libraries share:
    // a shader that names one is refused by the C# compiler in a build of GLSL or of the Metal
    // Shading Language.
    //
    // A shader of nodes is a library, as a shader of the stages of ray tracing is
    // ("lib_6_8"): every node is a function of it, and the shader has no other stage.

    /// <summary>How a node runs for the records it is sent.</summary>
    public enum NodeLaunch
    {
        /// <summary>One record starts a grid of groups of threads, as a compute function is dispatched: the node is given the one record (DispatchNodeInputRecord) and the numbers of its thread. "broadcasting" in HLSL.</summary>
        Broadcasting = 0,

        /// <summary>Several records are handled by one group of threads: the node is given what has arrived, up to the most it asks for (GroupNodeInputRecords, or EmptyNodeInput). "coalescing" in HLSL.</summary>
        Coalescing = 1,

        /// <summary>One record is handled by one thread (ThreadNodeInputRecord). "thread" in HLSL.</summary>
        Thread = 2
    }

    /// <summary>
    /// On a method of a shader: a node of the work graph the shader is. The method returns
    /// nothing. Its parameters are, in this order and each optional: what it is sent (the input
    /// record type of its launch), the nodes it sends records to (NodeOutput and
    /// EmptyNodeOutput, each with [MaxRecords]) and, in a broadcasting or a coalescing node,
    /// the numbers of the thread ([DispatchThreadId], [GroupThreadId], [GroupId], [GroupIndex]).
    ///
    /// A broadcasting and a coalescing node say the threads of one group, as [Compute] does;
    /// a thread node has none. The name of a node is the name of its method, or what [NodeId]
    /// says. (HLSL: [shader("node")], [NodeLaunch("...")], [numthreads(x, y, z)],
    /// [NodeIsProgramEntry], [NodeMaxRecursionDepth(n)].)
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    [ShaderModel(6, 8)]
    public sealed class NodeAttribute : Attribute
    {
        /// <summary>A thread node.</summary>
        public NodeAttribute(NodeLaunch launch)
        {
        }

        /// <summary>A broadcasting or a coalescing node, with the threads of one group in each direction.</summary>
        public NodeAttribute(NodeLaunch launch, int x, int y, int z)
        {
        }

        /// <summary>True: a program may send the node records itself, also where another node sends it some. A node no other node sends to is an entry anyway.</summary>
        public bool IsProgramEntry;

        /// <summary>How many times in a row the node may send records to itself, for a node that does; 0 for every other node.</summary>
        public int MaxRecursionDepth;
    }

    /// <summary>
    /// On a broadcasting node: the grid of groups one record starts, the same for every record.
    /// (HLSL: [NodeDispatchGrid(x, y, z)].)
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    [ShaderModel(6, 8)]
    public sealed class NodeDispatchGridAttribute : Attribute
    {
        public NodeDispatchGridAttribute(int x, int y, int z)
        {
        }
    }

    /// <summary>
    /// On a broadcasting node: the largest grid of groups a record may start. The record says
    /// its own grid, in the field marked [DispatchGrid]. (HLSL: [NodeMaxDispatchGrid(x, y, z)].)
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    [ShaderModel(6, 8)]
    public sealed class NodeMaxDispatchGridAttribute : Attribute
    {
        public NodeMaxDispatchGridAttribute(int x, int y, int z)
        {
        }
    }

    /// <summary>
    /// On a node: its name in the graph, where that is not the name of its method. On a
    /// NodeOutput or EmptyNodeOutput parameter: the name of the node the records go to, where
    /// that is not the name of the parameter. (HLSL: [NodeID("name")].)
    /// </summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Parameter)]
    [ShaderModel(6, 8)]
    public sealed class NodeIdAttribute : Attribute
    {
        public NodeIdAttribute(string name)
        {
        }
    }

    /// <summary>
    /// On a NodeOutput or EmptyNodeOutput parameter: the most records one run of the node
    /// sends there (one thread of a thread node, one group of the others). On the
    /// GroupNodeInputRecords or EmptyNodeInput parameter of a coalescing node: the most records
    /// one run is given, 1 to 256. (HLSL: [MaxRecords(n)].)
    /// </summary>
    [AttributeUsage(AttributeTargets.Parameter)]
    [ShaderModel(6, 8)]
    public sealed class MaxRecordsAttribute : Attribute
    {
        public MaxRecordsAttribute(int count)
        {
        }
    }

    /// <summary>
    /// On a field of a record, a UInt3, a UInt2 or a uint: the grid of groups the record starts
    /// in a broadcasting node marked [NodeMaxDispatchGrid]. (HLSL: SV_DispatchGrid.)
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    [ShaderModel(6, 8)]
    public sealed class DispatchGridAttribute : Attribute
    {
    }

    /// <summary>What a broadcasting node is sent: one record, which every thread of the grid reads. DispatchNodeInputRecord in HLSL.</summary>
    [Hlsl("DispatchNodeInputRecord"), ShaderModel(6, 8)]
    public struct DispatchNodeInputRecord<T> where T : struct
    {
        /// <summary>The record.</summary>
        [Hlsl("Get")] public extern T Get();
    }

    /// <summary>What a thread node is sent: one record. ThreadNodeInputRecord in HLSL.</summary>
    [Hlsl("ThreadNodeInputRecord"), ShaderModel(6, 8)]
    public struct ThreadNodeInputRecord<T> where T : struct
    {
        /// <summary>The record.</summary>
        [Hlsl("Get")] public extern T Get();
    }

    /// <summary>What a coalescing node is sent: the records that have arrived, at most as many as [MaxRecords] of the parameter says. GroupNodeInputRecords in HLSL.</summary>
    [Hlsl("GroupNodeInputRecords"), ShaderModel(6, 8)]
    public struct GroupNodeInputRecords<T> where T : struct
    {
        /// <summary>How many records this run is given, 1 or more.</summary>
        [Hlsl("Count")] public extern uint Count();

        /// <summary>One of the records.</summary>
        [Hlsl("Get")] public extern T Get(uint index);

        [Native("[]")] public extern T this[uint index] { get; }
        [Native("[]")] public extern T this[int index] { get; }
    }

    /// <summary>What a coalescing node is sent by nodes that send it no values, only a count. EmptyNodeInput in HLSL.</summary>
    [Hlsl("EmptyNodeInput"), ShaderModel(6, 8)]
    public struct EmptyNodeInput
    {
        /// <summary>How many records this run stands for.</summary>
        [Hlsl("Count")] public extern uint Count();
    }

    /// <summary>
    /// A node a node sends records to: a parameter of the node function, with [MaxRecords]. Its
    /// name is the name of the node, unless [NodeId] says another. NodeOutput in HLSL.
    /// </summary>
    [Hlsl("NodeOutput"), ShaderModel(6, 8)]
    public struct NodeOutput<T> where T : struct
    {
        /// <summary>Records this thread fills in and sends: a local of the function, which ends with OutputComplete().</summary>
        [Hlsl("GetThreadNodeOutputRecords")] public extern ThreadNodeOutputRecords<T> GetThreadNodeOutputRecords(uint count);

        /// <summary>Records the threads of the group fill in together; every thread asks for the same number.</summary>
        [Hlsl("GetGroupNodeOutputRecords")] public extern GroupNodeOutputRecords<T> GetGroupNodeOutputRecords(uint count);

        /// <summary>False where the graph of the program has no such node, so nothing is sent.</summary>
        [Hlsl("IsValid")] public extern bool IsValid();
    }

    /// <summary>A node a node sends records without values to: only how many. EmptyNodeOutput in HLSL.</summary>
    [Hlsl("EmptyNodeOutput"), ShaderModel(6, 8)]
    public struct EmptyNodeOutput
    {
        /// <summary>Sends so many records, from this thread.</summary>
        [Hlsl("ThreadIncrementOutputCount")] public extern void ThreadIncrementOutputCount(uint count);

        /// <summary>Sends so many records, from the group; every thread says the same number.</summary>
        [Hlsl("GroupIncrementOutputCount")] public extern void GroupIncrementOutputCount(uint count);

        /// <summary>False where the graph of the program has no such node.</summary>
        [Hlsl("IsValid")] public extern bool IsValid();
    }

    /// <summary>
    /// Records a thread sends: a local of a node function, given its value by
    /// NodeOutput.GetThreadNodeOutputRecords. A record is written whole, by its index, and
    /// OutputComplete() sends them. ThreadNodeOutputRecords in HLSL.
    /// </summary>
    [Hlsl("ThreadNodeOutputRecords"), ShaderModel(6, 8)]
    public struct ThreadNodeOutputRecords<T> where T : struct
    {
        [Native("[]")] public extern T this[uint index] { get; set; }
        [Native("[]")] public extern T this[int index] { get; set; }

        /// <summary>Sends the records. Called once, after the last record was written.</summary>
        [Hlsl("OutputComplete")] public extern void OutputComplete();
    }

    /// <summary>Records the threads of a group send together: as ThreadNodeOutputRecords, from NodeOutput.GetGroupNodeOutputRecords. GroupNodeOutputRecords in HLSL.</summary>
    [Hlsl("GroupNodeOutputRecords"), ShaderModel(6, 8)]
    public struct GroupNodeOutputRecords<T> where T : struct
    {
        [Native("[]")] public extern T this[uint index] { get; set; }
        [Native("[]")] public extern T this[int index] { get; set; }

        /// <summary>Sends the records. Called once, by every thread of the group, after the last record was written.</summary>
        [Hlsl("OutputComplete")] public extern void OutputComplete();
    }

    public abstract partial class Shader
    {
        /// <summary>In a node that sends records to itself: how many more times in a row it may, down from [Node(MaxRecursionDepth = n)]; 0 in every other node. GetRemainingRecursionLevels in HLSL.</summary>
        [Hlsl("GetRemainingRecursionLevels"), ShaderModel(6, 8)]
        public static extern uint GetRemainingRecursionLevels();
    }
}

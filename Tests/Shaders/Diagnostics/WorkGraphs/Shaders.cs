// arch: hlsl-6.8
using CS2X;

namespace Refused
{
    /// <summary>A record: a struct of the shader.</summary>
    public struct Item
    {
        public uint Number;
        public float Value;
    }

    /// <summary>A record that says the grid of groups it starts.</summary>
    public struct Wide
    {
        [DispatchGrid] public UInt3 Grid;
        public float Value;
    }

    public static class Tools
    {
        /// <summary>A node is a method of a shader.</summary>
        [Node(NodeLaunch.Thread)]
        public static void Outside(ThreadNodeInputRecord<Item> input) // expect: CS2X1056
        {
        }

        /// <summary>What a node is sent and the records it sends are for a node alone.</summary>
        public static float Read(ThreadNodeInputRecord<Item> input) // expect: CS2X1058
        {
            return input.Get().Value;
        }

        public static void Send(NodeOutput<Item> output) // expect: CS2X1058
        {
        }

        public static void Fill(ThreadNodeOutputRecords<Item> records) // expect: CS2X1058
        {
        }
    }

    /// <summary>What the attribute of a node says.</summary>
    [ShaderEmit]
    public class Launches : Shader
    {
        public RWStructuredBuffer<Item> Results;

        [Node(NodeLaunch.Thread)]
        public void Good(ThreadNodeInputRecord<Item> input)
        {
        }

        [Node(NodeLaunch.Thread)]
        public float Returns(ThreadNodeInputRecord<Item> input) // expect: CS2X1056
        {
            return 1f;
        }

        [Node(NodeLaunch.Thread)]
        public void Any<T>(ThreadNodeInputRecord<Item> input) // expect: CS2X1056
        {
        }

        // A thread node runs one thread for a record, and has no groups.
        [Node(NodeLaunch.Thread, 2, 1, 1)]
        public void ThreadWithGroups(ThreadNodeInputRecord<Item> input) // expect: CS2X1056
        {
        }

        // A broadcasting node and a coalescing node say the threads of a group.
        [Node(NodeLaunch.Broadcasting), NodeDispatchGrid(1, 1, 1)]
        public void WithoutGroups(DispatchNodeInputRecord<Item> input) // expect: CS2X1056
        {
        }

        [Node(NodeLaunch.Coalescing)]
        public void GatherWithoutGroups(GroupNodeInputRecords<Item> input) // expect: CS2X1056
        {
        }

        [Node(NodeLaunch.Coalescing, 0, 1, 1)]
        public void NoThreads(GroupNodeInputRecords<Item> input) // expect: CS2X1056
        {
        }

        [Node(NodeLaunch.Coalescing, 1, 1, 65)]
        public void TooDeep(GroupNodeInputRecords<Item> input) // expect: CS2X1056
        {
        }

        [Node(NodeLaunch.Coalescing, 64, 32, 1)]
        public void TooMany(GroupNodeInputRecords<Item> input) // expect: CS2X1056
        {
        }

        [Node(NodeLaunch.Thread, MaxRecursionDepth = -1)]
        public void Negative(ThreadNodeInputRecord<Item> input) // expect: CS2X1056
        {
        }

        // Only a broadcasting node has a dispatch grid, and it has one.
        [Node(NodeLaunch.Broadcasting, 1, 1, 1)]
        public void WithoutGrid(DispatchNodeInputRecord<Item> input) // expect: CS2X1056
        {
        }

        [Node(NodeLaunch.Thread), NodeDispatchGrid(2, 2, 1)]
        public void ThreadWithGrid(ThreadNodeInputRecord<Item> input) // expect: CS2X1056
        {
        }

        [Node(NodeLaunch.Broadcasting, 1, 1, 1), NodeDispatchGrid(2, 2, 1), NodeMaxDispatchGrid(4, 4, 1)]
        public void BothGrids(DispatchNodeInputRecord<Wide> input) // expect: CS2X1056
        {
        }

        [Node(NodeLaunch.Broadcasting, 1, 1, 1), NodeDispatchGrid(0, 1, 1)]
        public void EmptyGrid(DispatchNodeInputRecord<Item> input) // expect: CS2X1056
        {
        }

        [Node(NodeLaunch.Broadcasting, 1, 1, 1), NodeDispatchGrid(65535, 65535, 1)]
        public void LargeGrid(DispatchNodeInputRecord<Item> input) // expect: CS2X1056
        {
        }

        // The record of a node with [NodeMaxDispatchGrid] says its grid.
        [Node(NodeLaunch.Broadcasting, 1, 1, 1), NodeMaxDispatchGrid(4, 4, 1)]
        public void GridOfTheRecord(DispatchNodeInputRecord<Wide> input)
        {
        }

        [Node(NodeLaunch.Broadcasting, 1, 1, 1), NodeMaxDispatchGrid(4, 4, 1)]
        public void RecordWithoutGrid(DispatchNodeInputRecord<Item> input) // expect: CS2X1056
        {
        }

        // What is for a node alone.
        [NodeDispatchGrid(2, 2, 1)]
        public void NoNode() // expect: CS2X1056
        {
        }

        public void NoNodeEither([MaxRecords(2)] uint count, // expect: CS2X1056
            [NodeId("Good")] uint other) // expect: CS2X1056
        {
        }
    }

    /// <summary>What a node takes.</summary>
    [ShaderEmit]
    public class Parameters : Shader
    {
        public RWStructuredBuffer<Item> Results;

        [Node(NodeLaunch.Broadcasting, 2, 2, 1), NodeDispatchGrid(2, 2, 1)]
        public void Good(DispatchNodeInputRecord<Item> input, [MaxRecords(2)] NodeOutput<Item> Leaf, [MaxRecords(1), NodeId("Leaf")] EmptyNodeOutput other,
            [DispatchThreadId] UInt3 thread, [GroupThreadId] UInt3 inGroup, [GroupId] UInt3 group, [GroupIndex] uint index)
        {
        }

        [Node(NodeLaunch.Thread)]
        public void Leaf(ThreadNodeInputRecord<Item> input)
        {
        }

        // Each launch is sent its own kind of record.
        [Node(NodeLaunch.Thread)]
        public void ThreadSentGrid(DispatchNodeInputRecord<Item> input) // expect: CS2X1056
        {
        }

        [Node(NodeLaunch.Broadcasting, 1, 1, 1), NodeDispatchGrid(1, 1, 1)]
        public void GridSentThread(ThreadNodeInputRecord<Item> input) // expect: CS2X1056
        {
        }

        [Node(NodeLaunch.Coalescing, 1, 1, 1)]
        public void GatherSentOne(ThreadNodeInputRecord<Item> input) // expect: CS2X1056
        {
        }

        [Node(NodeLaunch.Thread)]
        public void ThreadSentNothing(EmptyNodeInput input) // expect: CS2X1056
        {
        }

        // What a node is sent is its first parameter, and it has one.
        [Node(NodeLaunch.Thread)]
        public void SentLast([MaxRecords(1)] NodeOutput<Item> Leaf,
            ThreadNodeInputRecord<Item> input) // expect: CS2X1056
        {
        }

        [Node(NodeLaunch.Thread)]
        public void SentTwice(ThreadNodeInputRecord<Item> input,
            ThreadNodeInputRecord<Item> again) // expect: CS2X1056
        {
        }

        // A record is a struct of the shader.
        [Node(NodeLaunch.Thread)]
        public void SentNumber(ThreadNodeInputRecord<float> input) // expect: CS2X1056
        {
        }

        [Node(NodeLaunch.Thread)]
        public void SendsVector(ThreadNodeInputRecord<Item> input,
            [MaxRecords(1)] NodeOutput<Float3> Leaf) // expect: CS2X1056
        {
        }

        // Only a coalescing node is given several records a run.
        [Node(NodeLaunch.Thread)]
        public void SeveralForThread([MaxRecords(4)] ThreadNodeInputRecord<Item> input) // expect: CS2X1056
        {
        }

        [Node(NodeLaunch.Coalescing, 1, 1, 1)]
        public void TooManyGiven([MaxRecords(257)] GroupNodeInputRecords<Item> input) // expect: CS2X1056
        {
        }

        // A node says how many records a run sends to each node.
        [Node(NodeLaunch.Thread)]
        public void SendsUncounted(ThreadNodeInputRecord<Item> input,
            NodeOutput<Item> Leaf) // expect: CS2X1056
        {
        }

        [Node(NodeLaunch.Thread)]
        public void SendsNone(ThreadNodeInputRecord<Item> input,
            [MaxRecords(0)] NodeOutput<Item> Leaf) // expect: CS2X1056
        {
        }

        [Node(NodeLaunch.Thread)]
        public void SendsNowhere(ThreadNodeInputRecord<Item> input,
            [MaxRecords(1), NodeId("")] NodeOutput<Item> output) // expect: CS2X1056
        {
        }

        // The numbers of a thread stand last, each once, and are for a node with groups.
        [Node(NodeLaunch.Coalescing, 2, 1, 1)]
        public void NumberFirst(GroupNodeInputRecords<Item> input, [GroupIndex] uint index,
            [MaxRecords(1)] NodeOutput<Item> Leaf) // expect: CS2X1056
        {
        }

        [Node(NodeLaunch.Coalescing, 2, 1, 1)]
        public void NumberTwice(GroupNodeInputRecords<Item> input, [GroupIndex] uint index,
            [GroupIndex] uint again) // expect: CS2X1056
        {
        }

        [Node(NodeLaunch.Coalescing, 2, 1, 1)]
        public void NumberOfAnotherType(GroupNodeInputRecords<Item> input,
            [GroupIndex] UInt3 index, // expect: CS2X1056
            [GroupThreadId] uint thread) // expect: CS2X1056
        {
        }

        [Node(NodeLaunch.Coalescing, 2, 1, 1)]
        public void NoGridToCount(GroupNodeInputRecords<Item> input,
            [DispatchThreadId] UInt3 thread, // expect: CS2X1056
            [GroupId] UInt3 group) // expect: CS2X1056
        {
        }

        [Node(NodeLaunch.Thread)]
        public void NoGroupToCount(ThreadNodeInputRecord<Item> input,
            [GroupIndex] uint index) // expect: CS2X1056
        {
        }

        // Nothing else is a parameter of a node, and nothing is passed by reference.
        [Node(NodeLaunch.Thread)]
        public void SomethingElse(ThreadNodeInputRecord<Item> input,
            float scale) // expect: CS2X1056
        {
        }

        [Node(NodeLaunch.Thread)]
        public void ByReference(ref ThreadNodeInputRecord<Item> input) // expect: CS2X1056
        {
        }
    }

    /// <summary>Where the types of work graphs stand.</summary>
    [ShaderEmit]
    public class Places : Shader
    {
        public RWStructuredBuffer<Item> Results;

        // A field of a shader is what a program gives it, and a program gives no records.
        public NodeOutput<Item> Kept; // expect: CS2X1058

        private void Helper(NodeOutput<Item> output) // expect: CS2X1058
        {
        }

        [Node(NodeLaunch.Thread)]
        public void Sends(ThreadNodeInputRecord<Item> input, [MaxRecords(2)] NodeOutput<Item> Leaf)
        {
            // The records a node sends are a local that is asked of the node they go to.
            ThreadNodeOutputRecords<Item> records = Leaf.GetThreadNodeOutputRecords(1u);
            records[0] = input.Get();
            records.OutputComplete();

            ThreadNodeOutputRecords<Item> none; // expect: CS2X1052
            ThreadNodeOutputRecords<Item> copy = records; // expect: CS2X1052
            none = records; // expect: CS2X1052
        }

        [Node(NodeLaunch.Thread)]
        public void Leaf(ThreadNodeInputRecord<Item> input)
        {
        }
    }

    /// <summary>A work graph is a pipeline by itself: a shader with a node has no function of another stage.</summary>
    [ShaderEmit]
    public class Mixed : Shader // expect: CS2X1056
    {
        public RWStructuredBuffer<Item> Results;

        [Node(NodeLaunch.Thread)]
        public void Leaf(ThreadNodeInputRecord<Item> input)
        {
        }

        [Compute(1, 1, 1)]
        public void Cs()
        {
        }

        // A method is the function of one stage.
        [Node(NodeLaunch.Thread), Compute(1, 1, 1)]
        public void Both() // expect: CS2X1056
        {
        }
    }
}

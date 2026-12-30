using CS2X;

namespace Demo
{
    // The work graph the tests run on a Direct3D 12 device (ShaderDeviceTests, WorkGraphRun of
    // the tests). A program sends the first node two records. Every thread that runs for a
    // record has a number of its own, and what is made of a number is written into the
    // element of that number, so what the graph writes does not depend on the order its
    // nodes run in. The test computes every element from this file.

    /// <summary>What the program sends the first node. A Float3 behind a uint shows where the fields of a record lie.</summary>
    public struct Asked
    {
        public uint Base;
        public Float3 Tint;
        public float Scale;
    }

    public struct Item
    {
        public uint Number;
        public float Value;
        public uint Steps;
    }

    public struct Made
    {
        public float Value;
        public uint Node;
    }

    [ShaderEmit]
    public class Run : Shader
    {
        /// <summary>The element the node Mark writes: the one behind those of the numbers.</summary>
        public const uint Last = 32u;

        public float Offset;
        public RWStructuredBuffer<Made> Results;

        // Two groups of four by two threads run for a record: sixteen threads, each with a number.
        // An even number goes to Leaf, an odd one to Gather, and the fifth also to Mark, without a value.
        [Node(NodeLaunch.Broadcasting, 4, 2, 1, IsProgramEntry = true), NodeDispatchGrid(2, 1, 1)]
        public void Entry(DispatchNodeInputRecord<Asked> input,
            [MaxRecords(8)] NodeOutput<Item> Leaf,
            [MaxRecords(8), NodeId("Gather")] NodeOutput<Item> gathered,
            [MaxRecords(8)] EmptyNodeOutput Mark,
            [DispatchThreadId] UInt3 thread)
        {
            Asked asked = input.Get();
            uint place = thread.X + (thread.Y * 8u);
            Item item = new Item();
            item.Number = asked.Base + place;
            item.Steps = (place >> 1) & 3u;
            if ((place & 1u) == 0u)
            {
                item.Value = ((float)place * asked.Scale) + asked.Tint.X;
                ThreadNodeOutputRecords<Item> records = Leaf.GetThreadNodeOutputRecords(1u);
                records[0] = item;
                records.OutputComplete();
            }
            else
            {
                item.Value = ((float)place * asked.Scale) + asked.Tint.Y + asked.Tint.Z;
                ThreadNodeOutputRecords<Item> records = gathered.GetThreadNodeOutputRecords(1u);
                records[0] = item;
                records.OutputComplete();
            }
            if (place == 5u)
            {
                Mark.ThreadIncrementOutputCount(1u);
            }
        }

        // A record with steps left goes to this node again, with one step less. A record without steps is written,
        // with how many more times it could have been sent on.
        [Node(NodeLaunch.Thread, MaxRecursionDepth = 3)]
        public void Leaf(ThreadNodeInputRecord<Item> input, [MaxRecords(1)] NodeOutput<Item> Leaf)
        {
            Item item = input.Get();
            if (item.Steps > 0u)
            {
                ThreadNodeOutputRecords<Item> again = Leaf.GetThreadNodeOutputRecords(1u);
                Item next = item;
                next.Steps = item.Steps - 1u;
                next.Value = item.Value + 0.5f;
                again[0] = next;
                again.OutputComplete();
            }
            else
            {
                Made made = new Made();
                made.Value = (item.Value * 2.0f) + Offset;
                made.Node = 10u + GetRemainingRecursionLevels();
                Results[item.Number] = made;
            }
        }

        // Several records a run: however they are gathered, each writes the element of its number.
        [Node(NodeLaunch.Coalescing, 1, 1, 1)]
        public void Gather([MaxRecords(4)] GroupNodeInputRecords<Item> items)
        {
            uint count = items.Count();
            for (uint i = 0u; i < count; i++)
            {
                Item item = items[i];
                Made made = new Made();
                made.Value = (item.Value * 0.5f) + Offset;
                made.Node = 2u + item.Steps;
                Results[item.Number] = made;
            }
        }

        // Sent records without values: every run writes the same into the same element.
        [Node(NodeLaunch.Thread)]
        public void Mark()
        {
            Made made = new Made();
            made.Value = Offset * 4.0f;
            made.Node = 7u;
            Results[Last] = made;
        }
    }
}

using CS2X;

namespace Demo
{
    // Shaders whose functions are the nodes of a work graph, which HLSL has from 6.8 on and
    // Direct3D 12 alone runs. A node is sent records and sends records to other nodes: the
    // records are structs of the shader, and a parameter of a node says where records go.
    // ShaderWorkGraphTests compares what is written with the files beside this one.

    /// <summary>What a program sends the first node of Graph.</summary>
    public struct Asked
    {
        public uint Base;
        public float Scale;
    }

    public struct Item
    {
        public uint Number;
        public float Value;
    }

    public struct Made
    {
        public float Value;
        public uint Node;
    }

    /// <summary>
    /// One node of each launch. Entry runs a grid of groups for each record a program sends
    /// it, and each of its threads sends one record on: to Leaf, which runs one thread for a
    /// record, or to Gather, which is given several records a run.
    /// </summary>
    [ShaderEmit]
    public class Graph : Shader
    {
        public float Offset;
        public RWStructuredBuffer<Made> Results;

        // A function of the shader that is no node: static in the library.
        protected float Twice(float value)
        {
            return value * 2.0f;
        }

        // The first output is named as the node it sends to, and the second says the node.
        [Node(NodeLaunch.Broadcasting, 2, 1, 1, IsProgramEntry = true), NodeDispatchGrid(4, 2, 1)]
        public void Entry(DispatchNodeInputRecord<Asked> input, [MaxRecords(2)] NodeOutput<Item> Leaf, [MaxRecords(2), NodeId("Gather")] NodeOutput<Item> gathered, [DispatchThreadId] UInt3 thread)
        {
            Asked asked = input.Get();
            uint number = asked.Base + thread.X + (thread.Y * 8u);
            Item item = new Item();
            item.Number = number;
            item.Value = (float)number * asked.Scale;
            if ((number & 1u) == 0u)
            {
                ThreadNodeOutputRecords<Item> records = Leaf.GetThreadNodeOutputRecords(1u);
                records[0] = item;
                records.OutputComplete();
            }
            else
            {
                ThreadNodeOutputRecords<Item> records = gathered.GetThreadNodeOutputRecords(1u);
                records[0] = item;
                records.OutputComplete();
            }
        }

        [Node(NodeLaunch.Thread)]
        public virtual void Leaf(ThreadNodeInputRecord<Item> input)
        {
            Item item = input.Get();
            Made made = new Made();
            made.Value = Twice(item.Value) + Offset;
            made.Node = 1u;
            Results[item.Number] = made;
        }

        [Node(NodeLaunch.Coalescing, 1, 1, 1)]
        public void Gather([MaxRecords(4)] GroupNodeInputRecords<Item> items)
        {
            uint count = items.Count();
            for (uint i = 0u; i < count; i++)
            {
                Item item = items[i];
                Made made = new Made();
                made.Value = item.Value + Offset;
                made.Node = 2u;
                Results[item.Number] = made;
            }
        }
    }

    /// <summary>A shader that derives from Graph and overrides one node: the override is the node, under the attributes of what it overrides.</summary>
    [ShaderEmit]
    public class Deeper : Graph
    {
        public float Depth;

        public override void Leaf(ThreadNodeInputRecord<Item> input)
        {
            Item item = input.Get();
            Made made = new Made();
            made.Value = Twice(item.Value) * Depth;
            made.Node = 3u;
            Results[item.Number] = made;
        }
    }

    /// <summary>A record that says the grid of groups it starts.</summary>
    public struct Branch
    {
        [DispatchGrid] public UInt2 Grid;
        public uint Depth;
        public float Weight;
    }

    public struct Fruit
    {
        public Float3 Color;
        public uint Place;
    }

    /// <summary>
    /// A node that sends records to itself, whose record says its own grid; records of a
    /// group; records without values, to a node that is sent nothing and to one that counts
    /// them; the numbers of a thread; a texture a node reads and one a node writes.
    /// </summary>
    [ShaderEmit]
    public class Tree : Shader
    {
        [Slot(0)] public Texture2D Bark;
        [Slot(0)] public SamplerState BarkSampler;
        public Float4 Tint;
        public RWStructuredBuffer<Fruit> Picked;
        [Format(TextureFormat.R32Float)] public RWTexture2D<float> Counted;

        [Node(NodeLaunch.Broadcasting, 1, 1, 1, MaxRecursionDepth = 4), NodeMaxDispatchGrid(8, 8, 1)]
        public void Grow(DispatchNodeInputRecord<Branch> input,
            [MaxRecords(1)] NodeOutput<Branch> Grow,
            [MaxRecords(1), NodeId("Ripen")] NodeOutput<Fruit> fruit,
            [MaxRecords(1)] EmptyNodeOutput Tally,
            [MaxRecords(1), NodeId("Sum")] EmptyNodeOutput summed,
            [DispatchThreadId] UInt3 thread,
            [GroupIndex] uint index)
        {
            Branch branch = input.Get();
            uint left = GetRemainingRecursionLevels();
            if ((left > 0u) && (branch.Depth > 0u) && Grow.IsValid())
            {
                GroupNodeOutputRecords<Branch> next = Grow.GetGroupNodeOutputRecords(1u);
                Branch smaller = new Branch();
                smaller.Grid = new UInt2(1u, 1u);
                smaller.Depth = branch.Depth - 1u;
                smaller.Weight = branch.Weight * 0.5f;
                next[0] = smaller;
                next.OutputComplete();
            }
            else
            {
                ThreadNodeOutputRecords<Fruit> ripe = fruit.GetThreadNodeOutputRecords(1u);
                Fruit made = new Fruit();
                made.Color = Bark.SampleLevel(BarkSampler, new Float2(0.5f, 0.5f), 0.0f).XYZ * branch.Weight;
                made.Place = thread.X + (thread.Y * 8u) + index;
                ripe[0] = made;
                ripe.OutputComplete();
                Tally.ThreadIncrementOutputCount(1u);
                if (summed.IsValid())
                {
                    summed.GroupIncrementOutputCount(1u);
                }
            }
        }

        [Node(NodeLaunch.Thread)]
        public void Ripen(ThreadNodeInputRecord<Fruit> input)
        {
            Fruit fruit = input.Get();
            fruit.Color = fruit.Color * Tint.XYZ;
            Picked[fruit.Place] = fruit;
        }

        // A node that is sent records without values, and takes no parameter for them.
        [Node(NodeLaunch.Thread)]
        public void Tally()
        {
            Counted[new UInt2(0u, 0u)] = Tint.W;
        }

        // A node that is given several records without values a run, and counts them.
        [Node(NodeLaunch.Coalescing, 2, 1, 1)]
        public void Sum([MaxRecords(8)] EmptyNodeInput given, [GroupThreadId] UInt3 thread, [GroupIndex] uint index)
        {
            Counted[new UInt2(1u + thread.X, index)] = (float)given.Count();
        }
    }
}

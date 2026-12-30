// Deeper: HLSL 6.8, written by CS2X from the class Demo.Deeper.
// Node: Entry, broadcasting, sends to Leaf, Gather (lib_6_8).
// Node: Leaf, thread (lib_6_8).
// Node: Gather, coalescing (lib_6_8).

struct Asked
{
    uint Base;
    float Scale;
};

struct Item
{
    uint Number;
    float Value;
};

struct Made
{
    float Value;
    uint Node;
};

float Offset;

RWStructuredBuffer<Made> Results : register(u0);

float Depth;

[shader("node")]
[NodeLaunch("broadcasting")]
[NodeDispatchGrid(4, 2, 1)]
[numthreads(2, 1, 1)]
[NodeIsProgramEntry]
void Entry(DispatchNodeInputRecord<Asked> input, [MaxRecords(2)] [NodeID("Leaf")] NodeOutput<Item> Leaf_2, [MaxRecords(2)] [NodeID("Gather")] NodeOutput<Item> gathered, uint3 thread : SV_DispatchThreadID)
{
    Asked asked = input.Get();
    uint number = (asked.Base + thread.x) + (thread.y * 8u);
    Item item = (Item)0;
    item.Number = number;
    item.Value = ((float)(number)) * asked.Scale;
    if ((number & 1u) == 0u)
    {
        ThreadNodeOutputRecords<Item> records = Leaf_2.GetThreadNodeOutputRecords(1u);
        records[0] = item;
        records.OutputComplete();
    }
    else
    {
        ThreadNodeOutputRecords<Item> records_2 = gathered.GetThreadNodeOutputRecords(1u);
        records_2[0] = item;
        records_2.OutputComplete();
    }
}

static float Twice(float value)
{
    return value * 2.0;
}

[shader("node")]
[NodeLaunch("thread")]
void Leaf(ThreadNodeInputRecord<Item> input)
{
    Item item = input.Get();
    Made made = (Made)0;
    made.Value = Twice(item.Value) * Depth;
    made.Node = 3u;
    Results[item.Number] = made;
}

[shader("node")]
[NodeLaunch("coalescing")]
[numthreads(1, 1, 1)]
void Gather([MaxRecords(4)] GroupNodeInputRecords<Item> items)
{
    uint count = items.Count();
    for (uint i = 0u; i < count; i++)
    {
        Item item = items[i];
        Made made = (Made)0;
        made.Value = item.Value + Offset;
        made.Node = 2u;
        Results[item.Number] = made;
    }
}

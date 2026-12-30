// Tree: HLSL 6.8, written by CS2X from the class Demo.Tree.
// Node: Grow, broadcasting, sends to Grow, Ripen, Tally, Sum (lib_6_8).
// Node: Ripen, thread (lib_6_8).
// Node: Tally, thread (lib_6_8).
// Node: Sum, coalescing (lib_6_8).

struct Branch
{
    uint2 Grid : SV_DispatchGrid;
    uint Depth;
    float Weight;
};

struct Fruit
{
    float3 Color;
    uint Place;
};

Texture2D Bark : register(t0);
SamplerState BarkSampler : register(s0);

float4 Tint;

RWStructuredBuffer<Fruit> Picked : register(u0);
RWTexture2D<float> Counted : register(u1);

[shader("node")]
[NodeLaunch("broadcasting")]
[NodeMaxDispatchGrid(8, 8, 1)]
[numthreads(1, 1, 1)]
[NodeMaxRecursionDepth(4)]
void Grow(DispatchNodeInputRecord<Branch> input, [MaxRecords(1)] [NodeID("Grow")] NodeOutput<Branch> Grow_2, [MaxRecords(1)] [NodeID("Ripen")] NodeOutput<Fruit> fruit, [MaxRecords(1)] [NodeID("Tally")] EmptyNodeOutput Tally_2, [MaxRecords(1)] [NodeID("Sum")] EmptyNodeOutput summed, uint3 thread : SV_DispatchThreadID, uint index : SV_GroupIndex)
{
    Branch branch = input.Get();
    uint left = GetRemainingRecursionLevels();
    if (((left > 0u) && (branch.Depth > 0u)) && Grow_2.IsValid())
    {
        GroupNodeOutputRecords<Branch> next = Grow_2.GetGroupNodeOutputRecords(1u);
        Branch smaller = (Branch)0;
        smaller.Grid = uint2(1u, 1u);
        smaller.Depth = branch.Depth - 1u;
        smaller.Weight = branch.Weight * 0.5;
        next[0] = smaller;
        next.OutputComplete();
    }
    else
    {
        ThreadNodeOutputRecords<Fruit> ripe = fruit.GetThreadNodeOutputRecords(1u);
        Fruit made = (Fruit)0;
        made.Color = Bark.SampleLevel(BarkSampler, float2(0.5, 0.5), 0.0).xyz * branch.Weight;
        made.Place = (thread.x + (thread.y * 8u)) + index;
        ripe[0] = made;
        ripe.OutputComplete();
        Tally_2.ThreadIncrementOutputCount(1u);
        if (summed.IsValid())
        {
            summed.GroupIncrementOutputCount(1u);
        }
    }
}

[shader("node")]
[NodeLaunch("thread")]
void Ripen(ThreadNodeInputRecord<Fruit> input)
{
    Fruit fruit = input.Get();
    fruit.Color = fruit.Color * Tint.xyz;
    Picked[fruit.Place] = fruit;
}

[shader("node")]
[NodeLaunch("thread")]
void Tally()
{
    Counted[uint2(0u, 0u)] = Tint.w;
}

[shader("node")]
[NodeLaunch("coalescing")]
[numthreads(2, 1, 1)]
void Sum([MaxRecords(8)] EmptyNodeInput given, uint3 thread : SV_GroupThreadID, uint index : SV_GroupIndex)
{
    Counted[uint2(1u + thread.x, index)] = (float)(given.Count());
}

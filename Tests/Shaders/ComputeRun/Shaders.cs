using CS2X;

namespace Demo
{
    /// <summary>An element with a value of every size, so that it lies differently in each graphics API.</summary>
    public struct Item
    {
        public Float3 Position;
        public float Weight;
        public Float2 Offset;
        public uint Id;
    }

    [ConstantBuffer]
    public struct Settings
    {
        public Float4 Scale;
        public Int2 Shift;
        public float Bias;
    }

    /// <summary>
    /// The compute function the tests run on a device of each graphics API (ShaderDeviceTests,
    /// MetalDeviceTests). A group is four threads by two, and the tests run two groups by two:
    /// 32 threads, each with an element of the buffers and a texel of the textures of its own.
    ///
    /// Everything a thread writes is a sum in which each value it was given has a weight of its
    /// own, and the values are small multiples of 1/8: a sum is exact, and a value that was
    /// read from the wrong place is another number. The tests compute the same sums.
    /// </summary>
    [ShaderEmit]
    public class Run : Shader
    {
        public Settings Set;
        public float Gain = 0.5f;
        public Float3 Add;

        public StructuredBuffer<Item> Items;
        public RWStructuredBuffer<float> Sums;
        public RWStructuredBuffer<Item> Moved;

        public Texture2D Source;
        public RWTexture2D<float> Heights;
        public RWTexture2D<Float4> Colors;
        public RWTexture2D<uint> Counts;

        [Compute(4, 2, 1)]
        public void Main([DispatchThreadId] UInt3 thread, [GroupThreadId] UInt3 inGroup, [GroupId] UInt3 group, [GroupIndex] uint index)
        {
            uint at = (thread.Y * 8u) + thread.X;
            Item item = Items[at];
            Sums[at] = item.Position.X + (item.Position.Y * 2f) + (item.Position.Z * 4f) + (item.Weight * 8f) + (item.Offset.X * 16f) + (item.Offset.Y * 32f) + (Gain * (float)item.Id);

            Item moved = item;
            moved.Position = (item.Position * Set.Scale.XYZ) + Add;
            moved.Weight = Set.Bias + Set.Scale.W;
            moved.Offset = item.Offset + new Float2((float)Set.Shift.X, (float)Set.Shift.Y);
            moved.Id = item.Id + (index * 64u) + (group.X * 1024u) + (group.Y * 2048u) + (inGroup.X * 4096u) + (inGroup.Y * 32768u);
            Moved[at] = moved;

            UInt2 place = thread.XY;
            Float4 texel = Source.Load(new Int3((int)thread.X, (int)thread.Y, 0));
            Heights[place] = texel.X + (texel.Y * 2f) + (texel.Z * 4f) + Gain;
            Colors[place] = new Float4(texel.XYZ * Set.Scale.XYZ, item.Weight);
            Counts[place] = Counts[place] + at + 1u;
        }
    }
}

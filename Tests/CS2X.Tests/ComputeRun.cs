using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// What the tests give the compute function of Tests/Shaders/ComputeRun on a device, and what
/// it has to have written (<see cref="ShaderDeviceTests"/>, <see cref="MetalDeviceTests"/>).
///
/// The function runs as two groups by two, of four threads by two each: 32 threads, the thread
/// at (x, y) with the element 8y + x of the buffers and the texel (x, y) of the textures.
/// Everything here is computed from the C# of the shader alone, never copied from what a device
/// wrote. A buffer is filled and read by the stride and the offsets of the metadata, as a
/// program does it, so an element that lies elsewhere than the metadata says is another number.
/// </summary>
internal static class ComputeRun
{
    public const string Project = "ComputeRun";
    public const string Shader = "Run";
    public const int Width = 8;
    public const int Height = 4;
    public const int Count = Width * Height;

    private static readonly float[] Scale = { 2f, 0.5f, 4f, 0.25f };
    private static readonly int[] Shift = { 3, -2 };
    private const float Bias = 1.5f;
    private static readonly float[] Add = { 0.125f, 0.25f, 0.5f };

    /// <summary>The value the class gives the constant Gain, which no test sets: it reaches the function only as the default value of the metadata.</summary>
    private const float Gain = 0.5f;

    // An element of Items, each value a small multiple of 1/8.
    private static float[] Position(int i) => new[] { (i % 5) * 0.125f, (i % 3) * 0.25f, (i % 7) * 0.5f };
    private static float Weight(int i) => ((i % 4) + 1) * 0.125f;
    private static float[] Offset(int i) => new[] { (i % 2) * 0.5f, (i % 6) * 0.25f };
    private static uint Id(int i) => (uint)(((i * 7) + 3) % 64);

    /// <summary>A texel of Source, each number 0 or 1.</summary>
    private static float[] Texel(int x, int y) => new[] { x % 2 == 0 ? 1f : 0f, y % 2 == 0 ? 1f : 0f, (x + y) % 3 == 0 ? 1f : 0f };

    /// <summary>What a texel of Counts holds before the function adds to it.</summary>
    private static uint Before(int i) => (uint)(100 + (3 * i));

    private static byte[] Bytes(params float[] values)
    {
        var bytes = new byte[values.Length * 4];
        Buffer.BlockCopy(values, 0, bytes, 0, bytes.Length);
        return bytes;
    }

    private static ShaderBufferInfo BufferOf(ShaderMetadata metadata, string name)
    {
        int index = metadata.FindBuffer(name);
        Assert.True(index >= 0, "The metadata has no buffer '" + name + "'.");
        return metadata.Buffers[index];
    }

    private static int OffsetOf(ShaderBufferInfo buffer, string field)
    {
        return Assert.Single(buffer.Fields, each => each.Name == field).Offset;
    }

    /// <summary>What the function is given, with the buffers laid out as the metadata of the shader says.</summary>
    public static ShaderDevices.ComputeScene Scene(ShaderMetadata metadata)
    {
        var scene = new ShaderDevices.ComputeScene { Width = Width, Height = Height, GroupsX = 2, GroupsY = 2, GroupsZ = 1 };
        scene.Constants["Scale"] = Bytes(Scale);
        scene.Constants["Shift"] = Shift.SelectMany(BitConverter.GetBytes).ToArray();
        scene.Constants["Bias"] = Bytes(Bias);
        scene.Constants["Add"] = Bytes(Add);

        ShaderBufferInfo items = BufferOf(metadata, "Items");
        var elements = new byte[items.Stride * Count];
        for (int i = 0; i < Count; i++)
        {
            Bytes(Position(i)).CopyTo(elements, (i * items.Stride) + OffsetOf(items, "Position"));
            Bytes(Weight(i)).CopyTo(elements, (i * items.Stride) + OffsetOf(items, "Weight"));
            Bytes(Offset(i)).CopyTo(elements, (i * items.Stride) + OffsetOf(items, "Offset"));
            BitConverter.GetBytes(Id(i)).CopyTo(elements, (i * items.Stride) + OffsetOf(items, "Id"));
        }
        scene.Buffers["Items"] = elements;

        // What the function writes starts as something it never writes: -1 in every sum, and 0xEE in every byte of the other buffer.
        scene.Buffers["Sums"] = Bytes(Enumerable.Repeat(-1f, Count).ToArray());
        Assert.Equal(4, BufferOf(metadata, "Sums").Stride);
        scene.Buffers["Moved"] = Enumerable.Repeat((byte)0xEE, BufferOf(metadata, "Moved").Stride * Count).ToArray();

        var source = new byte[Count * 4];
        var counts = new byte[Count * 4];
        for (int i = 0; i < Count; i++)
        {
            float[] texel = Texel(i % Width, i / Width);
            for (int channel = 0; channel < 3; channel++) source[(i * 4) + channel] = (byte)(texel[channel] * 255f);
            source[(i * 4) + 3] = 255;
            BitConverter.GetBytes(Before(i)).CopyTo(counts, i * 4);
        }
        scene.Textures["Source"] = source;
        scene.Textures["Heights"] = Bytes(Enumerable.Repeat(-1f, Count).ToArray());
        scene.Textures["Colors"] = Bytes(Enumerable.Repeat(-1f, Count * 4).ToArray());
        scene.Textures["Counts"] = counts;
        return scene;
    }

    /// <summary>Compares what the function wrote with what the C# of the shader says each thread writes.</summary>
    public static void Check(ShaderMetadata metadata, IReadOnlyDictionary<string, byte[]> written, string where)
    {
        var wrong = new List<string>();
        void Same(string what, float expected, float actual)
        {
            if (expected != actual) wrong.Add($"{what} is {actual:R}, expected {expected:R}");
        }
        void SameNumber(string what, uint expected, uint actual)
        {
            if (expected != actual) wrong.Add($"{what} is {actual}, expected {expected}");
        }

        foreach (string name in new[] { "Sums", "Moved", "Heights", "Colors", "Counts" }) Assert.True(written.ContainsKey(name), "Nothing was read back of '" + name + "' (" + where + ").");
        ShaderBufferInfo moved = BufferOf(metadata, "Moved");
        Assert.Equal(Count * 4, written["Sums"].Length);
        Assert.Equal(Count * moved.Stride, written["Moved"].Length);
        Assert.Equal(Count * 4, written["Heights"].Length);
        Assert.Equal(Count * 16, written["Colors"].Length);
        Assert.Equal(Count * 4, written["Counts"].Length);

        for (int i = 0; i < Count; i++)
        {
            int x = i % Width, y = i / Width;
            float[] position = Position(i);
            float[] offset = Offset(i);
            float[] texel = Texel(x, y);

            Same($"Sums[{i}]", position[0] + (position[1] * 2f) + (position[2] * 4f) + (Weight(i) * 8f) + (offset[0] * 16f) + (offset[1] * 32f) + (Gain * Id(i)), BitConverter.ToSingle(written["Sums"], i * 4));

            int element = i * moved.Stride;
            for (int axis = 0; axis < 3; axis++)
            {
                Same($"Moved[{i}].Position[{axis}]", (position[axis] * Scale[axis]) + Add[axis], BitConverter.ToSingle(written["Moved"], element + OffsetOf(moved, "Position") + (axis * 4)));
            }
            Same($"Moved[{i}].Weight", Bias + Scale[3], BitConverter.ToSingle(written["Moved"], element + OffsetOf(moved, "Weight")));
            for (int axis = 0; axis < 2; axis++)
            {
                Same($"Moved[{i}].Offset[{axis}]", offset[axis] + Shift[axis], BitConverter.ToSingle(written["Moved"], element + OffsetOf(moved, "Offset") + (axis * 4)));
            }

            // The thread (x, y) is thread (x % 4, y % 2) of the group (x / 4, y / 2), and the number 4(y % 2) + (x % 4) in it.
            uint inX = (uint)(x % 4), inY = (uint)(y % 2), groupX = (uint)(x / 4), groupY = (uint)(y / 2);
            uint index = (inY * 4u) + inX;
            SameNumber($"Moved[{i}].Id", Id(i) + (index * 64u) + (groupX * 1024u) + (groupY * 2048u) + (inX * 4096u) + (inY * 32768u), BitConverter.ToUInt32(written["Moved"], element + OffsetOf(moved, "Id")));

            Same($"Heights[{x}, {y}]", texel[0] + (texel[1] * 2f) + (texel[2] * 4f) + Gain, BitConverter.ToSingle(written["Heights"], i * 4));
            for (int channel = 0; channel < 3; channel++) Same($"Colors[{x}, {y}][{channel}]", texel[channel] * Scale[channel], BitConverter.ToSingle(written["Colors"], (i * 16) + (channel * 4)));
            Same($"Colors[{x}, {y}][3]", Weight(i), BitConverter.ToSingle(written["Colors"], (i * 16) + 12));
            SameNumber($"Counts[{x}, {y}]", Before(i) + (uint)i + 1u, BitConverter.ToUInt32(written["Counts"], i * 4));
        }
        Assert.True(wrong.Count == 0, $"{wrong.Count} values the compute function wrote are wrong ({where}):\n{string.Join("\n", wrong.Take(24))}");
    }
}

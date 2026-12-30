using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// What the tests send the work graph of Tests/Shaders/WorkGraphRun on a device, and what its
/// nodes have to have written (<see cref="ShaderDeviceTests"/>).
///
/// A program sends the node Entry two records. Sixteen threads run for each, every one
/// with a place of its own (0 to 15), and each sends one record on: an even place to the
/// node Leaf, which sends the record to itself as many times as the record says and then
/// writes, an odd place to the node Gather, which is given several records a run, and
/// place 5 also a record without a value to the node Mark. What is made of a record is
/// written into the element of its number, so nothing depends on the order the nodes run in.
///
/// Every element is computed here from the C# of the shader. Nothing is copied from what a
/// device wrote. The values are small multiples of 1/8, so every sum is exact.
/// </summary>
internal static class WorkGraphRun
{
    public const string Project = "WorkGraphRun";
    public const string Shader = "Run";

    /// <summary>The threads that run for one record: a grid of 2 groups of 4 by 2 threads.</summary>
    public const int Places = 16;

    /// <summary>A record a program sends the node Entry: the struct Asked of the shader.</summary>
    private sealed record Asked(uint Base, float[] Tint, float Scale);

    private static readonly Asked[] Sent =
    {
        new(0u, new[] { 0.25f, 0.5f, 0.75f }, 0.5f),
        new(16u, new[] { 1f, 2f, 4f }, 0.25f)
    };

    /// <summary>The elements the nodes write: one for each place of each record, and the one of the node Mark behind them (the constant Last of the shader).</summary>
    public const int Count = (2 * Places) + 1;

    private const float Offset = 0.375f;

    /// <summary>How many times in a row the node Leaf may send a record to itself (MaxRecursionDepth of the shader).</summary>
    private const uint Depth = 3;

    /// <summary>
    /// Where the fields of a record lie, which the file of a shader does not say: as the
    /// fields of an element of a buffer of that struct lie in Direct3D, each number at the
    /// next multiple of 4. Base, Tint (three floats) and Scale.
    /// </summary>
    public const int RecordStride = 20;

    private const int BaseAt = 0, TintAt = 4, ScaleAt = 16;

    private static ShaderBufferInfo Results(ShaderMetadata metadata)
    {
        int index = metadata.FindBuffer("Results");
        Assert.True(index >= 0, "The metadata has no buffer 'Results'.");
        return metadata.Buffers[index];
    }

    private static int OffsetOf(ShaderBufferInfo buffer, string field)
    {
        return Assert.Single(buffer.Fields, each => each.Name == field).Offset;
    }

    /// <summary>What the graph is given, with the buffer laid out as the metadata of the shader says.</summary>
    /// <param name="moved">What is added to the scale of each record: with anything but 0 the check has to fail.</param>
    public static ShaderDevices.ComputeScene Given(ShaderMetadata metadata, float moved = 0f)
    {
        var records = new byte[Sent.Length * RecordStride];
        for (int i = 0; i < Sent.Length; i++)
        {
            int at = i * RecordStride;
            BitConverter.GetBytes(Sent[i].Base).CopyTo(records, at + BaseAt);
            for (int part = 0; part < 3; part++) BitConverter.GetBytes(Sent[i].Tint[part]).CopyTo(records, at + TintAt + (part * 4));
            BitConverter.GetBytes(Sent[i].Scale + moved).CopyTo(records, at + ScaleAt);
        }
        var graph = new ShaderDevices.GraphRecords();
        graph.Sent.Add(("Entry", RecordStride, records));
        var scene = new ShaderDevices.ComputeScene { Graph = graph };
        scene.Constants["Offset"] = BitConverter.GetBytes(Offset);

        // What the nodes write starts as something they never write.
        scene.Buffers["Results"] = Enumerable.Repeat((byte)0xEE, Results(metadata).Stride * Count).ToArray();
        return scene;
    }

    /// <summary>What each element holds when the graph has run: what the nodes of the shader make of each place of each record.</summary>
    private static (float Value, uint Node)[] Expected()
    {
        var expected = new (float Value, uint Node)[Count];
        foreach (Asked asked in Sent)
        {
            for (uint place = 0; place < Places; place++)
            {
                // Entry.
                uint number = asked.Base + place;
                uint steps = (place >> 1) & 3u;
                if ((place & 1u) == 0u)
                {
                    // Leaf: the record goes to the node again for each of its steps, and a node that was reached that way may send on one time less.
                    float value = (place * asked.Scale) + asked.Tint[0];
                    for (uint step = 0; step < steps; step++) value += 0.5f;
                    expected[number] = ((value * 2f) + Offset, 10u + (Depth - steps));
                }
                else
                {
                    // Gather.
                    float value = (place * asked.Scale) + asked.Tint[1] + asked.Tint[2];
                    expected[number] = ((value * 0.5f) + Offset, 2u + steps);
                }
            }
        }
        // Mark.
        expected[Count - 1] = (Offset * 4f, 7u);
        return expected;
    }

    /// <summary>How many records go to each node, which a test names to see that every node runs: to Leaf from Entry, to Leaf from itself, to Gather, and to Mark.</summary>
    public static (int Leaf, int Again, int Gather, int Mark) Kinds
    {
        get
        {
            int leaf = 0, again = 0, gather = 0;
            for (uint place = 0; place < Places; place++)
            {
                if ((place & 1u) != 0u) gather += Sent.Length;
                else
                {
                    leaf += Sent.Length;
                    again += Sent.Length * (int)((place >> 1) & 3u);
                }
            }
            return (leaf, again, gather, Sent.Length);
        }
    }

    /// <summary>Compares what the nodes wrote with what is computed. Null where all is as computed, else what is wrong.</summary>
    public static string? Wrong(ShaderMetadata metadata, IReadOnlyDictionary<string, byte[]> written, string where)
    {
        Assert.True(written.ContainsKey("Results"), "Nothing was read back of 'Results' (" + where + ").");
        ShaderBufferInfo results = Results(metadata);
        byte[] bytes = written["Results"];
        Assert.Equal(Count * results.Stride, bytes.Length);
        Assert.Equal(new[] { "Value", "Node" }, results.Fields.Select(field => field.Name));

        (float Value, uint Node)[] expected = Expected();
        var wrong = new List<string>();
        for (int i = 0; i < Count; i++)
        {
            float value = BitConverter.ToSingle(bytes, (i * results.Stride) + OffsetOf(results, "Value"));
            uint node = BitConverter.ToUInt32(bytes, (i * results.Stride) + OffsetOf(results, "Node"));
            if (value != expected[i].Value) wrong.Add($"Results[{i}].Value is {value:R}, expected {expected[i].Value:R}");
            if (node != expected[i].Node) wrong.Add($"Results[{i}].Node is {node}, expected {expected[i].Node}");
        }
        return wrong.Count == 0 ? null : $"{wrong.Count} values the nodes wrote are wrong ({where}):\n{string.Join("\n", wrong.Take(40))}";
    }

    public static void Check(ShaderMetadata metadata, IReadOnlyDictionary<string, byte[]> written, string where)
    {
        string? wrong = Wrong(metadata, written, where);
        Assert.True(wrong == null, wrong);
    }
}

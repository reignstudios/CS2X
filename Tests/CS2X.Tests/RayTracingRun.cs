using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// What the tests give the stages of ray tracing of Tests/Shaders/RayTracingRun on a device,
/// and what they have to have written (<see cref="ShaderDeviceTests"/>).
///
/// The rays and the scene are those of <see cref="RayQueryRun"/>: 32 rays through five
/// instances of triangles and boxes. Here a pipeline of ray tracing traces them: each run of
/// the ray generation function traces the ray of its place in a grid of 8 by 4, and the
/// functions that run for the ray say what they are told. A triangle has the hit group
/// "Triangles", whose any hit function decides on a triangle that is not opaque as the
/// function of the ray query does, and a box the hit group "Balls", whose intersection
/// function is the ball of the ray query; a ray that hits nothing has one of two miss
/// functions, by its number; and a callable function computes with the distance.
///
/// What each ray has to find is computed here: where the ray goes is what
/// <see cref="RayQueryRun.Trace"/> computes from the geometry, and what each function of the
/// shader makes of it is what the C# of the shader says. Nothing is copied from what a device
/// wrote.
/// </summary>
internal static class RayTracingRun
{
    public const string Project = "RayTracingRun";
    public const string Shader = "Trace";

    /// <summary>The grid of the runs of the ray generation function: a run traces the ray of the number x + y * Width.</summary>
    public const int Width = 8;
    public const int Height = 4;
    public const int Count = Width * Height;

    /// <summary>What a triangle is hit on (HitKindTriangleFrontFace, HitKindTriangleBackFace), and the number the intersection function of the shader reports.</summary>
    private const uint FrontFace = 254, BackFace = 255, BallKind = 7;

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

    /// <summary>
    /// The scene of the ray query run, with the places of the hit groups: the hit table is
    /// Triangles, Triangles, Balls, a geometry adds its number in its structure (the shader
    /// traces with the factor 1), and an instance of a box begins at the third record.
    /// </summary>
    private static ShaderDevices.RayScene Scene(float moved)
    {
        ShaderDevices.RayScene scene = RayQueryRun.Scene();
        for (int i = 0; i < scene.Instances.Count; i++)
        {
            ShaderDevices.RayScene.Instance instance = scene.Instances[i];
            bool boxes = scene.Geometries.First(each => each.Structure == instance.Structure).Boxes;
            float[] matrix = (float[])instance.Matrix.Clone();
            matrix[3] += moved;
            scene.Instances[i] = instance with { Matrix = matrix, HitOffset = boxes ? 2 : 0 };
        }
        return scene;
    }

    /// <summary>What the functions are given, with the buffers laid out as the metadata of the shader says.</summary>
    /// <param name="moved">How far the instances are moved along x from where <see cref="Wrong"/> expects them: with anything but 0 the check has to fail.</param>
    public static ShaderDevices.ComputeScene Given(ShaderMetadata metadata, float moved = 0f)
    {
        var tables = new ShaderDevices.RayTables { RayGeneration = "Start", Width = Width, Height = Height, Depth = 1, Recursion = 1 };
        tables.Misses.AddRange(new[] { "Nothing", "NothingEither" });
        tables.Hits.AddRange(new[] { "Triangles", "Triangles", "Balls" });
        tables.Callables.Add("Twice");
        var scene = new ShaderDevices.ComputeScene { Rays = Scene(moved), Tables = tables };
        scene.Constants["Limit"] = Bytes(RayQueryRun.Limit);
        scene.Constants["Radius"] = Bytes(RayQueryRun.Radius);

        ShaderBufferInfo rays = BufferOf(metadata, "Rays");
        var elements = new byte[rays.Stride * Count];
        Assert.Equal(Count, RayQueryRun.Rays.Length);
        for (int i = 0; i < Count; i++)
        {
            RayQueryRun.Ray ray = RayQueryRun.Rays[i];
            int at = i * rays.Stride;
            Bytes(ray.Origin.Select(each => (float)each).ToArray()).CopyTo(elements, at + OffsetOf(rays, "Origin"));
            Bytes((float)ray.Near).CopyTo(elements, at + OffsetOf(rays, "Near"));
            Bytes(ray.Direction.Select(each => (float)each).ToArray()).CopyTo(elements, at + OffsetOf(rays, "Direction"));
            Bytes((float)ray.Far).CopyTo(elements, at + OffsetOf(rays, "Far"));
            BitConverter.GetBytes(ray.Flags).CopyTo(elements, at + OffsetOf(rays, "Flags"));
            BitConverter.GetBytes(ray.Mask).CopyTo(elements, at + OffsetOf(rays, "Mask"));
        }
        scene.Buffers["Rays"] = elements;

        // What the function writes starts as something it never writes.
        scene.Buffers["Hits"] = Enumerable.Repeat((byte)0xEE, BufferOf(metadata, "Hits").Stride * Count).ToArray();
        return scene;
    }

    /// <summary>
    /// What the stages write for the ray of a number: where the ray goes is the ray query's
    /// to say, and the rest is what the functions of the shader do.
    /// </summary>
    /// <param name="geometries">True where the build has the number of a geometry (GeometryIndex: GLSL, and HLSL from 6.5 on); the shader writes 0 otherwise.</param>
    private static (Dictionary<string, uint> Numbers, Dictionary<string, double[]> Values) Expected(int number, bool geometries)
    {
        RayQueryRun.Ray ray = RayQueryRun.Rays[number];
        RayQueryRun.Found traced = RayQueryRun.Trace(ray, RayQueryRun.Scene(), number);
        uint status = traced.Numbers.GetValueOrDefault("Status");
        var numbers = new Dictionary<string, uint>(StringComparer.Ordinal);
        var values = new Dictionary<string, double[]>(StringComparer.Ordinal);

        // Every function of a ray is told the ray as it was traced.
        numbers["Status"] = status;
        numbers["Flags"] = ray.Flags;
        values["WorldOrigin"] = ray.Origin;
        values["WorldDirection"] = ray.Direction;
        values["Near"] = new[] { ray.Near };
        double distance;
        if (status == 0)
        {
            // A miss function: the one of the number of the ray, and the distance is the far end of the ray.
            numbers["Missed"] = 1u + ((uint)number & 1u);
            distance = ray.Far;
        }
        else
        {
            // A closest hit function, of the triangles or of the balls.
            distance = traced.Values["Distance"][0];
            numbers["Instance"] = traced.Numbers["Instance"];
            numbers["Id"] = traced.Numbers["Id"];
            numbers["Geometry"] = geometries ? traced.Numbers["Geometry"] : 0u;
            numbers["Primitive"] = traced.Numbers["Primitive"];
            double[] origin = traced.Values["ObjectOrigin"], direction = traced.Values["ObjectDirection"];
            values["ObjectOrigin"] = origin;
            values["ObjectDirection"] = direction;
            values["Place"] = traced.Values["Place"];
            values["Back"] = traced.Values["Back"];
            if (status == 1)
            {
                numbers["Kind"] = traced.Numbers["Front"] != 0 ? FrontFace : BackFace;
                values["Weights"] = traced.Values["Weights"];
            }
            else
            {
                // What the intersection function reports: its number, and the place of the hit in the instance.
                numbers["Kind"] = BallKind;
                values["Weights"] = new[] { origin[0] + (direction[0] * distance), origin[1] + (direction[1] * distance) };
            }
        }
        values["Distance"] = new[] { distance };

        // The ray generation function: its place in the grid, and what the callable function made of the distance.
        values["Scaled"] = new[] { (distance * 2.0) + RayQueryRun.Limit };
        numbers["Grid.X"] = Width;
        numbers["Grid.Y"] = Height;
        numbers["Grid.Z"] = 1;
        numbers["Run.X"] = (uint)(number % Width);
        numbers["Run.Y"] = (uint)(number / Width);
        numbers["Run.Z"] = 0;
        return (numbers, values);
    }

    private static readonly string[] NumberFields = { "Status", "Missed", "Instance", "Id", "Geometry", "Primitive", "Kind", "Flags" };

    private static readonly (string Name, int Count)[] VectorNumbers = { ("Grid", 3), ("Run", 3) };

    private static readonly (string Name, int Count)[] ValueFields =
    {
        ("Distance", 1), ("Weights", 2), ("ObjectOrigin", 3), ("ObjectDirection", 3), ("Place", 3), ("Back", 3), ("WorldOrigin", 3), ("WorldDirection", 3), ("Near", 1), ("Scaled", 1)
    };

    /// <summary>How many of the rays hit a triangle, how many a ball and how many nothing, which a test names to see that every kind of function runs.</summary>
    public static (int Triangles, int Balls, int Misses) Kinds
    {
        get
        {
            uint[] status = Enumerable.Range(0, Count).Select(number => Expected(number, true).Numbers["Status"]).ToArray();
            return (status.Count(each => each == 1), status.Count(each => each == 2), status.Count(each => each == 0));
        }
    }

    /// <summary>Compares what the ray generation function wrote with what each ray finds in the scene. Null where all is as computed, else what is wrong.</summary>
    public static string? Wrong(ShaderMetadata metadata, IReadOnlyDictionary<string, byte[]> written, string where)
    {
        Assert.True(written.ContainsKey("Hits"), "Nothing was read back of 'Hits' (" + where + ").");
        ShaderBufferInfo hits = BufferOf(metadata, "Hits");
        byte[] bytes = written["Hits"];
        Assert.Equal(Count * hits.Stride, bytes.Length);
        Assert.Equal(NumberFields.Length + VectorNumbers.Length + ValueFields.Length, hits.Fields.Length);

        // GLSL has the number of a geometry always, and HLSL from 6.5 on.
        string[] version = metadata.LanguageVersion.Split('.');
        bool geometries = metadata.Language != "hlsl" || int.Parse(version[0]) > 6 || int.Parse(version[1]) >= 5;

        var wrong = new List<string>();
        for (int i = 0; i < Count; i++)
        {
            (Dictionary<string, uint> numbers, Dictionary<string, double[]> values) = Expected(i, geometries);
            int element = i * hits.Stride;
            foreach (string field in NumberFields)
            {
                uint actual = BitConverter.ToUInt32(bytes, element + OffsetOf(hits, field));
                uint wanted = numbers.GetValueOrDefault(field);
                if (actual != wanted) wrong.Add($"Hits[{i}].{field} is {actual}, expected {wanted}");
            }
            foreach ((string field, int count) in VectorNumbers)
            {
                for (int part = 0; part < count; part++)
                {
                    uint actual = BitConverter.ToUInt32(bytes, element + OffsetOf(hits, field) + (part * 4));
                    uint wanted = numbers[field + "." + "XYZ"[part]];
                    if (actual != wanted) wrong.Add($"Hits[{i}].{field}[{part}] is {actual}, expected {wanted}");
                }
            }
            foreach ((string field, int count) in ValueFields)
            {
                double[] wanted = values.TryGetValue(field, out double[]? computed) ? computed : new double[count];
                for (int part = 0; part < count; part++)
                {
                    float actual = BitConverter.ToSingle(bytes, element + OffsetOf(hits, field) + (part * 4));
                    if (!(Math.Abs(actual - wanted[part]) < RayQueryRun.Tolerance)) wrong.Add($"Hits[{i}].{field}[{part}] is {actual:R}, expected {wanted[part]:R}");
                }
            }
        }
        return wrong.Count == 0 ? null : $"{wrong.Count} values the functions wrote are wrong ({where}):\n{string.Join("\n", wrong.Take(40))}";
    }

    public static void Check(ShaderMetadata metadata, IReadOnlyDictionary<string, byte[]> written, string where)
    {
        string? wrong = Wrong(metadata, written, where);
        Assert.True(wrong == null, wrong);
    }
}

using CS2X.Shaders;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// What the tests give the compute function of Tests/Shaders/RayQueryRun on a device, and what
/// it has to have written (<see cref="ShaderDeviceTests"/>, <see cref="MetalDeviceTests"/>).
///
/// The function traces 32 rays, one for each thread, through a scene of five instances: two of
/// a structure of opaque triangles (one of them twice as large), one of a triangle that is not
/// opaque, and two of a box the shader takes for a ball, one opaque and one not. Each ray
/// asks for something else: what is hit and where, a triangle from behind, the masks, the
/// ends of the ray, and every flag.
///
/// What each ray has to find is computed here, by tracing the same rays through the same
/// scene with the rules of a ray query as the documents of the core library state them, and
/// by what the C# of the shader does where the query stops. Nothing is copied from what a
/// device wrote. The numbers are small multiples of 1/8, so what a device computes is what
/// is computed here but for the last digits, and two numbers are the same when they differ by
/// less than <see cref="Tolerance"/>.
/// </summary>
internal static class RayQueryRun
{
    public const string Project = "RayQueryRun";
    public const string Shader = "Trace";
    public const int Count = 32;

    /// <summary>The threads of a group, as the shader says, and the groups that run.</summary>
    public const int GroupSize = 4;
    public const int Groups = Count / GroupSize;

    internal const float Limit = 0.375f;
    internal const float Radius = 0.625f;
    internal const double Tolerance = 1.0 / 1024.0;

    // The flags of a ray, with the numbers the core library gives them.
    private const uint ForceOpaque = 1, ForceNonOpaque = 2, AcceptFirstHit = 4, CullBack = 16, CullFront = 32, CullOpaque = 64, CullNonOpaque = 128;

    internal sealed record Ray(double[] Origin, double[] Direction, double Near, double Far, uint Flags, uint Mask);

    private static Ray Along(double x, double y, uint flags = 0, uint mask = 0xFF, double near = 0, double far = 100)
    {
        return new Ray(new[] { x, y, 0.0 }, new[] { 0.0, 0.0, 1.0 }, near, far, flags, mask);
    }

    /// <summary>
    /// The rays. The instances lie eight units in front of them, each in a row of its own:
    /// the triangles at y 0 to 4, the triangle that is not opaque at y 8 to 12, the ball at
    /// y 16, the triangles twice as large at y 24 to 32, and the opaque ball at y 40.
    /// </summary>
    internal static readonly Ray[] Rays =
    {
        // The triangles: the first geometry, the second, and its second triangle, which is seen from behind.
        Along(1, 1),
        Along(9, 2),
        Along(17, 2),
        Along(17, 2, CullBack),
        Along(1, 1, CullFront),
        Along(17, 2, CullFront),
        // The first triangle from the other side.
        new Ray(new[] { 1.0, 1.0, 16.0 }, new[] { 0.0, 0.0, -1.0 }, 0, 100, 0, 0xFF),
        // A mask no bit of which the instance has, a ray that ends before the triangle, and one that begins behind it.
        Along(1, 1, mask: 0x02),
        Along(1, 1, far: 4),
        Along(1, 1, near: 12),
        Along(1, 1, AcceptFirstHit),
        Along(1, 1, CullOpaque),
        // Opaque triangles that the ray takes for ones that are not: the function takes the first and leaves the second.
        Along(1, 1, ForceNonOpaque),
        Along(9, 2, ForceNonOpaque),
        // The triangle that is not opaque: taken, left, and taken without a word where the ray says all is opaque.
        Along(1, 9),
        Along(0.5, 10.5),
        Along(0.5, 10.5, ForceOpaque),
        Along(1, 9, CullNonOpaque),
        Along(1, 9, CullOpaque),
        // The ball: hit, missed inside its box, and left out.
        Along(0.375, 16),
        Along(0.875, 16),
        Along(0.375, 16, CullNonOpaque),
        // The opaque ball.
        Along(0.375, 40),
        Along(0.375, 40, CullOpaque),
        Along(0.375, 16, ForceOpaque),
        // The instance that is twice as large, a direction that is longer than 1, and one that is not along an axis.
        Along(2, 26),
        new Ray(new[] { 1.0, 1.0, 0.0 }, new[] { 0.0, 0.0, 2.0 }, 0, 100, 0, 0xFF),
        new Ray(new[] { 1.0, 1.0, 0.0 }, new[] { 0.125, 0.25, 2.0 }, 0, 100, 0, 0xFF),
        // Nothing there.
        Along(100, 100),
        // A mask of which the instance has a bit, the second geometry of the larger instance, and a triangle the function takes on a ray that ends at the first hit.
        Along(1, 9, mask: 0x02),
        Along(18, 26, mask: 0x0C),
        Along(1, 9, AcceptFirstHit)
    };

    private static float[] Translation(float x, float y, float z, float scale = 1f)
    {
        return new[] { scale, 0f, 0f, x, 0f, scale, 0f, y, 0f, 0f, scale, z };
    }

    /// <summary>The scene, as the program that calls the device builds it.</summary>
    internal static ShaderDevices.RayScene Scene()
    {
        var scene = new ShaderDevices.RayScene();
        // Structure 0: opaque triangles in two geometries. The second triangle of the second geometry turns the other way.
        scene.Geometries.Add(new ShaderDevices.RayScene.Geometry(0, false, true, new float[] { 0, 0, 0, 0, 4, 0, 4, 0, 0 }));
        scene.Geometries.Add(new ShaderDevices.RayScene.Geometry(0, false, true, new float[] { 8, 0, 0, 8, 4, 0, 12, 0, 0, 16, 0, 0, 20, 0, 0, 16, 4, 0 }));
        // Structure 1: a triangle that is not opaque.
        scene.Geometries.Add(new ShaderDevices.RayScene.Geometry(1, false, false, new float[] { 0, 0, 0, 0, 4, 0, 4, 0, 0 }));
        // Structures 2 and 3: a box around the middle, not opaque and opaque.
        scene.Geometries.Add(new ShaderDevices.RayScene.Geometry(2, true, false, new float[] { -1, -1, -1, 1, 1, 1 }));
        scene.Geometries.Add(new ShaderDevices.RayScene.Geometry(3, true, true, new float[] { -1, -1, -1, 1, 1, 1 }));

        scene.Instances.Add(new ShaderDevices.RayScene.Instance(0, 11, 0x01, Translation(0, 0, 8)));
        scene.Instances.Add(new ShaderDevices.RayScene.Instance(1, 22, 0x02, Translation(0, 8, 8)));
        scene.Instances.Add(new ShaderDevices.RayScene.Instance(2, 33, 0x04, Translation(0, 16, 8)));
        scene.Instances.Add(new ShaderDevices.RayScene.Instance(0, 44, 0x08, Translation(0, 24, 8, 2f)));
        scene.Instances.Add(new ShaderDevices.RayScene.Instance(3, 55, 0x10, Translation(0, 40, 8)));
        return scene;
    }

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
    /// <param name="moved">How far the instances are moved along x from where <see cref="Check"/> expects them: with anything but 0 the check has to fail.</param>
    public static ShaderDevices.ComputeScene Given(ShaderMetadata metadata, float moved = 0f)
    {
        ShaderDevices.RayScene traced = Scene();
        if (moved != 0f)
        {
            for (int i = 0; i < traced.Instances.Count; i++)
            {
                float[] matrix = (float[])traced.Instances[i].Matrix.Clone();
                matrix[3] += moved;
                traced.Instances[i] = traced.Instances[i] with { Matrix = matrix };
            }
        }
        var scene = new ShaderDevices.ComputeScene { GroupsX = Groups, GroupsY = 1, GroupsZ = 1, Rays = traced };
        scene.Constants["Limit"] = Bytes(Limit);
        scene.Constants["Radius"] = Bytes(Radius);

        ShaderBufferInfo rays = BufferOf(metadata, "Rays");
        var elements = new byte[rays.Stride * Count];
        Assert.Equal(Count, Rays.Length);
        for (int i = 0; i < Count; i++)
        {
            Ray ray = Rays[i];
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

    // ---------------------------------------------------------------------------------------------
    // The same rays, traced here
    // ---------------------------------------------------------------------------------------------

    /// <summary>What the function writes for one ray: the fields of the struct Found of the shader, each a number or a vector.</summary>
    internal sealed class Found
    {
        public Dictionary<string, double[]> Values { get; } = new(StringComparer.Ordinal);
        public Dictionary<string, uint> Numbers { get; } = new(StringComparer.Ordinal);
    }

    private static double Dot(double[] a, double[] b) => (a[0] * b[0]) + (a[1] * b[1]) + (a[2] * b[2]);

    private static double[] Cross(double[] a, double[] b) => new[] { (a[1] * b[2]) - (a[2] * b[1]), (a[2] * b[0]) - (a[0] * b[2]), (a[0] * b[1]) - (a[1] * b[0]) };

    private static double[] Minus(double[] a, double[] b) => new[] { a[0] - b[0], a[1] - b[1], a[2] - b[2] };

    private static double[] At(double[] origin, double[] direction, double t) => new[] { origin[0] + (direction[0] * t), origin[1] + (direction[1] * t), origin[2] + (direction[2] * t) };

    /// <summary>A place moved by a matrix of three rows of four.</summary>
    private static double[] Moved(double[] matrix, double[] place, double w)
    {
        var moved = new double[3];
        for (int row = 0; row < 3; row++)
        {
            moved[row] = (matrix[row * 4] * place[0]) + (matrix[(row * 4) + 1] * place[1]) + (matrix[(row * 4) + 2] * place[2]) + (matrix[(row * 4) + 3] * w);
        }
        return moved;
    }

    /// <summary>The matrix that undoes a matrix of three rows of four.</summary>
    private static double[] Inverse(double[] m)
    {
        double[] a = { m[0], m[1], m[2] }, b = { m[4], m[5], m[6] }, c = { m[8], m[9], m[10] };
        double[] bc = Cross(b, c), ca = Cross(c, a), ab = Cross(a, b);
        double determinant = Dot(a, bc);
        var inverse = new double[12];
        for (int row = 0; row < 3; row++)
        {
            inverse[row * 4] = bc[row] / determinant;
            inverse[(row * 4) + 1] = ca[row] / determinant;
            inverse[(row * 4) + 2] = ab[row] / determinant;
        }
        for (int row = 0; row < 3; row++)
        {
            inverse[(row * 4) + 3] = -((inverse[row * 4] * m[3]) + (inverse[(row * 4) + 1] * m[7]) + (inverse[(row * 4) + 2] * m[11]));
        }
        return inverse;
    }

    /// <summary>Where the ray of a query meets the ball of the shader, as its function Ball computes it.</summary>
    private static double Ball(double[] origin, double[] direction)
    {
        double a = Dot(direction, direction);
        double b = Dot(origin, direction);
        double c = Dot(origin, origin) - ((double)Radius * Radius);
        double inside = (b * b) - (a * c);
        return inside < 0 ? -1 : (-b - Math.Sqrt(inside)) / a;
    }

    /// <summary>
    /// One ray through the scene. A ray meets every instance whose mask shares a bit with its
    /// own, in the space of the instance. A triangle counts where the ray meets it between its
    /// two ends; it faces the ray where its corners turn clockwise seen from where the ray
    /// starts (the direction and the cross product of its two edges point against each other).
    /// A ray forces everything to be opaque or not, or leaves out what is one of the two: it
    /// has one of those four flags at most, since no graphics API says what two of them do. An
    /// opaque triangle is a hit; anything else stops the query, and the function of the shader
    /// decides.
    /// </summary>
    internal static Found Trace(Ray ray, ShaderDevices.RayScene scene, int number)
    {
        var found = new Found();
        double best = double.PositiveInfinity;
        int opaqueHits = 0, stops = 0;
        for (int index = 0; index < scene.Instances.Count; index++)
        {
            ShaderDevices.RayScene.Instance instance = scene.Instances[index];
            if ((instance.Mask & ray.Mask) == 0) continue;
            double[] matrix = instance.Matrix.Select(each => (double)each).ToArray();
            double[] inverse = Inverse(matrix);
            double[] origin = Moved(inverse, ray.Origin, 1);
            double[] direction = Moved(inverse, ray.Direction, 0);

            int geometryIndex = -1;
            foreach (ShaderDevices.RayScene.Geometry geometry in scene.Geometries)
            {
                if (geometry.Structure != instance.Structure) continue;
                geometryIndex++;
                Assert.True(System.Numerics.BitOperations.PopCount(ray.Flags & (ForceOpaque | ForceNonOpaque | CullOpaque | CullNonOpaque)) <= 1, "Ray " + number + " has two flags of which a ray has one.");
                bool opaque = geometry.Opaque;
                if ((ray.Flags & ForceOpaque) != 0) opaque = true;
                if ((ray.Flags & ForceNonOpaque) != 0) opaque = false;
                if (opaque && (ray.Flags & CullOpaque) != 0) continue;
                if (!opaque && (ray.Flags & CullNonOpaque) != 0) continue;

                int size = geometry.Boxes ? 6 : 9;
                for (int primitive = 0; primitive < geometry.Numbers.Length / size; primitive++)
                {
                    double[] numbers = geometry.Numbers.Skip(primitive * size).Take(size).Select(each => (double)each).ToArray();
                    void Common(string prefix, double distance)
                    {
                        found.Numbers[prefix + "Instance"] = (uint)index;
                        found.Numbers[prefix + "Id"] = (uint)instance.Id;
                        found.Numbers[prefix + "Geometry"] = (uint)geometryIndex;
                        found.Numbers[prefix + "Primitive"] = (uint)primitive;
                        double[] inInstance = At(origin, direction, distance);
                        double[] inScene = Moved(matrix, inInstance, 1);
                        found.Values[prefix == "" ? "ObjectOrigin" : "StoppedOrigin"] = origin;
                        found.Values[prefix == "" ? "ObjectDirection" : "StoppedDirection"] = direction;
                        found.Values[prefix == "" ? "Place" : "StoppedPlace"] = inScene;
                        found.Values[prefix == "" ? "Back" : "StoppedBack"] = Moved(inverse, inScene, 1);
                    }

                    if (geometry.Boxes)
                    {
                        // The box is met where the ray passes between its faces.
                        double enter = ray.Near, leave = ray.Far;
                        for (int axis = 0; axis < 3; axis++)
                        {
                            if (direction[axis] == 0)
                            {
                                if (origin[axis] < numbers[axis] || origin[axis] > numbers[axis + 3]) enter = double.PositiveInfinity;
                                continue;
                            }
                            double low = (numbers[axis] - origin[axis]) / direction[axis], high = (numbers[axis + 3] - origin[axis]) / direction[axis];
                            enter = Math.Max(enter, Math.Min(low, high));
                            leave = Math.Min(leave, Math.Max(low, high));
                        }
                        if (enter > leave) continue;

                        stops++;
                        double at = Ball(origin, direction);
                        found.Numbers["Stopped"] = found.Numbers.GetValueOrDefault("Stopped") | 2u;
                        found.Numbers["StoppedOpen"] = opaque ? 0u : 1u;
                        found.Values["StoppedDistance"] = new[] { at };
                        Common("Stopped", at);
                        if (at >= ray.Near)
                        {
                            best = at;
                            found.Numbers["Status"] = 2;
                            found.Values["Distance"] = new[] { at };
                            Common("", at);
                        }
                        continue;
                    }

                    double[] v0 = numbers.Take(3).ToArray(), edge1 = Minus(numbers.Skip(3).Take(3).ToArray(), v0), edge2 = Minus(numbers.Skip(6).Take(3).ToArray(), v0);
                    double[] normal = Cross(edge1, edge2);
                    double facing = Dot(direction, normal);
                    if (facing == 0) continue;
                    double distance = Dot(Minus(v0, origin), normal) / facing;
                    if (distance <= ray.Near || distance >= ray.Far) continue;
                    double[] offset = Minus(At(origin, direction, distance), v0);
                    // The weights of the second and the third corner.
                    double second = Dot(Cross(offset, edge2), normal) / Dot(normal, normal);
                    double third = Dot(Cross(edge1, offset), normal) / Dot(normal, normal);
                    if (second < 0 || third < 0 || second + third > 1) continue;
                    bool front = facing < 0;
                    if (!front && (ray.Flags & CullBack) != 0) continue;
                    if (front && (ray.Flags & CullFront) != 0) continue;

                    bool taken = opaque;
                    if (!opaque)
                    {
                        stops++;
                        found.Numbers["Stopped"] = found.Numbers.GetValueOrDefault("Stopped") | 1u;
                        found.Values["StoppedDistance"] = new[] { distance };
                        found.Values["StoppedWeights"] = new[] { second, third };
                        found.Numbers["StoppedFront"] = front ? 1u : 0u;
                        Common("Stopped", distance);
                        taken = second <= Limit;
                    }
                    if (opaque) opaqueHits++;
                    if (taken)
                    {
                        best = distance;
                        found.Numbers["Status"] = 1;
                        found.Values["Distance"] = new[] { distance };
                        found.Values["Weights"] = new[] { second, third };
                        found.Numbers["Front"] = front ? 1u : 0u;
                        Common("", distance);
                    }
                }
            }
        }
        // A ray of this test meets one thing at most: with more, which the query stops at first is the device's to choose.
        Assert.True(opaqueHits + stops <= 1, "Ray " + number + " meets more than one thing.");
        Assert.True(double.IsInfinity(best) || best < ray.Far);
        found.Values["WorldOrigin"] = ray.Origin;
        found.Values["WorldDirection"] = ray.Direction;
        found.Values["Near"] = new[] { ray.Near };
        return found;
    }

    private static readonly string[] NumberFields = { "Status", "Stopped", "Instance", "Id", "Geometry", "Primitive", "Front", "StoppedInstance", "StoppedId", "StoppedGeometry", "StoppedPrimitive", "StoppedFront", "StoppedOpen" };

    private static readonly (string Name, int Count)[] ValueFields =
    {
        ("Distance", 1), ("Weights", 2), ("ObjectOrigin", 3), ("ObjectDirection", 3), ("Place", 3), ("Back", 3), ("WorldOrigin", 3), ("WorldDirection", 3), ("Near", 1),
        ("StoppedDistance", 1), ("StoppedWeights", 2), ("StoppedOrigin", 3), ("StoppedDirection", 3), ("StoppedPlace", 3), ("StoppedBack", 3)
    };

    /// <summary>How many of the rays hit something, which a test names to see that the rays are not all misses.</summary>
    public static int Hits => Rays.Select((ray, number) => Trace(ray, Scene(), number)).Count(found => found.Numbers.GetValueOrDefault("Status") != 0);

    /// <summary>Compares what the function wrote with what each ray finds in the scene. Null where all is as computed, else what is wrong.</summary>
    public static string? Wrong(ShaderMetadata metadata, IReadOnlyDictionary<string, byte[]> written, string where)
    {
        Assert.True(written.ContainsKey("Hits"), "Nothing was read back of 'Hits' (" + where + ").");
        ShaderBufferInfo hits = BufferOf(metadata, "Hits");
        byte[] bytes = written["Hits"];
        Assert.Equal(Count * hits.Stride, bytes.Length);
        Assert.Equal(NumberFields.Length + ValueFields.Length, hits.Fields.Length);

        ShaderDevices.RayScene scene = Scene();
        var wrong = new List<string>();
        for (int i = 0; i < Count; i++)
        {
            Found expected = Trace(Rays[i], scene, i);
            int element = i * hits.Stride;
            foreach (string field in NumberFields)
            {
                uint actual = BitConverter.ToUInt32(bytes, element + OffsetOf(hits, field));
                uint wanted = expected.Numbers.GetValueOrDefault(field);
                if (actual != wanted) wrong.Add($"Hits[{i}].{field} is {actual}, expected {wanted}");
            }
            foreach ((string field, int count) in ValueFields)
            {
                double[] wanted = expected.Values.TryGetValue(field, out double[]? computed) ? computed : new double[count];
                for (int part = 0; part < count; part++)
                {
                    float actual = BitConverter.ToSingle(bytes, element + OffsetOf(hits, field) + (part * 4));
                    if (!(Math.Abs(actual - wanted[part]) < Tolerance)) wrong.Add($"Hits[{i}].{field}[{part}] is {actual:R}, expected {wanted[part]:R}");
                }
            }
        }
        return wrong.Count == 0 ? null : $"{wrong.Count} values the function wrote are wrong ({where}):\n{string.Join("\n", wrong.Take(40))}";
    }

    /// <summary>What the rays find, ray by ray, for a person who reads a failure.</summary>
    public static void Check(ShaderMetadata metadata, IReadOnlyDictionary<string, byte[]> written, string where)
    {
        string? wrong = Wrong(metadata, written, where);
        Assert.True(wrong == null, wrong);
    }
}

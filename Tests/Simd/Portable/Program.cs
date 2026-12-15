using System;
using System.Numerics;
using System.Runtime.Intrinsics;

// The vector types as every target has them: Vector<T>, Vector64<T> to Vector512<T>, Vector2,
// Vector3, Vector4, Quaternion and Matrix4x4, in the numbers that are the same everywhere
// (the files of the vector types say which). The C target computes them with SIMD or plain C,
// the other targets in their own language, and the program prints the same on all of them.

public class Holder
{
    public int Before;
    public Vector256<float> Floats;
    public byte Between;
    public Vector512<long> Longs;
    public string Name;
    public Vector64<short> Shorts;
    public Vector128<double> Doubles;
}

public struct Pair
{
    public byte Tag;
    public Vector256<double> Value;
    public byte Other;
    public Vector512<byte> Bytes;
}

public static class Program
{
    private static int[] Ramp(int count, int start)
    {
        int[] values = new int[count];
        for (int i = 0; i < count; i++) values[i] = start + i * 3;
        return values;
    }

    // The halves of a vector are vectors of half the width, and two of those are a vector.
    private static void Halves()
    {
        Console.WriteLine("-- halves");
        Vector512<int> wide = Vector512.Create(Ramp(16, 1));
        Vector256<int> lower = wide.GetLower();
        Vector256<int> upper = wide.GetUpper();
        Console.WriteLine(lower.ToString() + " " + upper.ToString());
        Vector128<int> quarter = upper.GetLower();
        Vector64<int> eighth = quarter.GetUpper();
        Console.WriteLine(quarter.ToString() + " " + eighth.ToString() + " " + lower.GetUpper().GetLower().ToString());
        Console.WriteLine(Vector128.Create(eighth, quarter.GetLower()).ToString());
        Console.WriteLine(Vector256.Create(quarter, quarter + quarter).ToString());
        Console.WriteLine((Vector512.Create(upper, lower) == wide) + " " + (Vector512.Create(lower, upper) == wide));

        Vector256<double> doubles = Vector256.Create(Vector128.Create(1.5), Vector128.Create(-2.5));
        Console.WriteLine(doubles.ToString() + " " + doubles.GetUpper().ToString() + " " + Vector256.Sum(doubles));
        Vector128<byte> bytes = Vector128.Create(Vector64.Create((byte)7), Vector64<byte>.AllBitsSet);
        Console.WriteLine(bytes.ToString() + " " + bytes.GetLower().ToString());
    }

    // Vectors in objects, structs and arrays: the collector must put them where a SIMD
    // register can be loaded from, and keep the references next to them.
    private static void Storage()
    {
        Console.WriteLine("-- storage");
        Holder[] holders = new Holder[40];
        for (int i = 0; i < holders.Length; i++)
        {
            Holder holder = new Holder();
            holder.Before = i;
            holder.Floats = Vector256.Create((float)i) * Vector256.Create(0.5f);
            holder.Between = (byte)i;
            holder.Longs = Vector512.Create((long)i) * Vector512.Create(1000000007L);
            holder.Name = "holder " + i;
            holder.Shorts = Vector64.Create((short)(i * 100));
            holder.Doubles = Vector128.Create(i * 0.125);
            holders[i] = holder;
        }
        GC.Collect();

        Vector256<float> floats = Vector256<float>.Zero;
        Vector512<long> longs = Vector512<long>.Zero;
        Vector64<short> shorts = Vector64<short>.Zero;
        Vector128<double> doubles = Vector128<double>.Zero;
        int names = 0;
        for (int i = 0; i < holders.Length; i++)
        {
            floats += holders[i].Floats;
            longs += holders[i].Longs;
            shorts += holders[i].Shorts;
            doubles += holders[i].Doubles;
            names += holders[i].Name.Length + holders[i].Before + holders[i].Between;
        }
        Console.WriteLine("floats " + floats.ToString());
        Console.WriteLine("longs " + longs.ToString());
        Console.WriteLine("shorts " + shorts.ToString());
        Console.WriteLine("doubles " + doubles.ToString());
        Console.WriteLine("names " + names);

        Vector512<int>[] array = new Vector512<int>[9];
        for (int i = 0; i < array.Length; i++) array[i] = Vector512.Create(i + 1);
        Vector512<int> product = Vector512<int>.One;
        for (int i = 0; i < array.Length; i++) product *= array[i];
        Console.WriteLine("product " + product.ToString());
        Console.WriteLine("default element " + (new Vector256<short>[3])[1].ToString());

        Pair[] pairs = new Pair[5];
        for (int i = 0; i < pairs.Length; i++)
        {
            pairs[i].Tag = (byte)(i + 1);
            pairs[i].Value = Vector256.Create(i * 0.25);
            pairs[i].Other = (byte)(i * 2);
            pairs[i].Bytes = Vector512.Create((byte)(i * 50));
        }
        Vector256<double> total = Vector256<double>.Zero;
        Vector512<byte> bytes = Vector512<byte>.Zero;
        int tags = 0;
        for (int i = 0; i < pairs.Length; i++)
        {
            total += pairs[i].Value;
            bytes += pairs[i].Bytes;
            tags += pairs[i].Tag + pairs[i].Other;
        }
        Console.WriteLine("pairs " + total.ToString() + " " + bytes.GetLower().GetLower().GetLower().ToString());
        Console.WriteLine("tags " + tags);
        Console.WriteLine("default " + default(Vector512<ushort>).GetUpper().ToString() + " " + default(Vector64<float>).ToString());
    }

    // A loop over an array a vector at a time, with each width, and the rest of the array element by element.
    private static void Loop()
    {
        Console.WriteLine("-- loop");
        float[] left = new float[37];
        float[] right = new float[37];
        for (int i = 0; i < left.Length; i++)
        {
            left[i] = i * 0.5f;
            right[i] = 40 - i;
        }

        float[] result = new float[37];
        int index = 0;
        for (; index <= left.Length - Vector512<float>.Count; index += Vector512<float>.Count)
        {
            (Vector512.Create(left, index) * Vector512.Create(right, index) + Vector512.Create(1.0f)).CopyTo(result, index);
        }
        for (; index <= left.Length - Vector256<float>.Count; index += Vector256<float>.Count)
        {
            (Vector256.Create(left, index) * Vector256.Create(right, index) + Vector256.Create(1.0f)).CopyTo(result, index);
        }
        for (; index <= left.Length - Vector128<float>.Count; index += Vector128<float>.Count)
        {
            (Vector128.Create(left, index) * Vector128.Create(right, index) + Vector128.Create(1.0f)).CopyTo(result, index);
        }
        for (; index <= left.Length - Vector64<float>.Count; index += Vector64<float>.Count)
        {
            (Vector64.Create(left, index) * Vector64.Create(right, index) + Vector64.Create(1.0f)).CopyTo(result, index);
        }
        for (; index < left.Length; index++) result[index] = left[index] * right[index] + 1.0f;

        string text = "";
        for (int i = 0; i < result.Length; i++) text = text + (i == 0 ? "" : " ") + result[i];
        Console.WriteLine(text);
    }

    // Vector<T> next to the types of a fixed width, in an object and an array.
    private static void General()
    {
        Console.WriteLine("-- Vector<T>");
        Console.WriteLine("accelerated: " + (Vector<int>.Count * 4 == Vector<long>.Count * 8) + " " + Vector<byte>.Count / Vector<short>.Count);
        Vector<int>[] array = new Vector<int>[6];
        for (int i = 0; i < array.Length; i++) array[i] = new Vector<int>(i + 1) * new Vector<int>(3);
        Vector<int> total = Vector<int>.Zero;
        for (int i = 0; i < array.Length; i++) total += array[i];
        Console.WriteLine("total " + Vector.Sum(total) / Vector<int>.Count + " " + (total == new Vector<int>(63)) + " " + (new Vector<double>[2])[1].Equals(Vector<double>.Zero));

        Vector<float> lanes = Vector.AsVector(new Vector4(1.5f, -2, 3, 4.25f));
        Console.WriteLine(lanes[0] + " " + lanes[3] + " " + Vector.AsVector4(lanes * new Vector<float>(2)));
    }

    private static void Show(string name, Matrix4x4 m)
    {
        Console.WriteLine(name + " =");
        Console.WriteLine("  " + m.M11 + " " + m.M12 + " " + m.M13 + " " + m.M14);
        Console.WriteLine("  " + m.M21 + " " + m.M22 + " " + m.M23 + " " + m.M24);
        Console.WriteLine("  " + m.M31 + " " + m.M32 + " " + m.M33 + " " + m.M34);
        Console.WriteLine("  " + m.M41 + " " + m.M42 + " " + m.M43 + " " + m.M44);
    }

    // The types of System.Numerics with a fixed shape (Tests/Simd/Geometry is the whole of them, with numbers of many digits).
    private static void Geometry()
    {
        Console.WriteLine("-- geometry");
        Vector2 a2 = new Vector2(3, 4);
        Vector2 b2 = new Vector2(-1, 0.5f);
        Console.WriteLine((a2 + b2) + " " + (a2 - b2) + " " + (a2 * b2) + " " + (a2 * 2) + " " + (a2 / 2) + " " + (-a2) + " " + Vector2.Dot(a2, b2) + " " + a2.Length());
        Console.WriteLine(Vector2.Min(a2, b2) + " " + Vector2.Max(a2, b2) + " " + Vector2.Abs(b2) + " " + Vector2.Lerp(a2, b2, 0.25f) + " " + (a2 == b2) + " " + a2.Equals(new Vector2(3, 4)));

        Vector3 a3 = new Vector3(1, 2, 2);
        Vector3 b3 = new Vector3(-4, 0.5f, 8);
        Console.WriteLine((a3 + b3) + " " + (a3 * b3) + " " + (a3 / 2) + " " + Vector3.Dot(a3, b3) + " " + Vector3.Cross(a3, b3) + " " + a3.Length() + " " + a3.LengthSquared());
        Console.WriteLine(Vector3.Min(a3, b3) + " " + Vector3.Max(a3, b3) + " " + Vector3.Lerp(a3, b3, 0.5f) + " " + (a3 != b3));

        Vector4 a = new Vector4(1, 2, 2, 4);
        Vector4 b = new Vector4(-4, 0.5f, 8, 0.25f);
        Console.WriteLine(a + " " + b + " " + new Vector4(7) + " " + new Vector4(a3, 9) + " " + new Vector4(a2, 5, 6) + " " + Vector4.UnitW);
        Console.WriteLine((a + b) + " " + (a - b) + " " + (a * b) + " " + (a * 2) + " " + (2 * a) + " " + (a / b) + " " + (a / 2) + " " + (-a));
        Console.WriteLine(Vector4.Dot(a, b) + " " + a.Length() + " " + a.LengthSquared() + " " + Vector4.DistanceSquared(a, b));
        Console.WriteLine(Vector4.Min(a, b) + " " + Vector4.Max(a, b) + " " + Vector4.Abs(b - a) + " " + Vector4.SquareRoot(new Vector4(4, 9, 0.25f, 16)) + " " + Vector4.Clamp(b, Vector4.Zero, Vector4.One));
        Console.WriteLine((a == b) + " " + (a != b) + " " + a.Equals(new Vector4(1, 2, 2, 4)) + " " + (a.GetHashCode() == new Vector4(1, 2, 2, 4).GetHashCode()));
        Vector4 changed = a;
        changed.X = 9;
        changed.W += 1;
        float[] array = new float[6];
        changed.CopyTo(array, 1);
        Console.WriteLine(changed + " " + a + " " + array[0] + " " + array[1] + " " + array[4] + " " + array[5]);

        Matrix4x4 move = Matrix4x4.CreateTranslation(10, 20, 30) * Matrix4x4.CreateScale(2);
        Show("move", move);
        Show("product", move * new Matrix4x4(1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16));
        Console.WriteLine(Vector4.Transform(a, move) + " " + Vector3.Transform(a3, move) + " " + move.IsIdentity + " " + Matrix4x4.Identity.IsIdentity + " " + (move == Matrix4x4.Identity));

        Quaternion q = new Quaternion(1, 2, 3, 4);
        Quaternion r = new Quaternion(0.5f, -1, 0, 2);
        Console.WriteLine((q + r).ToString() + " " + (q - r).ToString() + " " + (q * r).ToString() + " " + (q * 2).ToString() + " " + (-q).ToString());
        Console.WriteLine(Quaternion.Dot(q, r) + " " + q.LengthSquared() + " " + Quaternion.Conjugate(q).ToString() + " " + Quaternion.Identity.IsIdentity + " " + (q == r));
    }

    public static void Main()
    {
        PortableT.Run();
        Portable64.Run();
        Portable128.Run();
        Portable256.Run();
        Portable512.Run();
        General();
        Halves();
        Storage();
        Loop();
        Geometry();
        Console.WriteLine("done");
    }
}

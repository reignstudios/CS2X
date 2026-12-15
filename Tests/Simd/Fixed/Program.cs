using System;
using System.Runtime.Intrinsics;

// The vector types of a fixed width, Vector64<T> to Vector512<T>: what a program prints must be
// the same whatever the build computes them with (the SIMD level, an instruction set of its own
// for a type, no SIMD at all, strict C89) and with every C compiler.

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

    public static void Main()
    {
        Vectors64.Run();
        Vectors128.Run();
        Vectors256.Run();
        Vectors512.Run();
        Halves();
        Storage();
        Loop();
        Console.WriteLine("done");
    }
}

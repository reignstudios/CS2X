using System;
using System.Numerics;
using System.Runtime.Intrinsics;

// The checks of a build in the native code of the vector types (cs2x --null-checks,
// --bounds-checks, --arithmetic-checks): they raise the exceptions the same checks raise for an
// array and an int. This program fails each of them on purpose, so it is only ever built with
// them (see required-options.txt).

public static class Program
{
    private static int[] None()
    {
        return null;
    }

    // A Vector<T> is as wide as the build makes it (DOCS.md, "Vectors and SIMD"), so everything
    // here is said in terms of its Count and nothing printed depends on it.
    private static void FromArray(string name, int[] values, int index)
    {
        try
        {
            Vector<int> vector = new Vector<int>(values, index);
            Console.WriteLine("from " + name + ": " + vector[0] + " " + (vector[Vector<int>.Count - 1] - Vector<int>.Count));
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("from " + name + ": IndexOutOfRangeException");
        }
        catch (NullReferenceException)
        {
            Console.WriteLine("from " + name + ": NullReferenceException");
        }
    }

    private static void CopyTo(Vector4 vector, float[] values, int index)
    {
        try
        {
            vector.CopyTo(values, index);
            Console.WriteLine("to " + index + ": " + values[index] + " " + values[index + 3]);
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("to " + index + ": IndexOutOfRangeException");
        }
        catch (NullReferenceException)
        {
            Console.WriteLine("to " + index + ": NullReferenceException");
        }
    }

    private static void Element(string name, Vector<short> vector, int index)
    {
        try
        {
            Console.WriteLine("element " + name + ": " + vector[index]);
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("element " + name + ": IndexOutOfRangeException");
        }
    }

    private static void Divide<T>(string name, Vector<T> left, Vector<T> right) where T : struct
    {
        try
        {
            Vector<T> result = left / right;
            Console.WriteLine(name + ": " + result[0] + " " + result[1]);
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine(name + ": DivideByZeroException");
        }
        catch (OverflowException)
        {
            Console.WriteLine(name + ": OverflowException");
        }
    }

    // The vector types of a fixed width have the same checks. One element type of each stands for the ten.

    private static void Create128(int[] values, int index)
    {
        try
        {
            Console.WriteLine("128 from " + index + ": " + Vector128.Create(values, index).ToString());
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("128 from " + index + ": IndexOutOfRangeException");
        }
        catch (NullReferenceException)
        {
            Console.WriteLine("128 from " + index + ": NullReferenceException");
        }
    }

    private static void Create512(double[] values, int index)
    {
        try
        {
            Console.WriteLine("512 from " + index + ": " + Vector512.Create(values, index).ToString());
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("512 from " + index + ": IndexOutOfRangeException");
        }
        catch (NullReferenceException)
        {
            Console.WriteLine("512 from " + index + ": NullReferenceException");
        }
    }

    private static void CopyTo256(Vector256<short> vector, short[] values, int index)
    {
        try
        {
            vector.CopyTo(values, index);
            Console.WriteLine("256 to " + index + ": " + values[index] + " " + values[index + 15]);
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("256 to " + index + ": IndexOutOfRangeException");
        }
        catch (NullReferenceException)
        {
            Console.WriteLine("256 to " + index + ": NullReferenceException");
        }
    }

    private static void Element64(Vector64<byte> vector, int index)
    {
        try
        {
            Console.WriteLine("64 element " + index + ": " + vector.GetElement(index) + " " + vector[index]);
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("64 element " + index + ": IndexOutOfRangeException");
        }
        try
        {
            Console.WriteLine("64 with element " + index + ": " + vector.WithElement(index, (byte)1).ToString());
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("64 with element " + index + ": IndexOutOfRangeException");
        }
    }

    private static void Divide256(string name, Vector256<int> left, Vector256<int> right)
    {
        try
        {
            Console.WriteLine(name + ": " + (left / right).ToString());
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine(name + ": DivideByZeroException");
        }
        catch (OverflowException)
        {
            Console.WriteLine(name + ": OverflowException");
        }
    }

    private static void Divide512(string name, Vector512<long> left, long right)
    {
        try
        {
            Console.WriteLine(name + ": " + (left / right).ToString());
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine(name + ": DivideByZeroException");
        }
        catch (OverflowException)
        {
            Console.WriteLine(name + ": OverflowException");
        }
    }

    private static void Divide64(string name, Vector64<float> left, Vector64<float> right)
    {
        try
        {
            Console.WriteLine(name + ": " + (left / right).ToString());
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine(name + ": DivideByZeroException");
        }
    }

    public static void Main()
    {
        int count = Vector<int>.Count;
        int[] values = new int[count + 2];
        for (int i = 0; i < values.Length; i++) values[i] = i + 1;
        FromArray("the start", values, 0);
        FromArray("the last place", values, 2);
        FromArray("one too far", values, 3);
        FromArray("-1", values, -1);
        FromArray("a short array", new int[count - 1], 0);
        FromArray("no array", None(), 0);
        try
        {
            Console.WriteLine(new Vector<int>(new int[2])[0]);
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("from an array of two: IndexOutOfRangeException");
        }

        Vector4 vector = new Vector4(1, 2, 3, 4);
        CopyTo(vector, new float[6], 0);
        CopyTo(vector, new float[6], 2);
        CopyTo(vector, new float[6], 3);
        CopyTo(vector, new float[6], -1);
        CopyTo(vector, null, 0);

        Vector<short> shorts = new Vector<short>(7);
        Element("first", shorts, 0);
        Element("last", shorts, Vector<short>.Count - 1);
        Element("after the last", shorts, Vector<short>.Count);
        Element("-1", shorts, -1);
        try
        {
            Console.WriteLine(Vector.WithElement(shorts, Vector<short>.Count, (short)1)[0]);
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("with element after the last: IndexOutOfRangeException");
        }

        Divide("int / 2", new Vector<int>(values, 0), new Vector<int>(2));
        Divide("int / 0", new Vector<int>(values, 0), Vector<int>.Zero);
        Divide("int / one 0", new Vector<int>(values, 0), Vector.WithElement(Vector<int>.One, count - 1, 0));
        Divide("int min / -1", new Vector<int>(int.MinValue), new Vector<int>(-1));
        Divide("long min / -1", new Vector<long>(long.MinValue), new Vector<long>(-1));
        Divide("sbyte min / -1", new Vector<sbyte>(-128), new Vector<sbyte>(-1));
        Divide("byte / 0", new Vector<byte>(9), Vector<byte>.Zero);
        Divide("ushort / 3", new Vector<ushort>(60000), new Vector<ushort>(3));
        Divide("ulong / 0", new Vector<ulong>(9), Vector<ulong>.Zero);
        Divide("float / 0", new Vector<float>(1), Vector<float>.Zero);
        Divide("double / 0", new Vector<double>(-1), Vector<double>.Zero);

        int[] six = { 1, 2, 3, 4, 5, 6 };
        Create128(six, 0);
        Create128(six, 2);
        Create128(six, 3);
        Create128(six, -1);
        Create128(None(), 0);
        Create512(new double[9], 1);
        Create512(new double[9], 2);
        Create512(new double[7], 0);
        Create512(null, 0);

        Vector256<short> wide = Vector256.Create((short)5);
        CopyTo256(wide, new short[18], 0);
        CopyTo256(wide, new short[18], 2);
        CopyTo256(wide, new short[18], 3);
        CopyTo256(wide, new short[18], -1);
        CopyTo256(wide, null, 0);
        try
        {
            wide.CopyTo(new short[15]);
            Console.WriteLine("256 to a short array: copied");
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("256 to a short array: IndexOutOfRangeException");
        }

        Vector64<byte> bytes = Vector64.Create((byte)9);
        Element64(bytes, 0);
        Element64(bytes, 7);
        Element64(bytes, 8);
        Element64(bytes, -1);

        Vector256<int> eight = Vector256.Create(new int[] { 1, 2, 3, 4, 5, 6, 7, 8 });
        Divide256("256 int / 2", eight, Vector256.Create(2));
        Divide256("256 int / 0", eight, Vector256<int>.Zero);
        Divide256("256 int / one 0 in the upper half", eight, Vector256<int>.One.WithElement(7, 0));
        Divide256("256 int min / -1", Vector256.Create(int.MinValue), Vector256.Create(-1));
        Divide512("512 long / 3", Vector512.Create(9L), 3);
        Divide512("512 long / 0", Vector512.Create(9L), 0);
        Divide512("512 long min / -1", Vector512.Create(long.MinValue), -1);
        Divide64("64 float / 0", Vector64.Create(1.0f), Vector64<float>.Zero);
        Console.WriteLine("done");
    }
}

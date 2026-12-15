using System;
using System.Numerics;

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

    private static void FromArray(int[] values, int index)
    {
        try
        {
            Vector<int> vector = new Vector<int>(values, index);
            Console.WriteLine("from " + index + ": " + vector.ToString());
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("from " + index + ": IndexOutOfRangeException");
        }
        catch (NullReferenceException)
        {
            Console.WriteLine("from " + index + ": NullReferenceException");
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

    private static void Element(Vector<short> vector, int index)
    {
        try
        {
            Console.WriteLine("element " + index + ": " + vector[index]);
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("element " + index + ": IndexOutOfRangeException");
        }
    }

    private static void Divide<T>(string name, Vector<T> left, Vector<T> right) where T : struct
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

    public static void Main()
    {
        int[] six = { 1, 2, 3, 4, 5, 6 };
        FromArray(six, 0);
        FromArray(six, 2);
        FromArray(six, 3);
        FromArray(six, -1);
        FromArray(new int[3], 0);
        FromArray(None(), 0);
        try
        {
            Console.WriteLine(new Vector<int>(new int[2]).ToString());
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("from a short array: IndexOutOfRangeException");
        }

        Vector4 vector = new Vector4(1, 2, 3, 4);
        CopyTo(vector, new float[6], 0);
        CopyTo(vector, new float[6], 2);
        CopyTo(vector, new float[6], 3);
        CopyTo(vector, new float[6], -1);
        CopyTo(vector, null, 0);

        Vector<short> shorts = new Vector<short>(7);
        Element(shorts, 0);
        Element(shorts, 7);
        Element(shorts, 8);
        Element(shorts, -1);
        try
        {
            Console.WriteLine(Vector.WithElement(shorts, 8, (short)1).ToString());
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("with element 8: IndexOutOfRangeException");
        }

        Divide("int / 2", new Vector<int>(six, 0), new Vector<int>(2));
        Divide("int / 0", new Vector<int>(six, 0), Vector<int>.Zero);
        Divide("int / one 0", new Vector<int>(six, 0), Vector.WithElement(Vector<int>.One, 3, 0));
        Divide("int min / -1", new Vector<int>(int.MinValue), new Vector<int>(-1));
        Divide("long min / -1", new Vector<long>(long.MinValue), new Vector<long>(-1));
        Divide("sbyte min / -1", new Vector<sbyte>(-128), new Vector<sbyte>(-1));
        Divide("byte / 0", new Vector<byte>(9), Vector<byte>.Zero);
        Divide("ushort / 3", new Vector<ushort>(60000), new Vector<ushort>(3));
        Divide("ulong / 0", new Vector<ulong>(9), Vector<ulong>.Zero);
        Divide("float / 0", new Vector<float>(1), Vector<float>.Zero);
        Divide("double / 0", new Vector<double>(-1), Vector<double>.Zero);
        Console.WriteLine("done");
    }
}

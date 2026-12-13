using System;

// Structs as the locals and parameters of methods with a try statement.
//
// A local of such a method must have, in the catch block and after the statement, the value it
// had when the exception was thrown. For a struct that is the whole of it, however it was
// changed (assigned, through one of its methods, through "ref", field by field) and however it
// is read afterwards (copied, passed by value, through a method, field by field).
//
// Each shape below is a size and an alignment a C compiler treats in its own way: 1 to 32 bytes,
// aligned to 1, 2, 4 and 8, with and without unused bytes, with and without references. Every
// shape runs the same code (Program.Run), once per shape.

public interface IShape
{
    void Fill(int seed);
    int Sum();
}

// one byte
public struct B1 : IShape
{
    public byte F0;

    public void Fill(int seed)
    {
        F0 = (byte)(seed + 0);
    }

    public int Sum()
    {
        return F0;
    }
}

// 2 bytes, aligned to 1
public struct B2 : IShape
{
    public byte F0;
    public byte F1;

    public void Fill(int seed)
    {
        F0 = (byte)(seed + 0);
        F1 = (byte)(seed + 1);
    }

    public int Sum()
    {
        return F0 + F1;
    }
}

// 3 bytes
public struct B3 : IShape
{
    public byte F0;
    public byte F1;
    public byte F2;

    public void Fill(int seed)
    {
        F0 = (byte)(seed + 0);
        F1 = (byte)(seed + 1);
        F2 = (byte)(seed + 2);
    }

    public int Sum()
    {
        return F0 + F1 + F2;
    }
}

// 4 bytes, aligned to 1
public struct B4 : IShape
{
    public byte F0;
    public byte F1;
    public byte F2;
    public byte F3;

    public void Fill(int seed)
    {
        F0 = (byte)(seed + 0);
        F1 = (byte)(seed + 1);
        F2 = (byte)(seed + 2);
        F3 = (byte)(seed + 3);
    }

    public int Sum()
    {
        return F0 + F1 + F2 + F3;
    }
}

// 8 bytes, aligned to 1
public struct B8 : IShape
{
    public byte F0;
    public byte F1;
    public byte F2;
    public byte F3;
    public byte F4;
    public byte F5;
    public byte F6;
    public byte F7;

    public void Fill(int seed)
    {
        F0 = (byte)(seed + 0);
        F1 = (byte)(seed + 1);
        F2 = (byte)(seed + 2);
        F3 = (byte)(seed + 3);
        F4 = (byte)(seed + 4);
        F5 = (byte)(seed + 5);
        F6 = (byte)(seed + 6);
        F7 = (byte)(seed + 7);
    }

    public int Sum()
    {
        return F0 + F1 + F2 + F3 + F4 + F5 + F6 + F7;
    }
}

// 16 bytes, aligned to 1
public struct B16 : IShape
{
    public byte F0;
    public byte F1;
    public byte F2;
    public byte F3;
    public byte F4;
    public byte F5;
    public byte F6;
    public byte F7;
    public byte F8;
    public byte F9;
    public byte F10;
    public byte F11;
    public byte F12;
    public byte F13;
    public byte F14;
    public byte F15;

    public void Fill(int seed)
    {
        F0 = (byte)(seed + 0);
        F1 = (byte)(seed + 1);
        F2 = (byte)(seed + 2);
        F3 = (byte)(seed + 3);
        F4 = (byte)(seed + 4);
        F5 = (byte)(seed + 5);
        F6 = (byte)(seed + 6);
        F7 = (byte)(seed + 7);
        F8 = (byte)(seed + 8);
        F9 = (byte)(seed + 9);
        F10 = (byte)(seed + 10);
        F11 = (byte)(seed + 11);
        F12 = (byte)(seed + 12);
        F13 = (byte)(seed + 13);
        F14 = (byte)(seed + 14);
        F15 = (byte)(seed + 15);
    }

    public int Sum()
    {
        return F0 + F1 + F2 + F3 + F4 + F5 + F6 + F7 + F8 + F9 + F10 + F11 + F12 + F13 + F14 + F15;
    }
}

// 4 bytes, aligned to 2
public struct S2 : IShape
{
    public short F0;
    public short F1;

    public void Fill(int seed)
    {
        F0 = (short)(seed + 0);
        F1 = (short)(seed + 1);
    }

    public int Sum()
    {
        return F0 + F1;
    }
}

// 6 bytes
public struct S3 : IShape
{
    public short F0;
    public short F1;
    public short F2;

    public void Fill(int seed)
    {
        F0 = (short)(seed + 0);
        F1 = (short)(seed + 1);
        F2 = (short)(seed + 2);
    }

    public int Sum()
    {
        return F0 + F1 + F2;
    }
}

// 8 bytes, aligned to 2
public struct S4 : IShape
{
    public short F0;
    public short F1;
    public short F2;
    public short F3;

    public void Fill(int seed)
    {
        F0 = (short)(seed + 0);
        F1 = (short)(seed + 1);
        F2 = (short)(seed + 2);
        F3 = (short)(seed + 3);
    }

    public int Sum()
    {
        return F0 + F1 + F2 + F3;
    }
}

// one int
public struct I1 : IShape
{
    public int F0;

    public void Fill(int seed)
    {
        F0 = seed + 0;
    }

    public int Sum()
    {
        return F0;
    }
}

// 8 bytes, aligned to 4
public struct I2 : IShape
{
    public int F0;
    public int F1;

    public void Fill(int seed)
    {
        F0 = seed + 0;
        F1 = seed + 1;
    }

    public int Sum()
    {
        return F0 + F1;
    }
}

// 12 bytes
public struct I3 : IShape
{
    public int F0;
    public int F1;
    public int F2;

    public void Fill(int seed)
    {
        F0 = seed + 0;
        F1 = seed + 1;
        F2 = seed + 2;
    }

    public int Sum()
    {
        return F0 + F1 + F2;
    }
}

// 16 bytes, aligned to 4
public struct I4 : IShape
{
    public int F0;
    public int F1;
    public int F2;
    public int F3;

    public void Fill(int seed)
    {
        F0 = seed + 0;
        F1 = seed + 1;
        F2 = seed + 2;
        F3 = seed + 3;
    }

    public int Sum()
    {
        return F0 + F1 + F2 + F3;
    }
}

// 24 bytes
public struct I6 : IShape
{
    public int F0;
    public int F1;
    public int F2;
    public int F3;
    public int F4;
    public int F5;

    public void Fill(int seed)
    {
        F0 = seed + 0;
        F1 = seed + 1;
        F2 = seed + 2;
        F3 = seed + 3;
        F4 = seed + 4;
        F5 = seed + 5;
    }

    public int Sum()
    {
        return F0 + F1 + F2 + F3 + F4 + F5;
    }
}

// 32 bytes
public struct I8 : IShape
{
    public int F0;
    public int F1;
    public int F2;
    public int F3;
    public int F4;
    public int F5;
    public int F6;
    public int F7;

    public void Fill(int seed)
    {
        F0 = seed + 0;
        F1 = seed + 1;
        F2 = seed + 2;
        F3 = seed + 3;
        F4 = seed + 4;
        F5 = seed + 5;
        F6 = seed + 6;
        F7 = seed + 7;
    }

    public int Sum()
    {
        return F0 + F1 + F2 + F3 + F4 + F5 + F6 + F7;
    }
}

// 8 bytes with 3 unused, aligned to 4
public struct IB : IShape
{
    public int F0;
    public byte F1;

    public void Fill(int seed)
    {
        F0 = seed + 0;
        F1 = (byte)(seed + 1);
    }

    public int Sum()
    {
        return F0 + F1;
    }
}

// 8 bytes with 3 unused in the middle
public struct BI : IShape
{
    public byte F0;
    public int F1;

    public void Fill(int seed)
    {
        F0 = (byte)(seed + 0);
        F1 = seed + 1;
    }

    public int Sum()
    {
        return F0 + F1;
    }
}

// 8 bytes, aligned to 4
public struct F2 : IShape
{
    public float F0;
    public float F1;

    public void Fill(int seed)
    {
        F0 = (float)(seed + 0);
        F1 = (float)(seed + 1);
    }

    public int Sum()
    {
        return (int)F0 + (int)F1;
    }
}

// two references
public struct R2 : IShape
{
    public string F0;
    public string F1;

    public void Fill(int seed)
    {
        F0 = (seed + 0).ToString();
        F1 = (seed + 1).ToString();
    }

    public int Sum()
    {
        return (F0 == null ? 0 : F0.Length) + (F1 == null ? 0 : F1.Length);
    }
}

// four references
public struct R4 : IShape
{
    public string F0;
    public string F1;
    public string F2;
    public string F3;

    public void Fill(int seed)
    {
        F0 = (seed + 0).ToString();
        F1 = (seed + 1).ToString();
        F2 = (seed + 2).ToString();
        F3 = (seed + 3).ToString();
    }

    public int Sum()
    {
        return (F0 == null ? 0 : F0.Length) + (F1 == null ? 0 : F1.Length) + (F2 == null ? 0 : F2.Length) + (F3 == null ? 0 : F3.Length);
    }
}

// a reference and an int
public struct RI : IShape
{
    public string F0;
    public int F1;

    public void Fill(int seed)
    {
        F0 = (seed + 0).ToString();
        F1 = seed + 1;
    }

    public int Sum()
    {
        return (F0 == null ? 0 : F0.Length) + F1;
    }
}

// one long
public struct L1 : IShape
{
    public long F0;

    public void Fill(int seed)
    {
        F0 = seed + 0;
    }

    public int Sum()
    {
        return (int)F0;
    }
}

// a long and an int
public struct LI : IShape
{
    public long F0;
    public int F1;

    public void Fill(int seed)
    {
        F0 = seed + 0;
        F1 = seed + 1;
    }

    public int Sum()
    {
        return (int)F0 + F1;
    }
}

// one double
public struct D1 : IShape
{
    public double F0;

    public void Fill(int seed)
    {
        F0 = (double)(seed + 0);
    }

    public int Sum()
    {
        return (int)F0;
    }
}

// a double and a byte
public struct DB : IShape
{
    public double F0;
    public byte F1;

    public void Fill(int seed)
    {
        F0 = (double)(seed + 0);
        F1 = (byte)(seed + 1);
    }

    public int Sum()
    {
        return (int)F0 + F1;
    }
}

// A struct as a field of an object, with a byte on each side.
public sealed class Holder<T>
{
    public byte Before;
    public T Value;
    public byte After;
}

// A struct inside a struct, with a byte on each side.
public struct Outer<T>
{
    public byte Tag;
    public T Inner;
    public byte End;
}

public static class Shared<T>
{
    public static T Value;
}

public static class Program
{
    private static int Fail(int n)
    {
        if (n > 0) throw new InvalidOperationException("no");
        return n;
    }

    private static T Make<T>(int seed) where T : IShape
    {
        T value = default(T);
        value.Fill(seed);
        return value;
    }

    // By value.
    private static int SumOf<T>(T shape) where T : IShape
    {
        return shape.Sum();
    }

    private static T Twice<T>(T shape) where T : IShape
    {
        return Make<T>(shape.Sum() * 2);
    }

    // By reference.
    private static void Refill<T>(ref T shape, int seed) where T : IShape
    {
        shape.Fill(seed);
    }

    private static void Fresh<T>(out T shape, int seed) where T : IShape
    {
        shape = Make<T>(seed);
    }

    // A parameter that is assigned in the try block, and read as a whole in the catch block and after.
    private static T Assigned<T>(T shape, int n) where T : IShape
    {
        try
        {
            shape = Make<T>(n);
            Fail(n);
            shape = Make<T>(n + 100);
        }
        catch (InvalidOperationException)
        {
            shape = Twice(shape);
        }
        return shape;
    }

    // A parameter that is changed through its own method and through "ref", and read in a finally block and after.
    private static int Changed<T>(T shape, int n) where T : IShape
    {
        int seen = 0;
        try
        {
            try
            {
                shape.Fill(n + 1);
                Fail(n);
                Refill(ref shape, n + 50);
            }
            finally
            {
                seen = SumOf(shape);
            }
        }
        catch (InvalidOperationException)
        {
            seen += 1000;
        }
        return seen + shape.Sum();
    }

    // A parameter that is only read: by value in the catch block.
    private static int Read<T>(T shape, int n) where T : IShape
    {
        int result = 0;
        try
        {
            result = Fail(n) + shape.Sum();
        }
        catch (InvalidOperationException)
        {
            result = SumOf(shape) * 3;
        }
        return result;
    }

    // A local that is changed in every round of a loop around a try statement.
    private static int Rounds<T>(int rounds) where T : IShape
    {
        T shape = Make<T>(1);
        int caught = 0;
        for (int i = 0; i < rounds; i++)
        {
            try
            {
                shape = Make<T>(shape.Sum() % 50 + i);
                Fail(i % 3);
                shape.Fill(2);
            }
            catch (InvalidOperationException)
            {
                caught += SumOf(shape);
            }
        }
        return caught + shape.Sum();
    }

    private static void Run<T>(string name) where T : IShape
    {
        T shape = Make<T>(1);
        T[] array = new T[4];
        Holder<T> holder = new Holder<T>();
        Outer<T> outer = new Outer<T>();
        Outer<T>[] outers = new Outer<T>[2];
        int steps = 0;
        array[0] = Make<T>(5);

        // Copies of the whole struct between a local, array elements, a field of an object, a
        // field of a struct, an array of structs that contain it, and a static field.
        try
        {
            array[1] = shape;
            shape = array[0];
            holder.Value = shape;
            outer.Inner = shape;
            outer.Tag = 3;
            outer.End = 4;
            outers[1] = outer;
            Shared<T>.Value = shape;
            shape = Make<T>(7);
            steps++;
            Fail(1);
            shape = Make<T>(9);
            steps += 100;
        }
        catch (InvalidOperationException)
        {
            steps += 10;
        }
        array[2] = shape;
        T other = holder.Value;
        array[3] = Twice(other);
        outer = outers[1];
        Console.WriteLine(name + " copies: " + array[0].Sum() + " " + array[1].Sum() + " " + array[2].Sum() + " " + array[3].Sum()
            + " " + shape.Sum() + " " + SumOf(shape) + " " + other.Sum() + " " + holder.Value.Sum() + " " + Shared<T>.Value.Sum()
            + " " + outer.Inner.Sum() + " " + outer.Tag + " " + outer.End + " " + outers[1].Inner.Sum() + " " + outers[0].Tag
            + " " + holder.Before + " " + holder.After + " " + steps);

        // Changed through a method of the struct, through "ref" and "out", and inside another struct.
        T made;
        Fresh(out made, 60);
        try
        {
            shape.Fill(20);
            Refill(ref other, 30);
            outer.Inner.Fill(40);
            Fresh(out made, 70);
            Refill(ref array[0], 80);
            Fail(1);
            shape.Fill(0);
            Fresh(out made, 0);
        }
        catch (InvalidOperationException)
        {
            steps = SumOf(shape) + other.Sum();
        }
        finally
        {
            steps += SumOf(made);
        }
        Console.WriteLine(name + " changes: " + SumOf(shape) + " " + shape.Sum() + " " + SumOf(other) + " " + SumOf(outer.Inner)
            + " " + outer.Tag + " " + SumOf(made) + " " + array[0].Sum() + " " + steps);

        Console.WriteLine(name + " parameters: " + SumOf(Assigned(shape, 0)) + " " + SumOf(Assigned(shape, 2))
            + " " + Changed(shape, 0) + " " + Changed(shape, 3) + " " + Read(shape, 0) + " " + Read(shape, 1) + " " + Rounds<T>(7));
    }

    private static void Bump(ref int value, int by)
    {
        value += by;
    }

    private static void Wide(out long value, int from)
    {
        value = from * 1000000007L;
    }

    private static int Next(ref int counter)
    {
        counter++;
        return counter;
    }

    // Locals that are no structs and whose address the method takes.
    private static string Scalars(int n)
    {
        int a = 1;
        long b = 2;
        double c = 0.5;
        string text = "x";
        int counter = 0;
        object boxed = null;
        try
        {
            Bump(ref a, n);
            Wide(out b, n);
            a += Next(ref a);
            c = c + n;
            text = text + n;
            boxed = a.ToString();
            counter += Next(ref counter) + Next(ref counter);
            Fail(n);
            a = -1;
            b = -1;
            text = "none";
        }
        catch (InvalidOperationException)
        {
            a += 1000;
        }
        finally
        {
            counter += 100;
        }
        return a + " " + b + " " + (int)(c * 2) + " " + text + " " + counter + " " + boxed;
    }

    private static void Set<T>(ref T place, T value)
    {
        place = value;
    }

    private static void Give<T>(out T place, T value)
    {
        place = value;
    }

    private static T Swap<T>(ref T place, T value)
    {
        T old = place;
        place = value;
        return old;
    }

    // "ref" and "out" arguments of locals of every kind that is no struct, in the try block, the
    // catch block and the finally block. "plain" is a local whose address nothing takes.
    private static string Addresses(int n)
    {
        byte b = 1;
        short s = 2;
        int i = 3;
        long l = 4;
        float f = 5;
        double d = 6;
        bool flag = false;
        char c = 'a';
        string text = "t";
        object boxed = null;
        int[] array = null;
        int plain = 77;
        try
        {
            Set(ref b, (byte)(10 + n));
            Set(ref s, (short)(20 + n));
            Set(ref i, 30 + n);
            Set(ref l, 40L + n);
            Set(ref f, 50 + n);
            Set(ref d, 60 + n);
            Set(ref flag, true);
            Set(ref c, (char)('b' + n));
            Give(out text, "u" + n);
            Give(out boxed, n.ToString());
            Give(out array, new int[n + 1]);
            plain += n;
            Fail(n);
            Set(ref b, (byte)0);
            Set(ref s, (short)0);
            Set(ref i, 0);
            Set(ref l, 0L);
            Set(ref f, 0);
            Set(ref d, 0);
            Set(ref flag, false);
            Set(ref c, 'z');
            Give(out text, "none");
            Give(out boxed, (-1).ToString());
            Give(out array, null);
            plain = 0;
        }
        catch (InvalidOperationException)
        {
            l = Swap(ref l, 5000) + 1;
            Give(out text, text + "c");
            i++;
            d += 0.5;
            plain++;
        }
        finally
        {
            Set(ref s, (short)(s + 1));
            Set(ref flag, !flag);
            Set(ref c, (char)(c + 1));
            b += 2;
        }
        return b + " " + s + " " + i + " " + l + " " + (int)f + " " + (int)(d * 2) + " " + flag + " " + c + " " + text + " " + boxed
            + " " + (array == null ? -1 : array.Length) + " " + plain;
    }

    // "ref" and "out" arguments of parameters.
    private static string AddressesOfParameters(int value, string text, long wide, int n)
    {
        try
        {
            Set(ref value, n * 2);
            Give(out text, "p" + n);
            wide += Swap(ref wide, 7);
            Fail(n);
            Set(ref value, -1);
            Give(out text, "none");
        }
        catch (InvalidOperationException)
        {
            value += 100;
            Bump(ref value, 1000);
        }
        return value + " " + text + " " + wide;
    }

    // The same in a loop around the try statement, with an exception in every other round.
    private static int AddressesInALoop(int rounds)
    {
        int total = 0;
        int last = 0;
        for (int round = 0; round < rounds; round++)
        {
            try
            {
                Set(ref last, round * 3);
                Bump(ref total, last);
                total++;
                Fail(round % 2);
                Bump(ref total, 1000);
            }
            catch (InvalidOperationException)
            {
                Bump(ref total, last + 1);
                total += 5;
            }
        }
        return total + last;
    }

    public static int Main()
    {
        Run<B1>("B1");
        Run<B2>("B2");
        Run<B3>("B3");
        Run<B4>("B4");
        Run<B8>("B8");
        Run<B16>("B16");
        Run<S2>("S2");
        Run<S3>("S3");
        Run<S4>("S4");
        Run<I1>("I1");
        Run<I2>("I2");
        Run<I3>("I3");
        Run<I4>("I4");
        Run<I6>("I6");
        Run<I8>("I8");
        Run<IB>("IB");
        Run<BI>("BI");
        Run<F2>("F2");
        Run<R2>("R2");
        Run<R4>("R4");
        Run<RI>("RI");
        Run<L1>("L1");
        Run<LI>("LI");
        Run<D1>("D1");
        Run<DB>("DB");
        Console.WriteLine("scalars: " + Scalars(0));
        Console.WriteLine("scalars: " + Scalars(4));
        Console.WriteLine("addresses: " + Addresses(0));
        Console.WriteLine("addresses: " + Addresses(2));
        Console.WriteLine("addresses of parameters: " + AddressesOfParameters(1, "x", 100, 0));
        Console.WriteLine("addresses of parameters: " + AddressesOfParameters(1, "x", 100, 3));
        Console.WriteLine("addresses in a loop: " + AddressesInALoop(9));
        return 0;
    }
}

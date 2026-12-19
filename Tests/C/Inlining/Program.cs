using System;
using System.Runtime.CompilerServices;

// [MethodImpl(MethodImplOptions.AggressiveInlining)]: the C of a marked method asks the C
// compiler to inline it. The program computes the same whether it does.
public struct Vec
{
    public float X;
    public float Y;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vec(float x, float y)
    {
        X = x;
        Y = y;
    }

    public float Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get { return MathF.Sqrt(Vec.Dot(this, this)); }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float Dot(Vec a, Vec b)
    {
        return a.X * b.X + a.Y * b.Y;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vec operator +(Vec a, Vec b)
    {
        return new Vec(a.X + b.X, a.Y + b.Y);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vec Scaled(float by)
    {
        return new Vec(X * by, Y * by);
    }
}

public class Counter
{
    private int _count;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Add(int value)
    {
        _count += value;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public int Total()
    {
        return _count;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static int Twice(int value)
    {
        return value * 2;
    }

    [MethodImpl]
    public static int Plain(int value)
    {
        return value + 1;
    }

    public static int Unmarked(int value)
    {
        return value + 2;
    }

    // A marked method that calls itself: a wish can be declined.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int Factorial(int value)
    {
        return value <= 1 ? 1 : value * Factorial(value - 1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T First<T>(T[] items)
    {
        return items[0];
    }
}

public static class Program
{
    public static void Main()
    {
        Vec sum = new Vec(0.0f, 0.0f);
        for (int i = 0; i < 100; i++) sum = sum + new Vec(i, 1.0f).Scaled(0.5f);
        Console.WriteLine(sum.X + " " + sum.Y + " " + sum.Length + " " + Vec.Dot(sum, new Vec(2.0f, 4.0f)));

        Counter counter = new Counter();
        for (int i = 0; i < 10; i++) counter.Add(Counter.Twice(i));
        Console.WriteLine(counter.Total() + " " + Counter.Plain(1) + " " + Counter.Unmarked(1) + " " + Counter.Factorial(10));
        Console.WriteLine(Counter.First(new int[] { 7, 8 }) + " " + Counter.First(new string[] { "first", "second" }));
    }
}

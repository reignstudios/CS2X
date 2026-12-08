using System;

// Structs: value semantics, constructors, methods that change "this", ref/out parameters, nesting.
public struct Vector
{
    public int X;
    public int Y;

    public Vector(int x, int y)
    {
        X = x;
        Y = y;
    }

    public int LengthSquared
    {
        get { return X * X + Y * Y; }
    }

    public void Scale(int factor)
    {
        X *= factor;
        Y *= factor;
    }

    public Vector Plus(Vector other)
    {
        return new Vector(X + other.X, Y + other.Y);
    }

    public static Vector operator +(Vector left, Vector right)
    {
        return new Vector(left.X + right.X, left.Y + right.Y);
    }

    public static Vector operator -(Vector value)
    {
        return new Vector(-value.X, -value.Y);
    }

    public static bool operator ==(Vector left, Vector right)
    {
        return left.X == right.X && left.Y == right.Y;
    }

    public static bool operator !=(Vector left, Vector right)
    {
        return !(left == right);
    }

    public override bool Equals(object obj)
    {
        return obj is Vector && (Vector)obj == this;
    }

    public override int GetHashCode()
    {
        return X * 31 + Y;
    }

    public override string ToString()
    {
        return "(" + X + ", " + Y + ")";
    }
}

public struct Rectangle
{
    public Vector Min;
    public Vector Max;
    public string Name { get; set; }

    public int Area
    {
        get { return (Max.X - Min.X) * (Max.Y - Min.Y); }
    }

    public void Move(Vector offset)
    {
        Min = Min + offset;
        Max += offset;
    }
}

public struct Counter
{
    private int count;

    public int Increment()
    {
        count++;
        return count;
    }
}

public class Holder
{
    public Vector Position;
    public Counter Counter;
    public Vector Velocity { get; set; }
}

public static class Program
{
    private static Vector origin;
    private static Counter shared;

    private static void Swap(ref Vector left, ref Vector right)
    {
        Vector temporary = left;
        left = right;
        right = temporary;
    }

    private static bool TryDivide(int dividend, int divisor, out int quotient, out int remainder)
    {
        if (divisor == 0)
        {
            quotient = 0;
            remainder = 0;
            return false;
        }
        quotient = dividend / divisor;
        remainder = dividend % divisor;
        return true;
    }

    private static void Reset(out Vector value)
    {
        value = new Vector(1, 1);
    }

    private static void Bump(ref int value, int amount)
    {
        value += amount;
    }

    private static void ScaleCopy(Vector value)
    {
        value.Scale(100);
    }

    private static void ScaleInPlace(ref Vector value)
    {
        value.Scale(100);
    }

    public static void Main()
    {
        Vector a = new Vector(3, 4);
        Vector b = a;
        b.X = 10;
        Console.WriteLine(a.X);
        Console.WriteLine(b.X);
        Console.WriteLine(a.LengthSquared);

        a.Scale(2);
        Console.WriteLine(a);
        Console.WriteLine(a.Plus(b));
        Console.WriteLine(a + b);
        Console.WriteLine(-a);
        Console.WriteLine(a == b);
        Console.WriteLine(a != b);
        Console.WriteLine(a == new Vector(6, 8));
        Console.WriteLine(a.Equals(new Vector(6, 8)));
        Console.WriteLine(a.Equals("text"));
        Console.WriteLine(a.GetHashCode());

        Vector zero = new Vector();
        Console.WriteLine(zero);
        Vector defaulted = default(Vector);
        Console.WriteLine(defaulted == zero);
        Console.WriteLine(origin);

        Swap(ref a, ref b);
        Console.WriteLine(a);
        Console.WriteLine(b);

        ScaleCopy(a);
        Console.WriteLine(a);
        ScaleInPlace(ref a);
        Console.WriteLine(a);
        Reset(out a);
        Console.WriteLine(a);

        int quotient, remainder;
        if (TryDivide(17, 5, out quotient, out remainder)) Console.WriteLine(quotient * 10 + remainder);
        Console.WriteLine(TryDivide(1, 0, out quotient, out int rest));
        Console.WriteLine(quotient + rest);

        int number = 5;
        Bump(ref number, 3);
        Console.WriteLine(number);
        int[] numbers = { 1, 2, 3 };
        Bump(ref numbers[1], 40);
        Console.WriteLine(numbers[1]);

        Rectangle box = new Rectangle();
        box.Max = new Vector(4, 5);
        box.Name = "box";
        Console.WriteLine(box.Area);
        box.Move(new Vector(10, 10));
        box.Max.X += 1;
        Console.WriteLine(box.Min);
        Console.WriteLine(box.Max);
        Console.WriteLine(box.Area);
        Rectangle other = box;
        other.Min.Scale(0);
        other.Name += "2";
        Console.WriteLine(box.Min);
        Console.WriteLine(other.Area);
        Console.WriteLine(box.Name + " " + other.Name);

        Holder holder = new Holder();
        holder.Position.X = 7;
        holder.Position.Scale(3);
        Bump(ref holder.Position.Y, 9);
        Console.WriteLine(holder.Position);
        holder.Counter.Increment();
        holder.Counter.Increment();
        Console.WriteLine(holder.Counter.Increment());
        holder.Velocity = new Vector(1, 2);
        Vector velocity = holder.Velocity;
        velocity.Scale(5);
        Console.WriteLine(holder.Velocity);
        Console.WriteLine(velocity);
        ScaleInPlace(ref holder.Position);
        Console.WriteLine(holder.Position);

        shared.Increment();
        Console.WriteLine(shared.Increment());

        object boxed = a;
        a.X = 50;
        Console.WriteLine(boxed);
        Console.WriteLine((Vector)boxed == a);
        Console.WriteLine(boxed.Equals(new Vector(1, 1)));
        Console.WriteLine(boxed.GetHashCode());
        Vector unboxed = (Vector)boxed;
        unboxed.Y = 9;
        Console.WriteLine(unboxed);
        Console.WriteLine(boxed);

        Vector[] path = { new Vector(1, 2), new Vector(3, 4) };
        path[0].Scale(2);
        path[1] = path[0] + path[1];
        ScaleInPlace(ref path[0]);
        Console.WriteLine(path[0]);
        Console.WriteLine(path[1]);
        Console.WriteLine(new Vector(2, 2).LengthSquared);
        Console.WriteLine(new Vector(5, 6).ToString().Length);
    }
}

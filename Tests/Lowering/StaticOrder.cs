using System;

// The program of StaticConstructorTests: the order in which the static constructors of a program
// run (IRStartup). It is loaded, not run. Every type is used by Main in another order than the
// one it is declared in, which the order must not depend on.

public delegate int Reader();

public static class Plain
{
    public static int Value = Program.Seed(1);
}

// Uses Later, which is declared after it.
public static class Needs
{
    public static int Value = Later.Value + 1;
}

public static class Later
{
    public static int Value = Program.Seed(2);
}

// Uses Deep through a method of a type that has no static constructor.
public static class ViaCall
{
    public static int Value = Helper.Read();
}

public static class Helper
{
    public static int Read()
    {
        return Deep.Value;
    }
}

public static class Deep
{
    public static int Value = Program.Seed(3);
}

// Uses Sides through a virtual method: every override counts.
public abstract class Shape
{
    public abstract int Area();
}

public sealed class Square : Shape
{
    public override int Area()
    {
        return Sides.Count;
    }
}

public static class ViaVirtual
{
    public static int Value = Program.Any().Area();
}

public static class Sides
{
    public static int Count = Program.Seed(4);
}

// Uses Target by making a delegate of one of its static methods.
public static class ViaDelegate
{
    public static Reader Read = Target.Get;
}

public static class Target
{
    public static int Value = Program.Seed(5);

    public static int Get()
    {
        return Value;
    }
}

// A circle: the one declared first runs last.
public static class Left
{
    public static int Value = Right.Value + 1;
}

public static class Right
{
    public static int Value = Left.Value + 10;
}

// The types made from one generic type, by name.
public class Cell<T>
{
    public static int Count = Program.Seed(6);
    public T Item;
}

// Uses Made by making an object of it.
public static class ViaNew
{
    public static Made Value = new Made();
}

public sealed class Made
{
    public static int Count = Program.Seed(7);
}

// Constants only: nothing to run.
public static class Constant
{
    public const int A = 1;
    public static int B = 2;
    public static string C = "c";
}

// In the program only because Main names it in a branch: it runs as well.
public static class Unused
{
    public static int Value = Program.Seed(8);
}

public static class Program
{
    public static int Seed(int value)
    {
        return value;
    }

    public static Shape Any()
    {
        return new Square();
    }

    public static int Main()
    {
        int sum = Zero.Value + ViaNew.Value.GetHashCode() + Made.Count;
        Cell<string> text = new Cell<string>();
        Cell<int> number = new Cell<int>();
        sum += Cell<string>.Count + Cell<int>.Count + number.Item + (text.Item == null ? 0 : 1);
        sum += Right.Value + Left.Value + ViaDelegate.Read() + Target.Value + ViaVirtual.Value + Sides.Count;
        sum += ViaCall.Value + Deep.Value + Later.Value + Needs.Value + Plain.Value + Constant.A + Constant.B + Constant.C.Length;
        if (sum < 0) sum += Unused.Value;
        return sum;
    }
}
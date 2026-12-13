using System;

// Read as IntermediateSyntax by WrittenCastTests, and not run: Tests/Runtime/Numbers is the
// program that runs. Each method of Program is one case: a conversion between numbers that the
// program wrote as a cast, or one that C# made.

public enum Color
{
    Red = 0,
    Green = 1
}

public struct Pair
{
    public int A;
}

public class Node
{
    public byte Tiny;
    public short Small;
}

public static class Program
{
    public static int Same(int a, int b) { return (int)(a + b); }
    public static uint SameUnsigned(uint a, uint b) { return (uint)(a * b); }
    public static long SameWide(long a, long b) { return (long)(a - b); }
    public static float SameSingle(float a, float b) { return (float)(a * b); }
    public static byte SameRead(byte a) { return (byte)a; }
    public static double SameDouble(double a) { return (double)a; }
    public static bool SameFlag(bool a) { return (bool)a; }
    public static int SameLiteral() { return (int)5; }
    public static Color SameEnum(Color a) { return (Color)a; }
    public static Node SameClass(Node a) { return (Node)a; }
    public static object ToBase(Node a) { return (object)a; }
    public static object ToBaseUnwritten(Node a) { return a; }
    public static Pair SameStruct(Pair a) { return (Pair)a; }

    public static byte Narrow(int a) { return (byte)a; }
    public static long WidenWritten(int a) { return (long)a; }
    public static long Widen(int a) { return a; }
    public static double Real(int a) { return a; }
    public static int Whole(double a) { return (int)a; }
    public static long Inner(long a) { long x = (int)a; return x; }
    public static int FromEnum(Color a) { return (int)a; }
    public static Color ToEnum(int a) { return (Color)a; }

    public static byte Compound(Node node) { return node.Tiny += 10; }
    public static short Up(Node node) { return ++node.Small; }
    public static int Sum(byte a, short b) { return a + b; }
    public static int? Lifted(long? a) { return (int?)a; }
    public static int Unwrapped(int? a) { return (int)a; }

    public static void Main()
    {
        Node node = new Node();
        long sum = Same(1, 2) + SameUnsigned(1, 2) + SameWide(1, 2) + SameRead(1) + SameLiteral() + Narrow(1) + WidenWritten(1) + Widen(1) + Whole(1.5) + Inner(1) + FromEnum(Color.Green);
        sum += Compound(node) + Up(node) + Sum(1, 2) + Unwrapped(Lifted(1));
        double real = SameSingle(1f, 2f) + SameDouble(1.0) + Real(1);
        Console.WriteLine(sum);
        Console.WriteLine(real);
        Console.WriteLine(SameFlag(true));
        Console.WriteLine(SameEnum(Color.Red) == ToEnum(0));
        Console.WriteLine(SameClass(node) == ToBase(node) && ToBaseUnwritten(node) != null);
        Console.WriteLine(SameStruct(new Pair()).A);
    }
}
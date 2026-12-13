using System;

// The program of NullableTests: one method for each use of a nullable value type the tests look
// at in the IntermediateSyntax. It is loaded, not run; Tests/Apps/Nullables is the program that runs.

public class Leaf
{
    public int Count;
    public int? Limit;
    public Leaf Next;
}

public struct Point
{
    public int X;
}

public static class Program
{
    private static int? Find() { return 3; }

    public static int? Wrap(int value) { return value; }
    public static int? Nothing() { return null; }
    public static int? Created(int value) { return new int?(value); }
    public static int Value(int? value) { return value.Value; }
    public static int Cast(int? value) { return (int)value; }
    public static long CastWide(int? value) { return (long)value; }
    public static bool Has(int? value) { return value.HasValue; }
    public static bool IsNull(int? value) { return value == null; }
    public static bool IsNotNull(int? value) { return null != value; }
    public static long? Widen(int? value) { return value; }
    public static long? WidenValue(int value) { return value; }
    public static bool IsValue(int? value) { return value is int; }
    public static bool IsNullable(int? value) { return value is int?; }
    public static bool IsObject(int? value) { return value is object; }
    public static bool IsOther(int? value) { return value is long; }
    public static int? Copy(int? value) { int? copy = value; return copy; }

    public static int? Add(int? a, int? b) { return a + b; }
    public static int? AddOne(int? a) { return a + 1; }
    public static long? AddWide(int? a, long? b) { return a + b; }
    public static int? Negate(int? a) { return -a; }
    public static bool Less(int? a, int? b) { return a < b; }
    public static bool LessValue(int? a, int b) { return a < b; }
    public static bool Equal(int? a, int? b) { return a == b; }
    public static bool EqualValue(int? a, int b) { return a == b; }
    public static bool NotEqual(int? a, int? b) { return a != b; }
    public static bool NotEqualValue(int a, int? b) { return a != b; }

    public static int Or(int? a) { return a ?? 0; }
    public static int? OrOther(int? a, int? b) { return a ?? b; }
    public static int SumOr(int? a) { return (a + 1) ?? -1; }
    public static int Default(int? a) { return a.GetValueOrDefault(); }
    public static int DefaultOf(int? a, int other) { return a.GetValueOrDefault(other); }
    public static string Text(int? a) { return a.ToString(); }

    public static int? Count(Leaf leaf) { return leaf?.Count; }
    public static int CountOr(Leaf leaf) { return leaf?.Count ?? -1; }
    public static int? Limit(Leaf leaf) { return leaf?.Limit; }
    public static int LimitOr(Leaf leaf) { return leaf?.Limit ?? -1; }
    public static int? X(Point? point) { return point?.X; }

    public static int? Field(Leaf leaf) { return leaf.Limit + 1; }
    public static int? Computed() { return Find() + 1; }
    public static void Increment(int? a) { a++; }
    public static void IncrementField(Leaf leaf) { leaf.Limit++; }
    public static int? PostIncrement(Leaf leaf) { return leaf.Limit++; }
    public static void Compound(Leaf leaf, int? step) { leaf.Limit += step; }
    public static int Coalesced(Leaf leaf) { return leaf.Limit ??= 5; }

    public static void Main()
    {
        Leaf leaf = new Leaf();
        Point? point = new Point();
        int? wrapped = Wrap(1);
        Console.WriteLine(Value(Nothing() ?? Created(2)) + Cast(3) + CastWide(4));
        Console.WriteLine(Has(1) + " " + IsNull(1) + " " + IsNotNull(1) + " " + Widen(1) + WidenValue(1) + IsValue(wrapped) + IsNullable(wrapped) + IsObject(wrapped) + IsOther(wrapped) + Copy(wrapped));
        Console.WriteLine(Add(1, 2) + " " + AddOne(1) + AddWide(1, 2) + Negate(1) + Less(1, 2) + LessValue(1, 2) + Equal(1, 2) + EqualValue(1, 2) + NotEqual(1, 2) + NotEqualValue(1, 2));
        Console.WriteLine(Or(1) + " " + OrOther(1, 2) + SumOr(1) + Default(1) + DefaultOf(1, 2) + Text(1));
        Console.WriteLine(Count(leaf) + " " + CountOr(leaf) + Limit(leaf) + LimitOr(leaf) + X(point));
        Console.WriteLine(Field(leaf) + " " + Computed() + PostIncrement(leaf) + Coalesced(leaf));
        Increment(1);
        IncrementField(leaf);
        Compound(leaf, 1);
    }
}

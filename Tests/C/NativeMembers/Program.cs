using System;

// Extern properties and an extern constructor of a program's own on the C target. Each names a
// C function, which this project brings itself: native_members.h and native_members.c are the
// CS2XNativeHeader and the CS2XNativeSource of its project file. A property has its attribute
// on itself, for a property that is only read, or on each accessor. A constructor is a
// function that returns the value, and its type has the attribute as well: it is the C type of
// that name, with the fields the attributes name, and CS2X gives it no layout of its own.
public static class Settings
{
    [CS2X.Native("demo_limit")]
    public static extern int Limit { get; }

    public static extern int Counter
    {
        [CS2X.Native("demo_counter_get")] get;
        [CS2X.Native("demo_counter_set")] set;
    }
}

[CS2X.Native("demo_division")]
public struct Division
{
    [CS2X.Native("demo_divide")]
    public extern Division(int numerator, int denominator);

    [CS2X.Native("quotient")]
    public int Quotient;

    [CS2X.Native("remainder")]
    public int Remainder;

    [CS2X.Native("demo_division_sum")]
    public extern int Sum { get; }
}

public static class Program
{
    public static void Main()
    {
        Console.WriteLine(Settings.Limit);
        Settings.Counter = 5;
        Settings.Counter += 2;
        Console.WriteLine(Settings.Counter);

        Division division = new Division(17, 5);
        Console.WriteLine(division.Quotient);
        Console.WriteLine(division.Remainder);
        Console.WriteLine(division.Sum);
    }
}

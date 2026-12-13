using System;

// The program of NestedInitializerTests: object initializers inside object initializers. It is
// loaded, not run; Tests/Apps/NestedInitializers is the program that runs.

public class Inner
{
    public int A;
    public int B;
    public Inner Deep;
}

public class Outer
{
    public Inner Field = new Inner();
    private Inner logged = new Inner();
    private Inner[] rows = new Inner[] { new Inner(), new Inner() };

    public Inner Logged
    {
        get { return logged; }
    }

    public Inner this[int index]
    {
        get { return rows[index]; }
    }
}

public static class Program
{
    private static int field;

    public static int Next()
    {
        field = field + 1;
        return field;
    }

    private static Outer InField()
    {
        return new Outer { Field = { A = 1, B = Next() } };
    }

    private static Outer InProperty()
    {
        return new Outer { Logged = { A = 1, B = 2 } };
    }

    private static Outer InIndexer()
    {
        return new Outer { [Next()] = { A = 1, B = 2 } };
    }

    private static Outer TwoLevels()
    {
        return new Outer { Field = { Deep = new Inner { A = 1 } }, Logged = { Deep = { B = 2 } } };
    }

    public static void Main()
    {
        Console.WriteLine(InField().Field.A + InProperty().Field.A + InIndexer().Field.A + TwoLevels().Field.A);
    }
}

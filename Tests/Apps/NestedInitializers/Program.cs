using System;

// Object initializers inside object initializers: "new Outer { Inner = { A = 1 } }" writes the
// members of the object that Inner already holds. C# reads Inner again for every member.

public class Inner
{
    public int A;
    public int B;
    public string Name;
    public Deep Deep = new Deep();

    private int _checked;
    public int Checked
    {
        get { return _checked; }
        set { Console.WriteLine("  set Checked " + value); _checked = value; }
    }
}

public class Deep
{
    public int X;
    public int Y;
    public Inner Back;
}

public struct Size
{
    public int Width;
    public int Height;
}

public class Outer
{
    public string Name;
    public Inner Field = new Inner();
    public Inner Auto { get; set; } = new Inner();
    public Size Size;

    private Inner _logged = new Inner();
    public Inner Logged
    {
        get { Console.WriteLine("  get Logged"); return _logged; }
    }

    private Inner[] _rows = new Inner[] { new Inner(), new Inner(), new Inner() };
    public Inner this[int index]
    {
        get { Console.WriteLine("  get [" + index + "]"); return _rows[index]; }
    }

    public Inner Row(int index) { return _rows[index]; }

    public Outer() { }
    public Outer(string name) { Console.WriteLine("  new Outer " + name); Name = name; }
}

public static class Program
{
    private static int counter;

    private static int Next(string what) { Console.WriteLine("  " + what); return ++counter; }

    private static Outer Build(int a)
    {
        return new Outer { Name = "built", Field = { A = a, B = a + 1 } };
    }

    public static void Main()
    {
        Console.WriteLine("A1 the members of an object in a field");
        Outer one = new Outer { Name = "one", Field = { A = 1, B = 2 } };
        Console.WriteLine("  " + one.Name + " " + one.Field.A + " " + one.Field.B);

        Console.WriteLine("A2 the members of an object in a property");
        Outer two = new Outer { Auto = { A = 3, Name = "auto" }, Name = "two" };
        Console.WriteLine("  " + two.Name + " " + two.Auto.A + " " + two.Auto.Name);

        Console.WriteLine("A3 a property with a get accessor is read for every member");
        Outer three = new Outer { Logged = { A = 4, B = 5, Checked = 6 } };
        Console.WriteLine("  " + three.Logged.A);

        Console.WriteLine("A4 the values are evaluated in the order they are written");
        counter = 0;
        Outer four = new Outer("four") { Field = { A = Next("a"), B = Next("b") }, Logged = { A = Next("c") }, Name = "four" + Next("d") };
        Console.WriteLine("  " + four.Name + " " + four.Field.A + " " + four.Field.B);

        Console.WriteLine("B1 initializers inside nested initializers");
        Outer five = new Outer { Field = { A = 1, Deep = { X = 2, Y = 3 } }, Auto = { Deep = { X = 4 } } };
        Console.WriteLine("  " + five.Field.A + " " + five.Field.Deep.X + " " + five.Field.Deep.Y + " " + five.Auto.Deep.X);

        Console.WriteLine("B2 a new object inside a nested initializer");
        Outer six = new Outer { Field = { Deep = new Deep { X = 7, Back = new Inner { A = 8, Deep = { Y = 9 } } } } };
        Console.WriteLine("  " + six.Field.Deep.X + " " + six.Field.Deep.Back.A + " " + six.Field.Deep.Back.Deep.Y);

        Console.WriteLine("B3 a property with a get accessor, two levels");
        Outer seven = new Outer { Logged = { Deep = { X = 1, Y = 2 }, A = 3 } };
        Console.WriteLine("  " + seven.Logged.Deep.Y);

        Console.WriteLine("C1 the members of what an indexer returns");
        counter = 0;
        Outer eight = new Outer { [Next("index")] = { A = 10, B = 11 }, [2] = { Name = "row" } };
        Console.WriteLine("  " + eight.Row(1).A + " " + eight.Row(1).B + " " + eight.Row(2).Name);

        Console.WriteLine("D1 the fields of a struct in a field");
        Outer nine = new Outer { Size = { Width = 3, Height = 4 }, Name = "nine" };
        Console.WriteLine("  " + nine.Size.Width + " " + nine.Size.Height);

        Console.WriteLine("E1 as an argument, a return value and in a loop");
        Console.WriteLine("  " + Build(20).Field.B + " " + new Outer { Field = { A = 30 } }.Field.A);
        int sum = 0;
        for (int i = 0; i < 3; i++) sum += new Outer { Field = { A = i, B = i * 2 }, Auto = { A = 1 } }.Field.B;
        Console.WriteLine("  " + sum);

        Console.WriteLine("done");
    }
}

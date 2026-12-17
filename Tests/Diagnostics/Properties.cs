using System;

// A property is a field (no accessor has a body) or it is methods (every accessor has one).
// What is neither is refused, and so is a field that is virtual.

public interface ISized
{
    int Size { get; set; }
}

public abstract class Shape : ISized
{
    private int tag;

    public int Size { get; set; }
    public abstract int Sides { get; }
    public virtual string Name { get { return "shape"; } }
    public virtual int Tag { get { return tag; } set { tag = value; } }
    public virtual int Area { get; set; } // expect: CS2X1029
    public virtual int Width { get; } // expect: CS2X1029
}

public class Square : Shape
{
    public override int Sides { get { return 4; } }
    public override string Name => "square";
    public override int Tag { get { return base.Tag * 2; } set { base.Tag = value + 1; } }
    public override int Area { get; set; } // expect: CS2X1029
    public sealed override int Width { get; } = 2; // expect: CS2X1029
}

public abstract class Open : Shape
{
    public override int Sides { get; } // expect: CS2X1029
}

public class Counter
{
    private int total;

    public int Count { get; private set; }
    public static int Shared { get; set; } = 3;
    public int Total { get { return total; } set { total = value; } }
    public int Twice => total * 2;

    public int Doubled { get; set => field = value * 2; } // expect: CS2X1028
    public int Plus { get => field + 1; set; } // expect: CS2X1028
    public int Kept { get => field; set => field = value; } // expect: CS2X1028
    public int Lazy => field; // expect: CS2X1028
    public int Logged { get; set { Console.WriteLine(value); } } // expect: CS2X1028
    public static int Level { get { return 1; } set; } // expect: CS2X1028

    public void Add(int amount) { Count += amount; }
}

// The two halves of a partial property are one property: the half with the bodies decides.
public abstract partial class Parts
{
    public partial int Whole { get; set; }
    public virtual partial int Open { get; }
    public partial int Hidden { get; set; }
}

public abstract partial class Parts
{
    private int whole;

    public partial int Whole { get { return whole; } set { whole = value; } }
    public virtual partial int Open { get { return 1; } }
    public partial int Hidden { get => field; set => field = value; } // expect: CS2X1028
}

public static class Program
{
    private static int Grow(ISized sized) { sized.Size += 5; return sized.Size; }

    public static void Main()
    {
        Shape shape = new Square();
        shape.Tag = 1;
        Counter counter = new Counter();
        counter.Add(2);
        counter.Doubled = 4;
        counter.Logged = 7;
        Console.WriteLine(Grow(shape) + shape.Sides + shape.Tag + shape.Area + shape.Width + counter.Count + counter.Total + counter.Twice);
        Console.WriteLine(shape.Name + counter.Doubled + counter.Plus + counter.Kept + counter.Lazy + counter.Logged + Counter.Level + Counter.Shared);
    }
}

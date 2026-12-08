using System;

// Evaluation order of stores and calls when nothing fails: C# evaluates the operands of an
// assignment or a call from left to right (array, index, object, then the value or the arguments),
// and each of them exactly once. Every operand here announces itself, so the output shows the order.
//
// Nothing in this program is null or out of range, so it means the same with and without null
// checks and bounds checks. EvaluationOrderNull and EvaluationOrderRange cover what happens when
// a check fails.

public struct Point
{
    public int X;
    public int Y;

    public void Move(int by)
    {
        Trace.Step("Move " + by);
        X += by;
    }
}

public class Box
{
    public int Value;
    public Point Corner;
    public Box Inner;
    private int hidden;
    private int[] slots = new int[4];

    public int Hidden
    {
        get { Trace.Step("get Hidden"); return hidden; }
        set { Trace.Step("set Hidden " + value); hidden = value; }
    }

    public int this[int index]
    {
        get { Trace.Step("get [" + index + "]"); return slots[index]; }
        set { Trace.Step("set [" + index + "] " + value); slots[index] = value; }
    }

    public void Take(int first, int second)
    {
        Trace.Step("Take " + first + " " + second);
        Value = first * 10 + second;
    }
}

public delegate int Combine(int first, int second);

public static class Trace
{
    public static void Step(string text)
    {
        Console.WriteLine("  " + text);
    }

    public static int Int(string name, int value)
    {
        Step(name);
        return value;
    }

    public static string Text(string name, string value)
    {
        Step(name);
        return value;
    }

    public static int[] Ints(string name, int[] array)
    {
        Step(name);
        return array;
    }

    public static int[][] Rows(string name, int[][] rows)
    {
        Step(name);
        return rows;
    }

    public static string[] Texts(string name, string[] array)
    {
        Step(name);
        return array;
    }

    public static Point[] Points(string name, Point[] array)
    {
        Step(name);
        return array;
    }

    public static Box Object(string name, Box box)
    {
        Step(name);
        return box;
    }

    public static Combine Function(string name, Combine function)
    {
        Step(name);
        return function;
    }
}

public static class Program
{
    private static int[] shared = new int[3];
    private static Box keeper = new Box();
    private static int counter;

    private static void Show(int[] values)
    {
        string text = "  =";
        for (int i = 0; i < values.Length; i++) text += " " + values[i];
        Console.WriteLine(text);
    }

    private static int Add(int first, int second)
    {
        Trace.Step("Add " + first + " " + second);
        return first + second;
    }

    private static void Set(ref int target, int value)
    {
        target = value;
    }

    private static void SetLater(int value, ref int target)
    {
        target = value;
    }

    private static int Next()
    {
        counter++;
        Trace.Step("Next " + counter);
        return counter;
    }

    private static void ElementStores()
    {
        Console.WriteLine("element stores");
        int[] a = new int[3];
        Trace.Ints("array", a)[Trace.Int("index", 1)] = Trace.Int("value", 5);
        a[2] = Trace.Int("value", 6);
        int i = 0;
        a[i] = Trace.Int("value", 7);
        Show(a);

        shared[Trace.Int("index", 2)] = Trace.Int("value", 8);
        shared[0] = Next();
        shared[Next() - 1] = Next();
        Show(shared);
    }

    private static void StoresThatChangeTheirOperands()
    {
        Console.WriteLine("stores that change their own operands");
        int[] a = new int[4];
        int i = 0;
        a[i] = i++;
        a[i] = ++i;
        a[i++] = i;
        a[i] = i = 0;
        Show(a);
        Console.WriteLine("  i " + i);

        int[] first = a;
        int[] second = new int[4];
        second[0] = 20;
        a[3] = (a = second)[0] + 9;
        Show(first);
        Show(second);

        Box box = new Box();
        Box start = box;
        Box other = new Box();
        other.Value = 5;
        box.Value = (box = other).Value + 10;
        Console.WriteLine("  " + start.Value + " " + other.Value);
    }

    private static void FieldStores()
    {
        Console.WriteLine("field stores");
        Box box = new Box();
        Trace.Object("object", box).Value = Trace.Int("value", 3);
        box.Value = box.Value + Trace.Int("value", 4);
        keeper.Value = Next();
        keeper.Value = keeper.Value + Next();
        Console.WriteLine("  " + box.Value + " " + keeper.Value);
    }

    private static void NestedStores()
    {
        Console.WriteLine("nested stores");
        Box outer = new Box();
        outer.Inner = new Box();
        Trace.Object("outer", outer).Inner.Value = Trace.Int("value", 1);
        Trace.Object("outer", outer).Corner.X = Trace.Int("value", 2);
        outer.Corner.Y = Trace.Int("value", 3);

        Point[] points = new Point[2];
        Trace.Points("points", points)[Trace.Int("index", 1)].X = Trace.Int("value", 4);
        points[0].Y = Trace.Int("value", 5);

        int[][] rows = new int[2][];
        rows[0] = new int[2];
        rows[1] = new int[2];
        Trace.Rows("rows", rows)[Trace.Int("row", 1)][Trace.Int("column", 0)] = Trace.Int("value", 6);
        rows[0][1] = Trace.Int("value", 7);

        Console.WriteLine("  " + outer.Inner.Value + " " + outer.Corner.X + " " + outer.Corner.Y
            + " " + points[1].X + " " + points[0].Y + " " + rows[1][0] + " " + rows[0][1]);
    }

    private static void Calls()
    {
        Console.WriteLine("calls");
        Box box = new Box();
        Trace.Object("receiver", box).Take(Trace.Int("first", 1), Trace.Int("second", 2));
        box.Take(box.Value, Trace.Int("second", 5));
        box.Take(Trace.Int("first", 3), box.Value);

        Point[] points = new Point[2];
        Trace.Points("points", points)[Trace.Int("index", 0)].Move(Trace.Int("by", 3));
        points[0].Move(Trace.Int("by", 4));

        int[] a = new int[2];
        Set(ref Trace.Ints("array", a)[Trace.Int("index", 1)], Trace.Int("value", 9));
        SetLater(Trace.Int("value", 8), ref a[Trace.Int("index", 0)]);
        Console.WriteLine("  " + box.Value + " " + points[0].X + " " + a[0] + " " + a[1]);
    }

    private static void CompoundAssignments()
    {
        Console.WriteLine("compound assignments and increments");
        int[] a = new int[3];
        Trace.Ints("array", a)[Trace.Int("index", 1)] += Trace.Int("value", 3);
        Trace.Ints("array", a)[Trace.Int("index", 1)]++;
        int old = Trace.Ints("array", a)[Trace.Int("index", 1)]--;
        Console.WriteLine("  old " + old);

        Box box = new Box();
        Trace.Object("object", box).Value += Trace.Int("value", 2);
        Trace.Object("object", box).Value++;

        string[] names = new string[] { "a", "b" };
        Trace.Texts("names", names)[Trace.Int("index", 1)] += Trace.Text("suffix", "!");

        a[0] = a[1]++;
        int k = 2;
        a[k] = 4;
        a[k] = a[k]++ + a[k];
        a[k] += a[k]++;
        box.Value = box.Value++ + box.Value;
        Show(a);
        Console.WriteLine("  " + box.Value + " " + names[1]);
    }

    private static void PropertiesAndIndexers()
    {
        Console.WriteLine("properties and indexers");
        Box box = new Box();
        Trace.Object("object", box).Hidden = Trace.Int("value", 1);
        Trace.Object("object", box).Hidden += Trace.Int("value", 2);
        Trace.Object("object", box).Hidden++;
        Trace.Object("object", box)[Trace.Int("index", 2)] = Trace.Int("value", 3);
        Trace.Object("object", box)[Trace.Int("index", 2)] += Trace.Int("value", 4);
        int old = Trace.Object("object", box)[Trace.Int("index", 2)]++;
        Console.WriteLine("  old " + old);
    }

    private static void Delegates()
    {
        Console.WriteLine("delegates");
        Combine add = Add;
        int sum = Trace.Function("delegate", add)(Trace.Int("first", 1), Trace.Int("second", 2));
        Combine[] table = new Combine[] { Add };
        sum += table[Trace.Int("index", 0)](Trace.Int("first", 3), Trace.Int("second", 4));
        Console.WriteLine("  " + sum);
    }

    // Nothing here has a side effect in an operand, a value or an argument, so nothing has to be
    // put in order. The tests read the generated C of this method (EvaluationOrderTests): it is
    // one statement for each of these lines, without temporaries.
    private static int Plain(int[] a, int[] b, Box box, Box other, int i, int j)
    {
        a[i] = b[j];
        a[j] = i + j;
        box.Value = other.Value;
        box.Corner.X = a[i];
        box.Take(a[i], other.Value);
        return a[i] + box.Value;
    }

    // The value and the arguments have side effects here, and the store and the call check their
    // target: each line costs one temporary per operand that has to be complete before the check.
    private static void Ordered(int[] a, Box box, int i)
    {
        a[i] = Next();
        box.Value = Next();
        box.Take(Next(), i);
    }

    public static void Main()
    {
        ElementStores();
        StoresThatChangeTheirOperands();
        FieldStores();
        NestedStores();
        Calls();
        CompoundAssignments();
        PropertiesAndIndexers();
        Delegates();

        Console.WriteLine("plain");
        int[] left = new int[] { 1, 2, 3 };
        int[] right = new int[] { 10, 20, 30 };
        Box target = new Box();
        Box source = new Box();
        source.Value = 7;
        Console.WriteLine("  " + Plain(left, right, target, source, 0, 2));
        Show(left);
        Ordered(left, target, 1);
        Show(left);
        Console.WriteLine("  " + target.Value);
    }
}

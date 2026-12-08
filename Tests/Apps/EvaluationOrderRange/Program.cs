using System;

// What has already happened when a range check fails. C# specifies it:
//
//   - A store to an array element evaluates the array, the index and the value first and fails
//     afterwards.
//   - Everything that needs the element itself first fails at once, before the operands to its
//     right run: reading it, compound assignment and increment, a store into a struct element or
//     through a row of a jagged array, a call on a struct element, passing it by reference.
//
// Every case prints what ran and then the exception it ended with.
//
// The program indexes out of range on purpose, so it needs bounds checks
// (required-options.txt). Nothing in it is null, so it means the same with and without
// null checks.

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
    public int[] Slots = new int[2];
    public Point[] Corners = new Point[2];
}

public delegate void Case();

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

    public static int Fail(string name)
    {
        Step(name);
        throw new InvalidOperationException(name);
    }
}

public static class Program
{
    private static int[] ints = new int[3];
    private static string[] texts = new string[] { "a", "b" };
    private static Point[] points = new Point[2];
    private static int[][] rows = new int[2][];
    private static Box box = new Box();
    private static int five = 5;
    private static int minus = -1;

    private static int Add(int first, int second)
    {
        Trace.Step("Add " + first + " " + second);
        return first + second;
    }

    private static void Set(ref int target, int value)
    {
        Trace.Step("Set " + value);
        target = value;
    }

    private static void SetLater(int value, ref int target)
    {
        Trace.Step("SetLater " + value);
        target = value;
    }

    private static void Run(string name, Case body)
    {
        Console.WriteLine(name);
        try
        {
            body();
            Console.WriteLine("  no exception");
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("  index out of range");
        }
        catch (InvalidOperationException e)
        {
            Console.WriteLine("  invalid operation: " + e.Message);
        }
    }

    // Stores: the value is evaluated, then the store fails.

    private static void ElementStore() { ints[five] = Trace.Int("value", 1); }
    private static void ElementStoreNegative() { ints[minus] = Trace.Int("value", 1); }
    private static void ElementStoreIndex() { ints[Trace.Int("index", 3)] = Trace.Int("value", 1); }
    private static void ElementStoreText() { texts[five] = Trace.Text("value", "x"); }
    private static void ElementStoreFails() { ints[five] = Trace.Fail("value fails"); }
    private static void ElementStoreLocal()
    {
        int[] local = new int[2];
        int i = 2;
        local[i] = i = Trace.Int("value", 0);
    }
    private static void ElementStoreParameter(int[] array, int index) { array[index] = Trace.Int("value", 1); }
    private static void ElementStoreParameterCase() { ElementStoreParameter(ints, 3); }
    private static void ElementStoreOfField() { box.Slots[five] = Trace.Int("value", 1); }
    private static void ElementStoreInRow() { rows[0][five] = Trace.Int("value", 1); }
    private static void ElementStoreIncrement()
    {
        int i = 2;
        ints[i + 1] = i++;
        Trace.Step("not reached");
    }
    private static void ElementStoreNew() { ints[five] = new Box().Slots[Trace.Int("index", 0)]; }

    // Reads and addresses: the failure comes before the operands on the right.

    private static void ElementRead() { Add(ints[five], Trace.Int("second", 2)); }
    private static void ElementReadIndex() { Add(ints[Trace.Int("index", 3)], Trace.Int("second", 2)); }
    private static void ElementReadLate() { Add(Trace.Int("first", 1), ints[five]); }
    private static void ElementCompound() { ints[five] += Trace.Int("value", 1); }
    private static void ElementCompoundIndex() { ints[Trace.Int("index", 3)] += Trace.Int("value", 1); }
    private static void ElementCompoundText() { texts[five] += Trace.Text("value", "x"); }
    private static void ElementIncrement() { ints[Trace.Int("index", 3)]++; }
    private static void ElementDecrement() { Add(--ints[five], Trace.Int("second", 2)); }
    private static void StructElementStore() { points[five].X = Trace.Int("value", 1); }
    private static void StructElementStoreIndex() { points[Trace.Int("index", 2)].Y = Trace.Int("value", 1); }
    private static void StructElementOfField() { box.Corners[five].X = Trace.Int("value", 1); }
    private static void StructElementCall() { points[five].Move(Trace.Int("by", 1)); }
    private static void RowStore() { rows[five][0] = Trace.Int("value", 1); }
    private static void RowStoreIndex() { rows[Trace.Int("row", 2)][Trace.Int("column", 0)] = Trace.Int("value", 1); }
    private static void ByReference() { Set(ref ints[five], Trace.Int("value", 1)); }
    private static void ByReferenceLate() { SetLater(Trace.Int("value", 1), ref ints[five]); }
    private static void StoreFromElement() { ints[0] = ints[five] + Trace.Int("value", 1); }

    // The same through parameters, which no call can change behind the method's back.

    private static void InParameters(int[] array, Point[] points, int index)
    {
        Run2("struct element store of a parameter", array, points, index, 0);
        Run2("struct element call of a parameter", array, points, index, 1);
        Run2("by reference of a parameter", array, points, index, 2);
        Run2("element compound of a parameter", array, points, index, 3);
        Run2("element increment of a parameter", array, points, index, 4);
        Run2("element store of a parameter", array, points, index, 5);
    }

    private static void Run2(string name, int[] array, Point[] points, int index, int which)
    {
        Console.WriteLine(name);
        try
        {
            switch (which)
            {
                case 0: points[index].X = Trace.Int("value", 1); break;
                case 1: points[index].Move(Trace.Int("by", 1)); break;
                case 2: Set(ref array[index], Trace.Int("value", 1)); break;
                case 3: array[index] += Trace.Int("value", 1); break;
                case 4: Add(array[index]++, Trace.Int("second", 2)); break;
                default: array[index] = Trace.Int("value", 1); break;
            }
            Console.WriteLine("  no exception");
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("  index out of range");
        }
    }

    public static void Main()
    {
        rows[0] = new int[2];
        rows[1] = new int[2];

        Console.WriteLine("stores check after the value");
        Run("element", ElementStore);
        Run("element, negative index", ElementStoreNegative);
        Run("element with index", ElementStoreIndex);
        Run("element of strings", ElementStoreText);
        Run("element, value fails", ElementStoreFails);
        Run("element of a local", ElementStoreLocal);
        Run("element of a parameter", ElementStoreParameterCase);
        Run("element of an array in a field", ElementStoreOfField);
        Run("element in a row", ElementStoreInRow);
        Run("element, value increments", ElementStoreIncrement);
        Run("element, value creates an object", ElementStoreNew);

        Console.WriteLine("reads and addresses check at once");
        Run("element read", ElementRead);
        Run("element read with index", ElementReadIndex);
        Run("element read last", ElementReadLate);
        Run("element compound", ElementCompound);
        Run("element compound with index", ElementCompoundIndex);
        Run("element compound of strings", ElementCompoundText);
        Run("element increment", ElementIncrement);
        Run("element decrement", ElementDecrement);
        Run("struct element store", StructElementStore);
        Run("struct element store with index", StructElementStoreIndex);
        Run("struct element of an array in a field", StructElementOfField);
        Run("struct element call", StructElementCall);
        Run("row store", RowStore);
        Run("row store with index", RowStoreIndex);
        Run("by reference", ByReference);
        Run("by reference last", ByReferenceLate);
        Run("store from an element", StoreFromElement);
        InParameters(ints, points, 7);

        Console.WriteLine("nothing was stored");
        Console.WriteLine("  " + ints[0] + " " + ints[1] + " " + ints[2] + " " + texts[0] + texts[1]
            + " " + points[0].X + " " + points[1].Y + " " + rows[0][0] + " " + rows[1][1]);
    }
}

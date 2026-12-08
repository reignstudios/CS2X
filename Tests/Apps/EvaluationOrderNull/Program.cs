using System;

// What has already happened when a null check fails. C# specifies it:
//
//   - A store to an array element or to a field of an object, and a call on an object (a method,
//     a property or indexer accessor, a delegate), evaluate the index, the value and the arguments
//     first and fail afterwards.
//   - Everything that has to read through the reference first fails at once, before the operands
//     to its right run: reading a field or an element, compound assignment and increment, a store
//     into a struct held in a field or an element, a call on such a struct, passing a field or an
//     element by reference.
//
// Every case prints what ran and then the exception it ended with.
//
// The program dereferences null on purpose, so it needs null checks (required-options.txt).
// Every index is in range, so it means the same with and without bounds checks.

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
    public string Name;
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

    public virtual int Measure(int scale)
    {
        Trace.Step("Measure " + scale);
        return Value * scale;
    }
}

public class Crate : Box
{
    public override int Measure(int scale)
    {
        Trace.Step("Crate.Measure " + scale);
        return scale;
    }
}

public delegate int Combine(int first, int second);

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
    // Never assigned: all of these stay null.
    private static int[] noInts;
    private static string[] noTexts;
    private static Point[] noPoints;
    private static int[][] noRows;
    private static Box noBox;
    private static Crate noCrate;
    private static Combine noFunction;
    private static string noText;

    private static int[] ints = new int[3];
    private static int[][] rows = new int[2][];
    private static Box box = new Box();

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
        catch (NullReferenceException)
        {
            Console.WriteLine("  null reference");
        }
        catch (InvalidOperationException e)
        {
            Console.WriteLine("  invalid operation: " + e.Message);
        }
    }

    // Stores: the value is evaluated, then the store fails.

    private static void ElementStore() { noInts[0] = Trace.Int("value", 1); }
    private static void ElementStoreIndex() { noInts[Trace.Int("index", 1)] = Trace.Int("value", 1); }
    private static void ElementStoreText() { noTexts[1] = Trace.Text("value", "x"); }
    private static void ElementStoreFails() { noInts[0] = Trace.Fail("value fails"); }
    private static void ElementStoreLocal()
    {
        int[] local = null;
        int i = 0;
        local[i] = i = Trace.Int("value", 2);
    }
    private static void ElementStoreParameter(int[] array, int index) { array[index] = Trace.Int("value", 1); }
    private static void ElementStoreParameterCase() { ElementStoreParameter(null, 2); }
    private static void FieldStore() { noBox.Value = Trace.Int("value", 1); }
    private static void FieldStoreText() { noBox.Name = Trace.Text("value", "x"); }
    private static void FieldStoreFails() { noBox.Value = Trace.Fail("value fails"); }
    private static void FieldStoreInherited() { noCrate.Value = Trace.Int("value", 1); }
    private static void FieldStoreThroughField() { box.Inner.Value = Trace.Int("value", 1); }
    private static void ElementStoreThroughRow() { rows[1][0] = Trace.Int("value", 1); }
    private static void ElementStoreNew() { noInts[0] = new Box().Measure(Trace.Int("scale", 2)); }

    // Calls: the arguments are evaluated, then the call fails.

    private static void Call() { noBox.Take(Trace.Int("first", 1), Trace.Int("second", 2)); }
    private static void CallFails() { noBox.Take(Trace.Int("first", 1), Trace.Fail("second fails")); }
    private static void CallVirtual() { noBox.Measure(Trace.Int("scale", 3)); }
    private static void CallOverride() { noCrate.Measure(Trace.Int("scale", 3)); }
    private static void CallThroughField() { box.Inner.Take(Trace.Int("first", 1), Trace.Int("second", 2)); }
    private static void CallNested() { noBox.Take(Add(Trace.Int("first", 1), 1), Trace.Int("second", 2)); }
    private static void CallOnString() { Console.WriteLine(noText.Substring(Trace.Int("start", 1))); }
    private static void DelegateCall() { noFunction(Trace.Int("first", 1), Trace.Int("second", 2)); }
    private static void DelegateCallLocal()
    {
        Combine function = null;
        int sum = function(Trace.Int("first", 1), Trace.Int("second", 2));
        Console.WriteLine("  " + sum);
    }
    private static void PropertySet() { noBox.Hidden = Trace.Int("value", 1); }
    private static void PropertyGet() { Add(Trace.Int("first", 1), noBox.Hidden); }
    private static void IndexerSet() { noBox[Trace.Int("index", 1)] = Trace.Int("value", 2); }
    private static void IndexerGet() { Add(noBox[Trace.Int("index", 1)], Trace.Int("second", 2)); }

    // Reads and addresses: the failure comes before the operands on the right.

    private static void ElementRead() { Add(noInts[0], Trace.Int("second", 2)); }
    private static void ElementReadIndex() { Add(noInts[Trace.Int("index", 1)], Trace.Int("second", 2)); }
    private static void ElementReadLate() { Add(Trace.Int("first", 1), noInts[0]); }
    private static void FieldRead() { Add(noBox.Value, Trace.Int("second", 2)); }
    private static void FieldReadLate() { Add(Trace.Int("first", 1), noBox.Value); }
    private static void LengthRead() { Add(noInts.Length, Trace.Int("second", 2)); }
    private static void ElementCompound() { noInts[0] += Trace.Int("value", 1); }
    private static void ElementCompoundIndex() { noInts[Trace.Int("index", 1)] += Trace.Int("value", 1); }
    private static void ElementCompoundText() { noTexts[0] += Trace.Text("value", "x"); }
    private static void ElementIncrement() { noInts[Trace.Int("index", 1)]++; }
    private static void FieldCompound() { noBox.Value += Trace.Int("value", 1); }
    private static void FieldCompoundText() { noBox.Name += Trace.Text("value", "x"); }
    private static void PropertyCompound() { noBox.Hidden += Trace.Int("value", 1); }
    private static void IndexerCompound() { noBox[Trace.Int("index", 1)] += Trace.Int("value", 2); }
    private static void StructFieldStore() { noBox.Corner.X = Trace.Int("value", 1); }
    private static void StructElementStore() { noPoints[Trace.Int("index", 1)].X = Trace.Int("value", 1); }
    private static void StructElementCall() { noPoints[0].Move(Trace.Int("by", 1)); }
    private static void StructFieldCall() { noBox.Corner.Move(Trace.Int("by", 1)); }
    private static void InnerFieldStore() { noBox.Inner.Value = Trace.Int("value", 1); }
    private static void RowStore() { noRows[Trace.Int("row", 0)][Trace.Int("column", 1)] = Trace.Int("value", 1); }
    private static void ByReference() { Set(ref noInts[0], Trace.Int("value", 1)); }
    private static void ByReferenceField() { Set(ref noBox.Value, Trace.Int("value", 1)); }
    private static void ByReferenceLate() { SetLater(Trace.Int("value", 1), ref noInts[0]); }

    // The same through parameters, which no call can change behind the method's back.

    private static void InParameters(int[] array, Point[] points, Box box)
    {
        Run2("struct element store of a parameter", array, points, box, 0);
        Run2("struct element call of a parameter", array, points, box, 1);
        Run2("struct field store of a parameter", array, points, box, 2);
        Run2("struct field call of a parameter", array, points, box, 3);
        Run2("by reference of a parameter", array, points, box, 4);
        Run2("field by reference of a parameter", array, points, box, 5);
        Run2("element compound of a parameter", array, points, box, 6);
        Run2("field increment of a parameter", array, points, box, 7);
        Run2("length of a parameter", array, points, box, 8);
    }

    private static void Run2(string name, int[] array, Point[] points, Box box, int which)
    {
        Console.WriteLine(name);
        try
        {
            switch (which)
            {
                case 0: points[0].X = Trace.Int("value", 1); break;
                case 1: points[0].Move(Trace.Int("by", 1)); break;
                case 2: box.Corner.X = Trace.Int("value", 1); break;
                case 3: box.Corner.Move(Trace.Int("by", 1)); break;
                case 4: Set(ref array[0], Trace.Int("value", 1)); break;
                case 5: Set(ref box.Value, Trace.Int("value", 1)); break;
                case 6: array[0] += Trace.Int("value", 1); break;
                case 7: Add(box.Value++, Trace.Int("second", 2)); break;
                default: Add(array.Length, Trace.Int("second", 2)); break;
            }
            Console.WriteLine("  no exception");
        }
        catch (NullReferenceException)
        {
            Console.WriteLine("  null reference");
        }
    }

    public static void Main()
    {
        rows[0] = new int[2];

        Console.WriteLine("stores check after the value");
        Run("element", ElementStore);
        Run("element with index", ElementStoreIndex);
        Run("element of strings", ElementStoreText);
        Run("element, value fails", ElementStoreFails);
        Run("element of a local", ElementStoreLocal);
        Run("element of a parameter", ElementStoreParameterCase);
        Run("field", FieldStore);
        Run("field of strings", FieldStoreText);
        Run("field, value fails", FieldStoreFails);
        Run("inherited field", FieldStoreInherited);
        Run("field through a null field", FieldStoreThroughField);
        Run("element through a null row", ElementStoreThroughRow);
        Run("element, value creates an object", ElementStoreNew);

        Console.WriteLine("calls check after the arguments");
        Run("method", Call);
        Run("method, argument fails", CallFails);
        Run("virtual method", CallVirtual);
        Run("overridden method", CallOverride);
        Run("method through a null field", CallThroughField);
        Run("method with nested call", CallNested);
        Run("method of string", CallOnString);
        Run("delegate", DelegateCall);
        Run("local delegate", DelegateCallLocal);
        Run("property setter", PropertySet);
        Run("property getter", PropertyGet);
        Run("indexer setter", IndexerSet);
        Run("indexer getter", IndexerGet);

        Console.WriteLine("reads and addresses check at once");
        Run("element read", ElementRead);
        Run("element read with index", ElementReadIndex);
        Run("element read last", ElementReadLate);
        Run("field read", FieldRead);
        Run("field read last", FieldReadLate);
        Run("length", LengthRead);
        Run("element compound", ElementCompound);
        Run("element compound with index", ElementCompoundIndex);
        Run("element compound of strings", ElementCompoundText);
        Run("element increment", ElementIncrement);
        Run("field compound", FieldCompound);
        Run("field compound of strings", FieldCompoundText);
        Run("property compound", PropertyCompound);
        Run("indexer compound", IndexerCompound);
        Run("struct field store", StructFieldStore);
        Run("struct element store", StructElementStore);
        Run("struct element call", StructElementCall);
        Run("struct field call", StructFieldCall);
        Run("field of a null object's field", InnerFieldStore);
        Run("element of a null array's row", RowStore);
        Run("by reference", ByReference);
        Run("field by reference", ByReferenceField);
        Run("by reference last", ByReferenceLate);
        InParameters(null, null, null);
    }
}

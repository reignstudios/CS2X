using System;

// The program of AccessorWriteTests: one method for each write the tests look at in the
// IntermediateSyntax. It is loaded, not run; Tests/Apps/AccessorWrites is the program that runs.

public struct Cell
{
    public int[] Items;

    public int this[int index]
    {
        get { return Items[index]; }
        set { Items[index] = value; }
    }
}

// Accessors that change nothing but what they are asked to write.
public class Box
{
    public int A;
    public Cell Cell;
    private int total;

    public int this[int row, int column]
    {
        get { return A * row + column; }
        set { A = row + column + value; }
    }

    public int Total
    {
        get { return total; }
        set { total = value; }
    }
}

// A get accessor that can throw and that calls a method, and still changes nothing.
public class Guarded
{
    private int[] items = new int[4];

    public int this[int index]
    {
        get
        {
            if (index < 0) throw new ArgumentException("index");
            return Clamp(items[index]);
        }
        set { items[index] = value; }
    }

    private static int Clamp(int value)
    {
        return value < 0 ? 0 : value;
    }
}

// A get accessor that changes something a program can see.
public class Counting
{
    public static int Reads;
    private int[] items = new int[4];

    public int this[int index]
    {
        get { Reads++; return items[index]; }
        set { items[index] = value; }
    }

    public virtual int Level
    {
        get { return items[0]; }
        set { items[0] = value; }
    }

    public int Again(int depth)
    {
        return depth > 0 ? Again(depth - 1) : 0;
    }
}

public static class Program
{
    private static int field;
    private static Box shared;
    private static Guarded guarded;
    private static Counting counting;

    public static int Next()
    {
        field = field + 1;
        return field;
    }

    private static Box Make()
    {
        return new Box();
    }

    private static int Two(int first, int second)
    {
        return first * 10 + second;
    }

    // ---- What has one form ----------------------------------------------------------------------

    private static void Statement(Box box)
    {
        box[Next(), Next()] = Next();
    }

    private static void StatementNamed(Box box)
    {
        box[column: Next(), row: Next()] = Next();
    }

    private static int Read(Box box)
    {
        return box[Next(), Next()];
    }

    private static void Field(Box box)
    {
        box.A += Next();
    }

    // ---- The three kinds ------------------------------------------------------------------------

    private static void Compound(Box box)
    {
        box[column: Next(), row: Next()] += Next();
    }

    private static int Postfix(Box box)
    {
        return box[column: Next(), row: Next()]++;
    }

    private static int Assignment(Box box)
    {
        return box[Next(), Next()] = Next();
    }

    // ---- What a program can tell ----------------------------------------------------------------

    private static void Plain(Box box, int at)
    {
        box[at, 1] += 2;
    }

    private static void IndexThenIncrement(Box box, int at)
    {
        box[at, at++] += 3;
    }

    private static void IncrementThenIndex(Box box, int at)
    {
        box[at++, at] += 3;
    }

    private static void ValueChangesIndex(Box box, int at)
    {
        box[at, 1] += at++;
    }

    private static int ValueChangesIndexUsed(Box box, int at)
    {
        return box[at, 1] += at++;
    }

    private static void FieldReceiver()
    {
        shared[Next(), 1] += 1;
    }

    private static void FieldReceiverLocalIndex(int at)
    {
        shared[at++, 1] += 1;
    }

    private static int QuietRead()
    {
        return shared[1, 2]++;
    }

    private static int GuardedRead()
    {
        return guarded[1]++;
    }

    private static int CountingRead()
    {
        return counting[1]++;
    }

    private static void CountingReadStatement()
    {
        counting[1]++;
    }

    private static int CountingLocal(Counting box)
    {
        return box[1]++;
    }

    private static int VirtualRead()
    {
        return counting.Level++;
    }

    private static int AssignmentUsed(Box box)
    {
        return box[Next(), 1] = Next();
    }

    private static int AssignmentUsedQuiet(Box box, int at)
    {
        return box[at, 1] = 5;
    }

    private static int AssignmentUsedValueOnly(Box box, int at)
    {
        return box[at, 1] = Next();
    }

    private static int PropertyUsed()
    {
        return Make().Total = Next();
    }

    private static void PropertyCompound()
    {
        Make().Total += Next();
    }

    // ---- Receivers that are structs -------------------------------------------------------------

    private static int ElementReceiver(Cell[] cells, int at)
    {
        return cells[at][at++]++;
    }

    private static void FieldOfObjectReceiver(Box box)
    {
        box.Cell[Next()] += 1;
    }

    // ---- The choice -----------------------------------------------------------------------------

    private static int TwoWrites(Box box, int at)
    {
        return (box[at, at++] += 1) + (box[at, at++] += 2);
    }

    private static void Nested(Box box)
    {
        box[box[Next(), 1] += 1, Next()] += 1;
    }

    private static int InsideCall(Box box, int at)
    {
        return Two(second: box[at, at++] += 1, first: Next());
    }

    public static void Main()
    {
        Box box = new Box();
        Cell[] cells = new Cell[2];
        cells[1].Items = new int[4];
        box.Cell.Items = new int[4];
        shared = box;
        guarded = new Guarded();
        counting = new Counting();
        Statement(box);
        StatementNamed(box);
        Field(box);
        Compound(box);
        Plain(box, 1);
        IndexThenIncrement(box, 1);
        IncrementThenIndex(box, 1);
        ValueChangesIndex(box, 1);
        FieldReceiver();
        FieldReceiverLocalIndex(1);
        CountingReadStatement();
        PropertyCompound();
        FieldOfObjectReceiver(box);
        Nested(box);
        int total = Read(box) + Postfix(box) + Assignment(box) + ValueChangesIndexUsed(box, 1) + QuietRead() + GuardedRead();
        total = total + CountingRead() + CountingLocal(counting) + VirtualRead() + AssignmentUsed(box) + AssignmentUsedQuiet(box, 1);
        total = total + AssignmentUsedValueOnly(box, 1) + PropertyUsed() + ElementReceiver(cells, 1) + TwoWrites(box, 1) + InsideCall(box, 1);
        Console.WriteLine(total + counting.Again(2));
    }
}

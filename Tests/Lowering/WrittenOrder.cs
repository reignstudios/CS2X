using System;

// The program of WrittenOrderTests: one method for each call the tests look at in the
// IntermediateSyntax. It is loaded, not run; Tests/Apps/NamedArguments is the program that runs.

public struct Vec
{
    public int X;

    public int Grow(int by, int times)
    {
        X = X + by * times;
        return X;
    }
}

public class Box
{
    public int A;
    public int B;

    public Box(int a, int b)
    {
        A = a;
        B = b;
    }

    public Box(int both)
        : this(b: Program.Next(), a: Program.Next())
    {
    }

    public int Take(int first, int second)
    {
        return first - second;
    }

    public int Own()
    {
        return Take(second: Program.Next(), first: Program.Next());
    }

    public int this[int row, int column]
    {
        get { return A * row + column; }
        set { A = row + column + value; }
    }
}

public delegate int Combine(int first, int second);

public static class Extensions
{
    public static int Scale(this int value, int by, int add)
    {
        return value * by + add;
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

    private static Box Make()
    {
        return new Box(1, 2);
    }

    private static int Two(int first, int second)
    {
        return first * 10 + second;
    }

    private static int Three(int a, int b, int c)
    {
        return a * 100 + b * 10 + c;
    }

    private static int Optional(int a, int b = 7, int c = 9)
    {
        return a * 100 + b * 10 + c;
    }

    private static void Fill(int seed, out int result)
    {
        result = seed;
    }

    private static void Swap(ref int a, ref int b)
    {
        int held = a;
        a = b;
        b = held;
    }

    // ---- In parameter order ---------------------------------------------------------------------

    private static int InOrder()
    {
        return Two(first: Next(), second: Next()) + Two(Next(), second: Next()) + Optional(Next(), c: Next()) + Optional(a: Next());
    }

    // ---- Out of parameter order -----------------------------------------------------------------

    private static int Swapped()
    {
        return Two(second: Next(), first: Next());
    }

    private static int TwoCalls()
    {
        return Two(second: Next(), first: Next()) + Two(second: field, first: Next());
    }

    private static int Nested()
    {
        return Two(second: Two(second: Next(), first: Next()), first: Next());
    }

    private static int ThreeBackwards()
    {
        return Three(c: Next(), b: Next(), a: Next());
    }

    private static int ThreeRotated()
    {
        return Three(b: Next(), c: Next(), a: Next());
    }

    private static int ThreeLastTwo()
    {
        return Three(a: Next(), c: Next(), b: Next());
    }

    private static int LeftOut()
    {
        return Optional(c: Next(), a: Next());
    }

    // ---- What a program can tell ----------------------------------------------------------------

    private static int Constant()
    {
        return Two(second: 1, first: Next());
    }

    private static int Local(int local)
    {
        return Two(second: local, first: Next());
    }

    private static int LocalWritten(int local)
    {
        return Two(second: local, first: local++);
    }

    private static int Field()
    {
        return Two(second: field, first: Next());
    }

    private static int TwoFields(Box box)
    {
        return Two(second: box.A, first: box.B);
    }

    private static int FieldAndElement(Box box, int[] items, int i)
    {
        return Two(second: box.A, first: items[i]);
    }

    private static int Sum(int a, int b)
    {
        return Two(second: a + b, first: Next());
    }

    private static int Quotient(int a, int b)
    {
        return Two(second: a / b, first: Next());
    }

    private static int OutLocal()
    {
        int result;
        Fill(result: out result, seed: Next());
        return result;
    }

    private static int OutElement(int[] items)
    {
        Fill(result: out items[Next()], seed: Next());
        return items[0];
    }

    // ---- The forms of call ----------------------------------------------------------------------

    private static int Receiver()
    {
        return Make().Take(second: Next(), first: Next());
    }

    private static int ReceiverLocal(Box box)
    {
        return box.Take(second: Next(), first: Next());
    }

    private static int ReceiverStruct(Vec vec)
    {
        return vec.Grow(times: Next(), by: Next());
    }

    private static Box Creation()
    {
        return new Box(b: Next(), a: Next());
    }

    private static int Delegate(Combine combine)
    {
        return combine(second: Next(), first: Next());
    }

    private static int LocalFunction()
    {
        int Inner(int left, int right)
        {
            return left - right;
        }
        return Inner(right: Next(), left: Next());
    }

    private static int Extension()
    {
        return Next().Scale(add: Next(), by: Next());
    }

    private static int IndexerRead(Box box)
    {
        return box[column: Next(), row: Next()];
    }

    private static void IndexerWrite(Box box)
    {
        box[column: Next(), row: Next()] = Next();
    }

    private static void IndexerCompound(Box box)
    {
        box[column: Next(), row: Next()] += Next();
    }

    private static int IndexerIncrement(Box box)
    {
        return box[column: Next(), row: Next()]++;
    }

    private static void IndexerCompoundLocal(Box box, int at)
    {
        box[column: at, row: at++] += 1;
    }

    private static void References(int[] items)
    {
        Swap(b: ref items[Next()], a: ref items[Next()]);
    }

    public static void Main()
    {
        Box box = new Box(3);
        Vec vec = new Vec();
        int[] items = new int[8];
        int total = InOrder() + Swapped() + TwoCalls() + Nested() + ThreeBackwards() + ThreeRotated() + ThreeLastTwo() + LeftOut();
        total = total + Constant() + Local(1) + LocalWritten(1) + Field() + TwoFields(box) + FieldAndElement(box, items, 0) + Sum(1, 2) + Quotient(4, 2);
        total = total + OutLocal() + OutElement(items) + Receiver() + ReceiverLocal(box) + ReceiverStruct(vec) + Creation().A + box.Own();
        total = total + Delegate(Two) + LocalFunction() + Extension() + IndexerRead(box) + IndexerIncrement(box);
        IndexerWrite(box);
        IndexerCompound(box);
        IndexerCompoundLocal(box, 1);
        References(items);
        Console.WriteLine(total);
    }
}

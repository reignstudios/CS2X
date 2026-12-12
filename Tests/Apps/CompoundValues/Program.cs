using System;

// The value of a compound assignment and of "++" and "--" on a field, an array element, a static
// field and what a by-reference parameter refers to: "x = holder.Number += 5" gives x the value
// that was stored, and "x = holder.Count++" the value that was there, each read once.
// Tests/Threads/ThreadCompoundValues has the same groups in a program with threads.
public enum Flags
{
    None = 0,
    Read = 1,
    Write = 2,
    All = 7
}

public struct Pair
{
    public int A;
    public long B;
}

public class Holder
{
    public int Number;
    public int Count;
    public int Down;
    public long Wide;
    public ulong Huge;
    public uint Unsigned;
    public short Small;
    public byte Tiny;
    public sbyte Signed;
    public char Letter;
    public float Single;
    public double Real;
    public bool Flag;
    public Flags Flags;
    public Pair Pair;
    public Holder Next;
    public int[] Items = new int[4];
    public long[] Wides = new long[2];
    public byte[] Bytes = new byte[2];
    public Pair[] Pairs = new Pair[2];
    public static int Total;
    public static long WideTotal;

    public int Add(int value) { return Number += value; }
    public int Up() { return ++Count; }
    public int Later() { return Count++; }
}

public static class Values
{
    private static Holder Pick(Holder holder, string what) { Console.WriteLine("  pick " + what); return holder; }
    private static int Say(string what, int value) { Console.WriteLine("  " + what); return value; }
    private static int AddTo(ref int place, int value) { return place += value; }
    private static long UpWide(ref long place) { return ++place; }
    private static int LaterAt(int[] items, int at) { return items[at]--; }

    public static void Run()
    {
        Holder holder = new Holder();

        Console.WriteLine("C1 the value of a compound assignment to a field");
        int sum = holder.Number += 5;
        int product = holder.Number *= 3;
        int rest = holder.Number %= 4;
        int shifted = holder.Number <<= 4;
        int masked = holder.Number &= 0x7C;
        int mixed = holder.Number ^= 0x55;
        Console.WriteLine("  " + sum + " " + product + " " + rest + " " + shifted + " " + masked + " " + mixed + " " + holder.Number + " " + holder.Add(100) + " " + holder.Number);

        Console.WriteLine("C2 ++ and -- before and after");
        int up = ++holder.Count;
        int later = holder.Count++;
        int down = --holder.Down;
        int earlier = holder.Down--;
        Console.WriteLine("  " + up + " " + later + " " + holder.Count + " " + down + " " + earlier + " " + holder.Down + " " + holder.Up() + " " + holder.Later() + " " + holder.Count);

        Console.WriteLine("C3 every kind of number: the value is the one that was stored");
        holder.Tiny = 250;
        holder.Signed = 120;
        holder.Small = 32000;
        holder.Letter = 'x';
        holder.Unsigned = 4000000000;
        holder.Wide = 5000000000L;
        holder.Huge = 18000000000000000000UL;
        holder.Single = 1.5f;
        holder.Real = 0.25;
        int tiny = holder.Tiny += 10;
        int signed = holder.Signed += 10;
        int small = holder.Small += 1000;
        char letter = holder.Letter += (char)3;
        uint unsigned = holder.Unsigned += 500000000;
        long wide = holder.Wide *= 4000000000L;
        ulong huge = holder.Huge += 1000000000000000000UL;
        float single = holder.Single /= 4;
        double real = holder.Real -= 1;
        Console.WriteLine("  " + tiny + " " + signed + " " + small + " " + letter + " " + unsigned + " " + wide + " " + huge + " " + single + " " + real);
        int tinyUp = ++holder.Tiny;
        int tinyLater = holder.Tiny--;
        int smallUp = ++holder.Small;
        char letterUp = ++holder.Letter;
        long wideUp = ++holder.Wide;
        long wideLater = holder.Wide--;
        ulong hugeDown = --holder.Huge;
        float singleUp = ++holder.Single;
        double realLater = holder.Real++;
        Console.WriteLine("  " + tinyUp + " " + tinyLater + " " + holder.Tiny + " " + smallUp + " " + letterUp + " " + wideUp + " " + wideLater + " " + holder.Wide + " " + hugeDown + " " + singleUp + " " + realLater + " " + holder.Real);
        holder.Tiny = 255;
        holder.Signed = -128;
        int wrapped = ++holder.Tiny;
        int wrappedDown = --holder.Signed;
        holder.Bytes[1] = 0x31;
        int tinyShift = holder.Bytes[1] <<= 3;
        holder.Bytes[0] = 200;
        int tinySum = holder.Bytes[0] += 100;
        Console.WriteLine("  " + wrapped + " " + wrappedDown + " " + tinyShift + " " + tinySum + " " + holder.Bytes[0]);

        Console.WriteLine("C4 bool and enum");
        bool or = holder.Flag |= true;
        bool and = holder.Flag &= false;
        bool xor = holder.Flag ^= true;
        Flags flags = holder.Flags |= Flags.Write;
        Flags more = holder.Flags |= Flags.Read;
        Flags fewer = holder.Flags &= ~Flags.Write;
        Flags next = ++holder.Flags;
        Flags before = holder.Flags++;
        Console.WriteLine("  " + or + " " + and + " " + xor + " " + (int)flags + " " + (int)more + " " + (int)fewer + " " + (int)next + " " + (int)before + " " + (int)holder.Flags);

        Console.WriteLine("C5 the target is found before the value, and read before it");
        holder.Number = 1;
        int value = Pick(holder, "target").Number += Say("value", 9);
        int[] items = holder.Items;
        int at = 1;
        int stored = items[at++] += at;
        int element = holder.Items[Say("index", 3)] -= Say("element", 4);
        int counted = ++Pick(holder, "counted").Count;
        int after = Pick(holder, "after").Items[Say("at", 2)]++;
        holder.Number = 10;
        int self = holder.Number += holder.Number += 5;
        int reread = holder.Number += Reset(holder, 7);
        Console.WriteLine("  " + value + " " + stored + " " + items[1] + " " + at + " " + element + " " + items[3] + " " + counted + " " + after + " " + items[2] + " " + self + " " + reread + " " + holder.Number);

        Console.WriteLine("C6 statics, elements, structs and by-reference parameters");
        int total = Holder.Total += Say("total", 11);
        long wideTotal = Holder.WideTotal -= 5000000000L;
        long wideElement = holder.Wides[1] += 7000000000L;
        long wideLaterElement = holder.Wides[1]++;
        int inPair = holder.Pair.A += 3;
        long inPairs = ++holder.Pairs[1].B;
        Pair local = new Pair();
        int inLocal = local.A += 4;
        int placed = AddTo(ref holder.Number, 12);
        int kept = 0;
        int byReference = AddTo(ref kept, 13);
        long wideUpAgain = UpWide(ref holder.Wides[0]);
        int laterAt = LaterAt(items, 0);
        Console.WriteLine("  " + total + " " + Holder.Total + " " + wideTotal + " " + wideElement + " " + wideLaterElement + " " + holder.Wides[1] + " " + inPair + " " + holder.Pair.A + " " + inPairs
            + " " + inLocal + " " + placed + " " + holder.Number + " " + byReference + " " + kept + " " + wideUpAgain + " " + laterAt + " " + items[0]);

        Console.WriteLine("C7 chains, conditions and loops");
        Holder second = new Holder();
        holder.Number = 1;
        int chain = holder.Number += second.Number += 2;
        holder.Count = 0;
        int steps = 0;
        while (++holder.Count < 4) steps += holder.Count;
        while (holder.Count-- > 0) steps += 10;
        if ((holder.Number -= 3) == 0) Console.WriteLine("  zero");
        for (int i = 0; (second.Number += i) < 8; i++) steps += 100;
        holder.Next = second;
        int through = holder.Next.Number *= 2;
        Console.WriteLine("  " + chain + " " + steps + " " + holder.Count + " " + holder.Number + " " + second.Number + " " + through);
    }

    private static int Reset(Holder holder, int value) { holder.Number = 0; return value; }
}
public static class Program
{
    public static void Main()
    {
        Values.Run();
    }
}
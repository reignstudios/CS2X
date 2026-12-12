using System;
using System.Threading;

// The value of a compound assignment and of "++" and "--" where another thread writes the same
// place: "x = holder.Number |= 1" gives the value that was stored, with the bit, whatever the
// other thread has put into holder.Number by then, because the place is not read again for the
// value; and "x = holder.Count++" gives the value the new one was made from. A program that
// reads the place again gets a value without the bit, or a count of 0, sooner or later. Nothing
// here needs two threads to take turns, so it also runs where a thread runs to its end once it
// has begun (nested emulation). The groups of Values.Run are those of Tests/Apps/CompoundValues,
// here in a program that can start a thread.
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
public class Writer
{
    private readonly Holder _holder;
    private readonly int _rounds;

    public Writer(Holder holder, int rounds)
    {
        _holder = holder;
        _rounds = rounds;
    }

    // Everything the readers change is put back to nothing, over and over.
    public void Run()
    {
        Holder holder = _holder;
        for (int i = 0; i < _rounds; i++)
        {
            holder.Number = 0;
            holder.Count = 0;
            holder.Down = 0;
            holder.Wide = 0;
            holder.Real = 0;
            holder.Tiny = 0;
            holder.Flags = Flags.None;
            holder.Flag = false;
            holder.Items[1] = 0;
            holder.Items[2] = 0;
            holder.Items[3] = 0;
            holder.Wides[1] = 0;
            holder.Pair.A = 0;
            Holder.Total = 0;
        }
    }
}

public class Reader
{
    private readonly Holder _holder;
    private readonly int _rounds;
    private readonly int _own;
    public int Wrong;
    public int Rounds;

    public Reader(Holder holder, int rounds, int own)
    {
        _holder = holder;
        _rounds = rounds;
        _own = own;
    }

    private static int Or(ref int place, int bits) { return place |= bits; }

    public void Run()
    {
        Holder holder = _holder;
        int[] items = holder.Items;
        for (int i = 0; i < _rounds; i++)
        {
            // What is stored has the bit, or is at least what was added: the other thread only writes nothing.
            int number = holder.Number |= 1;
            if ((number & 1) == 0) Wrong++;
            int sum = holder.Number += 4;
            if (sum < 4) Wrong++;
            long wide = holder.Wide += 5000000000L;
            if (wide < 5000000000L) Wrong++;
            double real = holder.Real += 1.5;
            if (real < 1.5) Wrong++;
            int tiny = holder.Tiny |= 0x80;
            if (tiny < 0x80) Wrong++;
            Flags flags = holder.Flags |= Flags.Write;
            if ((flags & Flags.Write) == 0) Wrong++;
            if (!(holder.Flag |= true)) Wrong++;
            int down = holder.Down -= 2;
            if (down > -2) Wrong++;

            // Elements, a static field, a field of a struct and a by-reference parameter.
            if ((items[1] |= 2) == 0) Wrong++;
            if ((holder.Wides[1] += 7000000000L) < 7000000000L) Wrong++;
            if ((Holder.Total |= 4) == 0) Wrong++;
            if ((holder.Pair.A += 3) < 3) Wrong++;
            if (Or(ref holder.Number, 8) == 0) Wrong++;
            if (holder.Add(16) < 16) Wrong++;

            // "++" and "--" before: the value that was stored. After: the value that was there.
            int up = ++holder.Count;
            if (up < 1) Wrong++;
            if (holder.Up() < 1) Wrong++;
            int minus = --holder.Down;
            if (minus > -1) Wrong++;
            int later = holder.Count++;
            if (later < 0) Wrong++;
            if (holder.Later() < 0) Wrong++;
            if (items[1]++ < 0) Wrong++;

            // An element only this thread counts in, and the other one puts back to nothing: what
            // is there after "++" is one more than the value "++" gave, or nothing. Never one
            // more than something else, which is what reading the element twice makes of it.
            int before = items[_own]++;
            int now = items[_own];
            if (now != 0 && now != before + 1) Wrong++;
            int after = ++items[_own];
            now = items[_own];
            if (after < 1 || (now != 0 && now != after)) Wrong++;
            int added = items[_own] += 3;
            now = items[_own];
            if (added < 3 || (now != 0 && now != added)) Wrong++;
            Rounds++;
        }
    }
}

public static class Program
{
    public static void Main()
    {
        const int rounds = 30000;

        Holder holder = new Holder();
        Writer writer = new Writer(holder, rounds * 20);
        Reader first = new Reader(holder, rounds, 2);
        Reader second = new Reader(holder, rounds, 3);

        Thread writing = new Thread(writer.Run);
        Thread reading = new Thread(first.Run);
        writing.Start();
        reading.Start();
        second.Run();
        writing.Join();
        reading.Join();

        Console.WriteLine("rounds " + first.Rounds + " " + second.Rounds);
        Console.WriteLine("wrong " + first.Wrong + " " + second.Wrong);

        // With no other thread running, and the static field as it was before the threads.
        Holder.Total = 0;
        Values.Run();
    }
}
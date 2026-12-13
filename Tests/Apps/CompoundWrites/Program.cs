using System;

// Compound assignments and "++" and "--" with a built-in operator, on every kind of place and of
// number: as a statement, and with the value used where the place is a variable of the method.
// What the place is found with is evaluated once, before the right-hand value; the place is
// read once and written once; the new value is made in the type of the operation and converted
// to the type of the place. (A value that is used from a field, an element or a by-reference
// parameter is Tests/Apps/CompoundValues.) No result leaves the range of its type here: what a
// target does with one that does is Tests/Runtime/Numbers.
public enum Marks
{
    None = 0,
    First = 1,
    Second = 2,
    Third = 4
}

public struct Pair
{
    public int A;
    public long B;
}

public struct Wrap
{
    public Pair Inner;
    public byte Small;
}

public class Holder
{
    public int Number;
    public long Wide;
    public ulong Huge;
    public uint Unsigned;
    public short Small;
    public ushort Word;
    public byte Tiny;
    public sbyte Signed;
    public char Letter;
    public float Single;
    public double Real;
    public bool Flag;
    public Marks Marks;
    public Pair Pair;
    public Wrap Wrap;
    public Holder Next;
    public int Auto { get; set; }
    public int[] Items = new int[6];
    public long[] Wides = new long[3];
    public byte[] Bytes = new byte[3];
    public uint[] Unsigneds = new uint[2];
    public Pair[] Pairs = new Pair[3];
    public int[][] Rows = new int[2][];
    public static int Total;
    public static uint Count;
    public static Pair Shared;

    public void Step(int by)
    {
        Number += by;
        Wide -= by;
        Tiny++;
        Pair.A *= 2;
        Auto += by;
    }
}

public static class Program
{
    private static int calls;

    private static Holder Pick(Holder holder, string what) { Console.WriteLine("  pick " + what); return holder; }
    private static int Say(string what, int value) { Console.WriteLine("  " + what); return value; }
    private static int Next() { return ++calls; }
    private static void Bump(ref int place, int by) { place += by; place++; place <<= 1; }
    private static void BumpWide(ref long place) { place *= 3; place--; }
    private static void BumpPair(ref Pair pair) { pair.A += 7; pair.B++; }
    private static void Set(out int place, int value) { place = value; place %= 7; }
    private static int Twice(int value) { value *= 2; return value; }

    private static void Locals()
    {
        Console.WriteLine("W1 a variable of the method, every operator");
        int number = 7;
        number += 5;
        number -= 2;
        number *= 9;
        number /= 4;
        number %= 13;
        number <<= 3;
        number >>= 1;
        number |= 0x41;
        number &= 0x6F;
        number ^= 0x15;
        Console.WriteLine("  " + number);
        int negative = -77;
        negative /= 4;
        int rest = -77;
        rest %= 10;
        int down = -77;
        down >>= 2;
        int divisor = -1;
        int over = 12345;
        over /= divisor;
        int left = 12345;
        left %= divisor;
        Console.WriteLine("  " + negative + " " + rest + " " + down + " " + over + " " + left);

        Console.WriteLine("W2 ++ and -- as statements and as values");
        int counter = 3;
        counter++;
        ++counter;
        counter--;
        int before = counter++;
        int after = ++counter;
        int earlier = counter--;
        int later = --counter;
        Console.WriteLine("  " + counter + " " + before + " " + after + " " + earlier + " " + later);
        int a = 5;
        int b = a++ + a++;
        int c = a-- - --a;
        int d = (a += 4) * (a -= 1);
        int e = a;
        e += e++;
        int f = 2;
        f = f++ + ++f;
        Console.WriteLine("  " + a + " " + b + " " + c + " " + d + " " + e + " " + f);
        int n = 4;
        int rounds = 0;
        while (n-- > 0) rounds += n;
        int m = 0;
        do { rounds -= 1; } while (++m < 3);
        Console.WriteLine("  " + n + " " + rounds + " " + m);
        int i;
        int j;
        int steps = 0;
        for (i = 0, j = 10; i < j; i += 2, j--) steps++;
        Console.WriteLine("  " + i + " " + j + " " + steps + " " + Twice(steps));
    }

    private static void Numbers()
    {
        Console.WriteLine("W3 every kind of number in a variable");
        byte tiny = 200;
        tiny += 10;
        sbyte signed = 100;
        signed += 10;
        short small = 31000;
        small += 1000;
        ushort word = 64000;
        word += 1000;
        char letter = 'x';
        letter += (char)3;
        uint unsigned = 3000000000;
        unsigned += 500000000;
        long wide = 5000000000L;
        wide *= 400000000L;
        ulong huge = 17000000000000000000UL;
        huge += 1000000000000000000UL;
        Console.WriteLine("  " + tiny + " " + signed + " " + small + " " + word + " " + letter + " " + unsigned + " " + wide + " " + huge);
        float single = 1.5f;
        single /= 4;
        single += 2;
        double real = 0.25;
        real -= 1;
        real *= 8;
        single++;
        real--;
        Console.WriteLine("  " + (int)(single * 1000) + " " + (int)(real * 1000));
        tiny = 254;
        tiny++;
        signed = -127;
        signed--;
        small = -32767;
        small--;
        word = 1;
        word--;
        letter = 'a';
        letter++;
        unsigned = 4000000000;
        unsigned--;
        huge = 18000000000000000000UL;
        huge--;
        wide = -1;
        wide++;
        Console.WriteLine("  " + tiny + " " + signed + " " + small + " " + word + " " + letter + " " + unsigned + " " + huge + " " + wide);

        Console.WriteLine("W4 division, remainder and shifts of unsigned and small numbers");
        uint big = 4000000000;
        big /= 3;
        uint bigRest = 4000000000;
        bigRest %= 7;
        uint bigBy = 4000000000;
        uint bigDivisor = 3000000000;
        bigBy /= bigDivisor;
        uint bigLeft = 4000000000;
        bigLeft %= bigDivisor;
        uint bigDown = 4000000000;
        bigDown >>= 3;
        ulong most = 18000000000000000000UL;
        most /= 7;
        ulong mostRest = 18000000000000000000UL;
        mostRest %= 1000000007;
        ulong mostDown = 18000000000000000000UL;
        mostDown >>= 5;
        Console.WriteLine("  " + big + " " + bigRest + " " + bigBy + " " + bigLeft + " " + bigDown + " " + most + " " + mostRest + " " + mostDown);
        byte part = 0xF4;
        part >>= 2;
        byte quarter = 250;
        quarter /= 4;
        byte tail = 250;
        tail %= 7;
        byte up = 0x11;
        up <<= 3;
        sbyte low = -100;
        low >>= 2;
        sbyte lowBy = -100;
        lowBy /= 3;
        short mid = -30000;
        mid >>= 4;
        ushort top = 60000;
        top >>= 4;
        ushort topBy = 60000;
        topBy /= 7;
        long far = -5000000000L;
        far >>= 3;
        far /= 7;
        far %= 100000;
        Console.WriteLine("  " + part + " " + quarter + " " + tail + " " + up + " " + low + " " + lowBy + " " + mid + " " + top + " " + topBy + " " + far);

        Console.WriteLine("W5 bool and enum");
        bool flag = false;
        flag |= true;
        bool both = true;
        both &= false;
        bool other = true;
        other ^= true;
        Marks marks = Marks.First;
        marks |= Marks.Third;
        marks ^= Marks.First | Marks.Second;
        marks &= ~Marks.Third;
        Marks step = Marks.First;
        step++;
        step++;
        step--;
        Console.WriteLine("  " + flag + " " + both + " " + other + " " + (int)marks + " " + (int)step);
    }

    private static void Fields()
    {
        Console.WriteLine("W6 fields of an object, of a struct in it and static fields");
        Holder holder = new Holder();
        holder.Huge = 18000000000000000000UL;
        holder.Unsigned = 4000000000;
        holder.Word = 7;
        holder.Tiny = 250;
        holder.Number += 5;
        holder.Number *= 6;
        holder.Number--;
        holder.Wide += 5000000000L;
        holder.Wide++;
        holder.Huge -= 1;
        holder.Unsigned -= 1;
        holder.Unsigned /= 3;
        holder.Small -= 5;
        holder.Word--;
        holder.Tiny -= 6;
        holder.Tiny >>= 2;
        holder.Signed -= 100;
        holder.Signed--;
        holder.Letter += (char)65;
        holder.Letter++;
        holder.Single += 2.5f;
        holder.Real -= 0.5;
        holder.Flag |= true;
        holder.Marks |= Marks.Second;
        holder.Marks++;
        holder.Auto += 4;
        holder.Auto++;
        Console.WriteLine("  " + holder.Number + " " + holder.Wide + " " + holder.Huge + " " + holder.Unsigned + " " + holder.Small + " " + holder.Word + " " + holder.Tiny + " " + holder.Signed + " " + holder.Letter);
        Console.WriteLine("  " + (int)(holder.Single * 10) + " " + (int)(holder.Real * 10) + " " + holder.Flag + " " + (int)holder.Marks + " " + holder.Auto);
        holder.Pair.A += 3;
        holder.Pair.B -= 4;
        holder.Pair.A++;
        holder.Wrap.Inner.A += 11;
        holder.Wrap.Inner.B++;
        holder.Wrap.Small += 100;
        holder.Wrap.Small += 100;
        holder.Next = new Holder();
        holder.Next.Number += 9;
        holder.Next.Pair.B += 8;
        holder.Next.Wrap.Inner.A--;
        holder.Step(3);
        holder.Next.Step(-2);
        Console.WriteLine("  " + holder.Pair.A + " " + holder.Pair.B + " " + holder.Wrap.Inner.A + " " + holder.Wrap.Inner.B + " " + holder.Wrap.Small + " " + holder.Next.Number + " " + holder.Next.Pair.B + " " + holder.Next.Wrap.Inner.A);
        Console.WriteLine("  " + holder.Number + " " + holder.Wide + " " + holder.Tiny + " " + holder.Auto + " " + holder.Next.Wide + " " + holder.Next.Tiny + " " + holder.Next.Pair.A);
        Holder.Total += 40;
        Holder.Total /= 3;
        Holder.Total++;
        Holder.Count = 4000000000;
        Holder.Count--;
        Holder.Count %= 1000;
        Holder.Shared.A -= 2;
        Holder.Shared.B += 3000000000L;
        Console.WriteLine("  " + Holder.Total + " " + Holder.Count + " " + Holder.Shared.A + " " + Holder.Shared.B);

        Console.WriteLine("W7 the object is found once");
        Pick(holder, "a").Number += Say("value", 100);
        Pick(holder, "b").Number++;
        Pick(holder, "c").Next.Wide -= Say("wide", 1);
        Pick(holder, "d").Pair.A <<= Say("shift", 2);
        Pick(holder, "e").Wrap.Inner.B--;
        Pick(Pick(holder, "f").Next, "g").Tiny += 200;
        Console.WriteLine("  " + holder.Number + " " + holder.Next.Wide + " " + holder.Pair.A + " " + holder.Wrap.Inner.B + " " + holder.Next.Tiny);
    }

    private static void Elements()
    {
        Console.WriteLine("W8 elements of arrays");
        Holder holder = new Holder();
        int[] items = holder.Items;
        items[0] += 5;
        items[1] -= 3;
        items[2]++;
        items[3]--;
        items[4] = 9;
        items[4] *= items[4];
        items[5] |= 0x30;
        items[5] >>= 2;
        Console.WriteLine("  " + items[0] + " " + items[1] + " " + items[2] + " " + items[3] + " " + items[4] + " " + items[5]);
        holder.Wides[1] += 5000000000L;
        holder.Wides[1] *= 3;
        holder.Wides[2]--;
        holder.Bytes[0] += 100;
        holder.Bytes[0] += 100;
        holder.Bytes[1] = 9;
        holder.Bytes[1]--;
        holder.Bytes[2] = 0xF1;
        holder.Bytes[2] >>= 3;
        holder.Unsigneds[0] = 4000000001;
        holder.Unsigneds[0]--;
        holder.Unsigneds[0] /= 5;
        holder.Unsigneds[1] = 4000000000;
        holder.Unsigneds[1] %= 9;
        Console.WriteLine("  " + holder.Wides[1] + " " + holder.Wides[2] + " " + holder.Bytes[0] + " " + holder.Bytes[1] + " " + holder.Bytes[2] + " " + holder.Unsigneds[0] + " " + holder.Unsigneds[1]);
        holder.Pairs[1].A += 3;
        holder.Pairs[1].A++;
        holder.Pairs[2].B -= 7;
        holder.Pairs[2].B--;
        holder.Rows[0] = new int[2];
        holder.Rows[1] = new int[3];
        holder.Rows[1][2] += 6;
        holder.Rows[1][2] *= 7;
        holder.Rows[0][1]--;
        Console.WriteLine("  " + holder.Pairs[1].A + " " + holder.Pairs[2].B + " " + holder.Rows[1][2] + " " + holder.Rows[0][1]);

        Console.WriteLine("W9 the array and the index are found once, before the value");
        calls = 0;
        items[Next()] += Next() * 10;
        items[Next()]++;
        items[Say("index", 4)] -= Say("value", 1);
        Pick(holder, "h").Items[Say("at", 5)] += Say("by", 2);
        Pick(holder, "i").Pairs[Say("pair", 0)].A--;
        Pick(holder, "j").Rows[Say("row", 1)][Say("column", 0)] += Say("more", 8);
        Console.WriteLine("  " + items[0] + " " + items[1] + " " + items[2] + " " + items[3] + " " + items[4] + " " + items[5] + " " + holder.Pairs[0].A + " " + holder.Rows[1][0] + " " + calls);
        int at = 0;
        items[at++] += at;
        items[at++] -= at;
        items[++at] *= at;
        items[at] += at++;
        items[at--]++;
        Console.WriteLine("  " + items[0] + " " + items[1] + " " + items[2] + " " + items[3] + " " + items[4] + " " + at);
        int sum = 0;
        int k = 0;
        while (k < items.Length) sum += items[k++];
        int back = items.Length;
        while (back > 0) sum ^= items[--back] << back;
        Console.WriteLine("  " + sum + " " + k + " " + back);
    }

    private static void References()
    {
        Console.WriteLine("W10 what a by-reference parameter refers to, and a variable that is passed by reference");
        int total = 4;
        Bump(ref total, 3);
        total += 5;
        total++;
        Bump(ref total, -1);
        long wide = 2000000000L;
        BumpWide(ref wide);
        wide -= 9;
        Holder holder = new Holder();
        Bump(ref holder.Number, 6);
        Bump(ref holder.Items[2], 1);
        BumpWide(ref holder.Wides[0]);
        Pair pair = new Pair();
        BumpPair(ref pair);
        pair.A -= 2;
        BumpPair(ref holder.Pair);
        BumpPair(ref holder.Pairs[1]);
        int made;
        Set(out made, 100);
        made += 10;
        Console.WriteLine("  " + total + " " + wide + " " + holder.Number + " " + holder.Items[2] + " " + holder.Wides[0] + " " + pair.A + " " + pair.B + " " + holder.Pair.A + " " + holder.Pairs[1].B + " " + made);

        Console.WriteLine("W11 the value of a write to a variable, where it is used");
        int x = 10;
        int y = x += 5;
        int z = x -= y++;
        int[] cells = new int[4];
        cells[x++] = y--;
        cells[--y & 3] += x *= 2;
        int w = Twice(x += 1) + (x <<= 1);
        byte small = 100;
        int grown = small += 100;
        int shifted = small >>= 2;
        uint big = 4000000000;
        uint divided = big /= 3;
        long far = 1;
        long farther = far <<= 40;
        Console.WriteLine("  " + x + " " + y + " " + z + " " + cells[0] + " " + cells[1] + " " + cells[2] + " " + cells[3] + " " + w + " " + grown + " " + shifted + " " + divided + " " + farther);
    }

    public static void Main()
    {
        Locals();
        Numbers();
        Fields();
        Elements();
        References();
    }
}

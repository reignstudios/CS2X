using System;

// Names that BrightScript reads differently from C#. BrightScript does not tell upper case
// from lower case, in a name of a function, of a variable or of a field. It has words of its
// own that C# leaves to a program ("end", "then", "step", "rem", "m"), functions a local would
// hide ("Len", "Mid", "Chr"), and functions every associative array has ("Count", "Items").
// The program names things with all of them and prints what C# prints.
public class Counter
{
    public int count = 1;      // a function of an associative array
    public int Count = 2;      // the same name to BrightScript
    public int items = 3;      // another function of an associative array
    public int end = 4;        // a word of BrightScript
    public int m = 5;          // "m" is the object a function was called on
    public int vt = 6;         // what the emitter calls the table of a class
    public int f = 7;          // what a delegate keeps its function in
    public int Clear = 8;

    public int total() { return count + Count; }
    public int Total() { return items + end + m + vt + f + Clear; }
    public virtual string tostr() { return "tostr"; }
    public virtual string ToStr() { return "ToStr"; }
    public override string ToString() { return "Counter"; }
}

public class Wider : Counter
{
    public int COUNT = 9;      // one name with two fields of the base class
    public override string tostr() { return "wider " + COUNT.ToString() + " " + count.ToString() + " " + Count.ToString(); }
}

public struct pair
{
    public int next;
    public int Next;
    public pair(int next, int Next) { this.next = next; this.Next = Next; }
    public int Sum() { return next * 10 + Next; }
}

public static class program   // "Program" and "program"
{
    public static int value = 11;
    public static int main() { return 12; }
    public static int MAIN(int more) { return 13 + more; }
}

public delegate int function(int sub);

public static class Program
{
    private static int next = 20;
    private static int Next = 21;
    private static int cs2x_seeds = 22;   // a name of the runtime

    private static int len(string s) { return s.Length * 2; }
    private static int Len(string s) { return s.Length * 3; }
    private static int cs2x_i32(int x) { return x + 1; }   // a function of the runtime

    private static int Step(int then, int step, int to)
    {
        int function = then + step;
        int sub = function * to;
        int mod = sub % 7;
        int and = mod + 1;
        int not = and + 1;
        int rem = not + 1;
        int print = rem + 1;
        int stop = print + 1;
        int dim = stop + 1;
        int let = dim + 1;
        int exit = let + 1;
        int invalid = exit + 1;
        int box = invalid + 1;
        int each = box + 1;
        int endif = each + 1;
        return endif;
    }

    private static int twice(int sub) { return sub * 2; }
    private static int Twice(int SUB) { return SUB * 3; }

    public static void Main()
    {
        Counter counter = new Counter();
        Console.WriteLine(counter.total());
        Console.WriteLine(counter.Total());
        Console.WriteLine(counter.tostr() + " " + counter.ToStr() + " " + counter.ToString());
        counter.count += 10;
        counter.Count += 20;
        Console.WriteLine(counter.count.ToString() + " " + counter.Count.ToString());

        Counter wider = new Wider();
        Console.WriteLine(wider.tostr() + " " + wider.ToStr());

        pair both = new pair(3, 4);
        pair copy = both;
        copy.next = 5;
        Console.WriteLine(both.Sum().ToString() + " " + copy.Sum().ToString());

        Console.WriteLine(program.value + program.main() + program.MAIN(1));
        Console.WriteLine(next + Next + cs2x_seeds);
        Console.WriteLine(len("abc") + Len("abc") + cs2x_i32(1));
        Console.WriteLine(Step(1, 2, 3));

        Locals();

        function first = twice;
        function second = Twice;
        Console.WriteLine(first(5) + second(5));
    }

    private static void Locals()
    {
        // Locals with the names of functions that the code written for this method calls.
        int Len = 5;
        int mid = 1;
        int chr = 66;
        int asc = 2;
        int str = 3;
        int instr = 4;
        int type = 6;
        int left = 2;
        int right = 3;
        int fix = 7;
        int int32 = 8;
        string text = "hello";
        Console.WriteLine(text.Length + Len);
        Console.WriteLine(text.Substring(mid, asc) + new string((char)chr, str) + text[instr].ToString());
        Console.WriteLine(text.IndexOf("l") + type + (text.StartsWith("he") ? left : right));
        long wide = 5000000000L + fix;
        double real = 2.75 + int32;
        Console.WriteLine(((int)(wide % 1000)).ToString() + " " + ((int)real).ToString());

        // Two locals that are one name to BrightScript, and a local with the name of a method of the file.
        int Value = 1;
        int value = 2;
        int VALUE = 3;
        int Program_Step = 4;
        Console.WriteLine(Value * 100 + value * 10 + VALUE + Program_Step);

        int m = 30;
        int self = 31;
        int main = 32;
        Console.WriteLine(m + self + main);
    }
}

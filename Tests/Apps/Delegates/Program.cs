using System;

// Delegates (static, instance and virtual targets, generic delegates) and closures
// (local functions that capture locals, parameters and "this").
public delegate int Transform(int value);
public delegate void Report(string text);
public delegate bool Check<T>(T value);

public class Scaler
{
    private readonly int factor;
    public int Calls;

    public Scaler(int factor)
    {
        this.factor = factor;
    }

    public int Apply(int value)
    {
        Calls++;
        return value * factor;
    }

    public virtual string Label()
    {
        return "scaler";
    }

    // A local function that captures "this" and a parameter.
    public Transform Shifted(int offset)
    {
        int Shift(int value)
        {
            Calls++;
            return value * factor + offset;
        }
        return Shift;
    }
}

public class LoudScaler : Scaler
{
    public LoudScaler() : base(100)
    {
    }

    public override string Label()
    {
        return "LOUD";
    }
}

public class Button
{
    public Report Clicked;
    public Action<int> Moved { get; set; }

    public void Click(string text)
    {
        if (Clicked != null) Clicked(text);
    }
}

public static class Program
{
    private static string log = "";

    private static int Square(int value)
    {
        return value * value;
    }

    private static int Negate(int value)
    {
        return -value;
    }

    private static void Log(string text)
    {
        log += text + ";";
    }

    private static bool IsEven(int value)
    {
        return value % 2 == 0;
    }

    private static bool IsShort(string text)
    {
        return text.Length < 4;
    }

    private static int Apply(Transform transform, int value)
    {
        return transform(value);
    }

    private static int[] Map(int[] values, Transform transform)
    {
        int[] result = new int[values.Length];
        for (int i = 0; i < values.Length; i++) result[i] = transform(values[i]);
        return result;
    }

    private static int Count<T>(T[] values, Check<T> check)
    {
        int count = 0;
        foreach (T value in values)
        {
            if (check(value)) count++;
        }
        return count;
    }

    private static Transform Compose(Transform first, Transform second)
    {
        int Composed(int value)
        {
            return second(first(value));
        }
        return Composed;
    }

    private static Func<int> Counter(int start, int step)
    {
        int current = start;
        int Next()
        {
            int result = current;
            current += step;
            return result;
        }
        return Next;
    }

    private static Transform Adder(int amount)
    {
        int Add(int value)
        {
            return value + amount;
        }
        return Add;
    }

    private static int SumWith(int[] values, int bias)
    {
        int sum = 0;
        void Visit(int value)
        {
            sum += value + bias;
        }

        foreach (int value in values) Visit(value);
        return sum;
    }

    private static int Factorial(int n)
    {
        int Multiply(int value)
        {
            return value <= 1 ? 1 : value * Multiply(value - 1);
        }
        return Multiply(n);
    }

    private static string Join(int[] values)
    {
        string text = "";
        foreach (int value in values) text += value + " ";
        return text.Trim();
    }

    public static void Main()
    {
        Transform square = Square;
        Console.WriteLine(square(7));
        Console.WriteLine(Apply(Negate, 5));
        Console.WriteLine(Apply(new Transform(Square), 9));
        Console.WriteLine(Join(Map(new int[] { 1, 2, 3 }, square)));

        Scaler scaler = new Scaler(3);
        Transform triple = scaler.Apply;
        Console.WriteLine(triple(5));
        Console.WriteLine(Join(Map(new int[] { 1, 2, 3 }, triple)));
        Console.WriteLine(scaler.Calls);

        Func<string> label = new LoudScaler().Label;
        Console.WriteLine(label());
        Scaler loud = new LoudScaler();
        label = loud.Label;
        Console.WriteLine(label());
        Func<string> text = loud.ToString;
        Console.WriteLine(text().Length);

        Transform nothing = null;
        Console.WriteLine(nothing == null);
        Console.WriteLine(square != null);
        Transform same = square;
        Console.WriteLine(same == square);

        Func<int, int, int> max = Math.Max;
        Console.WriteLine(max(3, 8));
        Action<string> report = Log;
        report("a");
        report("b");
        Console.WriteLine(log);

        Console.WriteLine(Count(new int[] { 1, 2, 3, 4, 6 }, IsEven));
        Console.WriteLine(Count(new string[] { "one", "three", "six" }, IsShort));
        Predicate<int> even = IsEven;
        Console.WriteLine(even(10));

        Transform squareThenNegate = Compose(Square, Negate);
        Console.WriteLine(squareThenNegate(6));
        Transform chain = Compose(Compose(Adder(1), Adder(10)), Square);
        Console.WriteLine(chain(0));

        Func<int> counter = Counter(10, 5);
        Func<int> other = Counter(0, 1);
        counter();
        counter();
        other();
        Console.WriteLine(counter());
        Console.WriteLine(other());

        Transform shifted = scaler.Shifted(4);
        Console.WriteLine(shifted(2));
        Console.WriteLine(scaler.Calls);

        Console.WriteLine(SumWith(new int[] { 1, 2, 3 }, 10));
        Console.WriteLine(Factorial(10));

        Button button = new Button();
        button.Click("ignored");
        button.Clicked = Log;
        button.Click("click");
        Console.WriteLine(log);
        int moved = 0;
        void OnMoved(int distance)
        {
            moved += distance;
        }
        button.Moved = OnMoved;
        button.Moved(3);
        button.Moved(4);
        Console.WriteLine(moved);

        Transform[] table = { Square, Negate, Adder(100), triple };
        int total = 0;
        foreach (Transform entry in table) total += entry(3);
        Console.WriteLine(total);

        // Each loop iteration gets its own captured variable.
        Func<int>[] getters = new Func<int>[3];
        for (int i = 0; i < getters.Length; i++)
        {
            int captured = i * 10;
            int Get()
            {
                return captured;
            }
            getters[i] = Get;
        }
        Console.WriteLine(getters[0]() + getters[1]() + getters[2]());

        // The variable of a foreach loop is fresh per iteration too; outer variables stay shared.
        int shared = 0;
        Func<int>[] adders = new Func<int>[3];
        int slot = 0;
        foreach (int value in new int[] { 1, 2, 3 })
        {
            int Add()
            {
                shared += value;
                return shared;
            }
            adders[slot++] = Add;
        }
        Console.WriteLine(adders[2]() + adders[0]() * 10 + adders[1]() * 100);
        Console.WriteLine(shared);

        // Nested loops: the inner iteration reaches the variables of the outer iteration.
        Func<int>[] cells = new Func<int>[4];
        int row = 0;
        while (row < 2)
        {
            int rowCopy = row;
            for (int column = 0; column < 2; column++)
            {
                int columnCopy = column;
                int Cell()
                {
                    return rowCopy * 10 + columnCopy + shared;
                }
                cells[row * 2 + column] = Cell;
            }
            rowCopy += 5;
            row++;
        }
        Console.WriteLine(cells[0]() + "," + cells[1]() + "," + cells[2]() + "," + cells[3]());

        // The variable of a for loop is one variable for the whole loop.
        Func<int>[] last = new Func<int>[2];
        for (int i = 0; i < 2; i++)
        {
            int Index()
            {
                return i;
            }
            last[i] = Index;
        }
        Console.WriteLine(last[0]() + last[1]());
    }
}

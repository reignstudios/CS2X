// Loaded by UnchangedByTests, not run: in every method the last call of Two or Three is the one
// the test looks at, and it asks whether the later arguments can change what the first one gives.
struct Counter
{
    public int Value;

    public int Bump()
    {
        Value++;
        return Value;
    }

    public int Self(int other)
    {
        return Program.Two(Value, Program.Take(this, other));
    }
}

class Node
{
    public int Count;

    public int Self(int other)
    {
        return Program.Two(Program.Weigh(this), other);
    }
}

static class Program
{
    static int _field;

    public static int Two(int first, int second) => first - second;
    public static int Three(int first, int second, int third) => first - second - third;
    public static int Take(Counter counter, int other) => counter.Value + other;
    public static int Weigh(Node node) => node.Count;
    static int Other() => _field++;
    static int Set(ref int place) => place = 7;
    static int Fill(out int place) => place = 9;

    static int Literal() => Two(1, Other());
    static int Default() => Two(default(int), Other());

    static int Local(int seed)
    {
        int a = seed;
        return Two(a, a + Other());
    }

    static int LocalAssigned(int seed)
    {
        int a = seed;
        return Two(a, a = 5);
    }

    static int LocalCompound(int seed)
    {
        int a = seed;
        return Two(a, a += 5);
    }

    static int LocalUp(int seed)
    {
        int a = seed;
        return Two(a, a++);
    }

    static int LocalByRef(int seed)
    {
        int a = seed;
        return Two(a, Set(ref a));
    }

    static int LocalOut(int seed)
    {
        int a = seed;
        return Two(a, Fill(out a));
    }

    static int LocalDeep(int seed)
    {
        int a = seed;
        return Two(a, Two(Other(), seed > 0 ? a-- : 0));
    }

    static int LocalLater(int seed)
    {
        int a = seed;
        return Three(a, Other(), a = 2);
    }

    static int LocalNotLater(int seed)
    {
        int a = seed, b = seed;
        return Three(a, Other(), b = 2);
    }

    static int Parameter(int seed) => Two(seed, seed + Other());
    static int ParameterAssigned(int seed) => Two(seed, seed = 3);
    static int ByReference(ref int seed) => Two(seed, Other());
    static int Field() => Two(_field, Other());
    static int Element(int[] values) => Two(values[0], Other());

    static int Converted(int seed)
    {
        long a = seed;
        return Two((int)a, Other());
    }

    static int ConvertedAssigned(int seed)
    {
        long a = seed;
        return Two((int)a, (int)(a = 4));
    }

    static int Upcast(Node node) => Two(Weigh(node), 0) + Describe(node, Other());
    static int Describe(object value, int other) => other;

    static int StructRead(int seed)
    {
        Counter counter = new Counter();
        return Take(counter, counter.Value + Other());
    }

    static int StructMethod(int seed)
    {
        Counter counter = new Counter();
        return Take(counter, counter.Bump());
    }

    static int StructField(int seed)
    {
        Counter counter = new Counter();
        return Take(counter, counter.Value = 4);
    }

    static int FieldOfLocal(int seed)
    {
        Counter counter = new Counter();
        return Two(counter.Value, Other());
    }

    static void Main()
    {
        int seed = 1;
        Counter counter = new Counter();
        Node node = new Node();
        int sum = Literal() + Default() + Local(seed) + LocalAssigned(seed) + LocalCompound(seed) + LocalUp(seed)
            + LocalByRef(seed) + LocalOut(seed) + LocalDeep(seed) + LocalLater(seed) + LocalNotLater(seed)
            + Parameter(seed) + ParameterAssigned(seed) + ByReference(ref seed) + Field() + Element(new int[1])
            + Converted(seed) + ConvertedAssigned(seed) + Upcast(node) + StructRead(seed) + StructMethod(seed)
            + StructField(seed) + FieldOfLocal(seed) + counter.Self(seed) + node.Self(seed);
        System.Console.WriteLine(sum);
    }
}

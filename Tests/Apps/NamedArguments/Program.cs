using System;

// Named arguments written in another order than the parameters: C# evaluates the receiver of a
// call and then the arguments in the order they are written, and passes them in parameter
// order. Every operand here announces itself, so the output shows the order, and each call
// prints what it was given, so the output shows which parameter got which value.
//
// Every form of call that takes named arguments is here: methods (static, instance, virtual,
// base, generic, with a Type Class parameter, extension, local function), delegates, object
// creation, constructor initializers and indexers (read, written, compound, increment), with
// one, two and more arguments that have side effects, by value and by reference.
//
// Nothing in this program is null or out of range, so it means the same with and without checks.

public static class Trace
{
    public static int Counter;

    public static void Step(string text)
    {
        Console.WriteLine("  " + text);
    }

    public static int Int(string name, int value)
    {
        Step(name);
        return value;
    }

    public static long Long(string name, long value)
    {
        Step(name);
        return value;
    }

    public static double Double(string name, double value)
    {
        Step(name);
        return value;
    }

    public static string Text(string name, string value)
    {
        Step(name);
        return value;
    }

    // Changes what other arguments read.
    public static int Bump()
    {
        Counter = Counter + 5;
        Step("Bump " + Counter);
        return Counter;
    }

    public static int Fail(string name)
    {
        Step(name + " throws");
        throw new InvalidOperationException(name);
    }
}

public struct Vec
{
    public int X;
    public int Y;

    public Vec(int x, int y)
    {
        Trace.Step("Vec " + x + " " + y);
        X = x;
        Y = y;
    }

    public int Grow(int by, int times)
    {
        Trace.Step("Grow " + by + " " + times + " at " + X);
        X = X + by * times;
        return X;
    }

    public int Next()
    {
        X = X + 1;
        Trace.Step("Next " + X);
        return X;
    }

    // A struct method that calls another one of itself.
    public int Twice(int by)
    {
        return Grow(times: Next(), by: Next() + by);
    }

    public int this[int row, int column]
    {
        get { Trace.Step("Vec get [" + row + "," + column + "]"); return X * row + Y * column; }
        set { Trace.Step("Vec set [" + row + "," + column + "] " + value); X = row + value; Y = column + value; }
    }
}

public interface IShape
{
    int Area();
}

public class Square : IShape
{
    public int Side;

    public Square(int side)
    {
        Trace.Step("Square " + side);
        Side = side;
    }

    public int Area()
    {
        return Side * Side;
    }
}

public struct Dot : IShape
{
    public int Size;

    public Dot(int size)
    {
        Trace.Step("Dot " + size);
        Size = size;
    }

    public int Area()
    {
        return Size;
    }
}

public class Animal
{
    public string Name;
    public int Legs;
    public int Age;

    public Animal(string name, int legs, int age)
    {
        Trace.Step("Animal " + name + " " + legs + " " + age);
        Name = name;
        Legs = legs;
        Age = age;
    }

    public virtual string Speak(string word, int times)
    {
        Trace.Step("Animal.Speak " + word + " " + times);
        return Name + ":" + word + "*" + times;
    }

    public int Feed(int amount, int meals)
    {
        Trace.Step("Feed " + Name + " " + amount + " " + meals);
        Age = Age + amount * meals;
        return Age;
    }

    public Animal Other;
}

public class Dog : Animal
{
    public int Tricks;

    // The initializer has its arguments in another order than the base constructor.
    public Dog(string name, int tricks)
        : base(age: Trace.Int("base age", tricks + 1), legs: Trace.Int("base legs", 4), name: Trace.Text("base name", name))
    {
        Trace.Step("Dog " + name + " " + tricks);
        Tricks = tricks;
    }

    // And one that goes to another constructor of the same class.
    public Dog(int tricks)
        : this(tricks: Trace.Int("this tricks", tricks * 2), name: Trace.Text("this name", "pup" + Trace.Bump()))
    {
        Trace.Step("Dog " + tricks);
    }

    public override string Speak(string word, int times)
    {
        Trace.Step("Dog.Speak " + word + " " + times);
        return base.Speak(times: Trace.Int("base times", times + 1), word: Trace.Text("base word", word + "!"));
    }
}

public class Pair<TFirst, TSecond>
{
    public TFirst First;
    public TSecond Second;

    public Pair(TFirst first, TSecond second)
    {
        First = first;
        Second = second;
    }
}

public class Grid
{
    private int[] cells = new int[16];
    public int Reads;

    public int this[int row, int column]
    {
        get { Trace.Step("get [" + row + "," + column + "]"); Reads++; return cells[row * 4 + column]; }
        set { Trace.Step("set [" + row + "," + column + "] " + value); cells[row * 4 + column] = value; }
    }

    public string this[string name, int row, int column = 1]
    {
        get { Trace.Step("get " + name + " [" + row + "," + column + "]"); return name + cells[row * 4 + column]; }
    }
}

// Calls in field initializers, which run where the object is created.
public class Fields
{
    public int Value = Trace.Int("value", 2).Scale(add: Trace.Int("add", 1), by: Trace.Int("by", 10));
    public int Other = Extensions.Scale(add: Trace.Bump(), value: Trace.Counter, by: Trace.Int("by", 100));
}

public delegate int Combine(int first, int second);
public delegate string Join(string head, int count, string tail);

public static class Extensions
{
    public static int Scale(this int value, int by, int add)
    {
        Trace.Step("Scale " + value + " " + by + " " + add);
        return value * by + add;
    }

    public static string Wrap(this string text, string left, string right)
    {
        Trace.Step("Wrap " + text + " " + left + " " + right);
        return left + text + right;
    }
}

public class Holder
{
    public Animal Pet;
    public Combine Operation;
    public Grid Cells;
    public Vec Corner;
    public int Number;

    // A call on "this" whose arguments change the fields the call reads.
    public int Rotate(int from, int to)
    {
        Trace.Step("Rotate " + from + " " + to + " at " + Number);
        Number = Number * 10 + from - to;
        return Number;
    }

    public int Spin()
    {
        // Not "Number++" twice: Visual C++ 14.16, the compiler of win-xp-x64, gets two of them on
        // one field wrong in an optimized build when it knows the value of the field, with or
        // without named arguments, and this application is about the order of the arguments.
        return Rotate(to: Number++, from: ++Number);
    }
}

public static class Program
{
    private static Holder holder;
    private static int[] numbers;
    private static int position;

    private static int Two(int first, int second)
    {
        Trace.Step("Two " + first + " " + second);
        return first * 10 + second;
    }

    private static int Three(int a, int b, int c)
    {
        Trace.Step("Three " + a + " " + b + " " + c);
        return a * 100 + b * 10 + c;
    }

    private static int Optional(int a, int b = 7, int c = 9)
    {
        Trace.Step("Optional " + a + " " + b + " " + c);
        return a * 100 + b * 10 + c;
    }

    private static string Mixed(string text, long wide, double real, int small)
    {
        Trace.Step("Mixed " + text + " " + wide + " " + real + " " + small);
        return text + wide + small;
    }

    private static long Wide(long low, long high)
    {
        Trace.Step("Wide " + low + " " + high);
        return high * 1000 + low;
    }

    private static int Sum(int start, params int[] values)
    {
        int total = start;
        for (int i = 0; i < values.Length; i++) total = total * 10 + values[i];
        Trace.Step("Sum " + start + " -> " + total);
        return total;
    }

    private static T Pick<T>(T first, T second, bool takeFirst)
    {
        Trace.Step("Pick " + takeFirst);
        return takeFirst ? first : second;
    }

    private static int Areas(IShape first, IShape second, int scale)
    {
        Trace.Step("Areas " + first.Area() + " " + second.Area() + " " + scale);
        return (first.Area() * 10 + second.Area()) * scale;
    }

    private static int Sizes(Vec first, Vec second)
    {
        Trace.Step("Sizes " + first.X + "," + first.Y + " " + second.X + "," + second.Y);
        return first.X * 1000 + first.Y * 100 + second.X * 10 + second.Y;
    }

    private static Vec Change(ref Vec vec, int by)
    {
        vec.X = vec.X + by;
        vec.Y = vec.Y + by;
        Trace.Step("Change " + vec.X + "," + vec.Y);
        return vec;
    }

    private static void Fill(int seed, out int result, ref int total)
    {
        Trace.Step("Fill " + seed + " " + total);
        result = seed * 2;
        total = total + seed;
    }

    private static void Swap(ref int a, ref int b)
    {
        Trace.Step("Swap " + a + " " + b);
        int held = a;
        a = b;
        b = held;
    }

    private static int Next()
    {
        position = position + 1;
        Trace.Step("Next " + position);
        return position;
    }

    private static long NextLong()
    {
        position = position + 1;
        Trace.Step("NextLong " + position);
        return position * 1000000007L;
    }

    private static Animal Find(string name)
    {
        Trace.Step("Find " + name);
        return name == "rex" ? holder.Pet : holder.Pet.Other;
    }

    private static int Adopt(string name)
    {
        Trace.Step("Adopt " + name);
        holder.Pet = new Animal(name, 2, 1);
        return 3;
    }

    private static int Add(int first, int second)
    {
        Trace.Step("Add " + first + " " + second);
        return first + second;
    }

    private static int Subtract(int first, int second)
    {
        Trace.Step("Subtract " + first + " " + second);
        return first - second;
    }

    private static int UseSubtract()
    {
        Trace.Step("UseSubtract");
        holder.Operation = Subtract;
        return 1;
    }

    private static string Glue(string head, int count, string tail)
    {
        Trace.Step("Glue " + head + " " + count + " " + tail);
        return head + count + tail;
    }

    private static Grid NewGrid()
    {
        Trace.Step("NewGrid");
        holder.Cells = new Grid();
        return holder.Cells;
    }

    // ---------------------------------------------------------------------------------------------

    private static void Methods()
    {
        Console.WriteLine("Methods");

        // The call the gap was found with: the first written argument reads what the second one changes.
        Trace.Counter = 1;
        Console.WriteLine(Two(second: Trace.Counter, first: Trace.Bump()));
        Console.WriteLine(Two(first: Trace.Counter, second: Trace.Bump()));

        Console.WriteLine(Two(second: Trace.Int("second", 2), first: Trace.Int("first", 1)));
        Console.WriteLine(Two(first: Trace.Int("first", 1), second: Trace.Int("second", 2)));

        // Every order of three.
        Console.WriteLine(Three(a: Trace.Int("a", 1), b: Trace.Int("b", 2), c: Trace.Int("c", 3)));
        Console.WriteLine(Three(a: Trace.Int("a", 1), c: Trace.Int("c", 3), b: Trace.Int("b", 2)));
        Console.WriteLine(Three(b: Trace.Int("b", 2), a: Trace.Int("a", 1), c: Trace.Int("c", 3)));
        Console.WriteLine(Three(b: Trace.Int("b", 2), c: Trace.Int("c", 3), a: Trace.Int("a", 1)));
        Console.WriteLine(Three(c: Trace.Int("c", 3), a: Trace.Int("a", 1), b: Trace.Int("b", 2)));
        Console.WriteLine(Three(c: Trace.Int("c", 3), b: Trace.Int("b", 2), a: Trace.Int("a", 1)));

        // A positional argument first, then named ones out of order.
        Console.WriteLine(Three(Trace.Int("a", 1), c: Trace.Int("c", 3), b: Trace.Int("b", 2)));

        // Arguments that are left out.
        Console.WriteLine(Optional(c: Trace.Int("c", 3), a: Trace.Int("a", 1)));
        Console.WriteLine(Optional(b: Trace.Int("b", 2), a: Trace.Int("a", 1)));
        Console.WriteLine(Optional(a: Trace.Int("a", 1), c: Trace.Int("c", 3)));

        // Other types than int.
        Console.WriteLine(Mixed(small: Trace.Int("small", 4), real: Trace.Double("real", 1.5), wide: Trace.Long("wide", 5000000000L), text: Trace.Text("text", "t")));
        position = 0;
        Console.WriteLine(Wide(high: NextLong(), low: NextLong()));
        Console.WriteLine(Wide(low: NextLong(), high: NextLong()));

        // An array made of the arguments that are left over.
        Console.WriteLine(Sum(values: new int[] { Trace.Int("v0", 1), Trace.Int("v1", 2) }, start: Trace.Int("start", 3)));

        // Calls inside calls.
        Console.WriteLine(Two(
            second: Two(second: Trace.Int("s.s", 1), first: Trace.Int("s.f", 2)),
            first: Two(second: Trace.Int("f.s", 3), first: Trace.Int("f.f", 4))));
        Console.WriteLine(Three(
            c: Two(Trace.Int("c.f", 1), Trace.Int("c.s", 2)),
            a: Three(c: Trace.Int("a.c", 3), b: Trace.Int("a.b", 4), a: Trace.Int("a.a", 5)),
            b: Trace.Int("b", 6)));

        // Generic methods and Type Class parameters.
        Console.WriteLine(Pick(takeFirst: Trace.Int("flag", 1) == 1, second: Trace.Text("second", "s"), first: Trace.Text("first", "f")));
        Console.WriteLine(Pick<int>(second: Trace.Int("second", 2), takeFirst: false, first: Trace.Int("first", 1)));
        Console.WriteLine(Areas(scale: Trace.Int("scale", 2), second: new Dot(Trace.Int("dot", 3)), first: new Square(Trace.Int("square", 2))));
        Console.WriteLine(Areas(second: new Square(Trace.Int("square", 3)), first: new Dot(Trace.Int("dot", 4)), scale: 1));
    }

    private static void Variables()
    {
        Console.WriteLine("Variables");

        // Locals that the other argument changes.
        int x = 1;
        Console.WriteLine(Two(second: x, first: x++));
        Console.WriteLine(Two(second: x++, first: x));
        Console.WriteLine(Two(second: x = 7, first: x + 1));
        Console.WriteLine(Two(second: x + 1, first: x = 3));
        Console.WriteLine(Three(c: x++, b: x++, a: x++));
        Console.WriteLine(x);

        // Array elements, with an index that moves.
        numbers = new int[] { 10, 20, 30, 40 };
        int i = 0;
        Console.WriteLine(Two(second: numbers[i], first: numbers[++i]));
        Console.WriteLine(Two(second: numbers[i++], first: numbers[i++]));
        Console.WriteLine(Two(second: numbers[i], first: numbers[i] = 5));
        Console.WriteLine(i);

        // Fields of an object that another argument replaces.
        holder.Pet = new Animal("rex", 4, 3);
        Console.WriteLine(Two(second: holder.Pet.Legs, first: Adopt("tweety")));
        Console.WriteLine(Two(second: Adopt("nemo"), first: holder.Pet.Legs));

        // Strings.
        string text = "a";
        Console.WriteLine("x".Wrap(right: text, left: text = text + "b"));
        Console.WriteLine("x".Wrap(right: text = text + "c", left: text));

        // Structs: the value an argument has where it is written.
        Vec vec = new Vec(1, 2);
        Console.WriteLine(Sizes(second: vec, first: Change(ref vec, 2)));
        Console.WriteLine(Sizes(second: Change(ref vec, 1), first: vec));
        Console.WriteLine(Sizes(second: new Vec(y: Trace.Int("y", 6), x: Trace.Int("x", 5)), first: vec));

        // A parameter, and a parameter passed on by reference.
        Console.WriteLine(Parameters(2, ref x));
        Console.WriteLine(x);

        // A conditional, and an argument that ends the evaluation.
        Console.WriteLine(Two(second: x > 0 ? Trace.Int("yes", 1) : Trace.Int("no", 2), first: Trace.Int("first", 3)));
        try
        {
            Console.WriteLine(Two(second: Trace.Fail("second"), first: Trace.Int("first", 1)));
        }
        catch (InvalidOperationException e)
        {
            Console.WriteLine("caught " + e.Message);
        }
        try
        {
            Console.WriteLine(Three(c: Trace.Int("c", 3), b: Trace.Fail("b"), a: Trace.Int("a", 1)));
        }
        catch (InvalidOperationException e)
        {
            Console.WriteLine("caught " + e.Message);
        }
        finally
        {
            Console.WriteLine(Two(second: Trace.Int("finally second", 2), first: Trace.Int("finally first", 1)));
        }
    }

    private static int Parameters(int value, ref int shared)
    {
        int result = Two(second: value, first: value++);
        result = result * 100 + Two(second: shared, first: shared++);
        return result * 100 + Two(second: value++, first: shared);
    }

    private static void Receivers()
    {
        Console.WriteLine("Receivers");
        holder.Pet = new Animal("rex", 4, 3);
        holder.Pet.Other = new Animal("tom", 4, 5);

        // The receiver is evaluated before any argument.
        Console.WriteLine(Find("rex").Feed(meals: Trace.Int("meals", 2), amount: Trace.Int("amount", 3)));
        Console.WriteLine(Find("tom").Speak(times: Trace.Int("times", 2), word: Trace.Text("word", "meow")));

        // ... also when an argument replaces what the receiver was read from.
        Console.WriteLine(holder.Pet.Feed(meals: Adopt("tweety"), amount: Trace.Int("amount", 1)));
        Console.WriteLine(holder.Pet.Name + " " + holder.Pet.Age);
        Animal pet = holder.Pet;
        Console.WriteLine(pet.Feed(meals: Trace.Int("meals", 2), amount: (pet = new Animal("nemo", 0, 1)).Age));
        Console.WriteLine(pet.Name + " " + pet.Age);

        // Virtual calls, and the call of the base method inside the override.
        Animal dog = new Dog("rex", 2);
        Console.WriteLine(dog.Speak(times: Trace.Int("times", 1), word: Trace.Text("word", "woof")));
        Dog pup = new Dog(3);
        Console.WriteLine(pup.Name + " " + pup.Legs + " " + pup.Age + " " + pup.Tricks);

        // "this", with arguments that change its fields.
        holder.Number = 1;
        Console.WriteLine(holder.Spin());
        Console.WriteLine(holder.Number);

        // Struct receivers: a local, a field, an array element, and "this".
        Vec vec = new Vec(1, 0);
        Console.WriteLine(vec.Grow(times: vec.Next(), by: vec.Next()));
        Console.WriteLine(vec.X);
        holder.Corner = new Vec(2, 0);
        Console.WriteLine(holder.Corner.Grow(times: holder.Corner.Next(), by: Trace.Int("by", 10)));
        Console.WriteLine(holder.Corner.X);
        Vec[] vecs = new Vec[] { new Vec(1, 0), new Vec(5, 0) };
        position = -1;
        Console.WriteLine(vecs[Next()].Grow(times: Next() + 1, by: Next() + 1));
        Console.WriteLine(vecs[0].X + " " + vecs[1].X);
        Console.WriteLine(vec.Twice(100));
        Console.WriteLine(vec.X);

        // Extension methods: the value before the dot is the first argument.
        Console.WriteLine(Trace.Int("value", 2).Scale(add: Trace.Int("add", 1), by: Trace.Int("by", 10)));
        Console.WriteLine(Extensions.Scale(add: Trace.Int("add", 1), value: Trace.Int("value", 3), by: Trace.Int("by", 10)));
        Console.WriteLine(Trace.Text("text", "m").Wrap(right: Trace.Text("right", ">"), left: Trace.Text("left", "<")));
    }

    private static void Delegates()
    {
        Console.WriteLine("Delegates");
        Combine combine = Add;
        Console.WriteLine(combine(second: Trace.Int("second", 2), first: Trace.Int("first", 1)));
        Console.WriteLine(combine.Invoke(second: Trace.Int("second", 4), first: Trace.Int("first", 3)));

        // The delegate is read before the arguments, one of which replaces it.
        holder.Operation = Add;
        Console.WriteLine(holder.Operation(second: UseSubtract(), first: Trace.Int("first", 5)));
        Console.WriteLine(holder.Operation(second: Trace.Int("second", 1), first: Trace.Int("first", 5)));

        Join join = Glue;
        Console.WriteLine(join(tail: Trace.Text("tail", "z"), count: Trace.Int("count", 2), head: Trace.Text("head", "a")));

        // Local functions, one that uses a variable of the method and one that does not.
        int total = 0;
        int Collect(int amount, int weight)
        {
            Trace.Step("Collect " + amount + " " + weight);
            total = total + amount * weight;
            return total;
        }
        static int Plain(int left, int right)
        {
            Trace.Step("Plain " + left + " " + right);
            return left * 10 + right;
        }
        Console.WriteLine(Collect(weight: Trace.Int("weight", 3), amount: Trace.Int("amount", 2)));
        Console.WriteLine(Collect(weight: total, amount: Collect(weight: Trace.Int("weight", 1), amount: Trace.Int("amount", 4))));
        Console.WriteLine(Plain(right: Trace.Int("right", 2), left: Trace.Int("left", 1)));
        Combine local = Collect;
        Console.WriteLine(local(second: Trace.Int("second", 2), first: total));
    }

    private static void Creation()
    {
        Console.WriteLine("Creation");
        Animal cat = new Animal(age: Trace.Int("age", 2), legs: Trace.Int("legs", 4), name: Trace.Text("name", "cat"));
        Console.WriteLine(cat.Name + " " + cat.Legs + " " + cat.Age);

        // With an initializer after it.
        Animal bird = new Animal(legs: Trace.Int("legs", 2), age: Trace.Int("age", 1), name: Trace.Text("name", "bird")) { Other = cat, Age = Trace.Int("Age", 9) };
        Console.WriteLine(bird.Name + " " + bird.Legs + " " + bird.Age + " " + bird.Other.Name);

        // A struct, a generic class, and a creation as an argument.
        Vec vec = new Vec(y: Trace.Int("y", 2), x: Trace.Int("x", 1));
        Console.WriteLine(vec.X + " " + vec.Y);
        Pair<int, string> pair = new Pair<int, string>(second: Trace.Text("second", "two"), first: Trace.Int("first", 1));
        Console.WriteLine(pair.First + " " + pair.Second);
        Console.WriteLine(Sizes(second: new Vec(y: Trace.Int("y", 4), x: Trace.Int("x", 3)), first: new Vec(y: Trace.Int("y", 2), x: Trace.Int("x", 1))));

        Trace.Counter = 1;
        Fields fields = new Fields();
        Console.WriteLine(fields.Value + " " + fields.Other);

        // The constructor initializers of Dog.
        Dog dog = new Dog(tricks: Trace.Int("tricks", 5), name: Trace.Text("name", "fido"));
        Console.WriteLine(dog.Name + " " + dog.Legs + " " + dog.Age + " " + dog.Tricks);
        Trace.Counter = 0;
        Dog pup = new Dog(Trace.Int("tricks", 1));
        Console.WriteLine(pup.Name + " " + pup.Legs + " " + pup.Age + " " + pup.Tricks);
    }

    private static void Indexers()
    {
        Console.WriteLine("Indexers");
        Grid grid = new Grid();

        // Written, read, and both.
        grid[column: Trace.Int("column", 1), row: Trace.Int("row", 2)] = Trace.Int("value", 5);
        Console.WriteLine(grid[column: Trace.Int("column", 1), row: Trace.Int("row", 2)]);
        grid[column: Trace.Int("column", 1), row: Trace.Int("row", 2)] += Trace.Int("value", 10);
        grid[column: Trace.Int("column", 1), row: Trace.Int("row", 2)]++;
        Console.WriteLine(grid[column: Trace.Int("column", 1), row: Trace.Int("row", 2)]++);
        Console.WriteLine(--grid[column: Trace.Int("column", 1), row: Trace.Int("row", 2)]);
        Console.WriteLine(grid[row: 2, column: 1]);
        Console.WriteLine(grid.Reads);

        // The index arguments change each other.
        position = 0;
        grid[column: Next(), row: Next()] = Next();
        position = 0;
        Console.WriteLine(grid[column: Next(), row: Next()]);
        position = 0;
        grid[column: Next(), row: Next()] *= Next();
        position = 0;
        Console.WriteLine(grid[column: Next(), row: Next()]);
        int at = 1;
        grid[column: at, row: at++] = 4;
        Console.WriteLine(grid[column: at++, row: at] += 3);
        Console.WriteLine(at);
        at = 1;
        grid[column: at, row: at++] += 5;
        Console.WriteLine(grid[column: at, row: at--]++);
        Console.WriteLine(at);
        Console.WriteLine(grid[row: 1, column: 1] + " " + grid[row: 2, column: 2]);

        // An indexer with an argument that is left out, and the object read first.
        Console.WriteLine(grid[row: Trace.Int("row", 2), name: Trace.Text("name", "n")]);
        Console.WriteLine(grid[column: Trace.Int("column", 2), row: Trace.Int("row", 1), name: Trace.Text("name", "m")]);
        holder.Cells = grid;
        holder.Cells[column: Trace.Int("column", 3), row: NewGrid().Reads] = 8;
        Console.WriteLine(grid[row: 0, column: 3]);
        Console.WriteLine(holder.Cells[row: 0, column: 3]);

        // The indexer of a struct.
        Vec vec = new Vec(1, 2);
        Console.WriteLine(vec[column: Trace.Int("column", 3), row: Trace.Int("row", 4)]);
        vec[column: Trace.Int("column", 3), row: Trace.Int("row", 4)] = Trace.Int("value", 1);
        Console.WriteLine(vec.X + " " + vec.Y);
        vec[column: Trace.Int("column", 1), row: Trace.Int("row", 2)] += Trace.Int("value", 1);
        Console.WriteLine(vec.X + " " + vec.Y);
    }

    private static void References()
    {
        Console.WriteLine("References");
        int result;
        int total = 1;
        Fill(total: ref total, result: out result, seed: Trace.Int("seed", 4));
        Console.WriteLine(result + " " + total);
        Fill(result: out result, seed: total, total: ref total);
        Console.WriteLine(result + " " + total);

        // Where the reference points is settled where the argument is written.
        numbers = new int[] { 1, 2, 3, 4 };
        position = -1;
        Swap(b: ref numbers[Next()], a: ref numbers[Next()]);
        Console.WriteLine(numbers[0] + " " + numbers[1] + " " + numbers[2] + " " + numbers[3]);
        position = 0;
        Fill(total: ref numbers[Next()], result: out numbers[Next()], seed: Next());
        Console.WriteLine(numbers[0] + " " + numbers[1] + " " + numbers[2] + " " + numbers[3]);

        // A field of an object that another argument replaces.
        holder.Pet = new Animal("rex", 4, 3);
        Animal rex = holder.Pet;
        Fill(total: ref holder.Pet.Age, result: out result, seed: Adopt("tweety"));
        Console.WriteLine(result + " " + rex.Age + " " + holder.Pet.Age);

        // A field of a struct in an array, and a local of a struct type.
        Vec[] vecs = new Vec[] { new Vec(1, 2), new Vec(3, 4) };
        position = -1;
        Swap(b: ref vecs[Next()].X, a: ref vecs[Next()].Y);
        Console.WriteLine(vecs[0].X + "," + vecs[0].Y + " " + vecs[1].X + "," + vecs[1].Y);
        Vec vec = new Vec(5, 6);
        Console.WriteLine(Sizes(second: Change(by: Trace.Int("by", 1), vec: ref vec), first: Change(by: Trace.Int("by", 2), vec: ref vec)));
    }

    private static int Flow(int limit)
    {
        // Calls in the places a statement keeps an expression.
        int count = 0;
        position = 0;
        if (Two(second: Next(), first: Next()) == 21) count = count + 1;
        while (Two(second: Next(), first: count) < limit) count = count + 10;
        for (int i = Two(second: Next(), first: 0); i < 9; i = Two(second: Trace.Int("step", 9), first: Trace.Int("zero", 0)))
        {
            count = count + 100;
        }
        do
        {
            count = count + 1000;
        }
        while (Two(second: Next(), first: Next()) < 0);
        switch (Two(second: Next(), first: Next() - 8))
        {
            case 18:
                count = count + 10000;
                break;
            default:
                count = count - 1;
                break;
        }
        int[] made = new int[Two(second: Trace.Int("length", 2), first: Trace.Int("tens", 0))];
        foreach (int unused in made) count = count + 100000;
        bool both = Two(second: Next(), first: 0) > 0 && Two(second: Next(), first: Next()) > 0;
        count = both ? count + Two(second: Trace.Int("true", 1), first: Trace.Int("zero", 0)) : count;
        return Two(second: count, first: Trace.Int("return", 0)) + Two(second: Next(), first: Next());
    }

    // Out of parameter order, but with nothing a program could tell the order by: these calls
    // are written as if their arguments were in parameter order (WrittenOrderTests reads them).
    private static int Quiet(int local, int other)
    {
        int result = Two(second: 1, first: Next());
        result = result + Two(second: local, first: Next());
        result = result + Two(second: local + other * 2, first: Next());
        result = result + Two(second: local, first: other);
        return result;
    }

    // And one call where it can: the argument written first reads what the other one changes.
    private static int Loud()
    {
        return Two(second: position, first: Next());
    }

    public static void Main()
    {
        holder = new Holder();
        Methods();
        Variables();
        Receivers();
        Delegates();
        Creation();
        Indexers();
        References();
        Console.WriteLine("Flow");
        Console.WriteLine(Flow(40));
        Console.WriteLine("Forms");
        position = 0;
        Console.WriteLine(Quiet(3, 4));
        Console.WriteLine(Loud());
        Console.WriteLine("done");
    }
}

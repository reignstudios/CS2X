using System;

// Object model: inheritance, virtual/abstract/override/new, base calls, sealed, is/as/casts,
// ToString/Equals/GetHashCode overrides, boxing, operators on classes and extension methods.
public abstract class Shape
{
    private static int created;
    public string Name { get; protected set; }

    protected Shape(string name)
    {
        Name = name;
        created++;
        Register();
    }

    public static int Created
    {
        get { return created; }
    }

    public abstract int Area();

    public virtual int Sides
    {
        get { return 0; }
    }

    public virtual string Describe()
    {
        return Name + " with area " + Area();
    }

    // Called from the base constructor: the override runs before the derived constructor body.
    protected virtual void Register()
    {
    }

    public override string ToString()
    {
        return "Shape(" + Describe() + ")";
    }
}

public class Rectangle : Shape
{
    protected int width;
    protected int height;
    public int Registered;

    public Rectangle(int width, int height) : this("rectangle", width, height)
    {
    }

    protected Rectangle(string name, int width, int height) : base(name)
    {
        this.width = width;
        this.height = height;
    }

    public override int Area()
    {
        return width * height;
    }

    public override int Sides
    {
        get { return 4; }
    }

    protected override void Register()
    {
        Registered = width + 1;
    }

    public override bool Equals(object obj)
    {
        Rectangle other = obj as Rectangle;
        return other != null && other.width == width && other.height == height;
    }

    public override int GetHashCode()
    {
        return width * 31 + height;
    }
}

public sealed class Square : Rectangle
{
    public Square(int side) : base("square", side, side)
    {
    }

    public override string Describe()
    {
        return "square " + width + " / " + base.Describe();
    }

    public int Side
    {
        get { return width; }
    }
}

public class Circle : Shape
{
    private readonly int radius;

    public Circle(int radius) : base("circle")
    {
        this.radius = radius;
    }

    public override int Area()
    {
        return 3 * radius * radius;
    }
}

public class Animal
{
    public string Speak()
    {
        return "...";
    }

    public virtual string Move()
    {
        return "moves";
    }
}

public class Dog : Animal
{
    public new string Speak()
    {
        return "Woof";
    }

    public override string Move()
    {
        return "runs";
    }
}

public class Puppy : Dog
{
    public sealed override string Move()
    {
        return "tumbles, then " + base.Move();
    }
}

public class Money
{
    public readonly int Cents;

    public Money(int cents)
    {
        Cents = cents;
    }

    public static Money operator +(Money left, Money right)
    {
        return new Money(left.Cents + right.Cents);
    }

    public static Money operator *(Money left, int factor)
    {
        return new Money(left.Cents * factor);
    }

    public static bool operator <(Money left, Money right)
    {
        return left.Cents < right.Cents;
    }

    public static bool operator >(Money left, Money right)
    {
        return left.Cents > right.Cents;
    }

    public static Money operator ++(Money value)
    {
        return new Money(value.Cents + 1);
    }

    public static implicit operator Money(int cents)
    {
        return new Money(cents);
    }

    public static explicit operator int(Money money)
    {
        return money.Cents;
    }

    public static bool operator true(Money money)
    {
        return money.Cents != 0;
    }

    public static bool operator false(Money money)
    {
        return money.Cents == 0;
    }

    public override string ToString()
    {
        return Cents / 100 + "." + (Cents % 100 < 10 ? "0" : "") + Cents % 100;
    }
}

public static class Extensions
{
    public static int Doubled(this int value)
    {
        return value * 2;
    }

    public static bool IsBig(this Shape shape)
    {
        return shape.Area() > 20;
    }

    public static string Shout(this string text)
    {
        return text.ToUpper() + "!";
    }

    public static int Total(this int[] values)
    {
        int sum = 0;
        foreach (int value in values) sum += value;
        return sum;
    }
}

public static class Program
{
    private static string Kind(object value)
    {
        if (value == null) return "null";
        if (value is string) return "string";
        if (value is int) return "int";
        if (value is bool) return "bool";
        if (value is Square) return "square";
        if (value is Rectangle) return "rectangle";
        if (value is Shape) return "shape";
        if (value is int[]) return "int[]";
        return "object";
    }

    public static void Main()
    {
        Shape[] shapes = { new Rectangle(3, 4), new Square(5), new Circle(2) };
        int total = 0;
        foreach (Shape shape in shapes)
        {
            Console.WriteLine(shape.Describe());
            Console.WriteLine(shape.Sides);
            total += shape.Area();
        }
        Console.WriteLine(total);
        Console.WriteLine(Shape.Created);
        Console.WriteLine(shapes[0]);
        Console.WriteLine(shapes[1].ToString());
        Console.WriteLine(((Rectangle)shapes[1]).Registered);

        Shape first = shapes[0];
        Rectangle rectangle = first as Rectangle;
        Square square = first as Square;
        Console.WriteLine(rectangle != null);
        Console.WriteLine(square == null);
        square = (Square)shapes[1];
        Console.WriteLine(square.Side);
        Console.WriteLine(square.Name);
        Rectangle upcast = square;
        Console.WriteLine(upcast.Area());
        Console.WriteLine(upcast.Describe());

        Console.WriteLine(new Rectangle(2, 3).Equals(new Rectangle(2, 3)));
        Console.WriteLine(new Rectangle(2, 3).Equals(new Rectangle(3, 2)));
        Console.WriteLine(new Rectangle(2, 3).Equals(null));
        Console.WriteLine(new Rectangle(5, 5).Equals(new Square(5)));
        Console.WriteLine(object.Equals(new Rectangle(1, 1), new Rectangle(1, 1)));
        Console.WriteLine(object.Equals(null, null));
        Console.WriteLine(new Rectangle(2, 3).GetHashCode());
        object plain = new object();
        Console.WriteLine(plain.Equals(plain));
        Console.WriteLine(plain.Equals(new object()));
        Console.WriteLine(plain.GetHashCode() == plain.GetHashCode());

        Animal animal = new Dog();
        Dog dog = (Dog)animal;
        Console.WriteLine(animal.Speak());
        Console.WriteLine(dog.Speak());
        Console.WriteLine(animal.Move());
        animal = new Puppy();
        Console.WriteLine(animal.Move());
        Console.WriteLine(new Animal().Move());

        Console.WriteLine(Kind(null));
        Console.WriteLine(Kind("text"));
        Console.WriteLine(Kind(42));
        Console.WriteLine(Kind(true));
        Console.WriteLine(Kind(4.5));
        Console.WriteLine(Kind(new Square(1)));
        Console.WriteLine(Kind(new Rectangle(1, 2)));
        Console.WriteLine(Kind(new Circle(1)));
        Console.WriteLine(Kind(new int[1]));
        Console.WriteLine(Kind(new Money(1)));

        object boxedInt = 42;
        object boxedBool = true;
        object boxedChar = 'x';
        object boxedLong = 1L << 40;
        object boxedDouble = 2.5;
        Console.WriteLine((int)boxedInt + 1);
        Console.WriteLine(!(bool)boxedBool);
        Console.WriteLine((char)boxedChar);
        Console.WriteLine((long)boxedLong);
        Console.WriteLine((double)boxedDouble * 2);
        Console.WriteLine(boxedInt.Equals(42));
        Console.WriteLine(boxedInt.Equals(43));
        Console.WriteLine(boxedInt.Equals(42L));
        Console.WriteLine(boxedInt.ToString() + boxedBool + boxedChar);
        Console.WriteLine(boxedInt.GetHashCode() == 42.GetHashCode());
        Console.WriteLine(boxedInt is int);
        Console.WriteLine(boxedInt is long);
        object[] mixed = { 1, "two", 3.5, 'c', null, new Money(250) };
        string joined = "";
        foreach (object item in mixed) joined += (item == null ? "null" : item.ToString()) + ";";
        Console.WriteLine(joined);

        Money price = new Money(250);
        Money sum = price + new Money(199) * 2;
        Console.WriteLine(sum);
        Console.WriteLine(price < sum);
        Console.WriteLine(price > sum);
        Money tip = 50;
        Console.WriteLine(price + tip);
        Console.WriteLine((int)(price + 5));
        price++;
        Console.WriteLine(price);
        Money before = price++;
        Console.WriteLine(before.Cents + price.Cents);
        price += 1000;
        Console.WriteLine(price);
        if (price) Console.WriteLine("has money");
        Money none = 0;
        Console.WriteLine(none ? "some" : "none");

        Console.WriteLine(21.Doubled());
        Console.WriteLine(shapes[0].IsBig());
        Console.WriteLine(shapes[1].IsBig());
        Console.WriteLine("hey".Shout());
        Console.WriteLine(new int[] { 1, 2, 3 }.Total());
        Console.WriteLine(Extensions.Doubled(4).Doubled());
    }
}

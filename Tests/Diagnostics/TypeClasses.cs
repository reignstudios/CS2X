using System;

// Interfaces are type classes: they can be parameter types and generic constraints, nothing else.
public interface IShape
{
    int Area();
}

public class Box : IShape
{
    public int Area()
    {
        return 4;
    }
}

public class Shutter : IDisposable
{
    public void Dispose()
    {
    }
}

public delegate int Measure(IShape shape); // expect: CS2X1032

public class Holder
{
    public IShape Shape; // expect: CS2X1030
    public IShape Current { get; set; } // expect: CS2X1030
    public IShape[] All; // expect: CS2X1030

    public IShape Find() // expect: CS2X1030
    {
        return null;
    }

    public virtual int Measure(IShape shape) // expect: CS2X1032
    {
        return shape.Area();
    }

    public int Sum(IShape[] shapes) // expect: CS2X1030
    {
        return shapes.Length;
    }
}

public static class Program
{
    private static int Area(IShape shape)
    {
        return shape.Area();
    }

    private static int AreaOf<T>(T shape) where T : IShape
    {
        return shape.Area();
    }

    private static T Identity<T>(T value)
    {
        return value;
    }

    public static void Main()
    {
        Box box = new Box();
        object boxed = box;
        IShape shape = box; // expect: CS2X1030
        IShape cast = (IShape)boxed; // expect: CS2X1030 CS2X1031
        var converted = boxed as IShape; // expect: CS2X1030 CS2X1031
        bool isShape = boxed is IShape; // expect: CS2X1031
        IShape[] shapes = new IShape[2]; // expect: CS2X1030
        Console.WriteLine(Identity<IShape>(box).Area()); // expect: CS2X1030

        // The resource of a using statement is a value like any other: its type must be the class or struct.
        using (IDisposable resource = new Shutter()) // expect: CS2X1030
        {
        }
        using IDisposable declared = new Shutter(); // expect: CS2X1030
        using (Shutter shutter = new Shutter())
        {
        }

        // These are the supported uses.
        Console.WriteLine(Area(box));
        Console.WriteLine(AreaOf(box));
        Console.WriteLine(isShape);
    }
}

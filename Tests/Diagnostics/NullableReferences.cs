#nullable enable // expect: CS2X1009
using System;

// Nullable reference types are not part of CS2X: every reference can be null, and only a value
// type takes "?". Each way a program can ask for them is refused.

public class Node
{
    public string? Name; // expect: CS2X1009
    public Node? Next; // expect: CS2X1009
    public int[]? Items; // expect: CS2X1009
    public int? Count;
    public Point? Place;

    public string? Find(Node? other) // expect: CS2X1009
    {
        return other?.Name;
    }
}

public struct Point
{
    public int X;
}

#nullable disable
#nullable restore

public static class Program
{
    private static T? Value<T>(bool has, T value) where T : struct
    {
        return has ? value : (T?)null;
    }

    private static T? Reference<T>(T value) where T : class // expect: CS2X1009
    {
        return value;
    }

    public static void Main()
    {
        Node node = new Node();
        string text = node.Find(node);
        Console.WriteLine(text!.Length); // expect: CS2X1009
        object? boxed = Value(true, 5); // expect: CS2X1009
        string?[] names = new string?[2]; // expect: CS2X1009
        int? count = node.Count ?? Value(false, 1);
        Console.WriteLine(boxed + " " + names.Length + " " + count + Reference(text));
#nullable enable annotations // expect: CS2X1009
        Console.WriteLine(node.Next!); // expect: CS2X1009
    }
}

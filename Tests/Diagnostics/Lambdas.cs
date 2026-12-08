using System;

public static class Program
{
    public static void Main()
    {
        Func<int, int> twice = x => x * 2; // expect: CS2X1003
        Func<int, int, int> add = (a, b) => a + b; // expect: CS2X1003
        Action hello = delegate { Console.WriteLine("hi"); }; // expect: CS2X1003
        Console.WriteLine(twice(add(1, 2)));
        hello();
    }
}

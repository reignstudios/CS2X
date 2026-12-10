using System;

// A tuple has two to seven elements: the core library has no System.ValueTuple of eight, which is
// the type C# nests the eighth and later elements in.
public static class Program
{
    private static (int, int, int, int, int, int, int, int) Eight() // expect: CS8179
    {
        return (1, 2, 3, 4, 5, 6, 7, 8); // expect: CS8179
    }

    public static void Main()
    {
        var seven = (1, 2, 3, 4, 5, 6, 7);
        var eight = Eight();
        var nine = (1, 2, 3, 4, 5, 6, 7, 8, 9); // expect: CS8179
        Console.WriteLine(seven.Item7 + eight.Item8 + nine.Item9);
    }
}

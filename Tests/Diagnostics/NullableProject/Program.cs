using System;

public static class Program
{
    public static void Main()
    {
        int? count = null;
        Console.WriteLine(count.HasValue ? "has a value" : "refused");
    }
}

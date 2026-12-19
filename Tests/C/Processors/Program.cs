using System;

// Environment.ProcessorCount: how many processors the system has. The test compares the
// number with what .NET says on the same machine.
public static class Program
{
    public static void Main()
    {
        Console.WriteLine(Environment.ProcessorCount);
    }
}

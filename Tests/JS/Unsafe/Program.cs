using System;

// Unsafe code, which the JavaScript target refuses for good: a JavaScript program has no memory
// to point into. Nothing is written for this program.
public static class Program
{
    public static void Main()
    {
        int value = 1;
        unsafe
        {
            int* pointer = &value;
            *pointer = 2;
        }
        Console.WriteLine(value);
    }
}
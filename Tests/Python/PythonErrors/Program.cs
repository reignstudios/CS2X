using System;

// What a Python program does, without the check options, with an error that Python itself
// finds: it is an error of Python, which no catch of the program sees, and the finally blocks
// run. With --null-checks the same program catches a NullReferenceException.
class Node
{
    public int Value;
}

static class Program
{
    static Node Find(int key)
    {
        return key == 1 ? new Node() : null;
    }

    static int Main()
    {
        try
        {
            try
            {
                Console.WriteLine(Find(1).Value);
                Console.WriteLine(Find(2).Value);
                Console.WriteLine("not reached");
            }
            finally
            {
                Console.WriteLine("finally");
            }
        }
        catch (NullReferenceException)
        {
            Console.WriteLine("caught a NullReferenceException");
            return 4;
        }
        catch (Exception)
        {
            Console.WriteLine("caught an Exception");
            return 5;
        }
        return 0;
    }
}

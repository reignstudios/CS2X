using System;

// What a BrightScript program does, without the check options, with what a check would have
// caught (DOCS.md, "Without the checks (BrightScript target)"). The argument chooses the case:
//
//   null      a field of a null reference is read: an error of BrightScript, which no catch of
//             the program sees. The finally blocks run, and the program ends.
//   index     an element past the end of an array is read: null, and an error of BrightScript
//             where the number is used.
//   store     an element past the end of an array is written: the array grows.
//   divide    an int is divided by zero: a number, and no error.
//   cast      a wrong cast: nothing where it is written, and the member that is not there is null.
//
// With the check of each (--null-checks, --bounds-checks, --arithmetic-checks, --cast-checks)
// the same program catches the exception of C#.
class Node
{
    public int Value;
}

class Other
{
    public int Number = 7;
}

static class Program
{
    static Node Find(int key)
    {
        return key == 1 ? new Node() : null;
    }

    static object Make()
    {
        return new Other();
    }

    static int Zero(string[] args)
    {
        return args.Length > 5 ? 1 : 0;
    }

    static int Main(string[] args)
    {
        string what = args.Length > 0 ? args[0] : "null";
        try
        {
            try
            {
                Console.WriteLine("before");
                if (what == "null")
                {
                    Console.WriteLine(Find(1).Value);
                    Console.WriteLine(Find(2).Value);
                }
                else if (what == "index")
                {
                    int[] numbers = new int[3];
                    numbers[2] = 5;
                    int at = 3 + Zero(args);
                    Console.WriteLine(numbers[at - 1]);
                    Console.WriteLine(numbers[at] + 1);
                }
                else if (what == "store")
                {
                    int[] numbers = new int[3];
                    int at = 5 + Zero(args);
                    numbers[at] = 9;
                    Console.WriteLine(numbers.Length);
                    Console.WriteLine(numbers[at]);
                }
                else if (what == "divide")
                {
                    int seven = 7;
                    int result = seven / Zero(args);
                    Console.WriteLine(result > 1000);
                    Console.WriteLine(seven % (Zero(args) + 4));
                }
                else if (what == "cast")
                {
                    Node node = (Node)Make();
                    Console.WriteLine(node != null);
                    Console.WriteLine(node.Value + 1);
                }
                Console.WriteLine("reached");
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
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("caught an IndexOutOfRangeException");
            return 5;
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("caught a DivideByZeroException");
            return 6;
        }
        catch (InvalidCastException)
        {
            Console.WriteLine("caught an InvalidCastException");
            return 7;
        }
        catch (Exception)
        {
            Console.WriteLine("caught an Exception");
            return 8;
        }
        return 0;
    }
}

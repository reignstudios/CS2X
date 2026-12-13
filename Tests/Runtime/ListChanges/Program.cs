using System;
using System.Collections.Generic;

// A list that is changed while a foreach walks it. .NET counts the changes of a list and throws
// InvalidOperationException at the next step of the loop. CS2X checks nothing: the loop goes on
// over the list as it now is, on every target (DOCS.md, "Collections").
public static class Program
{
    public static void Main()
    {
        List<int> numbers = new List<int>();
        numbers.Add(1);
        numbers.Add(2);
        numbers.Add(3);

        string walked = "";
        try
        {
            foreach (int number in numbers)
            {
                walked += number + " ";
                if (number < 3) numbers.Add(number * 10);
            }
            Console.WriteLine("added while walking: walked " + walked + "of " + numbers.Count);
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine("added while walking: stopped after " + walked);
        }

        walked = "";
        try
        {
            foreach (int number in numbers)
            {
                walked += number + " ";
                if (number == 2) numbers.RemoveAt(0);
            }
            Console.WriteLine("removed while walking: walked " + walked + "of " + numbers.Count);
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine("removed while walking: stopped after " + walked);
        }

        // Walking by index is the same everywhere.
        walked = "";
        for (int i = 0; i < numbers.Count; i++)
        {
            walked += numbers[i] + " ";
            if (numbers[i] == 3) numbers.Add(4);
        }
        Console.WriteLine("by index: walked " + walked + "of " + numbers.Count);
    }
}

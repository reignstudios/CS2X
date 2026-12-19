using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

// System.Threading.Tasks.Parallel: For, ForEach and Invoke with bodies that are methods and local
// functions, the options, and an exception in a body. Every loop prints what it computed once it
// has returned, so the output is the same however many threads ran it, and with one thread.

public class Squares
{
    public long[] Values;
    public long Total;
    private readonly object _gate = new object();

    public Squares(int count)
    {
        Values = new long[count];
    }

    // Each round writes an element of its own.
    public void Fill(int index)
    {
        Values[index] = (long)index * index;
    }

    // Every round changes the same field.
    public void Add(int index)
    {
        lock (_gate)
        {
            Total += Values[index];
        }
    }

    public void AddLong(long index)
    {
        Interlocked.Add(ref Total, index);
    }
}

public class Word
{
    public string Text;
    public int Length;

    public Word(string text)
    {
        Text = text;
    }
}

public class Step
{
    public int Result;
    private readonly int _value;

    public Step(int value)
    {
        _value = value;
    }

    public void Run()
    {
        int result = 0;
        for (int i = 0; i <= _value; i++) result += i;
        Result = result;
    }
}

public static class Program
{
    private static int s_measured;
    private static readonly object s_gate = new object();

    private static void Measure(Word word)
    {
        word.Length = word.Text.Length;
        Interlocked.Increment(ref s_measured);
    }

    private static void Fail(int index)
    {
        if (index == 37) throw new InvalidOperationException("round " + index);
    }

    private static void Nothing(int index)
    {
        throw new Exception("never called");
    }

    public static void Main()
    {
        // A method of an object as the body.
        var squares = new Squares(100000);
        ParallelLoopResult result = Parallel.For(0, squares.Values.Length, squares.Fill);
        Parallel.For(0, squares.Values.Length, squares.Add);
        Console.WriteLine("for: " + result.IsCompleted + " " + squares.Values[999] + " " + squares.Total);

        // A range that does not start at 0, and ranges with nothing in them.
        squares.Total = 0;
        Parallel.For(100, 110, squares.Add);
        Parallel.For(5, 5, Nothing);
        Parallel.For(9, 3, Nothing);
        Console.WriteLine("range: " + squares.Total);

        // A local function that uses the variables of its method.
        int[] counts = new int[4];
        long sum = 0;
        void Count(int index)
        {
            lock (s_gate)
            {
                counts[index % counts.Length]++;
                sum += index;
            }
        }
        Parallel.For(0, 1000, Count);
        Console.WriteLine("local function: " + counts[0] + " " + counts[1] + " " + counts[2] + " " + counts[3] + " " + sum);

        // Long indices.
        squares.Total = 0;
        Parallel.For(4000000000L, 4000000100L, squares.AddLong);
        Console.WriteLine("long: " + squares.Total);

        // The options: one thread, two threads.
        var options = new ParallelOptions();
        Console.WriteLine("options: " + options.MaxDegreeOfParallelism);
        options.MaxDegreeOfParallelism = 1;
        squares.Total = 0;
        Parallel.For(0, 1000, options, squares.Add);
        long one = squares.Total;
        options.MaxDegreeOfParallelism = 2;
        squares.Total = 0;
        Parallel.For(0, 1000, options, squares.Add);
        Console.WriteLine("threads: " + one + " " + squares.Total);

        // The elements of an array and the items of a list.
        Word[] words = { new Word("one"), new Word("three"), new Word("fifteen"), new Word("") };
        Parallel.ForEach(words, Measure);
        var list = new List<Word>();
        for (int i = 0; i < 500; i++) list.Add(new Word(new string('x', i % 7)));
        Parallel.ForEach(list, Measure);
        int lengths = 0;
        foreach (Word word in list) lengths += word.Length;
        Console.WriteLine("foreach: " + words[0].Length + words[1].Length + words[2].Length + words[3].Length + " " + lengths + " " + s_measured);
        Parallel.ForEach(new Word[0], Measure);
        Parallel.ForEach(new List<Word>(), Measure);

        // Actions.
        var steps = new Step[] { new Step(10), new Step(100), new Step(1000) };
        Parallel.Invoke(steps[0].Run, steps[1].Run, steps[2].Run);
        Console.WriteLine("invoke: " + steps[0].Result + " " + steps[1].Result + " " + steps[2].Result);

        // An exception in a body comes out of the loop, in an AggregateException.
        try
        {
            Parallel.For(0, 100, Fail);
            Console.WriteLine("not reached");
        }
        catch (AggregateException error)
        {
            Console.WriteLine("exception: " + (error.InnerException is InvalidOperationException) + " " + error.InnerException.Message);
        }

        // And the loops after it run as before.
        squares.Total = 0;
        Parallel.For(0, 10, squares.Add);
        Console.WriteLine("after: " + squares.Total);
    }
}

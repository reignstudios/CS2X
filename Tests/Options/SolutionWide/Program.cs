using System;
using Shapes;

// Uses code of three projects: this one, the Shapes library (which carries [module: SkipLocalsInit])
// and the core library. Every function has locals, so the generated C shows whether they are zeroed.
public static class Program
{
    private static int Count(string text, char wanted)
    {
        int count = 0;
        foreach (char c in text)
        {
            if (c == wanted) count++;
        }
        return count;
    }

    private static int Largest(int[] values)
    {
        int largest = values[0];
        int index;
        for (index = 1; index < values.Length; index++)
        {
            if (values[index] > largest) largest = values[index];
        }
        return largest;
    }

    public static void Main()
    {
        Size[] sizes = new Size[3];
        for (int i = 0; i < sizes.Length; i++)
        {
            sizes[i].Width = (i + 1) * 2;
            sizes[i].Height = (i + 1) * 2 + 1;
        }

        Console.WriteLine(Geometry.Total(sizes));
        Console.WriteLine(Geometry.Describe(sizes[1]));
        Console.WriteLine(Count("banana", 'a'));
        Console.WriteLine(Largest(new int[] { 4, 9, 2 }));
        Console.WriteLine("ab".ToUpper() + 1234.ToString());
        Console.WriteLine(Geometry.OptionsSeen() >= 0);
    }
}

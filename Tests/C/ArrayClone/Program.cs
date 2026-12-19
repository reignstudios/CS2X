using System;

// Array.Clone: a new array of the same type with the same elements. Values are copied, and
// references refer to the same objects.
public struct Light
{
    public float X;
    public float Y;
    public int Color;
    public string Name;
}

public class Node
{
    public int Value;
}

public static class Program
{
    private static string Text(int[] items)
    {
        string text = "";
        for (int i = 0; i < items.Length; i++) text += (i == 0 ? "" : " ") + items[i];
        return text;
    }

    public static void Main()
    {
        int[] numbers = { 1, 2, 3, 4, 5 };
        int[] copy = (int[])numbers.Clone();
        copy[0] = 100;
        numbers[4] = 500;
        Console.WriteLine(Text(numbers) + " | " + Text(copy) + " | " + (copy != numbers) + " " + copy.Length);

        Light[] lights = new Light[3];
        for (int i = 0; i < lights.Length; i++)
        {
            lights[i].X = i + 0.5f;
            lights[i].Y = -i;
            lights[i].Color = i * 1000;
            lights[i].Name = "light " + i;
        }
        Light[] moved = (Light[])lights.Clone();
        moved[1].X = 99.0f;
        moved[1].Name = "moved";
        lights[2].Color = -1;
        for (int i = 0; i < lights.Length; i++)
        {
            Console.WriteLine(lights[i].X + " " + lights[i].Y + " " + lights[i].Color + " " + lights[i].Name + " | " + moved[i].X + " " + moved[i].Y + " " + moved[i].Color + " " + moved[i].Name);
        }

        Node[] nodes = { new Node { Value = 1 }, null, new Node { Value = 3 } };
        Node[] same = (Node[])nodes.Clone();
        same[0].Value = 10;
        same[2] = new Node { Value = 30 };
        Console.WriteLine(nodes[0].Value + " " + (nodes[1] == null) + " " + nodes[2].Value + " | " + same[0].Value + " " + (same[1] == null) + " " + same[2].Value + " | " + (nodes[0] == same[0]));

        string[] words = { "one", "two", "three" };
        string[] again = (string[])words.Clone();
        again[1] = "zwei";
        Console.WriteLine(words[0] + " " + words[1] + " " + words[2] + " | " + again[0] + " " + again[1] + " " + again[2]);

        long[] wide = { long.MaxValue, long.MinValue, 0 };
        long[] wideCopy = (long[])wide.Clone();
        double[] reals = { 1.5, -2.25 };
        double[] realsCopy = (double[])reals.Clone();
        byte[] bytes = { 255, 0, 127 };
        byte[] bytesCopy = (byte[])bytes.Clone();
        Console.WriteLine(wideCopy[0] + " " + wideCopy[1] + " " + wideCopy[2] + " " + realsCopy[0] + " " + realsCopy[1] + " " + bytesCopy[0] + " " + bytesCopy[1] + " " + bytesCopy[2]);

        int[] none = new int[0];
        int[] noneCopy = (int[])none.Clone();
        Console.WriteLine(noneCopy.Length + " " + (noneCopy != none));

        // Through the base class, and a copy of a copy that the collector has to keep.
        Array array = numbers;
        object cloned = array.Clone();
        int[] third = (int[])((int[])cloned).Clone();
        GC.Collect();
        Console.WriteLine(Text(third) + " " + Array.Empty<int>().Length + " " + (Array.Empty<string>() == Array.Empty<string>()));
    }
}

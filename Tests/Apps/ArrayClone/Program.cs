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

// A struct with a struct in it: the copy of a value is the copy of all of it.
public struct Spot
{
    public Light Light;
    public int Index;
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

    // A copy of this method for each element type: each knows what its array holds.
    private static T[] Copy<T>(T[] items)
    {
        return (T[])items.Clone();
    }

    private static void Numbers()
    {
        int[] numbers = { 1, 2, 3, 4, 5 };
        int[] copy = (int[])numbers.Clone();
        copy[0] = 100;
        numbers[4] = 500;
        Console.WriteLine(Text(numbers) + " | " + Text(copy) + " | " + (copy != numbers) + " " + copy.Length);

        long[] wide = { long.MaxValue, long.MinValue, 0 };
        long[] wideCopy = (long[])wide.Clone();
        double[] reals = { 1.5, -2.25 };
        double[] realsCopy = (double[])reals.Clone();
        byte[] bytes = { 255, 0, 127 };
        byte[] bytesCopy = (byte[])bytes.Clone();
        wide[2] = 7;
        reals[0] = 0.0;
        bytes[1] = 9;
        Console.WriteLine(wideCopy[0] + " " + wideCopy[1] + " " + wideCopy[2] + " " + realsCopy[0] + " " + realsCopy[1] + " " + bytesCopy[0] + " " + bytesCopy[1] + " " + bytesCopy[2]);

        // Every other kind of number an array has.
        bool[] flags = { true, false, true };
        bool[] flagsCopy = (bool[])flags.Clone();
        char[] letters = { 'a', 'b', 'c' };
        char[] lettersCopy = (char[])letters.Clone();
        short[] shorts = { -32768, 32767 };
        short[] shortsCopy = (short[])shorts.Clone();
        ushort[] words = { 65535, 1 };
        ushort[] wordsCopy = (ushort[])words.Clone();
        sbyte[] small = { -128, 127 };
        sbyte[] smallCopy = (sbyte[])small.Clone();
        uint[] unsigned = { 4000000000, 5 };
        uint[] unsignedCopy = (uint[])unsigned.Clone();
        ulong[] large = { 1099511627776, 3 };
        ulong[] largeCopy = (ulong[])large.Clone();
        float[] singles = { 1.5f, -0.25f };
        float[] singlesCopy = (float[])singles.Clone();
        flags[0] = false;
        letters[0] = 'z';
        shorts[0] = 0;
        words[0] = 0;
        small[0] = 0;
        unsigned[0] = 0;
        large[0] = 0;
        singles[0] = 0.0f;
        Console.WriteLine(flagsCopy[0] + " " + flagsCopy[1] + " " + flagsCopy.Length + " " + lettersCopy[0] + lettersCopy[1] + lettersCopy[2] + " " + shortsCopy[0] + " " + shortsCopy[1]
            + " " + wordsCopy[0] + " " + wordsCopy[1] + " " + smallCopy[0] + " " + smallCopy[1]);
        Console.WriteLine(unsignedCopy[0] + " " + unsignedCopy[1] + " " + largeCopy[0] + " " + largeCopy[1] + " " + largeCopy.Length + " " + singlesCopy[0] + " " + singlesCopy[1]);

        int[] none = new int[0];
        int[] noneCopy = (int[])none.Clone();
        Console.WriteLine(noneCopy.Length + " " + (noneCopy != none));

        // Through the base class, and a copy of a copy that the collector has to keep.
        Array array = numbers;
        object cloned = array.Clone();
        int[] third = (int[])((int[])cloned).Clone();
        Array wideArray = wideCopy;
        long[] wideThird = (long[])wideArray.Clone();
        GC.Collect();
        Console.WriteLine(Text(third) + " " + wideThird[0] + " " + wideThird.Length + " " + Array.Empty<int>().Length + " " + (Array.Empty<string>() == Array.Empty<string>()));
    }

    private static void Structs()
    {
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

        Spot[] spots = new Spot[2];
        spots[0].Light = lights[0];
        spots[0].Index = 10;
        spots[1].Light = lights[1];
        spots[1].Index = 11;
        Spot[] spotsCopy = (Spot[])spots.Clone();
        spotsCopy[0].Light.Color = 5;
        spotsCopy[0].Light.Name = "copy";
        spots[1].Light.X = -1.0f;
        spots[1].Index = 0;
        Console.WriteLine(spots[0].Light.Color + " " + spots[0].Light.Name + " " + spots[1].Light.X + " " + spots[1].Index
            + " | " + spotsCopy[0].Light.Color + " " + spotsCopy[0].Light.Name + " " + spotsCopy[1].Light.X + " " + spotsCopy[1].Index);

        // An array of structs that the call knows as an Array only.
        Array plain = spots;
        Spot[] through = (Spot[])plain.Clone();
        through[0].Light.Color = 77;
        through[0].Index = 78;
        spots[1].Light.Name = "late";
        Array empty = new Light[0];
        Light[] emptyCopy = (Light[])empty.Clone();
        Console.WriteLine(spots[0].Light.Color + " " + spots[0].Index + " " + spots[1].Light.Name + " | " + through[0].Light.Color + " " + through[0].Index + " " + through[1].Light.Name
            + " " + through.Length + " | " + emptyCopy.Length);

        (int Number, string Word)[] pairs = { (1, "one"), (2, "two") };
        (int Number, string Word)[] pairsCopy = ((int Number, string Word)[])pairs.Clone();
        pairsCopy[0].Number = 10;
        pairs[1].Word = "zwei";
        Console.WriteLine(pairs[0].Number + " " + pairs[1].Word + " | " + pairsCopy[0].Number + " " + pairsCopy[1].Word);
    }

    private static void References()
    {
        Node[] nodes = { new Node { Value = 1 }, null, new Node { Value = 3 } };
        Node[] same = (Node[])nodes.Clone();
        same[0].Value = 10;
        same[2] = new Node { Value = 30 };
        Console.WriteLine(nodes[0].Value + " " + (nodes[1] == null) + " " + nodes[2].Value + " | " + same[0].Value + " " + (same[1] == null) + " " + same[2].Value + " | " + (nodes[0] == same[0]) + " " + same.Length);

        string[] words = { "one", "two", "three" };
        string[] again = (string[])words.Clone();
        again[1] = "zwei";
        Console.WriteLine(words[0] + " " + words[1] + " " + words[2] + " | " + again[0] + " " + again[1] + " " + again[2]);

        // An array of arrays is an array of references: the rows are the same arrays.
        int[][] rows = { new[] { 1, 2 }, new[] { 3 }, null };
        int[][] rowsCopy = (int[][])rows.Clone();
        rowsCopy[0][0] = 7;
        rowsCopy[1] = new[] { 8, 9 };
        Console.WriteLine(Text(rows[0]) + " " + Text(rows[1]) + " " + (rows[2] == null) + " | " + Text(rowsCopy[0]) + " " + Text(rowsCopy[1]) + " " + (rowsCopy[2] == null) + " " + rowsCopy.Length);

        // Only nulls, and an array that ends with them.
        Node[] nothing = new Node[3];
        Node[] nothingCopy = (Node[])nothing.Clone();
        string[] tail = { "first", null, null };
        Array tailArray = tail;
        string[] tailCopy = (string[])tailArray.Clone();
        Console.WriteLine(nothingCopy.Length + " " + (nothingCopy[0] == null) + " " + (nothingCopy[2] == null) + " " + tailCopy.Length + " " + tailCopy[0] + " " + (tailCopy[2] == null));
    }

    private static void Generic()
    {
        int[] numbers = { 4, 5, 6 };
        int[] numbersCopy = Copy(numbers);
        numbers[0] = 0;

        Light[] lights = new Light[2];
        lights[0].Name = "first";
        lights[1].Name = "second";
        Light[] lightsCopy = Copy(lights);
        lights[0].Name = "changed";

        string[] words = { "a", "b" };
        string[] wordsCopy = Copy(words);
        words[1] = "c";
        Console.WriteLine(Text(numbersCopy) + " " + lightsCopy[0].Name + " " + lightsCopy[1].Name + " " + wordsCopy[0] + wordsCopy[1] + " " + (wordsCopy != words));
    }

    public static void Main()
    {
        Numbers();
        Structs();
        References();
        Generic();
    }
}

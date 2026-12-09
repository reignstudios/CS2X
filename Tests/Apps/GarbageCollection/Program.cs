using System;

// GarbageCollection: a program that allocates far more memory than it keeps. It only finishes
// when the collector frees what is no longer referenced (the large arrays alone add up to about
// 3 GB, more than a 32-bit program can address), and it only prints the right numbers when the
// collector leaves alone what is still referenced: objects reached from a static field, from a
// local variable, from another object and from an array.
public static class Program
{
    private sealed class Node
    {
        public Node Next;
        public int Value;

        public Node(int value, Node next)
        {
            Value = value;
            Next = next;
        }
    }

    private struct Pair
    {
        public Node First;
        public int[] Second;
    }

    private static Node kept;
    private static readonly int[][] table = new int[64][];

    private static Node BuildList(int count, int seed)
    {
        Node head = null;
        for (int i = 0; i < count; i++) head = new Node(seed + i, head);
        return head;
    }

    private static long Sum(Node head)
    {
        long sum = 0;
        for (Node node = head; node != null; node = node.Next) sum += node.Value;
        return sum;
    }

    private static int[] Filled(int length, int seed)
    {
        int[] values = new int[length];
        for (int i = 0; i < length; i++) values[i] = seed * 31 + i;
        return values;
    }

    public static void Main()
    {
        // Survivors, made first so that everything after them has a chance to overwrite them.
        kept = BuildList(50000, 7);
        Node local = BuildList(1000, 3);
        Pair pair;
        pair.First = BuildList(100, 11);
        pair.Second = Filled(5000, 5);
        string text = "";
        for (int i = 0; i < 20; i++) text += (char)('a' + i);

        // Short-lived lists: 8 million small objects, none of them kept.
        long lists = 0;
        for (int round = 0; round < 400; round++) lists += Sum(BuildList(20000, round));
        Console.WriteLine("short-lived lists: " + lists);

        // Large arrays: 48000 arrays of 64 KB. The table keeps the newest 64.
        long arrays = 0;
        for (int round = 0; round < 48000; round++)
        {
            byte[] block = new byte[65536];
            block[round & 65535] = (byte)round;
            arrays += block[round & 65535] + block.Length;
            if ((round & 15) == 0) table[(round >> 4) & 63] = Filled(1000, round);
        }
        Console.WriteLine("large arrays: " + arrays);

        // Strings: each concatenation makes a new string and drops the old one.
        string line = "";
        int characters = 0;
        for (int round = 0; round < 20000; round++)
        {
            line = line.Length < 200 ? line + (char)('0' + round % 10) : "";
            characters += line.Length;
        }
        Console.WriteLine("strings: " + characters);

        // What was kept is still what it was.
        Console.WriteLine("static list: " + Sum(kept));
        Console.WriteLine("local list: " + Sum(local));
        Console.WriteLine("struct fields: " + Sum(pair.First) + " " + (pair.Second[0] + pair.Second[4999]));
        Console.WriteLine("string: " + text);

        long tableSum = 0;
        for (int i = 0; i < table.Length; i++)
        {
            int[] values = table[i];
            for (int j = 0; j < values.Length; j++) tableSum += values[j];
        }
        Console.WriteLine("table: " + tableSum);
    }
}

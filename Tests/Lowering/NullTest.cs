using System;

// The program of NullTestTests: one method for each use of "??", "?.", "?[]" and "??=" the tests
// look at in the IntermediateSyntax. It is loaded, not run; Tests/Apps/NullOperators and
// Tests/Threads/ThreadNullOperators are the programs that run.

public class Node
{
    public string Name;
    public int Count;
    public Node Next;
    public int[] Items;
    public static Node Root;
    private string label;
    private string[] slots = new string[4];

    public string Label
    {
        get { return label; }
        set { label = value; }
    }

    public string this[int index]
    {
        get { return slots[index]; }
        set { slots[index] = value; }
    }

    public int Bump()
    {
        Count = Count + 1;
        return Count;
    }
}

public static class Program
{
    private static int field;

    public static int Next()
    {
        field = field + 1;
        return field;
    }

    private static string Find()
    {
        return field > 0 ? "found" : null;
    }

    // ---- What has one form ----------------------------------------------------------------------

    private static string Local(string text)
    {
        return text ?? "none";
    }

    private static string Computed()
    {
        return Find() ?? "none";
    }

    private static string Element(string[] texts, int index)
    {
        return texts[index] ?? "none";
    }

    private static void CallLocal(Node node)
    {
        node?.Bump();
    }

    private static string AssignLocal(string text)
    {
        return text ??= "set";
    }

    private static void AssignStatement(Node node)
    {
        node.Name ??= "set";
    }

    // ---- What has two forms ---------------------------------------------------------------------

    private static string Field(Node node)
    {
        return node.Name ?? "none";
    }

    private static Node Static()
    {
        return Node.Root ?? new Node();
    }

    private static string ByReference(ref string text)
    {
        return text ?? "none";
    }

    private static void Call(Node node)
    {
        node.Next?.Bump();
    }

    private static string Member(Node node)
    {
        return node.Next?.Name;
    }

    private static string Chain(Node node)
    {
        return node.Next?.Next?.Name;
    }

    private static int UnderCoalesce(Node node)
    {
        return node.Next?.Count ?? -1;
    }

    private static int Index(Node node)
    {
        return node.Items?[1] ?? -1;
    }

    private static string AssignUsed(Node node)
    {
        return node.Name ??= "set";
    }

    private static string AssignElementUsed(string[] texts)
    {
        return texts[Next()] ??= "set";
    }

    // ---- "??=" on accessors: a write through accessors -------------------------------------------

    private static void AssignProperty(Node node)
    {
        node.Label ??= Find();
    }

    private static string AssignIndexerUsed(Node node, int at)
    {
        return node[at] ??= Find();
    }

    public static void Main()
    {
        Node node = new Node();
        string[] texts = new string[4];
        string text = null;
        CallLocal(node);
        AssignStatement(node);
        Call(node);
        AssignProperty(node);
        string all = Local(text) + Computed() + Element(texts, 1) + AssignLocal(text) + Field(node) + Static().Name + ByReference(ref text);
        all = all + Member(node) + Chain(node) + UnderCoalesce(node) + Index(node) + AssignUsed(node) + AssignElementUsed(texts) + AssignIndexerUsed(node, 1);
        Console.WriteLine(all);
    }
}

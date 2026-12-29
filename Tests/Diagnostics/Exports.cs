using System;
using System.Runtime.InteropServices;

// A method a host calls when the program is built as a library is a static method with
// [UnmanagedCallersOnly(EntryPoint = "name")]. The name is what a host calls it by: letters of
// ASCII, digits and '_', no name of the runtime of a library, and the name of one method.
// (What cannot be the type of a parameter is refused by the C# compiler: ExportTests.)
public struct Point
{
    public int X, Y;
}

public enum Color { Red, Green }

public static class Exported
{
    // Names a host can call a method by.
    [UnmanagedCallersOnly(EntryPoint = "add")]
    public static int Add(int a, int b) { return a + b; }

    [UnmanagedCallersOnly(EntryPoint = "_scale_2")]
    public static Point Scale(Point point, double by, Color color, bool flip, char mark, long more) { return point; }

    [UnmanagedCallersOnly(EntryPoint = "Main")]
    public static void NotTheStart() { }

    // Without EntryPoint a method is not exported, so it has no name to check.
    [UnmanagedCallersOnly]
    public static void NotExported() { }

    // Not a name.
    [UnmanagedCallersOnly(EntryPoint = "")] // expect: CS2X1067
    public static void Empty() { }

    [UnmanagedCallersOnly(EntryPoint = "2fast")] // expect: CS2X1067
    public static void Digit() { }

    [UnmanagedCallersOnly(EntryPoint = "a-b")] // expect: CS2X1067
    public static void Dash() { }

    [UnmanagedCallersOnly(EntryPoint = "a b")] // expect: CS2X1067
    public static void Space() { }

    [UnmanagedCallersOnly(EntryPoint = "gr\u00F6\u00DFe")] // expect: CS2X1067
    public static void Letters() { }

    // Names of the runtime of a library.
    [UnmanagedCallersOnly(EntryPoint = "CS2X_Main")] // expect: CS2X1067
    public static void Start() { }

    [UnmanagedCallersOnly(EntryPoint = "CS2X_Shutdown")] // expect: CS2X1067
    public static void Stop() { }

    [UnmanagedCallersOnly(EntryPoint = "main")] // expect: CS2X1067
    public static void Lower() { }

    [UnmanagedCallersOnly(EntryPoint = "cs2x_alloc")] // expect: CS2X1067
    public static void Runtime() { }

    [UnmanagedCallersOnly(EntryPoint = "Cs2X")] // expect: CS2X1067
    public static void AnyCase() { }

    [UnmanagedCallersOnly(EntryPoint = "GC_malloc")] // expect: CS2X1067
    public static void Collector() { }

    // "gc_" in lower case is no name of BoehmGC, and neither is a name with cs2x inside it.
    [UnmanagedCallersOnly(EntryPoint = "gc_count")]
    public static void Fine() { }

    [UnmanagedCallersOnly(EntryPoint = "my_cs2x")]
    public static void AlsoFine() { }

    // One name, two methods: both are reported.
    [UnmanagedCallersOnly(EntryPoint = "twice")] // expect: CS2X1067
    public static void First() { }
}

public struct Other
{
    public int Value;

    [UnmanagedCallersOnly(EntryPoint = "twice")] // expect: CS2X1067
    public static void Second() { }

    // A static method of a struct is exported like one of a class.
    [UnmanagedCallersOnly(EntryPoint = "of_struct")]
    public static int OfStruct(Other other) { return other.Value; }
}

public static class Program
{
    public static int Main()
    {
        // A local function may have the attribute and is not exported.
        [UnmanagedCallersOnly(EntryPoint = "local")] // expect: CS2X1068
        static int Local(int a) { return a; }

        [UnmanagedCallersOnly]
        static int LocalWithout(int a) { return a; }

        return 0;
    }
}

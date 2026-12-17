using System;

// Extern properties and an extern constructor of a program's own on the Java target.
// A property has its attribute on itself, for a property that is only read, or on each
// accessor: the value written is the last operand. A name alone is a static method, so a
// field or a constant of Java is text: it is in parentheses here. A constructor makes what its
// attribute names, and its type has the attribute as well: it is a type of Java, not one
// CS2X writes.
public static class Settings
{
    [CS2X.Native("(java.lang.Integer.MAX_VALUE)")]
    public static extern int Largest { get; }

    public static extern string Name
    {
        [CS2X.Native("java.lang.System.getProperty(\"cs2x.test.name\")")] get;
        [CS2X.Native("java.lang.System.setProperty(\"cs2x.test.name\", $0)")] set;
    }
}

[CS2X.Native("java.lang.StringBuilder")]
public sealed class Builder
{
    [CS2X.Native("new java.lang.StringBuilder()")]
    public extern Builder();

    [CS2X.Native("$0.length()")]
    public extern int Length { get; }

    [CS2X.Native("$0.append($1)")]
    public extern void Append(string text);

    [CS2X.Native("$0.toString()")]
    public extern string Text();
}

public static class Program
{
    public static void Main()
    {
        Console.WriteLine(Settings.Largest);
        Settings.Name = "abc";
        Console.WriteLine(Settings.Name);

        Builder builder = new Builder();
        builder.Append("one");
        builder.Append("two");
        Console.WriteLine(builder.Length);
        Console.WriteLine(builder.Text());
    }
}

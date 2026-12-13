using System;

// Strings: literals, escapes, concatenation, comparison, indexing and the CoreLib string methods.
public static class Program
{
    private static string Reverse(string text)
    {
        char[] buffer = new char[text.Length];
        for (int i = 0; i < text.Length; i++) buffer[text.Length - 1 - i] = text[i];
        return new string(buffer, 0, buffer.Length);
    }

    private static string Repeat(string text, int count)
    {
        string result = "";
        for (int i = 0; i < count; i++) result += text;
        return result;
    }

    private static int CountWords(string text)
    {
        int count = 0;
        bool inWord = false;
        foreach (char c in text)
        {
            if (char.IsWhiteSpace(c))
            {
                inWord = false;
            }
            else if (!inWord)
            {
                inWord = true;
                count++;
            }
        }
        return count;
    }

    public static void Main()
    {
        string hello = "Hello";
        string world = "World";
        string both = hello + ", " + world + "!";
        Console.WriteLine(both);
        Console.WriteLine(both.Length);
        Console.WriteLine(both[4]);
        Console.WriteLine(both.Substring(7));
        Console.WriteLine(both.Substring(7, 5));
        Console.WriteLine(both.IndexOf('W'));
        Console.WriteLine(both.IndexOf("World"));
        Console.WriteLine(both.IndexOf("world"));
        Console.WriteLine(both.Contains("lo, W"));
        Console.WriteLine(both.StartsWith("Hello"));
        Console.WriteLine(both.EndsWith("World"));
        Console.WriteLine(both.ToUpper());
        Console.WriteLine(both.ToLower());
        Console.WriteLine("[" + "   padded \t ".Trim() + "]");

        Console.WriteLine("value: " + 42);
        Console.WriteLine("value: " + 42L + " " + 7u + " " + true + " " + 'c' + " " + 1.5);
        Console.WriteLine(1 + 2 + "three" + 4 + 5);
        Console.WriteLine("null: [" + null + "]");
        string nothing = null;
        Console.WriteLine("null: [" + nothing + "]");
        object held = "99";
        Console.WriteLine("object: " + held);

        int answer = 42;
        string name = "CS2X";
        Console.WriteLine($"{name} says {answer}, twice {answer * 2} and {answer > 40}");
        Console.WriteLine($"plain");
        Console.WriteLine($"{{braces}} {name}");

        string a = "abc";
        string b = "ab";
        b += "c";
        Console.WriteLine(a == b);
        Console.WriteLine(a != b);
        Console.WriteLine(a.Equals(b));
        Console.WriteLine(object.ReferenceEquals(a, "abc"));
        Console.WriteLine(a == null);
        Console.WriteLine(nothing == null);
        Console.WriteLine(string.IsNullOrEmpty(nothing));
        Console.WriteLine(string.IsNullOrEmpty(""));
        Console.WriteLine(string.IsNullOrEmpty(a));
        Console.WriteLine(string.CompareOrdinal("apple", "banana") < 0);
        Console.WriteLine(string.CompareOrdinal("pear", "pea") > 0);
        Console.WriteLine(string.CompareOrdinal("same", "same"));
        Console.WriteLine(a.GetHashCode() == b.GetHashCode());

        Console.WriteLine("tab\there");
        Console.WriteLine("quote \" backslash \\ apostrophe '");
        Console.WriteLine("question marks ??) and trigraph-like ??/ text");
        Console.WriteLine(@"verbatim \n stays");
        Console.WriteLine("line one\nline two");
        Console.WriteLine("caf\u00e9 \u20ac \u4e2d\u6587 na\u00efve");
        Console.WriteLine("\x41\x42C");
        Console.WriteLine("".Length);
        Console.WriteLine("\0".Length);
        Console.WriteLine('\'');
        Console.WriteLine('\\');
        Console.WriteLine((int)'\n');

        Console.WriteLine(Reverse("stressed"));
        Console.WriteLine(Repeat("ab", 5));
        Console.WriteLine(Repeat("x", 0).Length);
        Console.WriteLine(CountWords("  the quick  brown fox "));

        char[] letters = "hello".ToCharArray();
        letters[0] = 'j';
        Console.WriteLine(new string(letters, 0, letters.Length));
        Console.WriteLine(new string('-', 10));

        Console.WriteLine(int.Parse("12345") + 1);
        Console.WriteLine(int.Parse(" -77 "));
        Console.WriteLine(long.Parse("9000000000"));

        Console.WriteLine(char.IsDigit('7'));
        Console.WriteLine(char.IsLetter('7'));
        Console.WriteLine(char.ToUpper('q'));
        Console.WriteLine('x'.ToString() + 'y');
        Console.WriteLine(123.ToString().Length);
        Console.WriteLine(true.ToString());
        Console.WriteLine((-5).ToString());

        Console.Write("no newline");
        Console.Write(' ');
        Console.Write(1);
        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine("end");
    }
}

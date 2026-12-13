using System;

// Argument checks (cs2x --argument-checks): library routines validate their arguments and raise an
// exception instead of reading or writing outside a string or an array. This program passes bad
// arguments on purpose, so it is only ever built with argument checks (see required-options.txt).
//
// .NET raises ArgumentOutOfRangeException, ArgumentNullException or ArgumentException in these
// places; CS2X raises IndexOutOfRangeException, NullReferenceException or InvalidCastException
// from its native routines. The program therefore catches Exception and prints the same on both.
// Every reference used as the object of a call is valid, and every array index is in range, so
// no other check is involved.
public static class Program
{
    private delegate void Case();

    private static char[] letters = new char[] { 'a', 'b', 'c', 'd' };
    private static int[] numbers = new int[] { 1, 2, 3, 4 };
    private static int[] target = new int[4];
    private static string text = "hello";
    private static int minusOne = -1;

    private static void Run(string name, Case body)
    {
        try
        {
            body();
            Console.WriteLine(name + ": accepted");
        }
        catch (Exception)
        {
            Console.WriteLine(name + ": rejected");
        }
    }

    private static void Show(string value)
    {
        Console.WriteLine("  [" + value + "]");
    }

    private static void SubstringWhole() { Show(text.Substring(0, 5)); }
    private static void SubstringEnd() { Show(text.Substring(5)); }
    private static void SubstringMiddle() { Show(text.Substring(1, 3)); }
    private static void SubstringStartTooLarge() { Show(text.Substring(6)); }
    private static void SubstringTooLong() { Show(text.Substring(2, 4)); }
    private static void SubstringNegativeStart() { Show(text.Substring(minusOne, 2)); }
    private static void SubstringNegativeLength() { Show(text.Substring(1, minusOne)); }

    private static void StringFromChars() { Show(new string(letters, 1, 3)); }
    private static void StringFromCharsEmpty() { Show(new string(letters, 4, 0)); }
    private static void StringFromCharsTooLong() { Show(new string(letters, 2, 3)); }
    private static void StringFromCharsNegative() { Show(new string(letters, minusOne, 1)); }
    private static void StringFromCharsNull()
    {
        char[] none = null;
        Show(new string(none, 0, 1));
    }
    private static void StringOfChar() { Show(new string('x', 3)); }
    private static void StringOfCharNegative() { Show(new string('x', minusOne)); }

    private static void CopyAll()
    {
        Array.Copy(numbers, target, 4);
        Show(target[0] + " " + target[3]);
    }
    private static void CopyNothing() { Array.Copy(numbers, 4, target, 4, 0); }
    private static void CopyTooMany() { Array.Copy(numbers, target, 5); }
    private static void CopyPastSource() { Array.Copy(numbers, 2, target, 0, 3); }
    private static void CopyPastTarget() { Array.Copy(numbers, 0, target, 2, 3); }
    private static void CopyNegative() { Array.Copy(numbers, minusOne, target, 0, 1); }
    private static void CopyFromNull()
    {
        int[] none = null;
        Array.Copy(none, target, 1);
    }
    private static void CopyToNull()
    {
        int[] none = null;
        Array.Copy(numbers, none, 1);
    }
    private static void CopyOtherType() { Array.Copy(numbers, letters, 2); }

    private static void FormatValue() { Show(string.Format("{0}-{1}", "one", "two")); }
    private static void FormatNull()
    {
        string none = null;
        Show(string.Format(none, "one"));
    }
    private static void ParseValue() { Show(int.Parse(" 42 ").ToString()); }
    private static void ParseNull()
    {
        string none = null;
        Show(int.Parse(none).ToString());
    }

    private static Random random = new Random(7);
    private static void NextBelow() { Show((random.Next(10) < 10).ToString()); }
    private static void NextBelowZero() { Show(random.Next(0).ToString()); }
    private static void NextBelowNegative() { Show(random.Next(minusOne).ToString()); }
    private static void NextBetween() { Show(random.Next(5, 5).ToString()); }
    private static void NextBetweenReversed() { Show(random.Next(5, 4).ToString()); }

    public static void Main()
    {
        Run("Substring whole", SubstringWhole);
        Run("Substring at the end", SubstringEnd);
        Run("Substring middle", SubstringMiddle);
        Run("Substring start too large", SubstringStartTooLarge);
        Run("Substring too long", SubstringTooLong);
        Run("Substring negative start", SubstringNegativeStart);
        Run("Substring negative length", SubstringNegativeLength);

        Run("string from chars", StringFromChars);
        Run("string from no chars", StringFromCharsEmpty);
        Run("string from chars too long", StringFromCharsTooLong);
        Run("string from chars negative start", StringFromCharsNegative);
        Run("string from null", StringFromCharsNull);
        Run("string of a char", StringOfChar);
        Run("string of a char negative count", StringOfCharNegative);

        Run("Copy all", CopyAll);
        Run("Copy nothing", CopyNothing);
        Run("Copy too many", CopyTooMany);
        Run("Copy past the source", CopyPastSource);
        Run("Copy past the target", CopyPastTarget);
        Run("Copy negative index", CopyNegative);
        Run("Copy from null", CopyFromNull);
        Run("Copy to null", CopyToNull);
        Run("Copy to another element type", CopyOtherType);

        Run("Format", FormatValue);
        Run("Format null", FormatNull);
        Run("Parse", ParseValue);
        Run("Parse null", ParseNull);

        Run("Next below a maximum", NextBelow);
        Run("Next below zero", NextBelowZero);
        Run("Next below a negative maximum", NextBelowNegative);
        Run("Next in an empty range", NextBetween);
        Run("Next in a reversed range", NextBetweenReversed);

        // Nothing was written by the rejected copies.
        Console.WriteLine(target[0] + " " + target[1] + " " + target[2] + " " + target[3]);
    }
}

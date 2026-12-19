using System;
using System.Runtime.CompilerServices;
using System.Text;

// Members of the core library that every target has: Math.Clamp, Math.Round, MathF.Round,
// Array.Empty, Random.NextSingle, Encoding.ASCII and [MethodImpl], which asks something of the
// compiler and changes nothing a program computes.
public static class Program
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int Square(int value)
    {
        return value * value;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int Cube(int value)
    {
        return value * Square(value);
    }

    private static string Text(byte[] bytes)
    {
        string text = "";
        for (int i = 0; i < bytes.Length; i++)
        {
            if (i != 0) text += " ";
            text += bytes[i];
        }
        return text;
    }

    private static void Clamps()
    {
        Console.WriteLine("Clamp:");
        Console.WriteLine(Math.Clamp(5, 1, 10) + " " + Math.Clamp(-5, 1, 10) + " " + Math.Clamp(50, 1, 10) + " " + Math.Clamp(1, 1, 10) + " " + Math.Clamp(10, 1, 10) + " " + Math.Clamp(7, 7, 7));
        Console.WriteLine(Math.Clamp(int.MinValue, -1, 1) + " " + Math.Clamp(int.MaxValue, -1, 1) + " " + Math.Clamp(0, int.MinValue, int.MaxValue));
        Console.WriteLine(Math.Clamp(5u, 10u, 20u) + " " + Math.Clamp(4000000000u, 10u, 3000000000u) + " " + Math.Clamp(15u, 10u, 20u));
        Console.WriteLine(Math.Clamp(5L, -10000000000L, 10000000000L) + " " + Math.Clamp(-20000000000L, -10000000000L, 10000000000L) + " " + Math.Clamp(20000000000L, -10000000000L, 10000000000L));
        Console.WriteLine(Math.Clamp(5ul, 10ul, 20ul) + " " + Math.Clamp(50ul, 10ul, 20ul) + " " + Math.Clamp(12ul, 10ul, 20ul));
        Console.WriteLine(Math.Clamp(0.5f, 0.0f, 1.0f) + " " + Math.Clamp(-0.5f, 0.0f, 1.0f) + " " + Math.Clamp(1.5f, 0.0f, 1.0f) + " " + Math.Clamp(300.25f, 0, 255));
        Console.WriteLine(Math.Clamp(0.5, 0.0, 1.0) + " " + Math.Clamp(-0.5, 0.0, 1.0) + " " + Math.Clamp(1.5, 0.0, 1.0));

        byte small = 200;
        sbyte signed = -100;
        short medium = -30000;
        ushort wide = 60000;
        byte smallResult = Math.Clamp(small, (byte)10, (byte)100);
        sbyte signedResult = Math.Clamp(signed, (sbyte)-50, (sbyte)50);
        short mediumResult = Math.Clamp(medium, (short)-1000, (short)1000);
        ushort wideResult = Math.Clamp(wide, (ushort)10, (ushort)50000);
        Console.WriteLine(smallResult + " " + signedResult + " " + mediumResult + " " + wideResult);
    }

    private static void Rounds()
    {
        Console.WriteLine("Round:");
        double[] values = { 0.0, 0.4, 0.5, 0.6, 1.5, 2.5, 3.5, -0.4, -0.5, -0.6, -1.5, -2.5, -3.5, 2.4999, 2.5001, 1234567.5, 1e20, -7.0 };
        string line = "";
        for (int i = 0; i < values.Length; i++)
        {
            line += (i == 0 ? "" : " ") + Math.Round(values[i]);
        }
        Console.WriteLine(line);

        Console.WriteLine(Math.Round(3.14159, 2) + " " + Math.Round(2.5, 0) + " " + Math.Round(1.005, 2) + " " + Math.Round(123.456, 1) + " " + Math.Round(-123.456, 1) + " " + Math.Round(0.125, 2) + " " + Math.Round(0.375, 2));
        Console.WriteLine(Math.Round(1.23456789012345, 10) + " " + Math.Round(5e14, 3) + " " + Math.Round(42.0, 5) + " " + Math.Round(0.000123456, 6) + " " + Math.Round(99.995, 2));

        // What a timing is printed with: two digits after the point.
        Console.WriteLine(Math.Round(1.8649999, 2) + " " + Math.Round(12.345678, 2) + " " + Math.Round(0.004, 2));

        Console.WriteLine(MathF.Round(0.5f) + " " + MathF.Round(1.5f) + " " + MathF.Round(2.5f) + " " + MathF.Round(-1.5f) + " " + MathF.Round(-2.5f) + " " + MathF.Round(2.6f) + " " + MathF.Round(-2.6f) + " " + MathF.Round(1000000.0f));
        Console.WriteLine(MathF.Round(2.5f, 0) + " " + MathF.Round(0.125f, 2) + " " + MathF.Round(0.375f, 2) + " " + MathF.Round(7.75f, 1) + " " + MathF.Round(-7.25f, 1));
    }

    private static void Empties()
    {
        Console.WriteLine("Array.Empty:");
        byte[] bytes = Array.Empty<byte>();
        string[] words = Array.Empty<string>();
        int[] numbers = Array.Empty<int>();
        Console.WriteLine(bytes.Length + " " + words.Length + " " + numbers.Length);
        Console.WriteLine((bytes == Array.Empty<byte>()) + " " + (words == Array.Empty<string>()) + " " + (numbers == Array.Empty<int>()));
        int count = 0;
        foreach (string word in Array.Empty<string>()) count++;
        Console.WriteLine(count);
    }

    private static void Randoms()
    {
        Console.WriteLine("NextSingle:");
        // With a seed the numbers are those of .NET, here to three digits.
        var seeded = new Random(12345);
        string line = "";
        for (int i = 0; i < 8; i++) line += (i == 0 ? "" : " ") + (int)(seeded.NextSingle() * 1000.0f);
        Console.WriteLine(line);

        var random = new Random();
        bool inRange = true;
        bool differ = false;
        float sum = 0.0f;
        float first = random.NextSingle();
        for (int i = 0; i < 10000; i++)
        {
            float value = random.NextSingle();
            if (value < 0.0f || value >= 1.0f) inRange = false;
            if (value != first) differ = true;
            sum += value;
        }
        Console.WriteLine(inRange + " " + differ + " " + (sum > 4000.0f && sum < 6000.0f));
    }

    private static void Ascii()
    {
        Console.WriteLine("ASCII:");
        Encoding ascii = Encoding.ASCII;
        int width = 640;
        int height = 480;
        byte[] header = ascii.GetBytes("P6\n" + width + " " + height + "\n255\n");
        Console.WriteLine(header.Length + ": " + Text(header));
        Console.WriteLine(Text(ascii.GetBytes("A~ \u00e9\u4e2d")) + " | " + ascii.GetByteCount("caf\u00e9") + " " + ascii.GetBytes("").Length);

        var target = new byte[6];
        Console.WriteLine(ascii.GetBytes("abcdef", 2, 3, target, 1) + ": " + Text(target));

        byte[] back = { 72, 101, 108, 108, 111, 33, 200, 65 };
        Console.WriteLine(ascii.GetString(back) + " " + ascii.GetString(back, 1, 3) + " " + ascii.GetCharCount(back, 2, 5) + " " + ascii.GetString(back, 3, 0).Length);
        Console.WriteLine(ascii == Encoding.ASCII);
    }

    public static void Main()
    {
        Console.WriteLine("MethodImpl:");
        Console.WriteLine(Square(12) + " " + Cube(3));
        Clamps();
        Rounds();
        Empties();
        Randoms();
        Ascii();
    }
}

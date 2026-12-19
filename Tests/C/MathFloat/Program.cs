using System;

// System.MathF. The square root, the floor, the ceiling and the rounding of a float are one
// float whatever computes them, so they are printed as they are. The power, the sine and the
// cosine come from the C library, whose float functions need not agree with each other, or
// with the double functions a C89 build uses, in the last digit: those are printed with four
// digits after the point.
public static class Program
{
    private static float Four(float value)
    {
        return MathF.Round(value, 4);
    }

    public static void Main()
    {
        float[] values = { 0.0f, 1.0f, 2.0f, 2.25f, 0.5f, 1.5f, 2.5f, 3.5f, -0.5f, -1.5f, -2.5f, 7.75f, -7.75f, 1e10f, 16777216.0f, 0.1f, 123456.789f };

        Console.WriteLine("Sqrt, Floor, Ceiling, Round, Abs:");
        for (int i = 0; i < values.Length; i++)
        {
            float value = values[i];
            Console.WriteLine(value + ": " + MathF.Sqrt(MathF.Abs(value)) + " " + MathF.Floor(value) + " " + MathF.Ceiling(value) + " " + MathF.Round(value) + " " + MathF.Abs(value));
        }

        Console.WriteLine("Round to digits:");
        Console.WriteLine(MathF.Round(3.14159f, 2) + " " + MathF.Round(2.5f, 0) + " " + MathF.Round(-1.005f, 1) + " " + MathF.Round(123.456f, 1) + " " + MathF.Round(1e9f, 3) + " " + MathF.Round(0.125f, 2) + " " + MathF.Round(0.375f, 2));

        Console.WriteLine("Min, Max:");
        Console.WriteLine(MathF.Min(1.5f, -2.5f) + " " + MathF.Max(1.5f, -2.5f) + " " + MathF.Min(3.0f, 3.0f) + " " + MathF.Max(-0.25f, -0.5f));

        Console.WriteLine("Pow, Sin, Cos:");
        float[] angles = { 0.0f, 0.5f, 1.0f, 2.0f, 3.0f, -1.25f, 10.0f };
        for (int i = 0; i < angles.Length; i++)
        {
            float angle = angles[i];
            Console.WriteLine(angle + ": " + Four(MathF.Sin(angle)) + " " + Four(MathF.Cos(angle)) + " " + Four(MathF.Pow(1.5f, angle)) + " " + Four(MathF.Pow(MathF.Abs(angle), 0.5f)));
        }
        Console.WriteLine(MathF.Pow(2.0f, 10.0f) + " " + MathF.Pow(9.0f, 0.5f) + " " + MathF.Pow(5.0f, 0.0f) + " " + MathF.Sin(0.0f) + " " + MathF.Cos(0.0f));

        // What is computed stays a float: the sum of the squares is 1 to the digits of a float.
        float sine = MathF.Sin(0.75f);
        float cosine = MathF.Cos(0.75f);
        Console.WriteLine(MathF.Abs(sine * sine + cosine * cosine - 1.0f) < 1e-6f);
        Console.WriteLine(Four(MathF.PI) + " " + Four(MathF.E));
    }
}

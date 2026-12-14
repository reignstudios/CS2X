using System;

// Unwinding: exceptions caught in a function that also computes with floating point values kept
// alive across calls. A C compiler keeps such values in registers the function must save, and a
// longjmp that walks the stack through those saved registers can crash in some runs and not in
// others (it did with a C library CS2X no longer builds with). The tests run this program many times.

public static class Program
{
    private sealed class Sensor
    {
        private readonly double[] samples;

        public Sensor(int count)
        {
            samples = new double[count];
            for (int i = 0; i < count; i++) samples[i] = i * 1.25 + 0.5;
        }

        public double this[int index]
        {
            get { return samples[index]; }
            set { samples[index] = value; }
        }

        public double Average()
        {
            double sum = 0;
            foreach (double sample in samples) sum += sample;
            return sum / samples.Length;
        }
    }

    private static double Scale(double value, int steps)
    {
        double result = value;
        for (int i = 0; i < steps; i++) result = result * 1.5 - i;
        return result;
    }

    private static int Checked(int[] values, int index)
    {
        if (values == null) throw new ArgumentNullException("values");
        return values[index];
    }

    public static void Main()
    {
        var sensor = new Sensor(6);
        int[] counts = new int[] { 3, 1, 2 };
        string[] labels = new string[] { "low", "mid", "high" };
        long total = 0;
        int rounds = 0;

        // Floating point values that stay alive across calls, in a function with a try statement.
        double first = Scale(sensor[1], counts[0]) + Scale(sensor[2], counts[1]) * Scale(sensor[3], counts[2]);
        double second = Scale(first, 2) - sensor.Average() * Scale(sensor[5], 1);
        sensor[0] = first / 4 + second / 8;
        sensor[4] += Scale(sensor[0], 1) - Scale(sensor[1], 2);
        Console.WriteLine(first + " " + second + " " + sensor[0] + " " + sensor[4]);

        for (int round = 0; round < 3; round++)
        {
            try
            {
                total += Checked(round == 1 ? null : counts, round);
                double mixed = Scale(sensor[round], round) * Scale(sensor[round + 1], 1) + sensor.Average();
                Console.WriteLine(labels[round] + " " + mixed);
            }
            catch (ArgumentNullException)
            {
                rounds++;
                Console.WriteLine(labels[round] + " null " + (Scale(sensor[round], 1) + Scale(second, 1)));
            }
        }

        int[] missing = null;
        try
        {
            Console.WriteLine(missing[0] + Scale(first, 1) * Scale(second, 1));
        }
        catch (NullReferenceException)
        {
            Console.WriteLine("NullReference " + (Scale(first, 1) + Scale(second, 2) * sensor.Average()));
        }
        Console.WriteLine(total + " " + rounds + " " + first + " " + second);
    }
}

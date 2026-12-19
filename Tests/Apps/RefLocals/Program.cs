using System;

// Ref locals ("ref var p = ref items[i];") and ref readonly locals: another name for a variable,
// a field or an array element, bound once where they are declared. Reading one reads that
// storage and writing one writes there; nothing is copied. The C target keeps a pointer to the
// storage; a target without pointers finds the storage again at every use, with what it was
// found with held where it can change (IRRefLocal). Both must print the same.
public struct Material
{
    public int Color;
    public int Shine;
}

public struct Light
{
    public int X;
    public int Y;
    public int Power;
    public Material Mat;

    public Light(int x, int y, int power)
    {
        X = x;
        Y = y;
        Power = power;
        Mat = new Material();
    }

    public int Sum() => X + Y + Power;

    // A ref local to a field of the struct a method is called on.
    public void Grow()
    {
        ref int power = ref Power;
        power += 10;
        power++;
    }
}

public class Holder
{
    public int Count;
    public Light Lamp;
    public int[] Items = new int[] { 1, 2, 3 };

    public void Bump(int index)
    {
        ref int item = ref Items[index];
        item *= 10;
    }
}

public static class Program
{
    static int calls;
    static int total;
    static int[] numbers = new int[] { 10, 20, 30, 40 };

    static int NextIndex()
    {
        calls++;
        return calls;
    }

    static void Add(ref int value, int amount) => value += amount;

    static int Read(in Light light) => light.X * 100 + light.Y;

    static void Replace(ref Light light) => light = new Light(-1, -2, -3);

    static string Show(Light light) => light.X + " " + light.Y + " " + light.Power + " " + light.Mat.Color + " " + light.Mat.Shine;

    static void Main()
    {
        var lights = new Light[] { new Light(1, 2, 3), new Light(4, 5, 6), new Light(7, 8, 9) };

        // The fields of an element, written and read through the local.
        for (int l = 0; l != lights.Length; ++l)
        {
            ref var light = ref lights[l];
            light.X += l * 100;
            light.Y = light.X + light.Power;
            light.Power++;
        }
        Console.WriteLine("loop: " + Show(lights[0]) + " | " + Show(lights[1]) + " | " + Show(lights[2]));

        // Read only, as SimpleRayBench reads its lights.
        int sum = 0;
        for (int l = 0; l < lights.Length; ++l)
        {
            ref readonly var light = ref lights[l];
            sum += light.X * light.Power;
        }
        Console.WriteLine("readonly: " + sum);

        // A ref local to a field of what another ref local refers to.
        ref var first = ref lights[0];
        ref var material = ref first.Mat;
        material.Color = 77;
        material.Shine += 5;
        Console.WriteLine("nested: " + Show(lights[0]));

        // The whole struct, replaced through the local, and a copy of it that is a value of its own.
        ref var second = ref lights[1];
        second = new Light(40, 50, 60);
        Light copy = second;
        copy.X = 999;
        Console.WriteLine("whole: " + Show(lights[1]) + " copy " + copy.X);

        // Passed on by reference and to an "in" parameter, and a method called on it.
        Console.WriteLine("in: " + Read(in second));
        second.Grow();
        Console.WriteLine("method: " + lights[1].Power + " " + second.Sum());
        Replace(ref second);
        Console.WriteLine("replaced: " + Show(lights[1]));

        // An element of an array of numbers.
        var counts = new int[] { 5, 6, 7 };
        ref int count = ref counts[2];
        count++;
        count += 10;
        count = count * 2;
        Add(ref count, 1);
        Console.WriteLine("number: " + counts[2] + " " + count);

        // The storage is found once: what the index and the array were later does not move it.
        int i = 0;
        int[] array = counts;
        ref int bound = ref array[i];
        i = 2;
        array = new int[3];
        bound = 123;
        Console.WriteLine("bound once: " + counts[0] + " " + array[0] + " " + i);

        // The index is evaluated once, where the local is declared.
        ref int once = ref numbers[NextIndex()];
        once += 1;
        once += 1;
        Console.WriteLine("evaluated once: " + calls + " " + numbers[1] + " " + once);

        // A local variable, a static field, and a field of an object.
        int plain = 3;
        ref int alias = ref plain;
        alias = 8;
        plain++;
        Console.WriteLine("local: " + plain + " " + alias);

        ref int field = ref total;
        field = 50;
        total += 1;
        Console.WriteLine("static: " + total + " " + field);

        var holder = new Holder();
        ref int counter = ref holder.Count;
        counter += 4;
        ref var lamp = ref holder.Lamp;
        lamp.X = 12;
        lamp.Mat.Shine = 3;
        holder.Bump(1);
        Console.WriteLine("object: " + holder.Count + " " + Show(holder.Lamp) + " " + holder.Items[1]);

        // The object a field belongs to is the one there was at the declaration.
        Holder other = holder;
        ref int kept = ref other.Count;
        other = new Holder();
        kept = 40;
        Console.WriteLine("object once: " + holder.Count + " " + other.Count);

        // An element of an array of references, and of an array of long.
        var names = new string[] { "a", "b", "c" };
        ref string name = ref names[1];
        name = name + "!";
        Console.WriteLine("reference: " + names[0] + names[1] + names[2]);
        ref string missing = ref names[0];
        missing = null;
        int length = (name?.Length ?? -1) * 10 + (missing?.Length ?? -1);
        missing ??= "z";
        Console.WriteLine("null tests: " + length + " " + names[0]);

        var wide = new long[] { 1, 4294967296L, 3 };
        ref long big = ref wide[1];
        big += 4294967295L;
        big++;
        Console.WriteLine("long: " + wide[1]);

        // In a method with a try statement.
        Console.WriteLine("try: " + WithTry(lights));

        // Two ref locals for one variable, labels, switch sections and the rest (More.cs).
        More.Run();
    }

    static int WithTry(Light[] lights)
    {
        int result = 0;
        try
        {
            ref var light = ref lights[2];
            light.Power = 1000;
            result = light.Power + light.X;
        }
        finally
        {
            ref readonly var light = ref lights[2];
            result += light.Power;
        }
        return result;
    }
}

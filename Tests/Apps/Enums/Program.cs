using System;

// Enums: underlying types, explicit values, flags, conversions, comparison and use in fields and arrays.
public enum Day
{
    Monday,
    Tuesday,
    Wednesday,
    Thursday,
    Friday,
    Saturday,
    Sunday
}

[Flags]
public enum Access : byte
{
    None = 0,
    Read = 1,
    Write = 2,
    Execute = 4,
    All = Read | Write | Execute
}

public enum Big : long
{
    Small = 1,
    Huge = 0x100000000L
}

public enum Level : short
{
    Low = -1,
    Medium = 0,
    High = 1
}

public class Task
{
    public Day Due;
    public Access Rights { get; set; }
    public Level Priority = Level.High;
}

public static class Program
{
    private static bool IsWeekend(Day day)
    {
        return day == Day.Saturday || day == Day.Sunday;
    }

    private static Day Next(Day day)
    {
        return day == Day.Sunday ? Day.Monday : day + 1;
    }

    private static string Name(Access access)
    {
        string text = "";
        if ((access & Access.Read) != 0) text += "r";
        if ((access & Access.Write) != 0) text += "w";
        if ((access & Access.Execute) != Access.None) text += "x";
        return text.Length == 0 ? "-" : text;
    }

    public static void Main()
    {
        Day today = Day.Friday;
        Console.WriteLine((int)today);
        Console.WriteLine(IsWeekend(today));
        today = Next(today);
        Console.WriteLine(IsWeekend(today));
        Console.WriteLine((int)Next(Day.Sunday));
        Console.WriteLine(today > Day.Monday);
        Console.WriteLine(Day.Sunday - Day.Monday);
        today++;
        Console.WriteLine(today == Day.Sunday);
        Console.WriteLine((int)(Day)3);
        Day parsed = (Day)(1 + 1);
        Console.WriteLine(parsed == Day.Wednesday);
        Day unset = default(Day);
        Console.WriteLine(unset == Day.Monday);

        Access access = Access.Read | Access.Write;
        Console.WriteLine(Name(access));
        access |= Access.Execute;
        Console.WriteLine(access == Access.All);
        access &= ~Access.Write;
        Console.WriteLine(Name(access));
        access ^= Access.Read;
        Console.WriteLine(Name(access));
        Console.WriteLine((byte)access);
        Console.WriteLine(Name(Access.None));
        Console.WriteLine((int)Access.All);

        Console.WriteLine((long)Big.Huge);
        Console.WriteLine((long)Big.Huge + (long)Big.Small);
        Console.WriteLine(Big.Huge > Big.Small);
        Console.WriteLine((short)Level.Low);
        Console.WriteLine(Level.Low < Level.Medium);

        Task task = new Task();
        Console.WriteLine((int)task.Due);
        Console.WriteLine((int)task.Priority);
        task.Due = Day.Thursday;
        task.Rights = Access.Write;
        task.Rights |= Access.Read;
        Console.WriteLine(Name(task.Rights));
        Console.WriteLine(task.Due == Day.Thursday);

        Day[] week = new Day[7];
        for (int i = 0; i < week.Length; i++) week[i] = (Day)i;
        int weekend = 0;
        foreach (Day day in week)
        {
            if (IsWeekend(day)) weekend++;
        }
        Console.WriteLine(weekend);

        // An enum is its number: it converts to it and back, compares with ==, and has its hash code.
        Day second = Day.Tuesday;
        Console.WriteLine((Day)(int)second == Day.Tuesday);
        Console.WriteLine(second == Day.Tuesday);
        Console.WriteLine(second.GetHashCode() == ((int)second).GetHashCode());
    }
}

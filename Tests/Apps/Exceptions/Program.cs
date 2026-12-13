using System;

// Exceptions: throw, try/catch/finally, catch by type, rethrow, nesting, leaving a try block with
// return/break/continue, and the exceptions the runtime raises itself.
public class AppException : Exception
{
    public int Code { get; private set; }

    public AppException(string message, int code) : base(message)
    {
        Code = code;
    }
}

public class FatalException : AppException
{
    public FatalException(string message) : base(message, 99)
    {
    }
}

public class Resource
{
    public static string Log = "";
    private readonly string name;

    public Resource(string name)
    {
        this.name = name;
        Log += "+" + name;
    }

    public void Close()
    {
        Log += "-" + name;
    }
}

public sealed class WideCounter
{
    public long Total;
}

public static class Program
{
    private static int Divide(int left, int right)
    {
        return left / right;
    }

    private static void Fail(int code)
    {
        if (code == 0) return;
        if (code == 99) throw new FatalException("fatal");
        throw new AppException("failure " + code, code);
    }

    private static string Classify(int code)
    {
        try
        {
            Fail(code);
            return "ok";
        }
        catch (FatalException exception)
        {
            return "fatal:" + exception.Code;
        }
        catch (AppException exception)
        {
            return "app:" + exception.Message;
        }
    }

    private static int FinallyOrder(int mode)
    {
        int trace = 0;
        try
        {
            trace = trace * 10 + 1;
            try
            {
                trace = trace * 10 + 2;
                if (mode == 1) throw new InvalidOperationException("inner");
                if (mode == 2) return trace * 10 + 9;
                trace = trace * 10 + 3;
            }
            finally
            {
                trace = trace * 10 + 4;
                Resource.Log += "f" + mode;
            }
            trace = trace * 10 + 5;
        }
        catch (InvalidOperationException)
        {
            trace = trace * 10 + 6;
        }
        finally
        {
            trace = trace * 10 + 7;
        }
        return trace;
    }

    private static int LoopControl()
    {
        int sum = 0;
        for (int i = 0; i < 10; i++)
        {
            try
            {
                if (i == 2) continue;
                if (i == 6) break;
                sum += i;
            }
            finally
            {
                sum += 100;
            }
        }
        return sum;
    }

    private static string Rethrow()
    {
        string log = "";
        try
        {
            try
            {
                Fail(5);
            }
            catch (AppException exception)
            {
                log += "caught " + exception.Code + ";";
                throw;
            }
        }
        catch (Exception exception)
        {
            log += "again " + exception.Message;
        }
        return log;
    }

    private static string Wrap()
    {
        try
        {
            try
            {
                Fail(7);
            }
            catch (AppException exception)
            {
                throw new InvalidOperationException("wrapped", exception);
            }
        }
        catch (InvalidOperationException exception)
        {
            return exception.Message + " <- " + exception.InnerException.Message;
        }
        return "unreachable";
    }

    private static string UseResource(bool fail)
    {
        Resource resource = new Resource(fail ? "bad" : "good");
        try
        {
            if (fail) throw new AppException("resource failed", 3);
            return "used";
        }
        catch (AppException exception)
        {
            return exception.Message;
        }
        finally
        {
            resource.Close();
        }
    }

    private static int Depth(int levels)
    {
        if (levels == 0) throw new AppException("bottom", 1);
        try
        {
            return Depth(levels - 1);
        }
        finally
        {
            unwound++;
        }
    }

    private static int unwound;

    private static int ParseOrDefault(string text, int fallback)
    {
        try
        {
            return int.Parse(text);
        }
        catch (FormatException)
        {
            return fallback;
        }
    }

    private static long DivideWide(long left, long right)
    {
        return left / right;
    }

    private static string Runtime(int test)
    {
        int[] values = new int[3];
        string text = null;
        object boxed = "text";
        int zero = 0;
        long[] wides = new long[3];
        long wide = 0x100000000L;
        long wideZero = zero;
        ulong unsignedZero = 0;
        WideCounter counter = null;
        try
        {
            switch (test)
            {
                case 0: values[3] = 1; break;
                case 1: values[-1] = 1; break;
                case 2: return text.Length.ToString();
                case 3: return ((Resource)boxed).ToString();
                case 4: return Divide(10, zero).ToString();
                case 5: return (10 % zero).ToString();
                case 6: return ((Exception)boxed).ToString();
                case 7: values = null; return values[0].ToString();
                case 8: return Divide(int.MinValue, zero - 1).ToString();
                case 9: return text.ToUpper();
                case 10: throw null;

                // The same checks on 64-bit integers, which are two numbers each on the JavaScript target.
                case 11: return DivideWide(wide, wideZero).ToString();
                case 12: return (wide % wideZero).ToString();
                case 13: return ((ulong)wide / unsignedZero).ToString();
                case 14: return ((ulong)wide % unsignedZero).ToString();
                case 15: return DivideWide(long.MinValue, wideZero - 1).ToString();
                case 16: return (wide - wide + long.MinValue).ToString() + " % -1 = " + ((wide - wide + long.MinValue) % (wideZero - 1)).ToString();
                case 17: wides[3] = wide; break;
                case 18: wides[zero - 1]++; break;
                case 19: wides = null; return wides[0].ToString();
                case 20: counter.Total += wide; break;
                case 21: return ((WideCounter)boxed).Total.ToString();
                case 22: boxed = values; return ((string)boxed).Length.ToString();
                case 23: return DivideWide(long.MinValue + 1, wideZero - 1).ToString() + " " + (wide / 3).ToString() + " " + ((ulong)wide % 7).ToString();
                case 24: wides[2] = wide; wides[zero]--; return (wides[2] + wides[0]).ToString();
            }
            return "no exception";
        }
        catch (IndexOutOfRangeException)
        {
            return "IndexOutOfRange";
        }
        catch (NullReferenceException)
        {
            return "NullReference";
        }
        catch (InvalidCastException)
        {
            return "InvalidCast";
        }
        catch (DivideByZeroException)
        {
            return "DivideByZero";
        }
        catch (ArithmeticException exception)
        {
            return exception is OverflowException ? "Overflow" : "Arithmetic";
        }
    }

    public static void Main()
    {
        Console.WriteLine(Classify(0));
        Console.WriteLine(Classify(3));
        Console.WriteLine(Classify(99));

        Console.WriteLine(FinallyOrder(0));
        Console.WriteLine(FinallyOrder(1));
        Console.WriteLine(FinallyOrder(2));
        Console.WriteLine(Resource.Log);
        Console.WriteLine(LoopControl());
        Console.WriteLine(Rethrow());
        Console.WriteLine(Wrap());

        Resource.Log = "";
        Console.WriteLine(UseResource(false));
        Console.WriteLine(UseResource(true));
        Console.WriteLine(Resource.Log);

        try
        {
            Depth(50);
        }
        catch (AppException exception)
        {
            Console.WriteLine(exception.Message + " " + unwound);
        }

        Console.WriteLine(ParseOrDefault("123", -1));
        Console.WriteLine(ParseOrDefault("12x", -1));
        Console.WriteLine(ParseOrDefault("", -2));

        for (int test = 0; test <= 24; test++) Console.WriteLine(Runtime(test));

        try
        {
            throw new Exception("plain");
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception.Message);
            Console.WriteLine(exception is AppException);
            Console.WriteLine(exception.InnerException == null);
        }

        try
        {
            throw new ArgumentNullException("value");
        }
        catch (ArgumentException exception)
        {
            Console.WriteLine(exception.Message);
        }

        // A local changed inside the try block keeps its value in the handler and afterwards.
        int progress = 0;
        string state = "start";
        try
        {
            progress = 1;
            state = "working";
            Fail(4);
            progress = 2;
        }
        catch (AppException)
        {
            progress += 10;
            state += " failed";
        }
        Console.WriteLine(progress);
        Console.WriteLine(state);

        int attempts = 0;
        while (true)
        {
            try
            {
                attempts++;
                if (attempts < 3) throw new InvalidOperationException("retry");
                break;
            }
            catch (InvalidOperationException)
            {
            }
        }
        Console.WriteLine(attempts);

        Console.WriteLine("before unhandled");
        Fail(42);
        Console.WriteLine("not reached");
    }
}

using System;

// Where the Python target differs from .NET in floating-point arithmetic (SPEC.md, "Floating point (Python target)"):
// .NET gives infinity or NaN where Python raises an error of its own. The program does not
// test for it, because the test would cost time in every division. No catch of the program
// sees the error; the finally blocks run, and Python ends the program with exit code 1.
//
// The argument chooses the operation, so that each can be seen:
//   divide    1.0 / 0.0     .NET: infinity      Python: ZeroDivisionError
//   remainder 1.0 % 0.0     .NET: NaN           Python: ValueError
//   root      Math.Sqrt(-1) .NET: NaN           Python: ValueError
//   power     Math.Pow(10, 400)  .NET: infinity Python: OverflowError
//   single    1e30f * 1e30f * 1e30f  .NET: infinity  Python: 1e90, a float being a double inside (no error)
//   values    infinity and NaN themselves, made without such an operation: the same as in .NET
static class Program
{
    static double Zero(string[] args)
    {
        return args.Length > 5 ? 1.0 : 0.0;
    }

    static int Main(string[] args)
    {
        string what = args.Length > 0 ? args[0] : "divide";
        double zero = Zero(args);
        try
        {
            try
            {
                Console.WriteLine("before");
                double result = 0.0;
                if (what == "divide") result = 1.0 / zero;
                else if (what == "remainder") result = 1.0 % zero;
                else if (what == "root") result = Math.Sqrt(zero - 1.0);
                else if (what == "power") result = Math.Pow(10.0 + zero, 400.0);
                else if (what == "single")
                {
                    float large = 1e30f;
                    result = large * large * large > float.MaxValue ? 1.0 : 2.0;
                }
                else if (what == "values")
                {
                    double infinity = double.MaxValue * (2.0 + zero);
                    double nan = infinity - infinity;
                    Console.WriteLine(double.IsNaN(nan));
                    Console.WriteLine(nan == nan);
                    Console.WriteLine(infinity > double.MaxValue);
                    Console.WriteLine(-infinity < double.MinValue);
                    result = Math.Floor(infinity) == infinity && double.IsNaN(Math.Ceiling(nan)) ? 1.0 : 2.0;
                }
                Console.WriteLine(what + ": " + (result > 1e300 ? "infinity" : result != result ? "NaN" : result.ToString()));
            }
            finally
            {
                Console.WriteLine("finally");
            }
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("caught a DivideByZeroException");
            return 4;
        }
        catch (Exception)
        {
            Console.WriteLine("caught an Exception");
            return 5;
        }
        return 0;
    }
}

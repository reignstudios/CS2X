namespace CS2X.Emitter.Java;

// The run-time checks of the build options (--null-checks, --bounds-checks, --cast-checks,
// --arithmetic-checks).
//
// Java makes these checks itself, in every program and at no cost the emitter could remove:
// the use of a null reference, an index out of range, a cast the object does not satisfy and
// an integer division by zero are errors of Java (NullPointerException and the others). What
// an option adds is that the error becomes the exception of C#, which the program can catch:
//
//   * A try statement with catch clauses has a second one around its body, which catches the
//     errors of Java and throws what cs2x.runtime.Hooks.translate makes of them. The clauses
//     of the program then see NullReferenceException, IndexOutOfRangeException,
//     InvalidCastException, DivideByZeroException or OverflowException. "main" does the same,
//     so an error nothing catches is reported as the unhandled exception of C#.
//   * Nothing is tested where the error happens, so code outside a try statement is the code
//     of a default build.
//
// A default build has none of this. An error of Java then passes every catch clause of the
// program and ends it, with the report of the Java virtual machine.
//
// When a check fails is specified by C#. Java fails at the same moment in all but three
// places, and those are written differently in a build that has the option:
//
//   * A call of a method that is static in Java and takes its receiver as "$this" (a method
//     of string, of an array, of a delegate): the method tests the receiver when it is
//     entered, which is after the arguments, as a call of an instance method does.
//   * A store of a struct into a field of an object or into an array element writes into
//     the object the location has. Java would read that object, and fail, before the value
//     is evaluated; C# fails after it (Expressions: CheckedStructStore).
//   * The smallest int or long divided by -1 is no error of Java. It is tested
//     (cs2x.runtime.Checks.divide), and raises OverflowException.
public sealed partial class JavaEmitter
{
    /// <summary>True in a build with an option that makes an error of Java an exception of C#.</summary>
    private bool TranslatesErrors => _options.NullChecks || _options.BoundsChecks || _options.CastChecks || _options.ArithmeticChecks;

    /// <summary>
    /// cs2x.runtime.Hooks.translate: the exception of C# an error of Java stands for, in a
    /// build with the option of that error. Anything else is returned as it is.
    /// </summary>
    private void GenerateTranslate(JavaWriter w)
    {
        var cases = new List<(string Error, string Failure)>();
        if (_options.NullChecks && Hook("ThrowNullReference", 0) != null) cases.Add(("java.lang.NullPointerException", "nullReference"));
        if (_options.BoundsChecks && Hook("ThrowIndexOutOfRange", 0) != null) cases.Add(("java.lang.IndexOutOfBoundsException", "indexOutOfRange"));
        if (_options.BoundsChecks && Hook("ThrowOverflow", 0) != null) cases.Add(("java.lang.NegativeArraySizeException", "overflow"));
        if (_options.CastChecks && Hook("ThrowInvalidCast", 0) != null) cases.Add(("java.lang.ClassCastException", "invalidCast"));
        if (_options.ArithmeticChecks && Hook("ThrowDivideByZero", 0) != null) cases.Add(("java.lang.ArithmeticException", "divideByZero"));

        w.Line();
        w.Comment("The exception of C# that an error of Java stands for in this build. An exception of C#, and any other error, is returned as it is.");
        w.Open("public static java.lang.RuntimeException translate(java.lang.RuntimeException error)");
        w.Line("if (error instanceof Thrown) return error;");
        if (cases.Count > 0)
        {
            w.Open("try");
            foreach ((string error, string failure) in cases) w.Line($"if (error instanceof {error}) {failure}();");
            w.Reopen("catch (Thrown thrown)");
            w.Comment("A debug build shows where the error happened, not where it was turned into the exception.");
            w.Line("if (DEBUG) thrown.setStackTrace(error.getStackTrace());");
            w.Line("return thrown;");
            w.Close();
        }
        w.Line("return error;");
        w.Close();
    }
}

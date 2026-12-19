namespace System
{
    // Exceptions of the Micro runtime. An exception is an object like any other: whoever
    // catches it frees it (GC.Free), and one that nothing catches ends the program. It keeps the
    // message it is given ([CS2X.Keeps]): a message that was made for it ("new Exception(a + b)")
    // is freed by whoever frees the exception, with GC.Free(e.Message), which leaves a literal alone.
    // There is no inner exception and no message that is put together from parts.

    public class Exception
    {
        public string Message { get; private set; }

        public Exception()
        {
        }

        public Exception([CS2X.Keeps] string message)
        {
            Message = message;
        }

        // "Type: message", or the name of the type alone, in a new string.
        public override string ToString()
        {
            string type = base.ToString();
            if (Message == null) return type;
            string text = String.Concat(type, ": ", Message);
            GC.Free(type);
            return text;
        }
    }

    public class SystemException : Exception
    {
        public SystemException() { }
        public SystemException([CS2X.Keeps] string message) : base(message) { }
    }

    public class InvalidOperationException : SystemException
    {
        public InvalidOperationException() : base("Operation is not valid due to the current state of the object.") { }
        public InvalidOperationException([CS2X.Keeps] string message) : base(message) { }
    }

    public class NotSupportedException : SystemException
    {
        public NotSupportedException() : base("Specified method is not supported.") { }
        public NotSupportedException([CS2X.Keeps] string message) : base(message) { }
    }

    public class NotImplementedException : SystemException
    {
        public NotImplementedException() : base("The method or operation is not implemented.") { }
        public NotImplementedException([CS2X.Keeps] string message) : base(message) { }
    }

    public class ArgumentException : SystemException
    {
        public ArgumentException() : base("Value does not fall within the expected range.") { }
        public ArgumentException([CS2X.Keeps] string message) : base(message) { }
    }

    // The name of the parameter is not part of the message: that would be a string put together.
    public class ArgumentNullException : ArgumentException
    {
        public ArgumentNullException() : base("Value cannot be null.") { }
        public ArgumentNullException(string paramName) : base("Value cannot be null.") { }
    }

    public class ArgumentOutOfRangeException : ArgumentException
    {
        public ArgumentOutOfRangeException() : base("Specified argument was out of the range of valid values.") { }
        public ArgumentOutOfRangeException(string paramName) : base("Specified argument was out of the range of valid values.") { }
    }

    public class IndexOutOfRangeException : SystemException
    {
        public IndexOutOfRangeException() : base("Index was outside the bounds of the array.") { }
        public IndexOutOfRangeException([CS2X.Keeps] string message) : base(message) { }
    }

    public class NullReferenceException : SystemException
    {
        public NullReferenceException() : base("Object reference not set to an instance of an object.") { }
        public NullReferenceException([CS2X.Keeps] string message) : base(message) { }
    }

    public class InvalidCastException : SystemException
    {
        public InvalidCastException() : base("Specified cast is not valid.") { }
        public InvalidCastException([CS2X.Keeps] string message) : base(message) { }
    }

    public class FormatException : SystemException
    {
        public FormatException() : base("One of the identified items was in an invalid format.") { }
        public FormatException([CS2X.Keeps] string message) : base(message) { }
    }

    public class ArithmeticException : SystemException
    {
        public ArithmeticException() : base("Overflow or underflow in the arithmetic operation.") { }
        public ArithmeticException([CS2X.Keeps] string message) : base(message) { }
    }

    public class DivideByZeroException : ArithmeticException
    {
        public DivideByZeroException() : base("Attempted to divide by zero.") { }
        public DivideByZeroException([CS2X.Keeps] string message) : base(message) { }
    }

    public class OverflowException : ArithmeticException
    {
        public OverflowException() : base("Arithmetic operation resulted in an overflow.") { }
        public OverflowException([CS2X.Keeps] string message) : base(message) { }
    }
}

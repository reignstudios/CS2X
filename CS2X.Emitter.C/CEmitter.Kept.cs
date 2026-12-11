using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.C;

// -------------------------------------------------------------------------------------------------
// Locals of a function with a try statement
//
// C89 lowering: the jump of an exception (longjmp) returns into the function in the middle of it,
// and C promises the value of a local that was changed after setjmp only when the local is
// volatile. So the scalar locals of a function with a try statement are declared volatile:
// numbers, references, and the copy of a parameter the function assigns to.
//
// A struct local is not, and neither is any local whose address the function takes, because
// "volatile" does not reach where such a local is used:
//
//   - A method of the struct, and a "ref" or "out" parameter, take a plain pointer, and using a
//     volatile object through a pointer that is not volatile is undefined in C.
//   - What a compiler does with a volatile struct that is passed by value, or copied as a
//     whole, is its own matter: C says nothing about how many reads and writes that is.
//
//   Measured with Tests/Apps/TryStructs, which was written for this, when the struct locals
//   were volatile too (CS2X wrote the cast to the plain pointer then): the optimized build of
//   every compiler tried printed values from before the try statement for some of the structs
//   (GCC, Clang and MSVC on Windows, wasm-2.0, asmjs, nacl-37), and all of them but MSVC and
//   asmjs for an int, a long or a string that was passed as "ref" or "out"; every build without
//   optimization printed the right ones. pnacl-37 did not build at all: Portable Native Client
//   takes every volatile access as an atomic one that must be aligned to its size, and the
//   compiler makes one access of the copy of a struct of 2, 4 or 8 bytes, which is aligned to
//   less when its members are smaller ("LLVM ERROR: atomic load/store must be at least
//   naturally aligned"). Aligning such structs to their size was tried and is not enough: a
//   struct of an int and a byte still ends the build, of pnacl-37 and of asmjs, with "Can't
//   split volatile/atomic loads", and the structs that then build still print wrong values.
//
// Instead such locals are kept where the compiler cannot lose them: in memory that other
// functions can reach. A function with a try statement has one struct for that, "kept", and
// every try frame of the function holds its address (cs2x_try_frame.kept; the frame is on the
// chain cs2x_try_top, which is a global). A compiler then has to take every call as one that may
// read or change what is in "kept": the values are in memory before a call, which is where an
// exception comes from, and are read from memory after one, and setjmp, when it returns for the
// second time, is such a call. Nothing is volatile, so these locals are copied, passed and used
// through pointers like any other, and the compiler may keep them in registers between two
// calls.
//
// This rests on what a compiler must do for memory another function can reach, not on a
// sentence of the C standard, which promises the value of a local after the jump for volatile
// locals only. Tests/Apps/TryStructs is the test of it for every compiler and platform.
//
//   struct local                          a member of "kept":             kept.s
//   struct parameter the function changes its address is a member:        kept.s = &s;   (no copy)
//   scalar whose address is taken         not volatile, and its address is a member: kept.n = &n;
//
// With a shadow stack a local that holds references is a member of the frame of the function
// ("roots") instead, which is on a chain of its own in every function with a try statement, so
// the same holds for it there: a struct, and a reference whose address is taken, are members of
// it without volatile.
//
// Which scalars have their address taken is known when the body has been emitted (a "ref"
// argument, a box of the local, a compound assignment that must fix its target first), so the
// declarations, which are written after the body, decide between volatile and "kept" then. A
// function with a try statement and nothing to keep has no such struct.
//
// A temporary is neither volatile nor kept: it is written and read within one statement, so no
// value of it is used after a jump.
// -------------------------------------------------------------------------------------------------

public sealed partial class CEmitter
{
    /// <summary>The struct of a function with a try statement that holds what must survive the jump of an exception and is not volatile.</summary>
    private const string Kept = "kept";
    private const string KeptPrefix = Kept + ".";

    /// <summary>True when the local is a member of "kept": a struct local of a function with a try statement (with a shadow stack: one that is not in the frame).</summary>
    private bool IsKept(IRLocal local)
    {
        return _fn.IsVolatile && local.Type.Kind == IRTypeKind.Struct && !InFrame(local);
    }

    /// <summary>" volatile" for the declaration of a local, or of the copy of a parameter, that must be volatile, and nothing otherwise.</summary>
    private string Qualifier(IRType type, object variable)
    {
        return _fn.IsVolatile && type.Kind != IRTypeKind.Struct && !_fn.AddressTaken.Contains(variable) ? " volatile" : "";
    }

    /// <summary>True when "kept" holds the address of the local: its address is taken, and it is a member neither of "kept" nor of the frame.</summary>
    private bool KeptByAddress(IRLocal local)
    {
        return _fn.IsVolatile && _fn.AddressTaken.Contains(local) && !IsKept(local) && !InFrame(local);
    }

    /// <summary>
    /// True when "kept" holds the address of the parameter, or of the copy of it the function
    /// works with: its address is taken, or it is a struct the function changes.
    /// </summary>
    private bool KeptByAddress(IRParameter parameter)
    {
        if (!_fn.IsVolatile || parameter.IsByReference) return false;

        // With a shadow stack: a member of the frame, which is kept as a whole.
        if (_fn.Scope.Incoming.ContainsKey(parameter) && IsSlotType(parameter.Type)) return false;
        if (_fn.AddressTaken.Contains(parameter)) return true;
        return parameter.Type.Kind == IRTypeKind.Struct
            && IRWalk.TopLevelExpressions(_fn.Method.Body).Any(expression => IRWalk.Writes(expression, parameter));
    }
}

using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.Python;

// -------------------------------------------------------------------------------------------------
// Struct arguments that are not copied
//
// A struct value is an object, and an argument of a struct type is a copy of the caller's
// value, in an object that is the callee's for the call ("S_clone(value)"). Most functions
// that take a struct only read it (an operator, a length, a dot product), and for those the
// copy is work for nothing: making the object costs more than everything else such a function
// does. Such a parameter is "borrowed": the caller passes the object of its own variable,
// field or element, as C# passes an "in" argument.
//
// That is the same program only when nobody can tell the object from a copy of it:
//
//   1. The callee never changes the parameter: it does not assign it or a field of it.
//   2. Nothing changes the caller's value while the callee runs. The callee is "quiet": it
//      stores only into its own variables and, in a constructor, into the object it
//      constructs (always a new object here), and it calls only quiet functions. Calls
//      through a delegate or a virtual slot, a delegate that is made (the static constructor
//      of its method's type may run), static constructors that may run, and native functions
//      that take anything but numbers and strings are not quiet.
//   3. Nothing changes the caller's value between the argument and the call: the arguments
//      after a borrowed one have no assignment and call only quiet functions.
//   4. The object does not leave the callee. What is stored, boxed or bound to a delegate is
//      written into another object (Own), and a borrowed parameter that is returned is
//      returned as a new object (ReturnValue), where any other parameter passed by value
//      hands over the object it has.
//
// Only a call whose callee is known is looked at: a call through a virtual slot or a delegate
// passes a copy, whatever the method that runs does with it.
//
// Quiet is found for the whole program at once, starting from "every function is quiet" and
// taking functions out until nothing changes, so functions that call each other are handled.
//
// A failed check (--null-checks and the others) raises an exception. Nothing a program has is
// stored for it.
//
// Threads. Another thread can change the caller's value while the callee reads it only in a
// program that reads the value without the lock its writers take, and such a program can read
// a value that is half changed in .NET as well, where the copy is made field by field. What
// gives up a lock (Monitor.Wait, the events) is native code that takes an object: not quiet.
// -------------------------------------------------------------------------------------------------
public sealed partial class PythonEmitter
{
    /// <summary>The functions that store nothing but their own variables (see above).</summary>
    private readonly HashSet<IRMethod> _quiet = new();

    /// <summary>The struct parameters that take the caller's object instead of a copy of it.</summary>
    private readonly HashSet<IRParameter> _borrowed = new();

    private void FindBorrowedParameters()
    {
        var bodies = new Dictionary<IRMethod, List<IRExpression>>();
        foreach (IRMethod method in _program.AllMethods)
        {
            if (!HasBody(method) || method.Kind == IRMethodKind.StaticConstructor) continue;

            // An instance method of a value type can be the first code of the type that runs: it may run the static constructor.
            if (AsksOnEntry(method)) continue;

            bodies.Add(method, IRWalk.AllExpressions(method.Body).ToList());
            _quiet.Add(method);
        }

        for (bool changed = true; changed;)
        {
            changed = false;
            foreach ((IRMethod method, List<IRExpression> expressions) in bodies)
            {
                if (!_quiet.Contains(method)) continue;
                foreach (IRExpression expression in expressions)
                {
                    if (IsQuietNode(expression, method)) continue;
                    _quiet.Remove(method);
                    changed = true;
                    break;
                }
            }
        }

        foreach (IRMethod method in _quiet)
        {
            foreach (IRParameter parameter in method.Parameters)
            {
                if (parameter.IsByReference || parameter.Type.Kind != IRTypeKind.Struct) continue;
                if (!bodies[method].Any(expression => ChangesVariable(expression, parameter))) _borrowed.Add(parameter);
            }
        }
    }

    /// <summary>True when the expression itself, its operands aside, stores nothing but a variable of <paramref name="method"/> and runs nothing that is not quiet.</summary>
    private bool IsQuietNode(IRExpression expression, IRMethod method)
    {
        switch (expression)
        {
            case IRAssignment assignment:
                return IsOwnStorage(assignment.Target, method);
            case IRCompoundAssignment compound:
                return IsOwnStorage(compound.Target, method);
            case IRIncrement increment:
                return IsOwnStorage(increment.Target, method);

            case IRFieldAccess { Instance: null } access:
                // The static constructor of the type may run here.
                return !NeedsStaticConstructor(access.Field.DeclaringType, method);

            case IRDelegateCreation:
                return false;

            case IRCall call:
                {
                    if (call.Method.Kind == IRMethodKind.DelegateInvoke) return false;
                    bool hasReceiver = call.Instance != null && call.Method.HasThis;
                    IRMethod target = BindCall(call.Method, hasReceiver ? call.Instance!.Type : null, call.IsVirtual, out bool dispatch);
                    return !dispatch && IsQuietTarget(target, method);
                }

            case IRNewObject { Constructor: { } constructor }:
                return IsQuietTarget(constructor, method);

            default:
                return true;
        }
    }

    private bool IsQuietTarget(IRMethod target, IRMethod caller)
    {
        if (target.IsExtern)
        {
            // Native code that is given numbers and strings only cannot reach a value of the program.
            if (target.HasThis && !IsPlainValue(target.DeclaringType)) return false;
            return target.Parameters.All(parameter => !parameter.IsByReference && IsPlainValue(parameter.Type));
        }
        if ((target.IsStatic || target.Kind == IRMethodKind.Constructor) && NeedsStaticConstructor(target.DeclaringType, caller)) return false;
        return _quiet.Contains(target);
    }

    private bool IsPlainValue(IRType type) => type.IsScalar || IsString(type);

    /// <summary>
    /// True when a store to this location changes nothing but a variable of the method: a local
    /// or a parameter passed by value, a field of such a struct, or, in a constructor, the object
    /// that is being constructed.
    /// </summary>
    private static bool IsOwnStorage(IRExpression target, IRMethod method)
    {
        switch (target)
        {
            case IRLocalReference:
                return true;
            case IRParameterReference reference:
                return !reference.Parameter.IsByReference;
            case IRThis:
                return method.Kind == IRMethodKind.Constructor;
            case IRFieldAccess { Instance: { } instance }:
                // A field of a struct is part of the variable the struct is in; a field of an object is the object's.
                return instance is IRThis ? method.Kind == IRMethodKind.Constructor : instance.Type.Kind == IRTypeKind.Struct && IsOwnStorage(instance, method);
            case IRSequence sequence:
                return IsOwnStorage(sequence.Value, method);
            default:
                return false;
        }
    }

    /// <summary>True when the expression itself assigns the variable or a field of it.</summary>
    private static bool ChangesVariable(IRExpression expression, object variable)
    {
        IRExpression? target = expression switch
        {
            IRAssignment assignment => assignment.Target,
            IRCompoundAssignment compound => compound.Target,
            IRIncrement increment => increment.Target,
            _ => null
        };
        return target != null && ReferenceEquals(IRWalk.Root(target), variable);
    }

    /// <summary>
    /// True when the caller's object can be passed for this argument: the parameter is borrowed,
    /// and evaluating the arguments after it changes nothing.
    /// </summary>
    private bool CanBorrow(IRMethod target, IReadOnlyList<IRExpression> arguments, int index)
    {
        if (index >= target.Parameters.Count || !_borrowed.Contains(target.Parameters[index])) return false;
        for (int i = index + 1; i < arguments.Count; i++)
        {
            foreach (IRExpression expression in IRWalk.DescendantsAndSelf(arguments[i]))
            {
                if (expression is IRAssignment or IRCompoundAssignment or IRIncrement) return false;
                if (!IsQuietNode(expression, _fn.Method)) return false;
            }
        }
        return true;
    }
}

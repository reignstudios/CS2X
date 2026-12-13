namespace CS2X.IntermediateSyntax;

/// <summary>
/// The order in which a program runs its static constructors (<see cref="IRProgram.StaticConstructorOrder"/>).
///
/// A CS2X program runs every static constructor once when it starts, before <c>Main</c>, on every
/// target: nothing asks later whether one has run, so a static field is read and a static method
/// is called as it is written. The order is decided here, once, from the program alone, and every
/// emitter writes the calls in that order and decides nothing.
///
///   1. The types are taken as the program declares them: the core library first, then each
///      project after the projects it references, the files of a project by path, and the types
///      of a file from top to bottom. The types made from one generic type follow each other, by
///      name.
///   2. Before the static constructor of a type runs, those of the types it uses run, in the order
///      it first uses them. A type is used by a static constructor when the code it runs, itself
///      or through what it calls, reads or writes a static field of the type, calls a static
///      method or a constructor of it, or makes a delegate of one of its static methods. A
///      virtual call counts as a call of every method that can be reached through it.
///   3. Types that use each other in a circle cannot all come first. The one that is reached
///      first in rule 1 is the one whose static constructor runs last of the circle, and the
///      others see its static fields as they are before it ran: zero and null, or their constant.
///
/// So an initializer finds what it reads initialized, as on .NET, and a program can tell this
/// from .NET only by what a static constructor does besides setting statics of its type (what it
/// prints, what it reads that <c>Main</c> sets), or in a circle.
/// </summary>
public static class IRStartup
{
    /// <summary>True when the type has code to run at program start: a static constructor, or static field initializers that are not constants.</summary>
    public static bool HasStaticConstructor(IRType type) => type.StaticConstructor is { Body: not null };

    /// <summary>
    /// Orders the static constructors of the given types, which are in the order the program
    /// declares them (rule 1), by rules 2 and 3.
    /// </summary>
    public static List<IRType> Order(IReadOnlyList<IRType> declared, IEnumerable<IRMethod> allMethods)
    {
        var uses = new Uses(allMethods);
        var result = new List<IRType>();
        var state = new Dictionary<IRType, bool>(ReferenceEqualityComparer.Instance);

        void Visit(IRType type)
        {
            // A type that is reached again while its uses are looked into is part of a circle: it stays where it is (rule 3).
            if (!state.TryAdd(type, false)) return;
            foreach (IRType used in uses.Of(type.StaticConstructor!)) Visit(used);
            state[type] = true;
            result.Add(type);
        }

        foreach (IRType type in declared)
        {
            if (HasStaticConstructor(type)) Visit(type);
        }
        return result;
    }

    /// <summary>The types with a static constructor that the code of a method uses, the method's own type not counted, in the order of first use.</summary>
    private sealed class Uses
    {
        /// <summary>The methods a virtual call can reach, by the method that introduced the slot.</summary>
        private readonly Dictionary<IRMethod, List<IRMethod>> _implementations = new(ReferenceEqualityComparer.Instance);

        /// <summary>What a method does itself, in the order it is written: a type it uses, or a method it calls.</summary>
        private readonly Dictionary<IRMethod, List<object>> _steps = new(ReferenceEqualityComparer.Instance);

        public Uses(IEnumerable<IRMethod> allMethods)
        {
            foreach (IRMethod method in allMethods)
            {
                if (method.SlotMethod == null || method.Body == null) continue;
                if (!_implementations.TryGetValue(method.SlotMethod, out List<IRMethod>? list)) _implementations[method.SlotMethod] = list = new List<IRMethod>();
                list.Add(method);
            }
        }

        public List<IRType> Of(IRMethod staticConstructor)
        {
            var types = new List<IRType>();
            var seenTypes = new HashSet<IRType>(ReferenceEqualityComparer.Instance) { staticConstructor.DeclaringType };
            var seenMethods = new HashSet<IRMethod>(ReferenceEqualityComparer.Instance);

            void Walk(IRMethod method)
            {
                if (!seenMethods.Add(method)) return;
                foreach (object step in Steps(method))
                {
                    if (step is IRType type)
                    {
                        if (seenTypes.Add(type)) types.Add(type);
                    }
                    else
                    {
                        Walk((IRMethod)step);
                    }
                }
            }

            Walk(staticConstructor);
            return types;
        }

        private List<object> Steps(IRMethod method)
        {
            if (_steps.TryGetValue(method, out List<object>? steps)) return steps;
            _steps[method] = steps = new List<object>();
            if (method.Body == null) return steps;

            void Use(IRType type)
            {
                if (HasStaticConstructor(type)) steps.Add(type);
            }

            void Call(IRMethod target, bool isVirtual)
            {
                if (target.IsStatic || target.Kind == IRMethodKind.Constructor) Use(target.DeclaringType);
                if (isVirtual && _implementations.TryGetValue(target.SlotMethod ?? target, out List<IRMethod>? implementations))
                {
                    steps.AddRange(implementations);
                }
                else if (target.Body != null)
                {
                    steps.Add(target);
                }
            }

            foreach (IRExpression expression in IRWalk.AllExpressions(method.Body))
            {
                switch (expression)
                {
                    case IRFieldAccess { Instance: null } field:
                        Use(field.Field.DeclaringType);
                        break;
                    case IRCall call:
                        Call(call.Method, call.IsVirtual);
                        break;
                    case IRNewObject creation:
                        Use(creation.Type);
                        if (creation.Constructor != null) Call(creation.Constructor, false);
                        break;
                    case IRDelegateCreation creation:
                        Call(creation.Method, creation.IsVirtual);
                        break;
                }
            }
            return steps;
        }
    }
}

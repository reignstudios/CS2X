namespace CS2X.IntermediateSyntax;

/// <summary>
/// A ref local (<c>ref var p = ref items[i];</c>) or a ref readonly local
/// (<c>ref readonly var p = ref items[i];</c>), in two forms: a lowering helper
/// (<see cref="IRLowering"/>).
///
/// C# binds the local once, where it is declared: what the storage is found with (the array and
/// the index, the object whose field it is) is evaluated there, and from then on every use of the
/// local is that storage, read and written where it is, never a copy.
///
/// The direct form is the one in the method body: an <see cref="IRLocalDeclaration"/> of a local
/// that <see cref="IRLocal.IsByReference"/>, whose initializer is the storage itself (a variable,
/// a field or an array element), and <see cref="IRLocalReference"/> nodes for its uses, as a
/// by-reference parameter has <see cref="IRParameterReference"/> nodes. A target with pointers
/// writes the local as the address of the storage (C).
///
/// The lowered form has no ref local. What the storage is found with and that can change while
/// the local is in use is held in locals at the declaration, in the order C# evaluates it
/// (<see cref="Held"/>, <see cref="IRLowering.Locals"/>), and every use of the local is the
/// storage again, found with those (<see cref="Place"/>): <c>items[i].X</c> where the program
/// wrote <c>p.X</c>. A variable that nothing writes from the declaration to the end of its block
/// is used as it is, and a constant is. The local itself leaves <see cref="IRMethod.Locals"/>.
/// That is for a target without pointers (JavaScript, Java, Python, BrightScript, HLSL), and for
/// one that cannot keep a pointer where it needs it (C with a shadow stack, or in a function with
/// a try statement).
///
/// A target that takes the lowered form for every ref local takes it first, before it chooses for
/// the places that are expressions: what such a place needs depends on the storage (a variable,
/// or an element), and in the lowered form the storage is what is written.
/// </summary>
public sealed class IRRefLocal : IRLowering
{
    private readonly List<IRStatement> _list;
    private readonly List<IRStatement>? _labeledIn;
    private readonly IRExpression _place;
    private readonly List<IRStatement> _held;

    private IRRefLocal(IRMethod method, IRLocalDeclaration declaration, List<IRStatement> list, List<IRStatement>? labeledIn, IRExpression place, List<IRStatement> held, List<IRLocal> locals)
        : base(method, locals)
    {
        Declaration = declaration;
        _list = list;
        _labeledIn = labeledIn;
        _place = place;
        _held = held;
    }

    /// <summary>The declaration in the method body, the direct form. Its initializer is the storage the local is another name for.</summary>
    public IRLocalDeclaration Declaration { get; }

    /// <summary>The ref local.</summary>
    public IRLocal Local => Declaration.Local;

    /// <summary>True for a ref readonly local, which the program never writes through.</summary>
    public bool IsReadOnly => Local.RefKind == IRRefKind.In;

    /// <summary>
    /// The storage every use of the local is in the lowered form, found with the locals of
    /// <see cref="Held"/>. Each use has nodes of its own.
    /// </summary>
    public IRExpression Place => Clone(_place);

    /// <summary>The statements that stand where the declaration stood in the lowered form: one assignment for each local of <see cref="IRLowering.Locals"/>. Empty when nothing has to be held.</summary>
    public IReadOnlyList<IRStatement> Held => _held;

    /// <summary>True when the expression is storage a ref local can be another name for: a variable, a field or an array element.</summary>
    public static bool IsPlace(IRExpression expression)
    {
        switch (expression)
        {
            case IRLocalReference:
            case IRParameterReference:
            case IRArrayElement:
                return true;
            case IRThis:
                return expression.Type.Kind == IRTypeKind.Struct;
            case IRFieldAccess { Instance: null }:
                return true;
            case IRFieldAccess { Instance: { } instance }:
                return !instance.Type.IsValueType || IsPlace(instance);
            case IRSequence sequence:
                return IsPlace(sequence.Value);
            default:
                return false;
        }
    }

    /// <summary>
    /// Puts the lowered form in the place of the direct form for every ref local of the program
    /// that <paramref name="useLowered"/> names, and returns how many those were. An emitter calls
    /// it before it chooses for the jumps and the switches. The places that are expressions keep
    /// both their forms with the storage in them, whichever is chosen for them, before or after.
    /// </summary>
    public static int UseLowered(IRProgram program, Func<IRRefLocal, bool> useLowered)
    {
        int count = 0;
        foreach (IRMethod method in program.AllMethods) count += UseLowered(method, useLowered);
        return count;
    }

    /// <summary>The same for the ref locals of one method.</summary>
    public static int UseLowered(IRMethod method, Func<IRRefLocal, bool> useLowered)
    {
        if (!method.HasRefLocals || method.Body == null) return 0;

        var chosen = new Dictionary<IRLocal, IRRefLocal>();
        foreach (IRRefLocal refLocal in method.RefLocals)
        {
            if (refLocal.IsLowered || !useLowered(refLocal)) continue;
            chosen.Add(refLocal.Local, refLocal);
        }
        if (chosen.Count == 0) return 0;

        foreach (IRRefLocal refLocal in chosen.Values)
        {
            refLocal.Replace();
            method.Locals.Remove(refLocal.Local);
            method.Locals.AddRange(refLocal.Locals);
            refLocal.IsLowered = true;
        }

        var rewriter = new Rewriter(chosen);
        rewriter.Statement(method.Body);
        // The other places of the method keep both forms, and the one that is not in the body may
        // be taken later: the lowered form of "p++", say, which only another form of the storage
        // needs (a field of an object in Python) and which is chosen once the storage is known.
        foreach (IRExpressionLowering lowering in method.ExpressionLowerings)
        {
            if (!lowering.IsLowered) rewriter.Expression(lowering.Lowered);
        }
        return chosen.Count;
    }

    /// <summary>Puts the statements of <see cref="Held"/> where the declaration stands.</summary>
    private void Replace()
    {
        if (_labeledIn == null)
        {
            int index = _list.IndexOf(Declaration);
            _list.RemoveAt(index);
            _list.InsertRange(index, _held);
            return;
        }

        // A declaration with a label is a block of the label and the declaration, in the list the
        // label belongs to. That block stays a label and one statement, which is how the jumps
        // find the label (IRJumps): the first statement that is held takes the place of the
        // declaration, and the others follow the block.
        _labeledIn[1] = _held.Count > 0 ? _held[0] : new IREmptyStatement { Location = Declaration.Location };
        if (_held.Count > 1)
        {
            int index = _list.FindIndex(statement => statement is IRBlock block && ReferenceEquals(block.Statements, _labeledIn));
            _list.InsertRange(index + 1, _held.GetRange(1, _held.Count - 1));
        }
    }

    /// <summary>The ref locals of a method body, each with its lowered form, in the order they are declared.</summary>
    internal static IReadOnlyList<IRRefLocal> Find(IRMethod method)
    {
        var result = new List<IRRefLocal>();
        if (!method.HasRefLocals || method.Body == null) return result;
        foreach (IRStatement statement in IRWalk.StatementsAndSelf(method.Body))
        {
            switch (statement)
            {
                case IRBlock block:
                    Add(method, block.Statements, null, result);
                    break;
                case IRJumpBlock block:
                    Add(method, block.Statements, null, result);
                    break;
                case IRSwitch switchStatement:
                    foreach (IRSwitchSection section in switchStatement.Sections) Add(method, section.Body, null, result);
                    break;
                case IRFor loop:
                    // What follows a declaration of the header is the rest of the header and the loop.
                    Add(method, loop.Initializers, loop, result);
                    break;
            }
        }
        return result;
    }

    private static void Add(IRMethod method, List<IRStatement> list, IRStatement? loop, List<IRRefLocal> result)
    {
        // A declaration with a label is found in the list its label belongs to (below).
        if (IsLabeled(list)) return;

        for (int i = 0; i < list.Count; i++)
        {
            // The scope of a declaration with a label is the list the label stands in.
            List<IRStatement>? labeledIn = list[i] is IRBlock labeled && IsLabeled(labeled.Statements) ? labeled.Statements : null;
            IRStatement statement = labeledIn != null ? labeledIn[1] : list[i];
            if (statement is not IRLocalDeclaration { Local.IsByReference: true, Initializer: { } initializer } declaration) continue;

            var after = new List<IRStatement>(list.Count - i - 1 + 1);
            for (int j = i + 1; j < list.Count; j++) after.Add(list[j]);
            if (loop != null) after.Add(loop);

            var builder = new Builder(declaration.Local, after);
            IRExpression place = builder.Storage(initializer);
            result.Add(new IRRefLocal(method, declaration, list, labeledIn, place, builder.Held, builder.Locals));
        }
    }

    /// <summary>True for the statements of a labeled statement: a label and the statement it names.</summary>
    private static bool IsLabeled(List<IRStatement> statements) => statements.Count == 2 && statements[0] is IRLabel;

    /// <summary>Takes the storage of a declaration apart: what can change while the local is in use is held in a local.</summary>
    private sealed class Builder
    {
        private readonly IRLocal _local;
        private readonly List<IRStatement> _after;

        public Builder(IRLocal local, List<IRStatement> after)
        {
            _local = local;
            _after = after;
        }

        public List<IRStatement> Held { get; } = new();
        public List<IRLocal> Locals { get; } = new();

        /// <summary>The same storage, found with what is evaluated at the declaration.</summary>
        public IRExpression Storage(IRExpression storage)
        {
            switch (storage)
            {
                case IRSequence sequence:
                    foreach (IRExpression effect in sequence.Effects) Held.Add(new IRExpressionStatement(effect));
                    return Storage(sequence.Value);
                case IRFieldAccess { Instance: { } instance } field:
                    // A field of a struct is where the struct is; a field of an object is where the object is.
                    return new IRFieldAccess(instance.Type.IsValueType ? Storage(instance) : Value(instance, "Object"), field.Field);
                case IRArrayElement element:
                    {
                        IRExpression array = Value(element.Array, "Array");
                        IRExpression index = Value(element.Index, "Index");
                        return new IRArrayElement(array, index);
                    }
                default:
                    // A variable, "this" of a struct, a static field: found with nothing.
                    return Clone(storage);
            }
        }

        /// <summary>A value as it is at the declaration: itself when nothing changes it while the local is in use, a local that is given it otherwise.</summary>
        private IRExpression Value(IRExpression value, string what)
        {
            switch (value)
            {
                case IRLiteral:
                case IRDefault:
                    return Clone(value);
                case IRThis when value.Type.IsReferenceType:
                    return Clone(value);
                case IRLocalReference { Local: { IsByReference: false, IsAliased: false } } local when !IsWritten(local.Local):
                    return Clone(value);
                case IRParameterReference { Parameter: { IsByReference: false, IsAliased: false } } parameter when !IsWritten(parameter.Parameter):
                    return Clone(value);
            }

            var held = new IRLocal(_local.Name + what, value.Type, isTemporary: true);
            Locals.Add(held);
            Held.Add(new IRExpressionStatement(new IRAssignment(new IRLocalReference(held), value)));
            return new IRLocalReference(held);
        }

        private bool IsWritten(object variable)
        {
            foreach (IRStatement statement in _after)
            {
                foreach (IRExpression expression in IRWalk.TopLevelExpressions(statement))
                {
                    if (IRWalk.Writes(expression, variable)) return true;
                }
            }
            return false;
        }
    }

    /// <summary>The same storage in nodes of its own. Storage is made of variables, constants, fields and array elements (<see cref="Builder"/>).</summary>
    private static IRExpression Clone(IRExpression expression)
    {
        switch (expression)
        {
            case IRLocalReference local:
                return new IRLocalReference(local.Local);
            case IRParameterReference parameter:
                return new IRParameterReference(parameter.Parameter);
            case IRThis:
                return new IRThis(expression.Type);
            case IRLiteral literal:
                return new IRLiteral(literal.Type, literal.Value) { WrittenType = literal.WrittenType };
            case IRDefault:
                return new IRDefault(expression.Type);
            case IRFieldAccess field:
                return new IRFieldAccess(field.Instance != null ? Clone(field.Instance) : null, field.Field);
            case IRArrayElement element:
                return new IRArrayElement(Clone(element.Array), Clone(element.Index));
            default:
                throw new InvalidOperationException($"Internal error: {expression.GetType().Name} is not part of the storage of a ref local.");
        }
    }

    /// <summary>Puts the storage where a lowered ref local is used.</summary>
    private sealed class Rewriter
    {
        private readonly Dictionary<IRLocal, IRRefLocal> _lowered;

        public Rewriter(Dictionary<IRLocal, IRRefLocal> lowered) => _lowered = lowered;

        public IRExpression Expression(IRExpression expression)
        {
            switch (expression)
            {
                case IRLocalReference local when _lowered.TryGetValue(local.Local, out IRRefLocal? refLocal):
                    {
                        // The storage can be found with another ref local that is lowered as well.
                        IRExpression place = Expression(refLocal.Place);
                        place.Lowering ??= local.Lowering;
                        return place;
                    }
                case IRFieldAccess field:
                    if (field.Instance != null) field.Instance = Expression(field.Instance);
                    break;
                case IRArrayElement element:
                    element.Array = Expression(element.Array);
                    element.Index = Expression(element.Index);
                    break;
                case IRCall call:
                    if (call.Instance != null) call.Instance = Expression(call.Instance);
                    call.Arguments = List(call.Arguments);
                    break;
                case IRNewObject creation:
                    creation.Arguments = List(creation.Arguments);
                    break;
                case IRNewArray array:
                    array.Length = Expression(array.Length);
                    if (array.Elements != null) array.Elements = List(array.Elements);
                    break;
                case IRUnary unary:
                    unary.Operand = Expression(unary.Operand);
                    break;
                case IRBinary binary:
                    binary.Left = Expression(binary.Left);
                    binary.Right = Expression(binary.Right);
                    break;
                case IRAssignment assignment:
                    assignment.Target = Expression(assignment.Target);
                    assignment.Value = Expression(assignment.Value);
                    break;
                case IRCompoundAssignment compound:
                    compound.Target = Expression(compound.Target);
                    compound.Value = Expression(compound.Value);
                    break;
                case IRIncrement increment:
                    increment.Target = Expression(increment.Target);
                    break;
                case IRConditional conditional:
                    conditional.Condition = Expression(conditional.Condition);
                    conditional.WhenTrue = Expression(conditional.WhenTrue);
                    conditional.WhenFalse = Expression(conditional.WhenFalse);
                    break;
                case IRCast cast:
                    cast.Operand = Expression(cast.Operand);
                    break;
                case IRIsInstance isInstance:
                    isInstance.Operand = Expression(isInstance.Operand);
                    break;
                case IRAsInstance asInstance:
                    asInstance.Operand = Expression(asInstance.Operand);
                    break;
                case IRDelegateCreation creation:
                    if (creation.Target != null) creation.Target = Expression(creation.Target);
                    break;
                case IRSequence sequence:
                    sequence.Effects = List(sequence.Effects);
                    sequence.Value = Expression(sequence.Value);
                    break;
            }
            return expression;
        }

        private IReadOnlyList<IRExpression> List(IReadOnlyList<IRExpression> expressions)
        {
            IRExpression[]? changed = null;
            for (int i = 0; i < expressions.Count; i++)
            {
                IRExpression replaced = Expression(expressions[i]);
                if (ReferenceEquals(replaced, expressions[i])) continue;
                changed ??= expressions.ToArray();
                changed[i] = replaced;
            }
            return changed ?? expressions;
        }

        public void Statement(IRStatement body)
        {
            foreach (IRStatement statement in IRWalk.StatementsAndSelf(body))
            {
                switch (statement)
                {
                    case IRExpressionStatement expressionStatement:
                        expressionStatement.Expression = Expression(expressionStatement.Expression);
                        break;
                    case IRLocalDeclaration declaration:
                        if (declaration.Initializer != null) declaration.Initializer = Expression(declaration.Initializer);
                        break;
                    case IRIf conditional:
                        conditional.Condition = Expression(conditional.Condition);
                        break;
                    case IRWhile loop:
                        loop.Condition = Expression(loop.Condition);
                        break;
                    case IRDoWhile loop:
                        loop.Condition = Expression(loop.Condition);
                        break;
                    case IRFor loop:
                        if (loop.Condition != null) loop.Condition = Expression(loop.Condition);
                        for (int i = 0; i < loop.Increments.Count; i++) loop.Increments[i] = Expression(loop.Increments[i]);
                        break;
                    case IRSwitch switchStatement:
                        switchStatement.Value = Expression(switchStatement.Value);
                        break;
                    case IRReturn returned:
                        if (returned.Value != null) returned.Value = Expression(returned.Value);
                        break;
                    case IRThrow thrown:
                        if (thrown.Value != null) thrown.Value = Expression(thrown.Value);
                        break;
                    case IRUsing usingStatement:
                        usingStatement.Resource = Expression(usingStatement.Resource);
                        break;
                    case IRLock lockStatement:
                        lockStatement.Resource = Expression(lockStatement.Resource);
                        break;
                }
            }
        }
    }
}

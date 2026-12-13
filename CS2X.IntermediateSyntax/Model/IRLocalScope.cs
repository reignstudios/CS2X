namespace CS2X.IntermediateSyntax;

/// <summary>
/// Where the program declared a local, for a target that can declare a variable in a block.
///
/// A local of C# belongs to the block it is declared in. The IR keeps every local in
/// <see cref="IRMethod.Locals"/>, so that a target whose variables belong to the whole function
/// (C89 at the top of a function, "var" of JavaScript, Python) needs to know nothing more, and
/// marks the place of the declaration with an <see cref="IRLocalDeclaration"/>. This query says
/// for which locals that place is enough: the local is named nowhere but in the statements that
/// follow its declaration in the same list of statements (or, for one declared in the header of
/// a "for", nowhere but in that loop). Such a local can be declared where its declaration
/// stands, in the form the target has for it, and is then in scope wherever it is used.
///
/// A local the query does not return is declared for the whole function, as before: one without
/// a declaration statement (a temporary, the variable of a catch clause, "out var x", the
/// variables of a deconstruction), and one that is named outside its list. The latter happens
/// only in a body whose jumps were lowered (<see cref="IRJumps"/>): a label that follows the
/// declaration becomes the end of a block, and what follows the label is then outside it.
///
/// The query reads the body as it is when it is called, so an emitter that takes the lowered
/// form of the jumps asks after it has done so. The loader decides nothing here: whether a
/// target declares a local in its block, at the top of the block, or at the top of the function
/// is the emitter's own choice, local by local.
/// </summary>
public sealed class IRLocalScope
{
    private IRLocalScope(IRLocalDeclaration declaration, IRFor? loop, bool isUsed)
    {
        Declaration = declaration;
        For = loop;
        IsUsed = isUsed;
    }

    /// <summary>The statement that declares the local.</summary>
    public IRLocalDeclaration Declaration { get; }

    /// <summary>The "for" whose header declares the local, or null for a declaration in a list of statements.</summary>
    public IRFor? For { get; }

    /// <summary>False when nothing but the declaration names the local.</summary>
    public bool IsUsed { get; }

    /// <summary>The locals of a method that are named only from their declaration on, each with its declaration.</summary>
    public static Dictionary<IRLocal, IRLocalScope> Of(IRMethod method)
    {
        var result = new Dictionary<IRLocal, IRLocalScope>();
        if (method.Body == null) return result;

        var declared = new Dictionary<IRLocal, int>();
        foreach (IRStatement statement in IRWalk.StatementsAndSelf(method.Body))
        {
            if (statement is IRLocalDeclaration declaration) declared[declaration.Local] = declared.GetValueOrDefault(declaration.Local) + 1;
        }
        if (declared.Count == 0) return result;

        var total = new Dictionary<IRLocal, int>();
        Count(method.Body, total);
        Visit(method.Body.Statements, declared, total, result);
        return result;
    }

    /// <summary>Adds how often a statement, with everything in it, names each local.</summary>
    private static void Count(IRStatement statement, Dictionary<IRLocal, int> counts)
    {
        foreach (IRStatement nested in IRWalk.StatementsAndSelf(statement))
        {
            switch (nested)
            {
                case IRLocalDeclaration declaration:
                    counts[declaration.Local] = counts.GetValueOrDefault(declaration.Local) + 1;
                    break;
                case IRTry tryStatement:
                    foreach (IRCatch handler in tryStatement.Catches)
                    {
                        if (handler.Local != null) counts[handler.Local] = counts.GetValueOrDefault(handler.Local) + 1;
                    }
                    break;
            }
        }
        foreach (IRExpression expression in IRWalk.AllExpressions(statement))
        {
            if (expression is IRLocalReference reference) counts[reference.Local] = counts.GetValueOrDefault(reference.Local) + 1;
        }
    }

    private static void Visit(IReadOnlyList<IRStatement> statements, Dictionary<IRLocal, int> declared, Dictionary<IRLocal, int> total, Dictionary<IRLocal, IRLocalScope> result)
    {
        bool declares = false;
        foreach (IRStatement statement in statements) declares |= statement is IRLocalDeclaration;
        if (declares)
        {
            // From the last statement back: what the statements from a declaration on name.
            var counts = new Dictionary<IRLocal, int>();
            for (int i = statements.Count - 1; i >= 0; i--)
            {
                Count(statements[i], counts);
                if (statements[i] is not IRLocalDeclaration declaration) continue;
                IRLocal local = declaration.Local;
                if (declared[local] == 1 && counts[local] == total[local]) result[local] = new IRLocalScope(declaration, null, total[local] > 1);
            }
        }
        foreach (IRStatement statement in statements) VisitNested(statement, declared, total, result);
    }

    private static void VisitBody(IRStatement? statement, Dictionary<IRLocal, int> declared, Dictionary<IRLocal, int> total, Dictionary<IRLocal, IRLocalScope> result)
    {
        if (statement is IRBlock block) Visit(block.Statements, declared, total, result);
        else if (statement != null) Visit(new[] { statement }, declared, total, result);
    }

    private static void VisitNested(IRStatement statement, Dictionary<IRLocal, int> declared, Dictionary<IRLocal, int> total, Dictionary<IRLocal, IRLocalScope> result)
    {
        switch (statement)
        {
            case IRBlock block:
                Visit(block.Statements, declared, total, result);
                break;
            case IRJumpBlock block:
                Visit(block.Statements, declared, total, result);
                break;
            case IRJumpStates states:
                foreach (IRBlock part in states.Parts) Visit(part.Statements, declared, total, result);
                break;
            case IRIf conditional:
                VisitBody(conditional.WhenTrue, declared, total, result);
                VisitBody(conditional.WhenFalse, declared, total, result);
                break;
            case IRWhile loop:
                VisitBody(loop.Body, declared, total, result);
                break;
            case IRDoWhile loop:
                VisitBody(loop.Body, declared, total, result);
                break;
            case IRFor loop:
                {
                    Dictionary<IRLocal, int>? counts = null;
                    foreach (IRStatement initializer in loop.Initializers)
                    {
                        if (initializer is not IRLocalDeclaration declaration) continue;
                        if (counts == null)
                        {
                            counts = new Dictionary<IRLocal, int>();
                            Count(loop, counts);
                        }
                        IRLocal local = declaration.Local;
                        if (declared[local] == 1 && counts[local] == total[local]) result[local] = new IRLocalScope(declaration, loop, total[local] > 1);
                    }
                    VisitBody(loop.Body, declared, total, result);
                    break;
                }
            case IRSwitch switchStatement:
                foreach (IRSwitchSection section in switchStatement.Sections) Visit(section.Body, declared, total, result);
                break;
            case IRTry tryStatement:
                Visit(tryStatement.Body.Statements, declared, total, result);
                foreach (IRCatch handler in tryStatement.Catches) Visit(handler.Body.Statements, declared, total, result);
                if (tryStatement.Finally != null) Visit(tryStatement.Finally.Statements, declared, total, result);
                break;
            case IRUsing usingStatement:
                Visit(usingStatement.Body.Statements, declared, total, result);
                VisitBody(usingStatement.Dispose, declared, total, result);
                break;
            case IRLock lockStatement:
                Visit(lockStatement.Body.Statements, declared, total, result);
                break;
        }
    }
}

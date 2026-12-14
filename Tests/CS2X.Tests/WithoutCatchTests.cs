using System.Globalization;
using CS2X.Core;
using CS2X.Core.Projects;
using CS2X.Emitter.C;
using CS2X.IntermediateSyntax;
using Xunit;

namespace CS2X.Tests;

/// <summary>
/// Tests of <see cref="IRWithoutCatch"/>: a try statement, a using statement and a lock
/// statement as the program has them, and as a program has them that is built without try and
/// catch (AGENTS.md, "Lowering helpers"). In that build nothing that is thrown is caught: a
/// catch clause is not in the form, and what runs when the body is left (the finally block,
/// the Dispose of a using statement, the exit of a lock) runs on every way out of the body
/// that is no error.
///
/// These tests read both forms from Tests/Lowering/WithoutCatch.cs and run nothing. The
/// BrightScript emitter is the one that takes the form, for a Roku OS without try and catch
/// and with --no-try-catch: BrightScriptNoTryCatchTests runs what it writes.
/// </summary>
public sealed class WithoutCatchTests
{
    private static readonly string Source = Path.Combine(TestEnvironment.RepositoryRoot, "Tests", "Lowering", "WithoutCatch.cs");

    /// <summary>A program of its own for each test: taking the other form changes the method bodies.</summary>
    private static IRProgram Load()
    {
        ProjectInfo coreLib = ProjectLoader.Load(TestEnvironment.CoreLibProject);
        ProjectInfo project = ProjectLoader.FromSources("WithoutCatch", Path.GetDirectoryName(Source)!, new[] { Source }, new[] { coreLib });
        FrontEndResult result = FrontEnd.Load(project, CCompiler.Analyzers?.Invoke());
        Assert.True(result.Success, "Loading failed:\n" + string.Join("\n", result.Diagnostics));
        Assert.Empty(result.Errors);
        return result.Program!;
    }

    private static IRMethod Method(IRProgram program, string name)
    {
        return Assert.Single(program.AllMethods, method => method.Name == name && method.DeclaringType.Name == "Program");
    }

    private static List<T> All<T>(IRMethod method) where T : IRStatement => IRWalk.StatementsAndSelf(method.Body).OfType<T>().ToList();

    private static string[] Names(IEnumerable<IRLocal> locals) => locals.Select(local => local.Name).ToArray();

    // ---- A statement as text ------------------------------------------------------------------------
    //
    // One line for each statement, and the statements of a block one step further in. A block
    // of the program is "{", so the text shows where the form put a body as it stood. Of an
    // expression only what these tests are about is written out: locals, parameters, constants,
    // "=" and "=="; anything else is the name of its kind ("Call", "CompoundAssignment").

    private static string Text(IRExpression? expression)
    {
        return expression switch
        {
            null => "",
            IRLiteral literal => Convert.ToString(literal.Value, CultureInfo.InvariantCulture) ?? "null",
            IRLocalReference local => local.Local.Name,
            IRParameterReference parameter => parameter.Parameter.Name,
            IRAssignment assignment => Text(assignment.Target) + " = " + Text(assignment.Value),
            IRBinary { Operator: IRBinaryOperator.Equal } test => Text(test.Left) + " == " + Text(test.Right),
            _ => expression.GetType().Name.Substring(2)
        };
    }

    private static void Write(IRStatement? statement, string indent, List<string> lines)
    {
        void Block(string head, IEnumerable<IRStatement> statements)
        {
            lines.Add(indent + head);
            foreach (IRStatement child in statements) Write(child, indent + "  ", lines);
        }

        switch (statement)
        {
            case null:
                break;
            case IRBlock block:
                Block("{", block.Statements);
                break;
            case IRJumpBlock block:
                Assert.False(block.IsLoop);
                Block("block", block.Statements);
                break;
            case IRExpressionStatement expression:
                lines.Add(indent + Text(expression.Expression));
                break;
            case IRLocalDeclaration declaration:
                lines.Add(indent + "var " + declaration.Local.Name);
                break;
            case IRReturn result:
                lines.Add(indent + ("return " + Text(result.Value)).TrimEnd());
                break;
            case IRBreak leave:
                lines.Add(indent + (leave.Target is IRJumpBlock ? "break block" : "break"));
                break;
            case IRContinue:
                lines.Add(indent + "continue");
                break;
            case IRGoto jump:
                lines.Add(indent + "goto " + jump.Label);
                break;
            case IRLabel label:
                lines.Add(indent + label.Name + ":");
                break;
            case IRThrow:
                lines.Add(indent + "throw");
                break;
            case IRIf conditional:
                lines.Add(indent + "if " + Text(conditional.Condition));
                Write(conditional.WhenTrue, indent + "  ", lines);
                if (conditional.WhenFalse != null)
                {
                    lines.Add(indent + "else");
                    Write(conditional.WhenFalse, indent + "  ", lines);
                }
                break;
            case IRFor loop:
                lines.Add(indent + "for");
                Write(loop.Body, indent + "  ", lines);
                break;
            case IRSwitch switchStatement:
                Block("switch", switchStatement.Sections.SelectMany(section => section.Body));
                break;
            case IRTry tryStatement:
                lines.Add(indent + "try");
                Write(tryStatement.Body, indent + "  ", lines);
                foreach (IRCatch handler in tryStatement.Catches)
                {
                    lines.Add(indent + "catch");
                    Write(handler.Body, indent + "  ", lines);
                }
                if (tryStatement.Finally != null)
                {
                    lines.Add(indent + "finally");
                    Write(tryStatement.Finally, indent + "  ", lines);
                }
                break;
            case IRUsing usingStatement:
                lines.Add(indent + "using " + Text(usingStatement.Resource));
                Write(usingStatement.Body, indent + "  ", lines);
                break;
            case IRLock lockStatement:
                lines.Add(indent + "lock " + Text(lockStatement.Resource));
                Write(lockStatement.Body, indent + "  ", lines);
                break;
            default:
                lines.Add(indent + statement.GetType().Name.Substring(2));
                break;
        }
    }

    private static string[] Text(IRStatement statement)
    {
        var lines = new List<string>();
        Write(statement, "", lines);
        return lines.ToArray();
    }

    /// <summary>The one such statement of a method, with its place.</summary>
    private static (IRWithoutCatch Place, T Statement) Only<T>(IRMethod method) where T : IRStatement
    {
        T statement = Assert.Single(All<T>(method));
        IRWithoutCatch place = Assert.Single(method.WithoutCatch);
        Assert.Same(statement, place.Statement);
        return (place, statement);
    }

    // ---- The two forms ------------------------------------------------------------------------------

    [Fact]
    public void A_method_without_try_using_and_lock_has_no_place()
    {
        IRProgram program = Load();
        Assert.Empty(Method(program, "None").WithoutCatch);
        Assert.Equal(0, IRWithoutCatch.UseLowered(Method(program, "None"), place => true));
    }

    [Fact]
    public void Both_forms_exist_and_the_body_keeps_the_statement_until_an_emitter_takes_the_other_form()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "Plain");
        (IRWithoutCatch place, IRTry statement) = Only<IRTry>(method);
        int locals = method.Locals.Count;

        Assert.False(place.IsLowered);
        Assert.Same(method, place.Method);
        Assert.Same(statement, place.Direct);
        Assert.Same(place, statement.WithoutCatch);
        Assert.Same(statement.Body, place.Body);
        Assert.Same(statement.Finally, place.After);
        Assert.Same(statement, method.Body!.Statements[0]);
        Assert.True(method.HasTry);

        // The other form can be read before it is taken: the body, and then the finally block. The catch clause is not in it.
        Assert.Equal(new[] { "{", "  {", "    CompoundAssignment", "  {", "    CompoundAssignment" }, Text(place.Lowered));
        var shown = Assert.IsType<IRBlock>(place.Lowered);
        Assert.Equal(new IRStatement[] { statement.Body, statement.Finally! }, shown.Statements);
        Assert.Null(place.Block);
        Assert.Null(place.Left);
        Assert.Null(place.Result);
        Assert.Empty(place.Locals);

        // An emitter that names no statement changes nothing.
        Assert.Equal(0, IRWithoutCatch.UseLowered(program, each => false));
        Assert.Same(statement, method.Body.Statements[0]);
        Assert.False(place.IsLowered);
        Assert.True(method.HasTry);

        Assert.Equal(1, IRWithoutCatch.UseLowered(method, each => true));
        Assert.True(place.IsLowered);
        Assert.Same(place.Lowered, method.Body.Statements[0]);
        Assert.Equal(new[] { "{", "  {", "    CompoundAssignment", "  {", "    CompoundAssignment" }, Text(place.Lowered));
        Assert.Empty(All<IRTry>(method));
        Assert.False(method.HasTry);
        Assert.Same(statement, place.Direct);
        Assert.Equal(locals, method.Locals.Count);

        // Once only.
        Assert.Equal(0, IRWithoutCatch.UseLowered(method, each => true));
    }

    [Fact]
    public void A_try_statement_without_a_finally_block_is_its_body()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "OnlyCatch");
        (IRWithoutCatch place, IRTry statement) = Only<IRTry>(method);

        Assert.Null(place.After);
        Assert.Same(statement.Body, place.Lowered);
        Assert.Empty(place.Locals);

        Assert.Equal(1, IRWithoutCatch.UseLowered(method, each => true));
        Assert.Same(statement.Body, method.Body!.Statements[0]);
        Assert.Equal(new[] { "{", "  {", "    CompoundAssignment", "  return value" }, Text(method.Body));
    }

    [Fact]
    public void Nothing_that_is_thrown_is_caught_and_the_throw_stays_where_it_stands()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "Throw");
        (IRWithoutCatch place, IRTry statement) = Only<IRTry>(method);
        IRThrow thrown = Assert.Single(All<IRThrow>(method));
        Assert.Single(statement.Catches);

        Assert.Equal(1, IRWithoutCatch.UseLowered(method, each => true));
        Assert.Equal(
            new[]
            {
                "{",
                "  {",
                "    {",
                "      if Binary",
                "        {",
                "          throw",
                "      Increment",
                "    {",
                "      Call",
                "  return value"
            },
            Text(method.Body!));
        Assert.Same(thrown, Assert.Single(All<IRThrow>(method)));
        Assert.Empty(place.Locals);
    }

    // ---- A jump out of the body ---------------------------------------------------------------------

    [Fact]
    public void A_return_that_ends_the_body_stores_its_value_in_the_body_and_returns_it_after_the_finally_block()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "Tail");
        (IRWithoutCatch place, IRTry statement) = Only<IRTry>(method);
        IRReturn jump = Assert.Single(All<IRReturn>(method));
        IRExpression value = jump.Value!;
        int locals = method.Locals.Count;

        // As it is shown, the return still stands in the body: nothing of the method has changed.
        Assert.Equal(new[] { "{", "  {", "    CompoundAssignment", "    return Binary", "  {", "    value = 0", "    Call", "  return result0" }, Text(place.Lowered));
        Assert.Same(jump, statement.Body.Statements[^1]);
        Assert.Equal(locals, method.Locals.Count);

        IRLocal result = place.Result!;
        Assert.Equal("result0", result.Name);
        Assert.Same(method.ReturnType, result.Type);
        Assert.True(result.IsTemporary);
        Assert.Equal(new[] { result }, place.Locals);
        Assert.Null(place.Left);
        Assert.Null(place.Block);

        Assert.Equal(1, IRWithoutCatch.UseLowered(method, each => true));
        Assert.Equal(new[] { "{", "  {", "    {", "      CompoundAssignment", "      result0 = Binary", "    {", "      value = 0", "      Call", "    return result0" }, Text(method.Body!));

        // The value is the expression of the program, evaluated where the program evaluated it: before the finally block.
        var store = Assert.IsType<IRAssignment>(Assert.IsType<IRExpressionStatement>(statement.Body.Statements[^1]).Expression);
        Assert.Same(value, store.Value);
        Assert.Same(result, Assert.IsType<IRLocalReference>(store.Target).Local);
        Assert.Same(result, place.Result);
        Assert.Equal(locals + 1, method.Locals.Count);
        Assert.Same(result, method.Locals[^1]);
    }

    [Theory]
    [InlineData("TailConstant", "return 5")]
    [InlineData("TailVoid", "return")]
    public void A_return_of_a_constant_or_of_nothing_that_ends_the_body_needs_no_local(string name, string returned)
    {
        IRProgram program = Load();
        IRMethod method = Method(program, name);
        (IRWithoutCatch place, _) = Only<IRTry>(method);
        IRReturn jump = Assert.Single(All<IRReturn>(method));
        int locals = method.Locals.Count;

        Assert.Equal(1, IRWithoutCatch.UseLowered(method, each => true));
        Assert.Equal(new[] { "{", "  {", "    {", "      Call", "    {", "      Call", "    " + returned }, Text(method.Body!));
        Assert.Same(jump, Assert.Single(All<IRReturn>(method)));
        Assert.Empty(place.Locals);
        Assert.Equal(locals, method.Locals.Count);
    }

    [Fact]
    public void Jumps_out_of_the_body_say_which_one_they_are_leave_a_block_and_are_carried_out_after_the_finally_block()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "Several");
        (IRWithoutCatch place, IRTry statement) = Only<IRTry>(method);
        int locals = method.Locals.Count;

        Assert.Equal(1, IRWithoutCatch.UseLowered(method, each => true));
        Assert.Equal(
            new[]
            {
                "{",
                "  {",
                "    left0 = 0",
                "    block",
                "      {",
                "        if Binary",
                "          {",
                "            {",
                "              result0 = -1",
                "              left0 = 1",
                "              break block",
                "        if value == 0",
                "          {",
                "            {",
                "              result0 = 0",
                "              left0 = 1",
                "              break block",
                "        Call",
                "    {",
                "      Call",
                "    if left0 == 1",
                "      {",
                "        return result0",
                "  return value"
            },
            Text(method.Body!));

        // Two returns are one jump: one number, one test. Both locals are the method's now, after the ones it had.
        Assert.Equal(new[] { "left0", "result0" }, Names(place.Locals));
        Assert.Equal(new[] { "left0", "result0" }, Names(method.Locals.Skip(locals)));
        Assert.Equal(IRPrimitive.Int32, place.Left!.Type.Primitive);
        Assert.True(place.Left.IsTemporary);
        Assert.Same(method.ReturnType, place.Result!.Type);

        // The block is around the body as it stood, and every break in it names the block.
        IRJumpBlock block = place.Block!;
        Assert.Same(statement.Body, Assert.Single(block.Statements));
        Assert.Equal(2, All<IRBreak>(method).Count);
        Assert.All(All<IRBreak>(method), leave => Assert.Same(block, leave.Target));
    }

    [Fact]
    public void Continue_break_and_return_out_of_a_body_in_a_loop_have_a_number_each()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "InLoop");
        (IRWithoutCatch place, _) = Only<IRTry>(method);
        IRContinue next = Assert.Single(All<IRContinue>(method));
        IRBreak leave = Assert.Single(All<IRBreak>(method));

        Assert.Equal(1, IRWithoutCatch.UseLowered(method, each => true));
        var loop = Assert.Single(All<IRFor>(method));
        Assert.Equal(
            new[]
            {
                "for",
                "  {",
                "    {",
                "      left0 = 0",
                "      block",
                "        {",
                "          if i == 1",
                "            {",
                "              {",
                "                left0 = 1",
                "                break block",
                "          if i == 4",
                "            {",
                "              {",
                "                left0 = 2",
                "                break block",
                "          if i == 7",
                "            {",
                "              {",
                "                result0 = i",
                "                left0 = 3",
                "                break block",
                "          CompoundAssignment",
                "      {",
                "        CompoundAssignment",
                "      if left0 == 1",
                "        {",
                "          continue",
                "      else",
                "        if left0 == 2",
                "          {",
                "            break",
                "        else",
                "          if left0 == 3",
                "            {",
                "              return result0"
            },
            Text(loop));

        // The continue and the break of the loop are the statements of the program, after the finally block now.
        Assert.Same(next, Assert.Single(All<IRContinue>(method)));
        Assert.Same(leave, Assert.Single(All<IRBreak>(method), each => each.Target == null));
        Assert.Equal(new[] { "left0", "result0" }, Names(place.Locals));
    }

    [Fact]
    public void A_jump_of_a_loop_or_a_switch_inside_the_body_stays_inside_it()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "LoopInside");
        (IRWithoutCatch place, IRTry statement) = Only<IRTry>(method);
        int locals = method.Locals.Count;

        Assert.Equal(1, IRWithoutCatch.UseLowered(method, each => true));
        var form = Assert.IsType<IRBlock>(place.Lowered);
        Assert.Equal(new IRStatement[] { statement.Body, statement.Finally! }, form.Statements);
        Assert.Null(place.Block);
        Assert.Empty(place.Locals);
        Assert.Equal(locals, method.Locals.Count);
        Assert.Single(All<IRContinue>(method));
        Assert.Equal(3, All<IRBreak>(method).Count);
        Assert.All(All<IRBreak>(method), leave => Assert.Null(leave.Target));
    }

    [Fact]
    public void A_break_of_a_switch_around_the_statement_leaves_the_body()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "InSwitch");
        (IRWithoutCatch place, _) = Only<IRTry>(method);

        Assert.Equal(1, IRWithoutCatch.UseLowered(method, each => true));
        Assert.Equal(
            new[]
            {
                "{",
                "  left0 = 0",
                "  block",
                "    {",
                "      if result == 0",
                "        {",
                "          {",
                "            left0 = 1",
                "            break block",
                "      result = 1",
                "  {",
                "    Call",
                "  if left0 == 1",
                "    {",
                "      break"
            },
            Text(place.Lowered));
        Assert.Equal(new[] { "left0" }, Names(place.Locals));
        Assert.Null(place.Result);
    }

    [Fact]
    public void A_statement_in_the_body_of_another_is_taken_first_and_its_jump_leaves_the_outer_body_as_well()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "Nested");
        Assert.Equal(2, method.WithoutCatch.Count);
        Assert.Equal(2, All<IRTry>(method).Count);

        Assert.Equal(2, IRWithoutCatch.UseLowered(method, each => true));
        Assert.Empty(All<IRTry>(method));
        Assert.False(method.HasTry);
        Assert.Equal(
            new[]
            {
                "{",
                "  {",
                "    left1 = 0",
                "    block",
                "      {",
                "        {",
                "          left0 = 0",
                "          block",
                "            {",
                "              if Binary",
                "                {",
                "                  {",
                "                    result0 = value",
                "                    left0 = 1",
                "                    break block",
                "              Call",
                "          {",
                "            Call",
                "          if left0 == 1",
                "            {",
                "              {",
                "                result1 = result0",
                "                left1 = 1",
                "                break block",
                "        Call",
                "    {",
                "      Call",
                "    if left1 == 1",
                "      {",
                "        return result1",
                "  return -1"
            },
            Text(method.Body!));
        Assert.Equal(new[] { "left0", "result0", "left1", "result1" }, Names(method.WithoutCatch.SelectMany(place => place.Locals)));

        // Each break names the block of its own statement.
        IRWithoutCatch inner = method.WithoutCatch.Single(place => place.Left!.Name == "left0");
        IRWithoutCatch outer = method.WithoutCatch.Single(place => place.Left!.Name == "left1");
        List<IRBreak> breaks = All<IRBreak>(method);
        Assert.Equal(2, breaks.Count);
        Assert.Same(inner.Block, breaks.Single(leave => IRWalk.StatementsAndSelf(inner.Block!).Contains(leave)).Target);
        Assert.Same(outer.Block, breaks.Single(leave => !IRWalk.StatementsAndSelf(inner.Block!).Contains(leave)).Target);
    }

    [Fact]
    public void A_goto_out_of_the_body_is_carried_out_in_the_form_the_emitter_chose_for_the_jumps()
    {
        // A target with goto: the jump is the statement of the program, after the finally block.
        IRProgram program = Load();
        IRMethod method = Method(program, "Goto");
        IRGoto jump = Assert.Single(All<IRGoto>(method));
        Assert.Equal(1, IRWithoutCatch.UseLowered(method, each => true));
        Assert.Equal(
            new[]
            {
                "{",
                "  {",
                "    left0 = 0",
                "    block",
                "      {",
                "        if value == 1",
                "          {",
                "            {",
                "              left0 = 1",
                "              break block",
                "        Call",
                "    {",
                "      Call",
                "    if left0 == 1",
                "      {",
                "        goto done_0",
                "  Call",
                "  {",
                "    done_0:",
                "    return value"
            },
            Text(method.Body!));
        Assert.Same(jump, Assert.Single(All<IRGoto>(method)));
        Assert.Null(jump.Target);

        // A target without goto took the lowered form of the jumps first: the jump leaves a block around what it skips.
        program = Load();
        method = Method(program, "Goto");
        Assert.Equal(1, IRJumps.UseLowered(method, jumps => true));
        (IRWithoutCatch place, _) = Only<IRTry>(method);
        Assert.Equal(1, IRWithoutCatch.UseLowered(method, each => true));
        Assert.Empty(All<IRLabel>(method));
        IRStatement carried = Assert.Single(Assert.IsType<IRBlock>(Assert.IsType<IRIf>(Assert.IsType<IRBlock>(place.Lowered).Statements[^1]).WhenTrue).Statements);
        var skipped = Assert.Single(All<IRJumpBlock>(method), block => block != place.Block);
        Assert.Contains(place.Lowered, IRWalk.StatementsAndSelf(skipped));
        Assert.Same(skipped, carried switch { IRGoto lowered => lowered.Target, IRBreak leave => leave.Target, _ => null });
    }

    // ---- using and lock -------------------------------------------------------------------------------

    [Fact]
    public void A_using_statement_is_its_body_and_then_its_Dispose()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "Using");
        (IRWithoutCatch place, IRUsing statement) = Only<IRUsing>(method);
        Assert.True(method.HasUsing);
        Assert.Same(statement.Dispose, place.After);

        Assert.Equal(1, IRWithoutCatch.UseLowered(method, each => true));
        var form = Assert.IsType<IRBlock>(place.Lowered);
        Assert.Equal(new[] { statement.Body, statement.Dispose }, form.Statements);
        Assert.Empty(place.Locals);
        Assert.Empty(All<IRUsing>(method));
        Assert.False(method.HasUsing);
    }

    [Fact]
    public void A_using_statement_disposes_before_a_jump_out_of_its_body_is_carried_out()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "UsingReturn");
        (IRWithoutCatch place, IRUsing statement) = Only<IRUsing>(method);

        Assert.Equal(1, IRWithoutCatch.UseLowered(method, each => true));
        var form = Assert.IsType<IRBlock>(place.Lowered);
        Assert.Equal(4, form.Statements.Count);
        Assert.Equal(new[] { "left0 = 0" }, Text(form.Statements[0]));
        Assert.Same(place.Block, form.Statements[1]);
        Assert.Equal(new[] { "block", "  {", "    {", "      if Binary", "        {", "          {", "            result0 = 1", "            left0 = 1", "            break block", "      Call" }, Text(form.Statements[1]));
        Assert.Same(statement.Dispose, form.Statements[2]);
        Assert.Equal(new[] { "if left0 == 1", "  {", "    return result0" }, Text(form.Statements[3]));

        // A using declaration is a using statement around the rest of its block: the return that ends it is carried out after the Dispose.
        method = Method(program, "UsingDeclaration");
        (place, statement) = Only<IRUsing>(method);
        Assert.Equal(1, IRWithoutCatch.UseLowered(method, each => true));
        form = Assert.IsType<IRBlock>(place.Lowered);
        Assert.Equal(3, form.Statements.Count);
        Assert.Same(statement.Body, form.Statements[0]);
        Assert.Equal(new[] { "{", "  Call", "  result0 = Binary" }, Text(form.Statements[0]));
        Assert.Same(statement.Dispose, form.Statements[1]);
        Assert.Equal(new[] { "return result0" }, Text(form.Statements[2]));
        Assert.Null(place.Left);
    }

    [Fact]
    public void A_lock_statement_stays_a_lock_statement_and_no_jump_leaves_its_body()
    {
        IRProgram program = Load();

        // No jump leaves the body: the statement is its own form, and taking it changes nothing.
        IRMethod method = Method(program, "Lock");
        (IRWithoutCatch place, IRLock statement) = Only<IRLock>(method);
        Assert.Null(place.After);
        Assert.Same(statement, place.Lowered);
        Assert.Equal(1, IRWithoutCatch.UseLowered(method, each => true));
        Assert.Same(statement, Assert.Single(All<IRLock>(method)));
        Assert.Empty(place.Locals);

        // The return that ends the body: the lock ends where its body ends, and the return follows it.
        method = Method(program, "LockTail");
        (place, statement) = Only<IRLock>(method);
        string resource = Text(statement.Resource);
        Assert.Equal(1, IRWithoutCatch.UseLowered(method, each => true));
        Assert.Equal(new[] { "{", "  lock " + resource, "    {", "      {", "        Increment", "        result0 = value", "  return result0" }, Text(place.Lowered));
        Assert.Same(statement, Assert.Single(All<IRLock>(method)));

        // Jumps anywhere in the body: a lock statement of the same object around the block the jumps leave.
        method = Method(program, "LockReturn");
        (place, statement) = Only<IRLock>(method);
        resource = Text(statement.Resource);
        Assert.Equal(1, IRWithoutCatch.UseLowered(method, each => true));
        Assert.Equal(
            new[]
            {
                "{",
                "  left0 = 0",
                "  lock " + resource,
                "    {",
                "      block",
                "        {",
                "          {",
                "            if Binary",
                "              {",
                "                {",
                "                  result0 = 5",
                "                  left0 = 1",
                "                  break block",
                "            Increment",
                "  if left0 == 1",
                "    {",
                "      return result0"
            },
            Text(place.Lowered));
        IRLock guarded = Assert.Single(All<IRLock>(method));
        Assert.NotSame(statement, guarded);
        Assert.Same(statement.Resource, guarded.Resource);
        Assert.Equal(statement.IsLockObject, guarded.IsLockObject);
        Assert.Same(place, guarded.WithoutCatch);
        Assert.Same(statement.Body, Assert.Single(place.Block!.Statements));
    }

    // ---- Which statements, and when -------------------------------------------------------------------

    [Fact]
    public void A_statement_the_emitter_does_not_name_stays_as_it_is()
    {
        IRProgram program = Load();
        int tries = program.AllMethods.Sum(method => method.WithoutCatch.Count(place => place.Statement is IRTry));
        int locks = program.AllMethods.Sum(method => method.WithoutCatch.Count(place => place.Statement is IRLock));
        Assert.Equal(13, Method(program, "Main").DeclaringType.Methods.Sum(method => method.WithoutCatch.Count(place => place.Statement is IRTry)));

        // The BrightScript emitter of a build without threads: every statement but the locks.
        Assert.Equal(program.AllMethods.Sum(method => method.WithoutCatch.Count) - locks, IRWithoutCatch.UseLowered(program, place => place.Statement is not IRLock));
        Assert.True(tries > 0 && locks >= 3);
        foreach (IRMethod method in program.AllMethods)
        {
            if (method.Body == null) continue;
            Assert.Empty(All<IRTry>(method));
            Assert.Empty(All<IRUsing>(method));
            Assert.False(method.HasTry);
            Assert.False(method.HasUsing);
            Assert.All(method.WithoutCatch, place => Assert.Equal(place.Statement is not IRLock, place.IsLowered));
        }

        // The return in the body of the lock stands where it stood, and the method got no local.
        IRMethod locked = Method(program, "LockReturn");
        Assert.Same(Assert.Single(locked.WithoutCatch).Statement, Assert.Single(All<IRLock>(locked)));
        Assert.Equal(2, All<IRReturn>(locked).Count);
        Assert.DoesNotContain(locked.Locals, local => local.Name is "left0" or "result0");
    }

    [Fact]
    public void The_helper_of_every_lowering_never_takes_this_form()
    {
        // It is the form of a kind of build and means something else than the statement: an emitter asks for it by name.
        IRProgram program = Load();
        int tries = program.AllMethods.Where(method => method.Body != null).Sum(method => All<IRTry>(method).Count);
        IRLowering.UseLowered(program, lowering => true);

        Assert.Equal(tries, program.AllMethods.Where(method => method.Body != null).Sum(method => All<IRTry>(method).Count));
        Assert.All(program.AllMethods.SelectMany(method => method.WithoutCatch), place => Assert.False(place.IsLowered));
        Assert.True(Method(program, "Plain").HasTry);
    }

    [Fact]
    public void The_jumps_and_the_switches_of_a_method_are_lowered_before_it_is_built_without_try_and_catch()
    {
        IRProgram program = Load();
        IRMethod method = Method(program, "Goto");
        Assert.Equal(1, IRWithoutCatch.UseLowered(method, each => true));
        Assert.Throws<InvalidOperationException>(() => IRJumps.UseLowered(method, jumps => true));

        method = Method(program, "InSwitch");
        Assert.Equal(1, IRWithoutCatch.UseLowered(method, each => true));
        Assert.Throws<InvalidOperationException>(() => IRSwitchChain.UseLowered(method, chain => true));

        // The other way round: the break of the switch is the break of the chain's block, and still leaves the body.
        program = Load();
        method = Method(program, "InSwitch");
        Assert.Equal(1, IRSwitchChain.UseLowered(method, chain => true));
        IRJumpBlock chain = Assert.Single(method.SwitchChains).Block;
        Assert.Equal(1, IRWithoutCatch.UseLowered(method, each => true));
        IRWithoutCatch place = Assert.Single(method.WithoutCatch);
        IRStatement carried = Assert.Single(Assert.IsType<IRBlock>(Assert.IsType<IRIf>(Assert.IsType<IRBlock>(place.Lowered).Statements[^1]).WhenTrue).Statements);
        Assert.Same(chain, Assert.IsType<IRBreak>(carried).Target);
        Assert.Same(place.Block, Assert.Single(All<IRBreak>(method), leave => IRWalk.StatementsAndSelf(place.Block!).Contains(leave)).Target);
    }
}

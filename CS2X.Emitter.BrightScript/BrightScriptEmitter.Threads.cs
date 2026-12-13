using CS2X.IntermediateSyntax;

namespace CS2X.Emitter.BrightScript;

// -------------------------------------------------------------------------------------------------
// Threads
//
// A BrightScript program is one thread: what Roku has for more (the Task node of SceneGraph)
// is another program with its own variables, which shares no object with the first. So a
// program that can start a thread is refused before anything is written (Emit,
// BrightScriptEmitter.cs), and so is one that asks who holds a lock. What is left of
// System.Threading for a program of one thread:
//
//   lock (x) { A }                  A. Nothing else can run while it does.
//   [ThreadStatic] fields           ordinary statics.
//   volatile fields                 ordinary fields.
//   Interlocked, Volatile           their C# code in CS2X.CoreLib.BrightScript.
//   static constructors             all run before Main, in the order the loader gives.
//
// Thread emulation for BrightScript is deferred.
// -------------------------------------------------------------------------------------------------
public sealed partial class BrightScriptEmitter
{
    private void WriteLock(IRLock statement, PBlock block)
    {
        // The object is still evaluated: it can be an expression that does something.
        Effect(statement.Resource, block);
        StatementList(statement.Body.Statements, block);
    }
}

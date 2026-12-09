/*
 * cs2x_gc_boehm_stacks.c - tells BoehmGC (bdwgc) about the stacks of emulated threads.
 *
 * Part of a program only when its threads are emulated with a stack each (CS2X_THREADS_FIBERS,
 * see cs2x_threads.h). With cs2x_gc_boehm.c this is the only code that includes <gc.h>.
 *
 * The collector is the single-threaded one: there is one operating system thread, and it runs
 * one stack at a time. Four things make that collector right for several stacks.
 *
 *   1. The stack that runs. The collector scans from the stack pointer to the cold end it
 *      knows; cs2x_gc_set_stack gives it the cold end of the stack that is about to run
 *      (GC_set_stackbottom), at every switch.
 *   2. The stacks that do not run. The collector asks for further roots through a callback
 *      (GC_set_push_other_roots); there the live part of every other stack is handed to it
 *      (GC_push_all_eager), from the stack pointer saved at the switch to the cold end.
 *   3. The registers of a stack that does not run. The switch stores them in that stack before
 *      it saves the stack pointer (cs2x_threads.c), so they are inside the range of 2.
 *   4. The collector must be built with ALWAYS_SMALL_CLEAR_STACK. Without it bdwgc now and then
 *      clears the unused part of "the" stack below the deepest point it has seen, and that
 *      point is meaningless once the stack pointer moves between stacks. CS2X builds a second
 *      collector library with that macro for programs that use this file.
 */
#include "cs2x_threads.h"

#if defined(CS2X_THREADS_FIBERS)

#include <string.h>
#include <gc.h>
#include <gc_mark.h>

static void (*cs2x_gc_other_stacks)(void) = 0;
static GC_push_other_roots_proc cs2x_gc_previous_other_roots = 0;

static void GC_CALLBACK cs2x_gc_push_other_roots(void)
{
    if (cs2x_gc_previous_other_roots != 0) cs2x_gc_previous_other_roots();
    if (cs2x_gc_other_stacks != 0) cs2x_gc_other_stacks();
}

void* cs2x_gc_stack_base(void)
{
    struct GC_stack_base base;
    if (GC_get_stack_base(&base) != GC_SUCCESS) cs2x_fatal("the garbage collector cannot find the stack of the main thread");
    return base.mem_base;
}

void cs2x_gc_set_stack(void* base)
{
    struct GC_stack_base stack;
    memset(&stack, 0, sizeof(stack));
    stack.mem_base = base;
    GC_set_stackbottom(NULL, &stack);
}

void cs2x_gc_scan_other_stacks(void (*scan)(void))
{
    cs2x_gc_other_stacks = scan;
    cs2x_gc_previous_other_roots = GC_get_push_other_roots();
    GC_set_push_other_roots(cs2x_gc_push_other_roots);
}

void cs2x_gc_scan(void* low, void* high)
{
    GC_push_all_eager(low, high);
}

#endif /* CS2X_THREADS_FIBERS */

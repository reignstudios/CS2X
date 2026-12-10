/*
 * cs2x_gc_portable_stacks.c - PortableGC and emulated threads with a stack each
 * (CS2X_THREADS_FIBERS): the stack part of the collector seam (cs2x_threads.h).
 *
 * Such a program has several stacks and runs one of them at a time, on its one thread of the
 * system. A collection runs on the stack of whichever thread allocates, and must also find
 * what the other threads hold while they do not run. The thread runtime knows them
 * (cs2x_threads.c), so the collector asks it: when it looks for roots it calls the function
 * the runtime has registered here, and that function hands over the other threads.
 *
 *   register scanning   The collector reads the running stack from where it stands to the
 *                       cold end the thread runtime has told it at the last switch
 *                       (cs2x_gc_set_stack), and the runtime passes the live part of every
 *                       other stack with cs2x_gc_scan. The registers of a thread that does
 *                       not run are in that part: it left them there when it handed over.
 *   CS2X_SHADOW_STACK   No stack is read, so the cold ends mean nothing. The runtime keeps
 *                       the shadow stack of every thread that does not run and passes each
 *                       with cs2x_gc_scan_shadow (cs2x_gc_portable.h).
 */
#include "cs2x_threads.h"

#if defined(CS2X_THREADS_FIBERS)

void* cs2x_gc_stack_base(void)
{
    return cs2x_gc_stack_cold;
}

void cs2x_gc_set_stack(void* base)
{
    cs2x_gc_stack_cold = (char*)base;
}

void cs2x_gc_scan_other_stacks(void (*scan)(void))
{
    cs2x_gc_other_stacks = scan;
}

void cs2x_gc_scan(void* low, void* high)
{
    /* The hot end is the address of some local variable: the first whole word after it is where to begin. */
    size_t first = ((size_t)low + (sizeof(void*) - 1)) & ~(sizeof(void*) - 1);
    cs2x_gc_mark_words((void*)first, high);
}

#endif /* CS2X_THREADS_FIBERS */

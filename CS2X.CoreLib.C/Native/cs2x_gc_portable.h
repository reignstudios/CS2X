/*
 * cs2x_gc_portable.h - PortableGC, the garbage collector of CS2X itself: what generated code
 * and the rest of the native runtime need from it beyond the collector seam of cs2x_runtime.h.
 *
 * Part of a program only when it is built with PortableGC (CS2X_GC_PORTABLE). The collector
 * is cs2x_gc_portable.c; see there for how it works. C89.
 *
 * PortableGC traces the heap exactly: it follows the references of an object and nothing
 * else in it. It learns where they are from the type of the object, so a program built with
 * it carries, for every type that holds references, a table of the slots they are in
 * (cs2x_type.references), and tells the collector where its static fields are. A program
 * built with another collector has none of this.
 *
 * How the collector finds what the running code holds in its local variables is decided by
 * the platform the program is emitted for, one way for each, and no option changes it:
 *
 *   register scanning   Every platform whose programs can read their own stack, each with a
 *                       backend here (Windows on x86, x64 and ARM64, Native Client). The
 *                       collector reads the registers and the stack of the program and takes
 *                       each word that points into an object as a reference to it. Generated
 *                       code is the same as with BoehmGC.
 *   CS2X_SHADOW_STACK   Only a platform that cannot run without it: WebAssembly and asm.js,
 *                       whose programs cannot read their own stack. A generated function
 *                       keeps the references it holds in a frame the collector knows (see
 *                       "Shadow stack" below), and the collector reads no stack and no
 *                       register. Slower code, and nothing in it depends on the platform.
 *
 * The lines with a "feature" mark at their end are for the C emitter: a program gets this file without
 * the parts for what it does not have, and without those lines (CEmitter.WithoutFeatureParts).
 */
#ifndef CS2X_GC_PORTABLE_H
#define CS2X_GC_PORTABLE_H

#include "cs2x_runtime.h"

/* ---- Where the references of a type are ---------------------------------------------------- */

/*
 * One word of a table of reference slots (cs2x_type.references): the bit of the slot at
 * "offset" bytes, when that bit is in word number "word", and 0 otherwise. A table is written
 * as the words 0, 1, ... each an OR of this macro over every reference of the type, so the C
 * compiler computes it from the real layout:
 *
 *     static const cs2x_uint32 Node__refs[1] = { CS2X_REF_SLOT(offsetof(Node, Next), 0) };
 *
 * A table may have more words than the type has slots; the collector reads as many as the
 * size of the type calls for.
 */
#define CS2X_REF_SLOT(offset, word) \
    ((offset) / sizeof(void*) / 32 == (size_t)(word) ? (cs2x_uint32)1 << ((offset) / sizeof(void*) % 32) : (cs2x_uint32)0)

/*
 * The tables of the classes whose layout is a struct of the native runtime: the emitter
 * writes <struct>_references into the type record of a class with the layout <struct>.
 * Strings and System.Array itself hold no references. A part of the runtime that has structs
 * of its own has their tables.
 */
extern const cs2x_uint32 cs2x_delegate_references[];
#define cs2x_string_references ((const cs2x_uint32*)0)
#define cs2x_array_references ((const cs2x_uint32*)0)

/* ---- Roots ---------------------------------------------------------------------------------- */

/*
 * Defined by the generated program: the address of every static field that is a reference,
 * and of every reference inside a static field that is a struct, ended by NULL.
 */
extern void** const cs2x_gc_static_roots[];

/*
 * For the native runtime: "count" references, the first at "first" and each "stride" bytes
 * after the one before, are roots from now on. For its own variables that refer to objects.
 */
void cs2x_gc_add_roots(void* first, size_t count, size_t stride);

/* ---- Between the files of the collector ----------------------------------------------------- */

/*
 * cs2x_gc_portable.c is the collector. The files next to it add what a program with more
 * than one stack needs, through the following. Nothing else uses it.
 */

/* Every word between low and high that points into an object keeps that object. Only while the collector looks for roots. */
void cs2x_gc_mark_words(void* low, void* high);

/* The object is kept. Only while the collector looks for roots. */
void cs2x_gc_mark_object(void* object);

/* The cold end of the stack that runs (register scanning). */
extern char* cs2x_gc_stack_cold;
char* cs2x_gc_find_stack_cold(void);

/* Called while the collector looks for roots, when set: hands it the stacks that do not run. */
extern void (*cs2x_gc_other_stacks)(void);

#define CS2X_GC_CLASS_LIMIT 32

#if defined(CS2X_THREADS_NATIVE) /* cs2x-feature: threads-native */
/* ---- Real threads ---------------------------------------------------------------------------- */

struct cs2x_thread;

/* A variable every thread has its own of. */
#define CS2X_GC_PER_THREAD CS2X_THREAD_LOCAL

/*
 * What the collector keeps for a thread of the program, from before the thread runs until it
 * has ended (cs2x_gc_portable_threads.c). The free cells come first: taking one is what a
 * thread does most.
 */
typedef struct cs2x_gc_thread {
    void** free[2][CS2X_GC_CLASS_LIMIT];    /* the cells this thread allocates from, by atomic or not and size class */
    struct cs2x_gc_thread* next;
    struct cs2x_thread* object;             /* its System.Threading.Thread, kept while it runs */
    void* handle;
#if defined(CS2X_SHADOW_STACK)
    void* shadow_top;                       /* the address of the variable that holds the top of its chain of frames */
    cs2x_int32 volatile safe;               /* not 0 while the collector may run */
#elif defined(CS2X_GC_COOPERATIVE)
    char* stack_cold;                       /* the cold end of its stack */
    char* volatile stack_hot;               /* while it is safe: from here to the cold end is everything it holds */
    cs2x_int32 volatile safe;               /* not 0 while the collector may run */
#else
    char* stack_cold;                       /* the cold end of its stack */
    void* context;                          /* its registers, while it is stopped (Linux: where its stack ends then, with the registers on it) */
    int stopped;                            /* a collection has stopped it */
    int outside;                            /* a thread of the host of a library, while it runs code of the host: a collection neither stops nor reads it */
#endif
} cs2x_gc_thread;

extern CS2X_THREAD_LOCAL cs2x_gc_thread* cs2x_gc_self;
extern cs2x_gc_thread cs2x_gc_main_thread;

/* On the main thread, before anything is allocated. */
void cs2x_gc_threads_init(void);

/* Guards the heap. Held by the thread that collects. */
void cs2x_gc_lock(void);
void cs2x_gc_unlock(void);

/* For the thread that collects, which holds the lock. Stop: no other thread runs program code until start. Roots: what the threads hold. */
void cs2x_gc_world_stop(void);
void cs2x_gc_world_roots(void);
void cs2x_gc_world_start(void);

/* For cs2x_gc_world_roots: the free cells of a thread stay its own across a collection. */
void cs2x_gc_keep_free_cells(cs2x_gc_thread* thread);

#else /* cs2x-feature */
#define CS2X_GC_PER_THREAD
#endif /* cs2x-feature */

#if defined(CS2X_SHADOW_STACK) /* cs2x-feature: shadow-stack */
/* ---- Shadow stack --------------------------------------------------------------------------- */

/*
 * A generated function that holds references while something it calls may collect keeps
 * them in one struct on its C stack, which starts with this link and is on a chain while
 * the function runs:
 *
 *     struct { cs2x_shadow_frame link; Node* next; cs2x_string* t1; ... } roots;
 *     CS2X_SHADOW_PUSH(roots);
 *     ...
 *     CS2X_SHADOW_POP(roots);
 *     return ...;
 *
 * In the struct are the locals and temporaries of the function that are references, structs
 * that hold references, or pointers (the address of a field or of an array element keeps
 * the object it points into), except a local that never holds a value while something can
 * collect: that one is an ordinary C variable (the emitter decides, CEmitter.Frames.cs).
 * The collector takes every word of the struct that points into a cell as a reference to
 * that cell, exactly as it takes a word of a stack when it scans registers. So it needs no
 * description of the struct, and the struct is not cleared: a word the function has not
 * written yet is at worst an old reference.
 *
 * A function's parameters are not in its frame. The caller holds what it passes until the
 * call returns:
 *
 *   - An argument that is a reference, or a struct that holds some, is a variable of the
 *     caller's frame, a parameter of the caller, or a constant. Anything else (a field that
 *     is read, the result of a call) goes into a temporary of the caller's frame first.
 *   - An argument that is an address inside an object ("ref", "this" of a struct method):
 *     the object is held in the same way, or the address goes into the caller's frame.
 *   - A parameter the function changes (it assigns to it or to a part of it, passes it on
 *     by reference, or calls a method of the struct it is) is copied into the function's
 *     frame on entry: the caller holds the value it passed, not the new one.
 *   - A result comes back in a register and is the caller's to store. Nothing can collect
 *     between the return and that store: a collection starts at an allocation, and with
 *     real threads also at a poll or a wait, and none of them is in between.
 *
 * The native runtime follows the same rule: a function of it that is given a reference may
 * use it for as long as it runs. None of its functions makes an object and then does
 * something that can collect while only the function itself knows the object.
 *
 * A function without anything of the above has no frame, and a function that calls nothing
 * and allocates nothing (and, with real threads, has no loop) has the struct without the
 * link and off the chain: its members are ordinary local variables then.
 *
 * longjmp does not put the top of the chain back. The place a throw lands at (a catch or a
 * finally block) is in a function with a frame of its own, and sets the top to that frame
 * (CS2X_SHADOW_RESET).
 *
 * Every thread of a program has its own chain, and cs2x_shadow_top is the chain of the
 * thread that runs.
 */
typedef struct cs2x_shadow_frame {
    struct cs2x_shadow_frame* previous;
    size_t count; /* the pointer-sized words that follow this link */
} cs2x_shadow_frame;

extern CS2X_GC_PER_THREAD cs2x_shadow_frame* cs2x_shadow_top;

#define CS2X_SHADOW_PUSH(roots) \
    ((roots).link.previous = cs2x_shadow_top, \
     (roots).link.count = (sizeof(roots) - sizeof(cs2x_shadow_frame)) / sizeof(void*), \
     cs2x_shadow_top = &(roots).link)
#define CS2X_SHADOW_POP(roots) (cs2x_shadow_top = (roots).link.previous)
#define CS2X_SHADOW_RESET(roots) (cs2x_shadow_top = &(roots).link)

/* The chain of a thread that does not run. Only to be called while the collector looks for roots. */
void cs2x_gc_scan_shadow(cs2x_shadow_frame* top);

#else /* cs2x-feature */
#endif /* cs2x-feature */

#if defined(CS2X_GC_COOPERATIVE) /* cs2x-feature: threads-cooperative */
/* ---- Real threads that stop when they are asked ---------------------------------------------- */

/*
 * CS2X_GC_COOPERATIVE: the program has real threads on a platform whose system cannot stop
 * a thread and hand out its registers. That is every hosted platform: a WebAssembly thread
 * is a worker of its host, and Native Client has no call for it. So no thread is suspended.
 * The thread that collects asks the others to stop and waits until each has come to a point
 * where the collector can see everything it holds:
 *
 *   - a poll, which generated code makes where emulated threads have their yield checks: in
 *     loops, on entry of a function that can call itself, and on return from a function
 *     with a loop. A poll is one read of cs2x_gc_stop_wanted;
 *   - waiting for the lock of the heap, which an allocation does when the thread's own free
 *     cells have run out;
 *   - every wait of the thread runtime that can last (for a lock, a thread, an event, a
 *     time), which is made through cs2x_gc_wait. In between the thread touches neither the
 *     heap nor what it holds.
 *
 * The collector sets cs2x_gc_stop_wanted and waits until every other thread is at such a
 * point. A thread that polls then, or comes out of a wait, waits for the lock of the heap,
 * which the collector holds until it has finished.
 *
 * What the collector then looks at is the platform's way of finding references, as with
 * one thread:
 *
 *   CS2X_SHADOW_STACK    the chain of frames of each thread (WebAssembly). At such a point
 *                        everything a thread holds is in its frames.
 *   register scanning    the stack of each thread (Native Client). A thread that comes to
 *                        such a point first stores its registers on its stack (setjmp) and
 *                        says where its stack ends; from there to the cold end the
 *                        collector reads every word, as it does on the thread that collects.
 *
 * The polls use the names of the yield checks, so that the emitter writes both the same way
 * (see "Yield checks" in CEmitter.Threads.cs): a loop counts its rounds in a local and polls
 * every CS2X_YIELD_INTERVAL rounds, and a counted loop is split into runs with the poll
 * between them and none inside.
 */
extern cs2x_int32 volatile cs2x_gc_stop_wanted;
void cs2x_gc_safepoint(void);

/*
 * Calls wait(argument, time), which may take as long as it likes, and returns what it
 * returns. While it runs a collection does not wait for this thread, so "wait" must not
 * touch the heap or anything that refers to it.
 */
unsigned long cs2x_gc_wait(unsigned long (*wait)(void* argument, unsigned long time), void* argument, unsigned long time);

#define CS2X_GC_POLL() do { if (cs2x_gc_stop_wanted != 0) cs2x_gc_safepoint(); } while (0)

#if !defined(CS2X_YIELD_INTERVAL)
#define CS2X_YIELD_INTERVAL 1024
#endif
#define cs2x_yield_check() CS2X_GC_POLL()
#define CS2X_YIELD_ENTRY() CS2X_GC_POLL()
#define CS2X_YIELD_FLUSH(count) CS2X_GC_POLL()

#else /* cs2x-feature */
#endif /* cs2x-feature */

#endif /* CS2X_GC_PORTABLE_H */

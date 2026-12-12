/*
 * cs2x_threads.h - threads for the CS2X C emitter: System.Threading in the native runtime.
 *
 * This file and the source of the chosen model (cs2x_threads.c for the emulations,
 * cs2x_threads_native.c for real threads) are only part of a program that uses
 * System.Threading. A program that does not is generated exactly as if they did not exist.
 *
 * How threads run is chosen when the program is emitted, and exactly one of these is defined:
 *
 *   CS2X_THREADS_NATIVE   Real threads: every C# thread is a thread of the operating system, and
 *                         they run at the same time. The garbage collector is built for threads
 *                         and starts them (cs2x_gc_<name>_threads.c), every thread has its own
 *                         chain of try frames, pending exception and [ThreadStatic] fields,
 *                         Interlocked and Volatile are instructions of the processor, and a
 *                         thread that has to wait for a lock sleeps. Generated code has no yield
 *                         checks. See "Real threads" below.
 *   CS2X_THREADS_FIBERS   Thread emulation with a stack per thread ("stackful"). Every C# thread
 *                         has its own C stack, and only one of them runs at a time, on the one
 *                         operating system thread the program has. The running thread hands over
 *                         where it waits (a lock, Join, Sleep) and at yield checks, which
 *                         generated code makes in every loop; see "Yield checks". Needs a way to
 *                         switch stacks: fibers on Windows.
 *   CS2X_THREADS_NESTED   Thread emulation without stack switching, in C89 with nothing but the
 *                         standard library. Start only queues a thread; it runs later, to its
 *                         end, on top of the stack of whichever thread then waits or reaches a
 *                         yield check. A thread that has begun and not ended is therefore always
 *                         beneath the running one and can go on only after everything above it
 *                         has ended. What that cannot serve (a thread waiting for something only
 *                         a thread beneath it can do) is reported on standard error and ends the
 *                         program. A program that uses System.Threading and cannot start a thread
 *                         is built with this model too: it never queues anything.
 *
 * The two emulations run one thread at a time, so nothing in them needs atomic instructions,
 * and the garbage collector stays the single-threaded one. With fibers the collector is told
 * about the other stacks (cs2x_gc_boehm_stacks.c).
 *
 *   CS2X_THREADS_DETERMINISTIC   Not an option of cs2x; the tests of CS2X define it. Time is then
 *                         not read from a clock: a time slice is one yield check, and the clock
 *                         is a count that moves by one slice at every yield check and jumps
 *                         ahead when every thread sleeps. A program then runs the same way every
 *                         time, on every compiler and machine.
 *
 * Behaving like real threads comes before speed in an emulated build. That is the opposite of
 * the rule for everything else in CS2X, and it is why loops get yield checks. A build with real
 * threads follows the rule: speed first.
 */
#ifndef CS2X_THREADS_H
#define CS2X_THREADS_H

#include "cs2x_runtime.h"

#if !defined(CS2X_THREADS_FIBERS) && !defined(CS2X_THREADS_NESTED) && !defined(CS2X_THREADS_NATIVE)
#error "CS2X: no thread model selected. Define CS2X_THREADS_FIBERS, CS2X_THREADS_NESTED or CS2X_THREADS_NATIVE."
#endif

/* ---- System.Threading.Thread and System.Threading.Lock --------------------------------------- */

#define CS2X_THREAD_UNSTARTED 0
#define CS2X_THREAD_RUNNING 1 /* from Start until its method has returned */
#define CS2X_THREAD_STOPPED 2

/*
 * System.Threading.Thread. The first members are the fields the C# class declares (see
 * Threading.cs in the core library); the rest belongs to the thread runtime of the model.
 */
typedef struct cs2x_thread {
    cs2x_object object;
    cs2x_delegate* start;       /* ThreadStart or ParameterizedThreadStart */
    cs2x_object* argument;      /* what Start(object) was given */
    cs2x_string* name;
    cs2x_int32 id;              /* ManagedThreadId; the main thread is 1 */
    cs2x_int32 state;           /* CS2X_THREAD_* */
    cs2x_bool background;       /* IsBackground: the program does not wait for it at exit */
    cs2x_bool parameterized;    /* start takes the argument */
    cs2x_bool begun;            /* its method has been entered */

#if defined(CS2X_THREADS_NATIVE)
    /* The threads that have started and not ended: a list in both directions, the main thread first. */
    struct cs2x_thread* next;
    struct cs2x_thread* previous;
    void* statics;              /* this thread's [ThreadStatic] fields */

    /*
     * The exception on its way to a handler of this thread. Every throw writes it, so it has a
     * cache line of this object to itself (64 bytes on either side): next to what another
     * thread reads or writes, each throw would take that line away from the other processor.
     * Measured: four threads throwing at once took twice as long per throw without this.
     */
    char apart_before[64];
    cs2x_object* exception;
    char apart_after[64 - sizeof(cs2x_object*)];

    /* Waiting (see "Waiting" in cs2x_threads_native.c). */
    void* event;                /* what the thread sleeps on while it waits; of the operating system */
    void* wait_key;             /* what it waits for, while it is in a queue of waiting threads */
    struct cs2x_thread* wait_next;
    int* cctor_wait;            /* the state of the type whose static constructor it waits for */
#else
    struct cs2x_thread* next;   /* the threads that have started and not ended, in the order they started */
    void* statics;              /* this thread's [ThreadStatic] fields */

    /* What the thread waits for, while it waits. */
    cs2x_int32 wait;
    void* wait_object;
    cs2x_int64 wake;            /* when a wait with a time limit ends, in microseconds; -1 for none */
    cs2x_int64 wait_order;      /* counts the waits of the program: of two waiting threads, the smaller has waited longer */
    cs2x_int32 signaled;        /* a wait for a pulse or an event: another thread has ended it */
    cs2x_int32 locks_held;

    /* Its part of the runtime's state, kept here while another thread runs. */
    cs2x_frame* try_top;
    cs2x_object* exception;

    /* CS2X_THREADS_FIBERS: its stack. */
    void* fiber;
    char* stack_base;           /* the cold end */
    char* stack_sp;             /* the hot end, while it does not run */

    /* CS2X_THREADS_NESTED: the thread on whose stack this one runs. */
    struct cs2x_thread* beneath;
#endif
} cs2x_thread;

/*
 * System.Threading.Lock: the lock is the object itself. The lock of any other object ("lock"
 * on an object, System.Threading.Monitor) is kept in a table by the object's address, in an
 * entry that only exists while the lock is held or waited for; objects have no room for it.
 */
typedef struct cs2x_lock {
    cs2x_object object;
    cs2x_thread* owner;
    cs2x_int32 count;           /* how many times the owner has entered it */
#if defined(CS2X_THREADS_NATIVE)
    cs2x_int32 state;           /* 0 free, 1 held, 2 held and a thread may be waiting for it */
#else
    cs2x_int32 waiters;
#endif
} cs2x_lock;

#if defined(CS2X_GC_PORTABLE) /* cs2x-feature: gc-portable */
/*
 * PortableGC (cs2x_gc_portable.h): where the references of the two structs above are, and the
 * type the generated program gives the [ThreadStatic] fields of one thread, which says where
 * the references among them are (NULL when the program has none). The program sets it before
 * cs2x_threads_init.
 */
extern const cs2x_uint32 cs2x_thread_references[];
extern const cs2x_uint32 cs2x_lock_references[];
extern const cs2x_type* cs2x_thread_statics_type;

#else /* cs2x-feature */
#endif /* cs2x-feature */
/* ---- What the generated program calls ---------------------------------------------------------- */

/*
 * After cs2x_runtime_init, on the main thread. thread_type is the type record of
 * System.Threading.Thread, or NULL when the program has no use for Thread objects;
 * statics_size is the size of the [ThreadStatic] fields of one thread, or 0.
 */
void cs2x_threads_init(const cs2x_type* thread_type, size_t statics_size);

/*
 * When Main has returned: waits until every foreground thread has ended, as .NET does before
 * the process exits. Background threads are left where they are.
 */
void cs2x_threads_exit(void);

/* Implemented by the generated program: runs the method of a thread (System.Threading.Thread.Run). */
void cs2x_thread_run(cs2x_thread* thread);

/* The [ThreadStatic] fields of the running thread; the generated program knows their layout. */
#if defined(CS2X_THREADS_NATIVE)
extern CS2X_THREAD_LOCAL void* cs2x_thread_statics;
#else
extern void* cs2x_thread_statics;
#endif

/*
 * Static constructors, in a program that can start a thread. The state of a type is 0 before
 * its static constructor has run, 1 while it runs and 2 afterwards. As in .NET, a thread that
 * needs a type another thread is initializing waits for it; a thread that needs a type it is
 * initializing itself (a cycle within one thread), or one that a thread is initializing which
 * in turn waits for this thread (a cycle across threads), goes on with what is there.
 *
 * <type>__cctor_run is, for such a program:
 *
 *     cs2x_cctor_frame frame;
 *     if (cs2x_cctor_begin(&<type>__cctor_state, &frame)) { <type>__cctor(); cs2x_cctor_end(&frame); }
 *     return 1;
 *
 * The frame is on the chain of try frames, so a static constructor that throws still ends as
 * "has run" (state 2), which is what a program without threads does too.
 */
typedef struct cs2x_cctor_frame {
    cs2x_using_frame frame;
    int* state;
    cs2x_thread* owner;
    struct cs2x_cctor_frame* next;
} cs2x_cctor_frame;

int cs2x_cctor_begin(int* state, cs2x_cctor_frame* frame);
void cs2x_cctor_end(cs2x_cctor_frame* frame);

/*
 * With real threads the test reads a variable another thread may be writing. On x86 and x64
 * the plain read is right as it is: a thread that sees 2 also sees everything the static
 * constructor wrote before, because those processors keep the order of one thread's writes.
 * A processor that does not (ARM) needs the read to say so (an "acquire" read).
 */
#if defined(CS2X_THREADS_NATIVE) && !(defined(__i386__) || defined(__x86_64__) || defined(_M_IX86) || defined(_M_X64))
#if defined(__GNUC__) || defined(__clang__)
#define CS2X_CCTOR_STATE(state) __atomic_load_n(&(state), __ATOMIC_ACQUIRE)
#else
/* Visual C++: a volatile read is an acquire read with /volatile:ms, which CS2X passes for ARM. */
#define CS2X_CCTOR_STATE(state) (*(int volatile*)&(state))
#endif
#else
#define CS2X_CCTOR_STATE(state) (state)
#endif

#define CS2X_CCTOR_THREADED(type) ((void)(CS2X_CCTOR_STATE(type##__cctor_state) == 2 || type##__cctor_run()))

#if !defined(CS2X_THREADS_NATIVE)

/* ---- Yield checks ------------------------------------------------------------------------------ */

/*
 * An emulated thread only stops running where it calls into this runtime, so generated code
 * calls it regularly: that is what lets a thread that computes in a loop share the processor,
 * as a real thread would. A program that cannot start a thread contains no yield checks.
 *
 * The cheap part is in the generated code and the call is rare. A function with a loop counts
 * its loop rounds down in a local,
 *
 *     int yield_count = CS2X_YIELD_INTERVAL;
 *     ...
 *     if (--yield_count <= 0) { yield_count = CS2X_YIELD_INTERVAL; cs2x_yield_check(); }
 *
 * at the start of each round, and a loop that counts a local up to a bound that cannot change
 * is split into runs of at most CS2X_YIELD_INTERVAL rounds with the check between the runs, so
 * its body stays exactly what it was (a loop between two constants that are close is counted
 * once, in front of it, and not touched). The local starts full in every call, so a function gives
 * what its loops have counted to cs2x_yield_budget when it returns (CS2X_YIELD_FLUSH): rounds
 * of short loops in functions that are called often add up there. A function that can call
 * itself, directly or through others, counts its calls in cs2x_yield_budget as well
 * (CS2X_YIELD_ENTRY), because recursion is a loop without a loop statement.
 *
 * cs2x_yield_check returns at once while there is no other thread. Otherwise it looks at the
 * time, and when the running thread has had its time slice (CS2X_TIME_SLICE, 1 ms), the next
 * thread that can run gets the processor.
 */
#if !defined(CS2X_YIELD_INTERVAL)
#define CS2X_YIELD_INTERVAL 1024
#endif

/* The time slice of an emulated thread, in microseconds. */
#if !defined(CS2X_TIME_SLICE)
#define CS2X_TIME_SLICE 1000
#endif

extern int cs2x_yield_budget;
void cs2x_yield_check(void);
void cs2x_yield_enter(void);

#define CS2X_YIELD_ENTRY() do { if (--cs2x_yield_budget < 0) cs2x_yield_enter(); } while (0)

/* count is the countdown local of a function that returns: what it has counted since its last check leaves with it. */
#define CS2X_YIELD_FLUSH(count) \
    do { if ((cs2x_yield_budget -= CS2X_YIELD_INTERVAL - (count)) < 0) cs2x_yield_enter(); } while (0)

#endif /* !CS2X_THREADS_NATIVE */

/* ---- Real threads ------------------------------------------------------------------------------ */

#if defined(CS2X_THREADS_NATIVE)

/*
 * The collector's part in starting a thread, implemented next to its adapter
 * (cs2x_gc_<name>_threads.c): the collector must know a thread before it runs, so that its
 * stack is scanned and it can allocate. Returns 0 when the system cannot start one. The new
 * thread calls cs2x_thread_main (cs2x_threads_native.c).
 */
int cs2x_gc_thread_start(cs2x_thread* thread);
void cs2x_thread_main(cs2x_thread* thread);

/*
 * Atomic operations: what System.Threading.Interlocked and Volatile are in a program with
 * real threads. The C# methods carry [CS2X.NativeAtomic("name")], and the emitter writes a
 * call of that name in place of the method's C# body, which is only atomic while one thread
 * runs at a time. Each name is a macro for an instruction of the processor, through what the
 * compiler has for it:
 *
 *   GCC, Clang   the __atomic and __sync built-in functions; a GCC before 4.7 (the one of
 *                the Native Client SDK is 4.4) has the __sync ones only
 *   Visual C++   the _Interlocked intrinsics, declared here because <intrin.h> is not C89.
 *                On 32-bit x86 the only 64-bit one is _InterlockedCompareExchange64
 *                (Microsoft: "_InterlockedCompareExchange intrinsic functions" and the pages
 *                of the other intrinsics), so the other 64-bit operations are loops around
 *                it, in cs2x_threads_native.c.
 *
 * The macros cast the place, so a place of any reference type fits. No place the emitter
 * passes is declared volatile (a C# volatile field is not: see CS2X_VOLATILE_READ), so no cast
 * here takes the qualifier away. The "ref" operations take and return void*; the emitter casts
 * the result.
 */
#if (defined(__clang__) && !defined(__pnacl__)) || (defined(__GNUC__) && !defined(__clang__) && (__GNUC__ > 4 || (__GNUC__ == 4 && __GNUC_MINOR__ >= 7)))

#define cs2x_interlocked_increment_32(place) __atomic_add_fetch((cs2x_int32*)(place), 1, __ATOMIC_SEQ_CST)
#define cs2x_interlocked_increment_64(place) __atomic_add_fetch((cs2x_int64*)(place), 1, __ATOMIC_SEQ_CST)
#define cs2x_interlocked_decrement_32(place) __atomic_sub_fetch((cs2x_int32*)(place), 1, __ATOMIC_SEQ_CST)
#define cs2x_interlocked_decrement_64(place) __atomic_sub_fetch((cs2x_int64*)(place), 1, __ATOMIC_SEQ_CST)
#define cs2x_interlocked_add_32(place, value) __atomic_add_fetch((cs2x_int32*)(place), (cs2x_int32)(value), __ATOMIC_SEQ_CST)
#define cs2x_interlocked_add_64(place, value) __atomic_add_fetch((cs2x_int64*)(place), (cs2x_int64)(value), __ATOMIC_SEQ_CST)
#define cs2x_interlocked_exchange_32(place, value) __atomic_exchange_n((cs2x_int32*)(place), (cs2x_int32)(value), __ATOMIC_SEQ_CST)
#define cs2x_interlocked_exchange_64(place, value) __atomic_exchange_n((cs2x_int64*)(place), (cs2x_int64)(value), __ATOMIC_SEQ_CST)
#define cs2x_interlocked_exchange_ref(place, value) __atomic_exchange_n((void**)(place), (void*)(value), __ATOMIC_SEQ_CST)
#define cs2x_interlocked_compare_exchange_32(place, value, comparand) \
    __sync_val_compare_and_swap((cs2x_int32*)(place), (cs2x_int32)(comparand), (cs2x_int32)(value))
#define cs2x_interlocked_compare_exchange_64(place, value, comparand) \
    __sync_val_compare_and_swap((cs2x_int64*)(place), (cs2x_int64)(comparand), (cs2x_int64)(value))
#define cs2x_interlocked_compare_exchange_ref(place, value, comparand) \
    __sync_val_compare_and_swap((void**)(place), (void*)(comparand), (void*)(value))
#define cs2x_interlocked_read_64(place) __atomic_load_n((cs2x_int64*)(place), __ATOMIC_SEQ_CST)
#define cs2x_memory_barrier() __atomic_thread_fence(__ATOMIC_SEQ_CST)

/* Volatile.Read and Write: the read sees what was written before it, the write is seen by the reads after it. */
#define cs2x_volatile_read_bool(place) __atomic_load_n((cs2x_bool*)(place), __ATOMIC_ACQUIRE)
#define cs2x_volatile_read_32(place) __atomic_load_n((cs2x_int32*)(place), __ATOMIC_ACQUIRE)
#define cs2x_volatile_read_64(place) __atomic_load_n((cs2x_int64*)(place), __ATOMIC_ACQUIRE)
#define cs2x_volatile_read_ref(place) __atomic_load_n((void**)(place), __ATOMIC_ACQUIRE)
#define cs2x_volatile_write_bool(place, value) __atomic_store_n((cs2x_bool*)(place), (cs2x_bool)(value), __ATOMIC_RELEASE)
#define cs2x_volatile_write_32(place, value) __atomic_store_n((cs2x_int32*)(place), (cs2x_int32)(value), __ATOMIC_RELEASE)
#define cs2x_volatile_write_64(place, value) __atomic_store_n((cs2x_int64*)(place), (cs2x_int64)(value), __ATOMIC_RELEASE)
#define cs2x_volatile_write_ref(place, value) __atomic_store_n((void**)(place), (void*)(value), __ATOMIC_RELEASE)

/*
 * A C# volatile field, which the emitter reads and writes through these two. The field itself
 * is declared without "volatile": these macros make each access what it must be, and "ref" of
 * the field, which C# allows, is then the address of an ordinary object (using an object that
 * is defined volatile through a plain pointer is undefined in C).
 * C# promises that a thread which reads the field sees everything
 * the writing thread stored before it wrote the field, and C's volatile does not: it keeps the
 * order of the volatile accesses among themselves and no more. With the plain accesses GCC
 * stores an ordinary variable after the volatile one that hands it to another thread, and keeps
 * an ordinary variable in a register across the volatile reads that wait for that thread.
 *
 * So the read is an acquire read and the write a release write, which is their meaning to the
 * processor, and an empty assembly statement that may use all memory stands between each and
 * the rest of the function, which is their meaning to the compiler: every store the program
 * made before the write is made before it, and nothing the program reads after the read is
 * read before it. On x86 and x64 each is one move, as before. The value of the write is the
 * value written. Both are extensions (a statement as an expression), which every mode of
 * these compilers has.
 */
#define CS2X_VOLATILE_READ(type, place) \
    __extension__ ({ type cs2x_read; __atomic_load((type*)&(place), &cs2x_read, __ATOMIC_ACQUIRE); \
                     __asm__ __volatile__("" : : : "memory"); cs2x_read; })
#define CS2X_VOLATILE_WRITE(type, place, value) \
    __extension__ ({ type cs2x_written; cs2x_written = (value); __asm__ __volatile__("" : : : "memory"); \
                     __atomic_store((type*)&(place), &cs2x_written, __ATOMIC_RELEASE); cs2x_written; })

#elif defined(__GNUC__) && (defined(__i386__) || defined(__x86_64__) || defined(__pnacl__))

/*
 * The compilers of the Native Client SDK, with the __sync built-in functions only (GCC:
 * "Legacy __sync Built-in Functions for Atomic Memory Access"). Each is a full barrier.
 *
 *   GCC before 4.7 (the SDK has 4.4) has no others. This part is for x86 and x64, which is
 *   all that compiler builds for. A processor of that kind keeps the order of the writes of
 *   a thread, so a read or a write of a volatile place is one move there, which is also
 *   what the __atomic functions above are on it.
 *
 *   The Clang of Portable Native Client makes calls of a library it does not have out of
 *   the __atomic functions. Its code is for no processor in particular, and a read or a
 *   write of a volatile place is the strongest there is in it: Portable Native Client makes
 *   each an atomic access in program order (Chromium: "PNaCl C/C++ Language Support",
 *   "Volatile Memory Accesses").
 */
#define cs2x_interlocked_increment_32(place) __sync_add_and_fetch((cs2x_int32*)(place), 1)
#define cs2x_interlocked_increment_64(place) __sync_add_and_fetch((cs2x_int64*)(place), 1)
#define cs2x_interlocked_decrement_32(place) __sync_sub_and_fetch((cs2x_int32*)(place), 1)
#define cs2x_interlocked_decrement_64(place) __sync_sub_and_fetch((cs2x_int64*)(place), 1)
#define cs2x_interlocked_add_32(place, value) __sync_add_and_fetch((cs2x_int32*)(place), (cs2x_int32)(value))
#define cs2x_interlocked_add_64(place, value) __sync_add_and_fetch((cs2x_int64*)(place), (cs2x_int64)(value))

/* With these compilers this is an exchange of any value, and a full barrier (GCC: "__sync_lock_test_and_set"). */
#define cs2x_interlocked_exchange_32(place, value) __sync_lock_test_and_set((cs2x_int32*)(place), (cs2x_int32)(value))
#define cs2x_interlocked_exchange_64(place, value) __sync_lock_test_and_set((cs2x_int64*)(place), (cs2x_int64)(value))
#define cs2x_interlocked_exchange_ref(place, value) __sync_lock_test_and_set((void**)(place), (void*)(value))
#define cs2x_interlocked_compare_exchange_32(place, value, comparand) \
    __sync_val_compare_and_swap((cs2x_int32*)(place), (cs2x_int32)(comparand), (cs2x_int32)(value))
#define cs2x_interlocked_compare_exchange_64(place, value, comparand) \
    __sync_val_compare_and_swap((cs2x_int64*)(place), (cs2x_int64)(comparand), (cs2x_int64)(value))
#define cs2x_interlocked_compare_exchange_ref(place, value, comparand) \
    __sync_val_compare_and_swap((void**)(place), (void*)(comparand), (void*)(value))
#define cs2x_memory_barrier() __sync_synchronize()

#define cs2x_volatile_read_bool(place) (*(cs2x_bool volatile*)(place))
#define cs2x_volatile_read_32(place) (*(cs2x_int32 volatile*)(place))
#define cs2x_volatile_read_ref(place) (*(void* volatile*)(place))
#define cs2x_volatile_write_bool(place, value) ((void)(*(cs2x_bool volatile*)(place) = (cs2x_bool)(value)))
#define cs2x_volatile_write_32(place, value) ((void)(*(cs2x_int32 volatile*)(place) = (cs2x_int32)(value)))
#define cs2x_volatile_write_ref(place, value) ((void)(*(void* volatile*)(place) = (void*)(value)))

#if defined(__x86_64__)
/* A 64-bit read or write is one instruction of a 64-bit processor. */
#define cs2x_interlocked_read_64(place) (*(cs2x_int64 volatile*)(place))
#define cs2x_volatile_read_64(place) (*(cs2x_int64 volatile*)(place))
#define cs2x_volatile_write_64(place, value) ((void)(*(cs2x_int64 volatile*)(place) = (cs2x_int64)(value)))
#else
/* It is two instructions here. Adding nothing reads the value in one step, and an exchange writes it in one. */
#define cs2x_interlocked_read_64(place) __sync_add_and_fetch((cs2x_int64*)(place), 0)
#define cs2x_volatile_read_64(place) cs2x_interlocked_read_64(place)
#define cs2x_volatile_write_64(place, value) ((void)cs2x_interlocked_exchange_64((place), (value)))
#endif

/*
 * A C# volatile field: see above. The read and the write are plain accesses, with the same
 * statement between them and the rest. Portable Native Client has no assembly, and makes a
 * full barrier of exactly this statement.
 */
#define CS2X_VOLATILE_READ(type, place) \
    __extension__ ({ type cs2x_read; cs2x_read = *(type volatile*)&(place); \
                     __asm__ __volatile__("" : : : "memory"); cs2x_read; })
#define CS2X_VOLATILE_WRITE(type, place, value) \
    __extension__ ({ type cs2x_written; cs2x_written = (value); __asm__ __volatile__("" : : : "memory"); \
                     *(type volatile*)&(place) = cs2x_written; cs2x_written; })

#elif defined(_MSC_VER)

long _InterlockedIncrement(long volatile* place);
long _InterlockedDecrement(long volatile* place);
long _InterlockedExchange(long volatile* place, long value);
long _InterlockedExchangeAdd(long volatile* place, long value);
long _InterlockedCompareExchange(long volatile* place, long value, long comparand);
__int64 _InterlockedCompareExchange64(__int64 volatile* place, __int64 value, __int64 comparand);
#pragma intrinsic(_InterlockedIncrement, _InterlockedDecrement, _InterlockedExchange, _InterlockedExchangeAdd)
#pragma intrinsic(_InterlockedCompareExchange, _InterlockedCompareExchange64)

#define cs2x_interlocked_increment_32(place) ((cs2x_int32)_InterlockedIncrement((long volatile*)(place)))
#define cs2x_interlocked_decrement_32(place) ((cs2x_int32)_InterlockedDecrement((long volatile*)(place)))
#define cs2x_interlocked_add_32(place, value) cs2x_atomic_add_32((cs2x_int32 volatile*)(place), (cs2x_int32)(value))
#define cs2x_interlocked_exchange_32(place, value) ((cs2x_int32)_InterlockedExchange((long volatile*)(place), (long)(value)))
#define cs2x_interlocked_compare_exchange_32(place, value, comparand) \
    ((cs2x_int32)_InterlockedCompareExchange((long volatile*)(place), (long)(value), (long)(comparand)))
#define cs2x_interlocked_compare_exchange_64(place, value, comparand) \
    ((cs2x_int64)_InterlockedCompareExchange64((__int64 volatile*)(place), (__int64)(value), (__int64)(comparand)))

/* The intrinsic returns the value from before the addition; Interlocked.Add returns the one after it. */
static __inline cs2x_int32 cs2x_atomic_add_32(cs2x_int32 volatile* place, cs2x_int32 value)
{
    return (cs2x_int32)((cs2x_uint32)_InterlockedExchangeAdd((long volatile*)place, (long)value) + (cs2x_uint32)value);
}

#if defined(_WIN64)

__int64 _InterlockedIncrement64(__int64 volatile* place);
__int64 _InterlockedDecrement64(__int64 volatile* place);
__int64 _InterlockedExchange64(__int64 volatile* place, __int64 value);
__int64 _InterlockedExchangeAdd64(__int64 volatile* place, __int64 value);
void* _InterlockedExchangePointer(void* volatile* place, void* value);
void* _InterlockedCompareExchangePointer(void* volatile* place, void* value, void* comparand);
#pragma intrinsic(_InterlockedIncrement64, _InterlockedDecrement64, _InterlockedExchange64, _InterlockedExchangeAdd64)
#pragma intrinsic(_InterlockedExchangePointer, _InterlockedCompareExchangePointer)

static __inline cs2x_int64 cs2x_atomic_add_64(cs2x_int64 volatile* place, cs2x_int64 value)
{
    return (cs2x_int64)((cs2x_uint64)_InterlockedExchangeAdd64((__int64 volatile*)place, (__int64)value) + (cs2x_uint64)value);
}

#define cs2x_interlocked_increment_64(place) ((cs2x_int64)_InterlockedIncrement64((__int64 volatile*)(place)))
#define cs2x_interlocked_decrement_64(place) ((cs2x_int64)_InterlockedDecrement64((__int64 volatile*)(place)))
#define cs2x_interlocked_add_64(place, value) cs2x_atomic_add_64((cs2x_int64 volatile*)(place), (cs2x_int64)(value))
#define cs2x_interlocked_exchange_64(place, value) ((cs2x_int64)_InterlockedExchange64((__int64 volatile*)(place), (__int64)(value)))
#define cs2x_interlocked_exchange_ref(place, value) _InterlockedExchangePointer((void* volatile*)(place), (void*)(value))
#define cs2x_interlocked_compare_exchange_ref(place, value, comparand) \
    _InterlockedCompareExchangePointer((void* volatile*)(place), (void*)(value), (void*)(comparand))
/* A 64-bit read is one instruction of a 64-bit processor. */
#define cs2x_interlocked_read_64(place) (*(cs2x_int64 volatile*)(place))
#define cs2x_volatile_read_64(place) (*(cs2x_int64 volatile*)(place))
#define cs2x_volatile_write_64(place, value) ((void)(*(cs2x_int64 volatile*)(place) = (cs2x_int64)(value)))

#else

/* 32-bit: a reference is 32 bits wide, and the 64-bit operations are loops (cs2x_threads_native.c). */
cs2x_int64 cs2x_atomic_add_64(cs2x_int64 volatile* place, cs2x_int64 value);
cs2x_int64 cs2x_atomic_exchange_64(cs2x_int64 volatile* place, cs2x_int64 value);

#define cs2x_interlocked_increment_64(place) cs2x_atomic_add_64((cs2x_int64 volatile*)(place), 1)
#define cs2x_interlocked_decrement_64(place) cs2x_atomic_add_64((cs2x_int64 volatile*)(place), -1)
#define cs2x_interlocked_add_64(place, value) cs2x_atomic_add_64((cs2x_int64 volatile*)(place), (cs2x_int64)(value))
#define cs2x_interlocked_exchange_64(place, value) cs2x_atomic_exchange_64((cs2x_int64 volatile*)(place), (cs2x_int64)(value))
#define cs2x_interlocked_exchange_ref(place, value) ((void*)_InterlockedExchange((long volatile*)(place), (long)(value)))
#define cs2x_interlocked_compare_exchange_ref(place, value, comparand) \
    ((void*)_InterlockedCompareExchange((long volatile*)(place), (long)(value), (long)(comparand)))
/* A 64-bit read is two instructions here; comparing with a value and writing that same value reads it in one. */
#define cs2x_interlocked_read_64(place) ((cs2x_int64)_InterlockedCompareExchange64((__int64 volatile*)(place), 0, 0))
#define cs2x_volatile_read_64(place) cs2x_interlocked_read_64(place)
#define cs2x_volatile_write_64(place, value) ((void)cs2x_atomic_exchange_64((cs2x_int64 volatile*)(place), (cs2x_int64)(value)))

#endif

void cs2x_memory_barrier(void);

/*
 * Visual C++ reads and writes a volatile place where the program says, and on a processor
 * that reorders (ARM) with the guarantees Volatile needs when the program is compiled with
 * /volatile:ms, which CS2X passes there (Microsoft: "/volatile (volatile Keyword
 * Interpretation)").
 */
#define cs2x_volatile_read_bool(place) (*(cs2x_bool volatile*)(place))
#define cs2x_volatile_read_32(place) (*(cs2x_int32 volatile*)(place))
#define cs2x_volatile_read_ref(place) (*(void* volatile*)(place))
#define cs2x_volatile_write_bool(place, value) ((void)(*(cs2x_bool volatile*)(place) = (cs2x_bool)(value)))
#define cs2x_volatile_write_32(place, value) ((void)(*(cs2x_int32 volatile*)(place) = (cs2x_int32)(value)))
#define cs2x_volatile_write_ref(place, value) ((void)(*(void* volatile*)(place) = (void*)(value)))

/* A C# volatile field (see the GCC and Clang part): Visual C++ gives a volatile place that meaning, as above. */
#define CS2X_VOLATILE_READ(type, place) (*(type volatile*)&(place))
#define CS2X_VOLATILE_WRITE(type, place, value) (*(type volatile*)&(place) = (value))

#else
#error "CS2X: real threads need atomic operations, and cs2x_threads.h has none for this compiler."
#endif

/*
 * The read and the write of "x = place += v", "x = ++place" and "x = place++" where another
 * thread can write the place, which the emitter writes as
 *
 *     CS2X_WRITE_ONCE(type, place, written = CS2X_READ_ONCE(type, place) + v);
 *
 * and uses "written" for the value. In C# the place is read once and written once, and the
 * value is the one that was written. A C compiler need not do that with ordinary accesses: it
 * may add to the place where it is and read the sum back for the value (Visual C++ 14.44
 * does), and the other thread's write then lies between the two. A volatile access is made
 * where the program says and once, so the sum stays in the local. C promises that for an
 * object that is declared volatile; for an access through a pointer to volatile, as here, it
 * is what Visual C++, GCC and Clang do and document, and with them the compilers of the
 * hosted platforms. A compiler that is added and does not needs its own definition of the
 * two macros. On every processor each is the one move an ordinary access is: nothing is
 * added for the processor, and the field is declared as it was. C89.
 */
#define CS2X_READ_ONCE(type, place) (*(type volatile*)&(place))
#define CS2X_WRITE_ONCE(type, place, value) (*(type volatile*)&(place) = (value))

#endif /* CS2X_THREADS_NATIVE */

/* ---- Natives used by CoreLib ([CS2X.Native] methods of System.Threading) ----------------------- */

void cs2x_thread_start(cs2x_thread* thread);
void cs2x_thread_join(cs2x_thread* thread);
cs2x_bool cs2x_thread_join_timeout(cs2x_thread* thread, cs2x_int32 milliseconds);
void cs2x_thread_sleep(cs2x_int32 milliseconds);
cs2x_bool cs2x_thread_yield(void);
cs2x_thread* cs2x_thread_current(void);

void cs2x_lock_enter(cs2x_lock* lock);
cs2x_bool cs2x_lock_try_enter(cs2x_lock* lock, cs2x_int32 milliseconds);
void cs2x_lock_exit(cs2x_lock* lock);
cs2x_bool cs2x_lock_is_held(cs2x_lock* lock);

void cs2x_monitor_enter(cs2x_object* object);
cs2x_bool cs2x_monitor_try_enter(cs2x_object* object, cs2x_int32 milliseconds);
void cs2x_monitor_exit(cs2x_object* object);
cs2x_bool cs2x_monitor_is_entered(cs2x_object* object);

/*
 * Monitor.Wait, Pulse and PulseAll. A thread that waits has left the lock of the object,
 * however often it had entered it, and is in the queue of the object's waiting threads; a
 * pulse takes the thread that has waited longest out of that queue (or all of them), and that
 * thread then enters the lock again like any thread that wants it, as often as before. A pulse
 * that finds no thread waiting is not kept. Wait returns 0 when its time (in milliseconds,
 * none when negative) passed before a pulse came.
 *
 * All three are for the thread that holds the lock. Called by another one they do nothing
 * (.NET: SynchronizationLockException, which the core library raises with argument checks).
 */
cs2x_bool cs2x_monitor_wait(cs2x_object* object, cs2x_int32 milliseconds);
void cs2x_monitor_pulse(cs2x_object* object);
void cs2x_monitor_pulse_all(cs2x_object* object);

/*
 * Events (ManualResetEvent, AutoResetEvent, ManualResetEventSlim). The state of an event is
 * one cs2x_int32 inside its object, 0 not set and 1 set, and the threads that wait for it are
 * found by the address of that field: an event has nothing of the operating system and no
 * queue of its own.
 *
 *   manual   Set lets every thread go on that waits at that moment, and the event stays set
 *            until Reset: a thread that comes later does not wait.
 *   auto     Set lets one thread go on, the one that has waited longest, and the event is not
 *            set afterwards. When no thread waits the event stays set for the first that
 *            comes; a second Set before that changes nothing.
 *
 * As with the events of Windows, a thread that Set has let go on goes on whatever happens to
 * the event afterwards. cs2x_event_wait returns 0 when its time (in milliseconds, none when
 * negative) passed first.
 */
void cs2x_event_set(cs2x_int32* state, cs2x_bool manual_reset);
void cs2x_event_reset(cs2x_int32* state);
cs2x_bool cs2x_event_wait(cs2x_int32* state, cs2x_bool manual_reset, cs2x_int32 milliseconds);

/*
 * The same exits in the form the frame of a "lock" statement needs (cs2x_using_frame.link.cleanup):
 * cs2x_throw calls them when an exception leaves the statement.
 */
void cs2x_lock_exit_cleanup(void* lock);
void cs2x_monitor_exit_cleanup(void* object);

/* ---- Garbage collector seam: stacks ------------------------------------------------------------ */

/*
 * What a collector that scans stacks has to be told when a program has more than one stack and
 * runs them one at a time. Implemented next to the collector's adapter (cs2x_gc_<name>_stacks.c)
 * and used by cs2x_threads.c only.
 */
#if defined(CS2X_THREADS_FIBERS)
/* The cold end of the stack the program started on. */
void* cs2x_gc_stack_base(void);
/* The stack that runs from now on has this cold end; the collector finds its hot end itself. */
void cs2x_gc_set_stack(void* base);
/* The collector calls scan whenever it looks for roots; scan passes it the other stacks with cs2x_gc_scan. */
void cs2x_gc_scan_other_stacks(void (*scan)(void));
/* Everything between low and high may be a reference. Only to be called from the scan function. */
void cs2x_gc_scan(void* low, void* high);
#endif

#endif /* CS2X_THREADS_H */

/*
 * cs2x_gc_boehm.c - BoehmGC (bdwgc) adapter for the CS2X garbage collector seam.
 *
 * This is the only file that includes <gc.h>. To plug in another collector, provide another
 * cs2x_gc_<name>.c that implements the same cs2x_gc_* functions and select it at build time.
 */
#include "cs2x_runtime.h"

#include <string.h>
#include <gc.h>

/*
 * A library (cs2x_library.h): the thread that runs the program is the one of the host that
 * calls CS2X_Main, which need not be the first thread of the process. Outside Windows BoehmGC
 * takes the stack of a program without threads of its own, and the stack of its first thread,
 * to be the stack the process started on. So CS2X_Main says where the stack of the program
 * begins, as it does for PortableGC: the address of a local variable of its own, above
 * everything the program holds. BoehmGC has a function for this (gc.h, GC_set_stackbottom:
 * "for setting GC_stackbottom value (the bottom of the primordial thread) before the collector
 * is initialized"). On Windows BoehmGC asks the system for the stack of the thread that
 * initializes it, which is that thread.
 */
#if defined(CS2X_LIBRARY) && !defined(_WIN32)
char* cs2x_gc_stack_cold = NULL;
#endif

#if defined(CS2X_HOST_THREADS) /* cs2x-feature: host-threads */
/* gc.h: GC_API void GC_CALL GC_allow_register_threads(void); see "Threads of a host" below. */
extern void GC_allow_register_threads(void);
#endif /* cs2x-feature */

void cs2x_gc_init(void)
{
#if defined(CS2X_LIBRARY) && !defined(_WIN32)
    if (cs2x_gc_stack_cold != NULL)
    {
        struct GC_stack_base base;
        memset(&base, 0, sizeof(base));
        base.mem_base = cs2x_gc_stack_cold;
        GC_set_stackbottom(NULL, &base);
    }
#endif
    GC_INIT();
#if defined(CS2X_HOST_THREADS) /* cs2x-feature: host-threads */
    GC_allow_register_threads();
#endif /* cs2x-feature */
}

void* cs2x_gc_alloc(size_t size)
{
    /* GC_MALLOC returns zeroed memory. */
    return GC_MALLOC(size);
}

void* cs2x_gc_alloc_atomic(size_t size)
{
    /* GC_MALLOC_ATOMIC does not clear the memory, and C# requires zeroed objects. */
    void* memory = GC_MALLOC_ATOMIC(size);
    if (memory != NULL) memset(memory, 0, size);
    return memory;
}

/*
 * The resize function of the collector (Array.Resize), which is GC_REALLOC. BoehmGC keeps the
 * object where it is while it fits the memory it has (GC_size) and at least half of that stays
 * in use; otherwise it allocates another one, copies and frees the old one at once, so nothing
 * may use a reference to the old object afterwards. An object that grows by less than its size
 * is taken to be one of many steps and gets half as much room again. What is new in the object
 * is zero: GC_REALLOC clears what an object gives up, but not what an atomic one gains.
 */
void* cs2x_gc_resize(void* object, size_t old_size, size_t size)
{
    void* result = object;
    if (size > GC_size(object))
    {
        size_t room = size;
        if (size - old_size < old_size && size <= (size_t)-1 - size / 2) room = size + size / 2;
        result = GC_REALLOC(object, room);
        if (result == NULL && room != size) result = GC_REALLOC(object, size);
        if (result == NULL) return NULL;
    }
    else if (size < old_size)
    {
        result = GC_REALLOC(object, size);
        if (result == NULL) return NULL;
    }
    if (size > old_size) memset((char*)result + old_size, 0, size - old_size);
    return result;
}

void cs2x_gc_collect(void)
{
    GC_gcollect();
}

cs2x_int64 cs2x_gc_heap_size(void)
{
    return (cs2x_int64)GC_get_heap_size();
}

cs2x_int32 cs2x_gc_collection_count(void)
{
    return (cs2x_int32)GC_get_gc_no();
}

#if defined(CS2X_HOST_THREADS) /* cs2x-feature: host-threads */
/* ---- Threads of a host (a library) -------------------------------------------------------------- */

/*
 * A library is called by threads the program did not start (cs2x_threads_native.c, "Threads
 * of a host"). BoehmGC has functions for such a thread (gc.h: "GC_register_my_thread",
 * "GC_unregister_my_thread"), and its rule for them is that a thread registered that way is
 * unregistered before it ends. Nothing tells the program that a thread of the host ends, so
 * the thread is registered for each call and unregistered when the call returns: while it
 * is back in the host BoehmGC does not know it, never stops it and never reads its stack,
 * and it may end whenever it likes. What the program keeps for the thread between two calls
 * (its Thread object, its [ThreadStatic] fields) is held by the list of threads of the
 * thread runtime, which is a variable of the program that BoehmGC reads.
 *
 * So a call from a thread of the host costs more here than with PortableGC, which keeps its
 * record of the thread: BoehmGC makes and drops one, with the thread's lists of free
 * objects, each time.
 *
 * The functions are declared by hand, as GC_beginthreadex and GC_pthread_create are in
 * cs2x_gc_boehm_threads.c: <gc.h> declares them only when GC_THREADS is defined, and then it
 * changes what the names of the thread functions of the system mean. Registering has to be
 * allowed first, by the thread that starts the collector (gc.h, "GC_allow_register_threads"):
 * cs2x_gc_init does.
 */
#include "cs2x_threads.h"

/* gc.h: GC_API int GC_CALL GC_register_my_thread(const struct GC_stack_base*); GC_API int GC_CALL GC_unregister_my_thread(void); */
extern int GC_register_my_thread(const struct GC_stack_base* base);
extern int GC_unregister_my_thread(void);

void cs2x_gc_host_enter(char* cold)
{
    struct GC_stack_base base;
    memset(&base, 0, sizeof(base));
    base.mem_base = cold;
    if (GC_register_my_thread(&base) != GC_SUCCESS) cs2x_fatal("a thread of the host could not enter the program: BoehmGC did not take it");
}

void cs2x_gc_host_leave(void)
{
    (void)GC_unregister_my_thread();
}

void cs2x_gc_host_detach(void)
{
}
#endif /* cs2x-feature */

/*
 * cs2x_gc_boehm.c - BoehmGC (bdwgc) adapter for the CS2X garbage collector seam.
 *
 * This is the only file that includes <gc.h>. To plug in another collector, provide another
 * cs2x_gc_<name>.c that implements the same cs2x_gc_* functions and select it at build time.
 */
#include "cs2x_runtime.h"

#include <string.h>
#include <gc.h>

void cs2x_gc_init(void)
{
    GC_INIT();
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

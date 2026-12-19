/*
 * cs2x_gc_none.c - the collector seam of the C emitter without a collector, for the Micro
 * runtime (CS2X.CoreLib.C.Micro).
 *
 * An object is memory of the C library: calloc where it is made, realloc where an array is
 * resized, and free where the program says so (GC.Free). Nothing watches an object, and nothing
 * is ever freed that the program did not free. This file is C89 and needs nothing of a
 * platform but its C library, so it is the same for a PC and for a small device.
 */
#include "cs2x_runtime.h"

#include <stdlib.h>
#include <string.h>

/* Objects that were allocated and not freed yet (GC.GetLiveObjectCount). */
static cs2x_int32 cs2x_gc_live = 0;

void cs2x_gc_init(void)
{
}

void* cs2x_gc_alloc(size_t size)
{
    void* memory = calloc(1, size != 0 ? size : 1);
    if (memory != NULL) cs2x_gc_live++;
    return memory;
}

/* There is no collector that could skip an object without references: the two are the same. */
void* cs2x_gc_alloc_atomic(size_t size)
{
    return cs2x_gc_alloc(size);
}

/*
 * Array.Resize. realloc keeps the array where it is when it can and moves it otherwise, and then
 * the old array is freed: only the reference that is returned is good to use. What is new in the
 * array is zero.
 */
void* cs2x_gc_resize(void* object, size_t old_size, size_t size)
{
    void* result = realloc(object, size != 0 ? size : 1);
    if (result == NULL) return NULL;
    if (size > old_size) memset((char*)result + old_size, 0, size - old_size);
    return result;
}

void cs2x_gc_free(void* object)
{
    if (object == NULL) return;
    cs2x_gc_live--;
    free(object);
}

cs2x_int32 cs2x_gc_live_objects(void)
{
    return cs2x_gc_live;
}

/* Nothing to collect, and no heap to measure. */
void cs2x_gc_collect(void)
{
}

cs2x_int64 cs2x_gc_heap_size(void)
{
    return 0;
}

cs2x_int32 cs2x_gc_collection_count(void)
{
    return 0;
}

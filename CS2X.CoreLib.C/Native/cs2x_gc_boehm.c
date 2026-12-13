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

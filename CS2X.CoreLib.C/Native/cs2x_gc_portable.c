/*
 * cs2x_gc_portable.c - PortableGC, the garbage collector of CS2X itself. C89.
 *
 * A mark and sweep collector that never moves an object and traces the heap exactly: it
 * follows the references of an object, which it knows from the object's type
 * (cs2x_type.references), and nothing else in it. There are no write barriers, no
 * generations and no compaction, so generated code stores a reference with a plain
 * assignment and an object keeps its address for as long as it lives.
 *
 * The heap
 *
 *   Memory comes from the system in segments, and a segment is divided into blocks of 4 KB.
 *   What the collector knows about a block is kept outside of it, at the start of the
 *   segment: a record (cs2x_gc_block) and one mark bit for every two pointers of the block
 *   (a "granule", the unit sizes are rounded to and the alignment of every object).
 *
 *   A small object (up to 2 KB) lives in a block that is cut into cells of one size, with
 *   other objects of its size class: every granule count up to 8, then four classes for each
 *   doubling of the size, so about a fifth of a cell is unused at most. Objects that hold no
 *   references have blocks of their own, which marking never reads. Free cells of a class
 *   are a list through their first word, and allocating is taking the first of the list.
 *   Every other word of a free cell is zero, so an allocation only has to clear that one.
 *   A larger object is a run of whole blocks.
 *
 * A collection
 *
 *   starts when the program has allocated as much as was in use after the last collection,
 *   and at least CS2X_GC_MIN_BYTES_ALLOCD bytes, which the platform sets on the
 *   compiler's command line (the generated C does not depend on it). So the heap is about
 *   twice what the program uses, and the work of collecting stays in proportion to what the
 *   program allocates.
 *
 *   Roots are the static fields of the program (cs2x_gc_static_roots), the variables the
 *   native runtime has registered (cs2x_gc_add_roots) and what the running code holds. The
 *   last is found in one of two ways. With register scanning the collector reads the
 *   registers (CS2X_HOLD_REGISTERS) and the stack, and every word that points into a cell keeps that
 *   cell: such a word may be anything, also an address inside an object, or a reference
 *   that is no longer in use. With CS2X_SHADOW_STACK the generated code keeps its
 *   references in frames the collector walks (cs2x_gc_portable.h), and no stack is read.
 *
 *   Marking sets the mark bit of every object reached and traces those that can hold
 *   references, with a stack of its own, so the depth of a data structure does not matter.
 *
 *   Sweeping is put off. After marking, the collector only looks at the mark bits: a run of
 *   blocks whose object is not marked is free again, a block of cells without a mark too,
 *   and a block with marked and unmarked cells is listed with its class. Such a block is
 *   swept when an allocation of that class needs cells: the unmarked cells are cleared and
 *   become the free list. Blocks nobody needs are never touched.
 *
 * What exact tracing relies on
 *
 *   A cell that marking traces starts with the type of its object. The first word of a cell
 *   that does not hold an object yet, or is free, is NULL or points into the heap, where no
 *   type is, and such a cell is not traced.
 *
 *   A reference in a traced object is the address of a cell that holds what the program
 *   stored there. A word from a stack is not known to be that. One case needs care: it may
 *   be a reference the program dropped long ago, to an object the last collection found
 *   unreachable in a block that has not been swept since. That object must not be traced,
 *   because what it refers to may have been freed and its memory given to something else.
 *   So the mark bits of the last collection are kept (every segment has two sets, used in
 *   turn), and a word from a stack that points to a cell of an unswept block which was not
 *   marked then is ignored. An unreachable object cannot become reachable again, so nothing
 *   is lost by that.
 *
 * More than one stack
 *
 *   A program that runs on one stack has no lock here and nothing else that only several
 *   stacks need. Where a program has several and runs one at a time, the collector is told
 *   about the ones that do not run (cs2x_gc_portable_stacks.c). Where they run at the same
 *   time (cs2x_gc_portable_threads.c), each has free lists of its own, so taking a cell
 *   needs no lock; getting more cells, large objects and collecting are under one lock, and
 *   the one that collects stops the others.
 *
 * The lines with a "feature" mark at their end are for the C emitter: a program gets this file without
 * the parts for what it does not have, and without those lines (CEmitter.WithoutFeatureParts).
 */
#include "cs2x_gc_portable.h"

#include <stddef.h>
#include <stdlib.h>
#include <string.h>

#if !defined(CS2X_GC_MIN_BYTES_ALLOCD)
/* The collector's own rule, for a platform that sets none: small, so that a small platform keeps a small heap. */
#define CS2X_GC_MIN_BYTES_ALLOCD 65536
#endif

#define CS2X_GC_BLOCK ((size_t)4096)
#define CS2X_GC_BLOCK_SHIFT 12
#define CS2X_GC_GRANULE (2 * sizeof(void*))
#define CS2X_GC_GRANULES (CS2X_GC_BLOCK / CS2X_GC_GRANULE) /* in a block */
#define CS2X_GC_MARK_WORDS (CS2X_GC_GRANULES / 32)          /* of a block */
#define CS2X_GC_SMALL_LIMIT ((size_t)2048)                  /* the largest cell */

/* What a block is (cs2x_gc_block.kind). The kinds marking traces are even. */
#define CS2X_GC_FREE 0         /* free, and all zero */
#define CS2X_GC_FREE_DIRTY 1   /* free */
#define CS2X_GC_SMALL 2        /* cells of one size class */
#define CS2X_GC_SMALL_ATOMIC 3
#define CS2X_GC_LARGE 4        /* the first block of an object of "run" blocks */
#define CS2X_GC_LARGE_ATOMIC 5
#define CS2X_GC_REST 7         /* a later block of such an object; its first is "run" blocks before */

/* How many references of an array marking takes at once, so that a large array does not fill its stack. */
#define CS2X_GC_ARRAY_STEP 256

typedef struct cs2x_gc_block {
    struct cs2x_gc_block* next; /* in the list of blocks that have free cells to sweep */
    cs2x_uint32 run;
    unsigned char kind;
    unsigned char size_class;
    unsigned char unswept;      /* has cells the last collection found unreachable and nothing has cleared */
    unsigned char segment;
} cs2x_gc_block;

#define CS2X_GC_MARK_SETS 2

typedef struct cs2x_gc_segment {
    char* base;                 /* the first block */
    size_t bytes;               /* of the blocks in use: committed * CS2X_GC_BLOCK */
    cs2x_gc_block* blocks;
    cs2x_uint32* marks;         /* CS2X_GC_MARK_WORDS for each block */
    cs2x_uint32* marks_before;  /* those of the collection before the last */
    size_t count;               /* blocks the segment has room for */
    size_t committed;           /* blocks that have been in use; the ones after them have no memory yet */
    size_t free_blocks;         /* free ones among them */
    size_t rover;               /* where the last search for free blocks ended */
    size_t no_run;              /* not 0: no run of this many free blocks was found since blocks were last freed */
} cs2x_gc_segment;

#define CS2X_GC_SEGMENT_LIMIT 128

static cs2x_gc_segment cs2x_gc_segments[CS2X_GC_SEGMENT_LIMIT];
static int cs2x_gc_segment_count = 0;
static cs2x_gc_segment* cs2x_gc_hit = &cs2x_gc_segments[0]; /* the segment the last address looked up was in */
static size_t cs2x_gc_low = 0;   /* every block is at or after this address */
static size_t cs2x_gc_span = 0;  /* and before cs2x_gc_low + cs2x_gc_span */
static size_t cs2x_gc_next_segment = 0; /* blocks the next segment is asked to have room for */

/* Size classes. */
static size_t cs2x_gc_class_size[CS2X_GC_CLASS_LIMIT];
static size_t cs2x_gc_class_cells[CS2X_GC_CLASS_LIMIT]; /* in a block */
static unsigned char cs2x_gc_class_of[CS2X_GC_SMALL_LIMIT / (2 * sizeof(void*)) + 1]; /* by size in granules, rounded up */
static int cs2x_gc_class_count = 0;

/* The blocks with cells to sweep, by atomic or not and size class, in the order of their addresses. */
static cs2x_gc_block* cs2x_gc_sweep_first[2][CS2X_GC_CLASS_LIMIT];
static cs2x_gc_block* cs2x_gc_sweep_last[2][CS2X_GC_CLASS_LIMIT];

#if defined(CS2X_THREADS_NATIVE) /* cs2x-feature: threads-native */
/*
 * Real threads. Every thread has free cells of its own (cs2x_gc_thread.free), which stay its
 * own across a collection: another thread may have been stopped while it took one. What is
 * not a thread's own is guarded by one lock, and the thread that collects stops the others
 * (cs2x_gc_portable_threads.c).
 */
#define CS2X_GC_FREE_CELLS (cs2x_gc_self->free)
#define CS2X_GC_DROP_FREE_CELLS() ((void)0)
#define CS2X_GC_LOCK() cs2x_gc_lock()
#define CS2X_GC_UNLOCK() cs2x_gc_unlock()
#define CS2X_GC_WORLD_STOP() cs2x_gc_world_stop()
#define CS2X_GC_WORLD_ROOTS() cs2x_gc_world_roots()
#define CS2X_GC_WORLD_START() cs2x_gc_world_start()
#define CS2X_GC_STACK_COLD (cs2x_gc_self->stack_cold)
#else /* cs2x-feature */
/* The free cells, by atomic or not and size class. */
static void** cs2x_gc_free[2][CS2X_GC_CLASS_LIMIT];
#define CS2X_GC_FREE_CELLS cs2x_gc_free
#define CS2X_GC_DROP_FREE_CELLS() memset(cs2x_gc_free, 0, sizeof(cs2x_gc_free))
#define CS2X_GC_LOCK() ((void)0)
#define CS2X_GC_UNLOCK() ((void)0)
#define CS2X_GC_WORLD_STOP() ((void)0)
#define CS2X_GC_WORLD_ROOTS() ((void)0)
#define CS2X_GC_WORLD_START() ((void)0)
#define CS2X_GC_STACK_COLD cs2x_gc_stack_cold
#endif /* cs2x-feature */

static size_t cs2x_gc_allocated = 0;                         /* bytes handed out since the last collection */
static size_t cs2x_gc_threshold = CS2X_GC_MIN_BYTES_ALLOCD;  /* a collection starts when that reaches this */
static size_t cs2x_gc_committed = 0;                         /* bytes of all blocks that have been in use */
static cs2x_int32 cs2x_gc_collections = 0;

/* Roots of the native runtime. */
typedef struct cs2x_gc_root {
    char* first;
    size_t count;
    size_t stride;
} cs2x_gc_root;

#define CS2X_GC_ROOT_LIMIT 32
static cs2x_gc_root cs2x_gc_roots[CS2X_GC_ROOT_LIMIT];
static int cs2x_gc_root_count = 0;

/* The stack of marking: objects that are marked and not traced yet. */
typedef struct cs2x_gc_entry {
    cs2x_object* object;
    size_t resume; /* an array: the element to go on with */
} cs2x_gc_entry;

static cs2x_gc_entry* cs2x_gc_stack = NULL;
static size_t cs2x_gc_stack_size = 0;
static size_t cs2x_gc_stack_top = 0;

const cs2x_uint32 cs2x_delegate_references[1] = { CS2X_REF_SLOT(offsetof(cs2x_delegate, target), 0) };

char* cs2x_gc_stack_cold = NULL;
void (*cs2x_gc_other_stacks)(void) = 0;

#if defined(CS2X_SHADOW_STACK) /* cs2x-feature: shadow-stack */
CS2X_GC_PER_THREAD cs2x_shadow_frame* cs2x_shadow_top = NULL;
#else /* cs2x-feature */
#endif /* cs2x-feature */

/* ---- Memory of the system -------------------------------------------------------------------- */

/*
 * cs2x_gc_os_reserve   room for a segment: addresses, zero when first used
 * cs2x_gc_os_commit    memory for a part of it; returns 0 when the system has none
 * cs2x_gc_os_alloc     memory for the collector itself, which must not come from malloc where
 *                      the collector stops other code of the program: that may be inside malloc
 * cs2x_gc_os_free      gives that back
 */
#if defined(_WIN32)

/*
 * Windows (Microsoft: "VirtualAlloc", "VirtualFree", "VirtualQuery"; all of them are in
 * Windows XP). Declared by hand, because <windows.h> is not C89. A reserved range costs
 * address space only, so segments are large and get their memory as the heap grows.
 */
extern void* __stdcall VirtualAlloc(void* address, size_t size, unsigned long type, unsigned long protection);
extern int __stdcall VirtualFree(void* address, size_t size, unsigned long type);
extern size_t __stdcall VirtualQuery(const void* address, void* information, size_t length);

#define CS2X_GC_MEM_COMMIT 0x1000ul
#define CS2X_GC_MEM_RESERVE 0x2000ul
#define CS2X_GC_MEM_RELEASE 0x8000ul
#define CS2X_GC_PAGE_READWRITE 0x04ul

/* Blocks of the first segment (64 MB of addresses, 16 MB in a 32-bit program) and of one step of growth (256 KB). */
#define CS2X_GC_FIRST_SEGMENT (sizeof(void*) >= 8 ? (size_t)16384 : (size_t)4096)
#define CS2X_GC_COMMIT_STEP ((size_t)64)

static void* cs2x_gc_os_reserve(size_t size)
{
    return VirtualAlloc(NULL, size, CS2X_GC_MEM_RESERVE, CS2X_GC_PAGE_READWRITE);
}

static int cs2x_gc_os_commit(void* address, size_t size)
{
    return VirtualAlloc(address, size, CS2X_GC_MEM_COMMIT, CS2X_GC_PAGE_READWRITE) != NULL;
}

static void* cs2x_gc_os_alloc(size_t size)
{
    return VirtualAlloc(NULL, size, CS2X_GC_MEM_RESERVE | CS2X_GC_MEM_COMMIT, CS2X_GC_PAGE_READWRITE);
}

static void cs2x_gc_os_free(void* memory)
{
    (void)VirtualFree(memory, 0, CS2X_GC_MEM_RELEASE);
}

/* MEMORY_BASIC_INFORMATION. */
typedef struct cs2x_gc_memory_information {
    void* base_address;
    void* allocation_base;
    unsigned long allocation_protect;
    size_t region_size;
    unsigned long state;
    unsigned long protect;
    unsigned long type;
} cs2x_gc_memory_information;

/*
 * The cold end of the stack this runs on: the memory of a stack that is in use is one range
 * up to that end, and the system tells where the range of an address ends.
 */
char* cs2x_gc_find_stack_cold(void)
{
    cs2x_gc_memory_information information;
    volatile char here = 0;
    if (VirtualQuery((const void*)&here, &information, sizeof(information)) == 0)
    {
        cs2x_fatal("the garbage collector cannot find the stack of a thread");
    }
    return (char*)information.base_address + information.region_size;
}


#elif defined(CS2X_LINUX) || defined(CS2X_MACOS)

/*
 * Linux (The Linux man-pages project: "mmap(2)", "munmap(2)"). As on Windows a range of
 * addresses costs nothing until it is used: a page gets its memory, zeroed, when it is first
 * written. So segments are large and are mapped whole, and there is nothing left to do when
 * a part of one comes into use. MAP_NORESERVE: the system does not set swap space aside for
 * the whole range in advance.
 *
 * The collector's own memory comes from mmap as well, never from malloc: a thread that is
 * stopped for a collection may be inside malloc (cs2x_gc_portable_threads.c).
 *
 * macOS has the same calls and the same rule (Apple: "mmap(2)" in the manual pages of
 * macOS; MAP_ANONYMOUS is its MAP_ANON, and MAP_NORESERVE is accepted and changes nothing
 * there, where no swap space is ever set aside in advance).
 */
#include <sys/mman.h>

/* Blocks of the first segment (64 MB of addresses, 16 MB in a 32-bit program) and of one step of growth (256 KB). */
#define CS2X_GC_FIRST_SEGMENT (sizeof(void*) >= 8 ? (size_t)16384 : (size_t)4096)
#define CS2X_GC_COMMIT_STEP ((size_t)64)

/* What cs2x_gc_os_alloc keeps in front of the memory it hands out: its size, which giving it back needs. */
#define CS2X_GC_OS_HEADER (2 * sizeof(size_t))

static void* cs2x_gc_os_reserve(size_t size)
{
    void* memory = mmap(NULL, size, PROT_READ | PROT_WRITE, MAP_PRIVATE | MAP_ANONYMOUS | MAP_NORESERVE, -1, 0);
    return memory == MAP_FAILED ? NULL : memory;
}

static int cs2x_gc_os_commit(void* address, size_t size)
{
    (void)address;
    (void)size;
    return 1;
}

static void* cs2x_gc_os_alloc(size_t size)
{
    size_t* memory;
    if (size > (size_t)-1 - CS2X_GC_OS_HEADER) return NULL;
    memory = (size_t*)mmap(NULL, size + CS2X_GC_OS_HEADER, PROT_READ | PROT_WRITE, MAP_PRIVATE | MAP_ANONYMOUS, -1, 0);
    if (memory == (size_t*)MAP_FAILED) return NULL;
    memory[0] = size + CS2X_GC_OS_HEADER;
    return (char*)memory + CS2X_GC_OS_HEADER;
}

static void cs2x_gc_os_free(void* memory)
{
    size_t* start = (size_t*)((char*)memory - CS2X_GC_OS_HEADER);
    (void)munmap(start, start[0]);
}

#if !defined(CS2X_SHADOW_STACK)
/*
 * The stack and the registers are read as on Windows. Nothing every Linux has tells where a
 * stack ends, so the program's main has said it before anything else ran
 * (CEmitter.WriteHooksAndMain, CPlatformSettings.MarksStackInMain), and a thread the
 * program starts says it for its own stack (cs2x_gc_portable_threads.c). A program for
 * macOS does the same.
 */
char* cs2x_gc_find_stack_cold(void)
{
    if (cs2x_gc_stack_cold == NULL) cs2x_fatal("the garbage collector was not told where the stack of the program ends");
    return cs2x_gc_stack_cold;
}
#endif

#else

/*
 * Any other platform, with the standard library only: a segment is one calloc, has all its
 * memory from the start, and segments begin small.
 */
#define CS2X_GC_FIRST_SEGMENT ((size_t)16)
#define CS2X_GC_COMMIT_STEP ((size_t)16)

static void* cs2x_gc_os_reserve(size_t size)
{
    char* memory = (char*)calloc(1, size + CS2X_GC_BLOCK);
    if (memory == NULL) return NULL;
    return memory + (CS2X_GC_BLOCK - ((size_t)memory & (CS2X_GC_BLOCK - 1))) % CS2X_GC_BLOCK;
}

static int cs2x_gc_os_commit(void* address, size_t size)
{
    (void)address;
    (void)size;
    return 1;
}

static void* cs2x_gc_os_alloc(size_t size)
{
    return malloc(size);
}

static void cs2x_gc_os_free(void* memory)
{
    free(memory);
}

#if !defined(CS2X_SHADOW_STACK)
#if defined(__native_client__)
/*
 * Native Client and Portable Native Client. A program there is machine code with one stack
 * that grows down and registers like any other (a Portable Native Client program once its
 * host has translated it), so the collector reads them as it does on Windows: setjmp stores
 * the registers a function must preserve, and a call has stored the others. The stack is
 * read word by word, and a word is 4 bytes there, also where a register has 8: two
 * references that the compiler keeps in one register are both seen.
 *
 * Nothing tells where a stack ends, so the program's main has said it before anything else
 * ran (CEmitter.WriteHooksAndMain, CPlatformSettings.MarksStackInMain).
 *
 * WebAssembly and asm.js are not here: a function there keeps its local variables where no
 * code can read them. Binaryen has a pass that stores them in memory before each call
 * ("spill-pointers"), but only those that are one pointer wide: two references that the
 * compiler copies as one 64-bit value stay invisible, and the collector frees what they
 * refer to. Those platforms have a shadow stack (CPlatformSettings.HasStackScan).
 */
char* cs2x_gc_find_stack_cold(void)
{
    if (cs2x_gc_stack_cold == NULL) cs2x_fatal("the garbage collector was not told where the stack of the program ends");
    return cs2x_gc_stack_cold;
}
#else
#error "CS2X: PortableGC cannot read the registers and stacks of this platform. The emitter builds a program for such a platform with a shadow stack (CS2X_SHADOW_STACK)."
#endif
#endif

#endif

/* ---- Segments and blocks --------------------------------------------------------------------- */

static size_t cs2x_gc_round(size_t size)
{
    return (size + (CS2X_GC_BLOCK - 1)) & ~(CS2X_GC_BLOCK - 1);
}

/* A new segment with room for at least "blocks" blocks, or NULL. */
static cs2x_gc_segment* cs2x_gc_new_segment(size_t blocks)
{
    cs2x_gc_segment* segment;
    size_t want = cs2x_gc_next_segment;
    size_t records = 0;
    size_t marks = 0;
    char* memory = NULL;
    size_t low;
    size_t high;

    if (cs2x_gc_segment_count == CS2X_GC_SEGMENT_LIMIT) return NULL;
    if (blocks > ((size_t)-1 / CS2X_GC_BLOCK) / 2) return NULL;
    if (want < blocks) want = blocks;
    for (;;)
    {
        if (want <= ((size_t)-1 / CS2X_GC_BLOCK) / 2)
        {
            records = cs2x_gc_round(want * sizeof(cs2x_gc_block));
            marks = cs2x_gc_round(want * CS2X_GC_MARK_WORDS * sizeof(cs2x_uint32));
            memory = (char*)cs2x_gc_os_reserve(records + CS2X_GC_MARK_SETS * marks + want * CS2X_GC_BLOCK);
            if (memory != NULL) break;
        }
        if (want == blocks) return NULL;
        want /= 2;
        if (want < blocks) want = blocks;
    }

    /* Each segment is asked to be as large as all before it: a heap of any size is a few segments. */
    cs2x_gc_next_segment = want * 2;

    segment = &cs2x_gc_segments[cs2x_gc_segment_count++];
    segment->blocks = (cs2x_gc_block*)memory;
    segment->marks = (cs2x_uint32*)(memory + records);
    segment->marks_before = CS2X_GC_MARK_SETS > 1 ? (cs2x_uint32*)(memory + records + marks) : segment->marks;
    segment->base = memory + records + CS2X_GC_MARK_SETS * marks;
    segment->bytes = 0;
    segment->count = want;
    segment->committed = 0;
    segment->free_blocks = 0;
    segment->rover = 0;
    segment->no_run = 0;

    low = (size_t)segment->base;
    high = low + want * CS2X_GC_BLOCK;
    if (cs2x_gc_span == 0)
    {
        cs2x_gc_low = low;
        cs2x_gc_span = high - low;
    }
    else
    {
        size_t end = cs2x_gc_low + cs2x_gc_span;
        if (low < cs2x_gc_low) cs2x_gc_low = low;
        if (high > end) end = high;
        cs2x_gc_span = end - cs2x_gc_low;
    }
    return segment;
}

/* Memory for the blocks up to "committed" and for what the collector keeps about them. */
static int cs2x_gc_commit(cs2x_gc_segment* segment, size_t committed)
{
    size_t from = segment->committed;
    size_t count = committed - from;
    if (!cs2x_gc_os_commit(segment->blocks + from, count * sizeof(cs2x_gc_block))) return 0;
    if (!cs2x_gc_os_commit(segment->marks + from * CS2X_GC_MARK_WORDS, count * CS2X_GC_MARK_WORDS * sizeof(cs2x_uint32))) return 0;
    if (CS2X_GC_MARK_SETS > 1
        && !cs2x_gc_os_commit(segment->marks_before + from * CS2X_GC_MARK_WORDS, count * CS2X_GC_MARK_WORDS * sizeof(cs2x_uint32)))
    {
        return 0;
    }
    if (!cs2x_gc_os_commit(segment->base + from * CS2X_GC_BLOCK, count * CS2X_GC_BLOCK)) return 0;
    segment->committed = committed;
    segment->bytes = committed * CS2X_GC_BLOCK;
    segment->free_blocks += count;
    cs2x_gc_committed += count * CS2X_GC_BLOCK;
    return 1;
}

/* A run of "count" free blocks among those the segment has had in use: sets its first block. Returns 0 when there is none. */
static int cs2x_gc_search(cs2x_gc_segment* segment, size_t count, size_t* first)
{
    size_t limit = segment->committed;
    size_t from;
    int pass;
    if (segment->free_blocks < count) return 0;
    if (segment->no_run != 0 && count >= segment->no_run) return 0;

    from = segment->rover < limit ? segment->rover : 0;
    for (pass = 0; pass < 2; pass++)
    {
        size_t index = pass == 0 ? from : 0;
        size_t end = pass == 0 ? limit : (from + count - 1 < limit ? from + count - 1 : limit);
        size_t run = 0;
        while (index < end)
        {
            unsigned kind = segment->blocks[index].kind;
            if (kind <= CS2X_GC_FREE_DIRTY)
            {
                index++;
                if (++run == count)
                {
                    *first = index - count;
                    segment->rover = index;
                    return 1;
                }
            }
            else
            {
                run = 0;
                index += kind == CS2X_GC_LARGE || kind == CS2X_GC_LARGE_ATOMIC ? segment->blocks[index].run : 1;
            }
        }
    }
    if (segment->no_run == 0 || count < segment->no_run) segment->no_run = count;
    return 0;
}

/* The same at the end of what the segment has had in use, with blocks it has not had yet. */
static int cs2x_gc_extend(cs2x_gc_segment* segment, size_t count, size_t* first)
{
    size_t tail = 0;
    size_t need;
    size_t step;
    while (tail < count && tail < segment->committed && segment->blocks[segment->committed - tail - 1].kind <= CS2X_GC_FREE_DIRTY) tail++;
    need = count - tail;
    if (need > segment->count - segment->committed) return 0;

    *first = segment->committed - tail;
    if (need > 0)
    {
        step = need > CS2X_GC_COMMIT_STEP ? need : CS2X_GC_COMMIT_STEP;
        if (step > segment->count - segment->committed) step = segment->count - segment->committed;
        if (!cs2x_gc_commit(segment, segment->committed + step))
        {
            if (step == need || !cs2x_gc_commit(segment, segment->committed + need)) return 0;
        }
    }
    segment->rover = *first + count;
    return 1;
}

/*
 * Takes "count" blocks in a row out of the free ones: blocks that were in use before come
 * first, so the heap only grows when it has to. Returns the first, with its segment, or
 * NULL when the system has no memory. The blocks are zero afterwards.
 */
static char* cs2x_gc_take_blocks(size_t count, cs2x_gc_segment** in, size_t* at)
{
    cs2x_gc_segment* segment = NULL;
    size_t first = 0;
    size_t index;
    char* memory;
    int found = 0;
    int i;

    for (i = 0; i < cs2x_gc_segment_count && !found; i++)
    {
        segment = &cs2x_gc_segments[i];
        found = cs2x_gc_search(segment, count, &first);
    }
    for (i = 0; i < cs2x_gc_segment_count && !found; i++)
    {
        segment = &cs2x_gc_segments[i];
        found = cs2x_gc_extend(segment, count, &first);
    }
    if (!found)
    {
        segment = cs2x_gc_new_segment(count);
        if (segment == NULL || !cs2x_gc_extend(segment, count, &first)) return NULL;
    }

    memory = segment->base + first * CS2X_GC_BLOCK;
    for (index = first; index < first + count; index++)
    {
        if (segment->blocks[index].kind == CS2X_GC_FREE_DIRTY) memset(segment->base + index * CS2X_GC_BLOCK, 0, CS2X_GC_BLOCK);
    }
    segment->free_blocks -= count;
    *in = segment;
    *at = first;
    return memory;
}

/* The segment an address is in, when it is in a block that has been in use. */
static cs2x_gc_segment* cs2x_gc_find(size_t address)
{
    cs2x_gc_segment* segment = cs2x_gc_hit;
    int i;
    if (address - (size_t)segment->base < segment->bytes) return segment;
    for (i = 0; i < cs2x_gc_segment_count; i++)
    {
        segment = &cs2x_gc_segments[i];
        if (address - (size_t)segment->base < segment->bytes)
        {
            cs2x_gc_hit = segment;
            return segment;
        }
    }
    return NULL;
}

/* ---- Marking --------------------------------------------------------------------------------- */

static void cs2x_gc_out_of_memory(void)
{
    CS2X_GC_WORLD_START();
    cs2x_fatal("out of memory: the garbage collector has none for its own work");
}

static void cs2x_gc_push(cs2x_object* object, size_t resume)
{
    if (cs2x_gc_stack_top == cs2x_gc_stack_size)
    {
        size_t size = cs2x_gc_stack_size == 0 ? 4096 : cs2x_gc_stack_size * 2;
        cs2x_gc_entry* stack = (cs2x_gc_entry*)cs2x_gc_os_alloc(size * sizeof(cs2x_gc_entry));
        if (stack == NULL) cs2x_gc_out_of_memory();
        if (cs2x_gc_stack != NULL)
        {
            memcpy(stack, cs2x_gc_stack, cs2x_gc_stack_top * sizeof(cs2x_gc_entry));
            cs2x_gc_os_free(cs2x_gc_stack);
        }
        cs2x_gc_stack = stack;
        cs2x_gc_stack_size = size;
    }
    cs2x_gc_stack[cs2x_gc_stack_top].object = object;
    cs2x_gc_stack[cs2x_gc_stack_top].resume = resume;
    cs2x_gc_stack_top++;
}

/* A reference from the heap or from a root that is known to be one: NULL, outside of the heap, or the address of a cell. */
static void cs2x_gc_mark(void* reference)
{
    size_t address = (size_t)reference;
    cs2x_gc_segment* segment;
    size_t offset;
    size_t index;
    size_t granule;
    cs2x_uint32* word;
    cs2x_uint32 bit;
    if (address - cs2x_gc_low >= cs2x_gc_span) return;
    segment = cs2x_gc_hit;
    if (address - (size_t)segment->base >= segment->bytes)
    {
        segment = cs2x_gc_find(address);
        if (segment == NULL) return;
    }
    offset = address - (size_t)segment->base;
    index = offset >> CS2X_GC_BLOCK_SHIFT;
    granule = (offset & (CS2X_GC_BLOCK - 1)) / CS2X_GC_GRANULE;
    word = segment->marks + index * CS2X_GC_MARK_WORDS + (granule >> 5);
    bit = (cs2x_uint32)1 << (granule & 31);
    if ((*word & bit) != 0) return;
    *word |= bit;
    if ((segment->blocks[index].kind & 1) == 0) cs2x_gc_push((cs2x_object*)reference, 0);
}

/* Any word: when it points into a cell, at its start or anywhere inside, the cell is kept. */
static void cs2x_gc_mark_inside(void* pointer)
{
    size_t address = (size_t)pointer;
    cs2x_gc_segment* segment;
    cs2x_gc_block* block;
    size_t offset;
    size_t index;
    size_t granule = 0;
    cs2x_uint32* word;
    cs2x_uint32 bit;
    if (address - cs2x_gc_low >= cs2x_gc_span) return;
    segment = cs2x_gc_find(address);
    if (segment == NULL) return;
    offset = address - (size_t)segment->base;
    index = offset >> CS2X_GC_BLOCK_SHIFT;
    block = &segment->blocks[index];
    switch (block->kind)
    {
        case CS2X_GC_SMALL:
        case CS2X_GC_SMALL_ATOMIC:
        {
            size_t size = cs2x_gc_class_size[block->size_class];
            size_t cell = (offset & (CS2X_GC_BLOCK - 1)) / size;
            if (cell >= cs2x_gc_class_cells[block->size_class]) return;
            granule = cell * size / CS2X_GC_GRANULE;
#if CS2X_GC_MARK_SETS > 1
            /* Unreachable at the last collection and not cleared since: see "What exact tracing relies on". */
            if (block->unswept
                && (segment->marks_before[index * CS2X_GC_MARK_WORDS + (granule >> 5)] & ((cs2x_uint32)1 << (granule & 31))) == 0)
            {
                return;
            }
#endif
            offset = index * CS2X_GC_BLOCK + cell * size;
            break;
        }
        case CS2X_GC_REST:
            index -= block->run;
            block = &segment->blocks[index];
            offset = index * CS2X_GC_BLOCK;
            break;
        case CS2X_GC_LARGE:
        case CS2X_GC_LARGE_ATOMIC:
            offset = index * CS2X_GC_BLOCK;
            break;
        default:
            return;
    }
    word = segment->marks + index * CS2X_GC_MARK_WORDS + (granule >> 5);
    bit = (cs2x_uint32)1 << (granule & 31);
    if ((*word & bit) != 0) return;
    *word |= bit;
    if ((block->kind & 1) == 0) cs2x_gc_push((cs2x_object*)(segment->base + offset), 0);
}

void cs2x_gc_mark_object(void* object)
{
    cs2x_gc_mark(object);
}

#if defined(CS2X_THREADS_NATIVE) /* cs2x-feature: threads-native */
void cs2x_gc_keep_free_cells(cs2x_gc_thread* thread)
{
    int atomic;
    int size_class;
    for (atomic = 0; atomic < 2; atomic++)
    {
        for (size_class = 0; size_class < cs2x_gc_class_count; size_class++)
        {
            void** cell;
            for (cell = thread->free[atomic][size_class]; cell != NULL; cell = (void**)*cell)
            {
                /* Marked and not traced: a free cell refers to nothing. Its segment is known, for it was allocated from. */
                cs2x_gc_segment* segment = cs2x_gc_find((size_t)cell);
                size_t offset = (size_t)cell - (size_t)segment->base;
                size_t granule = (offset & (CS2X_GC_BLOCK - 1)) / CS2X_GC_GRANULE;
                segment->marks[(offset >> CS2X_GC_BLOCK_SHIFT) * CS2X_GC_MARK_WORDS + (granule >> 5)] |= (cs2x_uint32)1 << (granule & 31);
            }
        }
    }
}

#else /* cs2x-feature */
#endif /* cs2x-feature */

void cs2x_gc_mark_words(void* low, void* high)
{
    void** word = (void**)low;
    while ((char*)(word + 1) <= (char*)high)
    {
        cs2x_gc_mark_inside(*word);
        word++;
    }
}

/* The references among "count" pointer-sized slots, by a table as in cs2x_type.references. */
static void cs2x_gc_mark_slots(void** slots, const cs2x_uint32* references, size_t count)
{
    size_t first;
    for (first = 0; first < count; first += 32)
    {
        cs2x_uint32 bits = *references++;
        void** slot = slots + first;
        while (bits != 0)
        {
            if ((bits & 1) != 0) cs2x_gc_mark(*slot);
            bits >>= 1;
            slot++;
        }
    }
}

/* Marks what a marked object refers to. */
static void cs2x_gc_trace(cs2x_object* object, size_t resume)
{
    const cs2x_type* type = object->type;

    /* Not an object (yet): see "What exact tracing relies on". */
    if (type == NULL || ((size_t)type - cs2x_gc_low < cs2x_gc_span && cs2x_gc_find((size_t)type) != NULL)) return;

    switch (type->flags & CS2X_TYPE_KIND_MASK)
    {
        case CS2X_TYPE_CLASS:
            if (type->references != NULL) cs2x_gc_mark_slots((void**)object, type->references, type->size / sizeof(void*));
            break;
        default:
        {
            cs2x_int32 length = ((cs2x_array*)object)->length;
            size_t count = length > 0 ? (size_t)length : 0;
            char* data = (char*)object + type->data_offset;
            if (type->references == NULL)
            {
                void** slots = (void**)data;
                size_t end = count;
                size_t i;
                if (end - resume > CS2X_GC_ARRAY_STEP)
                {
                    end = resume + CS2X_GC_ARRAY_STEP;
                    cs2x_gc_push(object, end);
                }
                for (i = resume; i < end; i++) cs2x_gc_mark(slots[i]);
            }
            else
            {
                size_t slots = type->size / sizeof(void*);
                size_t step = slots >= CS2X_GC_ARRAY_STEP || slots == 0 ? 1 : CS2X_GC_ARRAY_STEP / slots;
                size_t end = count;
                size_t i;
                if (end - resume > step)
                {
                    end = resume + step;
                    cs2x_gc_push(object, end);
                }
                for (i = resume; i < end; i++) cs2x_gc_mark_slots((void**)(data + i * type->size), type->references, slots);
            }
            break;
        }
    }
}

static void cs2x_gc_drain(void)
{
    while (cs2x_gc_stack_top > 0)
    {
        cs2x_gc_entry entry = cs2x_gc_stack[--cs2x_gc_stack_top];
        cs2x_gc_trace(entry.object, entry.resume);
    }
}

void cs2x_gc_add_roots(void* first, size_t count, size_t stride)
{
    cs2x_gc_root* root;
    if (cs2x_gc_root_count == CS2X_GC_ROOT_LIMIT) cs2x_fatal("the garbage collector has no room for another root of the runtime");
    root = &cs2x_gc_roots[cs2x_gc_root_count++];
    root->first = (char*)first;
    root->count = count;
    root->stride = stride;
}

#if defined(CS2X_SHADOW_STACK) /* cs2x-feature: shadow-stack */

void cs2x_gc_scan_shadow(cs2x_shadow_frame* top)
{
    cs2x_shadow_frame* frame;
    for (frame = top; frame != NULL; frame = frame->previous)
    {
        void** slot = (void**)(frame + 1);
        size_t count = frame->count;
        while (count-- > 0) cs2x_gc_mark_inside(*slot++);
    }
}

#else /* cs2x-feature */
#endif /* cs2x-feature */

/* ---- A collection ---------------------------------------------------------------------------- */

static unsigned cs2x_gc_count_bits(cs2x_uint32 bits)
{
    bits = bits - ((bits >> 1) & 0x55555555ul);
    bits = (bits & 0x33333333ul) + ((bits >> 2) & 0x33333333ul);
    bits = (bits + (bits >> 4)) & 0x0F0F0F0Ful;
    return (unsigned)((bits * 0x01010101ul) >> 24) & 0xFFu;
}

/* Before marking: nothing is marked, and no cell is free until a block is swept again. */
static void cs2x_gc_begin(void)
{
    int i;
    CS2X_GC_DROP_FREE_CELLS();
    memset(cs2x_gc_sweep_first, 0, sizeof(cs2x_gc_sweep_first));
    memset(cs2x_gc_sweep_last, 0, sizeof(cs2x_gc_sweep_last));
    for (i = 0; i < cs2x_gc_segment_count; i++)
    {
        cs2x_gc_segment* segment = &cs2x_gc_segments[i];
        cs2x_uint32* marks = segment->marks_before;
        segment->marks_before = segment->marks;
        segment->marks = marks;
        memset(marks, 0, segment->committed * CS2X_GC_MARK_WORDS * sizeof(cs2x_uint32));
    }
}

/* After marking: what is free again, and which blocks have cells to sweep. */
static void cs2x_gc_end(void)
{
    size_t live = 0;
    int i;
    for (i = 0; i < cs2x_gc_segment_count; i++)
    {
        cs2x_gc_segment* segment = &cs2x_gc_segments[i];
        size_t index = 0;
        segment->no_run = 0;
        while (index < segment->committed)
        {
            cs2x_gc_block* block = &segment->blocks[index];
            const cs2x_uint32* marks = segment->marks + index * CS2X_GC_MARK_WORDS;
            switch (block->kind)
            {
                case CS2X_GC_SMALL:
                case CS2X_GC_SMALL_ATOMIC:
                {
                    unsigned count = 0;
                    unsigned word;
                    for (word = 0; word < CS2X_GC_MARK_WORDS; word++)
                    {
                        if (marks[word] != 0) count += cs2x_gc_count_bits(marks[word]);
                    }
                    if (count == 0)
                    {
                        block->kind = CS2X_GC_FREE_DIRTY;
                        segment->free_blocks++;
                    }
                    else
                    {
                        live += count * cs2x_gc_class_size[block->size_class];
                        if (count < cs2x_gc_class_cells[block->size_class])
                        {
                            int atomic = block->kind & 1;
                            block->unswept = 1;
                            block->next = NULL;
                            if (cs2x_gc_sweep_last[atomic][block->size_class] != NULL) cs2x_gc_sweep_last[atomic][block->size_class]->next = block;
                            else cs2x_gc_sweep_first[atomic][block->size_class] = block;
                            cs2x_gc_sweep_last[atomic][block->size_class] = block;
                        }
                        else
                        {
                            block->unswept = 0;
                        }
                    }
                    index++;
                    break;
                }
                case CS2X_GC_LARGE:
                case CS2X_GC_LARGE_ATOMIC:
                {
                    size_t run = block->run;
                    if ((marks[0] & 1) != 0)
                    {
                        live += run * CS2X_GC_BLOCK;
                    }
                    else
                    {
                        size_t end = index + run;
                        size_t each;
                        for (each = index; each < end; each++) segment->blocks[each].kind = CS2X_GC_FREE_DIRTY;
                        segment->free_blocks += run;
                    }
                    index += run;
                    break;
                }
                default:
                    index++;
                    break;
            }
        }
    }
    cs2x_gc_allocated = 0;
    cs2x_gc_threshold = live > CS2X_GC_MIN_BYTES_ALLOCD ? live : CS2X_GC_MIN_BYTES_ALLOCD;
    cs2x_gc_collections++;
}

static void cs2x_gc_mark_roots(void)
{
    void** const* place;
    int i;
    for (place = cs2x_gc_static_roots; *place != NULL; place++) cs2x_gc_mark(**place);
    for (i = 0; i < cs2x_gc_root_count; i++)
    {
        const cs2x_gc_root* root = &cs2x_gc_roots[i];
        size_t each;
        for (each = 0; each < root->count; each++) cs2x_gc_mark(*(void**)(root->first + each * root->stride));
    }
}

/*
 * A collection. "registers" is where the caller has put the registers a function must
 * preserve (NULL with a shadow stack), which is in its frame: taking it here keeps it there
 * until this returns, and this function's own frame lies below it.
 */
static void cs2x_gc_run(void* registers)
{
    (void)registers;
    CS2X_GC_WORLD_STOP();
    cs2x_gc_begin();
    cs2x_gc_mark_roots();
#if defined(CS2X_SHADOW_STACK) /* cs2x-feature: shadow-stack */
    cs2x_gc_scan_shadow(cs2x_shadow_top);
#else /* cs2x-feature */
    {
        /* The stack that runs, from here to its cold end: the caller's frame, with the registers, and everything before it. */
        volatile char here = 0;
        cs2x_gc_mark_words((void*)((size_t)&here & ~(sizeof(void*) - 1)), CS2X_GC_STACK_COLD);
    }
#endif /* cs2x-feature */
    if (cs2x_gc_other_stacks != 0) cs2x_gc_other_stacks();
    CS2X_GC_WORLD_ROOTS();
    cs2x_gc_drain();
    cs2x_gc_end();
    CS2X_GC_WORLD_START();
}

/* Called through a pointer, so that it is a real call: the compiler cannot move the frame of cs2x_gc_run into its caller's. */
static void (* volatile cs2x_gc_run_call)(void*) = cs2x_gc_run;

/* Where the heap is guarded by a lock, the caller holds it. */
CS2X_HOLDS_REGISTERS static void cs2x_gc_collect_now(void)
{
#if defined(CS2X_SHADOW_STACK) /* cs2x-feature: shadow-stack */
    cs2x_gc_run_call(NULL);
#else /* cs2x-feature */
    /* The registers a function must preserve, which may hold references of the callers, go into this frame (cs2x_runtime.h). */
    cs2x_registers registers;
    CS2X_HOLD_REGISTERS(registers);
    cs2x_gc_run_call((void*)registers);
#endif /* cs2x-feature */
}

#if defined(CS2X_GC_STRESS)
/*
 * For testing the collector and the code that shows it references (CEmitterOptions.CollectorStress):
 * with CS2X_GC_STRESS=n every n-th allocation collects first, and what the collection finds
 * unreachable is overwritten at once with words that are no addresses. A reference the
 * collector was not shown then fails where it is used, in every run, and not much later or
 * never. The distance grows by one allocation with every 16 collections, so that a program
 * that allocates millions of objects still ends. The caller holds the lock of the heap.
 */
static size_t cs2x_gc_stress_count = 0;
static size_t cs2x_gc_stress_done = 0;

static void cs2x_gc_stress(void)
{
    int i;
    if (++cs2x_gc_stress_count < (size_t)(CS2X_GC_STRESS) + cs2x_gc_stress_done / 16) return;
    cs2x_gc_stress_count = 0;
    cs2x_gc_stress_done++;
    cs2x_gc_collect_now();
    for (i = 0; i < cs2x_gc_segment_count; i++)
    {
        cs2x_gc_segment* segment = &cs2x_gc_segments[i];
        size_t index;
        for (index = 0; index < segment->committed; index++)
        {
            cs2x_gc_block* block = &segment->blocks[index];
            char* memory = segment->base + index * CS2X_GC_BLOCK;
            if (block->kind == CS2X_GC_FREE_DIRTY)
            {
                memset(memory, 0xDD, CS2X_GC_BLOCK);
            }
            else if ((block->kind == CS2X_GC_SMALL || block->kind == CS2X_GC_SMALL_ATOMIC) && block->unswept)
            {
                const cs2x_uint32* marks = segment->marks + index * CS2X_GC_MARK_WORDS;
                size_t size = cs2x_gc_class_size[block->size_class];
                size_t granules = size / CS2X_GC_GRANULE;
                size_t cell = cs2x_gc_class_cells[block->size_class];
                while (cell-- > 0)
                {
                    size_t granule = cell * granules;
                    if ((marks[granule >> 5] & ((cs2x_uint32)1 << (granule & 31))) == 0) memset(memory + cell * size, 0xDD, size);
                }
            }
        }
    }
}
#endif

/* ---- Allocation ------------------------------------------------------------------------------ */

/* Clears the unmarked cells of a block and returns them as a list, in the order of their addresses. */
static void** cs2x_gc_sweep(cs2x_gc_block* block, size_t* bytes)
{
    cs2x_gc_segment* segment = &cs2x_gc_segments[block->segment];
    size_t index = (size_t)(block - segment->blocks);
    const cs2x_uint32* marks = segment->marks + index * CS2X_GC_MARK_WORDS;
    char* memory = segment->base + index * CS2X_GC_BLOCK;
    size_t size = cs2x_gc_class_size[block->size_class];
    size_t granules = size / CS2X_GC_GRANULE;
    size_t words = size / sizeof(void*);
    size_t cell = cs2x_gc_class_cells[block->size_class];
    size_t count = 0;
    void** list = NULL;
    while (cell-- > 0)
    {
        size_t granule = cell * granules;
        if ((marks[granule >> 5] & ((cs2x_uint32)1 << (granule & 31))) == 0)
        {
            void** place = (void**)(memory + cell * size);
            size_t word;
            place[0] = (void*)list;
            for (word = 1; word < words; word++) place[word] = NULL;
            list = place;
            count++;
        }
    }
    block->unswept = 0;
    *bytes = count * size;
    return list;
}

/* More free cells of a class: from a block with unmarked cells, or else a new block. NULL when there is no memory. */
static void** cs2x_gc_refill(int atomic, unsigned size_class)
{
    cs2x_gc_block* block;
    void** list = NULL;
    size_t bytes = 0;
    int collected = 0;

    if (cs2x_gc_allocated >= cs2x_gc_threshold)
    {
        cs2x_gc_collect_now();
        collected = 1;
    }
    for (;;)
    {
        block = cs2x_gc_sweep_first[atomic][size_class];
        if (block != NULL)
        {
            cs2x_gc_sweep_first[atomic][size_class] = block->next;
            if (block->next == NULL) cs2x_gc_sweep_last[atomic][size_class] = NULL;
            list = cs2x_gc_sweep(block, &bytes);
        }
        else
        {
            cs2x_gc_segment* segment;
            size_t index;
            char* memory = cs2x_gc_take_blocks(1, &segment, &index);
            if (memory != NULL)
            {
                size_t size = cs2x_gc_class_size[size_class];
                size_t cell = cs2x_gc_class_cells[size_class];
                block = &segment->blocks[index];
                block->kind = (unsigned char)(CS2X_GC_SMALL + atomic);
                block->size_class = (unsigned char)size_class;
                block->unswept = 0;
                block->segment = (unsigned char)(segment - cs2x_gc_segments);
                bytes = cell * size;
                while (cell-- > 0)
                {
                    void** place = (void**)(memory + cell * size);
                    *place = (void*)list;
                    list = place;
                }
            }
        }
        if (list != NULL || collected) break;

        /* The system has no memory: what a collection frees may do. */
        cs2x_gc_collect_now();
        collected = 1;
    }
    cs2x_gc_allocated += bytes;
    return list;
}

static void* cs2x_gc_allocate_large(size_t size, int atomic)
{
    cs2x_gc_segment* segment;
    size_t index;
    size_t count;
    size_t each;
    char* memory;
    int collected = 0;
    if (size > (size_t)-1 - CS2X_GC_BLOCK) return NULL;
    count = (size + (CS2X_GC_BLOCK - 1)) >> CS2X_GC_BLOCK_SHIFT;

    CS2X_GC_LOCK();
    if (cs2x_gc_allocated >= cs2x_gc_threshold)
    {
        cs2x_gc_collect_now();
        collected = 1;
    }
    memory = cs2x_gc_take_blocks(count, &segment, &index);
    if (memory == NULL && !collected)
    {
        cs2x_gc_collect_now();
        memory = cs2x_gc_take_blocks(count, &segment, &index);
    }
    if (memory != NULL)
    {
        segment->blocks[index].kind = (unsigned char)(CS2X_GC_LARGE + atomic);
        segment->blocks[index].run = (cs2x_uint32)count;
        for (each = 1; each < count; each++)
        {
            segment->blocks[index + each].kind = CS2X_GC_REST;
            segment->blocks[index + each].run = (cs2x_uint32)each;
        }
        cs2x_gc_allocated += count * CS2X_GC_BLOCK;
    }
    CS2X_GC_UNLOCK();
    return memory;
}

static void* cs2x_gc_allocate(size_t size, int atomic)
{
    void*** lists;
    void** cell;
    unsigned size_class;
#if defined(CS2X_GC_STRESS)
    CS2X_GC_LOCK();
    cs2x_gc_stress();
    CS2X_GC_UNLOCK();
#endif
    if (size > CS2X_GC_SMALL_LIMIT) return cs2x_gc_allocate_large(size, atomic);

    size_class = cs2x_gc_class_of[(size + (CS2X_GC_GRANULE - 1)) / CS2X_GC_GRANULE];
    lists = CS2X_GC_FREE_CELLS[atomic];
    cell = lists[size_class];
    if (cell == NULL)
    {
        /* The new cells are in the list before the lock is given up: from then on a collection keeps them by that list. */
        CS2X_GC_LOCK();
        cell = cs2x_gc_refill(atomic, size_class);
        lists[size_class] = cell;
        CS2X_GC_UNLOCK();
        if (cell == NULL) return NULL;
    }
    lists[size_class] = (void**)*cell;
    *cell = NULL;
    return cell;
}

/* ---- The collector seam (cs2x_runtime.h) ------------------------------------------------------ */

void cs2x_gc_init(void)
{
    size_t granules;
    size_t size = 0;
    size_t step = CS2X_GC_GRANULE;
    int count = 0;
    int in_step = 0;

    /* Every granule count up to 8, then four classes for each doubling up to 1 KB, then a third and a half of a block. */
    while (size < 1024)
    {
        size += step;
        cs2x_gc_class_size[count++] = size;
        if (size == 8 * CS2X_GC_GRANULE || (size > 8 * CS2X_GC_GRANULE && ++in_step == 4))
        {
            in_step = 0;
            step *= 2;
        }
    }
    cs2x_gc_class_size[count++] = (CS2X_GC_BLOCK / 3) & ~(CS2X_GC_GRANULE - 1);
    cs2x_gc_class_size[count++] = CS2X_GC_SMALL_LIMIT;
    cs2x_gc_class_count = count;

    count = 0;
    for (granules = 0; granules <= CS2X_GC_SMALL_LIMIT / CS2X_GC_GRANULE; granules++)
    {
        while (cs2x_gc_class_size[count] < granules * CS2X_GC_GRANULE) count++;
        cs2x_gc_class_of[granules] = (unsigned char)count;
    }
    for (count = 0; count < cs2x_gc_class_count; count++) cs2x_gc_class_cells[count] = CS2X_GC_BLOCK / cs2x_gc_class_size[count];

    cs2x_gc_next_segment = CS2X_GC_FIRST_SEGMENT;
#if defined(CS2X_SHADOW_STACK) /* cs2x-feature: shadow-stack */
#else /* cs2x-feature */
    cs2x_gc_stack_cold = cs2x_gc_find_stack_cold();
#endif /* cs2x-feature */
#if defined(CS2X_THREADS_NATIVE) /* cs2x-feature: threads-native */
    cs2x_gc_threads_init();
#if !defined(CS2X_SHADOW_STACK)
    cs2x_gc_main_thread.stack_cold = cs2x_gc_stack_cold;
#endif
#else /* cs2x-feature */
#endif /* cs2x-feature */
}

void* cs2x_gc_alloc(size_t size)
{
    return cs2x_gc_allocate(size, 0);
}

void* cs2x_gc_alloc_atomic(size_t size)
{
    return cs2x_gc_allocate(size, 1);
}

/*
 * Takes the free blocks behind a large object into it, so that it has "want" blocks: those the
 * segment has had in use and, at its end, blocks it has not had yet. Returns 0 when a block
 * behind it is in use or the segment ends. The caller holds the lock of the heap.
 */
static int cs2x_gc_grow_run(cs2x_gc_segment* segment, size_t index, size_t want)
{
    cs2x_gc_block* first = &segment->blocks[index];
    size_t run = first->run;
    size_t end = index + want;
    size_t each;
    if (want > segment->count - index) return 0;
    for (each = index + run; each < end && each < segment->committed; each++)
    {
        if (segment->blocks[each].kind > CS2X_GC_FREE_DIRTY) return 0;
    }
    if (end > segment->committed)
    {
        size_t need = end - segment->committed;
        size_t step = need > CS2X_GC_COMMIT_STEP ? need : CS2X_GC_COMMIT_STEP;
        if (step > segment->count - segment->committed) step = segment->count - segment->committed;
        if (!cs2x_gc_commit(segment, segment->committed + step))
        {
            if (step == need || !cs2x_gc_commit(segment, segment->committed + need)) return 0;
        }
    }
    for (each = index + run; each < end; each++)
    {
        if (segment->blocks[each].kind == CS2X_GC_FREE_DIRTY) memset(segment->base + each * CS2X_GC_BLOCK, 0, CS2X_GC_BLOCK);
        segment->blocks[each].kind = CS2X_GC_REST;
        segment->blocks[each].run = (cs2x_uint32)(each - index);
    }
    segment->free_blocks -= want - run;
    first->run = (cs2x_uint32)want;
    cs2x_gc_allocated += (want - run) * CS2X_GC_BLOCK;
    return 1;
}

/*
 * The resize function of the collector (Array.Resize): the object with room for "size" bytes,
 * of which the first "old_size" are in use. It is the same object wherever that can be:
 *
 *   - a cell has the size of its class, so an object grows in it up to that size, and stays
 *     in it while at least half of the cell is in use (always, in a cell of 8 granules or less);
 *   - an object of whole blocks takes the free blocks behind it when it grows, and gives the
 *     blocks it no longer reaches back when it shrinks.
 *
 * Otherwise the object moves: a new one is allocated, what the old one held is copied, and the
 * old one is left to the next collection, so a reference something else still has to it stays
 * valid (and sees an object nothing writes to any more). An object that grows by less than its
 * size is taken to be one of many steps and gets half as much room again, which the following
 * steps grow into without a copy. What is new in the object is zero. NULL when there is no memory.
 */
void* cs2x_gc_resize(void* object, size_t old_size, size_t size)
{
    cs2x_gc_segment* segment;
    size_t capacity = 0;
    size_t room;
    int atomic = 0;
    int stays = 0;
    void* moved;

    CS2X_GC_LOCK();
    segment = cs2x_gc_find((size_t)object);
    if (segment != NULL)
    {
        size_t index = ((size_t)object - (size_t)segment->base) >> CS2X_GC_BLOCK_SHIFT;
        cs2x_gc_block* block = &segment->blocks[index];
        atomic = block->kind & 1;
        if (block->kind == CS2X_GC_SMALL || block->kind == CS2X_GC_SMALL_ATOMIC)
        {
            capacity = cs2x_gc_class_size[block->size_class];
            stays = size <= capacity && (size >= old_size || size >= capacity / 2 || capacity <= 8 * CS2X_GC_GRANULE);
        }
        else if (size > CS2X_GC_SMALL_LIMIT && size <= (size_t)-1 - CS2X_GC_BLOCK)
        {
            size_t run = block->run;
            size_t want = (size + (CS2X_GC_BLOCK - 1)) >> CS2X_GC_BLOCK_SHIFT;
            if (want < run)
            {
                size_t each;
                for (each = index + want; each < index + run; each++) segment->blocks[each].kind = CS2X_GC_FREE_DIRTY;
                segment->free_blocks += run - want;
                segment->no_run = 0;
                block->run = (cs2x_uint32)want;
                stays = 1;
            }
            else
            {
                stays = want == run || cs2x_gc_grow_run(segment, index, want);
            }
        }
    }
    CS2X_GC_UNLOCK();

    if (stays)
    {
        if (size > old_size) memset((char*)object + old_size, 0, size - old_size);
        return object;
    }

    room = size;
    if (size > old_size && size - old_size < old_size && size <= (size_t)-1 - size / 2) room = size + size / 2;
    moved = cs2x_gc_allocate(room, atomic);
    if (moved == NULL && room != size) moved = cs2x_gc_allocate(size, atomic);
    if (moved == NULL) return NULL;
    memcpy(moved, object, old_size < size ? old_size : size);
    return moved;
}

void cs2x_gc_collect(void)
{
    CS2X_GC_LOCK();
    cs2x_gc_collect_now();
    CS2X_GC_UNLOCK();
}

cs2x_int64 cs2x_gc_heap_size(void)
{
    return (cs2x_int64)cs2x_gc_committed;
}

cs2x_int32 cs2x_gc_collection_count(void)
{
    return cs2x_gc_collections;
}

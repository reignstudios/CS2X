/*
 * cs2x_llvm_jit.c: the program a build with --llvm-jit starts with.
 *
 * Such a build is not compiled to machine code where it is built. Clang writes the whole program
 * as LLVM IR (bitcode, <program>.bc), and this file becomes <program>.exe next to it, with the
 * LLVM library of that Clang (LLVM-C.dll). When the program is started, this code
 *
 *   1. reads the bitcode and looks in the cache of the machine for the machine code made of it
 *      for this processor;
 *   2. without it, compiles the bitcode for the processor it runs on (the optimizer of LLVM with
 *      the instructions this processor has, then the code generator) and stores the object file
 *      in the cache;
 *   3. links that object file in memory, and calls main.
 *
 * It knows nothing of CS2X: no runtime, no collector, no thread model. The program is the C a
 * build without the option compiles, unchanged, so three things the linker and the loader of
 * Windows do for a program are done here for code that is no image of the system:
 *
 *   C library      The program calls the C library of Windows (ucrtbase.dll), which every Windows
 *                  from 10 on has. This launcher has its own, linked into it, and shares nothing
 *                  with the program but the process.
 *   Unwind tables  longjmp of that library unwinds the stack frame by frame, so the system has to
 *                  know the frames of the compiled code: its table (.pdata) is registered.
 *   Thread locals  The compiled code reads a thread-local variable at an offset of the block that
 *                  the system gives each thread for an image. This launcher has such a block and
 *                  nothing in it but a reserve, and lends it to the program: the program's
 *                  variables start at offset 0 of it, and their first values are copied into the
 *                  block of every thread when it starts.
 *
 * The same source is the tool that joins the bitcode of several C files into one (CS2X_JIT_LINK),
 * which a multi-file build runs once where the program is built.
 *
 * LLVM's C API is declared here by hand: the Clang of Visual Studio comes with the library and
 * without its headers. The declarations are those of llvm-c of LLVM 22.
 *
 * Windows x64 only, so far.
 */
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <stdint.h>
#include <wchar.h>
#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <shlobj.h>

/* ---- llvm-c ----------------------------------------------------------------------------- */

typedef int LLVMBool;
typedef struct LLVMOpaqueContext* LLVMContextRef;
typedef struct LLVMOpaqueModule* LLVMModuleRef;
typedef struct LLVMOpaqueMemoryBuffer* LLVMMemoryBufferRef;
typedef struct LLVMOpaqueValue* LLVMValueRef;
typedef struct LLVMOpaqueType* LLVMTypeRef;
typedef struct LLVMOpaqueAttributeRef* LLVMAttributeRef;
typedef struct LLVMOpaqueError* LLVMErrorRef;
typedef struct LLVMTarget* LLVMTargetRef;
typedef struct LLVMOpaqueTargetMachine* LLVMTargetMachineRef;
typedef struct LLVMOpaquePassBuilderOptions* LLVMPassBuilderOptionsRef;
typedef struct LLVMOrcOpaqueLLJITBuilder* LLVMOrcLLJITBuilderRef;
typedef struct LLVMOrcOpaqueLLJIT* LLVMOrcLLJITRef;
typedef struct LLVMOrcOpaqueExecutionSession* LLVMOrcExecutionSessionRef;
typedef struct LLVMOrcOpaqueJITDylib* LLVMOrcJITDylibRef;
typedef struct LLVMOrcOpaqueObjectLayer* LLVMOrcObjectLayerRef;
typedef struct LLVMOrcOpaqueSymbolStringPoolEntry* LLVMOrcSymbolStringPoolEntryRef;
typedef struct LLVMOrcOpaqueMaterializationUnit* LLVMOrcMaterializationUnitRef;
typedef struct LLVMOrcOpaqueDefinitionGenerator* LLVMOrcDefinitionGeneratorRef;
typedef struct LLVMOrcOpaqueJITTargetMachineBuilder* LLVMOrcJITTargetMachineBuilderRef;
typedef uint64_t LLVMOrcExecutorAddress;

typedef enum { LLVMCodeGenLevelNone, LLVMCodeGenLevelLess, LLVMCodeGenLevelDefault, LLVMCodeGenLevelAggressive } LLVMCodeGenOptLevel;
typedef enum { LLVMRelocDefault, LLVMRelocStatic, LLVMRelocPIC } LLVMRelocMode;
typedef enum { LLVMCodeModelDefault, LLVMCodeModelJITDefault, LLVMCodeModelTiny, LLVMCodeModelSmall } LLVMCodeModel;
typedef enum { LLVMAssemblyFile, LLVMObjectFile } LLVMCodeGenFileType;

typedef struct { uint8_t GenericFlags; uint8_t TargetFlags; } LLVMJITSymbolFlags;
typedef struct { LLVMOrcExecutorAddress Address; LLVMJITSymbolFlags Flags; } LLVMJITEvaluatedSymbol;
typedef struct { LLVMOrcSymbolStringPoolEntryRef Name; LLVMJITEvaluatedSymbol Sym; } LLVMOrcCSymbolMapPair;
#define LLVMJITSymbolGenericFlagsExported 1
#define LLVMJITSymbolGenericFlagsCallable 4

typedef LLVMOrcObjectLayerRef (*LLVMOrcLLJITBuilderObjectLinkingLayerCreatorFunction)(void* Ctx, LLVMOrcExecutionSessionRef ES, const char* Triple);
typedef void* (*LLVMMemoryManagerCreateContextCallback)(void* CtxCtx);
typedef void (*LLVMMemoryManagerNotifyTerminatingCallback)(void* CtxCtx);
typedef uint8_t* (*LLVMMemoryManagerAllocateCodeSectionCallback)(void* Opaque, uintptr_t Size, unsigned Alignment, unsigned SectionID, const char* SectionName);
typedef uint8_t* (*LLVMMemoryManagerAllocateDataSectionCallback)(void* Opaque, uintptr_t Size, unsigned Alignment, unsigned SectionID, const char* SectionName, LLVMBool IsReadOnly);
typedef LLVMBool (*LLVMMemoryManagerFinalizeMemoryCallback)(void* Opaque, char** ErrMsg);
typedef void (*LLVMMemoryManagerDestroyCallback)(void* Opaque);

LLVMContextRef LLVMContextCreate(void);
void LLVMGetVersion(unsigned* Major, unsigned* Minor, unsigned* Patch);
void LLVMDisposeMessage(char* Message);
LLVMMemoryBufferRef LLVMCreateMemoryBufferWithMemoryRangeCopy(const char* InputData, size_t InputDataLength, const char* BufferName);
const char* LLVMGetBufferStart(LLVMMemoryBufferRef MemBuf);
size_t LLVMGetBufferSize(LLVMMemoryBufferRef MemBuf);
void LLVMDisposeMemoryBuffer(LLVMMemoryBufferRef MemBuf);
LLVMBool LLVMParseBitcodeInContext2(LLVMContextRef ContextRef, LLVMMemoryBufferRef MemBuf, LLVMModuleRef* OutModule);
int LLVMWriteBitcodeToFile(LLVMModuleRef M, const char* Path);
LLVMBool LLVMLinkModules2(LLVMModuleRef Dest, LLVMModuleRef Src);
const char* LLVMGetTarget(LLVMModuleRef M);
LLVMValueRef LLVMGetFirstFunction(LLVMModuleRef M);
LLVMValueRef LLVMGetNextFunction(LLVMValueRef Fn);
unsigned LLVMCountBasicBlocks(LLVMValueRef Fn);
LLVMValueRef LLVMGetFirstGlobal(LLVMModuleRef M);
LLVMValueRef LLVMGetNextGlobal(LLVMValueRef GlobalVar);
LLVMBool LLVMIsThreadLocal(LLVMValueRef GlobalVar);
LLVMAttributeRef LLVMCreateStringAttribute(LLVMContextRef C, const char* K, unsigned KLength, const char* V, unsigned VLength);
void LLVMAddAttributeAtIndex(LLVMValueRef F, unsigned Idx, LLVMAttributeRef A);
void LLVMRemoveStringAttributeAtIndex(LLVMValueRef F, unsigned Idx, const char* K, unsigned KLen);
LLVMTypeRef LLVMInt32TypeInContext(LLVMContextRef C);
LLVMValueRef LLVMConstInt(LLVMTypeRef IntTy, unsigned long long N, LLVMBool SignExtend);
LLVMValueRef LLVMAddGlobal(LLVMModuleRef M, LLVMTypeRef Ty, const char* Name);
LLVMValueRef LLVMGetNamedGlobal(LLVMModuleRef M, const char* Name);
LLVMTypeRef LLVMInt8TypeInContext(LLVMContextRef C);
void LLVMSetInitializer(LLVMValueRef GlobalVar, LLVMValueRef ConstantVal);

void LLVMInitializeX86TargetInfo(void);
void LLVMInitializeX86Target(void);
void LLVMInitializeX86TargetMC(void);
void LLVMInitializeX86AsmPrinter(void);
void LLVMInitializeX86AsmParser(void);
LLVMBool LLVMGetTargetFromTriple(const char* Triple, LLVMTargetRef* T, char** ErrorMessage);
LLVMTargetMachineRef LLVMCreateTargetMachine(LLVMTargetRef T, const char* Triple, const char* CPU, const char* Features, LLVMCodeGenOptLevel Level, LLVMRelocMode Reloc, LLVMCodeModel CodeModel);
LLVMBool LLVMTargetMachineEmitToMemoryBuffer(LLVMTargetMachineRef T, LLVMModuleRef M, LLVMCodeGenFileType codegen, char** ErrorMessage, LLVMMemoryBufferRef* OutMemBuf);
char* LLVMGetHostCPUName(void);
char* LLVMGetHostCPUFeatures(void);
LLVMErrorRef LLVMRunPasses(LLVMModuleRef M, const char* Passes, LLVMTargetMachineRef TM, LLVMPassBuilderOptionsRef Options);
LLVMPassBuilderOptionsRef LLVMCreatePassBuilderOptions(void);
void LLVMDisposePassBuilderOptions(LLVMPassBuilderOptionsRef Options);
char* LLVMGetErrorMessage(LLVMErrorRef Err);
void LLVMDisposeErrorMessage(char* ErrMsg);

LLVMOrcLLJITBuilderRef LLVMOrcCreateLLJITBuilder(void);
void LLVMOrcLLJITBuilderSetObjectLinkingLayerCreator(LLVMOrcLLJITBuilderRef Builder, LLVMOrcLLJITBuilderObjectLinkingLayerCreatorFunction F, void* Ctx);
LLVMErrorRef LLVMOrcCreateLLJIT(LLVMOrcLLJITRef* Result, LLVMOrcLLJITBuilderRef Builder);
LLVMOrcExecutionSessionRef LLVMOrcLLJITGetExecutionSession(LLVMOrcLLJITRef J);
LLVMOrcJITDylibRef LLVMOrcLLJITGetMainJITDylib(LLVMOrcLLJITRef J);
char LLVMOrcLLJITGetGlobalPrefix(LLVMOrcLLJITRef J);
LLVMOrcSymbolStringPoolEntryRef LLVMOrcLLJITMangleAndIntern(LLVMOrcLLJITRef J, const char* UnmangledName);
LLVMErrorRef LLVMOrcLLJITAddObjectFile(LLVMOrcLLJITRef J, LLVMOrcJITDylibRef JD, LLVMMemoryBufferRef ObjBuffer);
LLVMErrorRef LLVMOrcLLJITLookup(LLVMOrcLLJITRef J, LLVMOrcExecutorAddress* Result, const char* Name);
LLVMOrcMaterializationUnitRef LLVMOrcAbsoluteSymbols(LLVMOrcCSymbolMapPair* Syms, size_t NumPairs);
LLVMErrorRef LLVMOrcJITDylibDefine(LLVMOrcJITDylibRef JD, LLVMOrcMaterializationUnitRef MU);
void LLVMOrcJITDylibAddGenerator(LLVMOrcJITDylibRef JD, LLVMOrcDefinitionGeneratorRef DG);
LLVMErrorRef LLVMOrcCreateDynamicLibrarySearchGeneratorForPath(LLVMOrcDefinitionGeneratorRef* Result, const char* FileName, char GlobalPrefix, void* Filter, void* FilterCtx);
LLVMOrcObjectLayerRef LLVMOrcCreateRTDyldObjectLinkingLayerWithMCJITMemoryManagerLikeCallbacks(
    LLVMOrcExecutionSessionRef ES, void* CreateContextCtx,
    LLVMMemoryManagerCreateContextCallback CreateContext,
    LLVMMemoryManagerNotifyTerminatingCallback NotifyTerminating,
    LLVMMemoryManagerAllocateCodeSectionCallback AllocateCodeSection,
    LLVMMemoryManagerAllocateDataSectionCallback AllocateDataSection,
    LLVMMemoryManagerFinalizeMemoryCallback FinalizeMemory,
    LLVMMemoryManagerDestroyCallback Destroy);

/* ---- Reporting --------------------------------------------------------------------------- */

static int jit_log;

static void jit_fail(const char* what, const char* detail)
{
    fprintf(stderr, "cs2x-jit: %s%s%s\n", what, detail != NULL ? ": " : "", detail != NULL ? detail : "");
    exit(70);
}

static void jit_check(LLVMErrorRef error, const char* what)
{
    if (error != NULL) jit_fail(what, LLVMGetErrorMessage(error));
}

/* ---- Files -------------------------------------------------------------------------------- */

static char* jit_read(const wchar_t* path, size_t* size)
{
    char* data;
    LARGE_INTEGER length;
    DWORD read = 0;
    HANDLE file = CreateFileW(path, GENERIC_READ, FILE_SHARE_READ, NULL, OPEN_EXISTING, FILE_ATTRIBUTE_NORMAL, NULL);
    if (file == INVALID_HANDLE_VALUE) return NULL;
    if (!GetFileSizeEx(file, &length) || length.QuadPart > 0x7fffffff) { CloseHandle(file); return NULL; }
    data = (char*)malloc((size_t)length.QuadPart + 1);
    if (data == NULL || !ReadFile(file, data, (DWORD)length.QuadPart, &read, NULL) || read != (DWORD)length.QuadPart)
    {
        CloseHandle(file);
        free(data);
        return NULL;
    }
    CloseHandle(file);
    *size = (size_t)length.QuadPart;
    return data;
}

static uint64_t jit_hash(uint64_t hash, const void* data, size_t size)
{
    const unsigned char* bytes = (const unsigned char*)data;
    size_t i;
    for (i = 0; i < size; i++) hash = (hash ^ bytes[i]) * 1099511628211ull;
    return hash;
}

#define JIT_HASH_START 14695981039346656037ull

#ifdef CS2X_JIT_LINK

/* ---- The tool: several bitcode files into one ------------------------------------------- */

static LLVMModuleRef jit_load(LLVMContextRef context, const char* path)
{
    size_t size = 0;
    LLVMModuleRef module = NULL;
    wchar_t wide[4096];
    char* data;
    if (MultiByteToWideChar(CP_UTF8, 0, path, -1, wide, 4096) == 0) jit_fail("a path is too long", path);
    data = jit_read(wide, &size);
    if (data == NULL) jit_fail("cannot read", path);
    if (LLVMParseBitcodeInContext2(context, LLVMCreateMemoryBufferWithMemoryRangeCopy(data, size, path), &module)) jit_fail("no LLVM bitcode", path);
    free(data);
    return module;
}

/*
 * cs2x_llvm_jit_link <output.bc> <list>: the list is a text file with the path of one bitcode
 * file on each line (a program has more files than a command line holds).
 */
int main(int argc, char** argv)
{
    LLVMContextRef context = LLVMContextCreate();
    LLVMModuleRef whole = NULL;
    static char line[4096];
    FILE* list;
    if (argc != 3) jit_fail("usage: <output.bc> <list of bitcode files>", NULL);
    list = fopen(argv[2], "r");
    if (list == NULL) jit_fail("cannot read", argv[2]);
    while (fgets(line, sizeof(line), list) != NULL)
    {
        size_t length = strlen(line);
        while (length > 0 && (line[length - 1] == '\n' || line[length - 1] == '\r')) line[--length] = 0;
        if (length == 0) continue;
        if (whole == NULL) whole = jit_load(context, line);
        else if (LLVMLinkModules2(whole, jit_load(context, line))) jit_fail("cannot join", line);
    }
    fclose(list);
    if (whole == NULL) jit_fail("the list names no file", argv[2]);
    if (LLVMWriteBitcodeToFile(whole, argv[1]) != 0) jit_fail("cannot write", argv[1]);
    return 0;
}

#else

/* ---- Thread locals ------------------------------------------------------------------------ */

/*
 * The block of this image in every thread: nothing but this reserve, which the program's
 * thread-local variables take from offset 0 on. (The few bytes in front of it are the marker of
 * the C library for where the block starts, which nothing reads.)
 */
#ifndef CS2X_JIT_THREAD_LOCALS
#define CS2X_JIT_THREAD_LOCALS 65536
#endif
static __declspec(thread) char jit_thread_reserve[CS2X_JIT_THREAD_LOCALS];
extern unsigned long _tls_index;

static const char* jit_thread_template;   /* The first values of the program's thread locals, once it is linked. */
static size_t jit_thread_template_size;

static char* jit_thread_block(void)
{
    return ((char**)__readgsqword(0x58))[_tls_index];
}

static void jit_thread_start(void)
{
    if (jit_thread_template_size != 0) memcpy(jit_thread_block(), jit_thread_template, jit_thread_template_size);
}

/* Called by the system in every thread that starts, before the code of the thread. */
static void NTAPI jit_thread_callback(PVOID module, DWORD reason, PVOID reserved)
{
    (void)module;
    (void)reserved;
    if (reason == DLL_THREAD_ATTACH) jit_thread_start();
}

#pragma comment(linker, "/INCLUDE:_tls_used")
#pragma comment(linker, "/INCLUDE:jit_thread_callback_entry")
#pragma section(".CRT$XLB", read)
__declspec(allocate(".CRT$XLB")) const PIMAGE_TLS_CALLBACK jit_thread_callback_entry = jit_thread_callback;

/* ---- Memory of the compiled code ---------------------------------------------------------- */

/*
 * One range of addresses for all sections, so that everything in it reaches everything else with
 * 32 bits, as in an image. Each section starts on a page of its own; code becomes read-only and
 * executable once it is linked.
 */
#define JIT_RANGE ((size_t)1 << 30)
#define JIT_PAGE 4096

static char* jit_range;
static size_t jit_used;
typedef struct { char* start; size_t size; } jit_section;
typedef struct { jit_section* items; int count; int capacity; } jit_sections;
static jit_sections jit_code;     /* code, to protect */
static jit_sections jit_unwind;   /* .pdata: a function that can be left out by a linker has a table of its own */
static char* jit_locals;
static size_t jit_locals_size;

static char* jit_allocate(uintptr_t size, unsigned alignment)
{
    size_t start, end;
    char* memory;
    if (alignment < JIT_PAGE) alignment = JIT_PAGE;
    if (jit_range == NULL)
    {
        jit_range = (char*)VirtualAlloc(NULL, JIT_RANGE, MEM_RESERVE, PAGE_NOACCESS);
        if (jit_range == NULL) jit_fail("no address space for the program", NULL);
    }
    start = (jit_used + alignment - 1) & ~((size_t)alignment - 1);
    end = (start + (size != 0 ? size : 1) + JIT_PAGE - 1) & ~((size_t)JIT_PAGE - 1);
    if (end > JIT_RANGE) jit_fail("the program is larger than 1 GB", NULL);
    memory = (char*)VirtualAlloc(jit_range + start, end - start, MEM_COMMIT, PAGE_READWRITE);
    if (memory == NULL) jit_fail("no memory for the program", NULL);
    jit_used = end;
    return memory;
}

static void jit_remember(jit_sections* sections, char* start, size_t size)
{
    if (sections->count == sections->capacity)
    {
        sections->capacity = sections->capacity != 0 ? sections->capacity * 2 : 64;
        sections->items = (jit_section*)realloc(sections->items, (size_t)sections->capacity * sizeof(jit_section));
        if (sections->items == NULL) jit_fail("out of memory", NULL);
    }
    sections->items[sections->count].start = start;
    sections->items[sections->count].size = size;
    sections->count++;
}

static uint8_t* jit_allocate_code(void* opaque, uintptr_t size, unsigned alignment, unsigned id, const char* name)
{
    char* memory = jit_allocate(size, alignment);
    (void)opaque;
    (void)id;
    (void)name;
    jit_remember(&jit_code, memory, size);
    return (uint8_t*)memory;
}

static uint8_t* jit_allocate_data(void* opaque, uintptr_t size, unsigned alignment, unsigned id, const char* name, LLVMBool readOnly)
{
    char* memory = jit_allocate(size, alignment);
    (void)opaque;
    (void)id;
    (void)readOnly;
    if (name != NULL && strcmp(name, ".pdata") == 0)
    {
        jit_remember(&jit_unwind, memory, size);
    }
    else if (name != NULL && strncmp(name, ".tls", 4) == 0)
    {
        if (jit_locals != NULL) jit_fail("the thread-local variables of the program are in more than one section", NULL);
        jit_locals = memory;
        jit_locals_size = size;
    }
    return (uint8_t*)memory;
}

/* Everything is linked: the addresses in the sections are final. */
static LLVMBool jit_finalize(void* opaque, char** error)
{
    int i;
    DWORD old;
    (void)opaque;
    (void)error;
    for (i = 0; i < jit_code.count; i++)
    {
        VirtualProtect(jit_code.items[i].start, jit_code.items[i].size != 0 ? jit_code.items[i].size : 1, PAGE_EXECUTE_READ, &old);
        FlushInstructionCache(GetCurrentProcess(), jit_code.items[i].start, jit_code.items[i].size);
    }
    jit_code.count = 0;

    /* The entries of .pdata are offsets from the lowest section, which is where the range starts. */
    for (i = 0; i < jit_unwind.count; i++)
    {
        /* The section was given room beyond its entries, which is zero: an entry ends at an address that is not. */
        PRUNTIME_FUNCTION table = (PRUNTIME_FUNCTION)jit_unwind.items[i].start;
        DWORD room = (DWORD)(jit_unwind.items[i].size / sizeof(RUNTIME_FUNCTION));
        DWORD entries = 0;
        while (entries < room && table[entries].EndAddress != 0) entries++;
        if (entries != 0 && !RtlAddFunctionTable((PRUNTIME_FUNCTION)jit_unwind.items[i].start, entries, (DWORD64)(uintptr_t)jit_range))
        {
            jit_fail("an unwind table of the program was refused", NULL);
        }
    }
    jit_unwind.count = 0;

    if (jit_locals != NULL)
    {
        size_t reserve = (size_t)(jit_thread_reserve - jit_thread_block());
        if (reserve > 64) jit_fail("the launcher has thread-local variables of its own", NULL);
        if (jit_locals_size > CS2X_JIT_THREAD_LOCALS) jit_fail("the program has more thread-local variables than the launcher reserves", NULL);
        jit_thread_template = jit_locals;
        jit_thread_template_size = jit_locals_size;
        jit_thread_start();   /* this thread: the first one */
    }
    return 0;
}

static void* jit_memory_context(void* context) { return context; }
static void jit_memory_terminating(void* context) { (void)context; }
static void jit_memory_destroy(void* opaque) { (void)opaque; }

static LLVMOrcObjectLayerRef jit_object_layer(void* context, LLVMOrcExecutionSessionRef session, const char* triple)
{
    (void)context;
    (void)triple;
    return LLVMOrcCreateRTDyldObjectLinkingLayerWithMCJITMemoryManagerLikeCallbacks(
        session, NULL, jit_memory_context, jit_memory_terminating, jit_allocate_code, jit_allocate_data, jit_finalize, jit_memory_destroy);
}

/* ---- The cache ----------------------------------------------------------------------------- */

/*
 * One file for a program on a processor: <name>-<key>.obj in CS2X_JIT_CACHE, or in
 * %LOCALAPPDATA%\CS2X\JitCache. The key is made of the bitcode and of everything else the
 * machine code depends on. The file starts with a header, so that a file that was cut short or
 * is something else is compiled again and never run.
 */
typedef struct
{
    char magic[8];
    uint64_t key;
    uint64_t size;
    uint64_t hash;
} jit_cache_header;

/* Raised with every change to how this file compiles a program: what an older launcher cached is then not used. */
#define JIT_FORMAT 2

static const char jit_cache_magic[8] = { 'C', 'S', '2', 'X', 'J', 'I', 'T', '1' };

static int jit_cache_directory(wchar_t* directory, size_t count)
{
    DWORD length = GetEnvironmentVariableW(L"CS2X_JIT_CACHE", directory, (DWORD)count);
    if (length != 0 && length < count)
    {
        CreateDirectoryW(directory, NULL);
        return 1;
    }
    length = GetEnvironmentVariableW(L"LOCALAPPDATA", directory, (DWORD)count);
    if (length == 0 || length + 32 > count) return 0;
    wcscat(directory, L"\\CS2X");
    CreateDirectoryW(directory, NULL);
    wcscat(directory, L"\\JitCache");
    CreateDirectoryW(directory, NULL);
    return 1;
}

static LLVMMemoryBufferRef jit_cache_read(const wchar_t* path, uint64_t key)
{
    size_t size = 0;
    jit_cache_header header;
    LLVMMemoryBufferRef object = NULL;
    char* data = jit_read(path, &size);
    if (data == NULL) return NULL;
    if (size > sizeof(header))
    {
        memcpy(&header, data, sizeof(header));
        if (memcmp(header.magic, jit_cache_magic, 8) == 0 && header.key == key && header.size == size - sizeof(header)
            && header.hash == jit_hash(JIT_HASH_START, data + sizeof(header), (size_t)header.size))
        {
            object = LLVMCreateMemoryBufferWithMemoryRangeCopy(data + sizeof(header), (size_t)header.size, "cached");
        }
    }
    free(data);
    return object;
}

/* Written under another name and renamed, so that no program ever reads half a file. */
static int jit_cache_write(const wchar_t* path, uint64_t key, LLVMMemoryBufferRef object)
{
    wchar_t temporary[4200];
    jit_cache_header header;
    DWORD written = 0;
    HANDLE file;
    int done;
    const char* data = LLVMGetBufferStart(object);
    size_t size = LLVMGetBufferSize(object);
    swprintf(temporary, 4200, L"%ls.%lu.tmp", path, (unsigned long)GetCurrentProcessId());
    file = CreateFileW(temporary, GENERIC_WRITE, 0, NULL, CREATE_ALWAYS, FILE_ATTRIBUTE_NORMAL, NULL);
    if (file == INVALID_HANDLE_VALUE) return 0;
    memcpy(header.magic, jit_cache_magic, 8);
    header.key = key;
    header.size = size;
    header.hash = jit_hash(JIT_HASH_START, data, size);
    done = WriteFile(file, &header, sizeof(header), &written, NULL) && written == sizeof(header)
        && WriteFile(file, data, (DWORD)size, &written, NULL) && written == (DWORD)size;
    CloseHandle(file);
    if (done) done = MoveFileExW(temporary, path, MOVEFILE_REPLACE_EXISTING);
    if (!done) DeleteFileW(temporary);
    return done;
}

/* ---- Compiling ----------------------------------------------------------------------------- */

#ifndef CS2X_JIT_LEVEL
#define CS2X_JIT_LEVEL 2
#endif

static const char* jit_passes(void)
{
    return CS2X_JIT_LEVEL == 0 ? "default<O0>" : CS2X_JIT_LEVEL == 1 ? "default<O1>" : CS2X_JIT_LEVEL == 3 ? "default<O3>" : "default<O2>";
}

/*
 * The bitcode as an object file for this processor. Clang wrote into every function which
 * processor it is for (the least one of the platform); here that becomes the one the program
 * runs on, and the optimizer runs again, which is where loops become vector instructions:
 * the build left that step out, for this one to do it with what the processor has.
 */
static LLVMMemoryBufferRef jit_compile(const char* bitcode, size_t size, const char* cpu, const char* features)
{
    LLVMContextRef context = LLVMContextCreate();
    LLVMModuleRef module = NULL;
    LLVMTargetRef target = NULL;
    LLVMTargetMachineRef machine;
    LLVMPassBuilderOptionsRef options;
    LLVMMemoryBufferRef object = NULL;
    LLVMValueRef value;
    char* message = NULL;
    const char* triple;
    int threadLocals = 0;

    if (LLVMParseBitcodeInContext2(context, LLVMCreateMemoryBufferWithMemoryRangeCopy(bitcode, size, "program"), &module))
    {
        jit_fail("the program is no LLVM bitcode this LLVM reads", NULL);
    }
    triple = LLVMGetTarget(module);
    if (LLVMGetTargetFromTriple(triple, &target, &message)) jit_fail("the program is for another kind of processor", message);
    machine = LLVMCreateTargetMachine(target, triple, cpu, features,
        CS2X_JIT_LEVEL == 0 ? LLVMCodeGenLevelNone : CS2X_JIT_LEVEL == 1 ? LLVMCodeGenLevelLess : CS2X_JIT_LEVEL == 3 ? LLVMCodeGenLevelAggressive : LLVMCodeGenLevelDefault,
        LLVMRelocDefault, LLVMCodeModelDefault);
    if (machine == NULL) jit_fail("LLVM has no code generator for this processor", triple);

    for (value = LLVMGetFirstFunction(module); value != NULL; value = LLVMGetNextFunction(value))
    {
        if (LLVMCountBasicBlocks(value) == 0) continue;
        LLVMRemoveStringAttributeAtIndex(value, ~0u, "target-cpu", 10);
        LLVMRemoveStringAttributeAtIndex(value, ~0u, "tune-cpu", 8);
        LLVMRemoveStringAttributeAtIndex(value, ~0u, "target-features", 15);
        LLVMAddAttributeAtIndex(value, ~0u, LLVMCreateStringAttribute(context, "target-cpu", 10, cpu, (unsigned)strlen(cpu)));
        LLVMAddAttributeAtIndex(value, ~0u, LLVMCreateStringAttribute(context, "target-features", 15, features, (unsigned)strlen(features)));
    }

    options = LLVMCreatePassBuilderOptions();
    jit_check(LLVMRunPasses(module, jit_passes(), machine, options), "the optimizer failed");
    LLVMDisposePassBuilderOptions(options);

    /*
     * The code of a thread-local variable reads which block of the thread is the image's from
     * _tls_index, which the linker of an image defines. Here it is this launcher's, as a variable
     * of the program itself: the code reaches it directly, as it expects to.
     */
    for (value = LLVMGetFirstGlobal(module); value != NULL; value = LLVMGetNextGlobal(value))
    {
        if (LLVMIsThreadLocal(value)) threadLocals = 1;
    }
    if (threadLocals)
    {
        LLVMTypeRef int32 = LLVMInt32TypeInContext(context);
        LLVMSetInitializer(LLVMAddGlobal(module, int32, "_tls_index"), LLVMConstInt(int32, _tls_index, 0));

        /*
         * Clang also asks, at a thread-local variable, whether the C++ variables of the thread
         * have been constructed (__tls_guard, a variable of each thread), and calls the C
         * library where not. A C program has none: the answer is yes from the start.
         */
        value = LLVMGetNamedGlobal(module, "__tls_guard");
        if (value != NULL) LLVMSetInitializer(value, LLVMConstInt(LLVMInt8TypeInContext(context), 1, 0));
    }

    if (LLVMTargetMachineEmitToMemoryBuffer(machine, module, LLVMObjectFile, &message, &object)) jit_fail("the code generator failed", message);
    return object;
}

/* ---- Linking and running ------------------------------------------------------------------- */

extern void __chkstk(void);
static void jit_nothing(void) { }
static int jit_float_marker;   /* _fltused: a name the compiler refers to and nothing reads */

static void jit_define(LLVMOrcLLJITRef jit, const char* name, void* address, int callable)
{
    LLVMOrcCSymbolMapPair pair;
    if (address == NULL) jit_fail("the C library of Windows lacks", name);
    pair.Name = LLVMOrcLLJITMangleAndIntern(jit, name);
    pair.Sym.Address = (LLVMOrcExecutorAddress)(uintptr_t)address;
    pair.Sym.Flags.GenericFlags = (uint8_t)(LLVMJITSymbolGenericFlagsExported | (callable ? LLVMJITSymbolGenericFlagsCallable : 0));
    pair.Sym.Flags.TargetFlags = 0;
    jit_check(LLVMOrcJITDylibDefine(LLVMOrcLLJITGetMainJITDylib(jit), LLVMOrcAbsoluteSymbols(&pair, 1)), "cannot define a symbol");
}

static void jit_library(LLVMOrcLLJITRef jit, const char* name)
{
    LLVMOrcDefinitionGeneratorRef generator = NULL;
    jit_check(LLVMOrcCreateDynamicLibrarySearchGeneratorForPath(&generator, name, LLVMOrcLLJITGetGlobalPrefix(jit), NULL, NULL), name);
    LLVMOrcJITDylibAddGenerator(LLVMOrcLLJITGetMainJITDylib(jit), generator);
}

int main(int argc, char** argv)
{
    static wchar_t program[4096];
    static wchar_t cache[4200];
    static wchar_t cached[4400];
    wchar_t* name;
    wchar_t* dot;
    char* bitcode;
    size_t size = 0;
    char* cpu;
    char* features;
    unsigned version[3];
    unsigned long index = _tls_index;
    int level = CS2X_JIT_LEVEL;
    int format = JIT_FORMAT;
    uint64_t key;
    LLVMMemoryBufferRef object = NULL;
    LLVMOrcLLJITBuilderRef builder;
    LLVMOrcLLJITRef jit = NULL;
    LLVMOrcExecutorAddress entry = 0;
    HMODULE library;
    int hasCache;
    int result;

    jit_log = GetEnvironmentVariableW(L"CS2X_JIT_LOG", cache, 8) != 0;

    /* The bitcode: this file with another extension. */
    if (GetModuleFileNameW(NULL, program, 4090) == 0) jit_fail("cannot find the program", NULL);
    dot = wcsrchr(program, L'.');
    if (dot == NULL) dot = program + wcslen(program);
    wcscpy(dot, L".bc");
    bitcode = jit_read(program, &size);
    if (bitcode == NULL)
    {
        fwprintf(stderr, L"cs2x-jit: the LLVM bitcode of the program is missing: %ls\n", program);
        return 70;
    }

    LLVMInitializeX86TargetInfo();
    LLVMInitializeX86Target();
    LLVMInitializeX86TargetMC();
    LLVMInitializeX86AsmPrinter();
    LLVMInitializeX86AsmParser();
    cpu = LLVMGetHostCPUName();
    features = LLVMGetHostCPUFeatures();
    LLVMGetVersion(&version[0], &version[1], &version[2]);

    key = jit_hash(JIT_HASH_START, bitcode, size);
    key = jit_hash(key, cpu, strlen(cpu));
    key = jit_hash(key, features, strlen(features));
    key = jit_hash(key, version, sizeof(version));
    key = jit_hash(key, &index, sizeof(index));
    key = jit_hash(key, &level, sizeof(level));
    key = jit_hash(key, &format, sizeof(format));

    hasCache = jit_cache_directory(cache, 4096);
    if (hasCache)
    {
        *dot = 0;
        name = wcsrchr(program, L'\\');
        name = name != NULL ? name + 1 : program;
        swprintf(cached, 4400, L"%ls\\%ls-%016llx.obj", cache, name, (unsigned long long)key);
        object = jit_cache_read(cached, key);
        if (object != NULL && jit_log) fwprintf(stderr, L"cs2x-jit: from the cache: %ls\n", cached);
    }
    if (object == NULL)
    {
        LLVMMemoryBufferRef compiled = jit_compile(bitcode, size, cpu, features);
        int stored = hasCache && jit_cache_write(cached, key, compiled);
        if (jit_log)
        {
            if (stored) fwprintf(stderr, L"cs2x-jit: compiled for %hs, cached: %ls\n", cpu, cached);
            else fwprintf(stderr, L"cs2x-jit: compiled for %hs, not cached\n", cpu);
        }
        object = compiled;
    }
    free(bitcode);

    builder = LLVMOrcCreateLLJITBuilder();
    LLVMOrcLLJITBuilderSetObjectLinkingLayerCreator(builder, jit_object_layer, NULL);
    jit_check(LLVMOrcCreateLLJIT(&jit, builder), "cannot start the LLVM JIT");

    /* What the program calls: the C library of Windows, and Windows. */
    library = LoadLibraryW(L"ucrtbase.dll");
    if (library == NULL) jit_fail("the C library of Windows (ucrtbase.dll) is missing", NULL);
    jit_define(jit, "_setjmp", (void*)GetProcAddress(library, "__intrinsic_setjmp"), 1);
    jit_define(jit, "_setjmpex", (void*)GetProcAddress(library, "__intrinsic_setjmpex"), 1);
    jit_define(jit, "__chkstk", (void*)__chkstk, 1);
    jit_define(jit, "_fltused", &jit_float_marker, 0);
    jit_define(jit, "__dyn_tls_on_demand_init", (void*)jit_nothing, 1);
    jit_library(jit, "ucrtbase.dll");
    jit_library(jit, "kernel32.dll");

    jit_check(LLVMOrcLLJITAddObjectFile(jit, LLVMOrcLLJITGetMainJITDylib(jit), object), "cannot load the compiled program");
    jit_check(LLVMOrcLLJITLookup(jit, &entry, "main"), "cannot link the compiled program");

    result = ((int (*)(int, char**))(uintptr_t)entry)(argc, argv);

    /* The program has the C library of Windows: its exit writes what the program printed and has not written yet. */
    ((void (*)(int))GetProcAddress(library, "exit"))(result);
    return result;
}

#endif

/*
 * cs2x_library.h - what the program of a host calls of a CS2X program of the Micro runtime
 * (CS2X.CoreLib.C.Micro) that was built as a library ("cs2x --output-type library" or
 * "library-source"). C89, and C++ as well. It is this runtime's own copy of the header.
 *
 * The project is still a program with a Main. The host runs it and may ask it to end:
 *
 *   CS2X_Main       starts the runtime of the program, runs its static constructors and its
 *                   Main, waits for the foreground threads of the program and returns what
 *                   Main returned (0 for a Main that returns nothing). The arguments are
 *                   those of the main of C: argv[0] is the name of the program, and the
 *                   arguments of Main follow. It is called once, and it returns only when
 *                   the program has ended, so a host usually calls it on a thread of its own.
 *
 *   CS2X_Shutdown   asks the program to end: from then on Environment.HasShutdownStarted is
 *                   true in the program, which looks at it and returns from Main. The call
 *                   only makes the request and returns at once. Any thread may call it, any
 *                   number of times, also before CS2X_Main is called and after it returned.
 *
 * The methods the program exports ([UnmanagedCallersOnly(EntryPoint = "name")]) are
 * functions of C under those names. No header declares them: the host declares each one
 * itself, from the signature of the method (DOCS.md has the C type of each C# type). A host
 * calls one only while Main runs: before CS2X_Main was called, and after it returned,
 * nothing of the library may be called but CS2X_Shutdown.
 *
 *   cs2x_thread_detach   gives back what the program keeps for the thread that calls it,
 *                   which is a thread of the host that has called exported methods and will
 *                   call none again. This runtime has no collector and frees nothing by
 *                   itself: what is kept for a thread that ends without the call (its
 *                   [ThreadStatic] fields and what it waits with) stays until the process
 *                   ends. So a host whose threads end calls it on each of them.
 *
 * What ends the program ends the host, since it ends the process: something that is thrown
 * (this runtime has no catch), Environment.Exit, and the checks at the start of every program.
 */
#ifndef CS2X_LIBRARY_H
#define CS2X_LIBRARY_H

/* The calling convention of C, also in a host that is compiled with another one as its default. */
#if defined(_WIN32)
#define CS2X_LIBRARY_CALL __cdecl
#else
#define CS2X_LIBRARY_CALL
#endif

/*
 * What makes a name one a host sees in a dynamic library, where every other name of the
 * program and its runtime stays inside. CS2X_LIBRARY_DYNAMIC is defined where the library
 * itself is compiled as a dynamic one, and never by a host.
 */
#if !defined(CS2X_LIBRARY_DYNAMIC)
#define CS2X_LIBRARY_EXPORT
#elif defined(_WIN32)
#define CS2X_LIBRARY_EXPORT __declspec(dllexport)
#elif defined(__GNUC__)
#define CS2X_LIBRARY_EXPORT __attribute__((visibility("default")))
#else
#define CS2X_LIBRARY_EXPORT
#endif

#ifdef __cplusplus
extern "C" {
#endif

CS2X_LIBRARY_EXPORT int CS2X_LIBRARY_CALL CS2X_Main(int argc, char** argv);
CS2X_LIBRARY_EXPORT void CS2X_LIBRARY_CALL CS2X_Shutdown(void);
CS2X_LIBRARY_EXPORT void CS2X_LIBRARY_CALL cs2x_thread_detach(void);

#ifdef __cplusplus
}
#endif

#endif /* CS2X_LIBRARY_H */

#include "cs2x_library.h"
#include "called_native.h"

/*
 * An exported method may be called only while Main runs, and nothing of cs2x_library.h says
 * when that is: a program tells its host itself. This one calls called_started from Main, and
 * the host asks called_running, a function of this file that it sees because it is written
 * with the two macros of cs2x_library.h. It is C and no code of the program, so the host may
 * call it at any time. (The same as in Tests/Libraries/Called, whose host this library has.)
 */
static volatile int running = 0;

void called_started(void)
{
    running = 1;
}

CS2X_LIBRARY_EXPORT int CS2X_LIBRARY_CALL called_running(void)
{
    return running;
}

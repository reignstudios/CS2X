/*
 * A host of the library Tests/Libraries/Embedded that runs the program on its own first thread.
 * The program is given the argument "ask", so it ends itself.
 */
#include <stdio.h>
#include "cs2x_library.h"

int main(void)
{
    char* arguments[] = { "host", "ask", "second argument", 0 };
    int result;
    printf("host: calls CS2X_Main\n");
    fflush(stdout);
    result = CS2X_Main(3, arguments);
    printf("host: CS2X_Main returned %d\n", result);
    return 0;
}

#include "cs2x_library.h"
#include "embedded_inside.h"

/*
 * What the program of a host does, done from inside the library: Main calls this function,
 * and it calls the exported methods and asks the program to end. No header declares an
 * exported method, so it declares each one itself, from the signature of the method.
 */
int embedded_add(int left, int right);
unsigned char embedded_next(unsigned char mode);
double embedded_half(double value, float more, short less, unsigned short letter, unsigned char yes);
void embedded_note(int value);

int embedded_inside(int rounds)
{
    int sum = embedded_add(rounds, 1);
    sum += (int)embedded_next(1);
    sum += (int)embedded_half(9.0, 2.5f, -3, 65, 1);
    embedded_note(sum);
    CS2X_Shutdown();
    CS2X_Shutdown();
    return sum;
}

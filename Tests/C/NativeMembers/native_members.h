/* The C of the program Tests/C/NativeMembers: what its extern members name. */
#ifndef NATIVE_MEMBERS_H
#define NATIVE_MEMBERS_H

typedef struct demo_division
{
    int quotient;
    int remainder;
} demo_division;

int demo_limit(void);
int demo_counter_get(void);
void demo_counter_set(int value);
demo_division demo_divide(int numerator, int denominator);
int demo_division_sum(const demo_division *division);

#endif

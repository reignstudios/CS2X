#include "native_members.h"

static int demo_counter;

int demo_limit(void)
{
    return 100;
}

int demo_counter_get(void)
{
    return demo_counter;
}

void demo_counter_set(int value)
{
    demo_counter = value;
}

demo_division demo_divide(int numerator, int denominator)
{
    demo_division division;
    division.quotient = numerator / denominator;
    division.remainder = numerator % denominator;
    return division;
}

int demo_division_sum(const demo_division *division)
{
    return division->quotient + division->remainder;
}

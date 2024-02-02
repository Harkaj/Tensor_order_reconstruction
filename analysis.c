#include <math.h>
#include "analysis.h"

float D(float x_minus_1, float x_plus_1, float dx)
{
    return (x_plus_1 - x_minus_1) / (2 * dx);
}

float D2(float x_minus_1, float x, float x_plus_1, float dx)
{
    return (x_plus_1 - 2.0 * x + x_minus_1) / (dx * dx);
}

float Interpolation(float value1, float value2, int dx, int N_d)
{
    float factor = (float) dx / N_d;
    return value1 * factor + value2 * (1.0 - factor);
}

float TrQ_square(float q1, float q2, float q3, float q4, float q5)
{
    return 2.0 * (3.0 * q1 * q1 + q2 * q2 + q3 * q3 + q4 * q4 + q5 * q5);
}

float TrQ_cubed(float q1, float q2, float q3, float q4, float q5)
{
    return -3.0 * (2.0*q1*q1*q1 - 2.0*q3*q4*q5 + q2 * (q5*q5 - q4*q4) + q1 * (-2.0*q2*q2 - 2.0*q3*q3 + q4*q4 + q5*q5));
}

float Beta(float q1, float q2, float q3, float q4, float q5)
{
    float TrQ2, TrQ3;

    TrQ2 = TrQ_square(q1, q2, q3, q4, q5);
    TrQ3 = TrQ_cubed(q1, q2, q3, q4, q5);

    if (TrQ2 > 0.0) { return 1 - (6.0 * TrQ3 * TrQ3) / (TrQ2 * TrQ2 * TrQ2); }
    else { return 0.0; }
}

float* Director_field(float q1, float q2, float q3, float q4, float q5)
{
    float* n = malloc(3*sizeof(float));


    return n;
}

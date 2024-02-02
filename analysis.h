#ifndef ANALYSIS_H
#define ANALYSIS_H



float D(float x_minus_1, float x_plus_1, float dx);
float D2(float x_minus_1, float x, float x_plus_1, float dx);
float Interpolation(float value1, float value2, int dx, int N_d);
float TrQ_square(float q1, float q2, float q3, float q4, float q5);
float TrQ_cubed(float q1, float q2, float q3, float q4, float q5);
float Beta(float q1, float q2, float q3, float q4, float q5);
float* Director_field(float q1, float q2, float q3, float q4, float q5);

#endif

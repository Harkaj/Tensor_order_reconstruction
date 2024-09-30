#ifndef INTERFEROMETRY_H
#define INTERFEROMETRY_H

extern float ex_Re, ex_Im, ey_Re, ey_Im;
extern float *n_x, *n_y, *n_z;

#define N_o 1.54                //Ordinary refraction index
#define N_e 1.74                //Extraordinary refraction index

#define lambda 500.0            //Light wavelength (in nm)
#define d 16000                 //System thickness (in nm)

//Interpolation
#define Ni_x 8                  //Number of interpolated points in x
#define Ni_y 8                  //Number of interpolated points in y
#define Ni_z 5                  //Number of interpolated points in z

//Polarizer angles
#define pol_0 0.0
#define pol_1 90.0

//#define draw_colour

void Determine_director_field(float* Q1, float* Q2, float* Q3, float* Q4, float* Q5);
void Fix_vector_field(float* v_x, float* v_y, float* v_z);
float Interpolation_3D(float* v, int i, int j, int k, int x_i, int y_i, int z_i);
float* Vector_interpolation(float* v_x, float* v_y, float* v_z, int i, int j, int k, int x_i, int y_i, int z_i, float* v);
void Convert(float* v);

#endif
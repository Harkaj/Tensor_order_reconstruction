#ifndef INTERFEROMETRY_H
#define INTERFEROMETRY_H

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

void Fix_vector_field(float* director_x, float* director_y, float* director_z, int x, int y, int z);
float* Vector_interpolation(float* director_x, float* director_y, float* director_z, int x, int y, int z, int x_i, int y_i, int z_i);

#endif
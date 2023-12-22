#include "interferometry.h"
#include "analysis.h"
#include "parameters.h"

void Fix_vector_field(float* director_x, float* director_y, float* director_z, int x, int y, int z)
{
    int p0, p1, p2, p3, p4, p5, p6, p7;
    for (int i = 0; i < Nx - 1; i++)
    {
        for (int j = 0; j < Ny - 1; j++)
        {
            for (int k = 0; k < Nz - 1; k++)
            {
                p0 = Ny * Nz * i + Nz * j + k;
                p1 = Ny * Nz * i + Nz * j + k + 1;
                p2 = Ny * Nz * i + Nz * (j + 1) + k;
                p3 = Ny * Nz * i + Nz * (j + 1) + k + 1;
                p4 = Ny * Nz * (i + 1) + Nz * j + k;
                p5 = Ny * Nz * (i + 1) + Nz * j + k + 1;
                p6 = Ny * Nz * (i + 1) + Nz * (j + 1) + k;
                p7 = Ny * Nz * (i + 1) + Nz * (j + 1) + k + 1;


                if (director_x[p0] * director_x[p1] + director_y[p0] * director_y[p1] + director_z[p0] * director_z[p1] < 0.0)
                {
                    
                }
            }
        }
    }

}

float* Vector_interpolation(float* director_x, float* director_y, float* director_z, int x, int y, int z, int x_i, int y_i, int z_i)
{
    float* v = malloc(3*sizeof(float));

    

    return v;
}


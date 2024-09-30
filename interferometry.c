#include <math.h>
#include "file_IO.h"
#include "interferometry.h"
#include "analysis.h"
#include "parameters.h"

int Nx, Ny, Nz, Npoints;
float *Q1, *Q2, *Q3, *Q4, *Q5, *n_x, *n_y, *n_z, *v;
float ex_Re, ex_Im, ey_Re, ey_Im, cos_fo, sin_fo, fake;
int *Q_type;

void Import_file(const char* file_name)
{

}

void Determine_director_field(float* Q1, float* Q2, float* Q3, float* Q4, float* Q5)
{
    v = malloc(3*sizeof(float));

    n_x = malloc(Npoints * sizeof(float));
    n_y = malloc(Npoints * sizeof(float));
    n_z = malloc(Npoints * sizeof(float));

    for (int i = 0; i < Nx; i++)
    {
        for (int j = 0; j < Ny; j++)
        {
            for (int k = 0; k < Nz; k++)
            {
                v = Director_field(Q1[Ny*Nz*i + Nz*j + k], Q2[Ny*Nz*i + Nz*j + k], Q3[Ny*Nz*i + Nz*j + k], Q4[Ny*Nz*i + Nz*j + k], Q5[Ny*Nz*i + Nz*j + k]);

                n_x[Ny*Nz*i + Nz*j + k] = v[0];
                n_y[Ny*Nz*i + Nz*j + k] = v[1];
                n_z[Ny*Nz*i + Nz*j + k] = v[2];
            }
        }
    }

    Fix_vector_field(n_x, n_y, n_z);
}

void Fix_vector_field(float* v_x, float* v_y, float* v_z)
{
    int p0, p1, p2, p3, p4, p5, p6, p7;
    for (int i = 0; i < Nx - 1; i++)
    {
        for (int j = 0; j < Ny - 1; j++)
        {
            for (int k = 0; k < Nz - 1; k++)
            {
                p0 = Ny*Nz*i + Nz*j + k;
                p1 = Ny*Nz*i + Nz*j + k + 1;
                p2 = Ny*Nz*i + Nz*(j + 1) + k;
                p3 = Ny*Nz*i + Nz*(j + 1) + k + 1;
                p4 = Ny*Nz*(i + 1) + Nz*j + k;
                p5 = Ny*Nz*(i + 1) + Nz*j + k + 1;
                p6 = Ny*Nz*(i + 1) + Nz*(j + 1) + k;
                p7 = Ny*Nz*(i + 1) + Nz*(j + 1) + k + 1;

                if (v_x[p0] * v_x[p1] + v_y[p0] * v_y[p1] + v_z[p0] * v_z[p1] < -0.5)
                {
                    v_x[p1] = - v_x[p1];
                    v_y[p1] = - v_y[p1];
                    v_z[p1] = - v_z[p1];
                }
                if (v_x[p0] * v_x[p2] + v_y[p0] * v_y[p2] + v_z[p0] * v_z[p2] < -0.5)
                {
                    v_x[p2] = - v_x[p2];
                    v_y[p2] = - v_y[p2];
                    v_z[p2] = - v_z[p2];
                }
                if (v_x[p0] * v_x[p3] + v_y[p0] * v_y[p3] + v_z[p0] * v_z[p3] < -0.5)
                {
                    v_x[p3] = - v_x[p3];
                    v_y[p3] = - v_y[p3];
                    v_z[p3] = - v_z[p3];
                }
                if (v_x[p0] * v_x[p4] + v_y[p0] * v_y[p4] + v_z[p0] * v_z[p4] < -0.5)
                {
                    v_x[p4] = - v_x[p4];
                    v_y[p4] = - v_y[p4];
                    v_z[p4] = - v_z[p4];
                }
                if (v_x[p0] * v_x[p5] + v_y[p0] * v_y[p5] + v_z[p0] * v_z[p5] < -0.5)
                {
                    v_x[p5] = - v_x[p5];
                    v_y[p5] = - v_y[p5];
                    v_z[p5] = - v_z[p5];
                }
                if (v_x[p0] * v_x[p6] + v_y[p0] * v_y[p6] + v_z[p0] * v_z[p6] < -0.5)
                {
                    v_x[p6] = - v_x[p6];
                    v_y[p6] = - v_y[p6];
                    v_z[p6] = - v_z[p6];
                }
                if (v_x[p0] * v_x[p7] + v_y[p0] * v_y[p7] + v_z[p0] * v_z[p7] < -0.5)
                {
                    v_x[p7] = - v_x[p7];
                    v_y[p7] = - v_y[p7];
                    v_z[p7] = - v_z[p7];
                }
            }
        }
    }

}

float Interpolation_3D(float* v, int i, int j, int k, int x_i, int y_i, int z_i)
{
    int p0, p1, p2, p3, p4, p5, p6, p7;
    float v01, v23, v45, v67, v0123, v4567, v_f;

    p0 = Ny*Nz*i + Nz*j + k;
    p1 = Ny*Nz*i + Nz*j + k + 1;
    p2 = Ny*Nz*i + Nz*(j + 1) + k;
    p3 = Ny*Nz*i + Nz*(j + 1) + k + 1;
    p4 = Ny*Nz*(i + 1) + Nz*j + k;
    p5 = Ny*Nz*(i + 1) + Nz*j + k + 1;
    p6 = Ny*Nz*(i + 1) + Nz*(j + 1) + k;
    p7 = Ny*Nz*(i + 1) + Nz*(j + 1) + k + 1;

    v01 = Interpolation(v[p0], v[p1], x_i, Ni_x);
    v23 = Interpolation(v[p2], v[p3], x_i, Ni_x);
    v45 = Interpolation(v[p4], v[p5], x_i, Ni_x);
    v67 = Interpolation(v[p6], v[p7], x_i, Ni_x);

    v0123 = Interpolation(v01, v23, y_i, Ni_y);
    v4567 = Interpolation(v45, v67, y_i, Ni_y);

    v_f = Interpolation(v0123, v4567, z_i, Ni_z);

    return v_f;
}

float* Vector_interpolation(float* v_x, float* v_y, float* v_z, int i, int j, int k, int x_i, int y_i, int z_i, float* v)
{
    v[0] = Interpolation_3D(v_x, i, j, k, x_i, y_i, z_i);
    v[1] = Interpolation_3D(v_y, i, j, k, x_i, y_i, z_i);
    v[2] = Interpolation_3D(v_z, i, j, k, x_i, y_i, z_i);

    float v_abs = v[0]*v[0] + v[1]*v[1] + v[2]*v[2];
    v_abs = sqrtf(v_abs);

    if (v_abs < Eps)
    {
        v[0] = 0.0;
        v[1] = 0.0;
        v[2] = 1.0;
    }
    else 
    {
        v[0] = v[0] / v_abs;
        v[1] = v[1] / v_abs;
        v[2] = v[2] / v_abs;
    }
}

void Convert(float* v)
{
    float P11Re, P11Im, P12Re, P12Im, P22Re, P22Im, kvoc;
    float ex_Re_n, ex_Im_n, ey_Re_n, ey_Im_n;
    float koren = N_o * N_o * (1 - v[2] * v[2]) + (N_e * v[2]) * (N_e * v[2]);
    float N_i = N_o * N_e / sqrt(koren);
    float cos_fe = cos(fake * N_i);
    float sin_fe = sin(fake * N_i);

    if (abs(v[2]) > 1 - Eps)
    {
        kvoc = 1 - v[2] * v[2];
        P11Re = (cos_fo * v[0] * v[0] + cos_fe * v[1] * v[1]) / kvoc;
        P11Im = (sin_fo * v[0] * v[0] + sin_fe * v[1] * v[1]) / kvoc;
        
        P22Re = (cos_fo * v[1] * v[1] + cos_fe * v[0] * v[0]) / kvoc;
        P22Im = (sin_fo * v[1] * v[1] + sin_fe * v[0] * v[0]) / kvoc;
        
        P12Re = (cos_fo - cos_fe) * v[0] * v[1] / kvoc;
        P12Im = (sin_fo - sin_fe) * v[0] * v[1] / kvoc;;
    }

    ex_Re_n = P11Re * ex_Re - P11Im * ex_Im + P12Re * ey_Re - P12Im * ey_Im;
    ex_Im_n = P11Re * ex_Im + P11Im * ex_Re + P12Re * ey_Im + P12Im * ey_Re;
    
    ey_Re_n = P12Re * ex_Re - P12Im * ex_Im + P22Re * ey_Re - P22Im * ey_Im;
    ey_Im_n = P12Re * ex_Im + P12Im * ex_Re + P22Re * ey_Im + P22Im * ey_Re;

    ex_Re = ex_Re_n;
    ex_Im = ex_Im_n;
    ey_Re = ey_Re_n;
    ey_Im = ey_Im_n;
}
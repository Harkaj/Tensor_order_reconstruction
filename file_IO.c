#include <stdio.h>

#include "file_IO.h"
#include "parameters.h"

void Read_file(const char* file_name)
{
    FILE* file = fopen(file_name, "r");
    if (!file) {fprintf(stderr, "Error: File does not exist!"); exit(1);}

    int system_size[3];
    fread(system_size, sizeof(int), 3, file);

    Nx = system_size[0];
    Ny = system_size[0];
    Nz = system_size[0];
    Npoints = Nx * Ny * Nz;

    Initialize_parameters(Nx, Ny, Nz);

    for (int i = 0; i < Npoints; i++)
    {
        fread(Q1+i, sizeof(float), 1, file);
        fread(Q2+i, sizeof(float), 1, file);
        fread(Q3+i, sizeof(float), 1, file);
        fread(Q4+i, sizeof(float), 1, file);
        fread(Q5+i, sizeof(float), 1, file);
        fread(Q_type+i, sizeof(int), 1, file);
    }
}


void Write_file(const char* file_name)
{
    
}

void Initialize_parameters(int Nx, int Ny, int Nz)
{
    Q1 = malloc(Npoints * sizeof(float));
    Q2 = malloc(Npoints * sizeof(float));
    Q3 = malloc(Npoints * sizeof(float));
    Q4 = malloc(Npoints * sizeof(float));
    Q5 = malloc(Npoints * sizeof(float));
    Q_type = malloc(Npoints * sizeof(int));
    #ifdef E_varied
    E_f = malloc(Npoints * sizeof(float));
    #endif
    #ifdef B_varied
    B_f = malloc(Npoints * sizeof(float));
    #endif
}
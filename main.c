#include <math.h>
#include <stdlib.h>  
#include <stdio.h> 

#include "parameters.h"

int Nx, Ny, Nz, Npoints;
int it_max, it_mid;
float *Q1, *Q2, *Q3, *Q4, *Q5;
int *Q_type;

void main (int argc, char** argz)
{
    if (argc < 3)
    {
        fprintf(stderr, "To run the program, please write the command as: \n");
        fprintf(stderr, "%s <input_file> <output_file> it_max it_mid\n",argz[0]);
        return 1;
    }

    char* input = argz[1];
    char* output = argz[2];

    it_max = strtol(argz[3], 0, 10);
    it_mid = strtol(argz[4], 0, 10);
}

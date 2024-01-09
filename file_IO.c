#include <stdio.h>

#include "file_IO.h"

void Read_file(const char* file_name)
{
    FILE* file = fopen(file_name, "r");
    if (!file) {fprintf(stderr, "Error: File does not exist!"); exit(1);}

    int system_size[3];
    fread(system_size, sizeof(int), 3, file);
}


void Write_file(const char* file_name)
{
    
}

void Initialize_parameters()
{
    
}
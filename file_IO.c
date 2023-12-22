#include <stdio.h>

#include "file_IO.h"

void Read_file(const char* file_name)
{
    FILE* file = fopen(file_name, "r");
    if (!file) {fprintf(stderr, "Error: File does not exist!"); exit(1);}
}


void Write_file(const char* file_name)
{
    
}
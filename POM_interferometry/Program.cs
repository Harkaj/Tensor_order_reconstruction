using System;
using System.Diagnostics;
using Class_library;

namespace POM_interferometry;

public class Program
{
    static int Main(string[] args)
    {
        if (args.Length != 2)
        {
            Console.WriteLine("Please enter the file containing the director field and cell parameters");
            Console.WriteLine("Please use form: POM_interferometry.exe [Director_field_file] [Parameters_file]");
            return 1;
        }
        
        Interferometry run = new Interferometry(args[0], args[1]);
        double[,] II = run.Jones_matrix_all_beams();

        IO_functions.GNUplot_heatmap_from_array("GNUplot", "Interferometry", II);
        Console.WriteLine("{0}  {1}", args[0], args[1]);
        
        return 0;
    }
}

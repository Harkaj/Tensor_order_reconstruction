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
        Stopwatch timer = new Stopwatch();
        timer.Start();
        Interferometry run = new Interferometry(args[0], args[1]);
        double[,] II = run.Jones_matrix_all_beams_parallel();

        IO_functions.GNUplot_heatmap_from_array("GNUplot", "Interferometry", II, true);
        timer.Stop();
        Console.WriteLine("{0}", timer.Elapsed.ToString());
        
        return 0;
    }
}

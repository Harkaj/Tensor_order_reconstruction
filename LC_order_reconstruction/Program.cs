using System;
using Class_library;
using System.Threading;
using System.Diagnostics;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;

namespace LC_order_reconstruction;
// See https://aka.ms/new-console-template for more information

public class Program
{
    const int MAJOR = 0, MINOR = 11, PATCH = 1;
    static int Main(string[] args)
    {
        #region Initial output and parameters

        Version LC_ver = new Version(MAJOR, MINOR, PATCH);
        Console.WriteLine("LC_order_reconstruction program for simulating liquid crystals and lipid bilayers, ver. {0}", LC_ver);
        Directory.SetCurrentDirectory(Path.Combine("bin", "Debug", "net8.0"));
        
        string function = "START";
        bool multirun = false;
        int run_count = 0;
        Stopwatch timer = new Stopwatch();

        #endregion

        while (function != "")
        {
            #region Run selection or multirun setup

            if (multirun)
            {
                switch (function)
                {
                    case "LC":
                        multirun = System_functions.Overwrite_file_parameters_output("Parameters.yml", run_count);
                        break;
                    case "LB":
                        multirun = System_functions.Overwrite_file_parameters_output("Parameters_lipids.yml", run_count);
                        break;
                    case "POV":
                    case "GNU":
                        multirun = System_functions.Overwrite_file_parameters_output("Output.yml", run_count);
                        break;
                    default:
                        multirun = System_functions.Overwrite_file_parameters_output("Parameters.yml", run_count);
                        break;
                }
                if (!multirun) 
                { 
                    timer.Stop(); 
                    Console.WriteLine("Done! Time needed: {0}", timer.Elapsed);
                    continue; 
                }
            }
            else
            {
                Console.WriteLine("Please select a calculation. Write M for repeated runs. Currently available:");
                Console.Write("LC (liquid crystal), LB (lipid bilayer), POV (POVray), GNU (GNUplot), C (copy), T (test) or simply press Enter to exit: ");
                function = Console.ReadLine();
                run_count = 0;
                timer.Restart();
                Console.Write(DateTime.Now.ToString("[HH:mm]: "));
            }

            #endregion

            #region Functions

            switch (function)
            {
                case "LC":
                    Q_tensor Q = new Q_tensor("Parameters.yml");
                    Iteration.Liquid_crystal(Q, "Parameters.yml");
                    break;
                case "LB":
                    Lipid_bilayer L = new Lipid_bilayer("Parameters_lipids.yml", "Parameters_lipids.yml");
                    Iteration.Lipids(L, "Parameters_lipids.yml");
                    break;
                case "POV":
                    Console.WriteLine("Running POVray method for visualisation");
                    IO_functions.POVray_output("Output.yml", multirun, run_count);
                    break;
                case "GNU":
                    Console.WriteLine("Running GNUplot method for visualisation");
                    Q_tensor gnu = new Q_tensor("Parameters.yml");
                    IO_functions.GNUplot_heatmap_from_Q_tensor("GNUplot", "Output.yml", gnu, ["RED" , "GREEN" , "BLUE" , "PURPLE"], false);
                    break;
                case "C":
                    Console.WriteLine("Copying simulation files for later use");
                    IO_functions.Parse_copy_settings("Output.yml", out string dir_origin, out string dir_copy, out string name_origin, out string name_copy, out bool copy_over);
                    System_functions.Copy_files(dir_origin, dir_copy, name_origin, name_copy, copy_over);
                    break;
                case "M":
                    Console.Write("Please select calculation type you wish to repeat (same options):");
                    function = Console.ReadLine();
                    Console.Write("Progress: ");
                    multirun = true;
                    break;
                case "T":
                    Console.WriteLine("Testing methods");
                    //Q_tensor test = new Q_tensor("Test.yml");
                    //IO_functions.POVray_output(Path.Combine("MINIMIZATION", "Q"), "POVray", "Output.yml");
                    //IO_functions.GNUplot_heatmap_from_Q_tensor("TEST", "Plane", "a", "Output.yml", test, patterns, colours);
                    break;
                default:
                    break;
            }
            if (multirun) { run_count++; Console.Write("#"); }
            else { timer.Stop(); Console.WriteLine("Done! Time needed: {0}", timer.Elapsed); }

            #endregion
        }
        
        return 0;
    }
}

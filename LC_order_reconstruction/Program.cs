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
    const int MAJOR = 0, MINOR = 10, PATCH = 4;
    static int Main(string[] args)
    {
        Version LC_ver = new Version(MAJOR, MINOR, PATCH);
        Console.WriteLine("LC_order_reconstruction program for simulating liquid crystals and lipid bilayers, ver. {0}", LC_ver);
        
        Console.WriteLine("Please select a calculation. Currently available:");
        Console.Write("LC (liquid crystal), LB (lipid bilayer), POV (POVray), GNU (GNUplot), C (copy), T (test), or simply press Enter to exit: ");
        string function = Console.ReadLine();
        Stopwatch timer = new Stopwatch();

        while (function != "")
        {
            timer.Restart();
            Console.Write(DateTime.Now.ToString("[HH:mm]: "));
            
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
                    IO_functions.POVray_output(Path.Combine("LIPIDS", "MINIMIZATION", "Q"), "POVray", "Output.yml");
                    //IO_functions.POVray_output(Path.Combine("TEST", "POV"), "Parameters.yml", "POVray", "Output.yml");
                    break;
                case "GNU":
                    Console.WriteLine("Running GNUplot method for visualisation");
                    Q_tensor gnu = new Q_tensor("Parameters.yml");
                    IO_functions.GNUplot_heatmap_from_Q_tensor("GNUplot", "Output.yml", gnu, ["GREEN" , "RED" , "BLUE" , "PURPLE"], false);
                    break;
                case "C":
                    Console.WriteLine("Copying simulation files for later use");
                    IO_functions.Parse_copy_settings("Output.yml", out string dir_in, out string dir_out, out string name_in, out string name_out, out bool copy_over);
                    System_functions.Copy_files(dir_in, dir_out, name_in, name_out, copy_over);
                    break;
                case "T":
                    Console.WriteLine("Testing methods");
                    Q_tensor test = new Q_tensor("Test.yml");
                    //IO_functions.POVray_output(Path.Combine("MINIMIZATION", "Q"), "POVray", "Output.yml");
                    //IO_functions.GNUplot_heatmap_from_Q_tensor("TEST", "Plane", "a", "Output.yml", test, patterns, colours);
                    break;
                default:
                    break;
            }

            timer.Stop();
            Console.WriteLine("Done! Time needed: {0}", timer.Elapsed);
            Console.WriteLine("Please select whether you wish to run another calculation. Currently available:");
            Console.Write("LC (liquid crystal), LB (lipid bilayer), POV (POVray), GNU (GNUplot), C (copy), T (test) or simply press Enter to exit: ");
            function = Console.ReadLine();
        }
        
        return 0;
    }
}

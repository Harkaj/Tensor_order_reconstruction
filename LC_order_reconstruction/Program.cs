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
    const int MAJOR = 0, MINOR = 10, PATCH = 1;
    static int Main(string[] args)
    {
        Version LC_ver = new Version(MAJOR, MINOR, PATCH);
        Console.WriteLine("LC_order_reconstruction program for simulating liquid crystals and lipid bilayers, ver. {0}", LC_ver);
        
        Stopwatch timer = new Stopwatch();
        string system = IO_functions.Determine_physical_system("Parameters.yml");

        while (system != "")
        {
            timer.Restart();
            
            switch (system)
            {
                case "LIQUID_CRYSTAL":
                    Q_tensor Q = new Q_tensor("Parameters.yml");
                    Iteration.Liquid_crystal(Q, "Parameters.yml");
                    break;
                case "LIPID_BILAYER":
                    Lipid_bilayer L = new Lipid_bilayer("Parameters_lipids.yml", "Parameters_lipids.yml");
                    Iteration.Lipids(L, "Parameters_lipids.yml");
                    break;
                case "POVRAY":
                    Console.WriteLine("Running POVray method for visualisation");
                    IO_functions.POVray_output(Path.Combine("MINIMIZATION", "Q"), "POVray", "Output.yml");
                    /*Q_tensor aa = new Q_tensor("Parameters.yml", Path.Combine("TEST", "Torus", "200.txt"), Path.Combine("TEST", "Torus", "type200.txt"));
                    IO_functions.Text_critical_beta(Path.Combine("TEST", "POV"), "beta", ".txt", aa, 0.8);
                    IO_functions.Text_point_type(Path.Combine("TEST", "POV"), "type", ".txt", aa, Q_tensor.FROZEN);
                    IO_functions.Text_sb_twist_parameters(Path.Combine("TEST", "POV"), "sb_tw", ".txt", aa, 1000, 200);
                    IO_functions.POVray_output(Path.Combine("TEST", "POV"), "Parameters.yml", "POVray", "Output.yml");*/
                    break;
                case "GNUPLOT":
                    Console.WriteLine("Running GNUplot method for visualisation");
                    Q_tensor gnu = new Q_tensor("Parameters.yml");
                    IO_functions.GNUplot_heatmap_from_Q_tensor("GNUplot", "Output.yml", gnu, ["GREEN" , "RED" , "BLUE" , "PURPLE"]);
                    break;
                case "TEST":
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
            Console.Write("LIQUID_CRYSTAL, LIPID_BILAYER, POVRAY, GNUPLOT, TEST, or simply press Enter to exit: ");
            system = Console.ReadLine();
        }
        
        return 0;
    }
}

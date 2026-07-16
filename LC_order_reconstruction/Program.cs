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
    const int MAJOR = 0, MINOR = 9, PATCH = 3;
    static int Main(string[] args)
    {
        Version LC_ver = new Version(MAJOR, MINOR, PATCH);
        Console.WriteLine("LC_order_reconstruction program for simulating liquid crystals and lipid bilayers, ver. {0}", LC_ver);
            
        if (args.Length < 1)
        {
            //Console.WriteLine("Please enter the file containing the system parameters");
            //Console.WriteLine("Please use form: LC_order_reconstruction.exe [Parameters_file] [Tensor_file (if used)]");
            //return 1;
        }

        string system = IO_functions.Determine_physical_system("Parameters.yml");
        switch (system)
        {
            case "LIQUID_CRYSTAL":
                Q_tensor Q = new Q_tensor("Parameters.yml", Path.Combine("MINIMIZATION", "Tensors", "Tensor_field_final.txt"));
                Iteration.Liquid_crystal(Q, "Parameters.yml");
                break;
            case "LIPID_BILAYER":
                Lipid_bilayer L = new Lipid_bilayer("Parameters_lipids.yml", "Parameters_lipids.yml");
                Iteration.Lipids(L, "Parameters_lipids.yml");
                break;
            case "POVRAY":
                string[] files = Directory.GetFiles("betas", "*.txt");
                string[] file_params = Directory.GetFiles("betas", "*.md");
                IO_functions.Parse_POVray_output_settings("POVray.yml", out bool two_D, out bool beta, out bool n, out bool zoom_in, 
                                                    out int factor, out int N_r, out int plane_n, out int zoom1, out int zoom2, out int zoom_size);
                System_functions.Delete_files("POVray", "*.pov");
                
                int count = 1;
                foreach (string file in files)
                {
                    string filename = "Script_" + count.ToString() + ".pov";
                    IO_functions.POVray_output("POVray", file, file_params[0], filename, two_D, beta, n, zoom_in, factor, N_r, plane_n, zoom1, zoom2, zoom_size);
                    count++;
                }
                
                break;
            case "TEST":
                Q_tensor test = new Q_tensor("Parameters.yml", Path.Combine("MINIMIZATION", "Tensors", "Tensor_field_final.txt"));
                IO_functions.Text_sb_twist_parameters("TEST", "SB_twist_parameters", ".txt", test, 50.0);
                break;
            default:
                break;
        }
        
        /*Console.Write("Please choose which simulation to run (1 for Liquid crystals, 2 for Lipid bilayers, 0 is reserved for testing): ");
        string selection = Console.ReadLine();
        switch (selection)
        {
            case "1":
                Q_tensor Q = new Q_tensor("Parameters.yml", Path.Combine("MINIMIZATION", "Tensors", "Tensor_field_final.txt"));
                Iteration.Liquid_crystal(Q, "Parameters.yml");
                break;
            case "2":
                Lipid_bilayer L = new Lipid_bilayer("Parameters_lipids.yml", "Parameters_lipids.yml");
                Iteration.Lipids(L, "Parameters_lipids.yml");
                break;
            case "0":
                Q_tensor test = new Q_tensor("Parameters.yml", Path.Combine("MINIMIZATION", "Tensors", "Tensor_field_final.txt"));
                IO_functions.Text_sb_twist_parameters("TEST", "SB_twist_parameters", ".txt", test, 50.0);
                break;
            default:
                break;
        }*/
        
        return 0;
    }
}

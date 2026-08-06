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
    const int MAJOR = 0, MINOR = 9, PATCH = 6;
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

        string system = IO_functions.Determine_physical_system("Test.yml");
        switch (system)
        {
            case "LIQUID_CRYSTAL":
                Q_tensor Q = new Q_tensor("Parameters.yml", Path.Combine("TEST", "rezultat.txt"), Path.Combine("TEST", "matter_type.txt"));
                Iteration.Liquid_crystal(Q, "Parameters.yml");
                break;
            case "LIPID_BILAYER":
                Lipid_bilayer L = new Lipid_bilayer("Parameters_lipids.yml", "Parameters_lipids.yml");
                Iteration.Lipids(L, "Parameters_lipids.yml");
                break;
            case "POVRAY":
                IO_functions.POVray_output(Path.Combine("MINIMIZATION", "Q_S"), Path.Combine("MINIMIZATION", "Q", "0.txt"), "POVray", "POVray.yml");
                break;
            case "TEST":
                Q_tensor test = new Q_tensor("Test.yml", Path.Combine("TEST", "test_result.txt"));//, Path.Combine("TEST", "matter_type.txt"));
                //IO_functions.Text_Q_field_with_P("TEST", "Q", ".txt", test);
                //IO_functions.Text_point_type("TEST", "0", ".txt", test, Q_tensor.FROZEN);
                //IO_functions.Text_Q_field_with_P("TEST", "test_result", ".txt", test);
                //IO_functions.Binary_16bit_scalar_field("", "", "", test.Q1, false, test.Nx, test.Ny, test.Nz);
                IO_functions.Text_sb_twist_parameters("TEST", "SB_twist_parameters", ".txt", test, 1000.0, 130.0);
                IO_functions.Binary_16bit_scalar_field("TEST", "Splay_bend", ".df3", test.Q1, false, test.Nx, test.Ny, test.Nz);
                //IO_functions.POVray_output("TEST", Path.Combine("TEST", "test_result.txt"), "POVray", "POVray.yml");
                break;
            default:
                break;
        }
        
        return 0;
    }
}

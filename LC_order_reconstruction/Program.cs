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
    const int MAJOR = 0, MINOR = 6, PATCH = 3;
    static int Main(string[] args)
    {
        Version LC_ver = new Version(MAJOR, MINOR, PATCH);
        Console.WriteLine("LC_order_reconstruction program for simulating liquid crystal, ver. {0}", LC_ver);
            
        if (args.Length < 1)
        {
            Console.WriteLine("Please enter the file containing the system parameters");
            Console.WriteLine("Please use form: LC_order_reconstruction.exe [Parameters_file] [Tensor_file (if used)]");
            //return 1;
        }
        
        //Q_tensor Q = new Q_tensor("Parameters.yml", "Parameters.yml", true);//Path.Combine("MINIMIZATION", "Tensors", "Tensor_field_final.txt"), false);
        //Iteration.Liquid_crystal(Q, "Parameters.yml");

        Lipid_bilayer L = new Lipid_bilayer("Parameters_lipids.yml", "Parameters_lipids.yml", true);
        Iteration.Lipids(L, "Parameters_lipids.yml");
        
        return 0;
    }
}


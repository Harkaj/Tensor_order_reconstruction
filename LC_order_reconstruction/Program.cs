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
    const int MAJOR = 0, MINOR = 5, PATCH = 3;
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
        
        
        string method = IO_functions.Determine_minimization_method("Parameters.yml");
        if (method == "MINIMIZATION")
        {
            Q_tensor Q = new Q_tensor("Parameters.yml", "Parameters.yml", true);
            Minimization min = new Minimization(Q);
            min.Iteration("Parameters.yml");
        }
        if (method == "TIME_EVOLUTION")
        {
            Q_tensor Q = new Q_tensor(Path.Combine("Tensors", "Tensor_field_final.txt"), "Parameters.yml", false);
            Time_evolution t_e = new Time_evolution(Q);
            t_e.Iteration("Parameters.yml");            
        }

        return 0;
    }
}


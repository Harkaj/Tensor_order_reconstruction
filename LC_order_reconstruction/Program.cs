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
    const int MAJOR = 0, MINOR = 4, PATCH = 0;
    static int Main(string[] args)
    {
        Version LC_ver = new Version(MAJOR, MINOR, PATCH);
        Console.WriteLine("LC_order_reconstruction program for simulating liquid crystal, ver. {0}", LC_ver);
            
        if (args.Length < 1)
        {
            Console.WriteLine("Please enter the file containing the system parameters");
            Console.WriteLine("Please use form: LC_order_reconstruction.exe [Parameters_file] [Tensor_file (if used)]");
            return 1;
        }
        
        
        string method = IO_functions.Determine_minimization_method("Parameters.yml");
        if (method == "MINIMIZATION")
        {
            Parameters P = new Parameters("Parameters.yml");
            Q_tensor Q = new Q_tensor("Parameters.yml", true, P.tt);
            P.Dimensions(Q.Nx, Q.Ny, Q.Nz);
            Q.Simulation_setup("Parameters.yml");

            Minimization min = new Minimization(Q, P, P.it_out);
            min.Iteration();
        }
        if (method == "TIME_EVOLUTION")
        {
            Parameters P = new Parameters("Parameters.yml");
            Q_tensor Q = new Q_tensor(Path.Combine("Tensors", "Tensor_field_final.txt"), false, P.tt);
            P.Dimensions(Q.Nx, Q.Ny, Q.Nz);
            Q.Simulation_setup("Parameters.yml", false);

            Time_evolution t_e = new Time_evolution(Q, P, P.it_out);
            t_e.Iteration();            
        }

        return 0;
    }
}


using System;
using Class_library;
using System.Threading;

namespace LC_order_reconstruction;
// See https://aka.ms/new-console-template for more information

public class Program
{
    static int Main(string[] args)
    {
        if (args.Length != 2)
        {
            Console.WriteLine("Please enter the file containing the system parameters");
            Console.WriteLine("Please use form: LC_order_reconstruction.exe [Parameters_file] [Tensor_file (if used)]");
            return 1;
        }

        Parameters P = new Parameters(args[0]);
        Q_tensor Q = new Q_tensor(args[0], true, P.tt);
        Q.Simulation_setup(args[0]);

        Minimization min = new Minimization(Q, P, 1000);
        min.Iteration();
        
        Console.WriteLine("Hello, World!");

        return 0;
    }
}


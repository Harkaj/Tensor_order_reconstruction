using System;
using System.Threading;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Class_library;

public static class Iteration
{
    private static Stopwatch ?timer;
    
    public static void Liquid_crystal(Q_tensor Q, string file)
    {
        string dir = IO_functions.Determine_minimization_method(file);
        Starting_output_setup(file, dir, Q);

        IO_functions.Text_Q_field_with_P(Path.Combine(dir, "Tensors"), "Tensor_field_start", ".txt", Q);
        Console.WriteLine("Running {0} method for liquid crystals ({1} steps)", dir.ToLower(), Q.P.itmax);
        Console.Write("Progress: [                    ]\rProgress: [");

        timer = new Stopwatch();
        timer.Start();

        #region Iteration

        for (int i = 0; i <= Q.P.itmax; i++)
        {
            if (dir == "MINIMIZATION")
            {
                Q_iteration.Minimization(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, Q.Q_type, Q.Q1_n, Q.Q2_n, Q.Q3_n, Q.Q4_n, Q.Q5_n, Q.Q1_i, Q.Q2_i, Q.Q3_i, Q.Q4_i, Q.Q5_i, 
                                    Q.Nx, Q.Ny, Q.Nz, Q.P.t, Q.P.dx, Q.P.dy, Q.P.dz, Q.P.w, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.kor);
            }
            if (dir == "TIME_EVOLUTION")
            {
                Q_iteration.Time_evolution(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, Q.Q_type, Q.Q1_n, Q.Q2_n, Q.Q3_n, Q.Q4_n, Q.Q5_n, Q.Q1_i, Q.Q2_i, Q.Q3_i, Q.Q4_i, Q.Q5_i, 
                                    Q.Nx, Q.Ny, Q.Nz, Q.P.t, Q.P.dx, Q.P.dy, Q.P.dz, Q.P.w, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.dt, Q.P.gamma);
            }
            
            Tensor_field_arrays_clone(out Q.Q1, out Q.Q2, out Q.Q3, out Q.Q4, out Q.Q5, Q.Q1_n, Q.Q2_n, Q.Q3_n, Q.Q4_n, Q.Q5_n);

            if ((i + 1) % ((int)(Q.P.itmax / 20)) == 0) { Console.Write("#"); }
            if (Q.P.it_out > 0 && (i + 1) % Q.P.it_out == 0) { Snapshot_output(dir, Q, i); }
        }

        #endregion

        timer.Stop();
        Console.WriteLine("] Time needed: " + timer.Elapsed);
        Final_output(dir, Q);
        IO_functions.Text_Q_field_with_P(Path.Combine(dir, "Tensors"), "Tensor_field_final", ".txt", Q);
    }

    public static void Lipids(Lipid_bilayer L, string file)
    {
        string dir = "LIPIDS";
        string dir2 = IO_functions.Determine_minimization_method(file);
        dir = Path.Combine(dir, dir2);
        Starting_output_setup(file, dir, L);
        System_functions.Delete_files(Path.Combine(dir, "QTensors"), "*.txt");
        System_functions.Delete_files(Path.Combine(dir, "LTensors"), "*.txt");

        IO_functions.Text_Q_field_with_P(Path.Combine(dir, "QTensors"), Path.Combine(dir, "LTensors"), "Tensor_field_start", ".txt", L);
        Console.WriteLine("Running {0} method for lipids ({1} steps)", dir2.ToLower(), L.P.itmax);
        Console.Write("Progress: [                     ]\rProgress: [");

        timer = new Stopwatch();
        timer.Start();

        #region Iteration
        int boom = 0;

        for (int i = 0; i <= L.P.itmax; i++)
        {
            if (dir.Contains("MINIMIZATION")) { boom = Q_iteration.Minimization(L); }
            if (dir.Contains("TIME_EVOLUTION")) { Q_iteration.Time_evolution(L); }
            if (boom > 0) { Snapshot_output(dir, L, i); break; }
            
            Tensor_field_arrays_clone(out L.Q1, out L.Q2, out L.Q3, out L.Q4, out L.Q5, L.Q1_n, L.Q2_n, L.Q3_n, L.Q4_n, L.Q5_n);
            Tensor_field_arrays_clone(out L.L1, out L.L2, out L.L3, out L.L4, out L.L5, L.L1_n, L.L2_n, L.L3_n, L.L4_n, L.L5_n);

            if ((i + 1) % ((int)(L.P.itmax / 20)) == 0) { Console.Write("#"); }
            if (L.P.it_out > 0 && (i + 1) % L.P.it_out == 0) { Snapshot_output(dir, L, i); }
        }

        #endregion

        timer.Stop();
        Console.WriteLine("] Time needed: " + timer.Elapsed);
        Final_output(dir, L);
        IO_functions.Text_Q_field_with_P(Path.Combine(dir, "QTensors"), Path.Combine(dir, "LTensors"), "Tensor_field_final", ".txt", L);
    }

    private static void Starting_output_setup(string file, string dir, Q_tensor Q)
    {
        System_functions.Check_directory_existence(dir);
        System_functions.Check_directory_existence(Path.Combine(dir, "S"));
        System_functions.Check_directory_existence(Path.Combine(dir, "Beta"));
        System_functions.Check_directory_existence(Path.Combine(dir, "Tensors"));
        System_functions.Check_directory_existence(Path.Combine(dir, "Directors"));

        IO_functions.Parse_output_settings(file, out bool overwrite, out string plane, out int n_plane, out int skip_points);
        if (!System_functions.Check_file_exists(Path.Combine(dir, "S"), "*.gp") || overwrite) 
        {
            IO_functions.GNUplot_points_2D(Path.Combine(dir, "S"), Q.Nx, Q.Ny); 
        }
        if (!System_functions.Check_file_exists(Path.Combine(dir, "Beta"), "*.gp") || overwrite) 
        {
            IO_functions.GNUplot_points_2D(Path.Combine(dir, "Beta"), Q.Nx, Q.Ny); 
        }
        if (!System_functions.Check_file_exists(Path.Combine(dir, "Directors"), "*.gp") || overwrite) 
        {
            IO_functions.GNUplot_director_field(Path.Combine(dir, "Directors"), plane, Q.Nx, Q.Ny, Q.Nz, n_plane, skip_points); 
        }

        System_functions.Delete_files(Path.Combine(dir, "S"), "*.txt");
        System_functions.Delete_files(Path.Combine(dir, "Beta"), "*.txt");
        System_functions.Delete_files(Path.Combine(dir, "Tensors"), "*.txt");
        System_functions.Delete_files(Path.Combine(dir, "Directors"), "*.txt");
    }
    private static void Snapshot_output(string dir, Q_tensor Q, int i)
    {
        string filename = "S" + (i + 1);
        IO_functions.Text_critical_S(Path.Combine(dir, "S"), filename, ".txt", Q, Parameters.S_c);
        filename = "Beta" + (i + 1);
        IO_functions.Text_critical_beta(Path.Combine(dir, "Beta"), filename, ".txt", Q, Parameters.beta_c);
        filename = "Tensor_field" + (i + 1);
        IO_functions.Text_Q_field_with_P(Path.Combine(dir, "Tensors"), filename, ".txt", Q);
        filename = "Director_field" + (i + 1);
        IO_functions.Text_n_field(Path.Combine(dir, "Directors"), filename, ".txt", Q);
    }
    private static void Snapshot_output(string dir, Lipid_bilayer L, int i)
    {
        string filename = "S" + (i + 1);
        IO_functions.Text_critical_S(Path.Combine(dir, "S"), filename, ".txt", L, Parameters.S_c);
        filename = "Beta" + (i + 1);
        IO_functions.Text_critical_beta(Path.Combine(dir, "Beta"), filename, ".txt", L, Parameters.beta_c);
        filename = "Tensor_field" + (i + 1);
        IO_functions.Text_Q_field_with_P(Path.Combine(dir, "QTensors"), Path.Combine(dir, "LTensors"), filename, ".txt", L);
        filename = "Director_field" + (i + 1);
        IO_functions.Text_n_field(Path.Combine(dir, "Directors"), filename, ".txt", L);
    }
    private static void Final_output(string dir, Q_tensor Q)
    {
        IO_functions.Text_critical_S(Path.Combine(dir, "S"), "S_final", ".txt", Q, Parameters.S_c);
        IO_functions.Text_critical_beta(Path.Combine(dir, "Beta"), "Beta_final", ".txt", Q, Parameters.beta_c);
        IO_functions.Text_n_field(Path.Combine(dir, "Directors"), "Director_field_final", ".txt", Q);
    }

    private static void Tensor_field_arrays_clone(out double[,,] Q1, out double[,,] Q2, out double[,,] Q3, out double[,,] Q4, out double[,,] Q5, 
                                                    double[,,] Q1_n, double[,,] Q2_n, double[,,] Q3_n, double[,,] Q4_n, double[,,] Q5_n)
    {
        Q1 = (double[,,])Q1_n.Clone();
        Q2 = (double[,,])Q2_n.Clone();
        Q3 = (double[,,])Q3_n.Clone();
        Q4 = (double[,,])Q4_n.Clone();
        Q5 = (double[,,])Q5_n.Clone();
    }
}
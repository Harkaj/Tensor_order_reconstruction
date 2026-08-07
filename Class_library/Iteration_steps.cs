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
        IO_functions.Text_point_type(dir, "insert", ".txt", Q, Q_tensor.FROZEN);
        Console.WriteLine("Running {0} method for liquid crystals ({1} steps)", dir.ToLower(), Q.P.itmax);
        Console.Write("Progress: [                    ]\rProgress: [");
        timer = new Stopwatch();
        timer.Start();

        #region Iteration

        for (int i = 0; i <= Q.P.itmax; i++)
        {
            if ((i + 1) % ((int)(Q.P.itmax / 20)) == 0) { Console.Write("#"); }
            if (Q.P.it_out > 0 && i % Q.P.it_out == 0) { System_state_output(dir, Q, i); }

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
        }

        #endregion

        timer.Stop();
        Console.WriteLine("] Time needed: " + timer.Elapsed);
        System_state_output(dir, Q, Q.P.itmax);
        Empty_file_cleanup(dir, Q);
    }

    public static void Liquid_crystal2(Q_tensor Q, string file)
    {
        string dir = "TEST";
        string dir2 = IO_functions.Determine_minimization_method(file);
        dir = Path.Combine(dir, dir2);
        Starting_output_setup(file, dir, Q);
        Console.WriteLine("Running {0} (test) method for liquid crystals ({1} steps)", dir.ToLower(), Q.P.itmax);
        Console.Write("Progress: [                    ]\rProgress: [");
        timer = new Stopwatch();
        timer.Start();

        #region Iteration

        for (int i = 0; i <= Q.P.itmax; i++)
        {
            if ((i + 1) % ((int)(Q.P.itmax / 20)) == 0) { Console.Write("#"); }
            if (Q.P.it_out > 0 && i % Q.P.it_out == 0) { System_state_output(dir, Q, i); }

            Q_iteration.Liquid_crystal(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, Q.Q_type, Q.Q1_n, Q.Q2_n, Q.Q3_n, Q.Q4_n, Q.Q5_n, Q.Q1_i, Q.Q2_i, Q.Q3_i, Q.Q4_i, Q.Q5_i, 
                                    Q.Nx, Q.Ny, Q.Nz, Q.P.t, Q.P.dx, Q.P.dy, Q.P.dz, Q.P.w, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.kor, Q.P.dt, Q.P.gamma, dir2);
        }

        #endregion

        timer.Stop();
        Console.WriteLine("] Time needed: " + timer.Elapsed);
        System_state_output(dir, Q, Q.P.itmax);
    }

    public static void Lipids(Lipid_bilayer L, string file)
    {
        string dir = "LIPIDS";
        string dir2 = IO_functions.Determine_minimization_method(file);
        dir = Path.Combine(dir, dir2);
        Starting_output_setup(file, dir, L);
        Starting_output_setup_L(file,dir, L);

        Console.WriteLine("Running {0} method for lipids ({1} steps)", dir2.ToLower(), L.P.itmax);
        Console.Write("Progress: [                     ]\rProgress: [");
        timer = new Stopwatch();
        timer.Start();

        #region Iteration

        for (int i = 0; i <= L.P.itmax; i++)
        {
            if ((i + 1) % ((int)(L.P.itmax / 20)) == 0) { Console.Write("#"); }
            if (L.P.it_out > 0 && i % L.P.it_out == 0) { System_state_output(dir, L, i); }

            Q_iteration.Lipid_bilayer(L, dir2);
        }

        #endregion

        timer.Stop();
        Console.WriteLine("] Time needed: " + timer.Elapsed);
        System_state_output(dir, L, L.P.itmax);
        Empty_file_cleanup(dir, L);
    }

    private static void Starting_output_setup(string file, string dir, Q_tensor Q)
    {
        System_functions.Check_directory_existence(dir);
        System_functions.Check_directory_existence(Path.Combine(dir, Q.dir.Q));
        System_functions.Check_directory_existence(Path.Combine(dir, Q.dir.n));
        System_functions.Check_directory_existence(Path.Combine(dir, Q.dir.S));
        System_functions.Check_directory_existence(Path.Combine(dir, Q.dir.beta));

        IO_functions.Parse_output_settings(file, out bool overwrite, out string plane, out int n_plane, out int skip_points);
        if (!System_functions.Check_file_existence(Path.Combine(dir, Q.dir.S), "*.gp") || overwrite) 
        {
            IO_functions.GNUplot_points_2D(Path.Combine(dir, Q.dir.S), Q.Nx, Q.Ny); 
        }
        if (!System_functions.Check_file_existence(Path.Combine(dir, Q.dir.beta), "*.gp") || overwrite) 
        {
            IO_functions.GNUplot_points_2D(Path.Combine(dir, Q.dir.beta), Q.Nx, Q.Ny); 
        }
        if (!System_functions.Check_file_existence(Path.Combine(dir, Q.dir.n), "*.gp") || overwrite) 
        {
            IO_functions.GNUplot_director_field(Path.Combine(dir, Q.dir.n), plane, Q.Nx, Q.Ny, Q.Nz, n_plane, skip_points); 
        }

        System_functions.Delete_files(Path.Combine(dir, Q.dir.Q), "*.txt");
        System_functions.Delete_files(Path.Combine(dir, Q.dir.n), "*.txt");
        System_functions.Delete_files(Path.Combine(dir, Q.dir.S), "*.txt");
        System_functions.Delete_files(Path.Combine(dir, Q.dir.beta), "*.txt");

        IO_functions.Text_parameters_output(Path.Combine(dir, Q.dir.S), "Parameters.md", Q);
        IO_functions.Text_parameters_output(Path.Combine(dir, Q.dir.beta), "Parameters.md", Q);
    }
    private static void Starting_output_setup_L(string file, string dir, Lipid_bilayer L)
    {
        System_functions.Check_directory_existence(Path.Combine(dir, L.dir2.L));
        System_functions.Check_directory_existence(Path.Combine(dir, L.dir2.L_n));
        System_functions.Check_directory_existence(Path.Combine(dir, L.dir2.L_S));
        System_functions.Check_directory_existence(Path.Combine(dir, L.dir2.L_beta));

        IO_functions.Parse_output_settings(file, out bool overwrite, out string plane, out int n_plane, out int skip_points);
        if (!System_functions.Check_file_existence(Path.Combine(dir, L.dir2.L_S), "*.gp") || overwrite) 
        {
            IO_functions.GNUplot_points_2D(Path.Combine(dir, L.dir2.L_S), L.Nx, L.Ny); 
        }
        if (!System_functions.Check_file_existence(Path.Combine(dir, L.dir2.L_beta), "*.gp") || overwrite) 
        {
            IO_functions.GNUplot_points_2D(Path.Combine(dir, L.dir2.L_beta), L.Nx, L.Ny); 
        }
        if (!System_functions.Check_file_existence(Path.Combine(dir, L.dir2.L_n), "*.gp") || overwrite) 
        {
            IO_functions.GNUplot_director_field(Path.Combine(dir, L.dir2.L_n), plane, L.Nx, L.Ny, L.Nz, n_plane, skip_points); 
        }

        System_functions.Delete_files(Path.Combine(dir, L.dir2.L), "*.txt");
        System_functions.Delete_files(Path.Combine(dir, L.dir2.L_n), "*.txt");
        System_functions.Delete_files(Path.Combine(dir, L.dir2.L_S), "*.txt");
        System_functions.Delete_files(Path.Combine(dir, L.dir2.L_beta), "*.txt");

        IO_functions.Text_parameters_output(Path.Combine(dir, L.dir2.L_S), "Parameters.md", L);
        IO_functions.Text_parameters_output(Path.Combine(dir, L.dir2.L_beta), "Parameters.md", L);
    }
    private static void System_state_output(string dir, Q_tensor Q, int i)
    {
        string filename = i.ToString();
        IO_functions.Text_n_field(Path.Combine(dir, Q.dir.n), filename, ".txt", Q);
        IO_functions.Text_Q_field_with_P(Path.Combine(dir, Q.dir.Q), filename, ".txt", Q);
        IO_functions.Text_critical_S(Path.Combine(dir, Q.dir.S), filename, ".txt", Q, Parameters.S_c);
        IO_functions.Text_critical_beta(Path.Combine(dir, Q.dir.beta), filename, ".txt", Q, Parameters.beta_c);
    }
    private static void System_state_output(string dir, Lipid_bilayer L, int i)
    {
        string filename = i.ToString();
        IO_functions.Text_n_field(Path.Combine(dir, L.dir.n), Path.Combine(dir, L.dir2.L_n), filename, ".txt", L, 2);
        IO_functions.Text_Q_field_with_P(Path.Combine(dir, L.dir.Q), Path.Combine(dir, L.dir2.L), filename, ".txt", L);
        IO_functions.Text_critical_S(Path.Combine(dir, L.dir.S), Path.Combine(dir, L.dir2.L_S), filename, ".txt", L, Parameters.S_c, 2);
        IO_functions.Text_critical_beta(Path.Combine(dir, L.dir.beta), Path.Combine(dir, L.dir2.L_beta), filename, ".txt", L, Parameters.beta_c);
    }
    private static void Final_output(string dir, Q_tensor Q)
    {
        IO_functions.Text_sb_twist_parameters(Path.Combine(dir, "Other"), "SB_twist_parameters", ".txt", Q, 1000.0, 130.0);

    }
    private static void Empty_file_cleanup(string dir, Q_tensor Q)
    {
        string[] files = Directory.GetFiles(Path.Combine(dir, Q.dir.S), "*.txt");
        foreach (string file in files) { if (System_functions.Check_is_file_empty(file)) { File.Delete(file); } }

        files = Directory.GetFiles(Path.Combine(dir, Q.dir.beta), "*.txt");
        foreach (string file in files) { if (System_functions.Check_is_file_empty(file)) { File.Delete(file); } }
    }
    private static void Empty_file_cleanup(string dir, Lipid_bilayer L)
    {
        string[] files = Directory.GetFiles(Path.Combine(dir, L.dir.S), "*.txt"); 
        foreach (string file in files) { if (System_functions.Check_is_file_empty(file)) { File.Delete(file); } }

        files = Directory.GetFiles(Path.Combine(dir, L.dir.beta), "*.txt");
        foreach (string file in files) { if (System_functions.Check_is_file_empty(file)) { File.Delete(file); } }

        files = Directory.GetFiles(Path.Combine(dir, L.dir2.L_S), "*.txt");
        foreach (string file in files) { if (System_functions.Check_is_file_empty(file)) { File.Delete(file); } }

        files = Directory.GetFiles(Path.Combine(dir, L.dir2.L_beta), "*.txt");
        foreach (string file in files) { if (System_functions.Check_is_file_empty(file)) { File.Delete(file); } }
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
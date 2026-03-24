using System;
using System.Threading;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Class_library;

public class Minimization
{
    protected Q_tensor _Q;
    protected Stopwatch ?timer;

    public Minimization(Q_tensor Q)
    {
        this._Q = Q;
    }

    public virtual void Iteration(string file)
    {
        Starting_output_setup(file);
        IO_functions.Text_Q_field_with_P("Tensors", "Tensor_field_start", ".txt", _Q);
        Console.WriteLine("Running relaxation minimization method for liquid crystals ({0} steps)", _Q.P.itmax);
        Console.Write("Progress: [                    ]\rProgress: [");

        timer = new Stopwatch();
        timer.Start();

        #region Iteration

        for (int i = 0; i <= _Q.P.itmax; i++)
        {
            //Q_iteration.Minimization(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, _Q.Q_type, _Q.Q1_n, _Q.Q2_n, _Q.Q3_n, _Q.Q4_n, _Q.Q5_n, _Q.Q1_i, _Q.Q2_i, _Q.Q3_i, _Q.Q4_i, _Q.Q5_i, 
            //                    _Q.Nx, _Q.Ny, _Q.Nz, _Q.P.t, _Q.P.dx, _Q.P.dy, _Q.P.dz, _Q.P.w, _Q.E, _Q.P.delta_eps, _Q.P.AA, _Q.P.kor);
            
            Q_iteration.Minimization(_Q);

            _Q.Q1 = (double[,,])_Q.Q1_n.Clone();
            _Q.Q2 = (double[,,])_Q.Q2_n.Clone();
            _Q.Q3 = (double[,,])_Q.Q3_n.Clone();
            _Q.Q4 = (double[,,])_Q.Q4_n.Clone();
            _Q.Q5 = (double[,,])_Q.Q5_n.Clone();

            if ((i + 1) % ((int)(_Q.P.itmax / 20)) == 0) { Console.Write("#"); }
            if (_Q.P.it_out > 0 && (i + 1) % _Q.P.it_out == 0)
            {
                string filename = "Beta" + (i + 1) + ".txt";
                IO_functions.Text_critical_beta("Beta", filename, _Q, Parameters.beta_c);
                filename = "Director_field" + (i + 1);
                IO_functions.Text_n_field("Directors", filename, ".txt", _Q);
                filename = "Tensor_field" + (i + 1);
                IO_functions.Text_Q_field_with_P("Tensors", filename, ".txt", _Q);
            }
        }

        #endregion

        timer.Stop();
        Console.WriteLine("] Time needed: " + timer.Elapsed);
        Final_output();
    }

    public virtual void Iteration_lipids(string file)
    {
        string dir = "Lipids";
        Starting_output_setup(file, dir);
        Console.WriteLine("Running relaxation minimization method for lipids ({0} steps)", _Q.P.itmax);
        Console.Write("Progress: [                     ]\rProgress: [");

        timer = new Stopwatch();
        timer.Start();

        #region Iteration

        for (int i = 0; i <= _Q.P.itmax; i++)
        {
            Q_iteration.Minimization(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, _Q.Q_type, _Q.Q1_n, _Q.Q2_n, _Q.Q3_n, _Q.Q4_n, _Q.Q5_n, _Q.Q1_i, _Q.Q2_i, _Q.Q3_i, _Q.Q4_i, _Q.Q5_i, 
                                _Q.Nx, _Q.Ny, _Q.Nz, _Q.P.t, _Q.P.dx, _Q.P.dy, _Q.P.dz, _Q.P.w, _Q.E, _Q.P.delta_eps, _Q.P.AA, _Q.P.kor);
            
            _Q.Q1 = (double[,,])_Q.Q1_n.Clone();
            _Q.Q2 = (double[,,])_Q.Q2_n.Clone();
            _Q.Q3 = (double[,,])_Q.Q3_n.Clone();
            _Q.Q4 = (double[,,])_Q.Q4_n.Clone();
            _Q.Q5 = (double[,,])_Q.Q5_n.Clone();

            if ((i + 1) % ((int)(_Q.P.itmax / 20)) == 0) { Console.Write("#"); }
            if (_Q.P.it_out > 0 && (i + 1) % _Q.P.it_out == 0)
            {
                string filename = "Beta" + (i + 1) + ".txt";
                IO_functions.Text_critical_beta("Beta", filename, _Q, Parameters.beta_c);
                filename = "Director_field" + (i + 1);
                IO_functions.Text_n_field("Directors", filename, ".txt", _Q);
                filename = "Tensor_field" + (i + 1);
                IO_functions.Text_Q_field_with_P("Tensors", filename, ".txt", _Q);
            }
        }

        #endregion

        timer.Stop();
        Console.WriteLine("] Time needed: " + timer.Elapsed);
        Final_output(dir);

    }

    protected void Starting_output_setup(string file)
    {
        IO_functions.Parse_output_settings(file, out bool overwrite, out string plane, out int n_plane, out int skip_points);
        if (!System_functions.Check_file_exists("Beta", "*.gp") || overwrite)
        {
            IO_functions.GNUplot_beta_2D("Beta",_Q.Nx, _Q.Ny); 
        }
        if (!System_functions.Check_file_exists("Directors", "*.gp") || overwrite)
        {
            IO_functions.GNUplot_director_field("Directors", plane, _Q.Nx, _Q.Ny, _Q.Nz, n_plane, skip_points); 
        }

        System_functions.Delete_files("Beta", "*.txt");
        System_functions.Delete_files("Tensors", "*.txt");
        System_functions.Delete_files("Directors", "*.txt");
    }
    protected void Starting_output_setup(string file, string dir)
    {
        System_functions.Check_directory_existence(dir);
        System_functions.Check_directory_existence(Path.Combine(dir, "Beta"));
        System_functions.Check_directory_existence(Path.Combine(dir, "Directors"));
        System_functions.Check_directory_existence(Path.Combine(dir, "Tensors"));

        IO_functions.Parse_output_settings(file, out bool overwrite, out string plane, out int n_plane, out int skip_points);
        if (!System_functions.Check_file_exists(Path.Combine(dir, "Beta"), "*.gp") || overwrite) 
        {
            IO_functions.GNUplot_beta_2D(Path.Combine(dir, "Beta"),_Q.Nx, _Q.Ny); 
        }
        if (!System_functions.Check_file_exists(Path.Combine(dir, "Directors"), "*.gp") || overwrite) 
        {
            IO_functions.GNUplot_director_field(Path.Combine(dir, "Directors"), plane, _Q.Nx, _Q.Ny, _Q.Nz, n_plane, skip_points); 
        }

        System_functions.Delete_files(Path.Combine(dir, "Beta"), "*.txt");
        System_functions.Delete_files(Path.Combine(dir, "Tensors"), "*.txt");
        System_functions.Delete_files(Path.Combine(dir, "Directors"), "*.txt");
    }

    protected void Final_output()
    {
        IO_functions.Text_critical_beta("Beta", "Beta_final.txt", _Q, Parameters.beta_c);
        IO_functions.Text_n_field("Directors", "Director_field_final", ".txt", _Q);
        IO_functions.Text_Q_field_with_P("Tensors", "Tensor_field_final", ".txt", _Q);
    }
    protected void Final_output(string dir)
    {
        IO_functions.Text_critical_beta(Path.Combine(dir, "Beta"), "Beta_final.txt", _Q, Parameters.beta_c);
        IO_functions.Text_n_field(Path.Combine(dir, "Directors"), "Director_field_final", ".txt", _Q);
        IO_functions.Text_Q_field_with_P(Path.Combine(dir, "Tensors"), "Tensor_field_final", ".txt", _Q);
    }
}

public class Time_evolution : Minimization
{
    public Time_evolution(Q_tensor Q) : base(Q) { }
    
    public override void Iteration(string file)
    {
        string dir = "Time_evolution";
        Starting_output_setup(file, dir);
        Console.WriteLine("Running time evolution method ({0} steps)", _Q.P.itmax);
        Console.Write("Progress: [                     ]\rProgress: [");

        timer = new Stopwatch();
        timer.Start();

        #region Iteration

        for (int i = 0; i <= _Q.P.itmax; i++)
        {
            Q_iteration.Time_evolution(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, _Q.Q_type, _Q.Q1_n, _Q.Q2_n, _Q.Q3_n, _Q.Q4_n, _Q.Q5_n, 
                                _Q.Q1_i, _Q.Q2_i, _Q.Q3_i, _Q.Q4_i, _Q.Q5_i, _Q.Nx, _Q.Ny, _Q.Nz, 
                                _Q.P.t, _Q.P.dx, _Q.P.dy, _Q.P.dz, _Q.P.w, _Q.E, _Q.P.delta_eps, _Q.P.AA, _Q.P.dt, _Q.P.gamma);

            _Q.Q1 = (double[,,])_Q.Q1_n.Clone();
            _Q.Q2 = (double[,,])_Q.Q2_n.Clone();
            _Q.Q3 = (double[,,])_Q.Q3_n.Clone();
            _Q.Q4 = (double[,,])_Q.Q4_n.Clone();
            _Q.Q5 = (double[,,])_Q.Q5_n.Clone();

            if ((i + 1) % ((int)(_Q.P.itmax / 20)) == 0) { Console.Write("#"); }
            if (_Q.P.it_out > 0 && (i + 1) % _Q.P.it_out == 0)
            {
                string filename = "Beta" + (i + 1) + ".txt";
                IO_functions.Text_critical_beta(Path.Combine(dir, "Beta"), filename, _Q, Parameters.beta_c);
                filename = "Tensor_field" + (i + 1);
                IO_functions.Text_Q_field_with_P(Path.Combine(dir, "Tensors"), filename, ".txt", _Q);
                filename = "Director_field" + (i + 1);
                IO_functions.Text_n_field(Path.Combine(dir, "Directors"), filename, ".txt", _Q);
            }
        }
        
        #endregion

        #region Final IO

        timer.Stop();
        Console.WriteLine("] Time needed: " + timer.Elapsed);

        IO_functions.Text_critical_beta(Path.Combine(dir, "Beta"), "Beta_final.txt", _Q, Parameters.beta_c);
        IO_functions.Text_n_field(Path.Combine(dir, "Directors"), "Director_field_final", ".txt", _Q);
        IO_functions.Text_Q_field_with_P(Path.Combine(dir, "Tensors"), "Tensor_field_final", ".txt", _Q);

        #endregion
    } 

    public override void Iteration_lipids(string file)
    {
        
    }
}
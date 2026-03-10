using System;
using System.Threading;
using System.Diagnostics;

namespace Class_library;

public class Minimization
{
    protected readonly int _it_out;
    protected Q_tensor _Q;
    protected Parameters _P;

    protected Stopwatch ?timer;
    public int it_out { get { return this._it_out; } }

    public Minimization(Q_tensor Q, Parameters P, int it_out)
    {
        this._Q = Q;
        this._P = P;
        this._it_out = it_out;
    }

    public virtual void Iteration()
    {
        #region Starting IO setup

        if (!System_functions.Check_file_exists("Beta", "*.gp")) 
        {
            IO_functions.GNUplot_beta_2D("Beta",_Q.Nx, _Q.Ny); 
        }
        if (!System_functions.Check_file_exists("Directors", "*.gp")) 
        { 
            IO_functions.GNUplot_director_field("Directors", _Q.Nx, _Q.Ny, 98, 5); 
        }

        System_functions.Delete_files("Beta", "*.txt");
        System_functions.Delete_files("Tensors", "*.txt");
        System_functions.Delete_files("Directors", "*.txt");
        IO_functions.Text_Q_field_with_P("Tensors", "Tensor_field_start", ".txt", _Q, _P);
        Console.Write("Progress: [                     ]\rProgress: [");

        #endregion

        timer = new Stopwatch();
        timer.Start();

        #region Iteration

        for (int i = 0; i <= _P.itmax; i++)
        {
            Q_iteration.Minimization(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, _Q.Q_type, _Q.Q1_n, _Q.Q2_n, _Q.Q3_n, _Q.Q4_n, _Q.Q5_n, 
                                _Q.Q1_i, _Q.Q2_i, _Q.Q3_i, _Q.Q4_i, _Q.Q5_i, _Q.Nx, _Q.Ny, _Q.Nz, 
                                _P.t, _P.dx, _P.dy, _P.dz, _P.w, _Q.E, _P.delta_eps, _P.AA, _P.kor);
            
            _Q.Q1 = (double[,,])_Q.Q1_n.Clone();
            _Q.Q2 = (double[,,])_Q.Q2_n.Clone();
            _Q.Q3 = (double[,,])_Q.Q3_n.Clone();
            _Q.Q4 = (double[,,])_Q.Q4_n.Clone();
            _Q.Q5 = (double[,,])_Q.Q5_n.Clone();

            if ((i + 1) % ((int)(_P.itmax / 20)) == 0) { Console.Write("#"); }
            if (_it_out > 0 && (i + 1) % _it_out == 0)
            {
                string filename = "Beta" + (i + 1) + ".txt";
                IO_functions.Text_critical_beta("Beta", filename, _Q, Parameters.beta_c);
                filename = "Director_field" + (i + 1);
                IO_functions.Text_n_field("Directors", filename, ".txt", _Q, _P);
                filename = "Tensor_field" + (i + 1);
                IO_functions.Text_Q_field_with_P("Tensors", filename, ".txt", _Q, _P);
            }
        }

        #endregion

        #region Final IO

        timer.Stop();
        Console.WriteLine("] Time needed: " + timer.Elapsed);

        IO_functions.Text_critical_beta("Beta", "Beta_final.txt", _Q, Parameters.beta_c);
        IO_functions.Text_n_field("Directors", "Director_field_final", ".txt", _Q, _P);
        IO_functions.Text_Q_field_with_P("Tensors", "Tensor_field_final", ".txt", _Q, _P);

        #endregion
    }   
}

public class Time_evolution : Minimization
{
    public Time_evolution(Q_tensor Q, Parameters P, int it_out) : base(Q, P, it_out) { }
    
    public override void Iteration()
    {
        #region Starting IO setup

        string dir = "Time_evolution";
        System_functions.Check_directory_existence(dir);
        System_functions.Check_directory_existence(Path.Combine(dir, "Beta"));
        System_functions.Check_directory_existence(Path.Combine(dir, "Directors"));
        System_functions.Check_directory_existence(Path.Combine(dir, "Tensors"));

        if (!System_functions.Check_file_exists(Path.Combine(dir, "Beta"), "*.gp")) 
        {
            IO_functions.GNUplot_beta_2D(Path.Combine(dir, "Beta"),_Q.Nx, _Q.Ny); 
        }
        if (!System_functions.Check_file_exists(Path.Combine(dir, "Directors"), "*.gp")) 
        { 
            IO_functions.GNUplot_director_field(Path.Combine(dir, "Directors"), _Q.Nx, _Q.Ny, 98, 5); 
        }

        System_functions.Delete_files(Path.Combine(dir, "Beta"), "*.txt");
        System_functions.Delete_files(Path.Combine(dir, "Tensors"), "*.txt");
        System_functions.Delete_files(Path.Combine(dir, "Directors"), "*.txt");
        Console.Write("Progress: [                     ]\rProgress: [");

        #endregion

        timer = new Stopwatch();
        timer.Start();

        #region Iteration

        for (int i = 0; i <= _P.itmax; i++)
        {
            Q_iteration.Time_evolution(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, _Q.Q_type, _Q.Q1_n, _Q.Q2_n, _Q.Q3_n, _Q.Q4_n, _Q.Q5_n, 
                                _Q.Q1_i, _Q.Q2_i, _Q.Q3_i, _Q.Q4_i, _Q.Q5_i, _Q.Nx, _Q.Ny, _Q.Nz, 
                                _P.t, _P.dx, _P.dy, _P.dz, _P.w, _Q.E, _P.delta_eps, _P.AA, _P.dt, _P.gamma);

            _Q.Q1 = (double[,,])_Q.Q1_n.Clone();
            _Q.Q2 = (double[,,])_Q.Q2_n.Clone();
            _Q.Q3 = (double[,,])_Q.Q3_n.Clone();
            _Q.Q4 = (double[,,])_Q.Q4_n.Clone();
            _Q.Q5 = (double[,,])_Q.Q5_n.Clone();

            if ((i + 1) % ((int)(_P.itmax / 20)) == 0) { Console.Write("#"); }
            if (_it_out > 0 && (i + 1) % _it_out == 0)
            {
                string filename = "Beta" + (i + 1) + ".txt";
                IO_functions.Text_critical_beta("Beta", filename, _Q, Parameters.beta_c);
                filename = "Tensor_field" + (i + 1);
                IO_functions.Text_Q_field_with_P("Tensors", filename, ".txt", _Q, _P);
                filename = "Director_field" + (i + 1);
                IO_functions.Text_n_field("Directors", filename, ".txt", _Q, _P);
            }
        }
        
        #endregion

        #region Final IO

        timer.Stop();
        Console.WriteLine("] Time needed: " + timer.Elapsed);

        IO_functions.Text_critical_beta(Path.Combine(dir, "Beta"), "Beta_final.txt", _Q, Parameters.beta_c);
        IO_functions.Text_n_field(Path.Combine(dir, "Directors"), "Director_field_final", ".txt", _Q, _P);
        IO_functions.Text_Q_field_with_P(Path.Combine(dir, "Tensors"), "Tensor_field_final", ".txt", _Q, _P);

        #endregion
    }  
}
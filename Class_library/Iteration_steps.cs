using System;
using System.Threading;
using System.Diagnostics;

namespace Class_library;

public class Minimization
{
    private readonly int _it_out;
    protected Q_tensor _Q;
    protected Parameters _P;

    Stopwatch ?timer;
    public int it_out { get { return this._it_out; } }

    public Minimization(Q_tensor Q, Parameters P, int it_out)
    {
        this._Q = Q;
        this._P = P;
        this._it_out = it_out;
    }

    public void Iteration()
    {
        #region Starting IO setup

        System_functions.Delete_files("Beta", "*.txt");
        System_functions.Delete_files("Tensors", "*.txt");
        System_functions.Delete_files("Directors", "*.txt");
        IO_functions.GNUplot_director_field("Directors", _Q.Nx, _Q.Ny, 98, 5);
        IO_functions.GNUplot_beta_2D("Beta",_Q.Nx, _Q.Ny);
        IO_functions.Text_tensor_field("Tensors", "Tensor_field_start", ".txt", _Q);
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
            
            /*Q_iteration.Time_evolution(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, _Q.Q_type, _Q.Q1_n, _Q.Q2_n, _Q.Q3_n, _Q.Q4_n, _Q.Q5_n, 
                                _Q.Q1_i, _Q.Q2_i, _Q.Q3_i, _Q.Q4_i, _Q.Q5_i, _Q.Nx, _Q.Ny, _Q.Nz, 
                                _P.t, _P.dx, _P.dy, _P.dz, _P.w, _Q.E, _P.delta_eps, _P.AA, _P.dt, _P.gamma);*/

            _Q.Q1 = (double[,,])_Q.Q1_n.Clone();
            _Q.Q2 = (double[,,])_Q.Q2_n.Clone();
            _Q.Q3 = (double[,,])_Q.Q3_n.Clone();
            _Q.Q4 = (double[,,])_Q.Q4_n.Clone();
            _Q.Q5 = (double[,,])_Q.Q5_n.Clone();

            if ((i + 1) % ((int)(_P.itmax / 20)) == 0) { Console.Write("#"); }
            if (_it_out > 0 && (i + 1) % _it_out == 0)
            {
                string filename = "Beta" + i + ".txt";
                IO_functions.Text_critical_beta("Beta", filename, _Q, Parameters.beta_c);
                filename = "Tensor_field" + i;
                IO_functions.Text_tensor_field_with_parameters("Tensors", filename, ".txt", _Q, _P);
                filename = "Director_field" + i;
                IO_functions.Text_director_field("Directors", filename, ".txt", _Q, _P);
            }
        }
        #endregion

        #region Final IO
        timer.Stop();
        Console.WriteLine("] Time needed: " + timer.Elapsed);

        IO_functions.Text_critical_beta("Beta", "Beta_final.txt", _Q, Parameters.beta_c);
        IO_functions.Text_director_field("Directors", "Director_field_final", ".txt", _Q, _P);
        IO_functions.Text_tensor_field("Tensors", "Tensor_field_final", ".txt", _Q);
        IO_functions.Text_tensor_field_with_parameters("Tensors", "Tensor_field_final", ".txt", _Q, _P);

        #endregion
    }
    
}

using System;
using System.Threading;
using System.Diagnostics;

namespace Class_library;

public class Minimization
{
    private readonly int _it_out;
    protected Q_tensor _Q;
    protected Parameters _P;

    Barrier _barrier;
    Stopwatch ?timer;
    public int it_out { get { return this._it_out; } }

    public Minimization(Q_tensor Q, Parameters P, int it_out)
    {
        this._Q = Q;
        this._P = P;
        this._it_out = it_out;
        this._barrier  = new Barrier(5, (b) => Post_phase_action(b.CurrentPhaseNumber));
    }

    #region Threads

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
        
        /*Thread thread_Q1 = new Thread(new ThreadStart(Thread_Q1));
        Thread thread_Q2 = new Thread(new ThreadStart(Thread_Q2));
        Thread thread_Q3 = new Thread(new ThreadStart(Thread_Q3));
        Thread thread_Q4 = new Thread(new ThreadStart(Thread_Q4));
        Thread thread_Q5 = new Thread(new ThreadStart(Thread_Q5));

        thread_Q1.Start();
        thread_Q2.Start();
        thread_Q3.Start();
        thread_Q4.Start();
        thread_Q5.Start();

        thread_Q1.Join();*/

        #region Final IO
        timer.Stop();
        Console.WriteLine("] Time needed: " + timer.Elapsed);

        IO_functions.Text_critical_beta("Beta", "Beta_final.txt", _Q, Parameters.beta_c);
        IO_functions.Text_director_field("Directors", "Director_field_final", ".txt", _Q, _P);
        //IO_functions.Text_tensor_field("Tensors", "Tensor_field_final", ".txt", _Q);
        IO_functions.Text_tensor_field_with_parameters("Tensors", "Tensor_field_final", ".txt", _Q, _P);

        #endregion
    }
    
    private void Thread_Q1()
    {
        for (int i = 0; i <= _P.itmax; i++)
        {
            Parallel_iteration_Q1();
            _Q.Q1 = (double[,,])_Q.Q1_n.Clone();
            _barrier.SignalAndWait();
        }
    }
    private void Thread_Q2()
    {
        for (int i = 0; i <= _P.itmax; i++)
        {
            Parallel_iteration_Q2();
            _Q.Q2 = (double[,,])_Q.Q2_n.Clone();
            _barrier.SignalAndWait();
        }
    }
    private void Thread_Q3()
    {
        for (int i = 0; i <= _P.itmax; i++)
        {
            Parallel_iteration_Q3();
            _Q.Q3 = (double[,,])_Q.Q3_n.Clone();
            _barrier.SignalAndWait();
        }
    }
    private void Thread_Q4()
    {
        for (int i = 0; i <= _P.itmax; i++)
        {
            Parallel_iteration_Q4();
            _Q.Q4 = (double[,,])_Q.Q4_n.Clone();
            _barrier.SignalAndWait();
        }
    }
    private void Thread_Q5()
    {
        for (int i = 0; i <= _P.itmax; i++)
        {
            Parallel_iteration_Q5();
            _Q.Q5 = (double[,,])_Q.Q5_n.Clone();
            _barrier.SignalAndWait();
        }
    }

    private void Post_phase_action(long it)
    {
        if (it % ((int)(_P.itmax / 20)) == 0) { Console.Write("#"); }
        if (_it_out > 0 && (it + 1) % _it_out == 0)
        {
            string filename = "Beta" + it + ".txt";
            IO_functions.Text_critical_beta("Beta", filename, _Q, Parameters.beta_c);
            filename = "Tensor_field" + it;
            IO_functions.Text_tensor_field_with_parameters("Tensors", filename, ".txt", _Q, _P);
            filename = "Director_field" + it;
            IO_functions.Text_director_field("Directors", filename, ".txt", _Q, _P);
        }
    }
    #endregion

    #region Single full system iterations

    private void Iteration_Q1()
    {
        double EL_en;
        for (int i = 0; i < _Q.Nx; i++)
        {
            for (int j = 0; j < _Q.Ny; j++)
            {
                for (int k = 0; k < _Q.Nz; k++)
                {
                    if ((_Q.Q_type[i, j, k] & (Q_tensor.LC | Q_tensor.B_PERIODIC | Q_tensor.I_DEGENERATE)) != 0)
                    {
                        EL_en = Free_energy.Q1(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, i, j, k, _P.t, _Q.Nx, _Q.Ny, _Q.Nz, _P.dx, _P.dy, _P.dz, _Q.E, _P.delta_eps, _P.AA, _P.kor);
                        _Q.Q1_n[i, j, k] = Next_value.Q1(_Q.Q1[i, j, k], _Q.Q2[i, j, k], _Q.Q3[i, j, k], _Q.Q4[i, j, k], _Q.Q5[i, j, k], 
                                                        EL_en, _P.t, _P.dx, _P.dy, _P.dz, _P.AA, _P.kor);
                        continue;
                    }
                    switch (_Q.Q_type[i, j, k])
                    {
                        case Q_tensor.B_FREE:
                            if (i == 0) { _Q.Q1_n[i, j, k] = _Q.Q1[i + 1, j, k]; }
                            else if (j == 0) { _Q.Q1_n[i, j, k] = _Q.Q1[i, j + 1, k]; }
                            else if (k == 0) { _Q.Q1_n[i, j, k] = _Q.Q1[i, j, k + 1]; }
                            else if (i == _Q.Nx - 1) { _Q.Q1_n[i, j, k] = _Q.Q1[i - 1, j, k]; }
                            else if (i == _Q.Ny - 1) { _Q.Q1_n[i, j, k] = _Q.Q1[i, j - 1, k]; }
                            else if (i == _Q.Nz - 1) { _Q.Q1_n[i, j, k] = _Q.Q1[i, j, k - 1]; }
                            break;
                        case Q_tensor.I_PLANAR:
                        case Q_tensor.I_HOMEOTROPIC:
                            if (_P.w >= Parameters.w_c) { _Q.Q1_n[i, j, k] = _Q.Q1_i[i, j, k]; }
                            else 
                            {
                                EL_en = Free_energy.Q1(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, i, j, k, _P.t, _Q.Nx, _Q.Ny, _Q.Nz, _P.dx, _P.dy, _P.dz, _Q.E, _P.delta_eps, _P.AA, _P.kor);
                                _Q.Q1_n[i, j, k] = Next_value.Q1(_Q.Q1[i, j, k], _Q.Q2[i, j, k], _Q.Q3[i, j, k], _Q.Q4[i, j, k], _Q.Q5[i, j, k], 
                                                                EL_en, _P.t, _P.dx, _P.dy, _P.dz, _P.AA, _P.kor);
                                _Q.Q1_n[i, j, k] = (_Q.Q1[i, j, k] + _P.w * _P.dz * _Q.Q1_i[i, j, k]) / (1 + _P.w * _P.dz); 
                            }
                            break;
                    }
                }
            }
        }
    }
    private void Iteration_Q2()
    {
        double EL_en;
        for (int i = 0; i < _Q.Nx; i++)
        {
            for (int j = 0; j < _Q.Ny; j++)
            {
                for (int k = 0; k < _Q.Nz; k++)
                {
                    if ((_Q.Q_type[i, j, k] & (Q_tensor.LC | Q_tensor.B_PERIODIC)) != 0)
                    {
                        EL_en = Free_energy.Q2(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, i, j, k, _P.t, _Q.Nx, _Q.Ny, _Q.Nz, _P.dx, _P.dy, _P.dz, _Q.E, _P.delta_eps, _P.AA, _P.kor);
                        _Q.Q2_n[i, j, k] = Next_value.Q2(_Q.Q1[i, j, k], _Q.Q2[i, j, k], _Q.Q3[i, j, k], _Q.Q4[i, j, k], _Q.Q5[i, j, k], 
                                                        EL_en, _P.t, _P.dx, _P.dy, _P.dz, _P.AA, _P.kor);
                        continue;
                    }
                    switch (_Q.Q_type[i, j, k])
                    {
                        case Q_tensor.B_FREE:
                            if (i == 0) { _Q.Q2_n[i, j, k] = _Q.Q2[i + 1, j, k]; }
                            else if (j == 0) { _Q.Q2_n[i, j, k] = _Q.Q2[i, j + 1, k]; }
                            else if (k == 0) { _Q.Q2_n[i, j, k] = _Q.Q2[i, j, k + 1]; }
                            else if (i == _Q.Nx - 1) { _Q.Q2_n[i, j, k] = _Q.Q2[i - 1, j, k]; }
                            else if (i == _Q.Ny - 1) { _Q.Q2_n[i, j, k] = _Q.Q2[i, j - 1, k]; }
                            else if (i == _Q.Nz - 1) { _Q.Q2_n[i, j, k] = _Q.Q2[i, j, k - 1]; }
                            break;
                        case Q_tensor.I_DEGENERATE:
                            EL_en = Free_energy.Q2(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, i, j, k, _P.t, _Q.Nx, _Q.Ny, _Q.Nz, _P.dx, _P.dy, _P.dz, _Q.E, _P.delta_eps, _P.AA, _P.kor);
                            _Q.Q2_n[i, j, k] = Next_value.Q2(_Q.Q1[i, j, k], _Q.Q2[i, j, k], _Q.Q3[i, j, k], _Q.Q4[i, j, k], _Q.Q5[i, j, k], 
                                                            EL_en, _P.t, _P.dx, _P.dy, _P.dz, _P.AA, _P.kor);
                            Interface_interactions.Surface_term_planar_degenerate_old(_Q.Q2, _Q.Q3, _Q.Q2_n, _Q.Q3_n, _Q.Q2_i, _Q.Q3_i, i, j, k, _P.t);
                            break;
                        case Q_tensor.I_PLANAR:
                        case Q_tensor.I_HOMEOTROPIC:
                            if (_P.w >= Parameters.w_c) { _Q.Q2_n[i, j, k] = _Q.Q2_i[i, j, k]; }
                            else 
                            {
                                EL_en = Free_energy.Q2(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, i, j, k, _P.t, _Q.Nx, _Q.Ny, _Q.Nz, _P.dx, _P.dy, _P.dz, _Q.E, _P.delta_eps, _P.AA, _P.kor);
                                _Q.Q2_n[i, j, k] = Next_value.Q2(_Q.Q1[i, j, k], _Q.Q2[i, j, k], _Q.Q3[i, j, k], _Q.Q4[i, j, k], _Q.Q5[i, j, k], 
                                                                EL_en, _P.t, _P.dx, _P.dy, _P.dz, _P.AA, _P.kor);
                                _Q.Q2_n[i, j, k] = (_Q.Q2[i, j, k] + _P.w * _P.dz * _Q.Q2_i[i, j, k]) / (1 + _P.w * _P.dz); 
                            }
                            break;
                    }
                }
            }
        }
    }
    private void Iteration_Q3()
    {
        double EL_en;
        for (int i = 0; i < _Q.Nx; i++)
        {
            for (int j = 0; j < _Q.Ny; j++)
            {
                for (int k = 0; k < _Q.Nz; k++)
                {
                    if ((_Q.Q_type[i, j, k] & (Q_tensor.LC | Q_tensor.B_PERIODIC)) != 0)
                    {
                        EL_en = Free_energy.Q3(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, i, j, k, _P.t, _Q.Nx, _Q.Ny, _Q.Nz, _P.dx, _P.dy, _P.dz, _Q.E, _P.delta_eps, _P.AA, _P.kor);
                        _Q.Q3_n[i, j, k] = Next_value.Q3(_Q.Q1[i, j, k], _Q.Q2[i, j, k], _Q.Q3[i, j, k], _Q.Q4[i, j, k], _Q.Q5[i, j, k], 
                                                        EL_en, _P.t, _P.dx, _P.dy, _P.dz, _P.AA, _P.kor);
                        continue;
                    }
                    switch (_Q.Q_type[i, j, k])
                    {
                        case Q_tensor.B_FREE:
                            if (i == 0) { _Q.Q3_n[i, j, k] = _Q.Q3[i + 1, j, k]; }
                            else if (j == 0) { _Q.Q3_n[i, j, k] = _Q.Q3[i, j + 1, k]; }
                            else if (k == 0) { _Q.Q3_n[i, j, k] = _Q.Q3[i, j, k + 1]; }
                            else if (i == _Q.Nx - 1) { _Q.Q3_n[i, j, k] = _Q.Q3[i - 1, j, k]; }
                            else if (i == _Q.Ny - 1) { _Q.Q3_n[i, j, k] = _Q.Q3[i, j - 1, k]; }
                            else if (i == _Q.Nz - 1) { _Q.Q3_n[i, j, k] = _Q.Q3[i, j, k - 1]; }
                            break;
                        case Q_tensor.I_DEGENERATE:
                            EL_en = Free_energy.Q3(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, i, j, k, _P.t, _Q.Nx, _Q.Ny, _Q.Nz, _P.dx, _P.dy, _P.dz, _Q.E, _P.delta_eps, _P.AA, _P.kor);
                            _Q.Q3_n[i, j, k] = Next_value.Q3(_Q.Q1[i, j, k], _Q.Q2[i, j, k], _Q.Q3[i, j, k], _Q.Q4[i, j, k], _Q.Q5[i, j, k], 
                                                            EL_en, _P.t, _P.dx, _P.dy, _P.dz, _P.AA, _P.kor);
                            Interface_interactions.Surface_term_planar_degenerate_old(_Q.Q2, _Q.Q3, _Q.Q2_n, _Q.Q3_n, _Q.Q2_i, _Q.Q3_i, i, j, k, _P.t);
                            break;
                        case Q_tensor.I_PLANAR:
                        case Q_tensor.I_HOMEOTROPIC:
                            if (_P.w >= Parameters.w_c) { _Q.Q3_n[i, j, k] = _Q.Q3_i[i, j, k]; }
                            else 
                            {
                                EL_en = Free_energy.Q3(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, i, j, k, _P.t, _Q.Nx, _Q.Ny, _Q.Nz, _P.dx, _P.dy, _P.dz, _Q.E, _P.delta_eps, _P.AA, _P.kor);
                                _Q.Q3_n[i, j, k] = Next_value.Q3(_Q.Q1[i, j, k], _Q.Q2[i, j, k], _Q.Q3[i, j, k], _Q.Q4[i, j, k], _Q.Q5[i, j, k], 
                                                                EL_en, _P.t, _P.dx, _P.dy, _P.dz, _P.AA, _P.kor);
                                _Q.Q3_n[i, j, k] = (_Q.Q3[i, j, k] + _P.w * _P.dz * _Q.Q3_i[i, j, k]) / (1 + _P.w * _P.dz); 
                            }
                            break;
                    }
                }
            }
        }
    }
    private void Iteration_Q4()
    {
        double EL_en;
        for (int i = 0; i < _Q.Nx; i++)
        {
            for (int j = 0; j < _Q.Ny; j++)
            {
                for (int k = 0; k < _Q.Nz; k++)
                {
                    if ((_Q.Q_type[i, j, k] & (Q_tensor.LC | Q_tensor.B_PERIODIC | Q_tensor.I_DEGENERATE)) != 0)
                    {
                        EL_en = Free_energy.Q4(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, i, j, k, _P.t, _Q.Nx, _Q.Ny, _Q.Nz, _P.dx, _P.dy, _P.dz, _Q.E, _P.delta_eps, _P.AA, _P.kor);
                        _Q.Q4_n[i, j, k] = Next_value.Q4(_Q.Q1[i, j, k], _Q.Q2[i, j, k], _Q.Q3[i, j, k], _Q.Q4[i, j, k], _Q.Q5[i, j, k], 
                                                        EL_en, _P.t, _P.dx, _P.dy, _P.dz, _P.AA, _P.kor);
                        continue;
                    }
                    switch (_Q.Q_type[i, j, k])
                    {
                        case Q_tensor.B_FREE:
                            if (i == 0) { _Q.Q4_n[i, j, k] = _Q.Q4[i + 1, j, k]; }
                            else if (j == 0) { _Q.Q4_n[i, j, k] = _Q.Q4[i, j + 1, k]; }
                            else if (k == 0) { _Q.Q4_n[i, j, k] = _Q.Q4[i, j, k + 1]; }
                            else if (i == _Q.Nx - 1) { _Q.Q4_n[i, j, k] = _Q.Q4[i - 1, j, k]; }
                            else if (i == _Q.Ny - 1) { _Q.Q4_n[i, j, k] = _Q.Q4[i, j - 1, k]; }
                            else if (i == _Q.Nz - 1) { _Q.Q4_n[i, j, k] = _Q.Q4[i, j, k - 1]; }
                            break;
                        case Q_tensor.I_PLANAR:
                        case Q_tensor.I_HOMEOTROPIC:
                            if (_P.w >= Parameters.w_c) { _Q.Q4_n[i, j, k] = _Q.Q4_i[i, j, k]; }
                            else 
                            {
                                EL_en = Free_energy.Q4(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, i, j, k, _P.t, _Q.Nx, _Q.Ny, _Q.Nz, _P.dx, _P.dy, _P.dz, _Q.E, _P.delta_eps, _P.AA, _P.kor);
                                _Q.Q4_n[i, j, k] = Next_value.Q4(_Q.Q1[i, j, k], _Q.Q2[i, j, k], _Q.Q3[i, j, k], _Q.Q4[i, j, k], _Q.Q5[i, j, k], 
                                                                EL_en, _P.t, _P.dx, _P.dy, _P.dz, _P.AA, _P.kor);
                                _Q.Q4_n[i, j, k] = (_Q.Q4[i, j, k] + _P.w * _P.dz * _Q.Q4_i[i, j, k]) / (1 + _P.w * _P.dz); 
                            }
                            break;
                    }
                }
            }
        }
    }
    private void Iteration_Q5()
    {
        double EL_en;
        for (int i = 0; i < _Q.Nx; i++)
        {
            for (int j = 0; j < _Q.Ny; j++)
            {
                for (int k = 0; k < _Q.Nz; k++)
                {
                    if ((_Q.Q_type[i, j, k] & (Q_tensor.LC | Q_tensor.B_PERIODIC | Q_tensor.I_DEGENERATE)) != 0)
                    {
                        EL_en = Free_energy.Q5(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, i, j, k, _P.t, _Q.Nx, _Q.Ny, _Q.Nz, _P.dx, _P.dy, _P.dz, _Q.E, _P.delta_eps, _P.AA, _P.kor);
                        _Q.Q5_n[i, j, k] = Next_value.Q5(_Q.Q1[i, j, k], _Q.Q2[i, j, k], _Q.Q3[i, j, k], _Q.Q4[i, j, k], _Q.Q5[i, j, k], 
                                                        EL_en, _P.t, _P.dx, _P.dy, _P.dz, _P.AA, _P.kor);
                        continue;
                    }
                    switch (_Q.Q_type[i, j, k])
                    {
                        case Q_tensor.B_FREE:
                            if (i == 0) { _Q.Q5_n[i, j, k] = _Q.Q5[i + 1, j, k]; }
                            else if (j == 0) { _Q.Q5_n[i, j, k] = _Q.Q5[i, j + 1, k]; }
                            else if (k == 0) { _Q.Q5_n[i, j, k] = _Q.Q5[i, j, k + 1]; }
                            else if (i == _Q.Nx - 1) { _Q.Q5_n[i, j, k] = _Q.Q5[i - 1, j, k]; }
                            else if (i == _Q.Ny - 1) { _Q.Q5_n[i, j, k] = _Q.Q5[i, j - 1, k]; }
                            else if (i == _Q.Nz - 1) { _Q.Q5_n[i, j, k] = _Q.Q5[i, j, k - 1]; }
                            break;
                        case Q_tensor.I_PLANAR:
                        case Q_tensor.I_HOMEOTROPIC:
                            if (_P.w >= Parameters.w_c) { _Q.Q5_n[i, j, k] = _Q.Q5_i[i, j, k]; }
                            else 
                            {
                                EL_en = Free_energy.Q5(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, i, j, k, _P.t, _Q.Nx, _Q.Ny, _Q.Nz, _P.dx, _P.dy, _P.dz, _Q.E, _P.delta_eps, _P.AA, _P.kor);
                                _Q.Q5_n[i, j, k] = Next_value.Q5(_Q.Q1[i, j, k], _Q.Q2[i, j, k], _Q.Q3[i, j, k], _Q.Q4[i, j, k], _Q.Q5[i, j, k], 
                                                                EL_en, _P.t, _P.dx, _P.dy, _P.dz, _P.AA, _P.kor);
                                _Q.Q5_n[i, j, k] = (_Q.Q5[i, j, k] + _P.w * _P.dz * _Q.Q5_i[i, j, k]) / (1 + _P.w * _P.dz); 
                            }
                            break;
                    }
                }
            }
        }
    }

    #endregion

    #region Parallel full system iterations

    private void Parallel_iteration_Q1()
    {
        Parallel.For(0, _Q.Nx, i =>
        {
            for (int j = 0; j < _Q.Ny; j++)
            {
                for (int k = 0; k < _Q.Nz; k++)
                {
                    if ((_Q.Q_type[i, j, k] & (Q_tensor.LC | Q_tensor.B_PERIODIC | Q_tensor.I_DEGENERATE)) != 0)
                    {
                        _Q.Q1_n[i, j, k] = Free_energy.Q1(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, i, j, k, _P.t, _Q.Nx, _Q.Ny, _Q.Nz, _P.dx, _P.dy, _P.dz, _Q.E, _P.delta_eps, _P.AA, _P.kor);
                        continue;
                    }
                    switch (_Q.Q_type[i, j, k])
                    {
                        case Q_tensor.B_FREE:
                            if (i == 0) { _Q.Q1_n[i, j, k] = _Q.Q1[i + 1, j, k]; }
                            else if (j == 0) { _Q.Q1_n[i, j, k] = _Q.Q1[i, j + 1, k]; }
                            else if (k == 0) { _Q.Q1_n[i, j, k] = _Q.Q1[i, j, k + 1]; }
                            else if (i == _Q.Nx - 1) { _Q.Q1_n[i, j, k] = _Q.Q1[i - 1, j, k]; }
                            else if (i == _Q.Ny - 1) { _Q.Q1_n[i, j, k] = _Q.Q1[i, j - 1, k]; }
                            else if (i == _Q.Nz - 1) { _Q.Q1_n[i, j, k] = _Q.Q1[i, j, k - 1]; }
                            break;
                        case Q_tensor.I_PLANAR:
                        case Q_tensor.I_HOMEOTROPIC:
                            if (_P.w >= Parameters.w_c) { _Q.Q1_n[i, j, k] = _Q.Q1_i[i, j, k]; }
                            else 
                            {
                                _Q.Q1_n[i, j, k] = Free_energy.Q1(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, i, j, k, _P.t, _Q.Nx, _Q.Ny, _Q.Nz, _P.dx, _P.dy, _P.dz, _Q.E, _P.delta_eps, _P.AA, _P.kor);
                                _Q.Q1_n[i, j, k] = (_Q.Q1[i, j, k] + _P.w * _P.dz * _Q.Q1_i[i, j, k]) / (1 + _P.w * _P.dz); 
                            }
                            break;
                    }
                }
            }
        });
    }
    private void Parallel_iteration_Q2()
    {
        Parallel.For(0, _Q.Nx, i =>
        {
            for (int j = 0; j < _Q.Ny; j++)
            {
                for (int k = 0; k < _Q.Nz; k++)
                {
                    if ((_Q.Q_type[i, j, k] & (Q_tensor.LC | Q_tensor.B_PERIODIC)) != 0)
                    {
                        _Q.Q2_n[i, j, k] = Free_energy.Q2(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, i, j, k, _P.t, _Q.Nx, _Q.Ny, _Q.Nz, _P.dx, _P.dy, _P.dz, _Q.E, _P.delta_eps, _P.AA, _P.kor);
                        continue;
                    }
                    switch (_Q.Q_type[i, j, k])
                    {
                        case Q_tensor.B_FREE:
                            if (i == 0) { _Q.Q2_n[i, j, k] = _Q.Q2[i + 1, j, k]; }
                            else if (j == 0) { _Q.Q2_n[i, j, k] = _Q.Q2[i, j + 1, k]; }
                            else if (k == 0) { _Q.Q2_n[i, j, k] = _Q.Q2[i, j, k + 1]; }
                            else if (i == _Q.Nx - 1) { _Q.Q2_n[i, j, k] = _Q.Q2[i - 1, j, k]; }
                            else if (i == _Q.Ny - 1) { _Q.Q2_n[i, j, k] = _Q.Q2[i, j - 1, k]; }
                            else if (i == _Q.Nz - 1) { _Q.Q2_n[i, j, k] = _Q.Q2[i, j, k - 1]; }
                            break;
                        case Q_tensor.I_DEGENERATE:
                            _Q.Q2_n[i, j, k] = Free_energy.Q2(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, i, j, k, _P.t, _Q.Nx, _Q.Ny, _Q.Nz, _P.dx, _P.dy, _P.dz, _Q.E, _P.delta_eps, _P.AA, _P.kor);
                            Interface_interactions.Surface_term_planar_degenerate_old(_Q.Q2, _Q.Q3, _Q.Q2_n, _Q.Q3_n, _Q.Q2_i, _Q.Q3_i, i, j, k, _P.t);
                            break;
                        case Q_tensor.I_PLANAR:
                        case Q_tensor.I_HOMEOTROPIC:
                            if (_P.w >= Parameters.w_c) { _Q.Q2_n[i, j, k] = _Q.Q2_i[i, j, k]; }
                            else 
                            {
                                _Q.Q2_n[i, j, k] = Free_energy.Q2(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, i, j, k, _P.t, _Q.Nx, _Q.Ny, _Q.Nz, _P.dx, _P.dy, _P.dz, _Q.E, _P.delta_eps, _P.AA, _P.kor);
                                _Q.Q2_n[i, j, k] = (_Q.Q2[i, j, k] + _P.w * _P.dz * _Q.Q2_i[i, j, k]) / (1 + _P.w * _P.dz); 
                            }
                            break;
                    }
                }
            }
        });
    }
    private void Parallel_iteration_Q3()
    {
        Parallel.For(0, _Q.Nx, i =>
        {
            for (int j = 0; j < _Q.Ny; j++)
            {
                for (int k = 0; k < _Q.Nz; k++)
                {
                    if ((_Q.Q_type[i, j, k] & (Q_tensor.LC | Q_tensor.B_PERIODIC)) != 0)
                    {
                        _Q.Q3_n[i, j, k] = Free_energy.Q3(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, i, j, k, _P.t, _Q.Nx, _Q.Ny, _Q.Nz, _P.dx, _P.dy, _P.dz, _Q.E, _P.delta_eps, _P.AA, _P.kor);
                        continue;
                    }
                    switch (_Q.Q_type[i, j, k])
                    {
                        case Q_tensor.B_FREE:
                            if (i == 0) { _Q.Q3_n[i, j, k] = _Q.Q3[i + 1, j, k]; }
                            else if (j == 0) { _Q.Q3_n[i, j, k] = _Q.Q3[i, j + 1, k]; }
                            else if (k == 0) { _Q.Q3_n[i, j, k] = _Q.Q3[i, j, k + 1]; }
                            else if (i == _Q.Nx - 1) { _Q.Q3_n[i, j, k] = _Q.Q3[i - 1, j, k]; }
                            else if (i == _Q.Ny - 1) { _Q.Q3_n[i, j, k] = _Q.Q3[i, j - 1, k]; }
                            else if (i == _Q.Nz - 1) { _Q.Q3_n[i, j, k] = _Q.Q3[i, j, k - 1]; }
                            break;
                        case Q_tensor.I_DEGENERATE:
                            _Q.Q3_n[i, j, k] = Free_energy.Q3(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, i, j, k, _P.t, _Q.Nx, _Q.Ny, _Q.Nz, _P.dx, _P.dy, _P.dz, _Q.E, _P.delta_eps, _P.AA, _P.kor);
                            Interface_interactions.Surface_term_planar_degenerate_old(_Q.Q2, _Q.Q3, _Q.Q2_n, _Q.Q3_n, _Q.Q2_i, _Q.Q3_i, i, j, k, _P.t);
                            break;
                        case Q_tensor.I_PLANAR:
                        case Q_tensor.I_HOMEOTROPIC:
                            if (_P.w >= Parameters.w_c) { _Q.Q3_n[i, j, k] = _Q.Q3_i[i, j, k]; }
                            else 
                            {
                                _Q.Q3_n[i, j, k] = Free_energy.Q3(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, i, j, k, _P.t, _Q.Nx, _Q.Ny, _Q.Nz, _P.dx, _P.dy, _P.dz, _Q.E, _P.delta_eps, _P.AA, _P.kor);
                                _Q.Q3_n[i, j, k] = (_Q.Q3[i, j, k] + _P.w * _P.dz * _Q.Q3_i[i, j, k]) / (1 + _P.w * _P.dz); 
                            }
                            break;
                    }
                }
            }
        });
    }
    private void Parallel_iteration_Q4()
    {
        Parallel.For(0, _Q.Nx, i =>
        {
            for (int j = 0; j < _Q.Ny; j++)
            {
                for (int k = 0; k < _Q.Nz; k++)
                {
                    if ((_Q.Q_type[i, j, k] & (Q_tensor.LC | Q_tensor.B_PERIODIC | Q_tensor.I_DEGENERATE)) != 0)
                    {
                        _Q.Q4_n[i, j, k] = Free_energy.Q4(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, i, j, k, _P.t, _Q.Nx, _Q.Ny, _Q.Nz, _P.dx, _P.dy, _P.dz, _Q.E, _P.delta_eps, _P.AA, _P.kor);
                        continue;
                    }
                    switch (_Q.Q_type[i, j, k])
                    {
                        case Q_tensor.B_FREE:
                            if (i == 0) { _Q.Q4_n[i, j, k] = _Q.Q4[i + 1, j, k]; }
                            else if (j == 0) { _Q.Q4_n[i, j, k] = _Q.Q4[i, j + 1, k]; }
                            else if (k == 0) { _Q.Q4_n[i, j, k] = _Q.Q4[i, j, k + 1]; }
                            else if (i == _Q.Nx - 1) { _Q.Q4_n[i, j, k] = _Q.Q4[i - 1, j, k]; }
                            else if (i == _Q.Ny - 1) { _Q.Q4_n[i, j, k] = _Q.Q4[i, j - 1, k]; }
                            else if (i == _Q.Nz - 1) { _Q.Q4_n[i, j, k] = _Q.Q4[i, j, k - 1]; }
                            break;
                        case Q_tensor.I_PLANAR:
                        case Q_tensor.I_HOMEOTROPIC:
                            if (_P.w >= Parameters.w_c) { _Q.Q4_n[i, j, k] = _Q.Q4_i[i, j, k]; }
                            else 
                            {
                                _Q.Q4_n[i, j, k] = Free_energy.Q4(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, i, j, k, _P.t, _Q.Nx, _Q.Ny, _Q.Nz, _P.dx, _P.dy, _P.dz, _Q.E, _P.delta_eps, _P.AA, _P.kor);
                                _Q.Q4_n[i, j, k] = (_Q.Q4[i, j, k] + _P.w * _P.dz * _Q.Q4_i[i, j, k]) / (1 + _P.w * _P.dz); 
                            }
                            break;
                    }
                }
            }
        });
    }
    private void Parallel_iteration_Q5()
    {
        Parallel.For(0, _Q.Nx, i =>
        {
            for (int j = 0; j < _Q.Ny; j++)
            {
                for (int k = 0; k < _Q.Nz; k++)
                {
                    if ((_Q.Q_type[i, j, k] & (Q_tensor.LC | Q_tensor.B_PERIODIC | Q_tensor.I_DEGENERATE)) != 0)
                    {
                        _Q.Q5_n[i, j, k] = Free_energy.Q5(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, i, j, k, _P.t, _Q.Nx, _Q.Ny, _Q.Nz, _P.dx, _P.dy, _P.dz, _Q.E, _P.delta_eps, _P.AA, _P.kor);
                        continue;
                    }
                    switch (_Q.Q_type[i, j, k])
                    {
                        case Q_tensor.B_FREE:
                            if (i == 0) { _Q.Q5_n[i, j, k] = _Q.Q5[i + 1, j, k]; }
                            else if (j == 0) { _Q.Q5_n[i, j, k] = _Q.Q5[i, j + 1, k]; }
                            else if (k == 0) { _Q.Q5_n[i, j, k] = _Q.Q5[i, j, k + 1]; }
                            else if (i == _Q.Nx - 1) { _Q.Q5_n[i, j, k] = _Q.Q5[i - 1, j, k]; }
                            else if (i == _Q.Ny - 1) { _Q.Q5_n[i, j, k] = _Q.Q5[i, j - 1, k]; }
                            else if (i == _Q.Nz - 1) { _Q.Q5_n[i, j, k] = _Q.Q5[i, j, k - 1]; }
                            break;
                        case Q_tensor.I_PLANAR:
                        case Q_tensor.I_HOMEOTROPIC:
                            if (_P.w >= Parameters.w_c) { _Q.Q5_n[i, j, k] = _Q.Q5_i[i, j, k]; }
                            else 
                            {
                                _Q.Q5_n[i, j, k] = Free_energy.Q5(_Q.Q1, _Q.Q2, _Q.Q3, _Q.Q4, _Q.Q5, i, j, k, _P.t, _Q.Nx, _Q.Ny, _Q.Nz, _P.dx, _P.dy, _P.dz, _Q.E, _P.delta_eps, _P.AA, _P.kor);
                                _Q.Q5_n[i, j, k] = (_Q.Q5[i, j, k] + _P.w * _P.dz * _Q.Q5_i[i, j, k]) / (1 + _P.w * _P.dz); 
                            }
                            break;
                    }
                }
            }
        });
    }

    #endregion

}

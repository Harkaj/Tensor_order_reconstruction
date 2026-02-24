using System;
using System.Threading;

namespace Class_library;

public class Minimization
{
    private readonly int _it_out;
    protected Q_tensor _Q;
    protected Parameters _P;

    Barrier _barrier;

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
        string[] files = Directory.GetFiles("Beta");
        foreach (string file in files)
        {
            File.Delete(file);
        }
        new Thread (Thread_Q1).Start();
        new Thread (Thread_Q2).Start();
        new Thread (Thread_Q3).Start();
        new Thread (Thread_Q4).Start();
        new Thread (Thread_Q5).Start();
    }
    
    private void Thread_Q1()
    {
        for (int i = 0; i < _P.itmax; i++)
        {
            Iteration_Q1();
            _Q.Q1 = (double[,,])_Q.Q1_n.Clone();
            _barrier.SignalAndWait();
        }
    }
    private void Thread_Q2()
    {
        for (int i = 0; i < _P.itmax; i++)
        {
            Iteration_Q2();
            _Q.Q2 = (double[,,])_Q.Q2_n.Clone();
            _barrier.SignalAndWait();
        }
    }
    private void Thread_Q3()
    {
        for (int i = 0; i < _P.itmax; i++)
        {
            Iteration_Q3();
            _Q.Q3 = (double[,,])_Q.Q3_n.Clone();
            _barrier.SignalAndWait();
        }
    }
    private void Thread_Q4()
    {
        for (int i = 0; i < _P.itmax; i++)
        {
            Iteration_Q4();
            _Q.Q4 = (double[,,])_Q.Q4_n.Clone();
            _barrier.SignalAndWait();
        }
    }
    private void Thread_Q5()
    {
        for (int i = 0; i < _P.itmax; i++)
        {
            Iteration_Q5();
            _Q.Q5 = (double[,,])_Q.Q5_n.Clone();
            _barrier.SignalAndWait();
        }
    }

    private void Post_phase_action(long it)
    {
        if (_it_out > 0 && it % _it_out == 0)
        {
            IO_functions.Text_critical_beta("Beta", "Beta.txt", _Q, Parameters.beta_c);
        }
    }
    #endregion

    #region Single full system iterations

    private void Iteration_Q1()
    {
        for (int i = 0; i < _Q.Nx; i++)
        {
            for (int j = 0; j < _Q.Ny; j++)
            {
                for (int k = 0; k < _Q.Nz; k++)
                {
                    switch (_Q.Q_type[i, j, k])
                    {
                        case Q_tensor.LC:
                        case Q_tensor.B_PERIODIC:
                            _Q.Q1_n[i, j, k] = Next_value_Q1(i, j, k);
                            break;
                        case Q_tensor.B_FREE:
                            if (i == 0) { _Q.Q1_n[i, j, k] = _Q.Q1[i + 1, j, k]; }
                            else if (j == 0) { _Q.Q1_n[i, j, k] = _Q.Q1[i, j + 1, k]; }
                            else if (k == 0) { _Q.Q1_n[i, j, k] = _Q.Q1[i, j, k + 1]; }
                            else if (i == _Q.Nx - 1) { _Q.Q1_n[i, j, k] = _Q.Q1[i - 1, j, k]; }
                            else if (i == _Q.Ny - 1) { _Q.Q1_n[i, j, k] = _Q.Q1[i, j - 1, k]; }
                            else if (i == _Q.Nz - 1) { _Q.Q1_n[i, j, k] = _Q.Q1[i, j, k - 1]; }
                            break;
                        case Q_tensor.I_DEGENERATE:
                            _Q.Q1_n[i, j, k] = Next_value_Q1(i, j, k);
                            break;
                        case Q_tensor.I_PLANAR:
                        case Q_tensor.I_HOMEOTROPIC:
                            if (_P.w >= Parameters.w_c) { _Q.Q1_n[i, j, k] = _Q.Q1_i[i, j, k]; }
                            else 
                            {
                                _Q.Q1_n[i, j, k] = Next_value_Q1(i, j, k);
                                _Q.Q1_n[i, j, k] = (_Q.Q1[i, j, k] + _P.w * _P.dz * _Q.Q1_i[i, j, k]) / (1 + _P.w * _P.dz); 
                            }
                            break;
                        case Q_tensor.FROZEN:
                        default:
                            break;
                    }
                }
            }
        }
    }
    private void Iteration_Q2()
    {
        for (int i = 0; i < _Q.Nx; i++)
        {
            for (int j = 0; j < _Q.Ny; j++)
            {
                for (int k = 0; k < _Q.Nz; k++)
                {
                    switch (_Q.Q_type[i, j, k])
                    {
                        case Q_tensor.LC:
                        case Q_tensor.B_PERIODIC:
                            _Q.Q2_n[i, j, k] = Next_value_Q2(i, j, k);
                            break;
                        case Q_tensor.B_FREE:
                            if (i == 0) { _Q.Q2_n[i, j, k] = _Q.Q2[i + 1, j, k]; }
                            else if (j == 0) { _Q.Q2_n[i, j, k] = _Q.Q2[i, j + 1, k]; }
                            else if (k == 0) { _Q.Q2_n[i, j, k] = _Q.Q2[i, j, k + 1]; }
                            else if (i == _Q.Nx - 1) { _Q.Q2_n[i, j, k] = _Q.Q2[i - 1, j, k]; }
                            else if (i == _Q.Ny - 1) { _Q.Q2_n[i, j, k] = _Q.Q2[i, j - 1, k]; }
                            else if (i == _Q.Nz - 1) { _Q.Q2_n[i, j, k] = _Q.Q2[i, j, k - 1]; }
                            break;
                        case Q_tensor.I_DEGENERATE:
                            _Q.Q2_n[i, j, k] = Next_value_Q2(i, j, k);
                            Surface_term_planar_degenerate_old(i, j, k);
                            break;
                        case Q_tensor.I_PLANAR:
                        case Q_tensor.I_HOMEOTROPIC:
                            if (_P.w >= Parameters.w_c) { _Q.Q2_n[i, j, k] = _Q.Q2_i[i, j, k]; }
                            else 
                            {
                                _Q.Q2_n[i, j, k] = Next_value_Q2(i, j, k);
                                _Q.Q2_n[i, j, k] = (_Q.Q2[i, j, k] + _P.w * _P.dz * _Q.Q2_i[i, j, k]) / (1 + _P.w * _P.dz); 
                            }
                            break;
                        case Q_tensor.FROZEN:
                        default:
                            break;
                    }
                }
            }
        }
    }
    private void Iteration_Q3()
    {
        for (int i = 0; i < _Q.Nx; i++)
        {
            for (int j = 0; j < _Q.Ny; j++)
            {
                for (int k = 0; k < _Q.Nz; k++)
                {
                    switch (_Q.Q_type[i, j, k])
                    {
                        case Q_tensor.LC:
                        case Q_tensor.B_PERIODIC:
                            _Q.Q3_n[i, j, k] = Next_value_Q3(i, j, k);
                            break;
                        case Q_tensor.B_FREE:
                            if (i == 0) { _Q.Q3_n[i, j, k] = _Q.Q3[i + 1, j, k]; }
                            else if (j == 0) { _Q.Q3_n[i, j, k] = _Q.Q3[i, j + 1, k]; }
                            else if (k == 0) { _Q.Q3_n[i, j, k] = _Q.Q3[i, j, k + 1]; }
                            else if (i == _Q.Nx - 1) { _Q.Q3_n[i, j, k] = _Q.Q3[i - 1, j, k]; }
                            else if (i == _Q.Ny - 1) { _Q.Q3_n[i, j, k] = _Q.Q3[i, j - 1, k]; }
                            else if (i == _Q.Nz - 1) { _Q.Q3_n[i, j, k] = _Q.Q3[i, j, k - 1]; }
                            break;
                        case Q_tensor.I_DEGENERATE:
                            _Q.Q3_n[i, j, k] = Next_value_Q3(i, j, k);
                            Surface_term_planar_degenerate_old(i, j, k);
                            break;
                        case Q_tensor.I_PLANAR:
                        case Q_tensor.I_HOMEOTROPIC:
                            if (_P.w >= Parameters.w_c) { _Q.Q3_n[i, j, k] = _Q.Q3_i[i, j, k]; }
                            else 
                            {
                                _Q.Q3_n[i, j, k] = Next_value_Q3(i, j, k);
                                _Q.Q3_n[i, j, k] = (_Q.Q3[i, j, k] + _P.w * _P.dz * _Q.Q3_i[i, j, k]) / (1 + _P.w * _P.dz); 
                            }
                            break;
                        case Q_tensor.FROZEN:
                        default:
                            break;
                    }
                    if (_Q.Q_type[i, j, k] != Q_tensor.LC && _Q.Q_type[i, j, k] != Q_tensor.B_PERIODIC) { continue; }
                    _Q.Q3_n[i, j, k] = Next_value_Q3(i, j, k);
                }
            }
        }
    }
    private void Iteration_Q4()
    {
        for (int i = 0; i < _Q.Nx; i++)
        {
            for (int j = 0; j < _Q.Ny; j++)
            {
                for (int k = 0; k < _Q.Nz; k++)
                {
                    switch (_Q.Q_type[i, j, k])
                    {
                        case Q_tensor.LC:
                        case Q_tensor.B_PERIODIC:
                            _Q.Q4_n[i, j, k] = Next_value_Q4(i, j, k);
                            break;
                        case Q_tensor.B_FREE:
                            if (i == 0) { _Q.Q4_n[i, j, k] = _Q.Q4[i + 1, j, k]; }
                            else if (j == 0) { _Q.Q4_n[i, j, k] = _Q.Q4[i, j + 1, k]; }
                            else if (k == 0) { _Q.Q4_n[i, j, k] = _Q.Q4[i, j, k + 1]; }
                            else if (i == _Q.Nx - 1) { _Q.Q4_n[i, j, k] = _Q.Q4[i - 1, j, k]; }
                            else if (i == _Q.Ny - 1) { _Q.Q4_n[i, j, k] = _Q.Q4[i, j - 1, k]; }
                            else if (i == _Q.Nz - 1) { _Q.Q4_n[i, j, k] = _Q.Q4[i, j, k - 1]; }
                            break;
                        case Q_tensor.I_DEGENERATE:
                            _Q.Q4_n[i, j, k] = Next_value_Q4(i, j, k);
                            break;
                        case Q_tensor.I_PLANAR:
                        case Q_tensor.I_HOMEOTROPIC:
                            if (_P.w >= Parameters.w_c) { _Q.Q4_n[i, j, k] = _Q.Q4_i[i, j, k]; }
                            else 
                            {
                                _Q.Q4_n[i, j, k] = Next_value_Q4(i, j, k);
                                _Q.Q4_n[i, j, k] = (_Q.Q4[i, j, k] + _P.w * _P.dz * _Q.Q4_i[i, j, k]) / (1 + _P.w * _P.dz); 
                            }
                            break;
                        case Q_tensor.FROZEN:
                        default:
                            break;
                    }
                    if (_Q.Q_type[i, j, k] != Q_tensor.LC && _Q.Q_type[i, j, k] != Q_tensor.B_PERIODIC) { continue; }
                    _Q.Q4_n[i, j, k] = Next_value_Q4(i, j, k);
                }
            }
        }
    }
    private void Iteration_Q5()
    {
        for (int i = 0; i < _Q.Nx; i++)
        {
            for (int j = 0; j < _Q.Ny; j++)
            {
                for (int k = 0; k < _Q.Nz; k++)
                {
                    switch (_Q.Q_type[i, j, k])
                    {
                        case Q_tensor.LC:
                        case Q_tensor.B_PERIODIC:
                            _Q.Q5_n[i, j, k] = Next_value_Q5(i, j, k);
                            break;
                        case Q_tensor.B_FREE:
                            if (i == 0) { _Q.Q5_n[i, j, k] = _Q.Q5[i + 1, j, k]; }
                            else if (j == 0) { _Q.Q5_n[i, j, k] = _Q.Q5[i, j + 1, k]; }
                            else if (k == 0) { _Q.Q5_n[i, j, k] = _Q.Q5[i, j, k + 1]; }
                            else if (i == _Q.Nx - 1) { _Q.Q5_n[i, j, k] = _Q.Q5[i - 1, j, k]; }
                            else if (i == _Q.Ny - 1) { _Q.Q5_n[i, j, k] = _Q.Q5[i, j - 1, k]; }
                            else if (i == _Q.Nz - 1) { _Q.Q5_n[i, j, k] = _Q.Q5[i, j, k - 1]; }
                            break;
                        case Q_tensor.I_DEGENERATE:
                            _Q.Q5_n[i, j, k] = Next_value_Q5(i, j, k);
                            break;
                        case Q_tensor.I_PLANAR:
                        case Q_tensor.I_HOMEOTROPIC:
                            if (_P.w >= Parameters.w_c) { _Q.Q5_n[i, j, k] = _Q.Q5_i[i, j, k]; }
                            else 
                            {
                                _Q.Q5_n[i, j, k] = Next_value_Q5(i, j, k);
                                _Q.Q5_n[i, j, k] = (_Q.Q5[i, j, k] + _P.w * _P.dz * _Q.Q5_i[i, j, k]) / (1 + _P.w * _P.dz); 
                            }
                            break;
                        case Q_tensor.FROZEN:
                        default:
                            break;
                    }
                    if (_Q.Q_type[i, j, k] != Q_tensor.LC && _Q.Q_type[i, j, k] != Q_tensor.B_PERIODIC) { continue; }
                    _Q.Q5_n[i, j, k] = Next_value_Q5(i, j, k);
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
                    switch (_Q.Q_type[i, j, k])
                    {
                        case Q_tensor.LC:
                        case Q_tensor.B_PERIODIC:
                            _Q.Q1_n[i, j, k] = Next_value_Q1(i, j, k);
                            break;
                        case Q_tensor.B_FREE:
                            if (i == 0) { _Q.Q1_n[i, j, k] = _Q.Q1[i + 1, j, k]; }
                            else if (j == 0) { _Q.Q1_n[i, j, k] = _Q.Q1[i, j + 1, k]; }
                            else if (k == 0) { _Q.Q1_n[i, j, k] = _Q.Q1[i, j, k + 1]; }
                            else if (i == _Q.Nx - 1) { _Q.Q1_n[i, j, k] = _Q.Q1[i - 1, j, k]; }
                            else if (i == _Q.Ny - 1) { _Q.Q1_n[i, j, k] = _Q.Q1[i, j - 1, k]; }
                            else if (i == _Q.Nz - 1) { _Q.Q1_n[i, j, k] = _Q.Q1[i, j, k - 1]; }
                            break;
                        case Q_tensor.I_DEGENERATE:
                            _Q.Q1_n[i, j, k] = Next_value_Q1(i, j, k);
                            break;
                        case Q_tensor.I_PLANAR:
                        case Q_tensor.I_HOMEOTROPIC:
                            if (_P.w >= Parameters.w_c) { _Q.Q1_n[i, j, k] = _Q.Q1_i[i, j, k]; }
                            else 
                            {
                                _Q.Q1_n[i, j, k] = Next_value_Q1(i, j, k);
                                _Q.Q1_n[i, j, k] = (_Q.Q1[i, j, k] + _P.w * _P.dz * _Q.Q1_i[i, j, k]) / (1 + _P.w * _P.dz); 
                            }
                            break;
                        case Q_tensor.FROZEN:
                        default:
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
                    switch (_Q.Q_type[i, j, k])
                    {
                        case Q_tensor.LC:
                        case Q_tensor.B_PERIODIC:
                            _Q.Q2_n[i, j, k] = Next_value_Q2(i, j, k);
                            break;
                        case Q_tensor.B_FREE:
                            if (i == 0) { _Q.Q2_n[i, j, k] = _Q.Q2[i + 1, j, k]; }
                            else if (j == 0) { _Q.Q2_n[i, j, k] = _Q.Q2[i, j + 1, k]; }
                            else if (k == 0) { _Q.Q2_n[i, j, k] = _Q.Q2[i, j, k + 1]; }
                            else if (i == _Q.Nx - 1) { _Q.Q2_n[i, j, k] = _Q.Q2[i - 1, j, k]; }
                            else if (i == _Q.Ny - 1) { _Q.Q2_n[i, j, k] = _Q.Q2[i, j - 1, k]; }
                            else if (i == _Q.Nz - 1) { _Q.Q2_n[i, j, k] = _Q.Q2[i, j, k - 1]; }
                            break;
                        case Q_tensor.I_DEGENERATE:
                            _Q.Q2_n[i, j, k] = Next_value_Q2(i, j, k);
                            Surface_term_planar_degenerate_old(i, j, k);
                            break;
                        case Q_tensor.I_PLANAR:
                        case Q_tensor.I_HOMEOTROPIC:
                            if (_P.w >= Parameters.w_c) { _Q.Q2_n[i, j, k] = _Q.Q2_i[i, j, k]; }
                            else 
                            {
                                _Q.Q2_n[i, j, k] = Next_value_Q2(i, j, k);
                                _Q.Q2_n[i, j, k] = (_Q.Q2[i, j, k] + _P.w * _P.dz * _Q.Q2_i[i, j, k]) / (1 + _P.w * _P.dz); 
                            }
                            break;
                        case Q_tensor.FROZEN:
                        default:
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
                    switch (_Q.Q_type[i, j, k])
                    {
                        case Q_tensor.LC:
                        case Q_tensor.B_PERIODIC:
                            _Q.Q3_n[i, j, k] = Next_value_Q3(i, j, k);
                            break;
                        case Q_tensor.B_FREE:
                            if (i == 0) { _Q.Q3_n[i, j, k] = _Q.Q3[i + 1, j, k]; }
                            else if (j == 0) { _Q.Q3_n[i, j, k] = _Q.Q3[i, j + 1, k]; }
                            else if (k == 0) { _Q.Q3_n[i, j, k] = _Q.Q3[i, j, k + 1]; }
                            else if (i == _Q.Nx - 1) { _Q.Q3_n[i, j, k] = _Q.Q3[i - 1, j, k]; }
                            else if (i == _Q.Ny - 1) { _Q.Q3_n[i, j, k] = _Q.Q3[i, j - 1, k]; }
                            else if (i == _Q.Nz - 1) { _Q.Q3_n[i, j, k] = _Q.Q3[i, j, k - 1]; }
                            break;
                        case Q_tensor.I_DEGENERATE:
                            _Q.Q3_n[i, j, k] = Next_value_Q3(i, j, k);
                            Surface_term_planar_degenerate_old(i, j, k);
                            break;
                        case Q_tensor.I_PLANAR:
                        case Q_tensor.I_HOMEOTROPIC:
                            if (_P.w >= Parameters.w_c) { _Q.Q3_n[i, j, k] = _Q.Q3_i[i, j, k]; }
                            else 
                            {
                                _Q.Q3_n[i, j, k] = Next_value_Q3(i, j, k);
                                _Q.Q3_n[i, j, k] = (_Q.Q3[i, j, k] + _P.w * _P.dz * _Q.Q3_i[i, j, k]) / (1 + _P.w * _P.dz); 
                            }
                            break;
                        case Q_tensor.FROZEN:
                        default:
                            break;
                    }
                    if (_Q.Q_type[i, j, k] != Q_tensor.LC && _Q.Q_type[i, j, k] != Q_tensor.B_PERIODIC) { continue; }
                    _Q.Q3_n[i, j, k] = Next_value_Q3(i, j, k);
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
                    switch (_Q.Q_type[i, j, k])
                    {
                        case Q_tensor.LC:
                        case Q_tensor.B_PERIODIC:
                            _Q.Q4_n[i, j, k] = Next_value_Q4(i, j, k);
                            break;
                        case Q_tensor.B_FREE:
                            if (i == 0) { _Q.Q4_n[i, j, k] = _Q.Q4[i + 1, j, k]; }
                            else if (j == 0) { _Q.Q4_n[i, j, k] = _Q.Q4[i, j + 1, k]; }
                            else if (k == 0) { _Q.Q4_n[i, j, k] = _Q.Q4[i, j, k + 1]; }
                            else if (i == _Q.Nx - 1) { _Q.Q4_n[i, j, k] = _Q.Q4[i - 1, j, k]; }
                            else if (i == _Q.Ny - 1) { _Q.Q4_n[i, j, k] = _Q.Q4[i, j - 1, k]; }
                            else if (i == _Q.Nz - 1) { _Q.Q4_n[i, j, k] = _Q.Q4[i, j, k - 1]; }
                            break;
                        case Q_tensor.I_DEGENERATE:
                            _Q.Q4_n[i, j, k] = Next_value_Q4(i, j, k);
                            break;
                        case Q_tensor.I_PLANAR:
                        case Q_tensor.I_HOMEOTROPIC:
                            if (_P.w >= Parameters.w_c) { _Q.Q4_n[i, j, k] = _Q.Q4_i[i, j, k]; }
                            else 
                            {
                                _Q.Q4_n[i, j, k] = Next_value_Q4(i, j, k);
                                _Q.Q4_n[i, j, k] = (_Q.Q4[i, j, k] + _P.w * _P.dz * _Q.Q4_i[i, j, k]) / (1 + _P.w * _P.dz); 
                            }
                            break;
                        case Q_tensor.FROZEN:
                        default:
                            break;
                    }
                    if (_Q.Q_type[i, j, k] != Q_tensor.LC && _Q.Q_type[i, j, k] != Q_tensor.B_PERIODIC) { continue; }
                    _Q.Q4_n[i, j, k] = Next_value_Q4(i, j, k);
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
                    switch (_Q.Q_type[i, j, k])
                    {
                        case Q_tensor.LC:
                        case Q_tensor.B_PERIODIC:
                            _Q.Q5_n[i, j, k] = Next_value_Q5(i, j, k);
                            break;
                        case Q_tensor.B_FREE:
                            if (i == 0) { _Q.Q5_n[i, j, k] = _Q.Q5[i + 1, j, k]; }
                            else if (j == 0) { _Q.Q5_n[i, j, k] = _Q.Q5[i, j + 1, k]; }
                            else if (k == 0) { _Q.Q5_n[i, j, k] = _Q.Q5[i, j, k + 1]; }
                            else if (i == _Q.Nx - 1) { _Q.Q5_n[i, j, k] = _Q.Q5[i - 1, j, k]; }
                            else if (i == _Q.Ny - 1) { _Q.Q5_n[i, j, k] = _Q.Q5[i, j - 1, k]; }
                            else if (i == _Q.Nz - 1) { _Q.Q5_n[i, j, k] = _Q.Q5[i, j, k - 1]; }
                            break;
                        case Q_tensor.I_DEGENERATE:
                            _Q.Q5_n[i, j, k] = Next_value_Q5(i, j, k);
                            break;
                        case Q_tensor.I_PLANAR:
                        case Q_tensor.I_HOMEOTROPIC:
                            if (_P.w >= Parameters.w_c) { _Q.Q5_n[i, j, k] = _Q.Q5_i[i, j, k]; }
                            else 
                            {
                                _Q.Q5_n[i, j, k] = Next_value_Q5(i, j, k);
                                _Q.Q5_n[i, j, k] = (_Q.Q5[i, j, k] + _P.w * _P.dz * _Q.Q5_i[i, j, k]) / (1 + _P.w * _P.dz); 
                            }
                            break;
                        case Q_tensor.FROZEN:
                        default:
                            break;
                    }
                    if (_Q.Q_type[i, j, k] != Q_tensor.LC && _Q.Q_type[i, j, k] != Q_tensor.B_PERIODIC) { continue; }
                    _Q.Q5_n[i, j, k] = Next_value_Q5(i, j, k);
                }
            }
        });
    }

    #endregion

    #region Next value calculation

    protected virtual double Next_value_Q1(int i, int j, int k)
    {
        double EL_en, f_c, f_e, f_f, result;
        Q_tensor.Q_point QQ1 = _Q.Q_values(i, j, k);
        
        f_c = Condensation_term_Q1(QQ1);
        f_e = Elastic_term_Q1(i, j, k);
        f_f = Field_term_Q1(QQ1);
        EL_en = f_c * _P.AA + f_e + f_f * _P.AA;

        result = Subsequent_value_Q1(QQ1, EL_en);
        if (Math.Abs(_Q.Q1[i, j, k] - result) > _P.eps) { _P.nap++; }

        return result;
    }
    protected virtual double Next_value_Q2(int i, int j, int k)
    {
        double EL_en, f_c, f_e, f_f, result;
        Q_tensor.Q_point QQ2 = _Q.Q_values(i, j, k);
        
        f_c = Condensation_term_Q2(QQ2);
        f_e = Elastic_term_Q2(i, j, k);
        f_f = Field_term_Q2(QQ2);
        EL_en = f_c * _P.AA + f_e + f_f * _P.AA;

        result = Subsequent_value_Q2(QQ2, EL_en);
        if (Math.Abs(_Q.Q2[i, j, k] - result) > _P.eps) { _P.nap++; }

        return result;
    }
    protected virtual double Next_value_Q3(int i, int j, int k)
    {
        double EL_en, f_c, f_e, f_f, result;
        Q_tensor.Q_point QQ3 = _Q.Q_values(i, j, k);
        
        f_c = Condensation_term_Q3(QQ3);
        f_e = Elastic_term_Q3(i, j, k);
        f_f = Field_term_Q3(QQ3);
        EL_en = f_c * _P.AA + f_e + f_f * _P.AA;

        result = Subsequent_value_Q3(QQ3, EL_en);
        if (Math.Abs(_Q.Q3[i, j, k] - result) > _P.eps) { _P.nap++; }

        return result;
    }
    protected virtual double Next_value_Q4(int i, int j, int k)
    {
        double EL_en, f_c, f_e, f_f, result;
        Q_tensor.Q_point QQ4 = _Q.Q_values(i, j, k);
        
        f_c = Condensation_term_Q4(QQ4);
        f_e = Elastic_term_Q4(i, j, k);
        f_f = Field_term_Q4(QQ4);
        EL_en = f_c * _P.AA + f_e + f_f * _P.AA;

        result = Subsequent_value_Q4(QQ4, EL_en);
        if (Math.Abs(_Q.Q4[i, j, k] - result) > _P.eps) { _P.nap++; }

        return result;
    }
    protected virtual double Next_value_Q5(int i, int j, int k)
    {
        double EL_en, f_c, f_e, f_f, result;
        Q_tensor.Q_point QQ5 = _Q.Q_values(i, j, k);
        
        f_c = Condensation_term_Q5(QQ5);
        f_e = Elastic_term_Q5(i, j, k);
        f_f = Field_term_Q5(QQ5);
        EL_en = f_c * _P.AA + f_e + f_f * _P.AA;

        result = Subsequent_value_Q5(QQ5, EL_en);
        if (Math.Abs(_Q.Q5[i, j, k] - result) > _P.eps) { _P.nap++; }

        return result;
    }

    #endregion

    #region Condensation terms
    private double Condensation_term_Q1(Q_tensor.Q_point QQ)
    {
        double tr_Q2 = Analysis.Half_trQ_square(QQ);

        double result = -_P.t * QQ.q1 / 6.0 - (6.0 * QQ.q1 * QQ.q1 - 2.0 * QQ.q2 * QQ.q2 - 2.0 * QQ.q3 * QQ.q3 + QQ.q4 * QQ.q4 + QQ.q5 * QQ.q5) / 6.0 - (QQ.q1 * tr_Q2) / 2.0;

        return result;
    }
    private double Condensation_term_Q2(Q_tensor.Q_point QQ)
    {
        double tr_Q2 = Analysis.Half_trQ_square(QQ);

        return -_P.t * QQ.q2 / 6.0 + (4.0 * QQ.q1 * QQ.q2 + QQ.q4 * QQ.q4 - QQ.q5 * QQ.q5) / 2.0 - (QQ.q2 * tr_Q2) / 2.0;
    }
    private double Condensation_term_Q3(Q_tensor.Q_point QQ)
    {
        double tr_Q2 = Analysis.Half_trQ_square(QQ);

        return -_P.t * QQ.q3 / 6.0 + 2.0 * QQ.q1 * QQ.q3 + QQ.q4 * QQ.q5 - (QQ.q3 * tr_Q2) / 2.0;
    }
    private double Condensation_term_Q4(Q_tensor.Q_point QQ)
    {
        double tr_Q2 = Analysis.Half_trQ_square(QQ);

        return -_P.t * QQ.q4 / 6.0 - QQ.q1 * QQ.q4 + QQ.q2 * QQ.q4 + QQ.q3 * QQ.q5 - (QQ.q4 * tr_Q2) / 2.0;
    }
    private double Condensation_term_Q5(Q_tensor.Q_point QQ)
    {
        double tr_Q2 = Analysis.Half_trQ_square(QQ);

        return -_P.t * QQ.q5 / 6.0 - QQ.q1 * QQ.q5 - QQ.q2 * QQ.q5 + QQ.q3 * QQ.q4 - QQ.q5 * tr_Q2 / 2.0;
    }

    #endregion

    #region Elastic terms (Chiral terms to be added)

    protected virtual double Elastic_term_Q1(int i, int j, int k)
    {
        //q4dy = Calculus.D(_Q.Q4[i, jm, k], _Q.Q4[i, jp, k], _P.dy);
        //q5dx = Calculus.D(_Q.Q5[im, j, k], _Q.Q5[ip, j, k], _P.dx);

        return Elastic_term_generic(i, j, k, _Q.Q1); // + _P.L_chiral * (-q4dy + q5dx) / 4.0;
    }
    protected virtual double Elastic_term_Q2(int i, int j, int k)
    {
        return Elastic_term_generic(i, j, k, _Q.Q2);
    }
    protected virtual double Elastic_term_Q3(int i, int j, int k)
    {
        return Elastic_term_generic(i, j, k, _Q.Q3);
    }
    protected virtual double Elastic_term_Q4(int i, int j, int k)
    {
        return Elastic_term_generic(i, j, k, _Q.Q4);
    }
    protected virtual double Elastic_term_Q5(int i, int j, int k)
    {
        return Elastic_term_generic(i, j, k, _Q.Q5);
    }

    protected virtual double Elastic_term_generic(int i, int j, int k, double[,,] Qi)
    {
        double d_x, d_y, d_z;

        Analysis.Periodic_conditions(_Q.Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(_Q.Ny, j, out int jm, out int jp);
        Analysis.Periodic_conditions(_Q.Nz, k, out int km, out int kp);

        d_x = Calculus.D2(Qi[im, j, k], Qi[i, j, k], Qi[ip, j, k], _P.dx);
        d_y = Calculus.D2(Qi[i, jm, k], Qi[i, j, k], Qi[i, jp, k], _P.dy);
        d_z = Calculus.D2(Qi[i, j, km], Qi[i, j, k], Qi[i, j, kp], _P.dz);

        return d_x + d_y + d_z;
    }

    #endregion

    #region Field terms

    private double Field_term_Q1(Q_tensor.Q_point QQ)
    {
        return _P.delta_eps * (QQ.E[0] * QQ.E[0] + QQ.E[1] * QQ.E[1] - 2.0 * QQ.E[2] * QQ.E[2]) / 12.0 + _P.delta_mu * (QQ.B[0] * QQ.B[0] + QQ.B[1] * QQ.B[1] - 2.0 * QQ.B[2] * QQ.B[2]) / 12.0;
    }
    private double Field_term_Q2(Q_tensor.Q_point QQ)
    {
        return _P.delta_eps * (QQ.E[0] * QQ.E[0] - QQ.E[1] * QQ.E[1]) / 4.0 + _P.delta_mu * (QQ.B[0] * QQ.B[0] - QQ.B[1] * QQ.B[1]) / 4.0;
    }
    private double Field_term_Q3(Q_tensor.Q_point QQ)
    {
        return _P.delta_eps * QQ.E[0] * QQ.E[1] / 2.0 + _P.delta_mu * QQ.B[0] * QQ.B[1] / 2.0;
    }
    private double Field_term_Q4(Q_tensor.Q_point QQ)
    {
        return _P.delta_eps * QQ.E[0] * QQ.E[2] / 2.0 + _P.delta_mu * QQ.B[0] * QQ.B[2] / 2.0;
    }
    private double Field_term_Q5(Q_tensor.Q_point QQ)
    {
        return _P.delta_eps * QQ.E[1] * QQ.E[2] / 2.0 + _P.delta_mu * QQ.B[1] * QQ.B[2] / 2.0;
    }

    #endregion

    #region Surface terms

    private void Interface_interactions()
    {
        for (int i = 0; i < _Q.Nx; i++)
        {
            for (int j = 0; j < _Q.Ny; j++)
            {
                for (int k = 0; k < _Q.Nz; k++)
                {
                    if (_Q.Q_type[i, j, k] == Q_tensor.LC) { continue; }
                    if (_Q.Q_type[i, j, k] == Q_tensor.FROZEN) { continue; }
                    if (_Q.Q_type[i, j, k] == Q_tensor.B_PERIODIC) { continue; }

                    switch (_Q.Q_type[i, j, k])
                    {
                        case Q_tensor.B_FREE:
                            if (i == 0) { Boundary_term_free(i, j, k, 1, j, k); }
                            else if (j == 0) { Boundary_term_free(i, j, k, i, 1, k); }
                            else if (k == 0) { Boundary_term_free(i, j, k, i, j, 1); }
                            else if (i == _Q.Nx - 1) { Boundary_term_free(i, j, k, _Q.Nx - 2, j, k); }
                            else if (i == _Q.Ny - 1) { Boundary_term_free(i, j, k, i, _Q.Ny - 2, k); }
                            else if (i == _Q.Nz - 1) { Boundary_term_free(i, j, k, i, j, _Q.Nz - 2); }
                            break;
                        case Q_tensor.I_DEGENERATE:
                            if (_P.w >= Parameters.w_c) { Surface_term_planar_degenerate_old(i, j, k); }
                            else { Surface_term_planar_degenerate_old(i, j, k); }
                            break;
                        case Q_tensor.I_PLANAR:
                        case Q_tensor.I_HOMEOTROPIC:
                            if (_P.w >= Parameters.w_c) { Surface_term_strong(i, j, k); }
                            else { Surface_term_weak(i, j, k); }
                            break;
                    }
                }
            }
        }
    }

    private void Boundary_term_free(int i, int j, int k, int i_n, int j_n, int k_n)
    {
        _Q.Q1_n[i, j, k] = _Q.Q1[i_n, j_n, k_n];
        _Q.Q2_n[i, j, k] = _Q.Q2[i_n, j_n, k_n];
        _Q.Q3_n[i, j, k] = _Q.Q3[i_n, j_n, k_n];
        _Q.Q4_n[i, j, k] = _Q.Q4[i_n, j_n, k_n];
        _Q.Q5_n[i, j, k] = _Q.Q5[i_n, j_n, k_n];
    }

    private void Surface_term_strong(int i, int j, int k)
    {
        _Q.Q1_n[i, j, k] = _Q.Q1_i[i, j, k];
        _Q.Q2_n[i, j, k] = _Q.Q2_i[i, j, k];
        _Q.Q3_n[i, j, k] = _Q.Q3_i[i, j, k];
        _Q.Q4_n[i, j, k] = _Q.Q4_i[i, j, k];
        _Q.Q5_n[i, j, k] = _Q.Q5_i[i, j, k];
    }
    
    private void Surface_term_weak(int i, int j, int k)
    {
        _Q.Q1_n[i, j, k] = (_Q.Q1[i, j, k] + _P.w * _P.dz * _Q.Q1_i[i, j, k]) / (1 + _P.w * _P.dz);
        _Q.Q2_n[i, j, k] = (_Q.Q2[i, j, k] + _P.w * _P.dz * _Q.Q2_i[i, j, k]) / (1 + _P.w * _P.dz);
        _Q.Q3_n[i, j, k] = (_Q.Q3[i, j, k] + _P.w * _P.dz * _Q.Q3_i[i, j, k]) / (1 + _P.w * _P.dz);
        _Q.Q4_n[i, j, k] = (_Q.Q4[i, j, k] + _P.w * _P.dz * _Q.Q4_i[i, j, k]) / (1 + _P.w * _P.dz);
        _Q.Q5_n[i, j, k] = (_Q.Q5[i, j, k] + _P.w * _P.dz * _Q.Q5_i[i, j, k]) / (1 + _P.w * _P.dz);

    }

    private void Surface_term_planar_degenerate_old(int i, int j, int k)
    {
        double dvafi = Math.Atan2(_Q.Q3[i, j, k], _Q.Q2[i, j, k]);

        _Q.Q2_n[i, j, k] = _P.tt * Math.Cos(dvafi) / 2.0;
        _Q.Q2_n[i, j, k] = _P.tt * Math.Sin(dvafi) / 2.0;
    }
    
    private void Surface_term_planar_degenerate(int i, int j, int k)
    {
        double dvafi = Math.Atan2(_Q.Q3[i, j, k], _Q.Q2[i, j, k]);

        _Q.Q2_n[i, j, k] = _P.tt * Math.Cos(dvafi) / 2.0;
        _Q.Q2_n[i, j, k] = _P.tt * Math.Sin(dvafi) / 2.0;

    }

    #endregion

    #region Calculating subsequent value

    protected virtual double Subsequent_value_Q1(Q_tensor.Q_point QQ, double EL_en)
    {
        double dEL_en;
        double tr_Q2 = Analysis.Half_trQ_square(QQ.q1, QQ.q2, QQ.q3, QQ.q4, QQ.q5);

        dEL_en = -_P.t / 6.0 - 2.0 * QQ.q1 - (tr_Q2 + 6.0 * QQ.q1 * QQ.q1) / 2.0;
        dEL_en = -2.0 / (_P.dx * _P.dx) - 2.0 / (_P.dy * _P.dy) - 2.0 / (_P.dz * _P.dz) + dEL_en * _P.AA;

        return QQ.q1 - _P.kor * EL_en / dEL_en;
    }
    protected virtual double Subsequent_value_Q2(Q_tensor.Q_point QQ, double EL_en)
    {
        double dEL_en;

        double tr_Q2 = Analysis.Half_trQ_square(QQ.q1, QQ.q2, QQ.q3, QQ.q4, QQ.q5);

        dEL_en = -_P.t / 6.0 + 2.0 * QQ.q1 - (tr_Q2 + 2.0 * QQ.q2 * QQ.q2) / 2.0;
        dEL_en = -2.0 / (_P.dx * _P.dx) - 2.0 / (_P.dy * _P.dy) - 2.0 / (_P.dz * _P.dz) + dEL_en * _P.AA;

        return QQ.q2 - _P.kor * EL_en / dEL_en;
    }
    protected virtual double Subsequent_value_Q3(Q_tensor.Q_point QQ, double EL_en)
    {
        double dEL_en;

        double tr_Q2 = Analysis.Half_trQ_square(QQ.q1, QQ.q2, QQ.q3, QQ.q4, QQ.q5);

        dEL_en = -_P.t / 6.0 + 2.0 * QQ.q1 - (tr_Q2 + 2.0 * QQ.q3 * QQ.q3) / 2.0;
        dEL_en = -2.0 / (_P.dx * _P.dx) - 2.0 / (_P.dy * _P.dy) - 2.0 / (_P.dz * _P.dz) + dEL_en * _P.AA;

        return QQ.q3 - _P.kor * EL_en / dEL_en;
    }
    protected virtual double Subsequent_value_Q4(Q_tensor.Q_point QQ, double EL_en)
    {
        double dEL_en;

        double tr_Q2 = Analysis.Half_trQ_square(QQ.q1, QQ.q2, QQ.q3, QQ.q4, QQ.q5);

        dEL_en = -_P.t / 6.0 - QQ.q1 + QQ.q2 - (tr_Q2 + 2.0 * QQ.q4 * QQ.q4) / 2.0;
        dEL_en = -2.0 / (_P.dx * _P.dx) - 2.0 / (_P.dy * _P.dy) - 2.0 / (_P.dz * _P.dz) + dEL_en * _P.AA;

        return QQ.q4 - _P.kor * EL_en / dEL_en;
    }
    protected virtual double Subsequent_value_Q5(Q_tensor.Q_point QQ, double EL_en)
    {
        double dEL_en;

        double tr_Q2 = Analysis.Half_trQ_square(QQ.q1, QQ.q2, QQ.q3, QQ.q4, QQ.q5);

        dEL_en = -_P.t / 6.0 - QQ.q1 - QQ.q2 - (tr_Q2 + 2.0 * QQ.q5 * QQ.q5) / 2.0;
        dEL_en = -2.0 / (_P.dx * _P.dx) - 2.0 / (_P.dy * _P.dy) - 2.0 / (_P.dz * _P.dz) + dEL_en * _P.AA;

        return QQ.q5 - _P.kor * EL_en / dEL_en;
    }

    #endregion

}

public class Time_evolution : Minimization
{
    public Time_evolution(Q_tensor Q, Parameters P, int it_out) : base(Q, P, it_out) { }
    
    protected override double Subsequent_value_Q1(Q_tensor.Q_point QQ, double EL_en)
    {
        return QQ.q1 + _P.dt * 2.0 * EL_en / _P.gamma;
    }
    protected override double Subsequent_value_Q2(Q_tensor.Q_point QQ, double EL_en)
    {
        return QQ.q2 + _P.dt * 2.0 * EL_en / _P.gamma;
    }
    protected override double Subsequent_value_Q3(Q_tensor.Q_point QQ, double EL_en)
    {
        return QQ.q3 + _P.dt * 2.0 * EL_en / _P.gamma;
    }
    protected override double Subsequent_value_Q4(Q_tensor.Q_point QQ, double EL_en)
    {
        return QQ.q4 + _P.dt * 2.0 * EL_en / _P.gamma;
    }
    protected override double Subsequent_value_Q5(Q_tensor.Q_point QQ, double EL_en)
    {
        return QQ.q5 + _P.dt * 2.0 * EL_en / _P.gamma;
    }

}

public class Inequal_L : Minimization
{
    public Inequal_L(Q_tensor Q, Parameters P, int it_out) : base(Q, P, it_out) { }

    protected override double Elastic_term_Q1(int i, int j, int k)
    {
        _Q.Q_values(i, j, k, out double q1, out double q2, out double q3, out double q4, out double q5);
        double l1, l2, l3_1, l3_2;
        double q1dx, q1dy, q1dz, q2dx, q2dy, q3dx, q3dy, q4dx, q4dz, q5dy, q5dz;
        double q1d2x, q1d2y, q1d2z, q2d2x, q2d2y, qd1, qd2, q1dxy, q1dxz, q1dyz, q3dxy, q4dxz, q5dyz;
        
        Analysis.Periodic_conditions(_Q.Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(_Q.Ny, j, out int jm, out int jp);
        Analysis.Periodic_conditions(_Q.Nz, k, out int km, out int kp);

        #region First order derivatives

        q1dx = Calculus.D(_Q.Q1[im, j, k], _Q.Q1[ip, j, k], _P.dx);
        q1dy = Calculus.D(_Q.Q1[i, jm, k], _Q.Q1[i, jp, k], _P.dy);
        q1dz = Calculus.D(_Q.Q1[i, j, km], _Q.Q1[i, j, kp], _P.dz);

        q2dx = Calculus.D(_Q.Q2[im, j, k], _Q.Q2[ip, j, k], _P.dx);
        q2dy = Calculus.D(_Q.Q2[i, jm, k], _Q.Q2[i, jp, k], _P.dy);

        q3dx = Calculus.D(_Q.Q3[im, j, k], _Q.Q3[ip, j, k], _P.dx);
        q3dy = Calculus.D(_Q.Q3[i, jm, k], _Q.Q3[i, jp, k], _P.dy);

        q4dx = Calculus.D(_Q.Q4[im, j, k], _Q.Q4[ip, j, k], _P.dx);
        q4dz = Calculus.D(_Q.Q4[i, jm, k], _Q.Q4[i, jp, k], _P.dz);

        q5dy = Calculus.D(_Q.Q5[im, j, k], _Q.Q5[ip, j, k], _P.dy);
        q5dz = Calculus.D(_Q.Q5[i, jm, k], _Q.Q5[i, jp, k], _P.dz);

        #endregion

        #region Second order derivatives

        q1d2x = Calculus.D2(_Q.Q1[im, j, k], _Q.Q1[i, j, k], _Q.Q1[ip, j, k], _P.dx);
        q1d2y = Calculus.D2(_Q.Q1[i, jm, k], _Q.Q1[i, j, k], _Q.Q1[i, jp, k], _P.dy);
        q1d2z = Calculus.D2(_Q.Q1[i, j, km], _Q.Q1[i, j, k], _Q.Q1[i, j, kp], _P.dz);

        q2d2x = Calculus.D2(_Q.Q2[im, j, k], _Q.Q2[i, j, k], _Q.Q2[ip, j, k], _P.dx);
        q2d2y = Calculus.D2(_Q.Q2[i, jm, k], _Q.Q2[i, j, k], _Q.Q2[i, jp, k], _P.dy);

        #endregion

        #region Mixed second order derivatives

        qd1 = Calculus.D(_Q.Q1[im, jm, k], _Q.Q1[ip, jm, k], _P.dx);
        qd2 = Calculus.D(_Q.Q1[im, jp, k], _Q.Q1[ip, jp, k], _P.dx);
        q1dxy = Calculus.D(qd1, qd2, _P.dy);

        qd1 = Calculus.D(_Q.Q1[im, j, km], _Q.Q1[ip, j, km], _P.dx);
        qd2 = Calculus.D(_Q.Q1[im, j, kp], _Q.Q1[ip, j, kp], _P.dx);
        q1dxz = Calculus.D(qd1, qd2, _P.dz);

        qd1 = Calculus.D(_Q.Q1[i, jm, km], _Q.Q1[i, jp, km], _P.dy);
        qd2 = Calculus.D(_Q.Q1[i, jm, kp], _Q.Q1[i, jp, kp], _P.dy);
        q1dyz = Calculus.D(qd1, qd2, _P.dz);

        qd1 = Calculus.D(_Q.Q3[im, jm, k], _Q.Q3[ip, jm, k], _P.dx);
        qd2 = Calculus.D(_Q.Q3[im, jp, k], _Q.Q3[ip, jp, k], _P.dx);
        q3dxy = Calculus.D(qd1, qd2, _P.dy);

        qd1 = Calculus.D(_Q.Q4[im, j, km], _Q.Q4[ip, j, km], _P.dx);
        qd2 = Calculus.D(_Q.Q4[im, j, kp], _Q.Q4[ip, j, kp], _P.dx);
        q4dxz = Calculus.D(qd1, qd2, _P.dz);

        qd1 = Calculus.D(_Q.Q5[i, jm, km], _Q.Q5[i, jp, km], _P.dy);
        qd2 = Calculus.D(_Q.Q5[i, jm, kp], _Q.Q5[i, jp, kp], _P.dy);
        q5dyz = Calculus.D(qd1, qd2, _P.dz);

        #endregion

        l1 = q1d2x + q1d2y + q1d2z;
        l2 = q1d2x + q1d2y + 4.0 * q1d2z + q2d2x - q2d2y + 2.0 * q3dxy - q4dxz - q5dyz;
        l3_1 = 2.0 * q1dz * q1dz - q5dz * q1dy - q1dy * q1dy + q1dy * q2dy - 2.0 * q5 * q1dz + q2 * q1d2y - q4dz * q1dx - q3dy * q1dx - q1dx * q1dx;
        l3_2 = -q1dx * q2dx - q1dy * q3dx - q1dz * (q5dy + q4dx) - 2.0 * q4 * q1dxz - 2.0 * q3 * q1dxy + q1 * (2.0 * q1d2z - q1d2y - q1d2x) - q2 * q1d2x;
        //l3_1 = q1 * (q1d2x + q1d2y - 4.0 * q1d2z) + q2 * (q1d2x + q1d2y) + 2.0 * q3 * q1dxy + 2.0 * q4 * q1dxz + 2.0 * q5 * q1dyz;
        //  l3_2 = q1dx * q1dx + q1dy * q1dy - 2.0 * q1dz * q1dz + q1dx * q2dx - q1dy * q2dy + q1dx * q3dy + q1dy * q3dx + q1dx * q4dz + q1dz * q4dx + q1dy * q5dz + q1dz * q5dy;

        return _P.L1 * l1 + _P.L2 * l2 / 6.0 + _P.L3 * (l3_1 + l3_2);
    }
    protected override double Elastic_term_Q2(int i, int j, int k)
    {
        return base.Elastic_term_Q2(i, j, k);
    }
    protected override double Elastic_term_Q3(int i, int j, int k)
    {
        return base.Elastic_term_Q3(i, j, k);
    }
    protected override double Elastic_term_Q4(int i, int j, int k)
    {
        return base.Elastic_term_Q4(i, j, k);
    }
    protected override double Elastic_term_Q5(int i, int j, int k)
    {
        return base.Elastic_term_Q5(i, j, k);
    }
}

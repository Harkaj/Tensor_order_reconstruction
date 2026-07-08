using System;

namespace Class_library;

public static class Q_iteration
{
    public static void Minimization(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int[,,] Q_type,
                        double[,,] Q1_n, double[,,] Q2_n, double[,,] Q3_n, double[,,] Q4_n, double[,,] Q5_n, double[,,] Q1_i, double[,,] Q2_i, double[,,] Q3_i, double[,,] Q4_i, double[,,] Q5_i,
                        int Nx, int Ny, int Nz, double t, double dx, double dy, double dz, double w, double[,,,] F, double EM_const, double AA, double kor)
    {
        Parallel.For(0, Nx, i => 
        {
            for (int j = 0; j < Ny; j++)
            {
                for (int k = 0; k < Nz; k++)
                {
                    if ((Q_type[i, j, k] & (Q_tensor.LC | Q_tensor.B_PERIODIC)) != 0)
                    {
                        Q1_n[i, j, k] = Free_energy.Q1(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, kor);
                        Q2_n[i, j, k] = Free_energy.Q2(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, kor);
                        Q3_n[i, j, k] = Free_energy.Q3(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, kor);
                        Q4_n[i, j, k] = Free_energy.Q4(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, kor);
                        Q5_n[i, j, k] = Free_energy.Q5(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, kor);

                        continue;
                    }
                    switch (Q_type[i, j, k])
                    {
                        case Q_tensor.B_FREE:
                            Interface_interactions.Boundary_term_free(Q1, Q2, Q3, Q4, Q5, Q1_n, Q2_n, Q3_n, Q4_n, Q5_n, i, j, k, Nx, Ny, Nz);
                            break;
                        case Q_tensor.I_DEGENERATE:
                            Q1_n[i, j, k] = Free_energy.Q1(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, kor);
                            Q2_n[i, j, k] = Free_energy.Q2(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, kor);
                            Q3_n[i, j, k] = Free_energy.Q3(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, kor);
                            Q4_n[i, j, k] = Free_energy.Q4(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, kor);
                            Q5_n[i, j, k] = Free_energy.Q5(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, kor);

                            Interface_interactions.Surface_term_planar_degenerate_old(Q2, Q3, Q2_n, Q3_n, Q2_i, Q3_i, i, j, k, t);
                            break;
                        case Q_tensor.I_PLANAR:
                        case Q_tensor.I_HOMEOTROPIC:
                            if (w < Parameters.w_c)
                            {
                                Q1_n[i, j, k] = Free_energy.Q1(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, kor);
                                Q2_n[i, j, k] = Free_energy.Q2(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, kor);
                                Q3_n[i, j, k] = Free_energy.Q3(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, kor);
                                Q4_n[i, j, k] = Free_energy.Q4(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, kor);
                                Q5_n[i, j, k] = Free_energy.Q5(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, kor);

                                Q1_n[i, j, k] = (Q1[i, j, k] + w * dz * Q1_i[i, j, k]) / (1 + w * dz);
                                Q2_n[i, j, k] = (Q2[i, j, k] + w * dz * Q2_i[i, j, k]) / (1 + w * dz);
                                Q3_n[i, j, k] = (Q3[i, j, k] + w * dz * Q3_i[i, j, k]) / (1 + w * dz);
                                Q4_n[i, j, k] = (Q4[i, j, k] + w * dz * Q4_i[i, j, k]) / (1 + w * dz);
                                Q5_n[i, j, k] = (Q5[i, j, k] + w * dz * Q5_i[i, j, k]) / (1 + w * dz);
                            }
                            break;
                    }
                }
            }
        });
    }

    public static void Time_evolution(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int[,,] Q_type,
                        double[,,] Q1_n, double[,,] Q2_n, double[,,] Q3_n, double[,,] Q4_n, double[,,] Q5_n, double[,,] Q1_i, double[,,] Q2_i, double[,,] Q3_i, double[,,] Q4_i, double[,,] Q5_i,
                        int Nx, int Ny, int Nz, double t, double dx, double dy, double dz, double w, double[,,,] F, double EM_const, double AA, double dt, double gamma)
    {
        Parallel.For(0, Nx, i => 
        {
            for (int j = 0; j < Ny; j++)
            {
                for (int k = 0; k < Nz; k++)
                {
                    if ((Q_type[i, j, k] & (Q_tensor.LC | Q_tensor.B_PERIODIC)) != 0)
                    {
                        Q1_n[i, j, k] = Free_energy.Q1(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, dt, gamma);
                        Q2_n[i, j, k] = Free_energy.Q2(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, dt, gamma);
                        Q3_n[i, j, k] = Free_energy.Q3(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, dt, gamma);
                        Q4_n[i, j, k] = Free_energy.Q4(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, dt, gamma);
                        Q5_n[i, j, k] = Free_energy.Q5(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, dt, gamma);

                        continue;
                    }
                    switch (Q_type[i, j, k])
                    {
                        case Q_tensor.B_FREE:
                            Interface_interactions.Boundary_term_free(Q1, Q2, Q3, Q4, Q5, Q1_n, Q2_n, Q3_n, Q4_n, Q5_n, i, j, k, Nx, Ny, Nz);
                            break;
                        case Q_tensor.I_DEGENERATE:
                            Q1_n[i, j, k] = Free_energy.Q1(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, dt, gamma);
                            Q2_n[i, j, k] = Free_energy.Q2(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, dt, gamma);
                            Q3_n[i, j, k] = Free_energy.Q3(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, dt, gamma);
                            Q4_n[i, j, k] = Free_energy.Q4(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, dt, gamma);
                            Q5_n[i, j, k] = Free_energy.Q5(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, dt, gamma);

                            Interface_interactions.Surface_term_planar_degenerate_old(Q2, Q3, Q2_n, Q3_n, Q2_i, Q3_i, i, j, k, t);
                            break;
                        case Q_tensor.I_PLANAR:
                        case Q_tensor.I_HOMEOTROPIC:
                            if (w > Parameters.w_c) { Interface_interactions.Surface_term_strong(Q1_i, Q2_i, Q3_i, Q4_i, Q5_i, Q1_n, Q2_n, Q3_n, Q4_n, Q5_n, i, j, k); }
                            else
                            {
                                Q1_n[i, j, k] = Free_energy.Q1(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, dt, gamma);
                                Q2_n[i, j, k] = Free_energy.Q2(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, dt, gamma);
                                Q3_n[i, j, k] = Free_energy.Q3(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, dt, gamma);
                                Q4_n[i, j, k] = Free_energy.Q4(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, dt, gamma);
                                Q5_n[i, j, k] = Free_energy.Q5(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA, dt, gamma);

                                Interface_interactions.Surface_term_weak(Q1, Q2, Q3, Q4, Q5, Q1_n, Q2_n, Q3_n, Q4_n, Q5_n, Q1_i, Q2_i, Q3_i, Q4_i, Q5_i, i, j, k, w, dz);
                            }
                            break;
                    }
                }
            }
        });
    }

    public static void Liquid_crystal(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int[,,] Q_type,
                        double[,,] Q1_n, double[,,] Q2_n, double[,,] Q3_n, double[,,] Q4_n, double[,,] Q5_n, double[,,] Q1_i, double[,,] Q2_i, double[,,] Q3_i, double[,,] Q4_i, double[,,] Q5_i,
                        int Nx, int Ny, int Nz, double t, double dx, double dy, double dz, double w, double[,,,] F, double EM_const, double AA, double kor, double dt, double gamma, string method)
    {
        #region Free energy calculation
        Parallel.For(0, Nx, i => 
        {
            for (int j = 0; j < Ny; j++)
            {
                for (int k = 0; k < Nz; k++)
                {
                    if ((Q_type[i, j, k] & (Q_tensor.LC | Q_tensor.B_PERIODIC)) != 0)
                    {
                        Q1_n[i, j, k] = Free_energy.Q1(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA);
                        Q2_n[i, j, k] = Free_energy.Q2(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA);
                        Q3_n[i, j, k] = Free_energy.Q3(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA);
                        Q4_n[i, j, k] = Free_energy.Q4(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA);
                        Q5_n[i, j, k] = Free_energy.Q5(Q1, Q2, Q3, Q4, Q5, i, j, k, t, Nx, Ny, Nz, dx, dy, dz, F, EM_const, AA);
                    }
                }
            }
        });
        #endregion
        
        #region Next_step-Minimization
        if (method == "MINIMIZATION")
        {
            Parallel.For(0, Nx, i => 
            {
                for (int j = 0; j < Ny; j++)
                {
                    for (int k = 0; k < Nz; k++)
                    {
                        if ((Q_type[i, j, k] & (Q_tensor.LC | Q_tensor.B_PERIODIC)) != 0)
                        {
                            Q1[i, j, k] = Next_value.Q1(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], Q1_n[i, j, k], t, dx, dy, dz, AA, kor);
                            Q2[i, j, k] = Next_value.Q2(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], Q2_n[i, j, k], t, dx, dy, dz, AA, kor);
                            Q3[i, j, k] = Next_value.Q3(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], Q3_n[i, j, k], t, dx, dy, dz, AA, kor);
                            Q4[i, j, k] = Next_value.Q4(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], Q4_n[i, j, k], t, dx, dy, dz, AA, kor);
                            Q5[i, j, k] = Next_value.Q5(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], Q5_n[i, j, k], t, dx, dy, dz, AA, kor);
                            continue;
                        }
                        
                        switch (Q_type[i, j, k])
                        {
                            case Q_tensor.B_FREE:
                                Interface_interactions.Boundary_term_free(Q1, Q2, Q3, Q4, Q5, i, j, k, Nx, Ny, Nz);
                                break;
                            case Q_tensor.I_DEGENERATE:
                                Interface_interactions.Surface_term_planar_degenerate_old(Q2, Q3, Q2_i, Q3_i, i, j, k, t);
                                break;
                            case Q_tensor.I_PLANAR:
                            case Q_tensor.I_HOMEOTROPIC:
                                if (w < Parameters.w_c)
                                {
                                    Q1[i, j, k] = (Q1[i, j, k] + w * dz * Q1_i[i, j, k]) / (1 + w * dz);
                                    Q2[i, j, k] = (Q2[i, j, k] + w * dz * Q2_i[i, j, k]) / (1 + w * dz);
                                    Q3[i, j, k] = (Q3[i, j, k] + w * dz * Q3_i[i, j, k]) / (1 + w * dz);
                                    Q4[i, j, k] = (Q4[i, j, k] + w * dz * Q4_i[i, j, k]) / (1 + w * dz);
                                    Q5[i, j, k] = (Q5[i, j, k] + w * dz * Q5_i[i, j, k]) / (1 + w * dz);
                                }
                                break;
                        }
                    }
                }
            });
        }
        #endregion

        #region Next_step-Time_evolution
        if (method == "TIME_EVOLUTION")
        {
            Parallel.For(0, Nx, i => 
            {
                for (int j = 0; j < Ny; j++)
                {
                    for (int k = 0; k < Nz; k++)
                    {
                        if ((Q_type[i, j, k] & (Q_tensor.LC | Q_tensor.B_PERIODIC)) != 0)
                        {
                            Q1[i, j, k] = Next_value.Time_evolution(Q1[i, j, k], Q1_n[i, j, k], dt, gamma);
                            Q2[i, j, k] = Next_value.Time_evolution(Q2[i, j, k], Q2_n[i, j, k], dt, gamma);
                            Q3[i, j, k] = Next_value.Time_evolution(Q3[i, j, k], Q3_n[i, j, k], dt, gamma);
                            Q4[i, j, k] = Next_value.Time_evolution(Q4[i, j, k], Q4_n[i, j, k], dt, gamma);
                            Q5[i, j, k] = Next_value.Time_evolution(Q5[i, j, k], Q5_n[i, j, k], dt, gamma);
                            continue;
                        }
                        switch (Q_type[i, j, k])
                        {
                            case Q_tensor.B_FREE:
                                Interface_interactions.Boundary_term_free(Q1, Q2, Q3, Q4, Q5, i, j, k, Nx, Ny, Nz);
                                break;
                            case Q_tensor.I_DEGENERATE:
                                Interface_interactions.Surface_term_planar_degenerate_old(Q2, Q3, Q2_i, Q3_i, i, j, k, t);
                                break;
                            case Q_tensor.I_PLANAR:
                            case Q_tensor.I_HOMEOTROPIC:
                                if (w < Parameters.w_c)
                                {
                                    Q1[i, j, k] = (Q1[i, j, k] + w * dz * Q1_i[i, j, k]) / (1 + w * dz);
                                    Q2[i, j, k] = (Q2[i, j, k] + w * dz * Q2_i[i, j, k]) / (1 + w * dz);
                                    Q3[i, j, k] = (Q3[i, j, k] + w * dz * Q3_i[i, j, k]) / (1 + w * dz);
                                    Q4[i, j, k] = (Q4[i, j, k] + w * dz * Q4_i[i, j, k]) / (1 + w * dz);
                                    Q5[i, j, k] = (Q5[i, j, k] + w * dz * Q5_i[i, j, k]) / (1 + w * dz);
                                }
                                break;
                        }
                    }
                }
            });
        }
        #endregion
    }
    
    public static void Lipid_bilayer(Lipid_bilayer L, string method)
    {
        #region Free energy calculation

        Parallel.For(0, L.Nx, i => 
        {
            for (int j = 0; j < L.Ny; j++)
            {
                for (int k = 0; k < L.Nz; k++)
                {
                    if ((L.Q_type[i, j, k] & (Q_tensor.LC | Q_tensor.B_PERIODIC)) != 0)
                    {
                        L.Q1_n[i, j, k] = Free_energy.Q1(L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, L.L1, L.L2, L.L3, L.L4, L.L5, i, j, k, L.Nx, L.Ny, L.P.dx, L.P.dy, L.P.AA, L.P.L_chiral, L.L_0, L.k_c, L.xi, L.xi_0);
                        L.Q2_n[i, j, k] = Free_energy.Q2(L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, L.L1, L.L2, L.L3, L.L4, L.L5, i, j, k, L.Nx, L.Ny, L.P.dx, L.P.dy, L.P.AA, L.P.L_chiral, L.L_0, L.k_c, L.xi, L.xi_0);
                        L.Q3_n[i, j, k] = Free_energy.Q3(L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, L.L1, L.L2, L.L3, L.L4, L.L5, i, j, k, L.Nx, L.Ny, L.P.dx, L.P.dy, L.P.AA, L.P.L_chiral, L.L_0, L.k_c, L.xi, L.xi_0);
                        L.Q4_n[i, j, k] = Free_energy.Q4(L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, L.L1, L.L2, L.L3, L.L4, L.L5, i, j, k, L.Nx, L.Ny, L.P.dx, L.P.dy, L.P.AA, L.P.L_chiral, L.L_0, L.k_c, L.xi, L.xi_0);
                        L.Q5_n[i, j, k] = Free_energy.Q5(L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, L.L1, L.L2, L.L3, L.L4, L.L5, i, j, k, L.Nx, L.Ny, L.P.dx, L.P.dy, L.P.AA, L.P.L_chiral, L.L_0, L.k_c, L.xi, L.xi_0);

                        L.L1_n[i, j, k] = Free_energy.L1(L.L1, L.L2, L.L3, L.L4, L.L5, L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, i, j, k, L.Nx, L.Ny, L.Nz, L.P.dx, L.P.dy, L.P.dz, L.L_over_Q, L.L_0, L.P.t, L.P.AA, L.k_c, L.k_e, L.xi, L.xi_0);
                        L.L2_n[i, j, k] = Free_energy.L2(L.L1, L.L2, L.L3, L.L4, L.L5, L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, i, j, k, L.Nx, L.Ny, L.Nz, L.P.dx, L.P.dy, L.P.dz, L.L_over_Q, L.L_0, L.P.t, L.P.AA, L.k_c, L.k_e, L.xi, L.xi_0);
                        L.L3_n[i, j, k] = Free_energy.L3(L.L1, L.L2, L.L3, L.L4, L.L5, L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, i, j, k, L.Nx, L.Ny, L.Nz, L.P.dx, L.P.dy, L.P.dz, L.L_over_Q, L.L_0, L.P.t, L.P.AA, L.k_c, L.k_e, L.xi, L.xi_0);
                        L.L4_n[i, j, k] = Free_energy.L4(L.L1, L.L2, L.L3, L.L4, L.L5, L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, i, j, k, L.Nx, L.Ny, L.Nz, L.P.dx, L.P.dy, L.P.dz, L.L_over_Q, L.L_0, L.P.t, L.P.AA, L.k_c, L.k_e, L.xi, L.xi_0);
                        L.L5_n[i, j, k] = Free_energy.L5(L.L1, L.L2, L.L3, L.L4, L.L5, L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, i, j, k, L.Nx, L.Ny, L.Nz, L.P.dx, L.P.dy, L.P.dz, L.L_over_Q, L.L_0, L.P.t, L.P.AA, L.k_c, L.k_e, L.xi, L.xi_0);
                        
                        continue;
                    }
                }
            }
        });

        #endregion

        #region Next_step-Minimization
        if (method == "MINIMIZATION")
        {
            Parallel.For(0, L.Nx, i => 
            {
                for (int j = 0; j < L.Ny; j++)
                {
                    for (int k = 0; k < L.Nz; k++)
                    {
                        if ((L.Q_type[i, j, k] & (Q_tensor.LC | Q_tensor.B_PERIODIC)) != 0)
                        {
                            L.Q1[i, j, k] = Next_value.Q1(L.Q1[i, j, k], L.Q2[i, j, k], L.Q3[i, j, k], L.Q4[i, j, k], L.Q5[i, j, k], L.Q1_n[i, j, k], L.P.t, L.P.dx, L.P.dy, L.P.AA, L.P.kor);
                            L.Q2[i, j, k] = Next_value.Q2(L.Q1[i, j, k], L.Q2[i, j, k], L.Q3[i, j, k], L.Q4[i, j, k], L.Q5[i, j, k], L.Q2_n[i, j, k], L.P.t, L.P.dx, L.P.dy, L.P.AA, L.P.kor);
                            L.Q3[i, j, k] = Next_value.Q3(L.Q1[i, j, k], L.Q2[i, j, k], L.Q3[i, j, k], L.Q4[i, j, k], L.Q5[i, j, k], L.Q3_n[i, j, k], L.P.t, L.P.dx, L.P.dy, L.P.AA, L.P.kor);
                            L.Q4[i, j, k] = Next_value.Q4(L.Q1[i, j, k], L.Q2[i, j, k], L.Q3[i, j, k], L.Q4[i, j, k], L.Q5[i, j, k], L.Q4_n[i, j, k], L.P.t, L.P.dx, L.P.dy, L.P.AA, L.P.kor);
                            L.Q5[i, j, k] = Next_value.Q5(L.Q1[i, j, k], L.Q2[i, j, k], L.Q3[i, j, k], L.Q4[i, j, k], L.Q5[i, j, k], L.Q1_n[i, j, k], L.P.t, L.P.dx, L.P.dy, L.P.AA, L.P.kor);

                            L.L1[i, j, k] = Next_value.Q1(L.L1[i, j, k], L.L2[i, j, k], L.L3[i, j, k], L.L4[i, j, k], L.L5[i, j, k], L.L1_n[i, j, k], L.P.t, L.P.dx, L.P.dy, L.P.AA, L.P.kor);
                            L.L2[i, j, k] = Next_value.Q2(L.L1[i, j, k], L.L2[i, j, k], L.L3[i, j, k], L.L4[i, j, k], L.L5[i, j, k], L.L2_n[i, j, k], L.P.t, L.P.dx, L.P.dy, L.P.AA, L.P.kor);
                            L.L3[i, j, k] = Next_value.Q3(L.L1[i, j, k], L.L2[i, j, k], L.L3[i, j, k], L.L4[i, j, k], L.L5[i, j, k], L.L3_n[i, j, k], L.P.t, L.P.dx, L.P.dy, L.P.AA, L.P.kor);
                            L.L4[i, j, k] = Next_value.Q4(L.L1[i, j, k], L.L2[i, j, k], L.L3[i, j, k], L.L4[i, j, k], L.L5[i, j, k], L.L4_n[i, j, k], L.P.t, L.P.dx, L.P.dy, L.P.AA, L.P.kor);
                            L.L5[i, j, k] = Next_value.Q5(L.L1[i, j, k], L.L2[i, j, k], L.L3[i, j, k], L.L4[i, j, k], L.L5[i, j, k], L.L5_n[i, j, k], L.P.t, L.P.dx, L.P.dy, L.P.AA, L.P.kor);
                            
                            continue;
                        }
                        if ((L.Q_type[i, j, k] & (Q_tensor.B_FREE)) != 0)
                        {
                            Interface_interactions.Boundary_term_free(L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, i, j, k, L.Nx, L.Ny);
                            Interface_interactions.Boundary_term_free(L.L1, L.L2, L.L3, L.L4, L.L5, i, j, k, L.Nx, L.Ny);
                        }
                    }
                }
            });
        }
        #endregion

        #region Next_step-Time_evolution
        else if (method == "TIME_EVOLUTION")
        {
            Parallel.For(0, L.Nx, i => 
            {
                for (int j = 0; j < L.Ny; j++)
                {
                    for (int k = 0; k < L.Nz; k++)
                    {
                        if ((L.Q_type[i, j, k] & (Q_tensor.LC | Q_tensor.B_PERIODIC)) != 0)
                        {
                            L.Q1[i, j, k] = Next_value.Time_evolution(L.Q1[i, j, k], L.Q1_n[i, j, k], L.P.dt, L.P.gamma);
                            L.Q2[i, j, k] = Next_value.Time_evolution(L.Q2[i, j, k], L.Q2_n[i, j, k], L.P.dt, L.P.gamma);
                            L.Q3[i, j, k] = Next_value.Time_evolution(L.Q3[i, j, k], L.Q3_n[i, j, k], L.P.dt, L.P.gamma);
                            L.Q4[i, j, k] = Next_value.Time_evolution(L.Q4[i, j, k], L.Q4_n[i, j, k], L.P.dt, L.P.gamma);
                            L.Q5[i, j, k] = Next_value.Time_evolution(L.Q5[i, j, k], L.Q5_n[i, j, k], L.P.dt, L.P.gamma);

                            L.L1[i, j, k] = Next_value.Time_evolution(L.L1[i, j, k], L.L1_n[i, j, k], L.P.dt, L.P.gamma);
                            L.L2[i, j, k] = Next_value.Time_evolution(L.L2[i, j, k], L.L2_n[i, j, k], L.P.dt, L.P.gamma);
                            L.L3[i, j, k] = Next_value.Time_evolution(L.L3[i, j, k], L.L3_n[i, j, k], L.P.dt, L.P.gamma);
                            L.L4[i, j, k] = Next_value.Time_evolution(L.L4[i, j, k], L.L4_n[i, j, k], L.P.dt, L.P.gamma);
                            L.L5[i, j, k] = Next_value.Time_evolution(L.L5[i, j, k], L.L5_n[i, j, k], L.P.dt, L.P.gamma);
                            
                            continue;
                        }
                        if ((L.Q_type[i, j, k] & (Q_tensor.B_FREE)) != 0)
                        {
                            Interface_interactions.Boundary_term_free(L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, i, j, k, L.Nx, L.Ny);
                            Interface_interactions.Boundary_term_free(L.L1, L.L2, L.L3, L.L4, L.L5, i, j, k, L.Nx, L.Ny);
                        }
                    }
                }
            });
        }
        #endregion      
    }
}

public static class Free_energy
{
    #region Minimization

    public static double Q1(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int i, int j, int k, double t, 
                        int Nx, int Ny, int Nz, double dx, double dy, double dz, double[,,,] F, double EM_const, double AA, double kor)
    {
        double f_c, f_e, EL_en, f_f;
        f_c = Condensation_energy.Q1(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q1, i, j, k, Nx, Ny, Nz, dx, dy, dz);
        f_f = Field_energy.Q1(F[i, j, k, 0], F[i, j, k, 1], F[i, j, k, 2], EM_const);
        EL_en =  f_c * AA + f_e + f_f * AA;

        return Next_value.Q1(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], EL_en, t, dx, dy, dz, AA, kor);
    }
    public static double Q2(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int i, int j, int k, double t, 
                        int Nx, int Ny, int Nz, double dx, double dy, double dz, double[,,,] F, double EM_const, double AA, double kor)
    {
        double f_c, f_e, EL_en, f_f;
        f_c = Condensation_energy.Q2(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q2, i, j, k, Nx, Ny, Nz, dx, dy, dz);
        f_f = Field_energy.Q2(F[i, j, k, 0], F[i, j, k, 1], EM_const);
        EL_en = f_c * AA + f_e + f_f * AA;

        return Next_value.Q2(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], EL_en, t, dx, dy, dz, AA, kor);
    }
    public static double Q3(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int i, int j, int k, double t, 
                        int Nx, int Ny, int Nz, double dx, double dy, double dz, double[,,,] F, double EM_const, double AA, double kor)
    {
        double f_c, f_e, EL_en, f_f;
        f_c = Condensation_energy.Q3(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q3, i, j, k, Nx, Ny, Nz, dx, dy, dz);
        f_f = Field_energy.Q3(F[i, j, k, 0], F[i, j, k, 1], EM_const);
        EL_en = f_c * AA + f_e + f_f * AA;

        return Next_value.Q3(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], EL_en, t, dx, dy, dz, AA, kor);
    }
    public static double Q4(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int i, int j, int k, double t, 
                        int Nx, int Ny, int Nz, double dx, double dy, double dz, double[,,,] F, double EM_const, double AA, double kor)
    {
        double f_c, f_e, EL_en, f_f;
        f_c = Condensation_energy.Q4(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q4, i, j, k, Nx, Ny, Nz, dx, dy, dz);
        f_f = Field_energy.Q4(F[i, j, k, 0], F[i, j, k, 2], EM_const);
        EL_en =  f_c * AA + f_e + f_f * AA;

        return Next_value.Q4(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], EL_en, t, dx, dy, dz, AA, kor);
    }
    public static double Q5(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int i, int j, int k, double t, 
                        int Nx, int Ny, int Nz, double dx, double dy, double dz, double[,,,] F, double EM_const, double AA, double kor)
    {
        double f_c, f_e, EL_en, f_f;
        f_c = Condensation_energy.Q5(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q5, i, j, k, Nx, Ny, Nz, dx, dy, dz);
        f_f = Field_energy.Q5(F[i, j, k, 1], F[i, j, k, 2], EM_const);
        EL_en = f_c * AA + f_e + f_f * AA;

        return Next_value.Q5(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], EL_en, t, dx, dy, dz, AA, kor);
    }

    #endregion

    #region Time evolution

    public static double Q1(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int i, int j, int k, double t, 
                        int Nx, int Ny, int Nz, double dx, double dy, double dz, double[,,,] F, double EM_const, double AA, double dt, double gamma)
    {
        double f_c, f_e, EL_en, f_f;
        f_c = Condensation_energy.Q1(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q1, i, j, k, Nx, Ny, Nz, dx, dy, dz);
        f_f = Field_energy.Q1(F[i, j, k, 0], F[i, j, k, 1], F[i, j, k, 2], EM_const);
        EL_en =  f_c * AA + f_e + f_f * AA;

        return Next_value.Time_evolution(Q1[i, j, k], EL_en, dt, gamma);
    }
    public static double Q2(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int i, int j, int k, double t, 
                        int Nx, int Ny, int Nz, double dx, double dy, double dz, double[,,,] F, double EM_const, double AA, double dt, double gamma)
    {
        double f_c, f_e, EL_en, f_f;
        f_c = Condensation_energy.Q2(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q2, i, j, k, Nx, Ny, Nz, dx, dy, dz);
        f_f = Field_energy.Q2(F[i, j, k, 0], F[i, j, k, 1], EM_const);
        EL_en = f_c * AA + f_e + f_f * AA;

        return Next_value.Time_evolution(Q2[i, j, k], EL_en, dt, gamma);
    }
    public static double Q3(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int i, int j, int k, double t, 
                        int Nx, int Ny, int Nz, double dx, double dy, double dz, double[,,,] F, double EM_const, double AA, double dt, double gamma)
    {
        double f_c, f_e, EL_en, f_f;
        f_c = Condensation_energy.Q3(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q3, i, j, k, Nx, Ny, Nz, dx, dy, dz);
        f_f = Field_energy.Q3(F[i, j, k, 0], F[i, j, k, 1], EM_const);
        EL_en = f_c * AA + f_e + f_f * AA;

        return Next_value.Time_evolution(Q3[i, j, k], EL_en, dt, gamma);
    }
    public static double Q4(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int i, int j, int k, double t, 
                        int Nx, int Ny, int Nz, double dx, double dy, double dz, double[,,,] F, double EM_const, double AA, double dt, double gamma)
    {
        double f_c, f_e, EL_en, f_f;
        f_c = Condensation_energy.Q4(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q4, i, j, k, Nx, Ny, Nz, dx, dy, dz);
        f_f = Field_energy.Q4(F[i, j, k, 0], F[i, j, k, 2], EM_const);
        EL_en =  f_c * AA + f_e + f_f * AA;

        return Next_value.Time_evolution(Q4[i, j, k], EL_en, dt, gamma);
    }
    public static double Q5(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int i, int j, int k, double t, 
                        int Nx, int Ny, int Nz, double dx, double dy, double dz, double[,,,] F, double EM_const, double AA, double dt, double gamma)
    {
        double f_c, f_e, EL_en, f_f;
        f_c = Condensation_energy.Q5(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q5, i, j, k, Nx, Ny, Nz, dx, dy, dz);
        f_f = Field_energy.Q5(F[i, j, k, 1], F[i, j, k, 2], EM_const);
        EL_en = f_c * AA + f_e + f_f * AA;

        return Next_value.Time_evolution(Q5[i, j, k], EL_en, dt, gamma);
    }
    
    #endregion

    #region Liquid crystal

    public static double Q1(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int i, int j, int k, double t, 
                        int Nx, int Ny, int Nz, double dx, double dy, double dz, double[,,,] F, double EM_const, double AA)
    {
        double f_c, f_e, f_f;
        f_c = Condensation_energy.Q1(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q1, i, j, k, Nx, Ny, Nz, dx, dy, dz);
        f_f = Field_energy.Q1(F[i, j, k, 0], F[i, j, k, 1], F[i, j, k, 2], EM_const);
        return f_c * AA + f_e + f_f * AA;
    }
    public static double Q2(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int i, int j, int k, double t, 
                        int Nx, int Ny, int Nz, double dx, double dy, double dz, double[,,,] F, double EM_const, double AA)
    {
        double f_c, f_e, f_f;
        f_c = Condensation_energy.Q2(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q2, i, j, k, Nx, Ny, Nz, dx, dy, dz);
        f_f = Field_energy.Q2(F[i, j, k, 0], F[i, j, k, 1], EM_const);
        return f_c * AA + f_e + f_f * AA;
    }
    public static double Q3(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int i, int j, int k, double t, 
                        int Nx, int Ny, int Nz, double dx, double dy, double dz, double[,,,] F, double EM_const, double AA)
    {
        double f_c, f_e, f_f;
        f_c = Condensation_energy.Q3(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q3, i, j, k, Nx, Ny, Nz, dx, dy, dz);
        f_f = Field_energy.Q3(F[i, j, k, 0], F[i, j, k, 1], EM_const);
        return f_c * AA + f_e + f_f * AA;
    }
    public static double Q4(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int i, int j, int k, double t, 
                        int Nx, int Ny, int Nz, double dx, double dy, double dz, double[,,,] F, double EM_const, double AA)
    {
        double f_c, f_e, f_f;
        f_c = Condensation_energy.Q4(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q4, i, j, k, Nx, Ny, Nz, dx, dy, dz);
        f_f = Field_energy.Q4(F[i, j, k, 0], F[i, j, k, 2], EM_const);
        return f_c * AA + f_e + f_f * AA;
    }
    public static double Q5(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int i, int j, int k, double t, 
                        int Nx, int Ny, int Nz, double dx, double dy, double dz, double[,,,] F, double EM_const, double AA)
    {
        double f_c, f_e, f_f;
        f_c = Condensation_energy.Q5(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q5, i, j, k, Nx, Ny, Nz, dx, dy, dz);
        f_f = Field_energy.Q5(F[i, j, k, 1], F[i, j, k, 2], EM_const);
        return f_c * AA + f_e + f_f * AA;
    }

    #endregion

    #region Lipids

    public static double Q1(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5, 
                        int i, int j, int k, int Nx, int Ny, double dx, double dy, double AA, double C, double L_0, double k_c, double xi, double xi_0)
    {
        double f_c, f_e, f_ec, f_ed;
        f_c = Condensation_energy.Quadratic(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], Q1[i, j, k]);
        f_e = Elastic_energy.Equal_constants(Q1, i, j, k, Nx, Ny, dx, dy);
        f_ec = Elastic_energy.Q1_chiral(Q4, Q5, Nx, Ny, C, Math.Sqrt(AA), i, j, k, dx, dy);
        f_ed = Coupling.Q1(L1, L2, L3, L4, L5, i, j, k, L_0, k_c, xi, xi_0);
        return (f_c  + f_ed) + (f_e + f_ec) / AA;
    }
    public static double Q2(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5,
                        int i, int j, int k, int Nx, int Ny, double dx, double dy, double AA, double C, double L_0, double k_c, double xi, double xi_0)
    {
        double f_c, f_e, f_ec, f_ed;
        f_c = Condensation_energy.Quadratic(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], Q2[i, j, k]);
        f_e = Elastic_energy.Equal_constants(Q2, i, j, k, Nx, Ny, dx, dy);
        f_ec = Elastic_energy.Q2_chiral(Q4, Q5, Nx, Ny, C, Math.Sqrt(AA), i, j, k, dx, dy);
        f_ed = Coupling.Q2(L1, L2, L4, L5, i, j, k, L_0, k_c, xi, xi_0);
        return (f_c  + f_ed) + (f_e + f_ec) / AA;
    }
    public static double Q3(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5,
                        int i, int j, int k, int Nx, int Ny, double dx, double dy, double AA, double C, double L_0, double k_c, double xi, double xi_0)
    {
        double f_c, f_e, f_ec, f_ed;
        f_c = Condensation_energy.Quadratic(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], Q3[i, j, k]);
        f_e = Elastic_energy.Equal_constants(Q3, i, j, k, Nx, Ny, dx, dy);
        f_ec = Elastic_energy.Q3_chiral(Q4, Q5, Nx, Ny, C, Math.Sqrt(AA), i, j, k, dx, dy);
        f_ed = Coupling.Q3(L1, L3, L4, L5, i, j, k, L_0, k_c, xi, xi_0);
        return (f_c  + f_ed) + (f_e + f_ec) / AA;
    }
    public static double Q4(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5,
                        int i, int j, int k, int Nx, int Ny, double dx, double dy, double AA, double C, double L_0, double k_c, double xi, double xi_0)
    {
        double f_c, f_e, f_ec, f_ed;
        f_c = Condensation_energy.Quadratic(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], Q4[i, j, k]);
        f_e = Elastic_energy.Equal_constants(Q4, i, j, k, Nx, Ny, dx, dy);
        f_ec = Elastic_energy.Q4_chiral(Q1, Q2, Q3, Nx, Ny, C, Math.Sqrt(AA), i, j, k, dx, dy);
        f_ed = Coupling.Q4(L1, L2, L3, L4, L5, i, j, k, L_0, k_c, xi, xi_0);
        return (f_c  + f_ed) + (f_e + f_ec) / AA;
    }
    public static double Q5(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5,
                        int i, int j, int k, int Nx, int Ny, double dx, double dy, double AA, double C, double L_0, double k_c, double xi, double xi_0)
    {
        double f_c, f_e, f_ec, f_ed;
        f_c = Condensation_energy.Quadratic(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], Q5[i, j, k]);
        f_e = Elastic_energy.Equal_constants(Q5, i, j, k, Nx, Ny, dx, dy);
        f_ec = Elastic_energy.Q5_chiral(Q1, Q2, Q3, Nx, Ny, C, Math.Sqrt(AA), i, j, k, dx, dy);
        f_ed = Coupling.Q5(L1, L2, L3, L4, L5, i, j, k, L_0, k_c, xi, xi_0);
        return (f_c  + f_ed) + (f_e + f_ec) / AA;
    }

    public static double L1(double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5, double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5,
                        int i, int j, int k, int Nx, int Ny, int Nz, double dx, double dy, double dz, double L_over_Q, double L_0, double t, double AA, double k_c, double k_e, double xi, double xi_0)
    {
        double f_c, f_e, f_ed;
        f_c = Condensation_energy.Q1(L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(L1, i, j, k, Nx, Ny, Nz, dx, dy, dz);
        f_ed = Coupling.L1(Q1, Q2, Q3, Q4, Q5, L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], i, j, k, Nx, Ny, dx, dy, dz, k_c, k_e, xi, xi_0);
        return L_over_Q * (f_c * AA + f_e + f_ed);
    }
    public static double L2(double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5, double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5,
                        int i, int j, int k, int Nx, int Ny, int Nz, double dx, double dy, double dz, double L_over_Q, double L_0, double t, double AA, double k_c, double k_e, double xi, double xi_0)
    {
        double f_c, f_e, f_ed;
        f_c = Condensation_energy.Q2(L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(L2, i, j, k, Nx, Ny, Nz, dx, dy, dz);
        f_ed = Coupling.L2(Q1, Q2, Q3, Q4, Q5, L1[i, j, k], L2[i, j, k], L4[i, j, k], L5[i, j, k], i, j, k, Nx, Ny, dx, dy, k_c, k_e, xi, xi_0);
        return L_over_Q * (f_c * AA + f_e + f_ed);
    }
    public static double L3(double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5, double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5,
                        int i, int j, int k, int Nx, int Ny, int Nz, double dx, double dy, double dz, double L_over_Q, double L_0, double t, double AA, double k_c, double k_e, double xi, double xi_0)
    {
        double f_c, f_e, f_ed;
        f_c = Condensation_energy.Q3(L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(L3, i, j, k, Nx, Ny, Nz, dx, dy, dz);
        f_ed = Coupling.L3(Q1, Q2, Q3, Q4, Q5, L1[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], i, j, k, Nx, Ny, dx, dy, k_c, k_e, xi, xi_0);
        return L_over_Q * (f_c * AA + f_e + f_ed);
    }
    public static double L4(double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5, double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5,
                        int i, int j, int k, int Nx, int Ny, int Nz, double dx, double dy, double dz, double L_over_Q, double L_0, double t, double AA, double k_c, double k_e, double xi, double xi_0)
    {
        double f_c, f_e, f_ed;
        f_c = Condensation_energy.Q4(L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(L4, i, j, k, Nx, Ny, Nz, dx, dy, dz);
        f_ed = Coupling.L4(Q1, Q2, Q3, Q4, Q5, L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], i, j, k, Nx, dx, dz, k_c, k_e, xi, xi_0);
        return L_over_Q * (f_c * AA + f_e + f_ed);
    }
    public static double L5(double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5, double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5,
                        int i, int j, int k, int Nx, int Ny, int Nz, double dx, double dy, double dz, double L_over_Q, double L_0, double t, double AA, double k_c, double k_e, double xi, double xi_0)
    {
        double f_c, f_e, f_ed;
        f_c = Condensation_energy.Q5(L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(L5, i, j, k, Nx, Ny, Nz, dx, dy, dz);
        f_ed = Coupling.L5(Q1, Q2, Q3, Q4, Q5, L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], i, j, k, Nx, dy, dz, k_c, k_e, xi, xi_0);
        return L_over_Q * (f_c * AA + f_e + f_ed);
    }

    #endregion
}

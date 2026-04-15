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
                            /*{
                                Q1_n[i, j, k] = Q1[i, j, k];
                                Q2_n[i, j, k] = Q2[i, j, k];
                                Q3_n[i, j, k] = Q3[i, j, k];
                                Q4_n[i, j, k] = Q4[i, j, k];
                                Q5_n[i, j, k] = Q5[i, j, k];
                            }
                            else*/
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

    public static void Minimization(Q_tensor Q)
    {
        Parallel.For(0, Q.Nx, i => 
        {
            for (int j = 0; j < Q.Ny; j++)
            {
                for (int k = 0; k < Q.Nz; k++)
                {
                    if ((Q.Q_type[i, j, k] & (Q_tensor.LC | Q_tensor.B_PERIODIC)) != 0)
                    {
                        Q.Q1_n[i, j, k] = Free_energy.Q1(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.kor);
                        Q.Q2_n[i, j, k] = Free_energy.Q2(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.kor);
                        Q.Q3_n[i, j, k] = Free_energy.Q3(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.kor);
                        Q.Q4_n[i, j, k] = Free_energy.Q4(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.kor);
                        Q.Q5_n[i, j, k] = Free_energy.Q5(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.kor);

                        continue;
                    }
                    switch (Q.Q_type[i, j, k])
                    {
                        case Q_tensor.B_FREE:
                            Interface_interactions.Boundary_term_free(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, Q.Q1_n, Q.Q2_n, Q.Q3_n, Q.Q4_n, Q.Q5_n, i, j, k, Q.Nx, Q.Ny, Q.Nz);
                            break;
                        case Q_tensor.I_DEGENERATE:
                            Q.Q1_n[i, j, k] = Free_energy.Q1(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.kor);
                            Q.Q2_n[i, j, k] = Free_energy.Q2(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.kor);
                            Q.Q3_n[i, j, k] = Free_energy.Q3(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.kor);
                            Q.Q4_n[i, j, k] = Free_energy.Q4(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.kor);
                            Q.Q5_n[i, j, k] = Free_energy.Q5(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.kor);

                            Interface_interactions.Surface_term_planar_degenerate_old(Q.Q2, Q.Q3, Q.Q2_n, Q.Q3_n, Q.Q2_i, Q.Q3_i, i, j, k, Q.P.t);
                            break;
                        case Q_tensor.I_PLANAR:
                        case Q_tensor.I_HOMEOTROPIC:
                            if (Q.P.w < Parameters.w_c) 
                            /*{
                                Q1_n[i, j, k] = Q1[i, j, k];
                                Q2_n[i, j, k] = Q2[i, j, k];
                                Q3_n[i, j, k] = Q3[i, j, k];
                                Q4_n[i, j, k] = Q4[i, j, k];
                                Q5_n[i, j, k] = Q5[i, j, k];
                            }
                            else*/
                            {
                                Q.Q1_n[i, j, k] = Free_energy.Q1(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.kor);
                                Q.Q2_n[i, j, k] = Free_energy.Q2(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.kor);
                                Q.Q3_n[i, j, k] = Free_energy.Q3(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.kor);
                                Q.Q4_n[i, j, k] = Free_energy.Q4(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.kor);
                                Q.Q5_n[i, j, k] = Free_energy.Q5(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.kor);

                                Q.Q1_n[i, j, k] = (Q.Q1[i, j, k] + Q.P.w * Q.P.dz * Q.Q1_i[i, j, k]) / (1 + Q.P.w * Q.P.dz);
                                Q.Q2_n[i, j, k] = (Q.Q2[i, j, k] + Q.P.w * Q.P.dz * Q.Q2_i[i, j, k]) / (1 + Q.P.w * Q.P.dz);
                                Q.Q3_n[i, j, k] = (Q.Q3[i, j, k] + Q.P.w * Q.P.dz * Q.Q3_i[i, j, k]) / (1 + Q.P.w * Q.P.dz);
                                Q.Q4_n[i, j, k] = (Q.Q4[i, j, k] + Q.P.w * Q.P.dz * Q.Q4_i[i, j, k]) / (1 + Q.P.w * Q.P.dz);
                                Q.Q5_n[i, j, k] = (Q.Q5[i, j, k] + Q.P.w * Q.P.dz * Q.Q5_i[i, j, k]) / (1 + Q.P.w * Q.P.dz);
                            }
                            break;
                    }
                }
            }
        });
    }

    public static void Minimization(Lipid_bilayer L)
    {
        Parallel.For(0, L.Nx, i => 
        {
            for (int j = 0; j < L.Ny; j++)
            {
                for (int k = 0; k < L.Nz; k++)
                {
                    if ((L.Q_type[i, j, k] & (Q_tensor.LC | Q_tensor.B_PERIODIC)) != 0)
                    {
                        L.L1_n[i, j, k] = Free_energy.L1(L.L1, L.L2, L.L3, L.L4, L.L5, L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, i, j, k, L.Nx, L.Ny, L.P.dx, L.P.dy, L.P.t, L.P.AA, L.P.kor);
                        L.L2_n[i, j, k] = Free_energy.L2(L.L1, L.L2, L.L3, L.L4, L.L5, L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, i, j, k, L.Nx, L.Ny, L.P.dx, L.P.dy, L.P.t, L.P.AA, L.P.kor);
                        L.L3_n[i, j, k] = Free_energy.L3(L.L1, L.L2, L.L3, L.L4, L.L5, L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, i, j, k, L.Nx, L.Ny, L.P.dx, L.P.dy, L.P.t, L.P.AA, L.P.kor);
                        L.L4_n[i, j, k] = Free_energy.L4(L.L1, L.L2, L.L3, L.L4, L.L5, L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, i, j, k, L.Nx, L.Ny, L.P.dx, L.P.dy, L.P.t, L.P.AA, L.P.kor);
                        L.L5_n[i, j, k] = Free_energy.L5(L.L1, L.L2, L.L3, L.L4, L.L5, L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, i, j, k, L.Nx, L.Ny, L.P.dx, L.P.dy, L.P.t, L.P.AA, L.P.kor);

                        L.Q1_n[i, j, k] = Free_energy.Q1(L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, L.L1, L.L2, L.L3, L.L4, L.L5, i, j, k, L.Nx, L.Ny, L.P.dx, L.P.dy, L.P.t, L.P.AA, L.P.kor, L.P.L_chiral, L.k_c, L.xi, L.xi_0);
                        L.Q2_n[i, j, k] = Free_energy.Q2(L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, L.L1, L.L2, L.L3, L.L4, L.L5, i, j, k, L.Nx, L.Ny, L.P.dx, L.P.dy, L.P.t, L.P.AA, L.P.kor, L.P.L_chiral, L.k_c, L.xi, L.xi_0);
                        L.Q3_n[i, j, k] = Free_energy.Q3(L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, L.L1, L.L2, L.L3, L.L4, L.L5, i, j, k, L.Nx, L.Ny, L.P.dx, L.P.dy, L.P.t, L.P.AA, L.P.kor, L.P.L_chiral, L.k_c, L.xi, L.xi_0);
                        L.Q4_n[i, j, k] = Free_energy.Q4(L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, L.L1, L.L2, L.L3, L.L4, L.L5, i, j, k, L.Nx, L.Ny, L.P.dx, L.P.dy, L.P.t, L.P.AA, L.P.kor, L.P.L_chiral, L.k_c, L.xi, L.xi_0);
                        L.Q5_n[i, j, k] = Free_energy.Q5(L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, L.L1, L.L2, L.L3, L.L4, L.L5, i, j, k, L.Nx, L.Ny, L.P.dx, L.P.dy, L.P.t, L.P.AA, L.P.kor, L.P.L_chiral, L.k_c, L.xi, L.xi_0);

                        continue;
                    }
                    if ((L.Q_type[i, j, k] & (Q_tensor.B_FREE)) != 0)
                    {
                        Interface_interactions.Boundary_term_free(L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, L.Q1_n, L.Q2_n, L.Q3_n, L.Q4_n, L.Q5_n, i, j, k, L.Nx, L.Ny, L.Nz);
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

    public static void Time_evolution(Q_tensor Q)
    {
        Parallel.For(0, Q.Nx, i => 
        {
            for (int j = 0; j < Q.Ny; j++)
            {
                for (int k = 0; k < Q.Nz; k++)
                {
                    if ((Q.Q_type[i, j, k] & (Q_tensor.LC | Q_tensor.B_PERIODIC)) != 0)
                    {
                        Q.Q1_n[i, j, k] = Free_energy.Q1(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.dt, Q.P.gamma);
                        Q.Q2_n[i, j, k] = Free_energy.Q2(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.dt, Q.P.gamma);
                        Q.Q3_n[i, j, k] = Free_energy.Q3(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.dt, Q.P.gamma);
                        Q.Q4_n[i, j, k] = Free_energy.Q4(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.dt, Q.P.gamma);
                        Q.Q5_n[i, j, k] = Free_energy.Q5(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.dt, Q.P.gamma);

                        continue;
                    }
                    switch (Q.Q_type[i, j, k])
                    {
                        case Q_tensor.B_FREE:
                            Interface_interactions.Boundary_term_free(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, Q.Q1_n, Q.Q2_n, Q.Q3_n, Q.Q4_n, Q.Q5_n, i, j, k, Q.Nx, Q.Ny, Q.Nz);
                            break;
                        case Q_tensor.I_DEGENERATE:
                            Q.Q1_n[i, j, k] = Free_energy.Q1(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.dt, Q.P.gamma);
                            Q.Q2_n[i, j, k] = Free_energy.Q2(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.dt, Q.P.gamma);
                            Q.Q3_n[i, j, k] = Free_energy.Q3(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.dt, Q.P.gamma);
                            Q.Q4_n[i, j, k] = Free_energy.Q4(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.dt, Q.P.gamma);
                            Q.Q5_n[i, j, k] = Free_energy.Q5(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.dt, Q.P.gamma);

                            Interface_interactions.Surface_term_planar_degenerate_old(Q.Q2, Q.Q3, Q.Q2_n, Q.Q3_n, Q.Q2_i, Q.Q3_i, i, j, k, Q.P.t);
                            break;
                        case Q_tensor.I_PLANAR:
                        case Q_tensor.I_HOMEOTROPIC:
                            if (Q.P.w > Parameters.w_c) { Interface_interactions.Surface_term_strong(Q.Q1_i, Q.Q2_i, Q.Q3_i, Q.Q4_i, Q.Q5_i, Q.Q1_n, Q.Q2_n, Q.Q3_n, Q.Q4_n, Q.Q5_n, i, j, k); }
                            else
                            {
                                Q.Q1_n[i, j, k] = Free_energy.Q1(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.dt, Q.P.gamma);
                                Q.Q2_n[i, j, k] = Free_energy.Q2(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.dt, Q.P.gamma);
                                Q.Q3_n[i, j, k] = Free_energy.Q3(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.dt, Q.P.gamma);
                                Q.Q4_n[i, j, k] = Free_energy.Q4(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.dt, Q.P.gamma);
                                Q.Q5_n[i, j, k] = Free_energy.Q5(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.P.t, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz, Q.E, Q.P.delta_eps, Q.P.AA, Q.P.dt, Q.P.gamma);

                                Interface_interactions.Surface_term_weak(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, Q.Q1_n, Q.Q2_n, Q.Q3_n, Q.Q4_n, Q.Q5_n, Q.Q1_i, Q.Q2_i, Q.Q3_i, Q.Q4_i, Q.Q5_i, i, j, k, Q.P.w, Q.P.dz);
                            }
                            break;
                    }
                }
            }
        });
    }

    public static void Time_evolution(Lipid_bilayer L)
    {
        Parallel.For(0, L.Nx, i => 
        {
            for (int j = 0; j < L.Ny; j++)
            {
                for (int k = 0; k < L.Nz; k++)
                {
                    if ((L.Q_type[i, j, k] & (Q_tensor.LC | Q_tensor.B_PERIODIC)) != 0)
                    {
                        L.L1_n[i, j, k] = Free_energy.L1(L.L1, L.L2, L.L3, L.L4, L.L5, i, j, k, L.P.t, L.P.AA, L.P.dt, L.P.gamma);
                        L.L2_n[i, j, k] = Free_energy.L2(L.L1, L.L2, L.L3, L.L4, L.L5, i, j, k, L.P.t, L.P.AA, L.P.dt, L.P.gamma);
                        L.L3_n[i, j, k] = Free_energy.L3(L.L1, L.L2, L.L3, L.L4, L.L5, i, j, k, L.P.t, L.P.AA, L.P.dt, L.P.gamma);
                        L.L4_n[i, j, k] = Free_energy.L4(L.L1, L.L2, L.L3, L.L4, L.L5, i, j, k, L.P.t, L.P.AA, L.P.dt, L.P.gamma);
                        L.L5_n[i, j, k] = Free_energy.L5(L.L1, L.L2, L.L3, L.L4, L.L5, i, j, k, L.P.t, L.P.AA, L.P.dt, L.P.gamma);

                        L.Q1_n[i, j, k] = Free_energy.Q1(L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, i, j, k, L.P.t, L.Nx, L.Ny, L.P.dx, L.P.dy, L.P.AA, L.P.dt, L.P.gamma, L.P.L_chiral);
                        L.Q2_n[i, j, k] = Free_energy.Q2(L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, i, j, k, L.P.t, L.Nx, L.Ny, L.P.dx, L.P.dy, L.P.AA, L.P.dt, L.P.gamma, L.P.L_chiral);
                        L.Q3_n[i, j, k] = Free_energy.Q3(L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, i, j, k, L.P.t, L.Nx, L.Ny, L.P.dx, L.P.dy, L.P.AA, L.P.dt, L.P.gamma, L.P.L_chiral);
                        L.Q4_n[i, j, k] = Free_energy.Q4(L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, i, j, k, L.P.t, L.Nx, L.Ny, L.P.dx, L.P.dy, L.P.AA, L.P.dt, L.P.gamma, L.P.L_chiral);
                        L.Q5_n[i, j, k] = Free_energy.Q5(L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, i, j, k, L.P.t, L.Nx, L.Ny, L.P.dx, L.P.dy, L.P.AA, L.P.dt, L.P.gamma, L.P.L_chiral);

                        continue;
                    }
                    if ((L.Q_type[i, j, k] & (Q_tensor.B_FREE)) != 0)
                    {
                        Interface_interactions.Boundary_term_free(L.Q1, L.Q2, L.Q3, L.Q4, L.Q5, L.Q1_n, L.Q2_n, L.Q3_n, L.Q4_n, L.Q5_n, i, j, k, L.Nx, L.Ny, L.Nz);
                    }
                }
            }
        });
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

    #region Minimization lipids

    public static double Q1(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5, 
                        int i, int j, int k, int Nx, int Ny, double dx, double dy, double t, double AA, double kor, double C, double k_c, double xi, double xi_0)
    {
        double f_c, f_e, f_ec, f_ed, EL_en;
        f_c = Condensation_energy.Q1(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q1, i, j, k, Nx, Ny, dx, dy);
        f_ec = Elastic_energy.Q1_chiral(Q3, Q4, Q5, Nx, Ny, C, i, j, k, dx, dy);
        f_ed = Elastic_energy.Compression(L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], L1[i, j, k], k_c, xi, xi_0);
        EL_en =  f_c * AA + (f_e + f_ec + f_ed);

        return Next_value.Q1(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], EL_en, t, dx, dy, AA, kor);
    }
    public static double Q2(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5,
                        int i, int j, int k, int Nx, int Ny, double dx, double dy, double t, double AA, double kor, double C, double k_c, double xi, double xi_0)
    {
        double f_c, f_e, f_ec, f_ed, EL_en;
        f_c = Condensation_energy.Q2(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q2, i, j, k, Nx, Ny, dx, dy);
        f_ec = Elastic_energy.Q2_chiral(Q4, Q5, Nx, Ny, C, i, j, k, dx, dy);
        f_ed = Elastic_energy.Compression(L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], L2[i, j, k], k_c, xi, xi_0);
        EL_en = f_c * AA + (f_e + f_ec + f_ed);

        return Next_value.Q2(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], EL_en, t, dx, dy, AA, kor);
    }
    public static double Q3(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5,
                        int i, int j, int k, int Nx, int Ny, double dx, double dy, double t, double AA, double kor, double C, double k_c, double xi, double xi_0)
    {
        double f_c, f_e, f_ec, f_ed, EL_en;
        f_c = Condensation_energy.Q3(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q3, i, j, k, Nx, Ny, dx, dy);
        f_ec = Elastic_energy.Q3_chiral(Q1, Q4, Q5, Nx, Ny, C, i, j, k, dx, dy);
        f_ed = Elastic_energy.Compression(L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], L3[i, j, k], k_c, xi, xi_0);
        EL_en = f_c * AA + (f_e + f_ec + f_ed);

        return Next_value.Q3(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], EL_en, t, dx, dy, AA, kor);
    }
    public static double Q4(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5,
                        int i, int j, int k, int Nx, int Ny, double dx, double dy, double t, double AA, double kor, double C, double k_c, double xi, double xi_0)
    {
        double f_c, f_e, f_ec, f_ed, EL_en;
        f_c = Condensation_energy.Q4(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q4, i, j, k, Nx, Ny, dx, dy);
        f_ec = Elastic_energy.Q4_chiral(Q1, Q2, Q3, Q5, Nx, Ny, C, i, j, k, dx, dy);
        f_ed = Elastic_energy.Compression(L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], L4[i, j, k], k_c, xi, xi_0);
        EL_en =  f_c * AA + (f_e + f_ec + f_ed);

        return Next_value.Q4(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], EL_en, t, dx, dy, AA, kor);
    }
    public static double Q5(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5,
                        int i, int j, int k, int Nx, int Ny, double dx, double dy, double t, double AA, double kor, double C, double k_c, double xi, double xi_0)
    {
        double f_c, f_e, f_ec, f_ed, EL_en;
        f_c = Condensation_energy.Q5(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q5, i, j, k, Nx, Ny, dx, dy);
        f_ec = Elastic_energy.Q5_chiral(Q1, Q2, Q3, Q4, Nx, Ny, C, i, j, k, dx, dy);
        f_ed = Elastic_energy.Compression(L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], L5[i, j, k], k_c, xi, xi_0);
        EL_en = f_c * AA + (f_e + f_ec + f_ed);

        return Next_value.Q5(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], EL_en, t, dx, dy, AA, kor);
    }

    public static double L1(double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5, double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5,
                        int i, int j, int k, int Nx, int Ny, double dx, double dy, double t, double AA, double kor)
    {
        double f_c, f_e, f_ed, EL_en;
        f_c = Condensation_energy.Q1_quadratic(L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(L1, i, j, k, Nx, Ny, dx, dy);
        f_ed = Elastic_energy.Equal_constants(Q1, i, j, k, Nx, Ny, dx, dy);
        EL_en =  f_c * AA + f_e + f_ed;

        return Next_value.Q1(L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], EL_en, t, dx, dy, AA, kor);
    }
    public static double L2(double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5, double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5,
                        int i, int j, int k, int Nx, int Ny, double dx, double dy, double t, double AA, double kor)
    {
        double f_c, f_e, f_ed, EL_en;
        f_c = Condensation_energy.Q2_quadratic(L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(L2, i, j, k, Nx, Ny, dx, dy);
        f_ed = Elastic_energy.Equal_constants(Q2, i, j, k, Nx, Ny, dx, dy);
        EL_en = f_c * AA + f_e + f_ed;

        return Next_value.Q2(L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], EL_en, t, dx, dy, AA, kor);
    }
    public static double L3(double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5, double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5,
                        int i, int j, int k, int Nx, int Ny, double dx, double dy, double t, double AA, double kor)
    {
        double f_c, f_e, f_ed, EL_en;
        f_c = Condensation_energy.Q3_quadratic(L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(L3, i, j, k, Nx, Ny, dx, dy);
        f_ed = Elastic_energy.Equal_constants(Q3, i, j, k, Nx, Ny, dx, dy);
        EL_en = f_c * AA + f_e + f_ed;

        return Next_value.Q3(L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], EL_en, t, dx, dy, AA, kor);
    }
    public static double L4(double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5, double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5,
                        int i, int j, int k, int Nx, int Ny, double dx, double dy, double t, double AA, double kor)
    {
        double f_c, f_e, f_ed, EL_en;
        f_c = Condensation_energy.Q4_quadratic(L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(L4, i, j, k, Nx, Ny, dx, dy);
        f_ed = Elastic_energy.Equal_constants(Q4, i, j, k, Nx, Ny, dx, dy);
        EL_en =  f_c * AA + f_e + f_ed;

        return Next_value.Q4(L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], EL_en, t, dx, dy, AA, kor);
    }
    public static double L5(double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5, double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5,
                        int i, int j, int k, int Nx, int Ny, double dx, double dy, double t, double AA, double kor)
    {
        double f_c, f_e, f_ed, EL_en;
        f_c = Condensation_energy.Q5_quadratic(L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(L5, i, j, k, Nx, Ny, dx, dy);
        f_ed = Elastic_energy.Equal_constants(Q5, i, j, k, Nx, Ny, dx, dy);
        EL_en = f_c * AA + f_e + f_ed;

        return Next_value.Q5(L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], EL_en, t, dx, dy, AA, kor);
    }

    #endregion

    #region Time evolution lipids

    public static double Q1(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, 
                        int i, int j, int k, double t, int Nx, int Ny, double dx, double dy, double AA, double dt, double gamma, double C)
    {
        double f_c, f_e, f_ec, EL_en;
        f_c = Condensation_energy.Q1(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q1, i, j, k, Nx, Ny, dx, dy);
        f_ec = Elastic_energy.Q1_chiral(Q3, Q4, Q5, Nx, Ny, C, i, j, k, dx, dy);
        EL_en =  f_c * AA + (f_e + f_ec);

        return Next_value.Time_evolution(Q1[i, j, k], EL_en, dt, gamma);
    }
    public static double Q2(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, 
                        int i, int j, int k, double t, int Nx, int Ny, double dx, double dy, double AA, double dt, double gamma, double C)
    {
        double f_c, f_e, f_ec, EL_en;
        f_c = Condensation_energy.Q2(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q2, i, j, k, Nx, Ny, dx, dy);
        f_ec = Elastic_energy.Q2_chiral(Q4, Q5, Nx, Ny, C, i, j, k, dx, dy);
        EL_en = f_c * AA + (f_e + f_ec);

        return Next_value.Time_evolution(Q2[i, j, k], EL_en, dt, gamma);
    }
    public static double Q3(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, 
                        int i, int j, int k, double t, int Nx, int Ny, double dx, double dy, double AA, double dt, double gamma, double C)
    {
        double f_c, f_e, f_ec, EL_en;
        f_c = Condensation_energy.Q3(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q3, i, j, k, Nx, Ny, dx, dy);
        f_ec = Elastic_energy.Q3_chiral(Q1, Q4, Q5, Nx, Ny, C, i, j, k, dx, dy);
        EL_en = f_c * AA + (f_e + f_ec);

        return Next_value.Time_evolution(Q3[i, j, k], EL_en, dt, gamma);
    }
    public static double Q4(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, 
                        int i, int j, int k, double t, int Nx, int Ny, double dx, double dy, double AA, double dt, double gamma, double C)
    {
        double f_c, f_e, f_ec, EL_en;
        f_c = Condensation_energy.Q4(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q4, i, j, k, Nx, Ny, dx, dy);
        f_ec = Elastic_energy.Q4_chiral(Q1, Q2, Q3, Q5, Nx, Ny, C, i, j, k, dx, dy);
        EL_en =  f_c * AA + (f_e + f_ec);

        return Next_value.Time_evolution(Q4[i, j, k], EL_en, dt, gamma);
    }
    public static double Q5(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, 
                        int i, int j, int k, double t, int Nx, int Ny, double dx, double dy, double AA, double dt, double gamma, double C)
    {
        double f_c, f_e, f_ec, EL_en;
        f_c = Condensation_energy.Q5(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q5, i, j, k, Nx, Ny, dx, dy);
        f_ec = Elastic_energy.Q5_chiral(Q1, Q2, Q3, Q4, Nx, Ny, C, i, j, k, dx, dy);
        EL_en = f_c * AA + (f_e + f_ec);

        return Next_value.Time_evolution(Q5[i, j, k], EL_en, dt, gamma);
    }

    public static double L1(double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5, 
                        int i, int j, int k, double t, double AA, double dt, double gamma)
    {
        double f_c = Condensation_energy.Q1_quadratic(L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], t);
        return Next_value.Time_evolution(L1[i, j, k], f_c * AA, dt, gamma);
    }
    public static double L2(double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5, 
                        int i, int j, int k, double t, double AA, double dt, double gamma)
    {
        double f_c = Condensation_energy.Q2_quadratic(L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], t);
        return Next_value.Time_evolution(L2[i, j, k], f_c * AA, dt, gamma);
    }
    public static double L3(double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5, 
                        int i, int j, int k, double t, double AA, double dt, double gamma)
    {
        double f_c = Condensation_energy.Q3_quadratic(L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], t);
        return Next_value.Time_evolution(L3[i, j, k], f_c * AA, dt, gamma);
    }
    public static double L4(double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5, 
                        int i, int j, int k, double t, double AA, double dt, double gamma)
    {
        double f_c = Condensation_energy.Q4_quadratic(L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], t);
        return Next_value.Time_evolution(L4[i, j, k], f_c * AA, dt, gamma);
    }
    public static double L5(double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5, 
                        int i, int j, int k, double t, double AA, double dt, double gamma)
    {
        double f_c = Condensation_energy.Q5_quadratic(L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k], t);
        return Next_value.Time_evolution(L5[i, j, k], f_c * AA, dt, gamma);
    }
    
    #endregion
}

public static class Condensation_energy
{
    public static double Q1(double q1, double q2, double q3, double q4, double q5, double t)
    {
        double tr_Q2 = Analysis.Half_trQ_square(q1, q2, q3, q4, q5);
        return -  t * q1 / 6.0 - (6.0 * q1 * q1 - 2.0 * q2 * q2 - 2.0 * q3 * q3 + q4 * q4 + q5 * q5) / 6.0 - (q1 * tr_Q2) / 2.0;
    }
    public static double Q2(double q1, double q2, double q3, double q4, double q5, double t)
    {
        double tr_Q2 = Analysis.Half_trQ_square(q1, q2, q3, q4, q5);

        return - t * q2 / 6.0 + (4.0 * q1 * q2 + q4 * q4 - q5 * q5) / 2.0 - (q2 * tr_Q2) / 2.0;
    }
    public static double Q3(double q1, double q2, double q3, double q4, double q5, double t)
    {
        double tr_Q2 = Analysis.Half_trQ_square(q1, q2, q3, q4, q5);

        return - t * q3 / 6.0 + 2.0 * q1 * q3 + q4 * q5 - (q3 * tr_Q2) / 2.0;
    }
    public static double Q4(double q1, double q2, double q3, double q4, double q5, double t)
    {
        double tr_Q2 = Analysis.Half_trQ_square(q1, q2, q3, q4, q5);

        return - t * q4 / 6.0 - q1 * q4 + q2 * q4 + q3 * q5 - (q4 * tr_Q2) / 2.0;
    }
    public static double Q5(double q1, double q2, double q3, double q4, double q5, double t)
    {
        double tr_Q2 = Analysis.Half_trQ_square(q1, q2, q3, q4, q5);

        return - t * q5 / 6.0 - q1 * q5 - q2 * q5 + q3 * q4 - q5 * tr_Q2 / 2.0;
    }

    public static double Q1_quadratic(double q1, double q2, double q3, double q4, double q5, double t)
    {
        double tr_Q2 = Analysis.Half_trQ_square(q1, q2, q3, q4, q5);
        return -  t * q1 / 6.0 - (q1 * tr_Q2) / 2.0;
    }
    public static double Q2_quadratic(double q1, double q2, double q3, double q4, double q5, double t)
    {
        double tr_Q2 = Analysis.Half_trQ_square(q1, q2, q3, q4, q5);

        return - t * q2 / 6.0 - (q2 * tr_Q2) / 2.0;
    }
    public static double Q3_quadratic(double q1, double q2, double q3, double q4, double q5, double t)
    {
        double tr_Q2 = Analysis.Half_trQ_square(q1, q2, q3, q4, q5);

        return - t * q3 / 6.0 - (q3 * tr_Q2) / 2.0;
    }
    public static double Q4_quadratic(double q1, double q2, double q3, double q4, double q5, double t)
    {
        double tr_Q2 = Analysis.Half_trQ_square(q1, q2, q3, q4, q5);

        return - t * q4 / 6.0 - (q4 * tr_Q2) / 2.0;
    }
    public static double Q5_quadratic(double q1, double q2, double q3, double q4, double q5, double t)
    {
        double tr_Q2 = Analysis.Half_trQ_square(q1, q2, q3, q4, q5);

        return - t * q5 / 6.0 - q5 * tr_Q2 / 2.0;
    }

}

public static class Elastic_energy
{
    public static double Equal_constants(double[,,] Q, int i, int j, int k, int Nx, int Ny, int Nz, double dx, double dy, double dz)
    {
        double d_x, d_y, d_z;

        Analysis.Periodic_conditions(Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(Ny, j, out int jm, out int jp);
        Analysis.Periodic_conditions(Nz, k, out int km, out int kp);

        d_x = Calculus.D2(Q[im, j, k], Q[i, j, k], Q[ip, j, k], dx);
        d_y = Calculus.D2(Q[i, jm, k], Q[i, j, k], Q[i, jp, k], dy);
        d_z = Calculus.D2(Q[i, j, km], Q[i, j, k], Q[i, j, kp], dz);

        return d_x + d_y + d_z;
    }

    public static double Equal_constants(double[,,] Q, int i, int j, int k, int Nx, int Ny, double dx, double dy)
    {
        double d_x, d_y;

        Analysis.Periodic_conditions(Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(Ny, j, out int jm, out int jp);

        d_x = Calculus.D2(Q[im, j, k], Q[i, j, k], Q[ip, j, k], dx);
        d_y = Calculus.D2(Q[i, jm, k], Q[i, j, k], Q[i, jp, k], dy);

        return d_x + d_y;
    }

    public static double Q1_not_setup_yet(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int i, int j, int k,
                                        double dx, double dy, double dz, double L1, double L2, double L3)
    {
        double l1, l2, l3_1, l3_2;
        double q1dx, q1dy, q1dz, q2dx, q2dy, q3dx, q3dy, q4dx, q4dz, q5dy, q5dz;
        double q1d2x, q1d2y, q1d2z, q2d2x, q2d2y, qd1, qd2, q1dxy, q1dxz, q1dyz, q3dxy, q4dxz, q5dyz;

        Analysis.Periodic_conditions(Q1.GetLength(0), i, out int im, out int ip);
        Analysis.Periodic_conditions(Q1.GetLength(1), j, out int jm, out int jp);
        Analysis.Periodic_conditions(Q1.GetLength(2), k, out int km, out int kp);

        #region First order derivatives

        q1dx = Calculus.D(Q1[im, j, k], Q1[ip, j, k], dx);
        q1dy = Calculus.D(Q1[i, jm, k], Q1[i, jp, k], dy);
        q1dz = Calculus.D(Q1[i, j, km], Q1[i, j, kp], dz);

        q2dx = Calculus.D(Q2[im, j, k], Q2[ip, j, k], dx);
        q2dy = Calculus.D(Q2[i, jm, k], Q2[i, jp, k], dy);

        q3dx = Calculus.D(Q3[im, j, k], Q3[ip, j, k], dx);
        q3dy = Calculus.D(Q3[i, jm, k], Q3[i, jp, k], dy);

        q4dx = Calculus.D(Q4[im, j, k], Q4[ip, j, k], dx);
        q4dz = Calculus.D(Q4[i, jm, k], Q4[i, jp, k], dz);

        q5dy = Calculus.D(Q5[im, j, k], Q5[ip, j, k], dy);
        q5dz = Calculus.D(Q5[i, jm, k], Q5[i, jp, k], dz);

        #endregion

        #region Second order derivatives

        q1d2x = Calculus.D2(Q1[im, j, k], Q1[i, j, k], Q1[ip, j, k], dx);
        q1d2y = Calculus.D2(Q1[i, jm, k], Q1[i, j, k], Q1[i, jp, k], dy);
        q1d2z = Calculus.D2(Q1[i, j, km], Q1[i, j, k], Q1[i, j, kp], dz);

        q2d2x = Calculus.D2(Q2[im, j, k], Q2[i, j, k], Q2[ip, j, k], dx);
        q2d2y = Calculus.D2(Q2[i, jm, k], Q2[i, j, k], Q2[i, jp, k], dy);

        #endregion

        #region Mixed second order derivatives

        qd1 = Calculus.D(Q1[im, jm, k], Q1[ip, jm, k], dx);
        qd2 = Calculus.D(Q1[im, jp, k], Q1[ip, jp, k], dx);
        q1dxy = Calculus.D(qd1, qd2, dy);

        qd1 = Calculus.D(Q1[im, j, km], Q1[ip, j, km], dx);
        qd2 = Calculus.D(Q1[im, j, kp], Q1[ip, j, kp], dx);
        q1dxz = Calculus.D(qd1, qd2, dz);

        qd1 = Calculus.D(Q1[i, jm, km], Q1[i, jp, km], dy);
        qd2 = Calculus.D(Q1[i, jm, kp], Q1[i, jp, kp], dy);
        q1dyz = Calculus.D(qd1, qd2, dz);

        qd1 = Calculus.D(Q3[im, jm, k], Q3[ip, jm, k], dx);
        qd2 = Calculus.D(Q3[im, jp, k], Q3[ip, jp, k], dx);
        q3dxy = Calculus.D(qd1, qd2, dy);

        qd1 = Calculus.D(Q4[im, j, km], Q4[ip, j, km], dx);
        qd2 = Calculus.D(Q4[im, j, kp], Q4[ip, j, kp], dx);
        q4dxz = Calculus.D(qd1, qd2, dz);

        qd1 = Calculus.D(Q5[i, jm, km], Q5[i, jp, km], dy);
        qd2 = Calculus.D(Q5[i, jm, kp], Q5[i, jp, kp], dy);
        q5dyz = Calculus.D(qd1, qd2, dz);

        #endregion

        l1 = q1d2x + q1d2y + q1d2z;
        l2 = q1d2x + q1d2y + 4.0 * q1d2z + q2d2x - q2d2y + 2.0 * q3dxy - q4dxz - q5dyz;
        l3_1 = 2.0 * q1dz * q1dz - q5dz * q1dy - q1dy * q1dy + q1dy * q2dy - 2.0 * Q5[i, j, k] * q1dz + Q2[i, j, k] * q1d2y - q4dz * q1dx - q3dy * q1dx - q1dx * q1dx;
        l3_2 = -q1dx * q2dx - q1dy * q3dx - q1dz * (q5dy + q4dx) - 2.0 * Q4[i, j, k] * q1dxz - 2.0 * Q3[i, j, k] * q1dxy + Q1[i, j, k] * (2.0 * q1d2z - q1d2y - q1d2x) - Q2[i, j, k] * q1d2x;
        //l3_1 = q1 * (q1d2x + q1d2y - 4.0 * q1d2z) + q2 * (q1d2x + q1d2y) + 2.0 * q3 * q1dxy + 2.0 * q4 * q1dxz + 2.0 * q5 * q1dyz;
        //  l3_2 = q1dx * q1dx + q1dy * q1dy - 2.0 * q1dz * q1dz + q1dx * q2dx - q1dy * q2dy + q1dx * q3dy + q1dy * q3dx + q1dx * q4dz + q1dz * q4dx + q1dy * q5dz + q1dz * q5dy;

        return L1 * l1 + L2 * l2 / 6.0 + L3 * (l3_1 + l3_2);
    }
    public static double Q2_not_setup_yet(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int i, int j, int k,
                                        double dx, double dy, double dz, double L1, double L2, double L3)
    {
        double l1, l2, l3_1, l3_2;
        double q1dx, q1dy, q1dz, q2dx, q2dy, q3dx, q3dy, q4dx, q4dz, q5dy, q5dz;
        double q1d2x, q1d2y, q1d2z, q2d2x, q2d2y, qd1, qd2, q1dxy, q1dxz, q1dyz, q3dxy, q4dxz, q5dyz;

        Analysis.Periodic_conditions(Q1.GetLength(0), i, out int im, out int ip);
        Analysis.Periodic_conditions(Q1.GetLength(1), j, out int jm, out int jp);
        Analysis.Periodic_conditions(Q1.GetLength(2), k, out int km, out int kp);

        #region First order derivatives

        q1dx = Calculus.D(Q1[im, j, k], Q1[ip, j, k], dx);
        q1dy = Calculus.D(Q1[i, jm, k], Q1[i, jp, k], dy);
        q1dz = Calculus.D(Q1[i, j, km], Q1[i, j, kp], dz);

        q2dx = Calculus.D(Q2[im, j, k], Q2[ip, j, k], dx);
        q2dy = Calculus.D(Q2[i, jm, k], Q2[i, jp, k], dy);

        q3dx = Calculus.D(Q3[im, j, k], Q3[ip, j, k], dx);
        q3dy = Calculus.D(Q3[i, jm, k], Q3[i, jp, k], dy);

        q4dx = Calculus.D(Q4[im, j, k], Q4[ip, j, k], dx);
        q4dz = Calculus.D(Q4[i, jm, k], Q4[i, jp, k], dz);

        q5dy = Calculus.D(Q5[im, j, k], Q5[ip, j, k], dy);
        q5dz = Calculus.D(Q5[i, jm, k], Q5[i, jp, k], dz);

        #endregion

        #region Second order derivatives

        q1d2x = Calculus.D2(Q1[im, j, k], Q1[i, j, k], Q1[ip, j, k], dx);
        q1d2y = Calculus.D2(Q1[i, jm, k], Q1[i, j, k], Q1[i, jp, k], dy);
        q1d2z = Calculus.D2(Q1[i, j, km], Q1[i, j, k], Q1[i, j, kp], dz);

        q2d2x = Calculus.D2(Q2[im, j, k], Q2[i, j, k], Q2[ip, j, k], dx);
        q2d2y = Calculus.D2(Q2[i, jm, k], Q2[i, j, k], Q2[i, jp, k], dy);

        #endregion

        #region Mixed second order derivatives

        qd1 = Calculus.D(Q1[im, jm, k], Q1[ip, jm, k], dx);
        qd2 = Calculus.D(Q1[im, jp, k], Q1[ip, jp, k], dx);
        q1dxy = Calculus.D(qd1, qd2, dy);

        qd1 = Calculus.D(Q1[im, j, km], Q1[ip, j, km], dx);
        qd2 = Calculus.D(Q1[im, j, kp], Q1[ip, j, kp], dx);
        q1dxz = Calculus.D(qd1, qd2, dz);

        qd1 = Calculus.D(Q1[i, jm, km], Q1[i, jp, km], dy);
        qd2 = Calculus.D(Q1[i, jm, kp], Q1[i, jp, kp], dy);
        q1dyz = Calculus.D(qd1, qd2, dz);

        qd1 = Calculus.D(Q3[im, jm, k], Q3[ip, jm, k], dx);
        qd2 = Calculus.D(Q3[im, jp, k], Q3[ip, jp, k], dx);
        q3dxy = Calculus.D(qd1, qd2, dy);

        qd1 = Calculus.D(Q4[im, j, km], Q4[ip, j, km], dx);
        qd2 = Calculus.D(Q4[im, j, kp], Q4[ip, j, kp], dx);
        q4dxz = Calculus.D(qd1, qd2, dz);

        qd1 = Calculus.D(Q5[i, jm, km], Q5[i, jp, km], dy);
        qd2 = Calculus.D(Q5[i, jm, kp], Q5[i, jp, kp], dy);
        q5dyz = Calculus.D(qd1, qd2, dz);

        #endregion

        l1 = q1d2x + q1d2y + q1d2z;
        l2 = q1d2x + q1d2y + 4.0 * q1d2z + q2d2x - q2d2y + 2.0 * q3dxy - q4dxz - q5dyz;
        l3_1 = 2.0 * q1dz * q1dz - q5dz * q1dy - q1dy * q1dy + q1dy * q2dy - 2.0 * Q5[i, j, k] * q1dz + Q2[i, j, k] * q1d2y - q4dz * q1dx - q3dy * q1dx - q1dx * q1dx;
        l3_2 = -q1dx * q2dx - q1dy * q3dx - q1dz * (q5dy + q4dx) - 2.0 * Q4[i, j, k] * q1dxz - 2.0 * Q3[i, j, k] * q1dxy + Q1[i, j, k] * (2.0 * q1d2z - q1d2y - q1d2x) - Q2[i, j, k] * q1d2x;
        //l3_1 = q1 * (q1d2x + q1d2y - 4.0 * q1d2z) + q2 * (q1d2x + q1d2y) + 2.0 * q3 * q1dxy + 2.0 * q4 * q1dxz + 2.0 * q5 * q1dyz;
        //  l3_2 = q1dx * q1dx + q1dy * q1dy - 2.0 * q1dz * q1dz + q1dx * q2dx - q1dy * q2dy + q1dx * q3dy + q1dy * q3dx + q1dx * q4dz + q1dz * q4dx + q1dy * q5dz + q1dz * q5dy;

        return L1 * l1 + L2 * l2 / 6.0 + L3 * (l3_1 + l3_2);
    }
    public static double Q3_not_setup_yet(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int i, int j, int k,
                                        double dx, double dy, double dz, double L1, double L2, double L3)
    {
        double l1, l2, l3_1, l3_2;
        double q1dx, q1dy, q1dz, q2dx, q2dy, q3dx, q3dy, q4dx, q4dz, q5dy, q5dz;
        double q1d2x, q1d2y, q1d2z, q2d2x, q2d2y, qd1, qd2, q1dxy, q1dxz, q1dyz, q3dxy, q4dxz, q5dyz;

        Analysis.Periodic_conditions(Q1.GetLength(0), i, out int im, out int ip);
        Analysis.Periodic_conditions(Q1.GetLength(1), j, out int jm, out int jp);
        Analysis.Periodic_conditions(Q1.GetLength(2), k, out int km, out int kp);

        #region First order derivatives

        q1dx = Calculus.D(Q1[im, j, k], Q1[ip, j, k], dx);
        q1dy = Calculus.D(Q1[i, jm, k], Q1[i, jp, k], dy);
        q1dz = Calculus.D(Q1[i, j, km], Q1[i, j, kp], dz);

        q2dx = Calculus.D(Q2[im, j, k], Q2[ip, j, k], dx);
        q2dy = Calculus.D(Q2[i, jm, k], Q2[i, jp, k], dy);

        q3dx = Calculus.D(Q3[im, j, k], Q3[ip, j, k], dx);
        q3dy = Calculus.D(Q3[i, jm, k], Q3[i, jp, k], dy);

        q4dx = Calculus.D(Q4[im, j, k], Q4[ip, j, k], dx);
        q4dz = Calculus.D(Q4[i, jm, k], Q4[i, jp, k], dz);

        q5dy = Calculus.D(Q5[im, j, k], Q5[ip, j, k], dy);
        q5dz = Calculus.D(Q5[i, jm, k], Q5[i, jp, k], dz);

        #endregion

        #region Second order derivatives

        q1d2x = Calculus.D2(Q1[im, j, k], Q1[i, j, k], Q1[ip, j, k], dx);
        q1d2y = Calculus.D2(Q1[i, jm, k], Q1[i, j, k], Q1[i, jp, k], dy);
        q1d2z = Calculus.D2(Q1[i, j, km], Q1[i, j, k], Q1[i, j, kp], dz);

        q2d2x = Calculus.D2(Q2[im, j, k], Q2[i, j, k], Q2[ip, j, k], dx);
        q2d2y = Calculus.D2(Q2[i, jm, k], Q2[i, j, k], Q2[i, jp, k], dy);

        #endregion

        #region Mixed second order derivatives

        qd1 = Calculus.D(Q1[im, jm, k], Q1[ip, jm, k], dx);
        qd2 = Calculus.D(Q1[im, jp, k], Q1[ip, jp, k], dx);
        q1dxy = Calculus.D(qd1, qd2, dy);

        qd1 = Calculus.D(Q1[im, j, km], Q1[ip, j, km], dx);
        qd2 = Calculus.D(Q1[im, j, kp], Q1[ip, j, kp], dx);
        q1dxz = Calculus.D(qd1, qd2, dz);

        qd1 = Calculus.D(Q1[i, jm, km], Q1[i, jp, km], dy);
        qd2 = Calculus.D(Q1[i, jm, kp], Q1[i, jp, kp], dy);
        q1dyz = Calculus.D(qd1, qd2, dz);

        qd1 = Calculus.D(Q3[im, jm, k], Q3[ip, jm, k], dx);
        qd2 = Calculus.D(Q3[im, jp, k], Q3[ip, jp, k], dx);
        q3dxy = Calculus.D(qd1, qd2, dy);

        qd1 = Calculus.D(Q4[im, j, km], Q4[ip, j, km], dx);
        qd2 = Calculus.D(Q4[im, j, kp], Q4[ip, j, kp], dx);
        q4dxz = Calculus.D(qd1, qd2, dz);

        qd1 = Calculus.D(Q5[i, jm, km], Q5[i, jp, km], dy);
        qd2 = Calculus.D(Q5[i, jm, kp], Q5[i, jp, kp], dy);
        q5dyz = Calculus.D(qd1, qd2, dz);

        #endregion

        l1 = q1d2x + q1d2y + q1d2z;
        l2 = q1d2x + q1d2y + 4.0 * q1d2z + q2d2x - q2d2y + 2.0 * q3dxy - q4dxz - q5dyz;
        l3_1 = 2.0 * q1dz * q1dz - q5dz * q1dy - q1dy * q1dy + q1dy * q2dy - 2.0 * Q5[i, j, k] * q1dz + Q2[i, j, k] * q1d2y - q4dz * q1dx - q3dy * q1dx - q1dx * q1dx;
        l3_2 = -q1dx * q2dx - q1dy * q3dx - q1dz * (q5dy + q4dx) - 2.0 * Q4[i, j, k] * q1dxz - 2.0 * Q3[i, j, k] * q1dxy + Q1[i, j, k] * (2.0 * q1d2z - q1d2y - q1d2x) - Q2[i, j, k] * q1d2x;
        //l3_1 = q1 * (q1d2x + q1d2y - 4.0 * q1d2z) + q2 * (q1d2x + q1d2y) + 2.0 * q3 * q1dxy + 2.0 * q4 * q1dxz + 2.0 * q5 * q1dyz;
        //  l3_2 = q1dx * q1dx + q1dy * q1dy - 2.0 * q1dz * q1dz + q1dx * q2dx - q1dy * q2dy + q1dx * q3dy + q1dy * q3dx + q1dx * q4dz + q1dz * q4dx + q1dy * q5dz + q1dz * q5dy;

        return L1 * l1 + L2 * l2 / 6.0 + L3 * (l3_1 + l3_2);
    }
    public static double Q4_not_setup_yet(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int i, int j, int k,
                                        double dx, double dy, double dz, double L1, double L2, double L3)
    {
        double l1, l2, l3_1, l3_2;
        double q1dx, q1dy, q1dz, q2dx, q2dy, q3dx, q3dy, q4dx, q4dz, q5dy, q5dz;
        double q1d2x, q1d2y, q1d2z, q2d2x, q2d2y, qd1, qd2, q1dxy, q1dxz, q1dyz, q3dxy, q4dxz, q5dyz;

        Analysis.Periodic_conditions(Q1.GetLength(0), i, out int im, out int ip);
        Analysis.Periodic_conditions(Q1.GetLength(1), j, out int jm, out int jp);
        Analysis.Periodic_conditions(Q1.GetLength(2), k, out int km, out int kp);

        #region First order derivatives

        q1dx = Calculus.D(Q1[im, j, k], Q1[ip, j, k], dx);
        q1dy = Calculus.D(Q1[i, jm, k], Q1[i, jp, k], dy);
        q1dz = Calculus.D(Q1[i, j, km], Q1[i, j, kp], dz);

        q2dx = Calculus.D(Q2[im, j, k], Q2[ip, j, k], dx);
        q2dy = Calculus.D(Q2[i, jm, k], Q2[i, jp, k], dy);

        q3dx = Calculus.D(Q3[im, j, k], Q3[ip, j, k], dx);
        q3dy = Calculus.D(Q3[i, jm, k], Q3[i, jp, k], dy);

        q4dx = Calculus.D(Q4[im, j, k], Q4[ip, j, k], dx);
        q4dz = Calculus.D(Q4[i, jm, k], Q4[i, jp, k], dz);

        q5dy = Calculus.D(Q5[im, j, k], Q5[ip, j, k], dy);
        q5dz = Calculus.D(Q5[i, jm, k], Q5[i, jp, k], dz);

        #endregion

        #region Second order derivatives

        q1d2x = Calculus.D2(Q1[im, j, k], Q1[i, j, k], Q1[ip, j, k], dx);
        q1d2y = Calculus.D2(Q1[i, jm, k], Q1[i, j, k], Q1[i, jp, k], dy);
        q1d2z = Calculus.D2(Q1[i, j, km], Q1[i, j, k], Q1[i, j, kp], dz);

        q2d2x = Calculus.D2(Q2[im, j, k], Q2[i, j, k], Q2[ip, j, k], dx);
        q2d2y = Calculus.D2(Q2[i, jm, k], Q2[i, j, k], Q2[i, jp, k], dy);

        #endregion

        #region Mixed second order derivatives

        qd1 = Calculus.D(Q1[im, jm, k], Q1[ip, jm, k], dx);
        qd2 = Calculus.D(Q1[im, jp, k], Q1[ip, jp, k], dx);
        q1dxy = Calculus.D(qd1, qd2, dy);

        qd1 = Calculus.D(Q1[im, j, km], Q1[ip, j, km], dx);
        qd2 = Calculus.D(Q1[im, j, kp], Q1[ip, j, kp], dx);
        q1dxz = Calculus.D(qd1, qd2, dz);

        qd1 = Calculus.D(Q1[i, jm, km], Q1[i, jp, km], dy);
        qd2 = Calculus.D(Q1[i, jm, kp], Q1[i, jp, kp], dy);
        q1dyz = Calculus.D(qd1, qd2, dz);

        qd1 = Calculus.D(Q3[im, jm, k], Q3[ip, jm, k], dx);
        qd2 = Calculus.D(Q3[im, jp, k], Q3[ip, jp, k], dx);
        q3dxy = Calculus.D(qd1, qd2, dy);

        qd1 = Calculus.D(Q4[im, j, km], Q4[ip, j, km], dx);
        qd2 = Calculus.D(Q4[im, j, kp], Q4[ip, j, kp], dx);
        q4dxz = Calculus.D(qd1, qd2, dz);

        qd1 = Calculus.D(Q5[i, jm, km], Q5[i, jp, km], dy);
        qd2 = Calculus.D(Q5[i, jm, kp], Q5[i, jp, kp], dy);
        q5dyz = Calculus.D(qd1, qd2, dz);

        #endregion

        l1 = q1d2x + q1d2y + q1d2z;
        l2 = q1d2x + q1d2y + 4.0 * q1d2z + q2d2x - q2d2y + 2.0 * q3dxy - q4dxz - q5dyz;
        l3_1 = 2.0 * q1dz * q1dz - q5dz * q1dy - q1dy * q1dy + q1dy * q2dy - 2.0 * Q5[i, j, k] * q1dz + Q2[i, j, k] * q1d2y - q4dz * q1dx - q3dy * q1dx - q1dx * q1dx;
        l3_2 = -q1dx * q2dx - q1dy * q3dx - q1dz * (q5dy + q4dx) - 2.0 * Q4[i, j, k] * q1dxz - 2.0 * Q3[i, j, k] * q1dxy + Q1[i, j, k] * (2.0 * q1d2z - q1d2y - q1d2x) - Q2[i, j, k] * q1d2x;
        //l3_1 = q1 * (q1d2x + q1d2y - 4.0 * q1d2z) + q2 * (q1d2x + q1d2y) + 2.0 * q3 * q1dxy + 2.0 * q4 * q1dxz + 2.0 * q5 * q1dyz;
        //  l3_2 = q1dx * q1dx + q1dy * q1dy - 2.0 * q1dz * q1dz + q1dx * q2dx - q1dy * q2dy + q1dx * q3dy + q1dy * q3dx + q1dx * q4dz + q1dz * q4dx + q1dy * q5dz + q1dz * q5dy;

        return L1 * l1 + L2 * l2 / 6.0 + L3 * (l3_1 + l3_2);
    }
    public static double Q5_not_setup_yet(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int i, int j, int k,
                                        double dx, double dy, double dz, double L1, double L2, double L3)
    {
        double l1, l2, l3_1, l3_2;
        double q1dx, q1dy, q1dz, q2dx, q2dy, q3dx, q3dy, q4dx, q4dz, q5dy, q5dz;
        double q1d2x, q1d2y, q1d2z, q2d2x, q2d2y, qd1, qd2, q1dxy, q1dxz, q1dyz, q3dxy, q4dxz, q5dyz;

        Analysis.Periodic_conditions(Q1.GetLength(0), i, out int im, out int ip);
        Analysis.Periodic_conditions(Q1.GetLength(1), j, out int jm, out int jp);
        Analysis.Periodic_conditions(Q1.GetLength(2), k, out int km, out int kp);

        #region First order derivatives

        q1dx = Calculus.D(Q1[im, j, k], Q1[ip, j, k], dx);
        q1dy = Calculus.D(Q1[i, jm, k], Q1[i, jp, k], dy);
        q1dz = Calculus.D(Q1[i, j, km], Q1[i, j, kp], dz);

        q2dx = Calculus.D(Q2[im, j, k], Q2[ip, j, k], dx);
        q2dy = Calculus.D(Q2[i, jm, k], Q2[i, jp, k], dy);

        q3dx = Calculus.D(Q3[im, j, k], Q3[ip, j, k], dx);
        q3dy = Calculus.D(Q3[i, jm, k], Q3[i, jp, k], dy);

        q4dx = Calculus.D(Q4[im, j, k], Q4[ip, j, k], dx);
        q4dz = Calculus.D(Q4[i, jm, k], Q4[i, jp, k], dz);

        q5dy = Calculus.D(Q5[im, j, k], Q5[ip, j, k], dy);
        q5dz = Calculus.D(Q5[i, jm, k], Q5[i, jp, k], dz);

        #endregion

        #region Second order derivatives

        q1d2x = Calculus.D2(Q1[im, j, k], Q1[i, j, k], Q1[ip, j, k], dx);
        q1d2y = Calculus.D2(Q1[i, jm, k], Q1[i, j, k], Q1[i, jp, k], dy);
        q1d2z = Calculus.D2(Q1[i, j, km], Q1[i, j, k], Q1[i, j, kp], dz);

        q2d2x = Calculus.D2(Q2[im, j, k], Q2[i, j, k], Q2[ip, j, k], dx);
        q2d2y = Calculus.D2(Q2[i, jm, k], Q2[i, j, k], Q2[i, jp, k], dy);

        #endregion

        #region Mixed second order derivatives

        qd1 = Calculus.D(Q1[im, jm, k], Q1[ip, jm, k], dx);
        qd2 = Calculus.D(Q1[im, jp, k], Q1[ip, jp, k], dx);
        q1dxy = Calculus.D(qd1, qd2, dy);

        qd1 = Calculus.D(Q1[im, j, km], Q1[ip, j, km], dx);
        qd2 = Calculus.D(Q1[im, j, kp], Q1[ip, j, kp], dx);
        q1dxz = Calculus.D(qd1, qd2, dz);

        qd1 = Calculus.D(Q1[i, jm, km], Q1[i, jp, km], dy);
        qd2 = Calculus.D(Q1[i, jm, kp], Q1[i, jp, kp], dy);
        q1dyz = Calculus.D(qd1, qd2, dz);

        qd1 = Calculus.D(Q3[im, jm, k], Q3[ip, jm, k], dx);
        qd2 = Calculus.D(Q3[im, jp, k], Q3[ip, jp, k], dx);
        q3dxy = Calculus.D(qd1, qd2, dy);

        qd1 = Calculus.D(Q4[im, j, km], Q4[ip, j, km], dx);
        qd2 = Calculus.D(Q4[im, j, kp], Q4[ip, j, kp], dx);
        q4dxz = Calculus.D(qd1, qd2, dz);

        qd1 = Calculus.D(Q5[i, jm, km], Q5[i, jp, km], dy);
        qd2 = Calculus.D(Q5[i, jm, kp], Q5[i, jp, kp], dy);
        q5dyz = Calculus.D(qd1, qd2, dz);

        #endregion

        l1 = q1d2x + q1d2y + q1d2z;
        l2 = q1d2x + q1d2y + 4.0 * q1d2z + q2d2x - q2d2y + 2.0 * q3dxy - q4dxz - q5dyz;
        l3_1 = 2.0 * q1dz * q1dz - q5dz * q1dy - q1dy * q1dy + q1dy * q2dy - 2.0 * Q5[i, j, k] * q1dz + Q2[i, j, k] * q1d2y - q4dz * q1dx - q3dy * q1dx - q1dx * q1dx;
        l3_2 = -q1dx * q2dx - q1dy * q3dx - q1dz * (q5dy + q4dx) - 2.0 * Q4[i, j, k] * q1dxz - 2.0 * Q3[i, j, k] * q1dxy + Q1[i, j, k] * (2.0 * q1d2z - q1d2y - q1d2x) - Q2[i, j, k] * q1d2x;
        //l3_1 = q1 * (q1d2x + q1d2y - 4.0 * q1d2z) + q2 * (q1d2x + q1d2y) + 2.0 * q3 * q1dxy + 2.0 * q4 * q1dxz + 2.0 * q5 * q1dyz;
        //  l3_2 = q1dx * q1dx + q1dy * q1dy - 2.0 * q1dz * q1dz + q1dx * q2dx - q1dy * q2dy + q1dx * q3dy + q1dy * q3dx + q1dx * q4dz + q1dz * q4dx + q1dy * q5dz + q1dz * q5dy;

        return L1 * l1 + L2 * l2 / 6.0 + L3 * (l3_1 + l3_2);
    }

    public static double Q1_chiral(double[,,] Q3, double[,,] Q4, double[,,] Q5, int Nx, int Ny, int Nz, double C, int i, int j, int k, double dx, double dy, double dz)
    {
        double q3_dx, q3_dy, q3_dz, q4_dx, q4_dy, q4_dz, q5_dx, q5_dy, q5_dz;

        Analysis.Periodic_conditions(Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(Ny, j, out int jm, out int jp);
        Analysis.Periodic_conditions(Nz, k, out int km, out int kp);

        q3_dx = Calculus.D(Q3[im, j, k], Q3[ip, j, k], dx);
        q3_dy = Calculus.D(Q3[i, jm, k], Q3[i, jp, k], dy);
        q3_dz = Calculus.D(Q3[i, j, km], Q3[i, j, kp], dz);

        q4_dx = Calculus.D(Q4[im, j, k], Q4[ip, j, k], dx);
        q4_dy = Calculus.D(Q4[i, jm, k], Q4[i, jp, k], dy);
        q4_dz = Calculus.D(Q4[i, j, km], Q4[i, j, kp], dz);

        q5_dx = Calculus.D(Q5[im, j, k], Q5[ip, j, k], dx);
        q5_dy = Calculus.D(Q5[i, jm, k], Q5[i, jp, k], dy);
        q5_dz = Calculus.D(Q5[i, j, km], Q5[i, j, kp], dz);

        return C *(2.0 * (q3_dx + q3_dy + q3_dz) - (q4_dx + q4_dy + q4_dz) - (q5_dx + q5_dy + q5_dz));
    }
    public static double Q2_chiral(double[,,] Q4, double[,,] Q5, int Nx, int Ny, int Nz, double C, int i, int j, int k, double dx, double dy, double dz)
    {
        double q4_dx, q4_dy, q4_dz, q5_dx, q5_dy, q5_dz;

        Analysis.Periodic_conditions(Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(Ny, j, out int jm, out int jp);
        Analysis.Periodic_conditions(Nz, k, out int km, out int kp);

        q4_dx = Calculus.D(Q4[im, j, k], Q4[ip, j, k], dx);
        q4_dy = Calculus.D(Q4[i, jm, k], Q4[i, jp, k], dy);
        q4_dz = Calculus.D(Q4[i, j, km], Q4[i, j, kp], dz);

        q5_dx = Calculus.D(Q5[im, j, k], Q5[ip, j, k], dx);
        q5_dy = Calculus.D(Q5[i, jm, k], Q5[i, jp, k], dy);
        q5_dz = Calculus.D(Q5[i, j, km], Q5[i, j, kp], dz);

        return C * ((q4_dx + q4_dy + q4_dz) - (q5_dx + q5_dy + q5_dz));
    }
    public static double Q3_chiral(double[,,] Q1, double[,,] Q4, double[,,] Q5, int Nx, int Ny, int Nz, double C, int i, int j, int k, double dx, double dy, double dz)
    {
        double q1_dx, q1_dy, q1_dz, q4_dx, q4_dy, q4_dz, q5_dx, q5_dy, q5_dz;

        Analysis.Periodic_conditions(Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(Ny, j, out int jm, out int jp);
        Analysis.Periodic_conditions(Nz, k, out int km, out int kp);

        q1_dx = Calculus.D(Q1[im, j, k], Q1[ip, j, k], dx);
        q1_dy = Calculus.D(Q1[i, jm, k], Q1[i, jp, k], dy);
        q1_dz = Calculus.D(Q1[i, j, km], Q1[i, j, kp], dz);

        q4_dx = Calculus.D(Q4[im, j, k], Q4[ip, j, k], dx);
        q4_dy = Calculus.D(Q4[i, jm, k], Q4[i, jp, k], dy);
        q4_dz = Calculus.D(Q4[i, j, km], Q4[i, j, kp], dz);

        q5_dx = Calculus.D(Q5[im, j, k], Q5[ip, j, k], dx);
        q5_dy = Calculus.D(Q5[i, jm, k], Q5[i, jp, k], dy);
        q5_dz = Calculus.D(Q5[i, j, km], Q5[i, j, kp], dz);

        return C * (2.0 * (q1_dx + q1_dy + q1_dz) + (q4_dx + q4_dy + q4_dz) + (q5_dx + q5_dy + q5_dz));
    }
    public static double Q4_chiral(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q5, int Nx, int Ny, int Nz, double C, int i, int j, int k, double dx, double dy, double dz)
    {
        double q1_dx, q1_dy, q1_dz, q2_dx, q2_dy, q2_dz, q3_dx, q3_dy, q3_dz, q5_dx, q5_dy, q5_dz;

        Analysis.Periodic_conditions(Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(Ny, j, out int jm, out int jp);
        Analysis.Periodic_conditions(Nz, k, out int km, out int kp);

        q1_dx = Calculus.D(Q1[im, j, k], Q1[ip, j, k], dx);
        q1_dy = Calculus.D(Q1[i, jm, k], Q1[i, jp, k], dy);
        q1_dz = Calculus.D(Q1[i, j, km], Q1[i, j, kp], dz);

        q2_dx = Calculus.D(Q2[im, j, k], Q2[ip, j, k], dx);
        q2_dy = Calculus.D(Q2[i, jm, k], Q2[i, jp, k], dy);
        q2_dz = Calculus.D(Q2[i, j, km], Q2[i, j, kp], dz);

        q3_dx = Calculus.D(Q3[im, j, k], Q3[ip, j, k], dx);
        q3_dy = Calculus.D(Q3[i, jm, k], Q3[i, jp, k], dy);
        q3_dz = Calculus.D(Q3[i, j, km], Q3[i, j, kp], dz);

        q5_dx = Calculus.D(Q5[im, j, k], Q5[ip, j, k], dx);
        q5_dy = Calculus.D(Q5[i, jm, k], Q5[i, jp, k], dy);
        q5_dz = Calculus.D(Q5[i, j, km], Q5[i, j, kp], dz);

        return C * (-(q1_dx + q1_dy + q1_dz) + (q2_dx + q2_dy + q2_dz) + (q3_dx + q3_dy + q3_dz) + (q5_dx + q5_dy + q5_dz));
    }
    public static double Q5_chiral(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, int Nx, int Ny, int Nz, double C, int i, int j, int k, double dx, double dy, double dz)
    {
        double q1_dx, q1_dy, q1_dz, q2_dx, q2_dy, q2_dz, q3_dx, q3_dy, q3_dz, q4_dx, q4_dy, q4_dz;

        Analysis.Periodic_conditions(Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(Ny, j, out int jm, out int jp);
        Analysis.Periodic_conditions(Nz, k, out int km, out int kp);

        q1_dx = Calculus.D(Q1[im, j, k], Q1[ip, j, k], dx);
        q1_dy = Calculus.D(Q1[i, jm, k], Q1[i, jp, k], dy);
        q1_dz = Calculus.D(Q1[i, j, km], Q1[i, j, kp], dz);

        q2_dx = Calculus.D(Q2[im, j, k], Q2[ip, j, k], dx);
        q2_dy = Calculus.D(Q2[i, jm, k], Q2[i, jp, k], dy);
        q2_dz = Calculus.D(Q2[i, j, km], Q2[i, j, kp], dz);

        q3_dx = Calculus.D(Q3[im, j, k], Q3[ip, j, k], dx);
        q3_dy = Calculus.D(Q3[i, jm, k], Q3[i, jp, k], dy);
        q3_dz = Calculus.D(Q3[i, j, km], Q3[i, j, kp], dz);

        q4_dx = Calculus.D(Q4[im, j, k], Q4[ip, j, k], dx);
        q4_dy = Calculus.D(Q4[i, jm, k], Q4[i, jp, k], dy);
        q4_dz = Calculus.D(Q4[i, j, km], Q4[i, j, kp], dz);

        return C * (-(q1_dx + q1_dy + q1_dz) - (q2_dx + q2_dy + q2_dz) + (q3_dx + q3_dy + q3_dz) + (q4_dx + q4_dy + q4_dz));
    }

    public static double Q1_chiral(double[,,] Q3, double[,,] Q4, double[,,] Q5, int Nx, int Ny, double C, int i, int j, int k, double dx, double dy)
    {
        double q3_dx, q3_dy, q4_dx, q4_dy, q5_dx, q5_dy;

        Analysis.Periodic_conditions(Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(Ny, j, out int jm, out int jp);

        q3_dx = Calculus.D(Q3[im, j, k], Q3[ip, j, k], dx);
        q3_dy = Calculus.D(Q3[i, jm, k], Q3[i, jp, k], dy);

        q4_dx = Calculus.D(Q4[im, j, k], Q4[ip, j, k], dx);
        q4_dy = Calculus.D(Q4[i, jm, k], Q4[i, jp, k], dy);

        q5_dx = Calculus.D(Q5[im, j, k], Q5[ip, j, k], dx);
        q5_dy = Calculus.D(Q5[i, jm, k], Q5[i, jp, k], dy);

        return C * (2.0 * (q3_dx + q3_dy) - (q4_dx + q4_dy) - (q5_dx + q5_dy));
    }
    public static double Q2_chiral(double[,,] Q4, double[,,] Q5, int Nx, int Ny, double C, int i, int j, int k, double dx, double dy)
    {
        double q4_dx, q4_dy, q5_dx, q5_dy;

        Analysis.Periodic_conditions(Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(Ny, j, out int jm, out int jp);

        q4_dx = Calculus.D(Q4[im, j, k], Q4[ip, j, k], dx);
        q4_dy = Calculus.D(Q4[i, jm, k], Q4[i, jp, k], dy);

        q5_dx = Calculus.D(Q5[im, j, k], Q5[ip, j, k], dx);
        q5_dy = Calculus.D(Q5[i, jm, k], Q5[i, jp, k], dy);

        return C * ((q4_dx + q4_dy) - (q5_dx + q5_dy));
    }
    public static double Q3_chiral(double[,,] Q1, double[,,] Q4, double[,,] Q5, int Nx, int Ny, double C, int i, int j, int k, double dx, double dy)
    {
        double q1_dx, q1_dy, q4_dx, q4_dy, q5_dx, q5_dy;

        Analysis.Periodic_conditions(Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(Ny, j, out int jm, out int jp);

        q1_dx = Calculus.D(Q1[im, j, k], Q1[ip, j, k], dx);
        q1_dy = Calculus.D(Q1[i, jm, k], Q1[i, jp, k], dy);

        q4_dx = Calculus.D(Q4[im, j, k], Q4[ip, j, k], dx);
        q4_dy = Calculus.D(Q4[i, jm, k], Q4[i, jp, k], dy);

        q5_dx = Calculus.D(Q5[im, j, k], Q5[ip, j, k], dx);
        q5_dy = Calculus.D(Q5[i, jm, k], Q5[i, jp, k], dy);

        return C * (2.0 * (q1_dx + q1_dy) + (q4_dx + q4_dy) + (q5_dx + q5_dy));
    }
    public static double Q4_chiral(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q5, int Nx, int Ny, double C, int i, int j, int k, double dx, double dy)
    {
        double q1_dx, q1_dy, q2_dx, q2_dy, q3_dx, q3_dy, q5_dx, q5_dy;

        Analysis.Periodic_conditions(Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(Ny, j, out int jm, out int jp);

        q1_dx = Calculus.D(Q1[im, j, k], Q1[ip, j, k], dx);
        q1_dy = Calculus.D(Q1[i, jm, k], Q1[i, jp, k], dy);

        q2_dx = Calculus.D(Q2[im, j, k], Q2[ip, j, k], dx);
        q2_dy = Calculus.D(Q2[i, jm, k], Q2[i, jp, k], dy);

        q3_dx = Calculus.D(Q3[im, j, k], Q3[ip, j, k], dx);
        q3_dy = Calculus.D(Q3[i, jm, k], Q3[i, jp, k], dy);

        q5_dx = Calculus.D(Q5[im, j, k], Q5[ip, j, k], dx);
        q5_dy = Calculus.D(Q5[i, jm, k], Q5[i, jp, k], dy);

        return C * (-(q1_dx + q1_dy) + (q2_dx + q2_dy) + (q3_dx + q3_dy) + (q5_dx + q5_dy));
    }
    public static double Q5_chiral(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, int Nx, int Ny, double C, int i, int j, int k, double dx, double dy)
    {
        double q1_dx, q1_dy, q2_dx, q2_dy, q3_dx, q3_dy, q4_dx, q4_dy;

        Analysis.Periodic_conditions(Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(Ny, j, out int jm, out int jp);

        q1_dx = Calculus.D(Q1[im, j, k], Q1[ip, j, k], dx);
        q1_dy = Calculus.D(Q1[i, jm, k], Q1[i, jp, k], dy);

        q2_dx = Calculus.D(Q2[im, j, k], Q2[ip, j, k], dx);
        q2_dy = Calculus.D(Q2[i, jm, k], Q2[i, jp, k], dy);

        q3_dx = Calculus.D(Q3[im, j, k], Q3[ip, j, k], dx);
        q3_dy = Calculus.D(Q3[i, jm, k], Q3[i, jp, k], dy);

        q4_dx = Calculus.D(Q4[im, j, k], Q4[ip, j, k], dx);
        q4_dy = Calculus.D(Q4[i, jm, k], Q4[i, jp, k], dy);

        return C * (-(q1_dx + q1_dy) - (q2_dx + q2_dy) + (q3_dx + q3_dy) + (q4_dx + q4_dy));
    }

    public static double Compression(double l1, double l2, double l3, double l4, double l5, double l, double k_c, double xi, double xi_0)
    {
        double tr_Q2 = Analysis.TrQ_square(l1, l2, l3, l4, l5);
        return 2.0 * k_c * l * tr_Q2 * xi / xi_0;
    }
    
}

public static class Field_energy
{
    public static double Q1(double F_x, double F_y, double F_z, double EM_const)
    {
        return EM_const * (F_x * F_x + F_y * F_y - 2.0 * F_z * F_z) / 12.0;
    }
    public static double Q2(double F_x, double F_y, double EM_const)
    {
        return EM_const * (F_x * F_x - F_y * F_y) / 4.0;
    }
    public static double Q3(double F_x, double F_y, double EM_const)
    {
        return EM_const * F_x * F_y / 2.0;
    }
    public static double Q4(double F_x, double F_z, double EM_const)
    {
        return EM_const * F_x * F_z / 2.0;
    }
    public static double Q5(double F_y, double F_z, double EM_const)
    {
        return EM_const * F_y * F_z / 2.0;
    }
}

public static class Interface_interactions
{
    #region Q_tensor class dependent

    public static void Systemwide(Q_tensor Q, Parameters P, int[,,] Q_type, double w)
    {
        for (int i = 0; i < Q.Nx; i++)
        {
            for (int j = 0; j < Q.Ny; j++)
            {
                for (int k = 0; k < Q.Nz; k++)
                {
                    if ((Q.Q_type[i, j, k] & (Q_tensor.LC | Q_tensor.FROZEN | Q_tensor.B_PERIODIC)) != 0) { continue; }
                    
                    switch (Q.Q_type[i, j, k])
                    {
                        case Q_tensor.B_FREE:
                            if (i == 0) { Boundary_term_free(Q, i, j, k, 1, j, k); }
                            else if (j == 0) { Boundary_term_free(Q, i, j, k, i, 1, k); }
                            else if (k == 0) { Boundary_term_free(Q, i, j, k, i, j, 1); }
                            else if (i == Q.Nx - 1) { Boundary_term_free(Q, i, j, k, Q.Nx - 2, j, k); }
                            else if (i == Q.Ny - 1) { Boundary_term_free(Q, i, j, k, i, Q.Ny - 2, k); }
                            else if (i == Q.Nz - 1) { Boundary_term_free(Q, i, j, k, i, j, Q.Nz - 2); }
                            break;
                        case Q_tensor.I_DEGENERATE:
                            if (P.w >= Parameters.w_c) { Surface_term_planar_degenerate_old(Q, i, j, k, P.tt); }
                            else { Surface_term_planar_degenerate_old(Q, i, j, k, P.tt); }
                            break;
                        case Q_tensor.I_PLANAR:
                        case Q_tensor.I_HOMEOTROPIC:
                            if (P.w >= Parameters.w_c) { Surface_term_strong(Q, i, j, k); }
                            else { Surface_term_weak(Q, P, i, j, k); }
                            break;
                    }
                }
            }
        }
    }

    public static void Boundary_term_free(Q_tensor Q, int i, int j, int k, int i_n, int j_n, int k_n)
    {
        Q.Q1_n[i, j, k] = Q.Q1[i_n, j_n, k_n];
        Q.Q2_n[i, j, k] = Q.Q2[i_n, j_n, k_n];
        Q.Q3_n[i, j, k] = Q.Q3[i_n, j_n, k_n];
        Q.Q4_n[i, j, k] = Q.Q4[i_n, j_n, k_n];
        Q.Q5_n[i, j, k] = Q.Q5[i_n, j_n, k_n];
    }

    public static void Surface_term_strong(Q_tensor Q, int i, int j, int k)
    {
        Q.Q1_n[i, j, k] = Q.Q1_i[i, j, k];
        Q.Q2_n[i, j, k] = Q.Q2_i[i, j, k];
        Q.Q3_n[i, j, k] = Q.Q3_i[i, j, k];
        Q.Q4_n[i, j, k] = Q.Q4_i[i, j, k];
        Q.Q5_n[i, j, k] = Q.Q5_i[i, j, k];
    }
    
    public static void Surface_term_weak(Q_tensor Q, Parameters P, int i, int j, int k)
    {
        Q.Q1_n[i, j, k] = (Q.Q1[i, j, k] + P.w * P.dz * Q.Q1_i[i, j, k]) / (1 + P.w * P.dz);
        Q.Q2_n[i, j, k] = (Q.Q2[i, j, k] + P.w * P.dz * Q.Q2_i[i, j, k]) / (1 + P.w * P.dz);
        Q.Q3_n[i, j, k] = (Q.Q3[i, j, k] + P.w * P.dz * Q.Q3_i[i, j, k]) / (1 + P.w * P.dz);
        Q.Q4_n[i, j, k] = (Q.Q4[i, j, k] + P.w * P.dz * Q.Q4_i[i, j, k]) / (1 + P.w * P.dz);
        Q.Q5_n[i, j, k] = (Q.Q5[i, j, k] + P.w * P.dz * Q.Q5_i[i, j, k]) / (1 + P.w * P.dz);
    }

    public static void Surface_term_planar_degenerate_old(Q_tensor Q, int i, int j, int k, double tt)
    {
        double dvafi = Math.Atan2(Q.Q3[i, j, k], Q.Q2[i, j, k]);

        Q.Q2_n[i, j, k] = tt * Math.Cos(dvafi) / 2.0;
        Q.Q3_n[i, j, k] = tt * Math.Sin(dvafi) / 2.0;

        Q.Q2_i[i, j, k] = Q.Q2_n[i, j, k];
        Q.Q3_i[i, j, k] = Q.Q3_n[i, j, k];
    }
    
    public static void Surface_term_planar_degenerate(Q_tensor Q, int i, int j, int k, double tt)
    {
        double dvafi = Math.Atan2(Q.Q3[i, j, k], Q.Q2[i, j, k]);

        Q.Q2_n[i, j, k] = tt * Math.Cos(dvafi) / 2.0;
        Q.Q2_n[i, j, k] = tt * Math.Sin(dvafi) / 2.0;
    }
    
    #endregion

    public static void Boundary_term_free(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, 
                                        double[,,] Q1_n, double[,,] Q2_n, double[,,] Q3_n, double[,,] Q4_n, double[,,] Q5_n,
                                        int i, int j, int k, int Nx, int Ny, int Nz)
    {
        int i_n = i, j_n = j, k_n = k;
        if (i == 0) { i_n = 1; }
        if (i == Nx) { i_n = Nx - 2; }

        if (j == 0) { j_n = 1; }
        if (j == Ny) { j_n = Ny - 2; }

        if (k == 0) { k_n = 1; }
        if (k == Nz) { k_n = Nz - 2; }

        Q1_n[i, j, k] = Q1[i_n, j_n, k_n];
        Q2_n[i, j, k] = Q2[i_n, j_n, k_n];
        Q3_n[i, j, k] = Q3[i_n, j_n, k_n];
        Q4_n[i, j, k] = Q4[i_n, j_n, k_n];
        Q5_n[i, j, k] = Q5[i_n, j_n, k_n];
    }

    public static void Surface_term_strong(double[,,] Q1_i, double[,,] Q2_i, double[,,] Q3_i, double[,,] Q4_i, double[,,] Q5_i, 
                                        double[,,] Q1_n, double[,,] Q2_n, double[,,] Q3_n, double[,,] Q4_n, double[,,] Q5_n,
                                        int i, int j, int k)
    {
        Q1_n[i, j, k] = Q1_i[i, j, k];
        Q2_n[i, j, k] = Q2_i[i, j, k];
        Q3_n[i, j, k] = Q3_i[i, j, k];
        Q4_n[i, j, k] = Q4_i[i, j, k];
        Q5_n[i, j, k] = Q5_i[i, j, k];
    }

    public static void Surface_term_weak(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5,
                                        double[,,] Q1_n, double[,,] Q2_n, double[,,] Q3_n, double[,,] Q4_n, double[,,] Q5_n,
                                        double[,,] Q1_i, double[,,] Q2_i, double[,,] Q3_i, double[,,] Q4_i, double[,,] Q5_i, 
                                        int i, int j, int k, double w, double dz)
    {
        Q1_n[i, j, k] = (Q1[i, j, k] + w * dz * Q1_i[i, j, k]) / (1 + w * dz);
        Q2_n[i, j, k] = (Q2[i, j, k] + w * dz * Q2_i[i, j, k]) / (1 + w * dz);
        Q3_n[i, j, k] = (Q3[i, j, k] + w * dz * Q3_i[i, j, k]) / (1 + w * dz);
        Q4_n[i, j, k] = (Q4[i, j, k] + w * dz * Q4_i[i, j, k]) / (1 + w * dz);
        Q5_n[i, j, k] = (Q5[i, j, k] + w * dz * Q5_i[i, j, k]) / (1 + w * dz);
    }

    public static void Surface_term_planar_degenerate_old(double[,,] Q2, double[,,] Q3, double[,,] Q2_n, double[,,] Q3_n,
                                        double[,,] Q2_i, double[,,] Q3_i, int i, int j, int k, double t)
    {
        double dvafi = Math.Atan2(Q3[i, j, k], Q2[i, j, k]);
        double tt = 1.0 + Math.Sqrt(1.0 - t);

        Q2_n[i, j, k] = tt * Math.Cos(dvafi) / 2.0;
        Q3_n[i, j, k] = tt * Math.Sin(dvafi) / 2.0;

        Q2_i[i, j, k] = Q2_n[i, j, k];
        Q3_i[i, j, k] = Q3_n[i, j, k];
    }
}

public static class Next_value
{
    #region Minimization
    public static double Q1(double q1, double q2, double q3, double q4, double q5, double EL_en, double t, double dx, double dy, double dz, double AA, double kor)
    {
        double tr_Q2 = Analysis.Half_trQ_square(q1, q2, q3, q4, q5);
        double dEL_en = -t / 6.0 - 2.0 * q1 - (tr_Q2 + 6.0 * q1 * q1) / 2.0;
        dEL_en = -2.0 / (dx * dx) - 2.0 / (dy * dy) - 2.0 / (dz * dz) + dEL_en * AA;

        return q1 - kor * EL_en / dEL_en;
    }
    public static double Q2(double q1, double q2, double q3, double q4, double q5, double EL_en, double t, double dx, double dy, double dz, double AA, double kor)
    {
        double tr_Q2 = Analysis.Half_trQ_square(q1, q2, q3, q4, q5);
        double dEL_en = -t / 6.0 + 2.0 * q1 - (tr_Q2 + 2.0 * q2 * q2) / 2.0;
        dEL_en = -2.0 / (dx * dx) - 2.0 / (dy * dy) - 2.0 / (dz * dz) + dEL_en * AA;

        return q2 - kor * EL_en / dEL_en;
    }
    public static double Q3(double q1, double q2, double q3, double q4, double q5, double EL_en, double t, double dx, double dy, double dz, double AA, double kor)
    {
        double tr_Q2 = Analysis.Half_trQ_square(q1, q2, q3, q4, q5);
        double dEL_en = -t / 6.0 + 2.0 * q1 - (tr_Q2 + 2.0 * q3 * q3) / 2.0;
        dEL_en = -2.0 / (dx * dx) - 2.0 / (dy * dy) - 2.0 / (dz * dz) + dEL_en * AA;

        return q3 - kor * EL_en / dEL_en;
    }
    public static double Q4(double q1, double q2, double q3, double q4, double q5, double EL_en, double t, double dx, double dy, double dz, double AA, double kor)
    {
        double tr_Q2 = Analysis.Half_trQ_square(q1, q2, q3, q4, q5);
        double dEL_en = -t / 6.0 - q1 + q2 - (tr_Q2 + 2.0 * q4 * q4) / 2.0;
        dEL_en = -2.0 / (dx * dx) - 2.0 / (dy * dy) - 2.0 / (dz * dz) + dEL_en * AA;

        return q4 - kor * EL_en / dEL_en;
    }
    public static double Q5(double q1, double q2, double q3, double q4, double q5, double EL_en, double t, double dx, double dy, double dz, double AA, double kor)
    {
        double tr_Q2 = Analysis.Half_trQ_square(q1, q2, q3, q4, q5);
        double dEL_en = -t / 6.0 - q1 - q2 - (tr_Q2 + 2.0 * q5 * q5) / 2.0;
        dEL_en = -2.0 / (dx * dx) - 2.0 / (dy * dy) - 2.0 / (dz * dz) + dEL_en * AA;

        return q5 - kor * EL_en / dEL_en;
    }
    #endregion

    #region Time evolution
    public static double Time_evolution(double q, double EL_en, double dt, double gamma)
    {
        return q + dt * 2.0 * EL_en / gamma;
    }
    #endregion

    #region Minimization lipids
    public static double Q1(double q1, double q2, double q3, double q4, double q5, double EL_en, double t, double dx, double dy, double AA, double kor)
    {
        double tr_Q2 = Analysis.Half_trQ_square(q1, q2, q3, q4, q5);
        double dEL_en = -t / 6.0 - 2.0 * q1 - (tr_Q2 + 6.0 * q1 * q1) / 2.0;
        dEL_en = -2.0 / (dx * dx) - 2.0 / (dy * dy) + dEL_en * AA;

        return q1 - kor * EL_en / dEL_en;
    }
    public static double Q2(double q1, double q2, double q3, double q4, double q5, double EL_en, double t, double dx, double dy, double AA, double kor)
    {
        double tr_Q2 = Analysis.Half_trQ_square(q1, q2, q3, q4, q5);
        double dEL_en = -t / 6.0 + 2.0 * q1 - (tr_Q2 + 2.0 * q2 * q2) / 2.0;
        dEL_en = -2.0 / (dx * dx) - 2.0 / (dy * dy) + dEL_en * AA;

        return q2 - kor * EL_en / dEL_en;
    }
    public static double Q3(double q1, double q2, double q3, double q4, double q5, double EL_en, double t, double dx, double dy, double AA, double kor)
    {
        double tr_Q2 = Analysis.Half_trQ_square(q1, q2, q3, q4, q5);
        double dEL_en = -t / 6.0 + 2.0 * q1 - (tr_Q2 + 2.0 * q3 * q3) / 2.0;
        dEL_en = -2.0 / (dx * dx) - 2.0 / (dy * dy) + dEL_en * AA;

        return q3 - kor * EL_en / dEL_en;
    }
    public static double Q4(double q1, double q2, double q3, double q4, double q5, double EL_en, double t, double dx, double dy, double AA, double kor)
    {
        double tr_Q2 = Analysis.Half_trQ_square(q1, q2, q3, q4, q5);
        double dEL_en = -t / 6.0 - q1 + q2 - (tr_Q2 + 2.0 * q4 * q4) / 2.0;
        dEL_en = -2.0 / (dx * dx) - 2.0 / (dy * dy) + dEL_en * AA;

        return q4 - kor * EL_en / dEL_en;
    }
    public static double Q5(double q1, double q2, double q3, double q4, double q5, double EL_en, double t, double dx, double dy, double AA, double kor)
    {
        double tr_Q2 = Analysis.Half_trQ_square(q1, q2, q3, q4, q5);
        double dEL_en = -t / 6.0 - q1 - q2 - (tr_Q2 + 2.0 * q5 * q5) / 2.0;
        dEL_en = -2.0 / (dx * dx) - 2.0 / (dy * dy) + dEL_en * AA;

        return q5 - kor * EL_en / dEL_en;
    }
    #endregion

}


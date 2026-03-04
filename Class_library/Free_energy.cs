using System;

namespace Class_library;

public static class Free_energy
{
    public static double Q1(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, 
                        int i, int j , int k, double t, double dx, double dy, double dz,
                        double[,,,] F, double EM_const, double AA, double kor)
    {
        double f_c, f_e, f_f, EL_en;
        f_c = Condensation_energy.Q1(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q1, i, j, k, dx, dy, dz);
        f_f = Field_energy.Q1(F[i, j, k, 0], F[i, j, k, 1], F[i, j, k, 2], EM_const);
        EL_en = f_c * AA + f_e + f_f * AA;

        return Next_value.Q1(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], EL_en, t, dx, dy, dz, AA, kor);
    }
    public static double Q2(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, 
                        int i, int j , int k, double t, double dx, double dy, double dz,
                        double[,,,] F, double EM_const, double AA, double kor)
    {
        double f_c, f_e, f_f, EL_en;
        f_c = Condensation_energy.Q2(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q2, i, j, k, dx, dy, dz);
        f_f = Field_energy.Q2(F[i, j, k, 0], F[i, j, k, 1], EM_const);
        EL_en = f_c * AA + f_e + f_f * AA;

        return Next_value.Q2(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], EL_en, t, dx, dy, dz, AA, kor);
    }
    public static double Q3(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, 
                        int i, int j , int k, double t, double dx, double dy, double dz,
                        double[,,,] F, double EM_const, double AA, double kor)
    {
        double f_c, f_e, f_f, EL_en;
        f_c = Condensation_energy.Q3(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q3, i, j, k, dx, dy, dz);
        f_f = Field_energy.Q3(F[i, j, k, 0], F[i, j, k, 1], EM_const);
        EL_en = f_c * AA + f_e + f_f * AA;

        return Next_value.Q3(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], EL_en, t, dx, dy, dz, AA, kor);
    }
    public static double Q4(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, 
                        int i, int j , int k, double t, double dx, double dy, double dz,
                        double[,,,] F, double EM_const, double AA, double kor)
    {
        double f_c, f_e, f_f, EL_en;
        f_c = Condensation_energy.Q4(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q4, i, j, k, dx, dy, dz);
        f_f = Field_energy.Q4(F[i, j, k, 0], F[i, j, k, 2], EM_const);
        EL_en = f_c * AA + f_e + f_f * AA;

        return Next_value.Q4(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], EL_en, t, dx, dy, dz, AA, kor);
    }
    public static double Q5(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, 
                        int i, int j , int k, double t, double dx, double dy, double dz,
                        double[,,,] F, double EM_const, double AA, double kor)
    {
        double f_c, f_e, f_f, EL_en;
        f_c = Condensation_energy.Q5(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], t);
        f_e = Elastic_energy.Equal_constants(Q5, i, j, k, dx, dy, dz);
        f_f = Field_energy.Q5(F[i, j, k, 1], F[i, j, k, 2], EM_const);
        EL_en = f_c * AA + f_e + f_f * AA;

        return Next_value.Q5(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k], EL_en, t, dx, dy, dz, AA, kor);
    }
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
}

public static class Elastic_energy
{
    public static double Equal_constants(double[,,] Q, int i, int j, int k, double dx, double dy, double dz)
    {
        double d_x, d_y, d_z;

        Analysis.Periodic_conditions(Q.GetLength(0), j, out int jm, out int jp);
        Analysis.Periodic_conditions(Q.GetLength(1), k, out int km, out int kp);
        Analysis.Periodic_conditions(Q.GetLength(2), i, out int im, out int ip);

        d_x = Calculus.D2(Q[im, j, k], Q[i, j, k], Q[ip, j, k], dx);
        d_y = Calculus.D2(Q[i, jm, k], Q[i, j, k], Q[i, jp, k], dy);
        d_z = Calculus.D2(Q[i, j, km], Q[i, j, k], Q[i, j, kp], dz);

        return d_x + d_y + d_z;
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
}

public static class Next_value
{
    public static double Q1(double q1, double q2, double q3, double q4, double q5, double EL_en, 
                            double t, double dx, double dy, double dz, double AA, double kor)
    {
        double dEL_en;
        double tr_Q2 = Analysis.Half_trQ_square(q1, q2, q3, q4, q5);

        dEL_en = -t / 6.0 - 2.0 * q1 - (tr_Q2 + 6.0 * q1 * q1) / 2.0;
        dEL_en = -2.0 / (dx * dx) - 2.0 / (dy * dy) - 2.0 / (dz * dz) + dEL_en * AA;

        return q1 - kor * EL_en / dEL_en;
    }
    public static double Q2(double q1, double q2, double q3, double q4, double q5, double EL_en, 
                            double t, double dx, double dy, double dz, double AA, double kor)
    {
        double dEL_en;
        double tr_Q2 = Analysis.Half_trQ_square(q1, q2, q3, q4, q5);

        dEL_en = -t / 6.0 + 2.0 * q1 - (tr_Q2 + 2.0 * q2 * q2) / 2.0;
        dEL_en = -2.0 / (dx * dx) - 2.0 / (dy * dy) - 2.0 / (dz * dz) + dEL_en * AA;

        return q2 - kor * EL_en / dEL_en;
    }
    public static double Q3(double q1, double q2, double q3, double q4, double q5, double EL_en, 
                            double t, double dx, double dy, double dz, double AA, double kor)
    {
        double dEL_en;
        double tr_Q2 = Analysis.Half_trQ_square(q1, q2, q3, q4, q5);

        dEL_en = -t / 6.0 + 2.0 * q1 - (tr_Q2 + 2.0 * q3 * q3) / 2.0;
        dEL_en = -2.0 / (dx * dx) - 2.0 / (dy * dy) - 2.0 / (dz * dz) + dEL_en * AA;

        return q3 - kor * EL_en / dEL_en;
    }
    public static double Q4(double q1, double q2, double q3, double q4, double q5, double EL_en, 
                            double t, double dx, double dy, double dz, double AA, double kor)
    {
        double dEL_en;
        double tr_Q2 = Analysis.Half_trQ_square(q1, q2, q3, q4, q5);

        dEL_en = -t / 6.0 - q1 + q2 - (tr_Q2 + 2.0 * q4 * q4) / 2.0;
        dEL_en = -2.0 / (dx * dx) - 2.0 / (dy * dy) - 2.0 / (dz * dz) + dEL_en * AA;

        return q4 - kor * EL_en / dEL_en;
    }
    public static double Q5(double q1, double q2, double q3, double q4, double q5, double EL_en, 
                            double t, double dx, double dy, double dz, double AA, double kor)
    {
        double dEL_en;
        double tr_Q2 = Analysis.Half_trQ_square(q1, q2, q3, q4, q5);

        dEL_en = -t / 6.0 - q1 - q2 - (tr_Q2 + 2.0 * q5 * q5) / 2.0;
        dEL_en = -2.0 / (dx * dx) - 2.0 / (dy * dy) - 2.0 / (dz * dz) + dEL_en * AA;

        return q5 - kor * EL_en / dEL_en;
    }

}

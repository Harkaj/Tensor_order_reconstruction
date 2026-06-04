using System;
using System.Xml.Serialization;

namespace Class_library;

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

    public static double Quadratic(double q1, double q2, double q3, double q4, double q5, double q)
    {
        double tr_Q2 = Analysis.Half_trQ_square(q1, q2, q3, q4, q5);
        return q * (- 1.0 + 2.0 * tr_Q2);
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

    public static double Equal_constants_z(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int i, int j, int k, int Nz, double dz)
    {
        double dq1, dq2, dq3, dq4, dq5;

        Analysis.Periodic_conditions(Nz, k, out int km, out int kp);

        dq1 = Calculus.D(Q1[i, j, k], Q1[i, j, kp], dz / 2.0);
        dq2 = Calculus.D(Q2[i, j, k], Q2[i, j, kp], dz / 2.0);
        dq3 = Calculus.D(Q3[i, j, k], Q3[i, j, kp], dz / 2.0);
        dq4 = Calculus.D(Q4[i, j, k], Q4[i, j, kp], dz / 2.0);
        dq5 = Calculus.D(Q5[i, j, k], Q5[i, j, kp], dz / 2.0);

        return 3.0 * dq1 * dq1 + dq2 * dq2 + dq3 * dq3 + dq4 * dq4 + dq5 * dq5;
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

    public static double Q1_chiral(double[,,] Q4, double[,,] Q5, int Nx, int Ny, double C, double a, int i, int j, int k, double dx, double dy)
    {
        double q4_dy, q5_dx;

        Analysis.Periodic_conditions(Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(Ny, j, out int jm, out int jp);

        q4_dy = Calculus.D(Q4[i, jm, k], Q4[i, jp, k], dy);
        q5_dx = Calculus.D(Q5[im, j, k], Q5[ip, j, k], dx);

        return C * a * 6.0 * (q4_dy - q5_dx);
    }
    public static double Q2_chiral(double[,,] Q3, double[,,] Q4, double[,,] Q5, int Nx, int Ny, int Nz, double C, double a, int i, int j, int k, double dx, double dy, double dz)
    {
        double q3_dz, q4_dy, q5_dx;

        Analysis.Periodic_conditions(Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(Ny, j, out int jm, out int jp);
        Analysis.Periodic_conditions(Nz, k, out int km, out int kp);

        q3_dz = Calculus.D(Q3[i, j, km], Q3[i, j, kp], dz);
        q4_dy = Calculus.D(Q4[i, jm, k], Q4[i, jp, k], dy);
        q5_dx = Calculus.D(Q5[im, j, k], Q5[ip, j, k], dx);

        return C * a * 2.0 * (- 2.0 * q3_dz + q4_dy + q5_dx);
    }
    public static double Q3_chiral(double[,,] Q2, double[,,] Q4, double[,,] Q5, int Nx, int Ny, int Nz, double C, double a, int i, int j, int k, double dx, double dy, double dz)
    {
        double q2_dz, q4_dx, q5_dy;

        Analysis.Periodic_conditions(Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(Ny, j, out int jm, out int jp);
        Analysis.Periodic_conditions(Nz, k, out int km, out int kp);

        q2_dz = Calculus.D(Q2[i, j, km], Q2[i, j, kp], dz);
        q4_dx = Calculus.D(Q4[im, j, k], Q4[ip, j, k], dx);
        q5_dy = Calculus.D(Q5[i, jm, k], Q5[i, jp, k], dy);

        return C * a * 2.0 * (2.0 * q2_dz - q4_dx + q5_dy);
    }
    public static double Q4_chiral(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q5, int Nx, int Ny, int Nz, double C, double a, int i, int j, int k, double dx, double dy, double dz)
    {
        double q1_dy, q2_dy, q3_dx, q5_dz;

        Analysis.Periodic_conditions(Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(Ny, j, out int jm, out int jp);
        Analysis.Periodic_conditions(Nz, k, out int km, out int kp);

        q1_dy = Calculus.D(Q1[i, jm, k], Q1[i, jp, k], dy);
        q2_dy = Calculus.D(Q2[i, jm, k], Q2[i, jp, k], dy);
        q3_dx = Calculus.D(Q3[im, j, k], Q3[ip, j, k], dx);
        q5_dz = Calculus.D(Q5[i, j, km], Q5[i, j, kp], dz);

        return C * a * 2.0 * (- 3.0 * q1_dy - q2_dy + q3_dx - q5_dz);
    }
    public static double Q5_chiral(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, int Nx, int Ny, int Nz, double C, double a, int i, int j, int k, double dx, double dy, double dz)
    {
        double q1_dx, q2_dx, q3_dy, q4_dz;

        Analysis.Periodic_conditions(Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(Ny, j, out int jm, out int jp);
        Analysis.Periodic_conditions(Nz, k, out int km, out int kp);

        q1_dx = Calculus.D(Q1[im, j, k], Q1[ip, j, k], dx);
        q2_dx = Calculus.D(Q2[im, j, k], Q2[ip, j, k], dx);
        q3_dy = Calculus.D(Q3[i, jm, k], Q3[i, jp, k], dy);
        q4_dz = Calculus.D(Q4[i, j, km], Q4[i, j, kp], dz);

        return C * a * 2.0 * (3.0 * q1_dx - q2_dx - q3_dy + q4_dz);
    }

    public static double Q2_chiral(double[,,] Q4, double[,,] Q5, int Nx, int Ny, double C, double a, int i, int j, int k, double dx, double dy)
    {
        double q4_dy, q5_dx;

        Analysis.Periodic_conditions(Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(Ny, j, out int jm, out int jp);

        q4_dy = Calculus.D(Q4[i, jm, k], Q4[i, jp, k], dy);
        q5_dx = Calculus.D(Q5[im, j, k], Q5[ip, j, k], dx);

        return C * a * 2.0 * (q4_dy + q5_dx);
    }
    public static double Q3_chiral(double[,,] Q4, double[,,] Q5, int Nx, int Ny, double C, double a, int i, int j, int k, double dx, double dy)
    {
        double q4_dx, q5_dy;

        Analysis.Periodic_conditions(Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(Ny, j, out int jm, out int jp);

        q4_dx = Calculus.D(Q4[im, j, k], Q4[ip, j, k], dx);
        q5_dy = Calculus.D(Q5[i, jm, k], Q5[i, jp, k], dy);

        return C * a * 2.0 * (- q4_dx + q5_dy);
    }
    public static double Q4_chiral(double[,,] Q1, double[,,] Q2, double[,,] Q3, int Nx, int Ny, double C, double a, int i, int j, int k, double dx, double dy)
    {
        double q1_dy, q2_dy, q3_dx;

        Analysis.Periodic_conditions(Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(Ny, j, out int jm, out int jp);

        q1_dy = Calculus.D(Q1[i, jm, k], Q1[i, jp, k], dy);
        q2_dy = Calculus.D(Q2[i, jm, k], Q2[i, jp, k], dy);
        q3_dx = Calculus.D(Q3[im, j, k], Q3[ip, j, k], dx);

        return C * a * 2.0 * (- 3.0 * q1_dy - q2_dy + q3_dx);
    }
    public static double Q5_chiral(double[,,] Q1, double[,,] Q2, double[,,] Q3, int Nx, int Ny, double C, double a, int i, int j, int k, double dx, double dy)
    {
        double q1_dx, q2_dx, q3_dy;

        Analysis.Periodic_conditions(Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(Ny, j, out int jm, out int jp);

        q1_dx = Calculus.D(Q1[im, j, k], Q1[ip, j, k], dx);
        q2_dx = Calculus.D(Q2[im, j, k], Q2[ip, j, k], dx);
        q3_dy = Calculus.D(Q3[i, jm, k], Q3[i, jp, k], dy);

        return C * a * 2.0 * (2.0 * q1_dx - q2_dx + q3_dy);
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
                                        double[,,] Q1_n, double[,,] Q2_n, double[,,] Q3_n, double[,,] Q4_n, double[,,] Q5_n, int i, int j, int k, int Nx, int Ny, int Nz)
    {
        int i_n = i, j_n = j, k_n = k;
        if (i == 0) { i_n = 1; }
        if (i == Nx - 1) { i_n = Nx - 2; }

        if (j == 0) { j_n = 1; }
        if (j == Ny - 1) { j_n = Ny - 2; }

        if (k == 0) { k_n = 1; }
        if (k == Nz - 1) { k_n = Nz - 2; }

        Q1_n[i, j, k] = Q1[i_n, j_n, k_n];
        Q2_n[i, j, k] = Q2[i_n, j_n, k_n];
        Q3_n[i, j, k] = Q3[i_n, j_n, k_n];
        Q4_n[i, j, k] = Q4[i_n, j_n, k_n];
        Q5_n[i, j, k] = Q5[i_n, j_n, k_n];
    }

    public static void Boundary_term_free(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int i, int j, int k, int Nx, int Ny, int Nz)
    {
        int i_n = i, j_n = j, k_n = k;
        if (i == 0) { i_n = 1; }
        if (i == Nx - 1) { i_n = Nx - 2; }

        if (j == 0) { j_n = 1; }
        if (j == Ny - 1) { j_n = Ny - 2; }

        if (k == 0) { k_n = 1; }
        if (k == Nz - 1) { k_n = Nz - 2; }

        Q1[i, j, k] = Q1[i_n, j_n, k_n];
        Q2[i, j, k] = Q2[i_n, j_n, k_n];
        Q3[i, j, k] = Q3[i_n, j_n, k_n];
        Q4[i, j, k] = Q4[i_n, j_n, k_n];
        Q5[i, j, k] = Q5[i_n, j_n, k_n];
    }
    public static void Boundary_term_free(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int i, int j, int k, int Nx, int Ny)
    {
        int i_n = i, j_n = j, k_n = k;
        if (i == 0) { i_n = 1; }
        if (i == Nx - 1) { i_n = Nx - 2; }

        if (j == 0) { j_n = 1; }
        if (j == Ny - 1) { j_n = Ny - 2; }

        Q1[i, j, k] = Q1[i_n, j_n, k];
        Q2[i, j, k] = Q2[i_n, j_n, k];
        Q3[i, j, k] = Q3[i_n, j_n, k];
        Q4[i, j, k] = Q4[i_n, j_n, k];
        Q5[i, j, k] = Q5[i_n, j_n, k];
    }

    public static void Surface_term_strong(double[,,] Q1_i, double[,,] Q2_i, double[,,] Q3_i, double[,,] Q4_i, double[,,] Q5_i, 
                                        double[,,] Q1_n, double[,,] Q2_n, double[,,] Q3_n, double[,,] Q4_n, double[,,] Q5_n, int i, int j, int k)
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

    public static void Surface_term_planar_degenerate_old(double[,,] Q2, double[,,] Q3, double[,,] Q2_n, double[,,] Q3_n, double[,,] Q2_i, double[,,] Q3_i, int i, int j, int k, double t)
    {
        double dvafi = Math.Atan2(Q3[i, j, k], Q2[i, j, k]);
        double tt = 1.0 + Math.Sqrt(1.0 - t);

        Q2_n[i, j, k] = tt * Math.Cos(dvafi) / 2.0;
        Q3_n[i, j, k] = tt * Math.Sin(dvafi) / 2.0;

        Q2_i[i, j, k] = Q2_n[i, j, k];
        Q3_i[i, j, k] = Q3_n[i, j, k];
    }

}

public static class Coupling
{
    public static double Q(double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5, double[,,] L, int i, int j, int k, 
                                int Nx, int Ny, double dx, double dy, double q, double k_c, double k_e, double xi, double xi_0)
    {
        double f_cc, f_cb, d_x, d_y, tr_Q2;

        Analysis.Periodic_conditions(Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(Ny, j, out int jm, out int jp);

        d_x = Calculus.D(L[im, j, k], L[ip, j, k], dx);
        d_y = Calculus.D(L[i, jm, k], L[i, jp, k], dy);
        f_cb = 0.0; //k_e * (d_x + d_y);

        tr_Q2 = Analysis.TrQ_square(L1[i, j, k], L2[i, j, k], L3[i, j, k], L4[i, j, k], L5[i, j, k]);
        f_cc = 2.0 * k_c * q * tr_Q2 * xi / xi_0;

        return f_cb + f_cc;
    }

    public static double Q1(double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5, int i, int j, int k, double k_c, double xi, double xi_0)
    {
        double f_cb;
        //double[] dL_x, dL_y, dL_z;
        
        f_cb = - 6.0 * L1[i, j, k] * L1[i, j, k] + 2.0 * L2[i, j, k] * L2[i, j, k] + 2.0 * L3[i, j, k] * L3 [i, j, k]- L4[i, j, k] * L4[i, j, k] - L5[i, j, k] * L5[i, j, k];
        /*
        dL_x = DQ_x(L1, L2, L3, L4, L5, i, j, k, Nx, dx);
        dL_y = DQ_y(L1, L2, L3, L4, L5, i, j, k, Ny, dy);
        dL_z = DQ_z(L1, L2, L3, L4, L5, i, j, k, 2, dz);

        Analysis.Periodic_conditions(Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(Ny, j, out int jm, out int jp);
        Analysis.Periodic_conditions(2, k, out int km, out int kp);

        dq1_x = Calculus.D2(Q1[im, j, k], Q1[i, j, k], Q1[ip, j, k], dx);
        dq1_y = Calculus.D2(Q1[i, jm, k], Q1[i, j, k], Q1[i, jp, k], dy);
        dq1_z = Calculus.D2(Q1[i, j, k], Q1[i, j, k], Q1[i, j, kp], dz / 2.0);

        f_cc = dq1_x * (2.0 * L1[i, j, k] + 2.0 * L2[i, j, k] + L3[i, j, k] + L4[i, j, k]) + dq1_y * (2.0 * L1[i, j, k] - 2.0 * L2[i, j, k] + L3[i, j, k] + L5[i, j, k]) + dq1_z * (- 4.0 * L1[i, j, k] + L4[i, j, k] + L5[i, j, k]);
        f_cc += Q1[i, j, k] * (2.0 * dL_x[0] + 2.0 * dL_x[1] + dL_x[2] + dL_x[3]) + dq1_y * (2.0 * dL_y[0] - 2.0 * dL_y[1] + dL_y[2] + dL_y[4]) + dq1_z * (- 4.0 * dL_z[0] + dL_z[3] + dL_z[4]);
        */
        return k_c * f_cb * xi / xi_0;
    }
    public static double Q2(double[,,] L1, double[,,] L2, double[,,] L4, double[,,] L5, int i, int j, int k, double k_c, double xi, double xi_0)
    {
        double f_cb;
        
        f_cb = 4.0 * L1[i, j, k] * L2[i, j, k] + L4[i, j, k] * L4[i, j, k] - L5[i, j, k] * L5[i, j, k];
        return k_c * f_cb * xi / xi_0;
    }
    public static double Q3(double[,,] L1, double[,,] L3, double[,,] L4, double[,,] L5, int i, int j, int k, double k_c, double xi, double xi_0)
    {
        double f_cb;
        
        f_cb = 2.0 * (2.0 * L1[i, j, k] * L3[i, j, k] + L4[i, j, k] * L5[i, j, k]);
        return k_c * f_cb * xi / xi_0;
    }
    public static double Q4(double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5, int i, int j, int k, double k_c, double xi, double xi_0)
    {
        double f_cb;

        f_cb = 2.0 * (- L1[i, j, k] * L4[i, j, k] + L2[i, j, k] * L4[i, j, k] + L3[i, j, k] * L5[i, j, k]);
        return k_c * f_cb * xi / xi_0;
    }
    public static double Q5(double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5, int i, int j, int k, double k_c, double xi, double xi_0)
    {
        double f_cb;

        f_cb = 2.0 * (- L1[i, j, k] * L5[i, j, k] - L2[i, j, k] * L5[i, j, k] + L3[i, j, k] * L4[i, j, k]);
        return k_c * f_cb * xi / xi_0;
    }


    public static double L1(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, double l1, double l2, double l3, double l4, double l5,
                            int i, int j, int k, int Nx, int Ny, double dx, double dy, double dz, double k_c, double k_e, double xi, double xi_0)
    {
        double f_cc, f_cb, dQ_sq1, dQ_sq2, dQ_sq3;
        double[] dQ_x, dQ_y, dQ_z;
        
        dQ_x = DQ_x(Q1, Q2, Q3, Q4, Q5, i, j, k, Nx, dx);
        dQ_y = DQ_y(Q1, Q2, Q3, Q4, Q5, i, j, k, Ny, dy);
        dQ_z = DQ_z(Q1, Q2, Q3, Q4, Q5, i, j, k, 2, dz);

        dQ_sq1 = DQ_product(dQ_x, dQ_x);
        dQ_sq2 = DQ_product(dQ_y, dQ_y);
        dQ_sq3 = DQ_product(dQ_z, dQ_z);
        f_cb = dQ_sq1 + dQ_sq2 - 2.0 * dQ_sq3;

        f_cc = 12.0 * Q1[i, j, k] * l1 + 4.0 * Q2[i, j, k] * l2 + 4.0 * Q3[i, j, k] * l3 - 2.0 * Q4[i, j, k] * l4 - 2.0 * Q5[i, j, k] * l5; 

        return k_e * f_cb + k_c * f_cc * xi / xi_0;
    }
    public static double L2(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, double l1, double l2, double l4, double l5,
                            int i, int j, int k, int Nx, int Ny, double dx, double dy, double k_c, double k_e, double xi, double xi_0)
    {
        double f_cc, f_cb, dQ_sq1, dQ_sq2;
        double[] dQ_x, dQ_y;
        
        dQ_x = DQ_x(Q1, Q2, Q3, Q4, Q5, i, j, k, Nx, dx);
        dQ_y = DQ_y(Q1, Q2, Q3, Q4, Q5, i, j, k, Ny, dy);

        dQ_sq1 = DQ_product(dQ_x, dQ_x);
        dQ_sq2 = DQ_product(dQ_y, dQ_y);
        f_cb = dQ_sq1 - dQ_sq2;

        f_cc = 4.0 * Q1[i, j, k] * l2 + 4.0 * Q2[i, j, k] * l1 + 2.0 * Q4[i, j, k] * l4 - 2.0 * Q5[i, j, k] * l5;

        return k_e * f_cb + k_c * f_cc * xi / xi_0;
    }
    public static double L3(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, double l1, double l3, double l4, double l5,
                            int i, int j, int k, int Nx, int Ny, double dx, double dy, double k_c, double k_e, double xi, double xi_0)
    {
        double f_cc, f_cb, dQ_sq;
        double[] dQ_x, dQ_y;
        
        dQ_x = DQ_x(Q1, Q2, Q3, Q4, Q5, i, j, k, Nx, dx);
        dQ_y = DQ_y(Q1, Q2, Q3, Q4, Q5, i, j, k, Ny, dy);

        dQ_sq = DQ_product(dQ_x, dQ_y);
        f_cb = 2.0 * dQ_sq;

        f_cc = 4.0 * Q1[i, j, k] * l3 + 4.0 * Q3[i, j, k] * l1 + 2.0 * Q4[i, j, k] * l5 - 2.0 * Q5[i, j, k] * l4;

        return k_e * f_cb + k_c * f_cc * xi / xi_0;
    }
    public static double L4(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, double l1, double l2, double l3, double l4, double l5,
                            int i, int j, int k, int Nx, double dx, double dz, double k_c, double k_e, double xi, double xi_0)
    {
        double f_cc, f_cb, dQ_sq;
        double[] dQ_x, dQ_z;
        
        dQ_x = DQ_x(Q1, Q2, Q3, Q4, Q5, i, j, k, Nx, dx);
        dQ_z = DQ_z(Q1, Q2, Q3, Q4, Q5, i, j, k, 2, dz);

        dQ_sq = DQ_product(dQ_x, dQ_z);
        f_cb = 2.0 * dQ_sq;
       
        f_cc = - 2.0 * Q1[i, j, k] * l4 + 2.0 * Q2[i, j, k] * l4 + 2.0 * Q3[i, j, k] * l5 + 2.0 * Q4[i, j, k] * (l2 - l1) - 2.0 * Q5[i, j, k] * l3;

        return k_e * f_cb + k_c * f_cc * xi / xi_0;
    }
    public static double L5(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, double l1, double l2, double l3, double l4, double l5,
                            int i, int j, int k, int Ny, double dy, double dz, double k_c, double k_e, double xi, double xi_0)
    {
        double f_cc, f_cb, dQ_sq;
        double[] dQ_y, dQ_z;
        
        dQ_y = DQ_y(Q1, Q2, Q3, Q4, Q5, i, j, k, Ny, dy);
        dQ_z = DQ_z(Q1, Q2, Q3, Q4, Q5, i, j, k, 2, dz);

        dQ_sq = DQ_product(dQ_y, dQ_z);
        f_cb = 2.0 * dQ_sq;
       
        f_cc = - 2.0 * Q1[i, j, k] * l5 - 2.0 * Q2[i, j, k] * l5 + 2.0 * Q3[i, j, k] * l4 + 2.0 * Q4[i, j, k] * l3 - 2.0 * Q5[i, j, k] * (l2 + l1) ;

        return k_e * f_cb + k_c * f_cc * xi / xi_0;
    }
    
    public static double[] DQ_x(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int i, int j, int k, int Nx, double dx)
    {
        double[] dq = new double[5];

        Analysis.Periodic_conditions(Nx, i, out int im, out int ip);

        dq[0] = Calculus.D(Q1[im, j, k], Q1[ip, j, k], dx);
        dq[1] = Calculus.D(Q2[im, j, k], Q2[ip, j, k], dx);
        dq[2] = Calculus.D(Q3[im, j, k], Q3[ip, j, k], dx);
        dq[3] = Calculus.D(Q4[im, j, k], Q4[ip, j, k], dx);
        dq[4] = Calculus.D(Q5[im, j, k], Q5[ip, j, k], dx);

        return dq; 
    }
    public static double[] DQ_y(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int i, int j, int k, int Ny, double dy)
    {
        double[] dq = new double[5];

        Analysis.Periodic_conditions(Ny, j, out int jm, out int jp);

        dq[0] = Calculus.D(Q1[i, jm, k], Q1[i, jp, k], dy);
        dq[1] = Calculus.D(Q2[i, jm, k], Q2[i, jp, k], dy);
        dq[2] = Calculus.D(Q3[i, jm, k], Q3[i, jp, k], dy);
        dq[3] = Calculus.D(Q4[i, jm, k], Q4[i, jp, k], dy);
        dq[4] = Calculus.D(Q5[i, jm, k], Q5[i, jp, k], dy);

        return dq;
    }
    public static double[] DQ_z(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int i, int j, int k, int Nz, double dz)
    {
        double[] dq = new double[5];

        Analysis.Periodic_conditions(Nz, k, out int km, out int kp);

        dq[0] = Calculus.D(Q1[i, j, k], Q1[i, j, kp], dz / 2.0);
        dq[1] = Calculus.D(Q2[i, j, k], Q2[i, j, kp], dz / 2.0);
        dq[2] = Calculus.D(Q3[i, j, k], Q3[i, j, kp], dz / 2.0);
        dq[3] = Calculus.D(Q4[i, j, k], Q4[i, j, kp], dz / 2.0);
        dq[4] = Calculus.D(Q5[i, j, k], Q5[i, j, kp], dz / 2.0);

        return dq;
    }
    public static double DQ_product(double[] dq_1, double[] dq_2)
    {
        return 3.0 * dq_1[0] * dq_2[0] + dq_1[1] * dq_2[1] + dq_1[2] * dq_2[2] + dq_1[3] * dq_2[3] + dq_1[4] * dq_2[4];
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

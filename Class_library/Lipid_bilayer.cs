using System;

namespace Class_library;

public class Lipid_bilayer : Q_tensor
{
    private readonly double _rho;
    public double[,] L1, L2, L3, L4, L5, L1_n, L2_n, L3_n, L4_n, L5_n;
    public double[,] C1, C2, C1_n, C2_n;

    public double rho { get { return this._rho; } }

    public Lipid_bilayer(int Nx, int Ny, int Nz, Parameters P) : base(Nx, Ny, Nz, P)
    {
        L1 = new double[_Nx, _Ny];
        L2 = new double[_Nx, _Ny];
        L3 = new double[_Nx, _Ny];
        L4 = new double[_Nx, _Ny];
        L5 = new double[_Nx, _Ny];

        L1_n = new double[_Nx, _Ny];
        L2_n = new double[_Nx, _Ny];
        L3_n = new double[_Nx, _Ny];
        L4_n = new double[_Nx, _Ny];
        L5_n = new double[_Nx, _Ny];

        C1 = new double[_Nx, _Ny];
        C2 = new double[_Nx, _Ny];
        C1_n = new double[_Nx, _Ny];
        C2_n = new double[_Nx, _Ny];
    }

    public Lipid_bilayer(Lipid_bilayer L) : base(L)
    {
        L1 = new double[_Nx, _Ny];
        L2 = new double[_Nx, _Ny];
        L3 = new double[_Nx, _Ny];
        L4 = new double[_Nx, _Ny];
        L5 = new double[_Nx, _Ny];

        L1_n = new double[_Nx, _Ny];
        L2_n = new double[_Nx, _Ny];
        L3_n = new double[_Nx, _Ny];
        L4_n = new double[_Nx, _Ny];
        L5_n = new double[_Nx, _Ny];

        C1 = new double[_Nx, _Ny];
        C2 = new double[_Nx, _Ny];
        C1_n = new double[_Nx, _Ny];
        C2_n = new double[_Nx, _Ny];
    }

    public Lipid_bilayer(string file, string file_params, bool new_Q) : base(file, file_params)
    {
        L1 = new double[_Nx, _Ny];
        L2 = new double[_Nx, _Ny];
        L3 = new double[_Nx, _Ny];
        L4 = new double[_Nx, _Ny];
        L5 = new double[_Nx, _Ny];

        L1_n = new double[_Nx, _Ny];
        L2_n = new double[_Nx, _Ny];
        L3_n = new double[_Nx, _Ny];
        L4_n = new double[_Nx, _Ny];
        L5_n = new double[_Nx, _Ny];

        C1 = new double[_Nx, _Ny];
        C2 = new double[_Nx, _Ny];
        C1_n = new double[_Nx, _Ny];
        C2_n = new double[_Nx, _Ny];

        if (new_Q)
        {
            IO_functions.Fill_3D_Q_tensor(file, _Nx, _Ny, _Nz, Q_type, Q1, Q2, Q3, Q4, Q5);
        }
        else
        {
            L_values_initialize();
        }
    }

    private void L_values_initialize()
    {
        double theta = 0.0, phi = 0.0;

        for (int i = 0; i < this.Nx; i++)
        {
            for (int j = 0; j < this.Ny; j++)
            {
                #region Assigning Q values
                    
                Q1[i, j, 0] = _P.tt * (1.0 / 6.0 - (Math.Cos(theta) * Math.Cos(theta)) / 2.0);
                Q2[i, j, 0] = _P.tt * (Math.Sin(theta) * Math.Sin(theta) * Math.Cos(2.0 * phi)) / 2.0;
                Q3[i, j, 0] = _P.tt * (Math.Sin(theta) * Math.Sin(theta) * Math.Sin(2.0 * phi)) / 2.0;
                Q4[i, j, 0] = _P.tt * (Math.Sin(2.0 * theta) * Math.Cos(phi)) / 2.0;
                Q5[i, j, 0] = _P.tt * (Math.Sin(2.0 * theta) * Math.Sin(phi)) / 2.0;

                Q1_n[i, j, 0] = Q1[i, j, 0];
                Q2_n[i, j, 0] = Q2[i, j, 0];
                Q3_n[i, j, 0] = Q3[i, j, 0];
                Q4_n[i, j, 0] = Q4[i, j, 0];
                Q5_n[i, j, 0] = Q5[i, j, 0];

                L1[i, j] = Q1[i, j, 0];
                L2[i, j] = Q2[i, j, 0];
                L3[i, j] = Q3[i, j, 0];
                L4[i, j] = Q4[i, j, 0];
                L5[i, j] = Q5[i, j, 0];

                L1_n[i, j] = Q1[i, j, 0];
                L2_n[i, j] = Q2[i, j, 0];
                L3_n[i, j] = Q3[i, j, 0];
                L4_n[i, j] = Q4[i, j, 0];
                L5_n[i, j] = Q5[i, j, 0];

                #endregion
            }
        }
    }

}

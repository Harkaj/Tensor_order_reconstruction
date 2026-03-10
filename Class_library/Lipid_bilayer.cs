using System;

namespace Class_library;

public class Lipid_bilayer : Q_tensor
{
    public double[,,] L1, L2, L3, L4, L5, L1_n, L2_n, L3_n, L4_n, L5_n;
    public double[,,] C1, C2, C1_n, C2_n;

    public Lipid_bilayer(int Nx, int Ny, int Nz, Parameters P) : base(Nx, Ny, Nz, P)
    {
        L1 = new double[_Nx, _Ny, _Nz];
        L2 = new double[_Nx, _Ny, _Nz];
        L3 = new double[_Nx, _Ny, _Nz];
        L4 = new double[_Nx, _Ny, _Nz];
        L5 = new double[_Nx, _Ny, _Nz];

        L1_n = new double[_Nx, _Ny, _Nz];
        L2_n = new double[_Nx, _Ny, _Nz];
        L3_n = new double[_Nx, _Ny, _Nz];
        L4_n = new double[_Nx, _Ny, _Nz];
        L5_n = new double[_Nx, _Ny, _Nz];

        C1 = new double[_Nx, _Ny, _Nz];
        C2 = new double[_Nx, _Ny, _Nz];
        C1_n = new double[_Nx, _Ny, _Nz];
        C2_n = new double[_Nx, _Ny, _Nz];
    }

    public Lipid_bilayer(Lipid_bilayer L) : base(L)
    {
        L1 = new double[_Nx, _Ny, _Nz];
        L2 = new double[_Nx, _Ny, _Nz];
        L3 = new double[_Nx, _Ny, _Nz];
        L4 = new double[_Nx, _Ny, _Nz];
        L5 = new double[_Nx, _Ny, _Nz];

        L1_n = new double[_Nx, _Ny, _Nz];
        L2_n = new double[_Nx, _Ny, _Nz];
        L3_n = new double[_Nx, _Ny, _Nz];
        L4_n = new double[_Nx, _Ny, _Nz];
        L5_n = new double[_Nx, _Ny, _Nz];

        C1 = new double[_Nx, _Ny, _Nz];
        C2 = new double[_Nx, _Ny, _Nz];
        C1_n = new double[_Nx, _Ny, _Nz];
        C2_n = new double[_Nx, _Ny, _Nz];
    }

    public Lipid_bilayer(string file, string file_params, bool new_Q) : base(file, file_params, new_Q)
    {
        L1 = new double[_Nx, _Ny, _Nz];
        L2 = new double[_Nx, _Ny, _Nz];
        L3 = new double[_Nx, _Ny, _Nz];
        L4 = new double[_Nx, _Ny, _Nz];
        L5 = new double[_Nx, _Ny, _Nz];

        L1_n = new double[_Nx, _Ny, _Nz];
        L2_n = new double[_Nx, _Ny, _Nz];
        L3_n = new double[_Nx, _Ny, _Nz];
        L4_n = new double[_Nx, _Ny, _Nz];
        L5_n = new double[_Nx, _Ny, _Nz];

        C1 = new double[_Nx, _Ny, _Nz];
        C2 = new double[_Nx, _Ny, _Nz];
        C1_n = new double[_Nx, _Ny, _Nz];
        C2_n = new double[_Nx, _Ny, _Nz];
    }

}

using System;

namespace Class_library;

public class Lipid_bilayer
{
    private Random r = new Random();
    private readonly int _Nx, _Ny;
    private Parameters _P;

    public double[,,] Q1, Q2, Q3, Q4, Q5, L1, L2, L3, L4, L5;
    public double[,,] Q1_n, Q2_n, Q3_n, Q4_n, Q5_n, L1_n, L2_n, L3_n, L4_n, L5_n;

    #region Class gets
    public int Nx { get { return this._Nx; } }
    public int Ny { get { return this._Ny; } }
    public Parameters P { get { return this._P; } }
    #endregion

    public Lipid_bilayer(int Nx, int Ny, Parameters P)
    {
        this._Nx = Nx;
        this._Ny = Ny;
        this._P = P;

        Q1 = new double[_Nx, _Ny, 2];
        Q2 = new double[_Nx, _Ny, 2];
        Q3 = new double[_Nx, _Ny, 2];
        Q4 = new double[_Nx, _Ny, 2];
        Q5 = new double[_Nx, _Ny, 2];

        L1 = new double[_Nx, _Ny, 2];
        L2 = new double[_Nx, _Ny, 2];
        L3 = new double[_Nx, _Ny, 2];
        L4 = new double[_Nx, _Ny, 2];
        L5 = new double[_Nx, _Ny, 2];

        Q1_n = new double[_Nx, _Ny, 2];
        Q2_n = new double[_Nx, _Ny, 2];
        Q3_n = new double[_Nx, _Ny, 2];
        Q4_n = new double[_Nx, _Ny, 2];
        Q5_n = new double[_Nx, _Ny, 2];

        L1_n = new double[_Nx, _Ny, 2];
        L2_n = new double[_Nx, _Ny, 2];
        L3_n = new double[_Nx, _Ny, 2];
        L4_n = new double[_Nx, _Ny, 2];
        L5_n = new double[_Nx, _Ny, 2];
    }


}

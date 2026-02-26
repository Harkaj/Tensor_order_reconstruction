using System;
using Class_library;

namespace POM_interferometry;

public class Interferometry
{
    #region Class parameters
    private readonly int _Nx, _Ny, _Nz, _I_x, _I_y, _I_z;
    private readonly double _dx, _dy, _dz, _n_o, _n_e, _d, _lambda, _beta0, _beta1, _eps;
    private readonly double _fake, _dz_R, _cos_fo, _sin_fo,_cos_pol0, _sin_pol0, _cos_pol1, _sin_pol1;
    private readonly double[,,,] _n;
    private readonly string[] _datoteka;
    struct Ray { public double Ex_Re, Ex_Im, Ey_Re, Ey_Im; }
    #endregion

    #region Class gets
    public int Nx { get { return this._Nx; } }
    public int Ny { get { return this._Ny; } }
    public int Nz { get { return this._Nz; } }

    public int I_x { get { return this._I_x; } }
    public int I_y { get { return this._I_y; } }
    public int I_z { get { return this._I_z; } }

    public double dx { get { return this._dx; } }
    public double dy { get { return this._dy; } }
    public double dz { get { return this._dz; } }

    public double n_o { get { return this._n_o; } }
    public double n_e { get { return this._n_e; } }
    public double d { get { return this._d; } }
    public double lambda { get { return this._lambda; } }
    public double beta0 { get { return this._beta0; } }
    public double beta1 { get { return this._beta1; } }
    public double dz_R { get { return this._dz_R; } }
    public double eps { get { return this._eps; } }
    
    #endregion

    #region Class constructors

    public Interferometry(string file)
    {
        this._datoteka = File.ReadAllLines(file);
        IO_functions.Determine_size_3D(_datoteka, out _Nx, out _Ny, out _Nz);

        this._n = IO_functions.Fill_array_3D_vector(_datoteka, _Nx, _Ny, _Nz, true);

        this._d = 10000.0;
        this._lambda = 500.0;
        this._n_o = 1.5;
        this._n_e = 1.8;
        this._eps = 0.00001;

        this._beta0 = 0.0;
        this._beta1 = Math.PI / 2.0;

        this._I_x = 4;
        this._I_y = 4;
        this._I_z = 8;

        this._dx = 1.0 / (double)_I_x;
        this._dy = 1.0 / (double)_I_y;
        this._dz = 1.0 / (double)_I_z;

        this._dz_R = _d / (_Nz * _I_z);
        this._fake = 2.0 * Math.PI * _dz_R / _lambda;
        this._cos_fo = Math.Cos(_fake * _n_o);
        this._sin_fo = Math.Sin(_fake * _n_o);

        this._cos_pol0 = Math.Cos(_beta0);
        this._sin_pol0 = Math.Sin(_beta0);
        this._cos_pol1 = Math.Cos(_beta1);
        this._sin_pol1 = Math.Sin(_beta1);
    }
    
    public Interferometry(string file, double d, double lambda, double n_o, double n_e, 
                            double beta0, double beta1, int I_x, int I_y, int I_z, double eps)
    {
        this._datoteka = File.ReadAllLines(file);
        IO_functions.Determine_size_3D(_datoteka, out _Nx, out _Ny, out _Nz);

        this._n = IO_functions.Fill_array_3D_vector(_datoteka, _Nx, _Ny, _Nz, true);

        IO_functions.Parse_POM_parameters(file, out _Nx, out _Ny, out _Nz, out _d, out _lambda, 
                            out _n_o, out _n_e, out _I_x, out _I_y, out _I_z, out _beta0, out _beta1, out _eps);

        this._d = d;
        this._lambda = lambda;
        this._n_o = n_o;
        this._n_e = n_e;
        this._eps = eps;

        this._beta0 = beta0 * Math.PI / 180.0;
        this._beta1 = beta1 * Math.PI / 180.0;

        this._I_x = I_x;
        this._I_y = I_y;
        this._I_z = I_z;

        this._dx = 1.0 / (double)_I_x;
        this._dy = 1.0 / (double)_I_y;
        this._dz = 1.0 / (double)_I_z;

        this._dz_R = _d / (_Nz * _I_z);
        this._fake = 2.0 * Math.PI * _dz_R / _lambda;
        this._cos_fo = Math.Cos(_fake * _n_o);
        this._sin_fo = Math.Sin(_fake * _n_o);

        this._cos_pol0 = Math.Cos(_beta0);
        this._sin_pol0 = Math.Sin(_beta0);
        this._cos_pol1 = Math.Cos(_beta1);
        this._sin_pol1 = Math.Sin(_beta1);
    }

    public Interferometry(string file, int Nx, int Ny, int Nz, double d, double lambda, double n_o, double n_e, 
                            double beta0, double beta1, int I_x, int I_y, int I_z, double eps)
    {
        this._datoteka = File.ReadAllLines(file);

        this._Nx = Nx;
        this._Ny = Ny;
        this._Nz = Nz;

        _n = IO_functions.Fill_array_3D_vector(_datoteka, _Nx, _Ny, _Nz, true);

        this._d = d;
        this._lambda = lambda;
        this._n_o = n_o;
        this._n_e = n_e;
        this._eps = eps;

        this._beta0 = beta0 * Math.PI / 180.0;
        this._beta1 = beta1 * Math.PI / 180.0;

        this._I_x = I_x;
        this._I_y = I_y;
        this._I_z = I_z;

        this._dx = 1.0 / (double)_I_x;
        this._dy = 1.0 / (double)_I_y;
        this._dz = 1.0 / (double)_I_z;

        this._dz_R = _d / (_Nz * _I_z);
        this._fake = 2.0 * Math.PI * _dz_R / _lambda;
        this._cos_fo = Math.Cos(_fake * _n_o);
        this._sin_fo = Math.Sin(_fake * _n_o);

        this._cos_pol0 = Math.Cos(_beta0);
        this._sin_pol0 = Math.Sin(_beta0);
        this._cos_pol1 = Math.Cos(_beta1);
        this._sin_pol1 = Math.Sin(_beta1);
    }
    
    
    public Interferometry(string file, string parameters_file)
    {
        this._datoteka = File.ReadAllLines(file);

        IO_functions.Parse_POM_parameters(parameters_file, out _Nx, out _Ny, out _Nz, out _d, out _lambda, 
                            out _n_o, out _n_e, out _I_x, out _I_y, out _I_z, out _beta0, out _beta1, out _eps);

        this._n = IO_functions.Fill_array_3D_vector(_datoteka, _Nx, _Ny, _Nz, true);

        this._dx = 1.0 / (double)_I_x;
        this._dy = 1.0 / (double)_I_y;
        this._dz = 1.0 / (double)_I_z;

        this._dz_R = _d / (_Nz * _I_z);
        this._fake = 2.0 * Math.PI * _dz_R / _lambda;
        this._cos_fo = Math.Cos(_fake * _n_o);
        this._sin_fo = Math.Sin(_fake * _n_o);

        this._cos_pol0 = Math.Cos(_beta0);
        this._sin_pol0 = Math.Sin(_beta0);
        this._cos_pol1 = Math.Cos(_beta1);
        this._sin_pol1 = Math.Sin(_beta1);
    }

    #endregion

    #region Class functions

    private Ray Jones_matrix_multiplication(Ray E, double[] n)
    {
        #region Setup

        double cos_fe, sin_fe, root, ni, kvoc, P11Re, P11Im, P12Re, P12Im, P22Re, P22Im;
        Ray E_new = new Ray();

        root = _n_o * _n_o * (1.0 - n[2] * n[2]) + _n_e * _n_e * n[2] * n[2];
        ni = _n_o * _n_e / Math.Sqrt(root);
        cos_fe = Math.Cos(_fake * ni);
        sin_fe = Math.Sin(_fake * ni);

        #endregion

        #region Re and Im components of the polarization matrix

        if (Math.Abs(n[2]) > 1.0 - _eps)
        {
            P11Re = _cos_fo;
            P11Im = _sin_fo;
            P22Re = _cos_fo;
            P22Im = _sin_fo;
            P12Re = 0.0;
            P12Im = 0.0;
        }

        else
        {
            kvoc = 1 - n[2] * n[2];
            P11Re = (_cos_fo * n[1] * n[1] + cos_fe * n[0] * n[0]) / kvoc;
            P11Im = (_sin_fo * n[1] * n[1] + sin_fe * n[0] * n[0]) / kvoc;

            P22Re = (_cos_fo * n[0] * n[0] + cos_fe * n[1] * n[1]) / kvoc;
            P22Im = (_sin_fo * n[0] * n[0] + sin_fe * n[1] * n[1]) / kvoc;

            P12Re = (cos_fe - _cos_fo) * n[0] * n[1] / kvoc;
            P12Im = (sin_fe - _sin_fo) * n[0] * n[1] / kvoc;
        }

        #endregion

        #region Re and Im components of the polarization vector

        E_new.Ex_Re = P11Re * E.Ex_Re - P11Im * E.Ex_Im + P12Re * E.Ey_Re - P12Im * E.Ey_Im;
        E_new.Ex_Im = P11Re * E.Ex_Im + P11Im * E.Ex_Re + P12Re * E.Ey_Im + P12Im * E.Ey_Re;

        E_new.Ey_Re = P12Re * E.Ex_Re - P12Im * E.Ex_Im + P22Re * E.Ey_Re - P22Im * E.Ey_Im;
        E_new.Ey_Im = P12Re * E.Ex_Im + P12Im * E.Ex_Re + P22Re * E.Ey_Im + P22Im * E.Ey_Re;

        #endregion

        return E_new;
    }

    private double Jones_matrix_single_beam(int x, int y, double dx, double dy)
    {
        double Re, Im;
        double[] n = new double[3];
        Ray E = new Ray();

        E.Ex_Re = _cos_pol0;
        E.Ey_Re = _sin_pol0;
        E.Ex_Im = 0.0;
        E.Ey_Im = 0.0;

        for (int k = 0; k < _Nz - 1; k++)
        {
            for (double dk = 0.0; dk < 1.0; dk += _dz)
            {
                n = Analysis.Interpolation_vector_3D(_n, x, y, k, dx, dy, dk);
                E = Jones_matrix_multiplication(E, n);
            }
        }
        n = Analysis.Interpolation_vector_3D(_n, x, y, _Nz - 2, dx, dy, 1.0);
        E = Jones_matrix_multiplication(E, n);

        Re = (_cos_pol1 * E.Ex_Re + _sin_pol1 * E.Ey_Re);
        Im = (_cos_pol1 * E.Ex_Im + _sin_pol1 * E.Ey_Im);
        
        return Re * Re + Im * Im;
    }

    public double[,] Jones_matrix_all_beams()
    {
        int count_x, count_y;
        double[,] Intensity = new double[_Nx * _I_x, _Ny * _I_y];

        count_x = 0;
        for (int i = 0; i < _Nx - 1; i++)
        {
            for (double di = 0.0; di < 1.0; di += _dx)
            {
                count_y = 0;
                for (int j = 0; j < _Ny - 1; j++)
                {
                    for (double dj = 0.0; dj < 1.0; dj += _dy)
                    {
                        Intensity[count_x,count_y] = Jones_matrix_single_beam(i, j, di, dj);
                        count_y++;
                    }
                }
                Intensity[count_x, count_y + 1] = Jones_matrix_single_beam(i, _Ny - 2, di, 1.0);

                count_x++;
            }
        }
        count_y = 0;
        for (int j = 0; j < _Ny - 1; j++)
        {
            for (double dj = 0.0; dj < 1.0; dj += _dy)
            {
                Intensity[count_x + 1, count_y] = Jones_matrix_single_beam(_Nx - 2, j, 1.0, dj);
                count_y++;
            }
        }
        Intensity[count_x + 1, count_y + 1] = Jones_matrix_single_beam(_Nx - 2, _Ny - 2, 1.0, 1.0);

        return Intensity;
    }
    
    public double[,] Jones_matrix_all_beams_parallel()
    {
        double[,] Intensity = new double[_Nx * _I_x, _Ny * _I_y];

        Parallel.For(0, _Nx - 1, i =>
        {
            for (int di = 0; di < _I_x; di++)
            {
                for (int j = 0; j < _Ny - 1; j++)
                {
                    for (int dj = 0; dj < I_y; dj++)
                    {
                        Intensity[i * _I_x + di, j * _I_y + dj] = Jones_matrix_single_beam(i, j, (double)di * _dx, (double)dj * _dy);
                    }
                }
                Intensity[i * _I_x + di, (_Ny - 1) * _I_y] = Jones_matrix_single_beam(i, _Ny - 2, (double)di, 1.0);
            }
        });
        Parallel.For(0, _Ny - 1, j =>
        {
            for (int dj = 0; dj < _I_y; dj++)
            {
                Intensity[(_Nx - 1) * _I_x, j * _I_y + dj] = Jones_matrix_single_beam(_Nx - 2, j, 1.0, (double)dj * _dy);
            }
        });
        Intensity[(_Nx - 1) * _I_x, (_Ny - 1) * _I_y] = Jones_matrix_single_beam(_Nx - 2, _Ny - 2, 1.0, 1.0);

        return Intensity;
    }
    
    #endregion
}

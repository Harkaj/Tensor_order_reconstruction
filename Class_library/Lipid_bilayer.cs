using System;

namespace Class_library;

public class Lipid_bilayer : Q_tensor
{
    #region Class parameters
    private readonly double _L_over_Q, _L_0, _rho, _rho_p, _xi, _xi_0, _k_c, _k_e;
    public double[,,] L1, L2, L3, L4, L5, L1_n, L2_n, L3_n, L4_n, L5_n;
    public double[,,] C1, C2, C1_n, C2_n, S, S_n;
    public struct Dir2
    {
        public string L, L_n, L_beta, L_S;
    }
    public Dir2 dir2;
    #endregion

    #region Class gets
    public double L_over_Q { get { return this._L_over_Q; } }
    public double L_0 { get { return this._L_0; } }
    public double rho { get { return this._rho; } }
    public double rho_p { get { return this._rho_p; } }
    public double xi { get { return this._xi; } }
    public double xi_0 { get { return this._xi_0; } }
    public double k_c { get { return this._k_c; } }
    public double k_e { get { return this._k_e; } }
    #endregion

    #region Class constructors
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
        
        S = new double[_Nx, _Ny, _Nz];
        S_n = new double[_Nx, _Ny, _Nz];

        this._rho = 8.0;
        this._rho_p = 1.0 + Math.Sqrt(1.0 + _rho);
        this._xi = 1.0;
        this._xi_0 = 1.0;
        this._k_c = 1.0;
        this._k_e = 1.0;

        Output_directories();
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

        S = new double[_Nx, _Ny, _Nz];
        S_n = new double[_Nx, _Ny, _Nz];

        this._rho = 8.0;
        this._rho_p = 1.0 + Math.Sqrt(1.0 + _rho);
        this._xi = 1.0;
        this._xi_0 = 1.0;
        this._k_c = 1.0;
        this._k_e = 1.0;

        Output_directories();
    }

    public Lipid_bilayer(string file_params, string file) : base(file_params, file)
    {
        #region Tensor field arrays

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

        S = new double[_Nx, _Ny, _Nz];
        S_n = new double[_Nx, _Ny, _Nz];

        #endregion

        #region Filling tensor array
        
        IO_functions.Parse_settings(file_params, out bool new_Q, out bool pore, out bool insert, out string sides, out _L_over_Q, out _L_0, out _rho, out _k_c, out _k_e, out _xi, out _xi_0);
        if (new_Q)
        {
            this._rho_p = 1.0 + Math.Sqrt(1.0 + _rho);
            Q_type_setup(sides);
            IO_functions.Parse_insert_settings(file_params, out string insert_type, out string pore_type, out int size1, out int size2, out int c_x, out int c_y, out int c_z, out int N_points);
            if (insert) { Insert_setup(insert_type, size1, size2, c_x, c_y, N_points); }
            double[,] rho_xy = Rho_profile(pore, c_x, c_y, size1, size2, N_points, pore_type);
            Q_type_cleanup();
            L_values_initialize(rho_xy);
        }
        else
        {
            IO_functions.Fill_3D_Q_tensor(file, _Nx, _Ny, _Nz, Q_type, Q1, Q2, Q3, Q4, Q5, L1, L2, L3, L4, L5);
            this.Q1_n = (double[,,])Q1.Clone();
            this.Q2_n = (double[,,])Q2.Clone();
            this.Q3_n = (double[,,])Q3.Clone();
            this.Q4_n = (double[,,])Q4.Clone();
            this.Q5_n = (double[,,])Q5.Clone();
            this.L1_n = (double[,,])L1.Clone();
            this.L2_n = (double[,,])L2.Clone();
            this.L3_n = (double[,,])L3.Clone();
            this.L4_n = (double[,,])L4.Clone();
            this.L5_n = (double[,,])L5.Clone();
        }

        #endregion

        Output_directories();
    }

    #endregion

    #region Class functions

    private void Output_directories()
    {
        dir2.L = "L";
        dir2.L_n = "L_n";
        dir2.L_S = "L_S";
        dir2.L_beta = "L_beta";
    }

    private void Q_type_setup(string sides)
    {
        sides = sides.ToUpper();
        
        for (int i = 0; i < this._Nx; i++)
        {
            for (int j = 0; j < this._Ny; j++)
            {
                for (int k = 0; k < this._Nz; k++)
                {
                    if (i == 0 || i == this._Nx - 1 || j == 0 || j == this._Ny - 1)
                    {
                        switch (sides)
                        {
                            case "FREE":
                                Q_type[i, j, k] = B_FREE;
                                break;
                            case "FROZEN":
                                Q_type[i, j, k] = FROZEN;
                                break;
                            case "PERIODIC":
                                Q_type[i, j, k] = B_PERIODIC;
                                break;
                            default:
                                Q_type[i, j, k] = B_FREE;
                                break;
                        }
                        continue;
                    }
                    Q_type[i, j, k] = LC;  
                }
            } 
        }
    }

    private void Insert_setup(string type, int size1, int size2, int c_x, int c_y, int N_points)
    {
        int r_x, r_y, layer;

        #region Multiple points

        if (type.Contains("POINTS"))
        {
            for (int count = 0; count < N_points; count++)
            {
                r_x = r.Next(1, this._Nx - size1);
                r_y = r.Next(1, this._Ny - size2);
                layer = r.Next(2);

                for (int i = 0; i < size1; i++)
                {
                    for (int j = 0; j < size2; j++)
                    {
                        switch (type)
                        {
                            case "POINTS_RANDOM":
                                Q_type[r_x + i, r_y + j, 0] = FROZEN;
                                Q_type[r_x + i, r_y + j, 1] = FROZEN;
                                break;
                            case "POINTS_HALF_TOP":
                                Q_type[r_x + i, r_y + j, 1] = FROZEN;
                                break;
                            case "POINTS_HALF_BOTTOM":
                                Q_type[r_x + i, r_y + j, 0] = FROZEN;
                                break;
                            case "POINTS_HALF_RANDOM":
                                Q_type[r_x + i, r_y + j, layer] = FROZEN;
                                break;
                        }
                    }
                }
            }
        }

        #endregion

        #region Single point

        else if (type.Contains("POINT"))
        {
            layer = r.Next(2);
            for (int i = 0; i < size1; i++)
            {
                for (int j = 0; j < size2; j++)
                {
                    switch (type)
                    {
                        case "POINT":
                            Q_type[c_x + i, c_y + j, 0] = FROZEN;
                            Q_type[c_x + i, c_y + j, 1] = FROZEN;
                            break;
                        case "POINT_TOP":
                            Q_type[c_x + i, c_y + j, 1] = FROZEN;
                            break;
                        case "POINT_BOTTOM":
                            Q_type[c_x + i, c_y + j, 0] = FROZEN;
                            break;
                        case "POINT_HALF":
                            Q_type[c_x + i, c_y + j, layer] = FROZEN;
                            break;
                        default:
                            Q_type[c_x + i, c_y + j, 0] = FROZEN;
                            Q_type[c_x + i, c_y + j, 1] = FROZEN;
                            break;
                    }
                }
            }
        }

        #endregion
    }

    private void L_values_initialize(double[,] rho_xy)
    {
        bool Q_is_zero;
        double d_protein, rho_local;
        double theta = 0.0, phi = 0.0;

        for (int i = 0; i < this._Nx; i++)
        {
            for (int j = 0; j < this._Ny; j++)
            {
                theta = 0.0; //Math.Sqrt(i * i + j * j) * Math.PI / (_Nx + _Ny);
                phi = Math.Atan2(j + 1, i + 1);
                for (int k = 0; k < this._Nz; k++)
                {
                    switch (this.Q_type[i, j, k] & (LC | B_FREE | B_PERIODIC | FROZEN))
                    {
                        case FROZEN:
                            Q_is_zero = true;
                            break;
                        case LC:
                        default:
                            Q_is_zero = false;
                            break;
                    }

                    if (Q_is_zero)
                    {
                        Q1[i, j, k] = 0.0;
                        Q2[i, j, k] = 0.0;
                        Q3[i, j, k] = 0.0;
                        Q4[i, j, k] = 0.0;
                        Q5[i, j, k] = 0.0;

                        d_protein = 0.8;//r.NextDouble();

                        L1[i, j, k] = d_protein * P.tt * (1.0 / 6.0 - (Math.Cos(theta) * Math.Cos(theta)) / 2.0);
                        L2[i, j, k] = d_protein * P.tt * (Math.Sin(theta) * Math.Sin(theta) * Math.Cos(2.0 * phi)) / 2.0;
                        L3[i, j, k] = d_protein * P.tt * (Math.Sin(theta) * Math.Sin(theta) * Math.Sin(2.0 * phi)) / 2.0;
                        L4[i, j, k] = d_protein * P.tt * (Math.Sin(2.0 * theta) * Math.Cos(phi)) / 2.0;
                        L5[i, j, k] = d_protein * P.tt * (Math.Sin(2.0 * theta) * Math.Sin(phi)) / 2.0;
                    }
                    else
                    {
                        rho_local = rho_xy[i, j] * _rho_p;
                        Q1[i, j, k] = rho_local * (1.0 / 6.0 - (Math.Cos(theta) * Math.Cos(theta)) / 2.0);
                        Q2[i, j, k] = rho_local * (Math.Sin(theta) * Math.Sin(theta) * Math.Cos(2.0 * phi)) / 2.0;
                        Q3[i, j, k] = rho_local * (Math.Sin(theta) * Math.Sin(theta) * Math.Sin(2.0 * phi)) / 2.0;
                        Q4[i, j, k] = rho_local * (Math.Sin(2.0 * theta) * Math.Cos(phi)) / 2.0;
                        Q5[i, j, k] = rho_local * (Math.Sin(2.0 * theta) * Math.Sin(phi)) / 2.0;

                        L1[i, j, k] = 0.0;
                        L2[i, j, k] = 0.0;
                        L3[i, j, k] = 0.0;
                        L4[i, j, k] = 0.0;
                        L5[i, j, k] = 0.0;
                    }
                    
                    Q1_n[i, j, k] = Q1[i, j, k];
                    Q2_n[i, j, k] = Q2[i, j, k];
                    Q3_n[i, j, k] = Q3[i, j, k];
                    Q4_n[i, j, k] = Q4[i, j, k];
                    Q5_n[i, j, k] = Q5[i, j, k];

                    L1_n[i, j, k] = L1[i, j, k];
                    L2_n[i, j, k] = L2[i, j, k];
                    L3_n[i, j, k] = L3[i, j, k];
                    L4_n[i, j, k] = L4[i, j, k];
                    L5_n[i, j, k] = L5[i, j, k];
                }
            }
        }
    }

    public double[,] Rho_profile(bool pore, int c_x, int c_y, int size1, int size2, int N_points, string profile)
    {
        double distance;
        double[,] result = new double[this._Nx, this._Ny];

        int[,] pores = new int[N_points, 2];
        for (int i = 0; i < N_points; i++)
        {
            pores[i, 0] = r.Next(5, Nx - 5);
            pores[i, 1] = r.Next(5, Ny - 5);
        }

        for (int i = 0; i < this._Nx; i++)
        {
            for (int j = 0; j < this._Ny; j++)
            {
                for (int k = 0; k < this._Nz; k++)
                {
                    switch (profile)
                    {
                        case "PORE":
                            distance = (i - c_x) * (i - c_x) + (j - c_y) * (j - c_y);
                            result[i, j] = 1.0 - Math.Exp(-(double)distance / (double)(size1 * size2));
                            break;
                        case "PORES":
                            result[i, j] = 1.0;
                            for (int i_pore = 0; i_pore < N_points; i_pore++)
                            {
                                distance = (i - pores[i_pore, 0]) * (i - pores[i_pore, 0]) + (j - pores[i_pore, 1]) * (j - pores[i_pore, 1]);
                                result[i, j] -= Math.Exp(-(double)distance / (double)(size1 * size2));
                            }
                            break;
                        default:
                            result[i, j] = 1.0;
                            break;
                    }
                }
            }
        }
        return result;
    }

    #endregion
}

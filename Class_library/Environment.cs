using System;

namespace Class_library;

public class Q_tensor
{
    public const int LC = 1,
                     B_FREE = 2,
                     B_PERIODIC = 4,
                     I_DEGENERATE = 8,
                     I_PLANAR = 16,
                     I_HOMEOTROPIC = 32,
                     FROZEN = 64;

    
    #region Class parameters and field arrays
    protected Parameters _P;
    protected Random r = new Random();
    protected readonly int _Nx, _Ny, _Nz;
    private double _phi0_upper, _phi0_lower, _phi0_bulk;

    public double[,,] Q1, Q2, Q3, Q4, Q5;
    public double[,,] Q1_n, Q2_n, Q3_n, Q4_n, Q5_n;
    public double[,,] Q1_i, Q2_i, Q3_i, Q4_i, Q5_i;
    public double[,,,] n_surface, E, B;
    public int[,,] Q_type;
    public struct Surface_defect
    {
        public int d_x, d_y;
        public double d_m;
    }
    public struct Dir
    {
        public string Q, n, beta, S;
    }
    public Dir dir;
    #endregion

    #region Class gets
    public int Nx { get { return this._Nx; } }
    public int Ny { get { return this._Ny; } }
    public int Nz { get { return this._Nz; } }
    public Parameters P { get { return this._P; } }
    #endregion

    #region Class gets and sets
    public double phi0_upper { get { return this._phi0_upper; } set { this._phi0_upper = value; } }
    public double phi0_lower { get { return this._phi0_lower; } set { this._phi0_lower = value; } }
    public double phi0_bulk { get { return this._phi0_bulk; } set { this._phi0_bulk = value; } }
    #endregion

    #region Class constructors
    
    public Q_tensor(int Nx, int Ny, int Nz, Parameters P)
    {
        this._Nx = Nx;
        this._Ny = Ny;
        this._Nz = Nz;
        this._P = new Parameters(P);
        
        #region Tensor field arrays

        this.Q1 = new double[_Nx, _Ny, _Nz];
        this.Q2 = new double[_Nx, _Ny, _Nz];
        this.Q3 = new double[_Nx, _Ny, _Nz];
        this.Q4 = new double[_Nx, _Ny, _Nz];
        this.Q5 = new double[_Nx, _Ny, _Nz];

        this.Q1_n = new double[_Nx, _Ny, _Nz];
        this.Q2_n = new double[_Nx, _Ny, _Nz];
        this.Q3_n = new double[_Nx, _Ny, _Nz];
        this.Q4_n = new double[_Nx, _Ny, _Nz];
        this.Q5_n = new double[_Nx, _Ny, _Nz];

        this.Q1_i = new double[_Nx, _Ny, _Nz];
        this.Q2_i = new double[_Nx, _Ny, _Nz];
        this.Q3_i = new double[_Nx, _Ny, _Nz];
        this.Q4_i = new double[_Nx, _Ny, _Nz];
        this.Q5_i = new double[_Nx, _Ny, _Nz];

        this.Q_type = new int[_Nx, _Ny, _Nz];
        this.n_surface = new double[_Nx, _Ny, _Nz, 3];

        this.E = new double[_Nx, _Ny, _Nz, 3];
        this.B = new double[_Nx, _Ny, _Nz, 3];

        #endregion
    
        Output_directories();
    }

    public Q_tensor(Q_tensor Q)
    {
        this._Nx = Q.Nx;
        this._Ny = Q.Ny;
        this._Nz = Q.Nz;
        this._P = Q.P;

        #region Tensor field arrays

        this.Q1 = new double[_Nx, _Ny, _Nz];
        this.Q2 = new double[_Nx, _Ny, _Nz];
        this.Q3 = new double[_Nx, _Ny, _Nz];
        this.Q4 = new double[_Nx, _Ny, _Nz];
        this.Q5 = new double[_Nx, _Ny, _Nz];

        this.Q1_n = new double[_Nx, _Ny, _Nz];
        this.Q2_n = new double[_Nx, _Ny, _Nz];
        this.Q3_n = new double[_Nx, _Ny, _Nz];
        this.Q4_n = new double[_Nx, _Ny, _Nz];
        this.Q5_n = new double[_Nx, _Ny, _Nz];

        this.Q1_i = new double[_Nx, _Ny, _Nz];
        this.Q2_i = new double[_Nx, _Ny, _Nz];
        this.Q3_i = new double[_Nx, _Ny, _Nz];
        this.Q4_i = new double[_Nx, _Ny, _Nz];
        this.Q5_i = new double[_Nx, _Ny, _Nz];

        this.Q_type = new int[_Nx, _Ny, _Nz];
        this.n_surface = new double[_Nx, _Ny, _Nz, 3];

        this.E = new double[_Nx, _Ny, _Nz, 3];
        this.B = new double[_Nx, _Ny, _Nz, 3];

        #endregion

        #region Copying field values

        for (int i = 0; i < _Nx; i++)
        {
            for (int j = 0; j < _Ny; j++)
            {
                for (int k = 0; k < _Nz; k++)
                {
                    this.Q1[i, j, k] = Q.Q1[i, j, k];
                    this.Q2[i, j, k] = Q.Q2[i, j, k];
                    this.Q3[i, j, k] = Q.Q3[i, j, k];
                    this.Q4[i, j, k] = Q.Q4[i, j, k];
                    this.Q5[i, j, k] = Q.Q5[i, j, k];

                    this.Q1_n[i, j, k] = Q.Q1[i, j, k];
                    this.Q2_n[i, j, k] = Q.Q2[i, j, k];
                    this.Q3_n[i, j, k] = Q.Q3[i, j, k];
                    this.Q4_n[i, j, k] = Q.Q4[i, j, k];
                    this.Q5_n[i, j, k] = Q.Q5[i, j, k];

                    this.Q1_i[i, j, k] = Q.Q1[i, j, k];
                    this.Q2_i[i, j, k] = Q.Q2[i, j, k];
                    this.Q3_i[i, j, k] = Q.Q3[i, j, k];
                    this.Q4_i[i, j, k] = Q.Q4[i, j, k];
                    this.Q5_i[i, j, k] = Q.Q5[i, j, k];

                    this.Q_type[i, j, k] = Q.Q_type[i, j, k];

                    this.n_surface[i, j, k, 0] = Q.n_surface[i, j, k, 0];
                    this.n_surface[i, j, k, 1] = Q.n_surface[i, j, k, 1];
                    this.n_surface[i, j, k, 2] = Q.n_surface[i, j, k, 2];

                    this.E[i, j, k, 0] = Q.E[i, j, k, 0];
                    this.E[i, j, k, 1] = Q.E[i, j, k, 1];
                    this.E[i, j, k, 2] = Q.E[i, j, k, 2];

                    this.B[i, j, k, 0] = Q.B[i, j, k, 0];
                    this.B[i, j, k, 1] = Q.B[i, j, k, 1];
                    this.B[i, j, k, 2] = Q.B[i, j, k, 2];
                }
            }
        }

        #endregion
    
        Output_directories();
    }
    
    public Q_tensor(string file_params, string file)
    {
        IO_functions.Parse_settings(file_params, out bool new_Q, out bool old_file, out bool insert, out bool topbottom, out bool overwrite_I, out double E_val, out double B_val, 
                                    out string bulk, out string upper, out string lower, out string sides, out _phi0_bulk, out _phi0_upper, out _phi0_lower);
        
        if (new_Q) { IO_functions.Parse_system_size(file, out _Nx, out _Ny, out _Nz); }
        else { IO_functions.Parse_system_size(file_params, out _Nx, out _Ny, out _Nz); }
        if (_Nx == 0) {IO_functions.Determine_size_3D(file, out _Nx, out _Ny, out _Nz); }
        this._P = new Parameters(file_params, _Nx, _Ny, _Nz);
        
        #region Tensor field arrays

        this.Q1 = new double[_Nx, _Ny, _Nz];
        this.Q2 = new double[_Nx, _Ny, _Nz];
        this.Q3 = new double[_Nx, _Ny, _Nz];
        this.Q4 = new double[_Nx, _Ny, _Nz];
        this.Q5 = new double[_Nx, _Ny, _Nz];

        this.Q1_n = new double[_Nx, _Ny, _Nz];
        this.Q2_n = new double[_Nx, _Ny, _Nz];
        this.Q3_n = new double[_Nx, _Ny, _Nz];
        this.Q4_n = new double[_Nx, _Ny, _Nz];
        this.Q5_n = new double[_Nx, _Ny, _Nz];

        this.Q1_i = new double[_Nx, _Ny, _Nz];
        this.Q2_i = new double[_Nx, _Ny, _Nz];
        this.Q3_i = new double[_Nx, _Ny, _Nz];
        this.Q4_i = new double[_Nx, _Ny, _Nz];
        this.Q5_i = new double[_Nx, _Ny, _Nz];

        this.Q_type = new int[_Nx, _Ny, _Nz];
        this.n_surface = new double[_Nx, _Ny, _Nz, 3];

        this.E = new double[_Nx, _Ny, _Nz, 3];
        this.B = new double[_Nx, _Ny, _Nz, 3];

        #endregion

        #region Boundary and interface settings

        if (E_val != 0.0)
        {
            IO_functions.Parse_field_settings(file_params, 0, out bool is_homogeneous, out double E_theta, out double E_phi);
            E_B_values_setup("ELECTRIC", is_homogeneous, E_val, E_theta, E_phi);
        }
        if (B_val != 0.0)
        {
            IO_functions.Parse_field_settings(file_params, 1, out bool is_homogeneous, out double B_theta, out double B_phi);
            E_B_values_setup("MAGNETIC", is_homogeneous, B_val, B_theta, B_phi);
        }

        Surface_defect[] top = IO_functions.Parse_defect_settings(file_params, "N_defects_top");
        Surface_defect[] bottom = IO_functions.Parse_defect_settings(file_params, "N_defects_bottom");

        #endregion

        #region Creating new tensor field
        
        if (new_Q)
        {
            Q_type_setup(topbottom, upper, lower, sides);
            if (insert)
            {
                IO_functions.Parse_insert_settings(file_params, out string type, out int size1, out int size2, out int c_x, out int c_y, out int c_z, out int N_points);
                Insert_setup(type, size1, size2, c_x, c_y, c_z);
            }
            Q_type_cleanup();
            Q_values_initialize(upper, lower, bulk, top, bottom);
        }

        #endregion

        #region Using existing tensor file

        else
        {
            IO_functions.Fill_3D_Q_tensor(file, _Nx, _Ny, _Nz, Q_type, Q1, Q2, Q3, Q4, Q5);
            
            this.Q1_n = (double[,,])Q1.Clone();
            this.Q2_n = (double[,,])Q2.Clone();
            this.Q3_n = (double[,,])Q3.Clone();
            this.Q4_n = (double[,,])Q4.Clone();
            this.Q5_n = (double[,,])Q5.Clone();

            for (int i = 0; i < _Nx; i++)
            {
                for (int j = 0; j < _Ny; j++)
                {
                    for (int k = 0; k < _Nz; k++)
                    {
                        if ((Q_type[i, j, k] & (I_DEGENERATE | I_HOMEOTROPIC | I_PLANAR)) != 0)
                        {
                            Q1_i[i, j, k] = Q1[i, j, k];
                            Q2_i[i, j, k] = Q2[i, j, k];
                            Q3_i[i, j, k] = Q3[i, j, k];
                            Q4_i[i, j, k] = Q4[i, j, k];
                            Q5_i[i, j, k] = Q5[i, j, k];
                        }
                    }
                }
            }

            if (overwrite_I)
            {
                if (insert)
                {
                    IO_functions.Parse_insert_settings(file_params, out string type, out int size1, out int size2, out int c_x, out int c_y, out int c_z, out int N_points);
                    Insert_setup(type, size1, size2, c_x, c_y, c_z);
                }
                Q_type_cleanup();
                Q_values_initialize(upper, lower, top, bottom);
            }
        }

        #endregion

        Output_directories();
    }

    public Q_tensor(string file_params, string file, string file_Qtype)
    {
        IO_functions.Parse_settings(file_params, out bool new_Q, out bool old_file, out bool insert, out bool topbottom, out bool overwrite_I, out double E_val, out double B_val, 
                                    out string bulk, out string upper, out string lower, out string sides, out _phi0_bulk, out _phi0_upper, out _phi0_lower);
        
        if (new_Q) { IO_functions.Parse_system_size(file, out _Nx, out _Ny, out _Nz); }
        else { IO_functions.Parse_system_size(file_params, out _Nx, out _Ny, out _Nz); }
        if (_Nx == 0) {IO_functions.Determine_size_3D(file, out _Nx, out _Ny, out _Nz); }
        this._P = new Parameters(file_params, _Nx, _Ny, _Nz);
        
        #region Tensor field arrays

        this.Q1 = new double[_Nx, _Ny, _Nz];
        this.Q2 = new double[_Nx, _Ny, _Nz];
        this.Q3 = new double[_Nx, _Ny, _Nz];
        this.Q4 = new double[_Nx, _Ny, _Nz];
        this.Q5 = new double[_Nx, _Ny, _Nz];

        this.Q1_n = new double[_Nx, _Ny, _Nz];
        this.Q2_n = new double[_Nx, _Ny, _Nz];
        this.Q3_n = new double[_Nx, _Ny, _Nz];
        this.Q4_n = new double[_Nx, _Ny, _Nz];
        this.Q5_n = new double[_Nx, _Ny, _Nz];

        this.Q1_i = new double[_Nx, _Ny, _Nz];
        this.Q2_i = new double[_Nx, _Ny, _Nz];
        this.Q3_i = new double[_Nx, _Ny, _Nz];
        this.Q4_i = new double[_Nx, _Ny, _Nz];
        this.Q5_i = new double[_Nx, _Ny, _Nz];

        this.Q_type = new int[_Nx, _Ny, _Nz];
        this.n_surface = new double[_Nx, _Ny, _Nz, 3];

        this.E = new double[_Nx, _Ny, _Nz, 3];
        this.B = new double[_Nx, _Ny, _Nz, 3];

        #endregion

        #region Boundary and interface settings

        if (E_val != 0.0)
        {
            IO_functions.Parse_field_settings(file_params, 0, out bool is_homogeneous, out double E_theta, out double E_phi);
            E_B_values_setup("ELECTRIC", is_homogeneous, E_val, E_theta, E_phi);
        }
        if (B_val != 0.0)
        {
            IO_functions.Parse_field_settings(file_params, 1, out bool is_homogeneous, out double B_theta, out double B_phi);
            E_B_values_setup("MAGNETIC", is_homogeneous, B_val, B_theta, B_phi);
        }

        Surface_defect[] top = IO_functions.Parse_defect_settings(file_params, "N_defects_top");
        Surface_defect[] bottom = IO_functions.Parse_defect_settings(file_params, "N_defects_bottom");

        #endregion

        #region Q tensor values

        IO_functions.Fill_3D_Q_tensor_old(file, file_Qtype, Q_type, Q1, Q2, Q3, Q4, Q5);
        
        this.Q1_n = (double[,,])Q1.Clone();
        this.Q2_n = (double[,,])Q2.Clone();
        this.Q3_n = (double[,,])Q3.Clone();
        this.Q4_n = (double[,,])Q4.Clone();
        this.Q5_n = (double[,,])Q5.Clone();

        for (int i = 0; i < _Nx; i++)
        {
            for (int j = 0; j < _Ny; j++)
            {
                for (int k = 0; k < _Nz; k++)
                {
                    if ((Q_type[i, j, k] & (I_DEGENERATE | I_HOMEOTROPIC | I_PLANAR)) != 0)
                    {
                        Q1_i[i, j, k] = Q1[i, j, k];
                        Q2_i[i, j, k] = Q2[i, j, k];
                        Q3_i[i, j, k] = Q3[i, j, k];
                        Q4_i[i, j, k] = Q4[i, j, k];
                        Q5_i[i, j, k] = Q5[i, j, k];
                    }
                }
            }
        }

        if (overwrite_I)
        {
            if (insert)
            {
                IO_functions.Parse_insert_settings(file_params, out string type, out int size1, out int size2, out int c_x, out int c_y, out int c_z, out int N_points);
                Insert_setup(type, size1, size2, c_x, c_y, c_z);
            }
            Q_type_cleanup();
            Q_values_initialize(upper, lower, top, bottom);
        }

        #endregion

        Output_directories();
    }

    public Q_tensor(string file)
    {
        IO_functions.Parse_system_size(file, out _Nx, out _Ny, out _Nz);
        this._P = new Parameters(file, _Nx, _Ny);
        
        #region Tensor field arrays

        this.Q1 = new double[_Nx, _Ny, _Nz];
        this.Q2 = new double[_Nx, _Ny, _Nz];
        this.Q3 = new double[_Nx, _Ny, _Nz];
        this.Q4 = new double[_Nx, _Ny, _Nz];
        this.Q5 = new double[_Nx, _Ny, _Nz];

        this.Q1_n = new double[_Nx, _Ny, _Nz];
        this.Q2_n = new double[_Nx, _Ny, _Nz];
        this.Q3_n = new double[_Nx, _Ny, _Nz];
        this.Q4_n = new double[_Nx, _Ny, _Nz];
        this.Q5_n = new double[_Nx, _Ny, _Nz];

        this.Q1_i = new double[_Nx, _Ny, _Nz];
        this.Q2_i = new double[_Nx, _Ny, _Nz];
        this.Q3_i = new double[_Nx, _Ny, _Nz];
        this.Q4_i = new double[_Nx, _Ny, _Nz];
        this.Q5_i = new double[_Nx, _Ny, _Nz];

        this.Q_type = new int[_Nx, _Ny, _Nz];
        this.n_surface = new double[_Nx, _Ny, _Nz, 3];

        this.E = new double[_Nx, _Ny, _Nz, 3];
        this.B = new double[_Nx, _Ny, _Nz, 3];

        #endregion
    
        Output_directories();
    }

    #endregion

    #region Class functions
    
    private void Output_directories()
    {
        dir.Q = "Q";
        dir.n = "Q_n";
        dir.S = "Q_S";
        dir.beta = "Q_beta";
    }

    private void Q_type_setup(bool topbottom_boundary, string upper, string lower, string sides)
    {
        lower = lower.ToUpper();
        upper = upper.ToUpper();
        sides = sides.ToUpper();

        for (int i = 0; i < this.Nx; i++)
        {
            for (int j = 0; j < this.Ny; j++)
            {
                for (int k = 0; k < this.Nz; k++)
                {
                    #region Top and bottom boundary

                    if (topbottom_boundary && k == 0)
                    {
                        switch (lower)
                        {
                            case "PLANAR_PATTERNED":
                            case "PLANAR":
                                Q_type[i, j, k] = I_PLANAR;
                                break;
                            case "DEGENERATE":
                                Q_type[i, j, k] = I_DEGENERATE;
                                break;
                            case "HOMEOTROPIC":
                                Q_type[i, j, k] = I_HOMEOTROPIC;
                                break;
                            default:
                                Q_type[i, j, k] = I_PLANAR;
                                break;
                        }
                        continue;
                    }
                    if (topbottom_boundary && k == this._Nz - 1)
                    {
                        switch (upper)
                        {
                            case "PLANAR_PATTERNED":
                            case "PLANAR":
                                Q_type[i, j, k] = I_PLANAR;
                                break;
                            case "DEGENERATE":
                                Q_type[i, j, k] = I_DEGENERATE;
                                break;
                            case "HOMEOTROPIC":
                                Q_type[i, j, k] = I_HOMEOTROPIC;
                                break;
                            default:
                                Q_type[i, j, k] = I_PLANAR;
                                break;
                        }
                        continue;
                    }

                    #endregion

                    #region All sides

                    if (i == 0 || i == this._Nx - 1 || j == 0 || j == this._Ny - 1 || k == 0 || k == this._Nz - 1)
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

                    #endregion

                    Q_type[i, j, k] = LC;
                }
            }
        }
    }

    protected void Q_type_cleanup()
    {
        for (int i = 0; i < this.Nx; i++)
        {
            for (int j = 0; j < this.Ny; j++)
            {
                for (int k = 0; k < this.Nz; k++)
                {
                    if ((Q_type[i, j, k] & (LC | B_FREE | B_PERIODIC)) != 0) { continue; }
                    Analysis.Periodic_conditions(this._Nx, i, out int im, out int ip);
                    Analysis.Periodic_conditions(this._Ny, i, out int jm, out int jp);
                    Analysis.Periodic_conditions(this._Nz, i, out int km, out int kp);
                    if (((Q_type[im, j, k] | Q_type[ip, j, k] | Q_type[i, jm, k] | Q_type[i, jp, k] | 
                        Q_type[i, j, km] | Q_type[i, j, kp]) & (LC | B_FREE | B_PERIODIC)) == 0)
                    {
                        Q_type[i, j, k] = FROZEN;
                    }
                }
            }
        }
    }

    private void Insert_setup(string type, int size1, int size2, int c_x, int c_y, int c_z)
    {
        double R1, R2;
        type = type.ToUpper();
        switch (type)
        {
            case "POINT":
                Q_type[c_x, c_y, c_z] = FROZEN;
                break;
            case "SPHERE_MELTED":
                for (int i = c_x - size1; i < c_x + size1; i++)
                {
                    for (int j = c_y - size1; j < c_y + size1; j++)
                    {
                        for (int k = c_z - size1; k < c_z + size1; k++)
                        {
                            R1 = (i - c_x) * (i - c_x) + (j - c_y) * (j - c_y) + (k - c_z) * (k - c_z);
                            if (R1 <= size1 * size1) { Q_type[i, j, k] = FROZEN; }
                        }
                    }
                }
                break;
            case "SPHERE":
            case "SPHERE_HOMEOTROPIC":
                for (int i = c_x - size1; i < c_x + size1; i++)
                {
                    for (int j = c_y - size1; j < c_y + size1; j++)
                    {
                        for (int k = c_z - size1; k < c_z + size1; k++)
                        {
                            R1 = (i - c_x) * (i - c_x) + (j - c_y) * (j - c_y) + (k - c_z) * (k - c_z);
                            R1 = Math.Sqrt(R1);
                            if (R1 <= size1)
                            {
                                Q_type[i, j, k] = I_HOMEOTROPIC;
                                n_surface[i, j, k, 0] = (i - c_x) / R1;
                                n_surface[i, j, k, 1] = (j - c_y) / R1;
                                n_surface[i, j, k, 2] = (k - c_z) / R1;
                            }
                        }
                    }
                }
                break;
            case "SPHERE_PLANAR":
                for (int i = c_x - size1; i < c_x + size1; i++)
                {
                    for (int j = c_y - size1; j < c_y + size1; j++)
                    {
                        for (int k = c_z - size1; k < c_z + size1; k++)
                        {
                            R1 = (i - c_x) * (i - c_x) + (j - c_y) * (j - c_y) + (k - c_z) * (k - c_z);
                            R1 = Math.Sqrt(R1);
                            if (R1 <= size1)
                            {
                                Q_type[i, j, k] = I_DEGENERATE;
                                n_surface[i, j, k, 0] = (i - c_x) / R1;
                                n_surface[i, j, k, 1] = (j - c_y) / R1;
                                n_surface[i, j, k, 2] = (k - c_z) / R1;
                            }
                        }
                    }
                }
                break;
            case "TORUS":
            case "TORUS_HOMEOTROPIC":
                for (int i = c_x - size1 - size2; i < c_x + size1 + size2; i++)
                {
                    for (int j = c_y - size1 - size2; j < c_y + size1 + size2; j++)
                    {
                        for (int k = c_z - size2; k < c_z + size2; k++)
                        {
                            R1 = (i - c_x) * (i - c_x) + (j - c_y) * (j - c_y);
                            R1 = Math.Sqrt(R1);
                            R2 = (R1 - size1) * (R1 - size1) + (k - c_z) * (k - c_z);
                            R2 = Math.Sqrt(R2);
                            if (R2 <= size2)
                            {
                                Q_type[i, j, k] = I_HOMEOTROPIC;
                                n_surface[i, j, k, 0] = (i - c_x) / R1;
                                n_surface[i, j, k, 1] = (j - c_y) / R1;
                                n_surface[i, j, k, 2] = (k - c_z) / R2;
                            }
                        }
                    }
                }
                break;
            case "TORUS_PLANAR":
                for (int i = c_x - size1 - size2; i < c_x + size1 + size2; i++)
                {
                    for (int j = c_y - size1 - size2; j < c_y + size1 + size2; j++)
                    {
                        for (int k = c_z - size2; k < c_z + size2; k++)
                        {
                            R1 = (i - c_x) * (i - c_x) + (j - c_y) * (j - c_y);
                            R1 = Math.Sqrt(R1);
                            R2 = (R1 - size1) * (R1 - size1) + (k - c_z) * (k - c_z);
                            R2 = Math.Sqrt(R2);
                            if (R2 <= size2)
                            {
                                Q_type[i, j, k] = I_PLANAR;
                                n_surface[i, j, k, 0] = (i - c_x) / R1;
                                n_surface[i, j, k, 1] = (j - c_y) / R1;
                                n_surface[i, j, k, 2] = (k - c_z) / R2;
                            }
                        }
                    }
                }
                break;
            case "CYLINDER":
                for (int i = c_x - size1; i < c_x + size1; i++)
                {
                    for (int j = c_y - size1; j < c_y + size1; j++)
                    {
                        for (int k = 0; k < this._Nz; k++)
                        {
                            R1 = (i - c_x) * (i - c_x) + (j - c_y) * (j - c_y);
                            R1 = Math.Sqrt(R1);
                            if (R1 <= size1)
                            {
                                Q_type[i, j, k] = FROZEN;
                                n_surface[i, j, k, 0] = (i - c_x) / R1;
                                n_surface[i, j, k, 1] = (j - c_y) / R1;
                                n_surface[i, j, k, 2] = 0.0;
                            }
                        }
                    }
                }
                break;
            default:
                Q_type[c_x, c_y, c_z] = FROZEN;
                break;
        }
    }

    private void E_B_values_setup(string field, bool is_homogeneous, double F_strength, double F_theta, double F_phi)
    {
        field = field.ToUpper();
        switch (field)
        {
            case "ELECTRIC":
                if (is_homogeneous)
                {
                    for (int i = 0; i < this._Nx; i++)
                    {
                        for (int j = 0; j < this._Ny; j++)
                        {
                            for (int k = 0; k < this._Nz; k++)
                            {
                                E[i, j, k, 0] = F_strength * Math.Sin(F_theta) * Math.Cos(F_phi);
                                E[i, j, k, 1] = F_strength * Math.Sin(F_theta) * Math.Sin(F_phi);
                                E[i, j, k, 2] = F_strength * Math.Cos(F_theta);
                            }
                        }
                    }
                }
                break;
            case "MAGNETIC":
                if (is_homogeneous)
                {
                    for (int i = 0; i < this._Nx; i++)
                    {
                        for (int j = 0; j < this._Ny; j++)
                        {
                            for (int k = 0; k < this._Nz; k++)
                            {
                                B[i, j, k, 0] = F_strength * Math.Sin(F_theta) * Math.Cos(F_phi);
                                B[i, j, k, 1] = F_strength * Math.Sin(F_theta) * Math.Sin(F_phi);
                                B[i, j, k, 2] = F_strength * Math.Cos(F_theta);
                            }
                        }
                    }
                }
                break;
        }
    }

    private void Q_values(int i, int j, int k, out double q1, out double q2, out double q3, out double q4, out double q5)
    {
        q1 = this.Q1[i, j, k];
        q2 = this.Q2[i, j, k];
        q3 = this.Q3[i, j, k];
        q4 = this.Q4[i, j, k];
        q5 = this.Q5[i, j, k];
    }

    #region Starting tensor field

    private void Q_values_initialize(string upper, string lower, string bulk, Surface_defect[] top, Surface_defect[] bottom)
    {
        bool Q_is_zero;
        double theta = 0.0, phi = 0.0;

        for (int i = 0; i < this.Nx; i++)
        {
            for (int j = 0; j < this.Ny; j++)
            {
                for (int k = 0; k < this.Nz; k++)
                {
                    Q_is_zero = false;

                    #region Setting theta and phi

                    switch (this.Q_type[i, j, k] & (LC | B_FREE | B_PERIODIC | I_DEGENERATE | I_PLANAR | I_HOMEOTROPIC | FROZEN))
                    {
                        case LC:
                            Q_bulk(bulk, i, j, k, out Q_is_zero, out theta, out phi, bottom);
                            break;
                        case FROZEN:
                            Q_is_zero = true;
                            break;
                        case I_PLANAR:
                        case I_DEGENERATE:
                        case I_HOMEOTROPIC:
                            if (k == 0) { Q_boundary_topbottom(lower, i, j, bottom, _phi0_lower, out theta, out phi); }
                            else if (k == this._Nz - 1) { Q_boundary_topbottom(upper, i, j, top, _phi0_upper, out theta, out phi); }
                            else { Q_boundary_angled(i, j, k, out theta, out phi); }
                            break;
                        case B_FREE:
                        case B_PERIODIC:
                        default:
                            Q_bulk(bulk, i, j, k, out Q_is_zero, out theta, out phi, bottom);
                            break;
                    }

                    #endregion

                    #region Isotropic or frozen state 

                    if (Q_is_zero)
                    {
                        Q1[i, j, k] = 0.0;
                        Q2[i, j, k] = 0.0;
                        Q3[i, j, k] = 0.0;
                        Q4[i, j, k] = 0.0;
                        Q5[i, j, k] = 0.0;

                        continue;
                    }

                    #endregion

                    #region Assigning Q values
                    
                    Q1[i, j, k] = _P.tt * (1.0 / 6.0 - (Math.Cos(theta) * Math.Cos(theta)) / 2.0);
                    Q2[i, j, k] = _P.tt * (Math.Sin(theta) * Math.Sin(theta) * Math.Cos(2.0 * phi)) / 2.0;
                    Q3[i, j, k] = _P.tt * (Math.Sin(theta) * Math.Sin(theta) * Math.Sin(2.0 * phi)) / 2.0;
                    Q4[i, j, k] = _P.tt * (Math.Sin(2.0 * theta) * Math.Cos(phi)) / 2.0;
                    Q5[i, j, k] = _P.tt * (Math.Sin(2.0 * theta) * Math.Sin(phi)) / 2.0;

                    Q1_n[i, j, k] = Q1[i, j, k];
                    Q2_n[i, j, k] = Q2[i, j, k];
                    Q3_n[i, j, k] = Q3[i, j, k];
                    Q4_n[i, j, k] = Q4[i, j, k];
                    Q5_n[i, j, k] = Q5[i, j, k];

                    if ((this.Q_type[i, j, k] & (I_DEGENERATE | I_PLANAR | I_HOMEOTROPIC)) != 0)
                    {
                        Q1_i[i, j, k] = Q1[i, j, k];
                        Q2_i[i, j, k] = Q2[i, j, k];
                        Q3_i[i, j, k] = Q3[i, j, k];
                        Q4_i[i, j, k] = Q4[i, j, k];
                        Q5_i[i, j, k] = Q5[i, j, k];
                    }
                    #endregion
                }
            }
        }
    }

    private void Q_values_initialize(string upper, string lower, Surface_defect[] top, Surface_defect[] bottom)
    {
        double theta = 0.0, phi = 0.0;

        for (int i = 0; i < this.Nx; i++)
        {
            for (int j = 0; j < this.Ny; j++)
            {
                for (int k = 0; k < this.Nz; k++)
                {
                    if ((this.Q_type[i, j, k] & (I_DEGENERATE | I_PLANAR | I_HOMEOTROPIC)) != 0)
                    {
                        if (k == 0) { Q_boundary_topbottom(lower, i, j, bottom, _phi0_lower, out theta, out phi); }
                        else if (k == this._Nz - 1) { Q_boundary_topbottom(upper, i, j, top, _phi0_upper, out theta, out phi); }
                        else { Q_boundary_angled(i, j, k, out theta, out phi); }

                        Q1_i[i, j, k] = _P.tt * (1.0 / 6.0 - (Math.Cos(theta) * Math.Cos(theta)) / 2.0);
                        Q2_i[i, j, k] = _P.tt * (Math.Sin(theta) * Math.Sin(theta) * Math.Cos(2.0 * phi)) / 2.0;
                        Q3_i[i, j, k] = _P.tt * (Math.Sin(theta) * Math.Sin(theta) * Math.Sin(2.0 * phi)) / 2.0;
                        Q4_i[i, j, k] = _P.tt * (Math.Sin(2.0 * theta) * Math.Cos(phi)) / 2.0;
                        Q5_i[i, j, k] = _P.tt * (Math.Sin(2.0 * theta) * Math.Sin(phi)) / 2.0;
                    }
                }
            }
        }
    }

    private void Q_bulk(string bulk, int i, int j, int k, out bool Q_is_zero, out double theta, out double phi, Surface_defect[] defects)
    {
        double directorx, directory, directorz, RR;
        Q_is_zero = false;
        double R_ij;
        bulk = bulk.ToUpper();
        switch (bulk)
        {
            case "ISOTROPIC":
                Q_is_zero = true;
                theta = 0.0;
                phi = 0.0;
                break;
            case "PLANAR":
                theta = Math.PI / 2.0;
                phi = _phi0_bulk;
                break;
            case "PLANAR_TWIST":
                double level = (double)(k / _Nz);
                theta = Math.PI / 2.0;
                phi = _phi0_lower * (1.0 - level) + _phi0_upper * level;
                break;
            case "HOMEOTROPIC":
                theta = 0.0;
                phi = 0.0;
                break;
            case "ESCAPED":
                phi = Math.Atan2(j - Ny / 2, i - Nx / 2) + _phi0_bulk;// + 0.1 * (0.5 - r.NextDouble());
                theta = 2.0 * Math.Atan(Math.Sqrt((i - Nx / 2) * (i - Nx / 2) + (j - Ny / 2) * (j - Ny / 2)) / (Nx / 2));
                if (Math.Abs(theta) > (Math.PI / 2.0)) { theta = Math.PI / 2.0; }
                break;
            case "BOUNDARY_DEFECT":
                theta = Math.PI / 2.0;
                phi = _phi0_lower;
                for (int d = 0; d < defects.Length; d++) { phi += defects[d].d_m * Math.Atan2(j - defects[d].d_y, i - defects[d].d_x); }
                break;
            case "DEFECT_TWIST":
                theta = Math.PI * k / Nz;
                phi = -0.5 * Math.Atan2(j - defects[0].d_y, i - defects[0].d_x);

                directorx = Math.Cos(phi);
                directory = Math.Sin(phi) * Math.Cos(theta);
                directorz = Math.Sin(phi) * Math.Sin(theta);

                theta = Math.Acos(directorz);
                phi = Math.Atan2(directory, directorx);
                break;
            case "DOUBLE_TWIST":
                theta = Math.PI / 2.0;
                for (int d = 0; d < defects.Length; d++)
                {
                    RR = Math.Sqrt((i - defects[d].d_x) * (i - defects[d].d_x) + (j - defects[d].d_y) * (j - defects[d].d_y));
                    if (RR < 50.0) { theta = 2.0 * Math.Atan(RR / 50.0); }
                }

                phi = Math.PI / 2.0;
                for (int d = 0; d < defects.Length; d++) { phi += defects[d].d_m * Math.Atan2(j - defects[d].d_y, i - defects[d].d_x); }
                break;
            case "MOIRE":
                theta = Math.PI / 2.0;
                R_ij = (i - this._Nx / 2) * (i - this._Nx / 2) + (j - this._Ny / 2) * (j - this._Ny / 2);
                R_ij = Math.Sqrt(R_ij);
                if (R_ij <= 40.0) { phi = Math.PI / 2.0; }
                else if (R_ij <= 60.0) { phi = - (R_ij - 50.0) * Math.PI / 20; }
                else if (R_ij <= 80.0) { phi = (R_ij - 70.0) * Math.PI / 20; }
                else { phi = Math.PI / 2.0; }
                break;
            default: //Other
                theta = Math.PI * k / Nz;
                phi = 0.0;

                double rad1 = Math.Sqrt((i - 60 - Nx / 2) * (i - 60 - Nx / 2) + (j - Ny / 2) * (j - Ny / 2));
                double rad2 = Math.Sqrt((i + 95 - Nx / 2) * (i + 95 - Nx / 2) + (j - Ny / 2) * (j - Ny / 2));
                double h_factor = Math.Abs((double)k - (double)Nz / 2.0) / ((double)Nz / 2.0);

                if (i > 10 && i < Nx - 10 && j > 10 && j < Ny - 10)//(rad < R_0 && k > 5 && k < Nz - 5)
                {
                    theta = theta / (1.0 - h_factor) - Math.Atan2(rad1, k - Nz / 2) - Math.Atan2(rad2, k - Nz / 2) / (h_factor);
                    phi = (Math.Atan2(j - Ny / 2, i - 60 - Nx / 2) - Math.Atan2(j - Ny / 2, i + 95 - Nx / 2)) / (h_factor);
                }
                break;
        }
    }

    private void Q_boundary_topbottom(string boundary, int i, int j, Surface_defect[] defects, double phi0, out double theta, out double phi)
    {
        double R_ij;
        boundary = boundary.ToUpper();
        switch (boundary)
        {
            case "PLANAR_PATTERNED":
                theta = Math.PI / 2.0;
                phi = phi0;
                for (int d = 0; d < defects.Length; d++) { phi += defects[d].d_m * Math.Atan2(j - defects[d].d_y, i - defects[d].d_x); }
                break;
            case "PLANAR":
                theta = Math.PI / 2.0;
                phi = phi0;
                break;
            case "DEGENERATE":
                theta = Math.PI / 2.0;
                phi = Math.PI * r.NextDouble();
                break;
            case "HOMEOTROPIC":
                theta = 0.0;
                phi = 0.0;
                break;
            case "MOIRE":
                theta = Math.PI / 2.0;
                R_ij = (i - this._Nx / 2) * (i - this._Nx / 2) + (j - this._Ny / 2) * (j - this._Ny / 2);
                R_ij = Math.Sqrt(R_ij);
                if (R_ij <= 46.0) { phi = -Math.PI / 2.0; }
                else if (R_ij <= 60.0) { phi = (R_ij - 54.0) * Math.PI / 14; }
                else if (R_ij <= 74.0) { phi = -(R_ij - 68.0) * Math.PI / 14; }
                else { phi = -Math.PI / 2.0; }
                break;
            default:
                theta = Math.PI / 2.0;
                phi = phi0;
                break;
        }
    }

    private void Q_boundary_angled(int i, int j, int k, out double theta, out double phi)
    {
        switch (Q_type[i, j, k])
        {
            case I_DEGENERATE:
                theta = Math.PI / 2.0;
                phi = Math.Atan2(-n_surface[i, j, k, 0], n_surface[i, j, k, 1]);
                break;
            case I_HOMEOTROPIC:
                theta = Math.Acos(n_surface[i, j, k, 2]);
                phi = Math.Atan2(n_surface[i, j, k, 1], n_surface[i, j, k, 0]);
                break;
            default:
                theta = 0.0;
                phi = 0.0;
                break;
        }
    }

    #endregion

    #endregion
}

public class Parameters
{
    #region Class parameters
    private readonly int _itmax, _it_out;
    private readonly double _eps, _kor, _R_min, _R_max, _a, _t, _w, _dt;
    private readonly double _AA, _tt, _sb, _gamma, _delta_eps, _delta_mu;
    private readonly double _L1, _L2, _L3, _L_chiral;
    private readonly double _dx, _dy, _dz, _dxy, _dxz, _dyz, _dxyz;
    private int _nap;
    public const double S_c = 0.5;
    public const double beta_c = 0.8;
    public const double w_c = 100.0;
    #endregion

    #region Class gets
    public int itmax { get { return this._itmax; } }
    public int it_out { get { return this._it_out; } }
    public double eps { get { return this._eps; } }
    public double kor { get { return this._kor; } }
    public double Rmin { get { return this._R_min; } }
    public double Rmax { get { return this._R_max; } }
    public double a { get { return this._a; } }
    public double t { get { return this._t; } }
    public double w { get { return this._w; } }
    public double dt { get { return this._dt; } }

    public double AA { get { return this._AA; } }
    public double tt { get { return this._tt; } }
    public double sb { get { return this._sb; } }
    public double gamma { get { return this._gamma; } }
    public double delta_eps { get { return this._delta_eps; } }
    public double delta_mu { get { return this._delta_mu; } }

    public double L1 { get { return this._L1; } }
    public double L2 { get { return this._L2; } }
    public double L3 { get { return this._L3; } }
    public double L_chiral { get { return this._L_chiral; } }

    public double dx { get { return this._dx; } }
    public double dy { get { return this._dy; } }
    public double dz { get { return this._dz; } }
    public double dxy { get { return this._dxy; } }
    public double dxz { get { return this._dxz; } }
    public double dyz { get { return this._dyz; } }
    public double dxyz { get { return this._dxyz; } }
    public int nap { get { return this._nap; } set { this._nap = value; } }
    #endregion

    #region Class constructors

    public Parameters(int itmax, int it_out, double eps, double kor, double Rmin, double Rmax, double a, double t, double w, double dt, 
                        double K1, double K2, double K3, double L_chiral, double delta_eps, double delta_mu, int Nx, int Ny, int Nz)
    {
        this._itmax = itmax;
        this._it_out = it_out;
        this._eps = eps;
        this._kor = kor;
        this._R_min = Rmin;
        this._R_max = Rmax;
        this._a = a;
        this._t = t;
        this._w = w;
        this._dt = dt;

        this._tt = 1.0 + Math.Sqrt(1.0 - t);
        this._AA = this._a * this._a;
        this._sb = this._tt;
        this._gamma = 1.0;

        this._L1 = K1;
        this._L2 = 4.0 * (1.0 - K2 / K1) / (K3 / K1 + 2.0 * K2 / K1 - 1.0);
        this._L3 = 2.0 * (K3 / K1 - 1.0) / ((K3 / K1 + 2.0 * K2 / K1 - 1.0) * a);
        this._L_chiral = L_chiral;

        this._delta_eps = delta_eps;
        this._delta_mu = delta_mu;

        this._dx = (this._R_max - this._R_min) / ((double)Nx - 1.0);
        this._dy = (this._R_max - this._R_min) / ((double)Ny - 1.0);
        this._dz = 1.0 / ((double)Nz - 1.0);

        this._dxy = Math.Sqrt(this._dx * this._dx + this._dy * this._dy);
        this._dxz = Math.Sqrt(this._dx * this._dx + this._dz * this._dz);
        this._dyz = Math.Sqrt(this._dy * this._dy + this._dz * this._dz);
        this._dxyz = Math.Sqrt(this._dx * this._dx + this._dy * this._dy + this._dz * this._dz);
    }

    public Parameters(Parameters P)
    {
        this._itmax = P.itmax;
        this._eps = P.eps;
        this._kor = P.kor;
        this._R_min = P.Rmin;
        this._R_max = P.Rmax;
        this._a = P.a;
        this._t = P.t;
        this._w = P.w;
        this._dt = P.dt;

        this._tt = P.tt;
        this._AA = P.AA;
        this._sb = P._sb;
        this._gamma = P.gamma;

        this._L1 = P.L1;
        this._L2 = P.L2;
        this._L3 = P.L3;
        this._L_chiral = P.L_chiral;

        this._delta_eps = P.delta_eps;
        this._delta_mu = P.delta_mu;

        this._dx = P.dx;
        this._dy = P.dy;
        this._dz = P.dz;

        this._dxy = P.dxy;
        this._dxz = P.dxz;
        this._dyz = P.dyz;
        this._dxyz = P.dxyz;
    }
    
    public Parameters(string file, int Nx, int Ny, int Nz)
    {
        IO_functions.Parse_parameters(file, out _itmax, out _it_out, out _eps, out _kor, out _R_min, out _R_max, out _a, out _t, out _w, out _dt, out _gamma,
                                        out double K1, out double K2, out double K3, out _L_chiral, out _delta_eps, out _delta_mu);
        
        
        this._tt = 1.0 + Math.Sqrt(1.0 - t);
        this._AA = this._a * this._a;
        this._sb = this._tt;

        this._L1 = K1;
        this._L2 = 4.0 * (1.0 - K2 / K1) / (K3 / K1 + 2.0 * K2 / K1 - 1.0);
        this._L3 = 2.0 * (K3 / K1 - 1.0) / ((K3 / K1 + 2.0 * K2 / K1 - 1.0) * a);
        this._L_chiral = L_chiral;

        this._dx = (this._R_max - this._R_min) / ((double)Nx - 1.0);
        this._dy = (this._R_max - this._R_min) / ((double)Ny - 1.0);
        this._dz = 1.0 / ((double)Nz - 1.0);

        this._dxy = Math.Sqrt(this._dx * this._dx + this._dy * this._dy);
        this._dxz = Math.Sqrt(this._dx * this._dx + this._dz * this._dz);
        this._dyz = Math.Sqrt(this._dy * this._dy + this._dz * this._dz);
        this._dxyz = Math.Sqrt(this._dx * this._dx + this._dy * this._dy + this._dz * this._dz);
    }

    public Parameters(string file, int Nx, int Ny)
    {
        IO_functions.Parse_parameters(file, out _itmax, out _it_out, out _eps, out _kor, out _R_min, out _R_max, out _a, out _t, out _w, out _dt, out _gamma,
                                        out double K1, out double K2, out double K3, out _L_chiral, out _delta_eps, out _delta_mu);
        
        
        this._tt = 1.0 + Math.Sqrt(1.0 - t);
        this._AA = this._a * this._a;
        this._sb = this._tt;

        this._L1 = K1;
        this._L2 = 4.0 * (1.0 - K2 / K1) / (K3 / K1 + 2.0 * K2 / K1 - 1.0);
        this._L3 = 2.0 * (K3 / K1 - 1.0) / ((K3 / K1 + 2.0 * K2 / K1 - 1.0) * a);
        this._L_chiral = L_chiral;

        this._dx = 1.0 / ((double)Nx - 1.0);
        this._dy = 1.0 / ((double)Ny - 1.0);
        this._dz = this._R_max - this._R_min;

        this._dxy = Math.Sqrt(this._dx * this._dx + this._dy * this._dy);
        this._dxz = Math.Sqrt(this._dx * this._dx + this._dz * this._dz);
        this._dyz = Math.Sqrt(this._dy * this._dy + this._dz * this._dz);
        this._dxyz = Math.Sqrt(this._dx * this._dx + this._dy * this._dy + this._dz * this._dz);
    }

    #endregion
}

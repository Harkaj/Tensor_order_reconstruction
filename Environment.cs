using System;

namespace Class_library
{
    public class Q_tensor
    {
        public const int LC = 1,
                         FROZEN = 2,
                         I_PLANAR = 4,
                         I_DEGENERATE = 8,
                         I_HOMEOTROPIC = 16,
                         B_FREE = 32,
                         B_PERIODIC = 64;

        private Random r = new Random();
        private readonly int _Nx, _Ny, _Nz;
        private double _phi0_upper, _phi0_lower, _phi0_bulk;

        public double[][][] Q1, Q2, Q3, Q4, Q5;
        public double[][][][] surface_normal, E, B;
        public double[][] defects_up, defects_down;
        public int[][][] Q_type;

        public int Nx { get { return this._Nx; } }
        public int Ny { get { return this._Ny; } }
        public int Nz { get { return this._Nz; } }

        public double phi0_upper { get { return this._phi0_upper; } set { this._phi0_upper = value; } }
        public double phi0_lower { get { return this._phi0_lower; } set { this._phi0_lower = value; } }
        public double phi0_bulk { get { return this._phi0_bulk; } set { this._phi0_bulk = value; } }

        public Q_tensor(int Nx, int Ny, int Nz)
        {
            this._Nx = Nx;
            this._Ny = Ny;
            this._Nz = Nz;

            #region Tensor field arrays

            this.Q1 = new double[_Nx][][];
            this.Q2 = new double[_Nx][][];
            this.Q3 = new double[_Nx][][];
            this.Q4 = new double[_Nx][][];
            this.Q5 = new double[_Nx][][];

            this.Q_type = new int[_Nx][][];
            this.surface_normal = new double[_Nx][][][];

            for (int i = 0; i < _Nx; i++)
            {
                this.Q1[i] = new double[_Ny][];
                this.Q2[i] = new double[_Ny][];
                this.Q3[i] = new double[_Ny][];
                this.Q4[i] = new double[_Ny][];
                this.Q5[i] = new double[_Ny][];

                this.Q_type[i] = new int[_Ny][];
                this.surface_normal[i] = new double[_Ny][][];

                for (int j = 0; j < _Ny; j++)
                {
                    this.Q1[i][j] = new double[_Nz];
                    this.Q2[i][j] = new double[_Nz];
                    this.Q3[i][j] = new double[_Nz];
                    this.Q4[i][j] = new double[_Nz];
                    this.Q5[i][j] = new double[_Nz];

                    this.Q_type[i][j] = new int[_Nz];
                    this.surface_normal[i][j] = new double[_Nz][];

                    for (int k = 0; k < _Nz; k++)
                    {
                        this.surface_normal[i][i][k] = new double[3];
                    }
                }
            }

            #endregion
        }

        public Q_tensor(Q_tensor Q)
        {
            this._Nx = Q._Nx;
            this._Ny = Q._Ny;
            this._Nz = Q._Nz;

            #region Tensor field arrays

            this.Q1 = new double[_Nx][][];
            this.Q2 = new double[_Nx][][];
            this.Q3 = new double[_Nx][][];
            this.Q4 = new double[_Nx][][];
            this.Q5 = new double[_Nx][][];

            this.Q_type = new int[_Nx][][];
            this.surface_normal = new double[_Nx][][][];

            for (int i = 0; i < _Nx; i++)
            {
                this.Q1[i] = new double[_Ny][];
                this.Q2[i] = new double[_Ny][];
                this.Q3[i] = new double[_Ny][];
                this.Q4[i] = new double[_Ny][];
                this.Q5[i] = new double[_Ny][];

                this.Q_type[i] = new int[_Ny][];
                this.surface_normal[i] = new double[_Ny][][];

                for (int j = 0; j < _Ny; j++)
                {
                    this.Q1[i][j] = new double[_Nz];
                    this.Q2[i][j] = new double[_Nz];
                    this.Q3[i][j] = new double[_Nz];
                    this.Q4[i][j] = new double[_Nz];
                    this.Q5[i][j] = new double[_Nz];

                    this.Q_type[i][j] = new int[_Nz];
                    this.surface_normal[i][j] = new double[_Nz][];

                    for (int k = 0; k < _Nz; k++)
                    {
                        this.surface_normal[i][i][k] = new double[3];
                    }
                }
            }

            #endregion

            #region External field arrays

            this.E = new double[_Nx][][][];
            this.B = new double[_Nx][][][];

            for (int i = 0; i < _Nx; i++)
            {
                this.E[i] = new double[_Ny][][];
                this.B[i] = new double[_Ny][][];

                for (int j = 0; j < _Ny; j++)
                {
                    this.E[i][j] = new double[_Nz][];
                    this.B[i][j] = new double[_Nz][];

                    for (int k = 0; k < _Nz; k++)
                    {
                        this.E[i][j][k] = new double[3];
                        this.B[i][j][k] = new double[3];
                    }
                }
            }

            #endregion

            #region Copying field values

            for (int i = 0; i < _Nx; i++)
            {
                for (int j = 0; j < _Ny; j++)
                {
                    for (int k = 0; k < _Nz; k++)
                    {
                        this.Q1[i][j][k] = Q.Q1[i][j][k];
                        this.Q2[i][j][k] = Q.Q2[i][j][k];
                        this.Q3[i][j][k] = Q.Q3[i][j][k];
                        this.Q4[i][j][k] = Q.Q4[i][j][k];
                        this.Q5[i][j][k] = Q.Q5[i][j][k];

                        this.Q_type[i][j][k] = Q.Q_type[i][j][k];

                        this.surface_normal[i][j][k][0] = Q.surface_normal[i][j][k][0];
                        this.surface_normal[i][j][k][1] = Q.surface_normal[i][j][k][1];
                        this.surface_normal[i][j][k][2] = Q.surface_normal[i][j][k][2];

                        this.E[i][j][k][0] = Q.E[i][j][k][0];
                        this.E[i][j][k][1] = Q.E[i][j][k][1];
                        this.E[i][j][k][2] = Q.E[i][j][k][2];

                        this.B[i][j][k][0] = Q.B[i][j][k][0];
                        this.B[i][j][k][1] = Q.B[i][j][k][1];
                        this.B[i][j][k][2] = Q.B[i][j][k][2];
                    }
                }
            }

            this.defects_down = new double[Q.defects_down.Length][];
            for (int i = 0; i < Q.defects_down.Length; i++)
            {
                this.defects_down[i] = new double[3];
                this.defects_down[i][0] = Q.defects_down[i][0];
                this.defects_down[i][1] = Q.defects_down[i][1];
                this.defects_down[i][2] = Q.defects_down[i][2];
            }

            this.defects_up = new double[Q.defects_up.Length][];
            for (int i = 0; i < Q.defects_down.Length; i++)
            {
                this.defects_up[i] = new double[3];
                this.defects_up[i][0] = Q.defects_up[i][0];
                this.defects_up[i][1] = Q.defects_up[i][1];
                this.defects_up[i][2] = Q.defects_up[i][2];
            }

            #endregion
        }
        
        public void Q_state_setup(bool topbottom_boundary, string upper, string lower, string sides)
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
                                case "PLANAR PATTERNED":
                                case "PLANAR":
                                    Q_type[i][j][k] = I_PLANAR;
                                    break;
                                case "DEGENERATE":
                                    Q_type[i][j][k] = I_DEGENERATE;
                                    break;
                                case "HOMEOTROPIC":
                                    Q_type[i][j][k] = I_HOMEOTROPIC;
                                    break;
                                default:
                                    Q_type[i][j][k] = I_PLANAR;
                                    break;
                            }
                            continue;
                        }
                        if (topbottom_boundary && k == this._Nz - 1)
                        {
                            switch (upper)
                            {
                                case "PLANAR PATTERNED":
                                case "PLANAR":
                                    Q_type[i][j][k] = I_PLANAR;
                                    break;
                                case "DEGENERATE":
                                    Q_type[i][j][k] = I_DEGENERATE;
                                    break;
                                case "HOMEOTROPIC":
                                    Q_type[i][j][k] = I_HOMEOTROPIC;
                                    break;
                                default:
                                    Q_type[i][j][k] = I_PLANAR;
                                    break;
                            }
                            continue;
                        }

                        #endregion

                        #region All sides

                        if (i == 0 || i == this._Nx - 1 || 
                            j == 0 || j == this._Ny - 1 || 
                            k == 0 || k == this._Nz - 1)
                        {
                            switch (sides)
                            {
                                case "FREE":
                                    Q_type[i][j][k] = B_FREE;
                                    break;
                                case "FROZEN":
                                    Q_type[i][j][k] = FROZEN;
                                    break;
                                case "PERIODIC":
                                    Q_type[i][j][k] = B_PERIODIC;
                                    break;
                                default:
                                    Q_type[i][j][k] = B_FREE;
                                    break;
                            }
                            continue;
                        }

                        #endregion

                        Q_type[i][j][k] = LC;
                    }
                }
            }
        }

    }

    public class Parameters
    {
        #region Class parameters
        private readonly int _itmax;
        private readonly double _eps, _kor, _R_min, _R_max, _a, _t, _w, _dt;
        private readonly double _AA, _tt, _sb, _gamma, _delta_eps, _delta_mu;
        private readonly double _L1, _L2, _L3, _L_chiral;
        private double _dx, _dy, _dz, _dxy, _dxz, _dyz, _dxyz;
        private int _nap;
        public const double w_c = 100.0;
        #endregion

        #region Class gets
        public int itmax { get { return this._itmax; } }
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

        public Parameters(int itmax, double eps, double kor, double Rmin, double Rmax, double a, double t, double w, double dt)
        {
            this._itmax = itmax;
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
        }

        public void Dimensions(int Nx, int Ny, int Nz)
        {
            this._dx = (this._R_max - this._R_min) / ((double)Nx - 1.0);
            this._dy = (this._R_max - this._R_min) / ((double)Ny - 1.0);
            this._dz = 1.0 / ((double)Nz - 1.0);

            this._dxy = Math.Sqrt(this._dx * this._dx + this._dy * this._dy);
            this._dxz = Math.Sqrt(this._dx * this._dx + this._dz * this._dz);
            this._dyz = Math.Sqrt(this._dy * this._dy + this._dz * this._dz);
            this._dxyz = Math.Sqrt(this._dx * this._dx + this._dy * this._dy + this._dz * this._dz);
        }
    }
}
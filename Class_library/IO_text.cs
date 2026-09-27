using System;

namespace Class_library;

public static partial class IO_functions
{
    /// <summary>
    /// Writes the entire tensor field into a simple text file
    /// </summary>
    /// <param name="dir">Output directory</param>
    /// <param name="filename">Output file name</param>
    /// <param name="extension">Output file extension</param>
    /// <param name="Q">Input tensor field</param>
    public static void Text_Q_field(string dir, string filename, string extension, Q_tensor Q)
    {
        System_functions.Check_directory_existence(dir);

        string name = filename + extension;

        using (StreamWriter writer = new StreamWriter(Path.Combine(dir, name), false))
        {
            for (int i = 0; i < Q.Nx; i++)
            {
                for (int j = 0; j < Q.Ny; j++)
                {
                    for (int k = 0; k < Q.Nz; k++)
                    {
                        writer.WriteLine("{0,4}  {1,4}  {2,4}  {3,8:F4}  {4,8:F4}  {5,8:F4}  {6,8:F4}  {7,8:F4}  {8,4}", i, j, k, Q.Q1[i, j, k], Q.Q2[i, j, k], Q.Q3[i, j, k], Q.Q4[i, j, k], Q.Q5[i, j, k], Q.Q_type[i, j, k]);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Writes the entire tensor field into a simple text file, with paramaters at the start
    /// </summary>
    /// <param name="dir">Output directory</param>
    /// <param name="filename">Output file name</param>
    /// <param name="extension">Output file extension</param>
    /// <param name="Q">Input tensor field</param>
    public static void Text_Q_field_with_P(string dir, string filename, string extension, Q_tensor Q)
    {
        System_functions.Check_directory_existence(dir);
        string name = filename + extension;
        Text_parameters_output(dir, name, Q);

        using (StreamWriter writer = new StreamWriter(Path.Combine(dir, name), true))
        {
            for (int i = 0; i < Q.Nx; i++)
            {
                for (int j = 0; j < Q.Ny; j++)
                {
                    for (int k = 0; k < Q.Nz; k++)
                    {
                        writer.WriteLine("{0,8:F4}  {1,8:F4}  {2,8:F4}  {3,8:F4}  {4,8:F4}  {5,4}", Q.Q1[i, j, k], Q.Q2[i, j, k], Q.Q3[i, j, k], Q.Q4[i, j, k], Q.Q5[i, j, k], Q.Q_type[i, j, k]);
                    }
                    writer.WriteLine();
                }
            }
        }
    }

    /// <summary>
    /// Writes the entire lipid tensor field into a simple text file, with paramaters at the start
    /// </summary>
    /// <param name="dir1">Output directory for Q</param>
    /// <param name="dir2">Output directory for L</param>
    /// <param name="filename">Output file name</param>
    /// <param name="extension">Output file extension</param>
    /// <param name="L">Input tensor field</param>
    public static void Text_Q_field_with_P(string dir1, string dir2, string filename, string extension, Lipid_bilayer L)
    {
        System_functions.Check_directory_existence(dir1);
        System_functions.Check_directory_existence(dir2);
        string name = filename + extension;
        Text_parameters_output(dir1, name, L);
        Text_parameters_output(dir2, name, L);

        using (StreamWriter writer = new StreamWriter(Path.Combine(dir1, name), true))
        {
            for (int i = 0; i < L.Nx; i++)
            {
                for (int j = 0; j < L.Ny; j++)
                {
                    for (int k = 0; k < L.Nz; k++)
                    {
                        writer.WriteLine("{0,8:F4}  {1,8:F4}  {2,8:F4}  {3,8:F4}  {4,8:F4}  {5,4}", L.Q1[i, j, k], L.Q2[i, j, k], L.Q3[i, j, k], L.Q4[i, j, k], L.Q5[i, j, k], L.Q_type[i, j, k]);
                    }
                    writer.WriteLine();
                }
            }
        }

        using (StreamWriter writer = new StreamWriter(Path.Combine(dir2, name), true))
        {
            for (int i = 0; i < L.Nx; i++)
            {
                for (int j = 0; j < L.Ny; j++)
                {
                    for (int k = 0; k < L.Nz; k++)
                    {
                        writer.WriteLine("{0,8:F4}  {1,8:F4}  {2,8:F4}  {3,8:F4}  {4,8:F4}  {5,4}", L.L1[i, j, k], L.L2[i, j, k], L.L3[i, j, k], L.L4[i, j, k], L.L5[i, j, k], L.Q_type[i, j, k]);
                    }
                    writer.WriteLine();
                }
            }
        }
    }

    /// <summary>
    /// Writes the director field into a file
    /// </summary>
    /// <param name="dir">Output directory</param>
    /// <param name="filename">Output file name</param>
    /// <param name="extension">Output file extension</param>
    /// <param name="Q">Input tensor field</param>
    public static void Text_n_field(string dir, string filename, string extension, Q_tensor Q)
    {
        System_functions.Check_directory_existence(dir);

        string name = filename + extension;
        double S;

        using (StreamWriter writer = new StreamWriter(Path.Combine(dir, name), false))
        {
            for (int i = 0; i < Q.Nx; i++)
            {
                for (int j = 0; j < Q.Ny; j++)
                {
                    for (int k = 0; k < Q.Nz; k++)
                    {
                        S = Analysis.Director_field(Q, i, j, k, out double[] n, 2);
                        writer.WriteLine("{0,4}  {1,4}  {2,4}  {3,8:F4}  {4,8:F4}  {5,8:F4}  {6,8:F4}", i, j, k, n[0], n[1], n[2], S);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Writes the lipid director field into a file
    /// </summary>
    /// <param name="dir1">Output directory for Q</param>
    /// <param name="dir2">Output directory for L</param>
    /// <param name="filename">Output file name</param>
    /// <param name="extension">Output file extension</param>
    /// <param name="L">Input tensor field</param>
    /// <param name="N_eigenvector">Successive eigenvalue</param>
    public static void Text_n_field(string dir1, string dir2, string filename, string extension, Lipid_bilayer L, int N_eigenvector)
    {
        System_functions.Check_directory_existence(dir1);
        System_functions.Check_directory_existence(dir2);

        string name = filename + extension;
        double[] S;

        using (StreamWriter writer = new StreamWriter(Path.Combine(dir1, name), false))
        {
            using (StreamWriter writer2 = new StreamWriter(Path.Combine(dir2, name), false))
            {
                for (int i = 0; i < L.Nx; i++)
                {
                    for (int j = 0; j < L.Ny; j++)
                    {
                        for (int k = 0; k < L.Nz; k++)
                        {
                            S = Analysis.Director_field(L, i, j, k, out double[] n1, out double[] n2, N_eigenvector);
                            writer.WriteLine("{0,4}  {1,4}  {2,4}  {3,8:F4}  {4,8:F4}  {5,8:F4}  {6,8:F4}", i, j, k, n1[0], n1[1], n1[2], S[0]);
                            writer2.WriteLine("{0,4}  {1,4}  {2,4}  {3,8:F4}  {4,8:F4}  {5,8:F4}  {6,8:F4}", i, j, k, n1[0], n1[1], n1[2], S[1]);
                        }
                    }
                }
            }
        }
    }

    /// <summary>
    /// Writes the points where the system is of a selected type (e.g. interface, or frozen)
    /// </summary>
    /// <param name="dir">Output directory</param>
    /// <param name="filename">Output file name</param>
    /// <param name="extension">Output file extension</param>
    /// <param name="Q">Input Q tensor</param>
    /// <param name="bitmask_value">Type</param>
    public static void Text_point_type(string dir, string filename, string extension, Q_tensor Q, int bitmask_value)
    {
        System_functions.Check_directory_existence(dir);
        string name = filename + extension;

        using (StreamWriter writer = new StreamWriter(Path.Combine(dir, name), false))
        {
            for (int i = 0; i < Q.Nx; i++)
            {
                for (int j = 0; j < Q.Ny; j++)
                {
                    for (int k = 0; k < Q.Nz; k++)
                    {
                        if ((Q.Q_type[i, j, k] & (bitmask_value)) != 0) { writer.WriteLine("{0,4}  {1,4}  {2,4}", i, j, k); }
                    }
                }
            }
        }
    }

    /// <summary>
    /// Writes the points in the scalar field above the critical value
    /// </summary>
    /// <param name="dir">Output directory</param>
    /// <param name="name">Output file name, including file extension</param>
    /// <param name="field">Input scalar field</param>
    /// <param name="val_critical">Field critical value</param>
    public static void Text_critical_points(string dir, string name, double[,,] field, double val_critical)
    {
        System_functions.Check_directory_existence(dir);

        using (StreamWriter writer = new StreamWriter(Path.Combine(dir, name), false))
        {
            for (int i = 0; i < field.GetLength(0); i++)
            {
                for (int j = 0; j < field.GetLength(1); j++)
                {
                    for (int k = 0; k < field.GetLength(2); k++)
                    {
                        if (field[i, j, k] >= val_critical)
                        {
                            writer.WriteLine("{0,4}  {1,4}  {2,4}", i, j, k);
                        }
                    }
                }
            }
        }
    }

    /// <summary>
    /// Writes the splay-bend and twist parameter fields into a file
    /// </summary>
    /// <param name="dir">Output directory</param>
    /// <param name="filename">Output file name</param>
    /// <param name="extension">Output file extension</param>
    /// <param name="Q">Input Q tensor</param>
    /// <param name="sb_c">Critical value for splay-bend parameter</param>
    /// <param name="tw_c">Critical value for twist parameter</param>
    public static void Text_sb_twist_parameters(string dir, string filename, string extension, Q_tensor Q, double sb_c, double tw_c)
    {
        System_functions.Check_directory_existence(dir);

        string name = filename + extension;
        double[,,] sb = new double[Q.Nx, Q.Ny, Q.Nz];
        double[,,] tw = new double[Q.Nx, Q.Ny, Q.Nz];
        double[,,] sb_neg = new double[Q.Nx, Q.Ny, Q.Nz];
        double[,,] tw_neg = new double[Q.Nx, Q.Ny, Q.Nz];

        using (StreamWriter writer = new StreamWriter(Path.Combine(dir, name), false))
        {
            for (int i = 0; i < Q.Nx; i++)
            {
                for (int j = 0; j < Q.Ny; j++)
                {
                    for (int k = 0; k < Q.Nz; k++)
                    {
                        if ((Q.Q_type[i, j, k] & (Q_tensor.LC)) == 0) { continue; }
                        sb[i, j, k] = Analysis.Splay_bend_parameter(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, Q.Nx, Q.Ny, Q.Nz, i, j, k, Q.P.dx, Q.P.dy, Q.P.dz);
                        tw[i, j, k] = Analysis.Twist_parameter(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, Q.Nx, Q.Ny, Q.Nz, i, j, k, Q.P.dx, Q.P.dy, Q.P.dz);
                        writer.WriteLine("{0,4}  {1,4}  {2,4}  {3,8:F4}  {4,8:F4}", i, j, k, sb[i, j, k], tw[i, j, k]);

                        sb_neg[i, j, k] = -sb[i, j, k];
                        tw_neg[i, j, k] = -tw[i, j, k];
                    }
                }
            }
        }

        name = filename + "_sbplus" + extension;
        Text_critical_points(dir, name, sb, sb_c);
        name = filename + "_sbminus" + extension;
        Text_critical_points(dir, name, sb_neg, sb_c);

        name = filename + "_twplus" + extension;
        Text_critical_points(dir, name, tw, tw_c);
        name = filename + "_twminus" + extension;
        Text_critical_points(dir, name, tw_neg, tw_c);
    }

    /// <summary>
    /// Writes the points in the biaxiality field above the critical value
    /// </summary>
    /// <param name="dir">Output directory</param>
    /// <param name="filename">File name</param>
    /// <param name="extension">Output file extension</param>
    /// <param name="Q">Input tensor field</param>
    /// <param name="val_critical">Field critical value</param>
    public static void Text_critical_beta(string dir, string filename, string extension, Q_tensor Q, double val_critical)
    {
        System_functions.Check_directory_existence(dir);
        string name = filename + extension;
        double beta;

        using (StreamWriter writer = new StreamWriter(Path.Combine(dir, name), false))
        {
            for (int i = 0; i < Q.Nx; i++)
            {
                for (int j = 0; j < Q.Ny; j++)
                {
                    for (int k = 0; k < Q.Nz; k++)
                    {
                        if ((Q.Q_type[i, j, k] & (Q_tensor.LC)) == 0) { continue; }
                        beta = Analysis.Beta(Q.Q1[i, j, k], Q.Q2[i, j, k], Q.Q3[i, j, k], Q.Q4[i, j, k], Q.Q5[i, j, k]);
                        if (beta > val_critical) { writer.WriteLine("{0,4}  {1,4}  {2,4}", i, j, k); }
                    }
                }
            }
        }
    }

    /// <summary>
    /// Writes the points in the biaxiality field above the critical value for the lipids
    /// </summary>
    /// <param name="dir1">Output directory for Q</param>
    /// <param name="dir2">Output directory for L</param>
    /// <param name="filename">Output file name</param>
    /// <param name="extension">Output file extension</param>
    /// <param name="L">Input tensor field</param>
    /// <param name="val_critical">Field critical value</param>
    public static void Text_critical_beta(string dir1, string dir2, string filename, string extension, Lipid_bilayer L, double val_critical)
    {
        System_functions.Check_directory_existence(dir1);
        System_functions.Check_directory_existence(dir2);
        string name = filename + extension;
        double beta;

        using (StreamWriter writer = new StreamWriter(Path.Combine(dir1, name), false))
        {
            for (int i = 0; i < L.Nx; i++)
            {
                for (int j = 0; j < L.Ny; j++)
                {
                    for (int k = 0; k < L.Nz; k++)
                    {
                        beta = Analysis.Beta(L.Q1[i, j, k], L.Q2[i, j, k], L.Q3[i, j, k], L.Q4[i, j, k], L.Q5[i, j, k]);
                        if (beta > val_critical) { writer.WriteLine("{0,4}  {1,4}  {2,4}", i, j, k); }
                        //writer.WriteLine("{0,4}  {1,4}  {2,4}  {3,8:F4}", i, j, k, beta);
                    }
                }
            }
        }

        using (StreamWriter writer = new StreamWriter(Path.Combine(dir2, name), false))
        {
            for (int i = 0; i < L.Nx; i++)
            {
                for (int j = 0; j < L.Ny; j++)
                {
                    for (int k = 0; k < L.Nz; k++)
                    {
                        beta = Analysis.Beta(L.L1[i, j, k], L.L2[i, j, k], L.L3[i, j, k], L.L4[i, j, k], L.L5[i, j, k]);
                        if (beta > val_critical) { writer.WriteLine("{0,4}  {1,4}  {2,4}", i, j, k); }
                        //writer.WriteLine("{0,4}  {1,4}  {2,4}  {3,8:F4}", i, j, k, beta);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Writes the points in the scalar order parameter field below the critical value
    /// </summary>
    /// <param name="dir">Output directory</param>
    /// <param name="filename">Output file name</param>
    /// <param name="extension">Output file extension</param>
    /// <param name="Q">Input tensor field</param>
    /// <param name="val_critical">Field critical value</param>
    public static void Text_critical_S(string dir, string filename, string extension, Q_tensor Q, double val_critical)
    {
        System_functions.Check_directory_existence(dir);
        string name = filename + extension;
        double S;

        using (StreamWriter writer = new StreamWriter(Path.Combine(dir, name), false))
        {
            for (int i = 0; i < Q.Nx; i++)
            {
                for (int j = 0; j < Q.Ny; j++)
                {
                    for (int k = 0; k < Q.Nz; k++)
                    {
                        S = Analysis.Director_field(Q, i, j, k, out double[] n, 2);
                        if (S < val_critical) { writer.WriteLine("{0,4}  {1,4}  {2,4}", i, j, k); }
                        //writer.WriteLine("{0,4}  {1,4}  {2,4}  {3,8:F4}", i, j, k, beta);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Writes the points in the lipid scalar order parameter field below the critical value
    /// </summary>
    /// <param name="dir1">Output directory for Q</param>
    /// <param name="dir2">Output directory for L</param>
    /// <param name="filename">Output file name</param>
    /// <param name="extension">Output file extension</param>
    /// <param name="L">Input tensor field</param>
    /// <param name="val_critical">Field critical value</param>
    /// <param name="N_eigenvector">Successive eigenvalue</param>
    public static void Text_critical_S(string dir1, string dir2, string filename, string extension, Lipid_bilayer L, double val_critical, int N_eigenvector)
    {
        System_functions.Check_directory_existence(dir1);
        System_functions.Check_directory_existence(dir2);
        string name = filename + extension;
        double[] S;

        using (StreamWriter writer = new StreamWriter(Path.Combine(dir1, name), false))
        {
            using (StreamWriter writer2 = new StreamWriter(Path.Combine(dir2, name), false))
            {
                for (int i = 0; i < L.Nx; i++)
                {
                    for (int j = 0; j < L.Ny; j++)
                    {
                        for (int k = 0; k < L.Nz; k++)
                        {
                            S = Analysis.Director_field(L, i, j, k, out double[] n1, out double[] n2, N_eigenvector);
                            if (S[0] < val_critical) { writer.WriteLine("{0,4}  {1,4}  {2,4}", i, j, k); }
                            if (S[1] < val_critical) { writer2.WriteLine("{0,4}  {1,4}  {2,4}", i, j, k); }
                            //writer.WriteLine("{0,4}  {1,4}  {2,4}  {3,8:F4}", i, j, k, beta);
                        }
                    }
                }
            }
        }
    }

    /// <summary>
    /// Creates an .md file containing the simulation parameters
    /// </summary>
    /// <param name="Q">Input tensor field</param>
    public static void Text_parameters_output(Q_tensor Q)
    {
        using (StreamWriter writer = new StreamWriter("Parameters.md", false))
        {
            writer.WriteLine("%YAML 1.2");
            writer.WriteLine("---");
            writer.WriteLine("# System size");
            writer.WriteLine("Nx: {0}", Q.Nx);
            writer.WriteLine("Ny: {0}", Q.Ny);
            writer.WriteLine("Nz: {0}", Q.Nz);
            writer.WriteLine("a: {0}", Q.P.a);
            writer.WriteLine("R_min: {0}", Q.P.Rmin);
            writer.WriteLine("R_max: {0}", Q.P.Rmax);
            writer.WriteLine("# Cell conditions");
            writer.WriteLine("t: {0}", Q.P.t);
            writer.WriteLine("w: {0}", Q.P.w);
            writer.WriteLine("delta_eps: {0}", Q.P.delta_eps);
            writer.WriteLine("delta_mu: {0}", Q.P.delta_mu);
            writer.WriteLine("# Elastic constants");
            writer.WriteLine("L1: {0}", Q.P.L1);
            writer.WriteLine("L2: {0}", Q.P.L2);
            writer.WriteLine("L3: {0}", Q.P.L3);
            writer.WriteLine("L_chiral: {0}", Q.P.L_chiral);
            writer.WriteLine("itmax: {0}", Q.P.itmax);
            writer.WriteLine("dt: {0}", Q.P.dt);
            writer.WriteLine("gamma: {0}", Q.P.gamma);
            writer.WriteLine("kor: {0}", Q.P.kor);
            writer.WriteLine("eps: {0}", Q.P.eps);
            writer.WriteLine("...");
            writer.WriteLine();
        }
    }

    /// <summary>
    /// Creates an .md file containing the lipid simulation parameters
    /// </summary>
    /// <param name="L">Input tensor field</param>
    public static void Text_parameters_output(Lipid_bilayer L)
    {
        using (StreamWriter writer = new StreamWriter("Parameters.md", false))
        {
            writer.WriteLine("%YAML 1.2");
            writer.WriteLine("---");
            writer.WriteLine("# System size");
            writer.WriteLine("Nx: {0}", L.Nx);
            writer.WriteLine("Ny: {0}", L.Ny);
            writer.WriteLine("Nz: {0}", L.Nz);
            writer.WriteLine("a: {0}", L.P.a);
            writer.WriteLine("R_min: {0}", L.P.Rmin);
            writer.WriteLine("R_max: {0}", L.P.Rmax);
            writer.WriteLine("# Cell conditions");
            writer.WriteLine("t: {0}", L.P.t);
            writer.WriteLine("rho: {0}", L.rho);
            writer.WriteLine("xi: {0}", L.xi);
            writer.WriteLine("xi_0: {0}", L.xi_0);
            writer.WriteLine("# Elastic constants");
            writer.WriteLine("L1: {0}", L.P.L1);
            writer.WriteLine("L2: {0}", L.P.L2);
            writer.WriteLine("L3: {0}", L.P.L3);
            writer.WriteLine("L_chiral: {0}", L.P.L_chiral);
            writer.WriteLine("k_c: {0}", L.k_c);
            writer.WriteLine("itmax: {0}", L.P.itmax);
            writer.WriteLine("dt: {0}", L.P.dt);
            writer.WriteLine("gamma: {0}", L.P.gamma);
            writer.WriteLine("kor: {0}", L.P.kor);
            writer.WriteLine("eps: {0}", L.P.eps);
            writer.WriteLine("...");
            writer.WriteLine();
        }
    }

    /// <summary>
    /// Creates an .md file containing the simulation parameters
    /// </summary>
    /// <param name="dir">Output directory</param>
    /// <param name="filename">Output file name</param>
    /// <param name="Q">Input tensor field</param>
    public static void Text_parameters_output(string dir, string filename, Q_tensor Q)
    {
        System_functions.Check_directory_existence(dir);

        using (StreamWriter writer = new StreamWriter(Path.Combine(dir, filename), false))
        {
            writer.WriteLine("%YAML 1.2");
            writer.WriteLine("---");
            writer.WriteLine("# System size");
            writer.WriteLine("Nx: {0}", Q.Nx);
            writer.WriteLine("Ny: {0}", Q.Ny);
            writer.WriteLine("Nz: {0}", Q.Nz);
            writer.WriteLine("a: {0}", Q.P.a);
            writer.WriteLine("R_min: {0}", Q.P.Rmin);
            writer.WriteLine("R_max: {0}", Q.P.Rmax);
            writer.WriteLine("# Cell conditions");
            writer.WriteLine("t: {0}", Q.P.t);
            writer.WriteLine("w: {0}", Q.P.w);
            writer.WriteLine("delta_eps: {0}", Q.P.delta_eps);
            writer.WriteLine("delta_mu: {0}", Q.P.delta_mu);
            writer.WriteLine("# Elastic constants");
            writer.WriteLine("L1: {0}", Q.P.L1);
            writer.WriteLine("L2: {0}", Q.P.L2);
            writer.WriteLine("L3: {0}", Q.P.L3);
            writer.WriteLine("L_chiral: {0}", Q.P.L_chiral);
            writer.WriteLine("...");
        }
    }

    /// <summary>
    /// Creates an .md file containing the lipid simulation parameters
    /// </summary>
    /// <param name="dir">Output directory</param>
    /// <param name="filename">Output file name</param>
    /// <param name="L">Input tensor field</param>
    public static void Text_parameters_output(string dir, string filename, Lipid_bilayer L)
    {
        System_functions.Check_directory_existence(dir);

        using (StreamWriter writer = new StreamWriter(Path.Combine(dir, filename), false))
        {
            writer.WriteLine("%YAML 1.2");
            writer.WriteLine("---");
            writer.WriteLine("# System size");
            writer.WriteLine("Nx: {0}", L.Nx);
            writer.WriteLine("Ny: {0}", L.Ny);
            writer.WriteLine("Nz: {0}", L.Nz);
            writer.WriteLine("a: {0}", L.P.a);
            writer.WriteLine("R_min: {0}", L.P.Rmin);
            writer.WriteLine("R_max: {0}", L.P.Rmax);
            writer.WriteLine("# Cell conditions");
            writer.WriteLine("t: {0}", L.P.t);
            writer.WriteLine("rho: {0}", L.rho);
            writer.WriteLine("xi: {0}", L.xi);
            writer.WriteLine("xi_0: {0}", L.xi_0);
            writer.WriteLine("# Elastic constants");
            writer.WriteLine("L1: {0}", L.P.L1);
            writer.WriteLine("L2: {0}", L.P.L2);
            writer.WriteLine("L3: {0}", L.P.L3);
            writer.WriteLine("L_chiral: {0}", L.P.L_chiral);
            writer.WriteLine("k_c: {0}", L.k_c);
            writer.WriteLine("...");
        }
    }

    /// <summary>
    /// Creates an .md file containing the interferometry parameters
    /// </summary>
    /// <param name="Nx">Size in x</param>
    /// <param name="Ny">Size in y</param>
    /// <param name="Nz">Size in z</param>
    /// <param name="d">Cell thickness</param>
    /// <param name="lambda">Light wavelength</param>
    /// <param name="n_o">Ordinary refractive index</param>
    /// <param name="n_e">Extraordinary refractive index</param>
    /// <param name="eps">Error tolerance</param>
    /// <param name="beta0">Angle of polarizer for incident light</param>
    /// <param name="beta1">Angle of polarizer for exit light</param>
    /// <param name="I_x">Number of interpolation point in x</param>
    /// <param name="I_y">Number of interpolation point in y</param>
    /// <param name="I_z">Number of interpolation point in z</param>
    public static void Text_interferometrty_parameters_output(int Nx, int Ny, int Nz, double d, double lambda, double n_o, double n_e, double eps, 
                                                        double beta0, double beta1, int I_x, int I_y, int I_z)
    {
        using (StreamWriter writer = new StreamWriter("POM_parameters.md", false))
        {
            writer.WriteLine("---");
            writer.WriteLine("Nx: {0}", Nx);
            writer.WriteLine("Ny: {0}", Ny);
            writer.WriteLine("Nz: {0}", Nz);
            writer.WriteLine("d: {0}", d);
            writer.WriteLine("lambda: {0}", lambda);
            writer.WriteLine("n_o: {0}", n_o);
            writer.WriteLine("n_e: {0}", n_e);
            writer.WriteLine("eps: {0}", eps);
            writer.WriteLine("beta0: {0}", beta0);
            writer.WriteLine("beta1: {0}", beta1);
            writer.WriteLine("I_x: {0}", I_x);
            writer.WriteLine("I_y: {0}", I_y);
            writer.WriteLine("I_z: {0}", I_z);
            writer.WriteLine("---");
            writer.WriteLine();
        }
    }

}
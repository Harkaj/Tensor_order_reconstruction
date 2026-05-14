using System;
using System.IO;
using System.Numerics;

namespace Class_library;

public static class IO_functions
{
    #region Input functions

    /// <summary>
    /// Determines size of 3D array from input file
    /// </summary>
    /// <param name="datoteka">Array from input file</param>
    /// <param name="Nx">Output size in x</param>
    /// <param name="Ny">Output size in y</param>
    /// <param name="Nz">Output size in z</param>
    public static void Determine_size_3D(string[] datoteka, out int Nx, out int  Ny, out int Nz)
    {
        string[] data;
        string[] separators = { "\t", " " };

        int ii, jj, kk;

        Nx = 0; Ny = 0; Nz = 0;
        for (int i = 0; i < datoteka.Length; i++)
        {
            data = datoteka[i].Split(separators, StringSplitOptions.RemoveEmptyEntries);

            ii = int.Parse(data[0]);
            jj = int.Parse(data[1]);
            kk = int.Parse(data[2]);

            if (ii > Nx) { Nx = ii; }
            if (jj > Ny) { Ny = jj; }
            if (kk > Nz) { Nz = kk; }
        }
        Nx++; Ny++; Nz++;
    }

    /// <summary>
    /// Fills array with values from file
    /// </summary>
    /// <param name="datoteka">String array from file</param>
    /// <param name="array">Numeric array</param>
    /// <param name="Nx">Size in x</param>
    /// <param name="Ny">Size in y</param>
    /// <param name="Nz">Size in z</param>
    /// <param name="is_nematic">True for nematic</param>
    public static double[,,,] Fill_array_3D_vector(string[] datoteka, int Nx, int Ny, int Nz, bool is_nematic)
    {
        string[] data;
        string[] separators = { "\t", " " };
        double[,,,] array = new double[Nx, Ny, Nz, 3];

        int ii, jj, kk;

        for (int i = 0; i < datoteka.Length; i++)
        {
            data = datoteka[i].Split(separators, StringSplitOptions.RemoveEmptyEntries);

            ii = int.Parse(data[0]);
            jj = int.Parse(data[1]);
            kk = int.Parse(data[2]);

            array[ii, jj, kk, 0] = double.Parse(data[3]);
            array[ii, jj, kk, 1] = double.Parse(data[4]);
            array[ii, jj, kk, 2] = double.Parse(data[5]);

            if (is_nematic && array[ii, jj, kk, 0] < 0.0)
            {
                array[ii, jj, kk, 0] = -array[ii, jj, kk, 0];
                array[ii, jj, kk, 1] = -array[ii, jj, kk, 1];
                array[ii, jj, kk, 2] = -array[ii, jj, kk, 2];
            }
        }

        return array;
    }

    /// <summary>
    /// Parse system size from input file
    /// </summary>
    /// <param name="file">Input file name</param>
    /// <param name="Nx">Size in x</param>
    /// <param name="Ny">Size in y</param>
    public static void Parse_system_size(string file, out int Nx, out int Ny)
    {
        string[] data;
        string[] separators = { "\t", " ", ":"};

        Nx = 0; Ny = 0; 
        foreach (string line in File.ReadLines(file))
        {
            data = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            switch (data[0])
            {
                case "Nx":
                    Nx = int.Parse(data[1]);
                    break;
                case "Ny":
                    Ny = int.Parse(data[1]);
                    break;
            }
            if (line == "...") { break; }
        }  
    }
    
    /// <summary>
    /// Parse system size from input file
    /// </summary>
    /// <param name="file">Input file name</param>
    /// <param name="Nx">Size in x</param>
    /// <param name="Ny">Size in y</param>
    /// <param name="Nz">Size in z</param>
    public static void Parse_system_size(string file, out int Nx, out int Ny, out int Nz)
    {
        string[] data;
        string[] separators = { "\t", " ", ":"};

        Nx = 0; Ny = 0; Nz = 0; 
        foreach (string line in File.ReadLines(file))
        {
            data = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            switch (data[0])
            {
                case "Nx":
                    Nx = int.Parse(data[1]);
                    break;
                case "Ny":
                    Ny = int.Parse(data[1]);
                    break;
                case "Nz":
                    Nz = int.Parse(data[1]);
                    break;
            }
            if (line == "...") { break; }
        }  
    }
    
    /// <summary>
    /// Parse interferometry parameters from input file
    /// </summary>
    /// <param name="file">Input file</param>
    /// <param name="Nx">Size in x</param>
    /// <param name="Ny">Size in y</param>
    /// <param name="Nz">Size in z</param>
    /// <param name="d">Real cell thickness</param>
    /// <param name="lambda">Wavelength</param>
    /// <param name="n_o">Ordinary refraction index</param>
    /// <param name="n_e">Extraordinary refraction index</param>
    /// <param name="I_x">Number of interpolated points in x</param>
    /// <param name="I_y">Number of interpolated points in y</param>
    /// <param name="I_z">Number of interpolated points in z</param>
    /// <param name="beta0">Angle of first polarizer</param>
    /// <param name="beta1">Angle of second polarizer</param>
    /// <param name="eps">Error</param>
    public static void Parse_POM_parameters(string file, out int Nx, out int Ny, out int Nz, out double d, out double lambda, out double n_o, out double n_e, 
                                            out int I_x, out int I_y, out int I_z, out double beta0, out double beta1, out double eps)
    {
        Parse_system_size(file, out Nx, out Ny, out Nz);

        string[] data;
        string[] separators = { "\t", " ", ":"};

        d = 0.0; lambda = 0.0; n_o = 0.0; n_e = 0.0;
        beta0 = 0.0; beta1 = 0.0; eps = 0.0;
        I_x = 0; I_y = 0; I_z = 0;
        foreach(string line in File.ReadLines(file))
        {
            data = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            switch (data[0])
            {
                case "d":
                    d = double.Parse(data[1]);
                    break;
                case "lambda":
                    lambda = double.Parse(data[1]);
                    break;
                case "n_o":
                    n_o = double.Parse(data[1]);
                    break;
                case "n_e":
                    n_e = double.Parse(data[1]);
                    break;
                case "beta0":
                    beta0 = double.Parse(data[1]) * Math.PI / 180.0;
                    break;
                case "beta1":
                    beta1 = double.Parse(data[1]) * Math.PI / 180.0;
                    break;
                case "eps":
                    eps = double.Parse(data[1]);
                    break;
                case "I_x":
                    I_x = int.Parse(data[1]);
                    break;
                case "I_y":
                    I_y = int.Parse(data[1]);
                    break;
                case "I_z":
                    I_z = int.Parse(data[1]);
                    break;
            }
            if (line == "...") { break; }
        }
    }

    public static void Parse_output_settings(string file, out bool overwrite, out string plane, out int n_plane, out int skip_points)
    {
        string[] data;
        string[] separators = { "\t", " ", ":"};

        plane = ""; overwrite = false;
        n_plane = 0; skip_points = 1;

        foreach (string line in File.ReadAllLines(file))
        {
            data = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            switch (data[0])
            {
                case "plane":
                    plane = data[1];
                    break;
                case "overwrite":
                    overwrite = bool.Parse(data[1]);
                    break;
                case "n_plane":
                    n_plane = int.Parse(data[1]);
                    break;
                case "skip_points":
                    skip_points = int.Parse(data[1]);
                    break;
            }
        }
    }

    /// <summary>
    /// Parse simulation parameters from input file
    /// </summary>
    /// <param name="file">Input file</param>
    /// <param name="itmax">Number of iterations</param>
    /// <param name="eps">Error</param>
    /// <param name="kor">Minimization factor</param>
    /// <param name="R_min">Start od cell</param>
    /// <param name="R_max">End of cell</param>
    /// <param name="a">Cell thickness</param>
    /// <param name="t">Dimensionless temperature</param>
    /// <param name="w">Anchoring strength</param>
    /// <param name="dt">Time step</param>
    /// <param name="gamma">Viscosity</param>
    /// <param name="K1">First elastic constant</param>
    /// <param name="K2">Second elastic constant</param>
    /// <param name="K3">Third elastic constant</param>
    /// <param name="L_chiral">Chirality elastic constant</param>
    /// <param name="delta_eps">Dielectric constant anisotropy</param>
    /// <param name="delta_mu">Diamagnetic constant anisotropy</param>
    public static void Parse_parameters(string file, out int itmax, out int it_out, out double eps, out double kor, out double R_min, out double R_max, out double a, out double t, 
                                                out double w, out double dt, out double gamma, out double K1, out double K2, out double K3, out double L_chiral, out double delta_eps, out double delta_mu)
    {
        string[] data;
        string[] separators = { "\t", " ", ":"};

        itmax = 0; it_out = 0;
        eps = 0.0; kor = 0.0; R_min = 0.0; R_max = 0.0;
        a = 0.0; t = 0.0; w = 0.0; dt = 0.0; gamma = 0.0;
        K1 = 0.0; K2 = 0.0; K3 = 0.0; L_chiral = 0.0;
        delta_eps = 0.0; delta_mu = 0.0;

        foreach(string line in File.ReadLines(file))
        {
            data = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            switch (data[0])
            {
                case "itmax":
                    itmax = int.Parse(data[1]);
                    break;
                case "it_out":
                    it_out = int.Parse(data[1]);
                    break;
                case "eps":
                    eps = double.Parse(data[1]);
                    break;
                case "kor":
                    kor = double.Parse(data[1]);
                    break;
                case "R_min":
                    R_min = double.Parse(data[1]);
                    break;
                case "R_max":
                    R_max = double.Parse(data[1]);
                    break;
                case "a":
                    a = double.Parse(data[1]);
                    break;
                case "t":
                    t = double.Parse(data[1]);
                    break;
                case "w":
                    w = double.Parse(data[1]);
                    break;
                case "dt":
                    dt = double.Parse(data[1]);
                    break;
                case "gamma":
                    gamma = double.Parse(data[1]);
                    break;
                case "K1":
                    K1 = double.Parse(data[1]);
                    break;
                case "K2":
                    K2 = double.Parse(data[1]);
                    break;
                case "K3":
                    K3 = double.Parse(data[1]);
                    break;
                case "L_chiral":
                    L_chiral = double.Parse(data[1]);
                    break;
                case "delta_eps":
                    delta_eps = double.Parse(data[1]);
                    break;
                case "delta_mu":
                    delta_mu = double.Parse(data[1]);
                    break;
            }
            if (line == "...") { break; }
        }
    }
    
    public static void Parse_settings(string file, out bool new_Q, out bool insert, out bool topbottom, out bool overwrite_I, out double E_val, out double B_val, 
                                    out string bulk, out string upper, out string lower, out string sides, out double phi0_bulk, out double phi0_upper, out double phi0_lower)
    {
        string[] data;
        string[] separators = { "\t", " ", ":"};

        topbottom = true; insert = false; overwrite_I = false; new_Q = false;
        bulk = ""; upper = ""; lower= ""; sides = "";
        phi0_bulk = 0.0; phi0_upper = 0.0; phi0_lower = 0.0;
        E_val = 0.0; B_val = 0.0;

        foreach (string line in File.ReadAllLines(file))
        {
            data = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            switch (data[0])
            {
                case "new_Q":
                    new_Q = bool.Parse(data[1]);
                    break;
                case "insert":
                    insert = bool.Parse(data[1]);
                    break;
                case "topbottom":
                    topbottom = bool.Parse(data[1]);
                    break;
                case "overwrite_I":
                    overwrite_I = bool.Parse(data[1]);
                    break;
                case "bulk":
                    bulk = data[1];
                    break;
                case "upper":
                    upper = data[1];
                    break;
                case "lower":
                    lower = data[1];
                    break;
                case "sides":
                    sides = data[1];
                    break;
                case "phi0_bulk":
                    phi0_bulk = double.Parse(data[1]) * Math.PI / 180.0;
                    break;
                case "phi0_upper":
                    phi0_upper = double.Parse(data[1]) * Math.PI / 180.0;
                    break;
                case "phi0_lower":
                    phi0_lower = double.Parse(data[1]) * Math.PI / 180.0;
                    break;
                case "E":
                    E_val = double.Parse(data[1]);
                    break;
                case "B":
                    B_val = double.Parse(data[1]);
                    break;
            }
            if (line == "...") { break; }
        }
    }

    public static void Parse_settings(string file, out bool new_Q, out string sides, out double rho, out double k_c, out double k_e, out double xi, out double xi_0)
    {
        string[] data;
        string[] separators = { "\t", " ", ":"};

        new_Q = false; sides = ""; rho = 0.0;
        k_c = 0.0; k_e = 0.0; xi = 0.0; xi_0 = 0.0;

        foreach (string line in File.ReadAllLines(file))
        {
            data = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            switch (data[0])
            {
                case "new_Q":
                    new_Q = bool.Parse(data[1]);
                    break;
                case "sides":
                    sides = data[1];
                    break;
                case "rho":
                    rho = double.Parse(data[1]);
                    break;
                case "k_c":
                    k_c = double.Parse(data[1]);
                    break;
                case "k_e":
                    k_e = double.Parse(data[1]);
                    break;
                case "xi":
                    xi = double.Parse(data[1]);
                    break;
                case "xi_0":
                    xi_0 = double.Parse(data[1]);
                    break;
            }
            if (line == "...") { break; }
        }
    }

    public static void Parse_defect_settings(string file, string array_name, out double[,] defects_array)
    {
        string[] data;
        string[] separators = { "\t", " ", ":", ",", "[", "]" };

        string[] datoteka = File.ReadAllLines(file);
        int line_defects = 0;

        for (int i = 0; i < datoteka.Length; i++)
        {
            data = datoteka[i].Split(separators, StringSplitOptions.RemoveEmptyEntries);
            if (data[0] == array_name) { line_defects = i; }
        }
        defects_array = new double[int.Parse(datoteka[line_defects]), 3];

        for (int i = 0; i < defects_array.GetLength(0); i++)
        {
            data = datoteka[line_defects + 2 + i].Split(separators, StringSplitOptions.RemoveEmptyEntries);
            defects_array[i, 0] = double.Parse(data[0]);
            defects_array[i, 1] = double.Parse(data[1]);
            defects_array[i, 2] = double.Parse(data[2]);
        }
    }

    public static Q_tensor.Surface_defect[] Parse_defect_settings(string file, string array_name)
    {
        string[] data;
        string[] separators = { "\t", " ", ":", ",", "[", "]" };

        string[] datoteka = File.ReadAllLines(file);
        int index = 0;
        int line_defects = 0;

        foreach (string line in File.ReadLines(file))
        {
            data = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            index++;
            if (data == null || data.Length == 0) { continue; }
            if (data[0] == array_name) { line_defects = int.Parse(data[1]); break; }
        }
        Q_tensor.Surface_defect[] array = new Q_tensor.Surface_defect[line_defects];

        for (int i = 0; i < line_defects; i++)
        {
            data = datoteka[index + 1 + i].Split(separators, StringSplitOptions.RemoveEmptyEntries);
            array[i].d_x = int.Parse(data[1]);
            array[i].d_y = int.Parse(data[2]);
            array[i].d_m = double.Parse(data[3]);
        }

        return array;
    }
    
    public static void Parse_field_settings(string file, int E_or_B, out bool is_homogeneous, out double F_theta, out double F_phi)
    {
        string[] data;
        string[] separators = { "\t", " ", ":"};

        is_homogeneous = true;
        F_theta = 0.0; F_phi = 0.0;

        foreach (string line in File.ReadLines(file))
        {
            data = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            if (E_or_B == 0)
            {
                switch (data[0])
                {
                    case "E_homogeneous":
                        is_homogeneous = bool.Parse(data[1]);
                        break;
                    case "E_theta":
                        F_theta = double.Parse(data[1]) * Math.PI / 180.0;
                        break;
                    case "E_phi":
                        F_phi = double.Parse(data[1]) * Math.PI / 180.0;
                        break;
                }
            }
            else if (E_or_B == 1)
            {
                switch (data[0])
                {
                    case "B_homogeneous":
                        is_homogeneous = bool.Parse(data[1]);
                        break;
                    case "B_theta":
                        F_theta = double.Parse(data[1]) * Math.PI / 180.0;
                        break;
                    case "B_phi":
                        F_phi = double.Parse(data[1]) * Math.PI / 180.0;
                        break;
                }
            }
            if (line == "...") { break; }
        }
    }

    public static void Parse_insert_settings(string file, out string type, out int size1, out int size2, out int c_x, out int c_y, out int c_z)
    {
        string[] data;
        string[] separators = { "\t", " ", ":"};

        type = ""; size1 = 0; size2 = 0;
        c_x = 0; c_y = 0; c_z = 0;

        foreach (string line in File.ReadAllLines(file))
        {
            data = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            switch (data[0])
            {
                case "type":
                    type = data[1];
                    break;
                case "size1":
                    size1 = int.Parse(data[1]);
                    break;
                case "size2":
                    size2 = int.Parse(data[1]);
                    break;
                case "c_x":
                    c_x = int.Parse(data[1]);
                    break;
                case "c_y":
                    c_y = int.Parse(data[1]);
                    break;
                case "c_z":
                    c_z = int.Parse(data[1]);
                    break;
            }
            if (line == "...") { break; }
        }
    }

    public static string Determine_minimization_method(string file)
    {
        string[] data;
        string[] separators = { "\t", " ", ":"};

        foreach (string line in File.ReadLines(file))
        {
            data = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            if (data[0] == "method") { return data[1]; }
            if (line == "...") { return ""; }
        }
        return "";
    }

    /// <summary>
    /// Fills the 3D tensor field with data provided
    /// </summary>
    /// <param name="file">Input file name</param>
    /// <param name="Q_type">State of point</param>
    /// <param name="Q1">Q tensor 1</param>
    /// <param name="Q2">Q tensor 2</param>
    /// <param name="Q3">Q tensor 3</param>
    /// <param name="Q4">Q tensor 4</param>
    /// <param name="Q5">Q tensor 5</param>
    public static void Fill_3D_Q_tensor_unsafe(string file, int[,,] Q_type, double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5)
    {
        string[] data;
        string[] separators = { "\t", " " };
        int ii, jj, kk;
        string[] datoteka = File.ReadAllLines(file);

        for (int i = 0; i < datoteka.Length; i++)
        {
            data = datoteka[i].Split(separators, StringSplitOptions.RemoveEmptyEntries);

            ii = int.Parse(data[0]);
            jj = int.Parse(data[1]);
            kk = int.Parse(data[2]);

            Q1[ii, jj, kk] = double.Parse(data[3]);
            Q2[ii, jj, kk] = double.Parse(data[4]);
            Q3[ii, jj, kk] = double.Parse(data[5]);
            Q4[ii, jj, kk] = double.Parse(data[6]);
            Q5[ii, jj, kk] = double.Parse(data[7]);

            Q_type[ii, jj, kk] = int.Parse(data[8]);            
        }
    }

    /// <summary>
    /// Fills the 3D tensor field with data provided from input file
    /// </summary>
    /// <param name="file">Input file name</param>
    /// <param name="Nx">Size in x</param>
    /// <param name="Ny">Size in y</param>
    /// <param name="Nz">Size in z</param>
    /// <param name="Q_type">State of point</param>
    /// <param name="Q1">Q tensor 1</param>
    /// <param name="Q2">Q tensor 2</param>
    /// <param name="Q3">Q tensor 3</param>
    /// <param name="Q4">Q tensor 4</param>
    /// <param name="Q5">Q tensor 5</param>
    public static void Fill_3D_Q_tensor(string file, int Nx, int Ny, int Nz, int[,,] Q_type, double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5)
    {
        string[] data;
        string[] separators = { "\t", " " };
        int ii, jj, kk, Nx_test, Ny_test, Nz_test;
        bool parameters = true;

        ii = 0; jj = 0; kk = 0;
        foreach (string line in File.ReadLines(file))
        {
            data = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            if (parameters) 
            {
                switch (line)
                {
                    case "Nx":
                        Nx_test = int.Parse(data[1]);
                        if (Nx != Nx_test) { throw new Exception("Sizes in x do not match!"); }
                        break;
                    case "Ny":
                        Ny_test = int.Parse(data[1]);
                        if (Ny != Ny_test) { throw new Exception("Sizes in y do not match!"); }
                        break;
                    case "Nz":
                        Nz_test = int.Parse(data[1]);
                        if (Nz != Nz_test) { throw new Exception("Sizes in z do not match!"); }
                        break;
                }
                if (line == "...") { parameters = false; }
                continue; 
            }
            if (line == null || line.Length == 0) { continue; }

            Q1[ii, jj, kk] = double.Parse(data[0]);
            Q2[ii, jj, kk] = double.Parse(data[1]);
            Q3[ii, jj, kk] = double.Parse(data[2]);
            Q4[ii, jj, kk] = double.Parse(data[3]);
            Q5[ii, jj, kk] = double.Parse(data[4]);

            Q_type[ii, jj, kk] = int.Parse(data[5]);

            kk++;
            if (kk == Nz) { jj++; kk = 0; }
            if (jj == Ny) { ii++; jj = 0; }
            if (ii == Nx) { ii = 0; }          
        }
    }

    /// <summary>
    /// Fills the 3D tensor field with data provided from input file
    /// </summary>
    /// <param name="file">Input file name</param>
    /// <param name="Nx">Size in x</param>
    /// <param name="Ny">Size in y</param>
    /// <param name="Nz">Size in z</param>
    /// <param name="Q_type">State of point</param>
    /// <param name="Q1">Q tensor 1</param>
    /// <param name="Q2">Q tensor 2</param>
    /// <param name="Q3">Q tensor 3</param>
    /// <param name="Q4">Q tensor 4</param>
    /// <param name="Q5">Q tensor 5</param>
    /// <param name="L1">L tensor 1</param>
    /// <param name="L2">L tensor 2</param>
    /// <param name="L3">L tensor 3</param>
    /// <param name="L4">L tensor 4</param>
    /// <param name="L5">L tensor 5</param>
    /// <exception cref="Exception"></exception>
    public static void Fill_3D_Q_tensor(string file, int Nx, int Ny, int Nz, int[,,] Q_type, double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5,
                                        double[,,] L1, double[,,] L2, double[,,] L3, double[,,] L4, double[,,] L5)
    {
        string[] data;
        string[] separators = { "\t", " " };
        int ii, jj, kk, Nx_test, Ny_test, Nz_test;
        bool parameters = true;

        ii = 0; jj = 0; kk = 0;
        foreach (string line in File.ReadLines(file))
        {
            data = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            if (parameters) 
            {
                switch (line)
                {
                    case "Nx":
                        Nx_test = int.Parse(data[1]);
                        if (Nx != Nx_test) { throw new Exception("Sizes in x do not match!"); }
                        break;
                    case "Ny":
                        Ny_test = int.Parse(data[1]);
                        if (Ny != Ny_test) { throw new Exception("Sizes in y do not match!"); }
                        break;
                    case "Nz":
                        Nz_test = int.Parse(data[1]);
                        if (Nz != Nz_test) { throw new Exception("Sizes in z do not match!"); }
                        break;
                }
                if (line == "...") { parameters = false; }
                continue; 
            }
            if (line == null || line.Length == 0) { continue; }

            Q1[ii, jj, kk] = double.Parse(data[0]);
            Q2[ii, jj, kk] = double.Parse(data[1]);
            Q3[ii, jj, kk] = double.Parse(data[2]);
            Q4[ii, jj, kk] = double.Parse(data[3]);
            Q5[ii, jj, kk] = double.Parse(data[4]);

            L1[ii, jj, kk] = double.Parse(data[5]);
            L2[ii, jj, kk] = double.Parse(data[6]);
            L3[ii, jj, kk] = double.Parse(data[7]);
            L4[ii, jj, kk] = double.Parse(data[8]);
            L5[ii, jj, kk] = double.Parse(data[9]);

            Q_type[ii, jj, kk] = int.Parse(data[10]);

            kk++;
            if (kk == Nz) { jj++; kk = 0; }
            if (jj == Ny) { ii++; jj = 0; }
            if (ii == Nx) { ii = 0; }          
        }
    }

    /// <summary>
    /// Fills the 3D tensor field with data provided from input file
    /// </summary>
    /// <param name="file">Input file name</param>
    /// <param name="Q_type">State of point</param>
    /// <param name="Q1">Q tensor 1</param>
    /// <param name="Q2">Q tensor 2</param>
    /// <param name="Q3">Q tensor 3</param>
    /// <param name="Q4">Q tensor 4</param>
    /// <param name="Q5">Q tensor 5</param>
    public static void Fill_3D_Q_tensor(string file, int[,,] Q_type, double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5)
    {
        string[] data;
        string[] separators = { "\t", " ", ":"};
        int Nx, Ny, Nz, Nx_test, Ny_test, Nz_test, ii, jj, kk;
        bool parameters = true;

        ii = 0; jj = 0; kk = 0;
        Nx = Q_type.GetLength(0); Nx_test = Nx;
        Ny = Q_type.GetLength(1); Ny_test = Ny;
        Nz = Q_type.GetLength(2); Nz_test = Nz;
        foreach (string line in File.ReadLines(file))
        {
            data = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            if (parameters) 
            {
                switch (data[0])
                {
                    case "Nx":
                        Nx = int.Parse(data[1]);
                        if (Nx != Nx_test) { throw new Exception("Sizes in x do not match!"); }
                        break;
                    case "Ny":
                        Ny = int.Parse(data[1]);
                        if (Ny != Ny_test) { throw new Exception("Sizes in y do not match!"); }
                        break;
                    case "Nz":
                        Nz = int.Parse(data[1]);
                        if (Nz != Nz_test) { throw new Exception("Sizes in z do not match!"); }
                        break;
                }
                if (line == "...") { parameters = false; }
                continue; 
            }
            if (line == null || line.Length == 0) { continue; }

            Q1[ii, jj, kk] = double.Parse(data[0]);
            Q2[ii, jj, kk] = double.Parse(data[1]);
            Q3[ii, jj, kk] = double.Parse(data[2]);
            Q4[ii, jj, kk] = double.Parse(data[3]);
            Q5[ii, jj, kk] = double.Parse(data[4]);

            Q_type[ii, jj, kk] = int.Parse(data[5]);

            kk++;
            if (kk == Nz) { jj++; kk = 0; }
            if (jj == Ny) { ii++; jj = 0; }
            if (ii == Nx) { ii = 0; }          
        }
    }

    #endregion
    
    #region POVray output functions

    /// <summary>
    /// Creates .pov and .ini files for creating multiple POVray scripts
    /// </summary>
    /// <param name="dir">Location for the files</param>
    /// <param name="N_files">Number of files</param>
    public static void POVray_ini_script(string dir, int N_files)
    {
        System_functions.Check_directory_existence(dir);

        using (StreamWriter writer = new StreamWriter(Path.Combine(dir, "Script.ini"), false))
        {
            writer.WriteLine("Input_File_Name=Script.pov");
            writer.WriteLine();
            writer.WriteLine("; these are the default values");
            writer.WriteLine("Initial_Clock=0.000");
            writer.WriteLine("Final_CLock=1.000");
            writer.WriteLine("Antialias=On");
            writer.WriteLine("Antialias_Threshold=0.05");
            writer.WriteLine();
            writer.WriteLine("Initial_Frame=0");
            writer.WriteLine("Final_Frame={0}", N_files);
            writer.WriteLine();
            writer.WriteLine("Height=1024");
            writer.WriteLine("Width=1280");
        }

        using (StreamWriter writer = new StreamWriter(Path.Combine(dir, "Script.pov"), false))
        {
            writer.WriteLine("#include concat(\"Script\", str(frame_number, -3, 0), \".pov\")");
        }
    }

    /// <summary>
    /// Creates .pov and .ini files for creating multiple POVray scripts
    /// </summary>
    /// <param name="dir">Location for the files</param>
    /// <param name="N_files">Number of files</param>
    /// <param name="N_r">Number of the plane</param>
    public static void POVray_ini_script(string dir, int N_files, int N_r)
    {
        System_functions.Check_directory_existence(dir);

        using (StreamWriter writer = new StreamWriter(Path.Combine(dir, "Script.ini"), false))
        {
            writer.WriteLine("Input_File_Name=Script{0}_.pov", N_r.ToString());
            writer.WriteLine();
            writer.WriteLine("; these are the default values");
            writer.WriteLine("Initial_Clock=0.000");
            writer.WriteLine("Final_CLock=1.000");
            writer.WriteLine("Antialias=On");
            writer.WriteLine("Antialias_Threshold=0.05");
            writer.WriteLine();
            writer.WriteLine("Initial_Frame=0");
            writer.WriteLine("Final_Frame={0}", N_files);
            writer.WriteLine();
            writer.WriteLine("Height=1024");
            writer.WriteLine("Width=1280");
        }

        using (StreamWriter writer = new StreamWriter(Path.Combine(dir, "Script" + N_r.ToString() + "_.pov"), false))
        {
            writer.WriteLine("#include concat(\"Script{0}_\", str(frame_number, -3, 0), \".pov\")", N_r.ToString());
        }
    }

    /// <summary>
    /// Writes the POVray script for the 3D view environment setup
    /// </summary>
    /// <param name="writer">Writing tool reference</param>
    public static void POVray_environment_3D(StreamWriter writer)
    {
        writer.WriteLine("#include \"colors.inc\"");
        writer.WriteLine("#include \"textures.inc\"");
        writer.WriteLine("#include \"shapes.inc\"");
        writer.WriteLine();

        writer.WriteLine("background { color White }");
        writer.WriteLine();

        writer.WriteLine("camera {");
        writer.WriteLine("  location <130, 130, -80>");
        writer.WriteLine("  look_at  <50, 30, 50>");
        writer.WriteLine("}");
        writer.WriteLine();

        writer.WriteLine("light_source { <0, 0, -50> color White shadowless");
        writer.WriteLine("               area_light <100, 0, 0>, <0, 100, 0>, 5, 2");
        writer.WriteLine("               adaptive 1 jitter }");
        writer.WriteLine();

        writer.WriteLine("Wire_Box(<0,0,0>,<100,100,100>, 0.05, 0)");
        writer.WriteLine();
    }

    /// <summary>
    /// Writes the POVray script for the 3D view environment setup
    /// </summary>
    /// <param name="writer">Writing tool reference</param>
    /// <param name="Nx">System size in x</param>
    /// <param name="Ny">System size in y</param>
    /// <param name="Nz">System size in z</param>
    public static void POVray_environment_3D(StreamWriter writer, int Nx, int Ny, int Nz)
    {
        writer.WriteLine("#include \"colors.inc\"");
        writer.WriteLine("#include \"textures.inc\"");
        writer.WriteLine("#include \"shapes.inc\"");
        writer.WriteLine();

        writer.WriteLine("background { color White }");
        writer.WriteLine();

        if (Nx == 200)
        {
            writer.WriteLine("camera {");
            writer.WriteLine("  location <150, 150, -150>");
            writer.WriteLine("  look_at  <80, 0, 120>");
            writer.WriteLine("}");
            writer.WriteLine();
        }
        else
        {
            writer.WriteLine("camera {");
            writer.WriteLine("  location <130, 150, -80>");
            writer.WriteLine("  look_at  <50, 30, 50>");
            writer.WriteLine("}");
            writer.WriteLine();
        }

        writer.WriteLine("light_source { <0, 0, -50> color White shadowless");
        writer.WriteLine("               area_light <100, 0, 0>, <0, 100, 0>, 5, 2");
        writer.WriteLine("               adaptive 1 jitter }");
        writer.WriteLine();

        writer.WriteLine("Wire_Box(<-3,0,-3>,<{0},{2},{1}>, 0.05, 0)", Nx + 6, Ny + 3, Nz);
        writer.WriteLine();
    }

    /// <summary>
    /// Writes the POVray script for the environment setup
    /// </summary>
    /// <param name="writer">Writing tool reference</param>
    public static void POVray_environment_orthographic(StreamWriter writer)
    {
        writer.WriteLine("#include \"colors.inc\"");
        writer.WriteLine("#include \"textures.inc\"");
        writer.WriteLine("#include \"shapes.inc\"");
        writer.WriteLine();

        writer.WriteLine("background { color White }");
        writer.WriteLine();

        writer.WriteLine("camera { orthographic");
        writer.WriteLine("  location <50, 50, -120>");
        writer.WriteLine("  look_at  <50, 50, 0>");
        writer.WriteLine("}");
        writer.WriteLine();

        writer.WriteLine("light_source { <50, 50, -50> color White shadowless");
        writer.WriteLine("               area_light <100, 0, 0>, <0, 100, 0>, 5, 5");
        writer.WriteLine("               adaptive 1 jitter }");
        writer.WriteLine();
    }

    /// <summary>
    /// Writes the POVray script for the environment setup
    /// </summary>
    /// <param name="writer">Writing tool reference</param>
    /// <param name="zoom1">Zoomed in location in first direction</param>
    /// <param name="zoom2">Zoomed in location in second direction</param>
    public static void POVray_environment_orthographic(StreamWriter writer, int zoom1, int zoom2)
    {
        writer.WriteLine("#include \"colors.inc\"");
        writer.WriteLine("#include \"textures.inc\"");
        writer.WriteLine("#include \"shapes.inc\"");
        writer.WriteLine();

        writer.WriteLine("background { color White }");
        writer.WriteLine();

        writer.WriteLine("camera { orthographic");
        writer.WriteLine("  location <{0}, {1}, -35>", zoom1 + 15, zoom2 + 15);
        writer.WriteLine("  look_at  <{0}, {1}, 0>", zoom1 + 15, zoom2 + 15);
        writer.WriteLine("}");
        writer.WriteLine();

        writer.WriteLine("light_source { <50, 50, -50> color White shadowless");
        writer.WriteLine("               area_light <100, 0, 0>, <0, 100, 0>, 5, 5");
        writer.WriteLine("               adaptive 1 jitter }");
        writer.WriteLine();
    }

    /// <summary>
    /// Writes the POVray script for drawing locations of surface defects
    /// </summary>
    /// <param name="writer">Writing tool reference</param>
    public static void POVray_surface_defects(StreamWriter writer)
    {
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                if ((i + j) % 2 == 0)
                {
                    writer.WriteLine("  sphere { <0,0,0>, 1.5 scale <1,0.2,1> ");
                }
                else
                {
                    writer.WriteLine("  torus { 1.0, 0.5 scale <1,0.2,1> ");
                }

                writer.WriteLine("          texture { pigment{ color rgb <1,0,0>}");
                writer.WriteLine("                    finish { reflection 0.05 phong 0.1}");
                writer.WriteLine("                  }");
                writer.WriteLine("          rotate <90,0,0>");
                writer.WriteLine("          translate <{0},{1},-2>", (i + 1) * 40, (j + 1) * 40);
                writer.WriteLine("        }");
                writer.WriteLine();
            }
        }
    }

    /// <summary>
    /// Writes the POVray script for drawing points with high beta on a 2D plane
    /// </summary>
    /// <param name="writer">Writing tool reference</param>
    /// <param name="datoteka">Input file</param>
    public static void POVray_beta_2D(StreamWriter writer, string[] datoteka)
    {
        string[] data;
        string[] separators = { "\t", " " };
        int x_i, y_j, z_k;

        writer.WriteLine("blob {");
        writer.WriteLine("  threshold 0.99");

        for (int i = 0; i < datoteka.Length; i++)
        {
            data = datoteka[i].Split(separators, StringSplitOptions.RemoveEmptyEntries);

            x_i = int.Parse(data[0]);
            y_j = int.Parse(data[1]);
            z_k = int.Parse(data[2]);

            writer.WriteLine("  sphere {");
            writer.WriteLine("           <{0},{1},0>, 1.2, 1.0", x_i + 1, y_j + 1);
            writer.WriteLine("         }");
        }

        writer.WriteLine("   scale 1");
        writer.WriteLine("   pigment {rgb <0,0,0>}");
        writer.WriteLine("   finish { phong 0.8 }");
        writer.WriteLine("}");
        writer.WriteLine();
    }

    /// <summary>
    /// Writes the POVray script for drawing points with high beta
    /// </summary>
    /// <param name="writer">Writing tool reference</param>
    /// <param name="datoteka">Input file</param>
    public static void POVray_beta(StreamWriter writer, string[] datoteka)
    {
        string[] data;
        string[] separators = { "\t", " " };
        int x_i, y_j, z_k;

        writer.WriteLine("blob {");
        writer.WriteLine("  threshold 0.9");

        for (int i = 0; i < datoteka.Length; i++)
        {
            data = datoteka[i].Split(separators, StringSplitOptions.RemoveEmptyEntries);

            x_i = int.Parse(data[0]);
            y_j = int.Parse(data[1]);
            z_k = int.Parse(data[2]);

            writer.WriteLine("  sphere {");
            writer.WriteLine("           <{0},{1},{2}>, 2.5, 1.0", x_i + 1, z_k, y_j + 1);
            writer.WriteLine("         }");
        }

        writer.WriteLine("   scale 1");
        writer.WriteLine("   pigment {rgb <1,0,0>}");
        writer.WriteLine("   finish { phong 0.8 }");
        writer.WriteLine("}");
        writer.WriteLine();
    }

    /// <summary>
    /// Writes the POVray script for drawing points with high beta
    /// </summary>
    /// <param name="writer">Writing tool reference</param>
    /// <param name="datoteka">Input file</param>
    /// <param name="set">Set array determining colour</param>
    public static void POVray_beta(StreamWriter writer, string[] datoteka, double[][][] set)
    {
        string[] data;
        string[] separators = { "\t", " " };
        int x_i, y_j, z_k;

        writer.WriteLine("blob {");
        writer.WriteLine("  threshold 0.9");

        for (int i = 0; i < datoteka.Length; i++)
        {
            data = datoteka[i].Split(separators, StringSplitOptions.RemoveEmptyEntries);

            x_i = int.Parse(data[0]);
            y_j = int.Parse(data[1]);
            z_k = int.Parse(data[2]);

            writer.WriteLine("  sphere {");
            writer.Write("           <{0},{1},{2}>, 2.5, 1.0 pigment ", x_i + 1, z_k, y_j + 1);
            writer.WriteLine("{{rgb<{0:F2},0,{1:F2}>}}", (1.0 + set[x_i][y_j][z_k]), set[x_i][y_j][z_k]);
            writer.WriteLine("         }");
        }

        writer.WriteLine("   scale 1");
        writer.WriteLine("   pigment {rgb <1,0,0>}");
        writer.WriteLine("   finish { phong 0.8 }");
        writer.WriteLine("}");
        writer.WriteLine();
    }

    /// <summary>
    /// Writes the POVray script for drawing the director field
    /// </summary>
    /// <param name="writer">Writing tool reference</param>
    /// <param name="datoteka">Input file</param>
    /// <param name="factor">Display each factor point</param>
    /// <param name="N_r">Plane number</param>
    public static void POVray_director_field(StreamWriter writer, string[] datoteka, int factor, int N_r)
    {
        string[] data;
        string[] separators = { "\t", " " };
        int ii, jj, kk;
        double[] n_img = new double[3];

        for (int i = 0; i < datoteka.Length; i++)
        {
            data = datoteka[i].Split(separators, StringSplitOptions.RemoveEmptyEntries);

            ii = int.Parse(data[0]);
            jj = int.Parse(data[1]);
            kk = int.Parse(data[2]);

            if (kk != N_r) { continue; }

            if (ii % factor == 0 && jj % factor == 0)
            {
                n_img[0] = double.Parse(data[3]);
                n_img[1] = double.Parse(data[4]);
                n_img[2] = double.Parse(data[5]);

                writer.WriteLine("object{");
                writer.WriteLine("  Round_Cylinder");
                writer.WriteLine("   (<{0},{2},{1}>,<{3},{5},{4}>, 1.0, 0.2, 1)", -n_img[0] * 3.0, -n_img[1] * 3.0, -n_img[2] * 3.0, n_img[0] * 3.0, n_img[1] * 3.0, n_img[2] * 3.0);
                writer.WriteLine("    texture { pigment { color Green }");
                writer.WriteLine("    finish { reflection 0.05 phong 1 }");
                writer.WriteLine("  }");
                writer.WriteLine("  translate<{0},{2},{1}>", ii, jj, kk);
                writer.WriteLine("}");
                writer.WriteLine();
            }
        }
    }

    /// <summary>
    /// Writes the POVray script for drawing the director field
    /// </summary>
    /// <param name="writer">Writing tool reference</param>
    /// <param name="datoteka">Input file</param>
    /// <param name="factor">Display each factor point</param>
    /// <param name="N_r">Plane number</param>
    /// <param name="plane_n">Plane (0-yz, 1-xz. 2-xy)</param>
    public static void POVray_director_field(StreamWriter writer, string[] datoteka, int factor, int N_r, int plane_n)
    {
        string[] data;
        string[] separators = { "\t", " " };
        int ii, jj, plane, axis1, axis2, temp;
        double[] n_img = new double[3];

        for (int i = 0; i < datoteka.Length; i++)
        {
            data = datoteka[i].Split(separators, StringSplitOptions.RemoveEmptyEntries);

            #region Setting up display pane

            plane = int.Parse(data[plane_n]);
            if (plane != N_r) { continue; }

            axis1 = plane_n + 1;
            if (axis1 > 2) { axis1 = 0; }
            axis2 = plane_n - 1;
            if (axis2 < 0) { axis2 = 2; }
            if (axis2 < axis1)
            {
                temp = axis1;
                axis1 = axis2;
                axis2 = temp;
            }

            #endregion

            ii = int.Parse(data[axis1]);
            jj = int.Parse(data[axis2]);

            if (ii % factor == 0 && jj % factor == 0)
            {
                n_img[0] = double.Parse(data[axis1 + 3]);
                n_img[1] = double.Parse(data[axis2 + 3]);
                n_img[2] = double.Parse(data[plane_n + 3]);

                writer.WriteLine("object{");
                writer.WriteLine("  Round_Cylinder");
                writer.WriteLine("   (<{0},{1},{2}>,<{3},{4},{5}>, 0.8, 0.1, 1)", -n_img[0] * 2.0, -n_img[1] * 2.0, -n_img[2] * 2.0, n_img[0] * 2.0, n_img[1] * 2.0, n_img[2] * 2.0);
                writer.WriteLine("    texture { pigment { color Green }");
                writer.WriteLine("    finish { reflection 0.05 phong 1 }");
                writer.WriteLine("  }");
                writer.WriteLine("  translate<{0},{1},0>", ii, jj);
                writer.WriteLine("}");
                writer.WriteLine();
            }
        }
    }

    /// <summary>
    /// Writes the POVray script for drawing the director field
    /// </summary>
    /// <param name="writer">Writing tool reference</param>
    /// <param name="datoteka">Input file</param>
    /// <param name="zoom1">Zoomed in location in first direction</param>
    /// <param name="zoom2">Zoomed in location in second direction</param>
    /// <param name="N_r">Plane number</param>
    /// <param name="plane_n">Plane (0-yz, 1-xz. 2-xy)</param>
    public static void POVray_director_field(StreamWriter writer, string[] datoteka, int zoom1, int zoom2, int N_r, int plane_n)
    {
        string[] data;
        string[] separators = { "\t", " " };
        int ii, jj, plane, axis1, axis2, temp;
        double[] n_img = new double[3];

        for (int i = 0; i < datoteka.Length; i++)
        {
            data = datoteka[i].Split(separators, StringSplitOptions.RemoveEmptyEntries);

            #region Setting up display pane

            plane = int.Parse(data[plane_n]);
            if (plane != N_r) { continue; }

            axis1 = plane_n + 1;
            if (axis1 > 2) { axis1 = 0; }
            axis2 = plane_n - 1;
            if (axis2 < 0) { axis2 = 2; }
            if (axis2 < axis1)
            {
                temp = axis1;
                axis1 = axis2;
                axis2 = temp;
            }

            #endregion

            ii = int.Parse(data[axis1]);
            jj = int.Parse(data[axis2]);

            if (ii > zoom1 && ii < zoom1 + 30 && jj > zoom2 && jj < zoom2 + 30)
            {
                n_img[0] = double.Parse(data[axis1 + 3]);
                n_img[1] = double.Parse(data[axis2 + 3]);
                n_img[2] = double.Parse(data[plane_n + 3]);

                writer.WriteLine("object{");
                writer.WriteLine("  Round_Cylinder");
                writer.WriteLine("   (<{0},{1},{2}>,<{3},{4},{5}>, 0.2, 0.1, 1)", -n_img[0] / 2.0, -n_img[1] / 2.0, -n_img[2] / 2.0, n_img[0] / 2.0, n_img[1] / 2.0, n_img[2] / 2.0);
                writer.WriteLine("    texture { pigment { color Green }");
                writer.WriteLine("    finish { reflection 0.05 phong 1 }");
                writer.WriteLine("  }");
                writer.WriteLine("  translate<{0},{1},0>", ii, jj);
                writer.WriteLine("}");
                writer.WriteLine();
            }
        }
    }

    /// <summary>
    /// Writes the POVray script for drawing streamlines
    /// </summary>
    /// <param name="writer">>Writing tool reference</param>
    /// <param name="lines">Input file</param>
    public static void POVray_streamlines(StreamWriter writer, List<List<double[]>> lines)
    {
        for (int i = 0; i < lines.Count / 2; i++)
        {
            if (lines[i].Count < 50)
            {
                continue;
            }

            writer.Write("sphere_sweep { cubic_spline ");
            if (lines[i].Count % 10 == 0) { writer.Write(lines[i].Count / 10); }
            else { writer.Write(lines[i].Count / 10 + 1); }
            writer.WriteLine(", ");
            for (int j = 0; j < lines[i].Count; j += 10)
            {
                writer.WriteLine("  <{0:F3},{1:F3},0>, 0.2", lines[i][j][0], lines[i][j][1]);
            }
            writer.WriteLine("  texture{ pigment{ color Black}");
            writer.WriteLine("    finish { reflection 0.05 phong 1}");
            writer.WriteLine("  }");
            writer.WriteLine("  no_shadow");
            writer.WriteLine("}");
        }
    }
    
    #endregion

    #region GNUplot output functions

    /// <summary>
    /// Writes the GNUplot script for drawing areas with high beta in 2D
    /// </summary>
    /// <param name="file">Input file</param>
    /// <param name="dir">Output folder</param>
    /// <param name="Nx">System size in x</param>
    /// <param name="Ny">System size in y</param>
    public static void GNUplot_points_2D(string dir, int Nx, int Ny)
    {
        System_functions.Check_directory_existence(dir);
        string OS = System_functions.Determine_OS().ToUpper();

        using (StreamWriter writer = new StreamWriter(Path.Combine(dir, "Plot_2D.gp"), false))
        {
            writer.WriteLine("reset");
            writer.WriteLine("set terminal png size 800,800 lw 5");
            writer.WriteLine("unset title");
            writer.WriteLine("unset border");
            writer.WriteLine("unset xtics");
            writer.WriteLine("unset ytics");
            writer.WriteLine("unset key");
            switch (OS)
            {
                case "WIN":
                    writer.WriteLine("FILES = system(\"dir /b *.txt\")");
                    break;
                case "UNIX":
                    writer.WriteLine("FILES = system(\"ls -1 *.txt\")");
                    break;
                default:
                    writer.WriteLine("FILES = system(\"ls -1 *.txt\")");
                    break;
            }
            writer.WriteLine("do for [data in FILES]{");
            writer.WriteLine("    filename=sprintf(\"GNUplot/%s.png\",substr(data,0,strlen(data)-4))");
            writer.WriteLine("    set output filename");
            writer.WriteLine("    plot [0:{0}] [0:{1}] data using 1:2 with points pt 5", Nx, Ny);
            writer.WriteLine("}");
        }
    }
    
    /// <summary>
    /// Writes the GNUplot script for drawing areas with high beta in 2D
    /// </summary>
    /// <param name="file">Input file</param>
    /// <param name="dir">Output folder</param>
    /// <param name="Nx">System size in x</param>
    /// <param name="Ny">System size in y</param>
    public static void GNUplot_points_3D(string dir, int Nx, int Ny, int Nz)
    {
        System_functions.Check_directory_existence(dir);
        string OS = System_functions.Determine_OS().ToUpper();

        using (StreamWriter writer = new StreamWriter(Path.Combine(dir, "Plot_3D.gp"), false))
        {
            writer.WriteLine("reset");
            writer.WriteLine("set terminal png size 800,800 lw 2");
            writer.WriteLine("unset title");
            writer.WriteLine("set border 4095");
            writer.WriteLine("unset xtics");
            writer.WriteLine("unset ytics");
            writer.WriteLine("unset key");

            switch (OS)
            {
                case "WIN":
                    writer.WriteLine("FILES = system(\"dir /b *.txt\")");
                    break;
                case "UNIX":
                    writer.WriteLine("FILES = system(\"ls -1 *.txt\")");
                    break;
                default:
                    writer.WriteLine("FILES = system(\"ls -1 *.txt\")");
                    break;
            }

            writer.WriteLine("do for [data in FILES]{");
            writer.WriteLine("    filename=sprintf(\"GNUplot/%s.png\",substr(data,0,strlen(data)-4))");
            writer.WriteLine("    set output filename");
            writer.WriteLine("    splot [0:{0}] [0:{1}] [0:{2}] data using 1:2:3 with points}", Nx, Ny, Nz);
        }
    }

    public static void GNUplot_director_field(string dir, string plane, int Nx, int Ny, int Nz, int n_plane, int skip_points)
    {
        System_functions.Check_directory_existence(dir);
        string OS = System_functions.Determine_OS().ToUpper();

        #region Output plane parameters setup

        int axis_1, axis_2, axis_3, n_proj_1, n_proj_2, N_1, N_2;
        switch (plane)
        {
            case "xy":
                axis_1 = 1; axis_2 = 2; axis_3 = 3;
                n_proj_1 = 4; n_proj_2 = 5;
                N_1 = Nx; N_2 = Ny;
                break;
            case "xz":
                axis_1 = 1; axis_2 = 3; axis_3 = 2;
                n_proj_1 = 4; n_proj_2 = 6;
                N_1 = Nx; N_2 = Nz;
                break;
            case "yz":
                axis_1 = 2; axis_2 = 3; axis_3 = 1;
                n_proj_1 = 5; n_proj_2 = 6;
                N_1 = Ny; N_2 = Nz;
                break;
            default:
                axis_1 = 1; axis_2 = 2; axis_3 = 3;
                n_proj_1 = 4; n_proj_2 = 5;
                N_1 = Nx; N_2 = Ny;
                break;
        }

        #endregion

        using (StreamWriter writer = new StreamWriter(Path.Combine(dir, "Plot_2D.gp"), false))
        {
            writer.WriteLine("reset");
            writer.WriteLine("set terminal png size 800,800 lw 5");
            writer.WriteLine("unset title");
            writer.WriteLine("unset border");
            writer.WriteLine("unset xtics");
            writer.WriteLine("unset ytics");
            writer.WriteLine("unset key");
            switch (OS)
            {
                case "WIN":
                    writer.WriteLine("FILES = system(\"dir /b *.txt\")");
                    break;
                case "UNIX":
                    writer.WriteLine("FILES = system(\"ls -1 *.txt\")");
                    break;
                default:
                    writer.WriteLine("FILES = system(\"ls -1 *.txt\")");
                    break;
            }
            writer.WriteLine("do for [data in FILES]{");
            writer.WriteLine("    filename=sprintf(\"GNUplot/%s.png\",substr(data,0,strlen(data)-4))");
            writer.WriteLine("    set output filename");
            writer.Write("    plot [0:{0}] [0:{1}] data using", N_1, N_2);
            writer.Write(" (int(${0})=={3}?(int(${1})%{4}=={5}?(${1}-2*${2}):1/0):1/0):", axis_3, axis_1, n_proj_1, n_plane, skip_points, (int)(skip_points / 2));
            writer.Write("(int(${0})%{2}=={3}?(${0}-2*${1}):1/0):", axis_2, n_proj_2, skip_points, (int)(skip_points / 2));
            writer.WriteLine("(4*$4):(4*$5) with vectors nohead", n_proj_1, n_proj_2);
            writer.WriteLine("}");
        }
    }

    /// <summary>
    /// Writes a GNUplot heatmap script for the text file
    /// </summary>
    /// <param name="dir">Directory of the output GNUplot script</param>
    /// <param name="name">Name of the input text file</param>
    /// <returns>GNUplot file name</returns>
    public static string GNUplot_heatmap(string dir, string name)
    {
        System_functions.Check_directory_existence(dir);
        string name_out = Path.Combine(dir, name.Substring(0, name.Length - 4));
        name_out += "_GNU.gp";

        using (StreamWriter writer = new StreamWriter(name_out, false))
        {
            writer.WriteLine("reset");
            writer.WriteLine("set terminal png size 800,800 lw 2");
            writer.WriteLine("set output '{0}.png'", name_out.Substring(0, name_out.Length - 3));
            writer.WriteLine("unset title");
            writer.WriteLine("unset xtics");
            writer.WriteLine("unset ytics");
            writer.WriteLine("set cbrange [0:1]");
            writer.WriteLine("unset colorbox");
            writer.WriteLine("unset key");
            writer.WriteLine("set palette gray");
            writer.WriteLine("plot '{0}' using 1:2:3 with image", Path.Combine(dir, name));
        }

        return name_out;
    }
    
    /// <summary>
    /// Writes a GNUplot heatmap script for the text file
    /// </summary>
    /// <param name="name">Name of the input text file</param>
    /// <returns>GNUplot file name</returns>
    public static string GNUplot_heatmap(string name)
    {
        string name_out = name.Substring(0, name.Length - 4);
        name_out += "_GNU.gp";

        using (StreamWriter writer = new StreamWriter(name_out, false))
        {
            writer.WriteLine("reset");
            writer.WriteLine("set terminal png size 800,800 lw 2");
            writer.WriteLine("set output '{0}_GNU.png'", name.Substring(0, name.Length - 4));
            writer.WriteLine("unset title");
            writer.WriteLine("unset xtics");
            writer.WriteLine("unset ytics");
            writer.WriteLine("set cbrange [0:1]");
            writer.WriteLine("unset colorbox");
            writer.WriteLine("unset key");
            writer.WriteLine("set palette gray");
            writer.WriteLine("plot '{0}' using 1:2:3 with image", name);
        }

        return name_out;
    }

    /// <summary>
    /// Writes a GNUplot heatmap script for all .txt file in the folder
    /// </summary>
    /// <param name="dir">Directory of the output GNUplot script</param>
    /// <param name="name">Name of the output GNUplot file</param>
    public static void GNUplot_heatmap_multifile(string dir, string name)
    {
        System_functions.Check_directory_existence(dir);
        string OS = System_functions.Determine_OS().ToUpper();

        using (StreamWriter writer = new StreamWriter(Path.Combine(dir, name), false))
        {
            writer.WriteLine("reset");
            writer.WriteLine("set terminal png size 800,800 lw 2");
            writer.WriteLine("unset title");
            writer.WriteLine("unset xtics");
            writer.WriteLine("unset ytics");
            writer.WriteLine("unset cbrange [0:1]");
            writer.WriteLine("unset colorbox");
            writer.WriteLine("unset key");
            writer.WriteLine("set palette gray");

            switch (OS)
            {
                case "WIN":
                    writer.WriteLine("FILES = system(\"dir /b *.txt\")");
                    break;
                case "UNIX":
                    writer.WriteLine("FILES = system(\"ls -1 *.txt\")");
                    break;
                default:
                    writer.WriteLine("FILES = system(\"ls -1 *.txt\")");
                    break;
            }

            writer.WriteLine("do for [data in FILES]{");
            writer.WriteLine("    filename=sprintf(\"GNUplot/%s.png\",substr(data,0,strlen(data)-4))");
            writer.WriteLine("    set output filename");
            writer.WriteLine("    plot data using 1:2:3 with image}");
        }
    }

    /// <summary>
    /// Writes a GNUplot script for all .txt file in the folder
    /// </summary>
    /// <param name="name">Name of the output GNUplot file</param>
    public static void GNUplot_heatmap_multifile(string name)
    {
        string OS = System_functions.Determine_OS().ToUpper();

        using (StreamWriter writer = new StreamWriter(name, false))
        {
            writer.WriteLine("reset");
            writer.WriteLine("set terminal png size 800,800 lw 2");
            writer.WriteLine("unset title");
            writer.WriteLine("unset xtics");
            writer.WriteLine("unset ytics");
            writer.WriteLine("unset cbrange [0:1]");
            writer.WriteLine("unset colorbox");
            writer.WriteLine("unset key");
            writer.WriteLine("set palette gray");

            switch (OS)
            {
                case "WIN":
                    writer.WriteLine("FILES = system(\"dir /b *.txt\")");
                    break;
                case "UNIX":
                    writer.WriteLine("FILES = system(\"ls -1 *.txt\")");
                    break;
                default:
                    writer.WriteLine("FILES = system(\"ls -1 *.txt\")");
                    break;
            }

            writer.WriteLine("do for [data in FILES]{");
            writer.WriteLine("    filename=sprintf(\"GNUplot/%s.png\",substr(data,0,strlen(data)-4))");
            writer.WriteLine("    set output filename");
            writer.WriteLine("    plot data using 1:2:3 with image}");
        }
    }
    
    /// <summary>
    /// Writes a GNUplot heatmap script for the input data array
    /// </summary>
    /// <param name="dir">Directory of the output GNUplot script</param>
    /// <param name="name">Name of the output GNUplot file</param>
    /// <param name="data">Input data array</param>
    public static void GNUplot_heatmap_from_array(string dir, string name, double[,] data)
    {
        System_functions.Check_directory_existence(dir);

        string name_tmp = name + ".txt";
        using (StreamWriter writer = new StreamWriter(Path.Combine(dir, name_tmp), false))
        {
            for (int i = 0; i < data.GetLength(0); i++)
            {
                for (int j = 0; j < data.GetLength(1); j++)
                {
                    writer.WriteLine("{0,4} {1,4} {2,8:F6}", i, j, data[i, j]);
                }
                    writer.WriteLine();
            }
        }
        string GNU_name = GNUplot_heatmap(dir, name_tmp);
        System_functions.Run_GNUplot_script(GNU_name);
        Thread.Sleep(500);
        File.Delete(Path.Combine(dir, name_tmp));
    }
    
    #endregion

    #region Text output functions

    /// <summary>
    /// Writes the entire tensor field into a simple text file
    /// </summary>
    /// <param name="dir">Output directory</param>
    /// <param name="filename">Output file name</param>
    /// <param name="extension">File extension for text file (.txt, .dat, .md)</param>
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
    /// <param name="extension">File extension for text file (.txt, .dat, .md)</param>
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
    /// Writes the entire tensor field into a simple text file, with paramaters at the start
    /// </summary>
    /// <param name="dir">Output directory</param>
    /// <param name="filename">Output file name</param>
    /// <param name="extension">File extension for text file (.txt, .dat, .md)</param>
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
    /// <param name="Q">Input Q tensor</param>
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
                        S = Analysis.Director_field(Q, i, j, k, out double[] n);
                        writer.WriteLine("{0,4}  {1,4}  {2,4}  {3,8:F4}  {4,8:F4}  {5,8:F4}  {6,8:F4}", i, j, k, n[0], n[1], n[2], S);
                    }
                }
            }
        }
    }

    public static void Text_n_field(string dir1, string dir2, string filename, string extension, Lipid_bilayer L)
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
                            S = Analysis.Director_field(L, i, j, k, out double[] n1, out double[] n2);
                            writer.WriteLine("{0,4}  {1,4}  {2,4}  {3,8:F4}  {4,8:F4}  {5,8:F4}  {6,8:F4}", i, j, k, n1[0], n1[1], n1[2], S[0]);
                            writer2.WriteLine("{0,4}  {1,4}  {2,4}  {3,8:F4}  {4,8:F4}  {5,8:F4}  {6,8:F4}", i, j, k, n1[0], n1[1], n1[2], S[1]);
                        }
                    }
                }
            }
        }
    }

    /// <summary>
    /// Writes the points in the scalar field above the critical value
    /// </summary>
    /// <param name="dir">Output directory</param>
    /// <param name="name">File name, including file extension</param>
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
    public static void Text_sb_twist_parameters(string dir, string filename, string extension, Q_tensor Q, double val_critical)
    {
        System_functions.Check_directory_existence(dir);

        string name = filename + extension;
        double[,,] sb = new double[Q.Nx, Q.Ny, Q.Nz];
        double[,,] tw = new double[Q.Nx, Q.Ny, Q.Nz];

        using (StreamWriter writer = new StreamWriter(Path.Combine(dir, name), false))
        {
            for (int i = 0; i < Q.Nx; i++)
            {
                for (int j = 0; j < Q.Ny; j++)
                {
                    for (int k = 0; k < Q.Nz; k++)
                    {
                        sb[i, j, k] = Analysis.Splay_bend_parameter(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz);
                        tw[i, j, k] = Analysis.Twist_parameter(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, i, j, k, Q.Nx, Q.Ny, Q.Nz, Q.P.dx, Q.P.dy, Q.P.dz);
                        writer.WriteLine("{0,4}  {1,4}  {2,4}  {3,8:F4}  {4,8:F4}", i, j, k, sb[i, j, k], tw[i, j, k]);
                    }
                }
            }
        }

        name = filename + "_sbpoints" + extension;
        Text_critical_points(dir, name, sb, val_critical);

        name = filename + "_twpoints" + extension;
        Text_critical_points(dir, name, tw, val_critical);
    }

    /// <summary>
    /// Writes the points in the biaxiality field above the critical value
    /// </summary>
    /// <param name="dir">Output directory</param>
    /// <param name="name">File name, including file extension</param>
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
                        beta = Analysis.Beta(Q.Q1[i, j, k], Q.Q2[i, j, k], Q.Q3[i, j, k], Q.Q4[i, j, k], Q.Q5[i, j, k]);
                        if (beta >= val_critical) { writer.WriteLine("{0,4}  {1,4}  {2,4}", i, j, k); }
                        //writer.WriteLine("{0,4}  {1,4}  {2,4}  {3,8:F4}", i, j, k, beta);
                    }
                }
            }
        }
    }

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
                        if (beta >= val_critical) { writer.WriteLine("{0,4}  {1,4}  {2,4}", i, j, k); }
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
                        if (beta >= val_critical) { writer.WriteLine("{0,4}  {1,4}  {2,4}", i, j, k); }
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
    /// <param name="name">File name, including file extension</param>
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
                        S = Analysis.Director_field(Q, i, j, k, out double[] n);
                        if (S < val_critical) { writer.WriteLine("{0,4}  {1,4}  {2,4}", i, j, k); }
                        //writer.WriteLine("{0,4}  {1,4}  {2,4}  {3,8:F4}", i, j, k, beta);
                    }
                }
            }
        }
    }

    public static void Text_critical_S(string dir1, string dir2, string filename, string extension, Lipid_bilayer L, double val_critical)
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
                            S = Analysis.Director_field(L, i, j, k, out double[] n1, out double[] n2);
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
    /// Creates an .md file containing the simulation parameters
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
    /// Creates an .md file containing the simulation parameters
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
    public static void Interferometrty_parameters_output(int Nx, int Ny, int Nz, double d, double lambda, double n_o, double n_e, double eps, 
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

    #endregion
}

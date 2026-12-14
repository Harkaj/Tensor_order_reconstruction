using System;
using System.IO;
using System.Numerics;

namespace Class_library;

public static partial class IO_functions
{
    #region Determine array size and fill with values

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
    /// Determines size of 3D array from input file
    /// </summary>
    /// <param name="file">Input file</param>
    /// <param name="Nx">Output size in x</param>
    /// <param name="Ny">Output size in y</param>
    /// <param name="Nz">Output size in z</param>
    public static void Determine_size_3D(string file, out int Nx, out int  Ny, out int Nz)
    {
        string[] data;
        string[] separators = { "\t", " " };
        string[] datoteka = File.ReadAllLines(file);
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
    /// <param name="Nx">Size in x</param>
    /// <param name="Ny">Size in y</param>
    /// <param name="Nz">Size in z</param>
    /// <returns></returns>
    public static double[,,] Fill_array_3D(string[] datoteka, int Nx, int Ny, int Nz)
    {
        string[] data;
        string[] separators = { "\t", " " };
        double[,,] array = new double[Nx, Ny, Nz];

        int ii, jj, kk;

        for (int i = 0; i < datoteka.Length; i++)
        {
            data = datoteka[i].Split(separators, StringSplitOptions.RemoveEmptyEntries);

            ii = int.Parse(data[0]);
            jj = int.Parse(data[1]);
            kk = int.Parse(data[2]);
            array[ii, jj, kk] = double.Parse(data[3]);
        }

        return array;
    }

    /// <summary>
    /// Fills array with values from file
    /// </summary>
    /// <param name="datoteka">String array from file</param>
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
    /// Fills the 3D tensor field with data provided
    /// </summary>
    /// <param name="file">Input file name</param>
    /// <param name="Q_type">State of point</param>
    /// <param name="Q1">Q tensor 1</param>
    /// <param name="Q2">Q tensor 2</param>
    /// <param name="Q3">Q tensor 3</param>
    /// <param name="Q4">Q tensor 4</param>
    /// <param name="Q5">Q tensor 5</param>
    public static void Fill_3D_Q_tensor_old(string file, string file_Qtype, int[,,] Q_type, double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5)
    {
        string[] data;
        string[] separators = { "\t", " " };
        int ii, jj, kk;
        string[] datoteka = File.ReadAllLines(file);

        for (int i = 0; i < datoteka.Length; i++)
        {
            data = datoteka[i].Split(separators, StringSplitOptions.RemoveEmptyEntries);
            if (data.Length == 0) { Console.WriteLine(i); continue; }

            ii = int.Parse(data[0]);
            jj = int.Parse(data[1]);
            kk = int.Parse(data[2]);

            Q1[ii, jj, kk] = double.Parse(data[3]);
            Q2[ii, jj, kk] = double.Parse(data[4]);
            Q3[ii, jj, kk] = double.Parse(data[5]);
            Q4[ii, jj, kk] = double.Parse(data[6]);
            Q5[ii, jj, kk] = double.Parse(data[7]);         
        }

        datoteka = File.ReadAllLines(file_Qtype);
        for (int i = 0; i < datoteka.Length; i++)
        {
            data = datoteka[i].Split(separators, StringSplitOptions.RemoveEmptyEntries);

            ii = int.Parse(data[0]);
            jj = int.Parse(data[1]);
            kk = int.Parse(data[2]);

            if (int.Parse(data[3]) == 0) 
            { 
                Q_type[ii, jj, kk] = Q_tensor.LC;
                if (kk == 0 || (kk + 1) == Q_type.GetLength(2)) { Q_type[ii, jj, kk] = Q_tensor.I_PLANAR; }
                else if (jj == 0 || (jj + 1) == Q_type.GetLength(1)) { Q_type[ii, jj, kk] = Q_tensor.B_FREE; }
                else if (ii == 0 || (ii + 1) == Q_type.GetLength(0)) { Q_type[ii, jj, kk] = Q_tensor.B_FREE; }
            }
            if (int.Parse(data[3]) == 1) { Q_type[ii, jj, kk] = Q_tensor.FROZEN; }
            if (int.Parse(data[3]) == 2) { Q_type[ii, jj, kk] = Q_tensor.I_HOMEOTROPIC; }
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
    
    #region Input file parsing

    public static void Parse_IO_directories(string file, out string dir_in, out string dir_out)
    {
        string[] data;
        string[] separators = { "\t", " ", ":"};

        dir_in = ""; dir_out = "";

        foreach (string line in File.ReadAllLines(file))
        {
            data = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            switch (data[0])
            {
                case "dir_in":
                    dir_in = data[1];
                    break;
                case "dir_out":
                    dir_out = data[1];
                    break;
            }
        }
    }

    #region System size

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
    
    #endregion

    #region Image output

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

    public static void Parse_image_output_settings(string file, out bool two_D, out bool beta, out bool n, out bool zoom_in, out bool diagonal,
                                                    out int factor, out int N_r, out int plane_n, out int zoom1, out int zoom2, out int zoom3, out int zoom_size, out double[] normal)
    {
        string[] data;
        string[] separators = { "\t", " ", ":", ",", "[", "]" };

        two_D = false; beta = false; n = false; zoom_in = false; diagonal = false;
        factor = 0; N_r = 0; plane_n = 0; zoom1 = 0; zoom2 = 0; zoom3 = 0; zoom_size = 10;
        normal = new double[3]; normal[0] = 0.0; normal[1] = 0.0; normal[2] = 1.0;

        foreach (string line in File.ReadAllLines(file))
        {
            data = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            switch (data[0])
            {
                case "two_D":
                    two_D = bool.Parse(data[1]);
                    break;
                case "beta":
                    beta = bool.Parse(data[1]);
                    break;
                case "n":
                    n = bool.Parse(data[1]);
                    break;
                case "zoom_in":
                    zoom_in = bool.Parse(data[1]);
                    break;
                case "diagonal":
                    diagonal = bool.Parse(data[1]);
                    break;
                case "plane_n":
                    plane_n = int.Parse(data[1]);
                    break;
                case "factor":
                    factor = int.Parse(data[1]);
                    break;
                case "N_r":
                    N_r = int.Parse(data[1]);
                    break;
                case "zoom1":
                    zoom1 = int.Parse(data[1]);
                    break;
                case "zoom2":
                    zoom2 = int.Parse(data[1]);
                    break;
                case "zoom3":
                    zoom3 = int.Parse(data[1]);
                    break;
                case "zoom_size":
                    zoom_size = int.Parse(data[1]);
                    break;
                case "normal":
                    normal[0] = double.Parse(data[1]);
                    normal[1] = double.Parse(data[2]);
                    normal[2] = double.Parse(data[3]);
                    break;
            }
        }
    }

    public static void Parse_POVray_camera_settings(string file, out int[] location, out int[] look_at, out bool transparent)
    {
        string[] data;
        string[] separators = { "\t", " ", ":", ",", "[", "]" };

        transparent = false;
        location = new int[3]; location[0] = 0; location[1] = 0; location[2] = 1;
        look_at = new int[3]; look_at[0] = 0; look_at[1] = 0; look_at[2] = 0;

        foreach (string line in File.ReadAllLines(file))
        {
            data = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            switch (data[0])
            {
                case "location":
                    location[0] = int.Parse(data[1]);
                    location[1] = int.Parse(data[2]);
                    location[2] = int.Parse(data[3]);
                    break;
                case "look_at":
                    look_at[0] = int.Parse(data[1]);
                    look_at[1] = int.Parse(data[2]);
                    look_at[2] = int.Parse(data[3]);
                    break;
                case "transparent":
                    transparent = bool.Parse(data[1]);
                    break;
            }
        }
    }


    public static void Parse_POVray_colour_settings(string file, out int colours, out string[] pattern, out string[] min_to_max, out double[][] iso_s, out double[] iso_c, out double[][] rgb)
    {
        string[] data;
        string[] separators = { "\t", " ", ":", ",", "[", "]" };

        colours = 1;
        pattern = new string[1];
        min_to_max = new string[1];
        iso_s = new double[1][];
        iso_s[0] = new double[3];
        iso_c = new double[1];
        rgb = new double[1][];
        rgb[0] = new double[1];

        string[] datoteka = File.ReadAllLines(file);
        for (int i = 0; i < datoteka.Length; i++) // each (string line in File.ReadAllLines(file))
        {
            data = datoteka[i].Split(separators, StringSplitOptions.RemoveEmptyEntries);
            if (data[0] == "colours")
            {
                colours = int.Parse(data[1]);
                pattern = new string[colours];
                min_to_max = new string[colours];
                iso_s = new double[colours][];
                iso_c = new double[colours];
                rgb = new double[colours][];

                for (int j = 1; j <= colours; j++)
                {
                    data = datoteka[i + j + 1].Split(separators, StringSplitOptions.RemoveEmptyEntries);
                    iso_s[j - 1] = new double[2];
                    rgb[j - 1] = new double[3];

                    pattern[j - 1] = data[1];
                    min_to_max[j - 1] = data[2];
                    iso_s[j - 1][0] = double.Parse(data[3]);
                    iso_s[j - 1][1] = double.Parse(data[4]);
                    iso_c[j - 1] = double.Parse(data[5]);

                    rgb[j - 1][0] = double.Parse(data[6]);
                    rgb[j - 1][1] = double.Parse(data[7]);
                    rgb[j - 1][2] = double.Parse(data[8]);
                }
            }
        }
    }

    #endregion

    #region Simulation settings

    /// <summary>
    /// Determine physical system from input file
    /// </summary>
    /// <param name="file">Input file</param>
    /// <returns>Physical system</returns>
    public static string Determine_physical_system(string file)
    {
        string[] data;
        string[] separators = { "\t", " ", ":"};

        foreach (string line in File.ReadLines(file))
        {
            data = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            if (data[0] == "system") { return data[1]; }
            if (line == "...") { return ""; }
        }
        return "";
    }
    
    /// <summary>
    /// Determine minimization method from input file
    /// </summary>
    /// <param name="file">Input file</param>
    /// <returns>Minimization method</returns>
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
    
    public static void Parse_multirun_settings(string file, out string param_change, out string secondary, out int N_steps, out int c_x, out int c_y, out int c_z)
    {
        string[] data;
        string[] separators = { "\t", " ", ":"};

        param_change = ""; secondary = ""; 
        N_steps = 0; c_x = 0; c_y = 0; c_z = 0;

        foreach (string line in File.ReadAllLines(file))
        {
            data = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            switch (data[0])
            {
                case "param_change":
                    param_change = data[1];
                    break;
                case "secondary":
                    secondary = data[1];
                    break;
                case "N_steps":
                    N_steps = int.Parse(data[1]);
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

    public static void Parse_copy_settings(string file, out string dir_origin, out string dir_copy, out string name_origin, out string name_copy, out bool copy_over)
    {
        string[] data;
        string[] separators = { "\t", " ", ":"};

        copy_over = false;
        dir_origin = ""; dir_copy = ""; name_origin = ""; name_copy = "";

        foreach (string line in File.ReadAllLines(file))
        {
            data = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            switch (data[0])
            {
                case "dir_origin":
                    dir_origin = data[1];
                    break;
                case "dir_copy":
                    dir_copy = data[1];
                    break;
                case "name_origin":
                    name_origin = data[1];
                    break;
                case "name_copy":
                    name_copy = data[1];
                    break;
                case "copy_over":
                    copy_over = bool.Parse(data[1]);
                    break;
            }
            if (line == "...") { break; }
        }
        return;
    }

    public static void Parse_settings(string file, out bool new_Q, out string input_Q, out string input_Qtype, out bool old_file, out bool insert, out bool topbottom, out bool overwrite_I, 
                                    out double E_val, out double B_val, out string bulk, out string upper, out string lower, out string sides, out double phi0_bulk, out double phi0_upper, out double phi0_lower)
    {
        string[] data;
        string[] separators = { "\t", " ", ":"};

        topbottom = true; insert = false; overwrite_I = false; new_Q = true; old_file = false;
        bulk = ""; upper = ""; lower= ""; sides = ""; input_Q = ""; input_Qtype = "";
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
                case "old_file":
                    old_file = bool.Parse(data[1]);
                    break;
                case "input_Q":
                    input_Q = data[1];
                    break;
                case "input_Qtype":
                    input_Qtype = data[1];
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

    public static void Parse_settings(string file, out bool pore, out bool insert, out bool new_Q, out string sides, out double L_over_Q, out double L_0, out double rho, out double k_c, out double k_e, out double xi, out double xi_0)
    {
        string[] data;
        string[] separators = { "\t", " ", ":"};

        new_Q = false; pore = false; insert = false; sides = ""; 
        L_over_Q = 0.0; L_0 = 0.0; rho = 0.0;
        k_c = 0.0; k_e = 0.0; xi = 0.0; xi_0 = 0.0;

        foreach (string line in File.ReadAllLines(file))
        {
            data = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            switch (data[0])
            {
                case "new_Q":
                    new_Q = bool.Parse(data[1]);
                    break;
                case "pore":
                    pore = bool.Parse(data[1]);
                    break;
                case "insert":
                    insert = bool.Parse(data[1]);
                    break;
                case "sides":
                    sides = data[1];
                    break;
                case "L_over_Q":
                    L_over_Q = double.Parse(data[1]);
                    break;
                case "L_0":
                    L_0 = double.Parse(data[1]);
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

    #endregion

    #region Simulation parameters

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
            defects_array[i, 0] = double.Parse(data[1]);
            defects_array[i, 1] = double.Parse(data[2]);
            defects_array[i, 2] = double.Parse(data[3]);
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

    public static void Parse_insert_settings(string file, out string insert_type, out string pore_type, out int size1, out int size2, out int c_x, out int c_y, out int c_z, out int N_points)
    {
        string[] data;
        string[] separators = { "\t", " ", ":"};

        insert_type = ""; pore_type = ""; size1 = 0; size2 = 0;
        c_x = 0; c_y = 0; c_z = 0; N_points = 0;

        foreach (string line in File.ReadAllLines(file))
        {
            data = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            switch (data[0])
            {
                case "insert_type":
                    insert_type = data[1];
                    break;
                case "pore_type":
                    pore_type = data[1];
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
                case "N_points":
                    N_points = int.Parse(data[1]);
                    break;
            }
            if (line == "...") { break; }
        }
    }

    #endregion

    #endregion
}

using System;

namespace Class_library;

public static partial class IO_functions
{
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
    
}
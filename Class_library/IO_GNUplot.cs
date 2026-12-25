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
            writer.Write(" (int(${0})=={3}?(int(${1})%{4}=={5}?(${1}-3*${2}):1/0):1/0):", axis_3, axis_1, n_proj_1, n_plane, skip_points, (int)(skip_points / 2));
            writer.Write("(int(${0})%{2}=={3}?(${0}-3*${1}):1/0):", axis_2, n_proj_2, skip_points, (int)(skip_points / 2));
            writer.WriteLine("(6*$4):(6*$5) with vectors nohead", n_proj_1, n_proj_2);
            writer.WriteLine("}");
        }
    }

    public static string GNUplot_heatmap(string dir, string[] name, string[] colours, double zero)
    {
        System_functions.Check_directory_existence(dir);
        string name_out = Path.Combine(dir, "Heatmap_GNU.gp");

        using (StreamWriter writer = new StreamWriter(name_out, false))
        {
            writer.WriteLine("reset");
            writer.WriteLine("set terminal png size 800,800 lw 2");
            writer.WriteLine("set output '{0}.png'", name_out.Substring(0, name_out.Length - 3));
            writer.WriteLine("unset title");
            writer.WriteLine("unset xtics");
            writer.WriteLine("unset ytics");
            writer.WriteLine("set pm3d map");
            writer.WriteLine("set pm3d interpolate 0,0");
            writer.WriteLine("set dgrid3d 500,500 qnorm 3");
            writer.WriteLine("set cbrange [0:1]");
            writer.WriteLine("set palette defined ( 0 \"white\", 0.5 \"white\", 0.55 \"blue\", 1.0 \"dark-blue\" )");
            writer.WriteLine("set colormap new BLUE");
            writer.WriteLine("do for [i=1:|BLUE|] {BLUE[i] = BLUE[i] + (int(i*0xff)<<24)}");
            writer.WriteLine("set palette defined ( 0 \"white\", 0.5 \"red\", 1.0 \"dark-red\" )");
            writer.WriteLine("set colormap new RED");
            writer.WriteLine("do for [i=1:|RED|] {RED[i] = RED[i] + (int(i*0xff)<<24)}");
            writer.WriteLine("set palette defined ( 0 \"white\", 0.5 \"green\", 1.0 \"dark-green\" )");
            writer.WriteLine("set colormap new GREEN");
            writer.WriteLine("do for [i=1:|GREEN|] {GREEN[i] = GREEN[i] + (int(i*0xff)<<24)}");
            writer.WriteLine("set palette defined ( 0 \"white\", 1.0 \"purple\" )");
            writer.WriteLine("set colormap new PURPLE");
            writer.WriteLine("do for [i=1:|PURPLE|] {PURPLE[i] = PURPLE[i] + (int(i*0xff)<<24)}");
            writer.WriteLine("set palette defined ( 0 \"white\", 1.0 \"black\" )");
            writer.WriteLine("set colormap new BLACK");
            writer.WriteLine("do for [i=1:|BLACK|] {BLACK[i] = BLACK[i] + (int(i*0xff)<<24)}");
            writer.WriteLine("unset colorbox");
            writer.WriteLine("unset key");
            writer.Write("splot '{0}' with pm3d fc palette {1}", Path.Combine(dir, name[0]), colours[0]); //using 1:2:3 with image
            for (int i = 1; i < name.Length; i++)
            {
                writer.Write(", '{0}' with pm3d fc palette {1}", Path.Combine(dir, name[i]), colours[i]); //using 1:2:3 with image
            }
        }

        return name_out;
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
            writer.WriteLine("set pm3d map");
            writer.WriteLine("set pm3d interpolate 0,0");
            writer.WriteLine("set cbrange [0:1]");
            writer.WriteLine("unset colorbox");
            writer.WriteLine("unset key");
            writer.WriteLine("set palette defined ( 0 \"white\", 50 \"red\", 100 \"dark-red\" )");
            //writer.WriteLine("show palette gradient");
            writer.WriteLine("splot '{0}' with pm3d", Path.Combine(dir, name)); //using 1:2:3 with image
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

    public static string GNUplot_heatmap(string dir, string name, int Nx, int Ny, int Nz, int n_colours, int[] columns)
    {
        System_functions.Check_directory_existence(dir);
        string name_out = Path.Combine(dir, name.Substring(0, name.Length - 4));
        name_out += "_GNU.gp";

        using (StreamWriter writer = new StreamWriter(name_out, false))
        {
            writer.WriteLine("reset");
            writer.WriteLine("set terminal png size 800,800 lw 2");
            writer.WriteLine("unset title");
            writer.WriteLine("unset border");
            writer.WriteLine("unset xtics");
            writer.WriteLine("unset ytics");
            writer.WriteLine("unset key");
            writer.WriteLine("unset colorbox");
            writer.WriteLine("set style fill solid 1.0 noborder");
            writer.WriteLine("set pm3d depthorder lighting primary 0.6 specular 0.3 spec 0.2");
            writer.WriteLine("set pm3d interpolate 0,0");
            writer.WriteLine("set cbrange [0:1]");
            writer.WriteLine("set palette gray");
            writer.WriteLine("set output '{0}.png'", name_out.Substring(0, name_out.Length - 3));
            writer.WriteLine("plot '{0}' using 1:2:3 with image", Path.Combine(dir, name));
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
    public static void GNUplot_heatmap_from_array(string dir, string name, double[,] data, bool delete_temp_files)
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
        if (delete_temp_files) { File.Delete(Path.Combine(dir, name_tmp)); }
    }

    public static void GNUplot_heatmap_from_3D_array(string dir, string name, string file, string file_params, double[,,] field)
    {
        System_functions.Check_directory_existence(dir);
        Parse_image_output_settings(file_params,  out bool two_d, out bool beta, out bool n, out bool zoom_in, out bool diagonal, out int factor, out int N_r, out int plane_n, out int zoom1, out int zoom2, out int zoom3, out int zoom_size, out double[] normal);

        #region Setting up display pane

        int axis_1, axis_2, temp;
        
        axis_1 = plane_n + 1;
        if (axis_1 > 2) { axis_1 = 0; }
        axis_2 = plane_n - 1;
        if (axis_2 < 0) { axis_2 = 2; }
        if (axis_2 < axis_1)
        {
            temp = axis_1;
            axis_1 = axis_2;
            axis_2 = temp;
        }

        #endregion

        #region Temporary file

        string name_tmp = name + ".txt";
        using (StreamWriter writer = new StreamWriter(Path.Combine(dir, name_tmp), false))
        {
            int[] ijk = new int[3];
            ijk[plane_n] = N_r;
            for (ijk[axis_1] = 0; ijk[axis_1] < field.GetLength(axis_1); ijk[axis_1]++)
            {
                for (ijk[axis_2] = 0; ijk[axis_2] < field.GetLength(axis_2); ijk[axis_2]++)
                {
                    if (zoom_in)
                    {
                        if (ijk[axis_1] < zoom1 || ijk[axis_1] > (zoom1 + zoom_size)) { continue; }
                        if (ijk[axis_2] < zoom2 || ijk[axis_2] > (zoom2 + zoom_size)) { continue; }
                    }
                    writer.WriteLine("{0,4} {1,4} {2,8:F3}", ijk[axis_1], ijk[axis_2], field[ijk[0], ijk[1], ijk[2]]);
                }
                writer.WriteLine();
            }
        }

        #endregion

        string GNU_name = GNUplot_heatmap(dir, name_tmp);
        System_functions.Run_GNUplot_script(GNU_name);
        Thread.Sleep(500);
        File.Delete(Path.Combine(dir, name_tmp));
    }

    public static void GNUplot_heatmap_from_Q_tensor(string dir, string file_params, Q_tensor Q, string[] colours, bool delete_temp_files)
    {
        System_functions.Check_directory_existence(dir);
        Parse_image_output_settings(file_params,  out bool two_d, out bool beta, out bool n, out bool zoom_in, out bool diagonal, out int factor, out int N_r, out int plane_n, out int zoom1, out int zoom2, out int zoom3, out int zoom_size, out double[] normal);
        Parse_POVray_colour_settings(file_params, out int colourss, out string[] patterns, out string[] min_to_max, out double[][] iso_s, out double[] iso_c, out double[][] rgb);

        #region Setting up display pane

        int axis_1, axis_2, temp;
        
        axis_1 = plane_n + 1;
        if (axis_1 > 2) { axis_1 = 0; }
        axis_2 = plane_n - 1;
        if (axis_2 < 0) { axis_2 = 2; }
        if (axis_2 < axis_1)
        {
            temp = axis_1;
            axis_1 = axis_2;
            axis_2 = temp;
        }

        #endregion

        #region Temporary files

        double[,,] field;
        int Nx, Ny, Nz;
        double zero = 0.0;
        foreach (string pattern in patterns)
        {
            field = Analysis.Scalar_array_normalized(Q, pattern, out zero);
            Nx = field.GetLength(0);
            Ny = field.GetLength(1);
            Nz = field.GetLength(2);

            #region Diagonal

            if (diagonal)
            {
                double plane, plane_x, plane_y;
                double[] normal_n = Analysis.Vector_normalization(normal);
                Analysis.Plane_base_vectors(normal_n, out double[] e1, out double[] e2);

                using (StreamWriter writer = new StreamWriter(Path.Combine(dir, pattern + ".txt"), false))
                {
                    for (int i = 0; i < Nx; i++)
                    {
                        for (int j = 0; j < Ny; j++)
                        {
                            for (int k = 0; k < Nz; k++)
                            {
                                plane = (double)i * normal_n[0] + (double)j * normal_n[1] + (double)k * normal_n[2] - (double)N_r;
                                if (Math.Abs(plane) > 0.5) { continue; }

                                plane_x = (double)i * e1[0] + (double)j * e1[1];
                                plane_y = (double)i * e2[0] + (double)j * e2[1] + (double)k * e2[2];

                                writer.WriteLine("{0,6:F2} {1,6:F2} {2,8:F3}", plane_x, plane_y, field[i, j, k]);
                                if (k + 1 == Nz) { writer.WriteLine(); }
                            }
                        }
                    }
                }
            }

            #endregion

            #region Traditional

            else
            {                
                using (StreamWriter writer = new StreamWriter(Path.Combine(dir, pattern + ".txt"), false))
                {
                    int[] ijk = new int[3];
                    ijk[plane_n] = N_r;
                    for (ijk[axis_1] = 0; ijk[axis_1] < field.GetLength(axis_1); ijk[axis_1]++)
                    {
                        for (ijk[axis_2] = 0; ijk[axis_2] < field.GetLength(axis_2); ijk[axis_2]++)
                        {
                            if (zoom_in)
                            {
                                if (ijk[axis_1] < zoom1 || ijk[axis_1] > (zoom1 + zoom_size)) { continue; }
                                if (ijk[axis_2] < zoom2 || ijk[axis_2] > (zoom2 + zoom_size)) { continue; }
                            }
                            writer.WriteLine("{0,4} {1,4} {2,8:F3}", ijk[axis_1], ijk[axis_2], field[ijk[0], ijk[1], ijk[2]]);
                        }
                        writer.WriteLine();
                    }
                }
            }

            #endregion
        }
        
        #endregion

        string[] names = new string[patterns.Length];
        for (int i = 0; i < patterns.Length; i++) { names[i] = patterns[i] + ".txt"; }
        string GNU_name = GNUplot_heatmap(dir, names, colours, zero);
        System_functions.Run_GNUplot_script(GNU_name);
        Thread.Sleep(500);
        if (delete_temp_files) { foreach (string tmp in names) { File.Delete(Path.Combine(dir, tmp)); } }
    }

}
using System;
using System.Buffers.Binary;
using System.ComponentModel;
using System.Text;

namespace Class_library;

public static partial class IO_functions
{
    #region .ini Script

    /// <summary>
    /// Creates .pov and .ini files for creating multiple POVray scripts
    /// </summary>
    /// <param name="dir">Location for the files</param>
    /// <param name="N_files">Number of files</param>
    public static void POVray_ini_script(string dir, int N_files, string result_type)
    {
        System_functions.Check_directory_existence(dir);

        using (StreamWriter writer = new StreamWriter(Path.Combine(dir, "Script.ini"), false))
        {
            writer.WriteLine("Input_File_Name=Script.pov");
            writer.WriteLine("Output_to_File=true");
            writer.WriteLine("Output_File_Name={0}/", result_type);
            writer.WriteLine("Output_File_Type=N8");
            writer.WriteLine();
            writer.WriteLine("; these are the default values");
            writer.WriteLine("Initial_Clock=0.000");
            writer.WriteLine("Final_CLock=1.000");
            writer.WriteLine("Antialias=On");
            writer.WriteLine("Antialias_Threshold=0.05");
            writer.WriteLine("Output_Alpha=True");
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
            writer.WriteLine("Output_Alpha=True");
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

    #endregion

    #region Environment setup

    /// <summary>
    /// Writes the POVray script for the 3D view environment setup
    /// </summary>
    /// <param name="writer">Writing tool reference</param>
    public static void POVray_environment_3D(StreamWriter writer, bool transparent)
    {
        writer.WriteLine("#version 3.7;");
        writer.WriteLine("#include \"colors.inc\"");
        writer.WriteLine("#include \"textures.inc\"");
        writer.WriteLine("#include \"shapes.inc\"");
        writer.WriteLine();

        if (!transparent)
        {
            writer.WriteLine("background { color White }");
            writer.WriteLine();
        }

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
    public static void POVray_environment_3D(StreamWriter writer, bool transparent, int[] location, int[] look_at, int Nx, int Ny, int Nz)
    {
        writer.WriteLine("#version 3.7;");
        writer.WriteLine("#include \"colors.inc\"");
        writer.WriteLine("#include \"textures.inc\"");
        writer.WriteLine("#include \"shapes.inc\"");
        writer.WriteLine();

        if (!transparent)
        {
            writer.WriteLine("background { color White }");
            writer.WriteLine();
        }

        writer.WriteLine("camera {");
        writer.WriteLine("  location <{0}, {1}, {2}>", location[0], location[1], location[2]);
        writer.WriteLine("  look_at  <{0}, {1}, {2}>", look_at[0], look_at[1], look_at[2]);
        writer.WriteLine("}");
        writer.WriteLine();
        
        writer.WriteLine("light_source { <0, 0, -50> color White shadowless");
        writer.WriteLine("               area_light <100, 0, 0>, <0, 100, 0>, 5, 2");
        writer.WriteLine("               adaptive 1 jitter }");
        writer.WriteLine();

        writer.WriteLine("Wire_Box(<0,0,0>,<{0},{2},{1}>, 0.05, 0)", Nx, Ny, Nz);
        writer.WriteLine();
    }

    /// <summary>
    /// Writes the POVray script for the environment setup
    /// </summary>
    /// <param name="writer">Writing tool reference</param>
    public static void POVray_environment_orthographic(StreamWriter writer, int Nx, int Ny, bool transparent)
    {
        writer.WriteLine("#version 3.7;");
        writer.WriteLine("#include \"colors.inc\"");
        writer.WriteLine("#include \"textures.inc\"");
        writer.WriteLine("#include \"shapes.inc\"");
        writer.WriteLine();

        if (!transparent)
        {
            writer.WriteLine("background { color White }");
            writer.WriteLine();
        }

        writer.WriteLine("camera { orthographic");
        writer.WriteLine("  location <{0}, {1}, -{2}>", Nx / 2, Ny / 2, (Nx + Ny) / 2);
        writer.WriteLine("  look_at  <{0}, {1}, 0>", Nx / 2, Ny / 2);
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
    public static void POVray_environment_orthographic(StreamWriter writer, int zoom1, int zoom2, int zoom_size, bool transparent)
    {
        writer.WriteLine("#version 3.7;");
        writer.WriteLine("#include \"colors.inc\"");
        writer.WriteLine("#include \"textures.inc\"");
        writer.WriteLine("#include \"shapes.inc\"");
        writer.WriteLine();

        if (!transparent)
        {
            writer.WriteLine("background { color White }");
            writer.WriteLine();
        }

        writer.WriteLine("camera { orthographic");
        writer.WriteLine("  location <{0}, {1}, -{2}>", zoom1 + zoom_size / 2, zoom2 + zoom_size / 2, zoom_size);
        writer.WriteLine("  look_at  <{0}, {1}, 0>", zoom1 + zoom_size / 2, zoom2 + zoom_size / 2);
        writer.WriteLine("}");
        writer.WriteLine();

        writer.WriteLine("light_source { <50, 50, -50> color White shadowless");
        writer.WriteLine("               area_light <100, 0, 0>, <0, 100, 0>, 5, 5");
        writer.WriteLine("               adaptive 1 jitter }");
        writer.WriteLine();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="writer"></param>
    /// <param name="Nx"></param>
    /// <param name="Ny"></param>
    /// <param name="Nz"></param>
    /// <param name="N_r"></param>
    /// <param name="normal"></param>
    public static void POVray_environment_orthographic_diagonal(StreamWriter writer, int Nx, int Ny, int Nz, int zoom_size, int N_r, double[] normal, bool transparent)
    {
        double[] location, look_at, normal_n;
        
        location = new double[3];        
        look_at = new double[3];
        normal_n = Analysis.Vector_normalization(normal);
        double distance = Nx * normal_n[0] / 2.0 + Ny * normal_n[1] / 2.0 + Nz * normal_n[2] / 2.0 - N_r;

        look_at[0] = (double)Nx / 2.0 - distance * normal_n[0];
        look_at[1] = (double)Ny / 2.0 - distance * normal_n[1];
        look_at[2] = (double)Nz / 2.0 - distance * normal_n[2];

        //look_at[0] += zoom1 + (zoom_size - Nx) / 2.0;
        //look_at[1] += zoom2 + (zoom_size - Ny) / 2.0;
        //look_at[2] += zoom3 + (zoom_size - Nz) / 2.0;

        location[0] = look_at[0] - (double)zoom_size * normal_n[0];
        location[1] = look_at[1] - (double)zoom_size * normal_n[1];
        location[2] = look_at[2] - (double)zoom_size * normal_n[2];

        writer.WriteLine("#version 3.7;");
        writer.WriteLine("#include \"colors.inc\"");
        writer.WriteLine("#include \"textures.inc\"");
        writer.WriteLine("#include \"shapes.inc\"");
        writer.WriteLine();

        if (!transparent)
        {
            writer.WriteLine("background { color White }");
            writer.WriteLine();
        }

        writer.WriteLine("camera { orthographic");
        writer.WriteLine("  location <{0:F3}, {1:F3}, {2:F3}>", location[0], location[2], location[1]);
        writer.WriteLine("  look_at  <{0:F3}, {1:F3}, {2:F3}>", look_at[0], look_at[2], look_at[1]);
        writer.WriteLine("}");
        writer.WriteLine();

        writer.WriteLine("light_source { <0, 100, -50> color White shadowless");
        writer.WriteLine("               area_light <100, 0, 0>, <0, 100, 0>, 5, 5");
        writer.WriteLine("               adaptive 1 jitter }");
        writer.WriteLine();
        writer.WriteLine("light_source { <0, 100, 150> color White shadowless");
        writer.WriteLine("               area_light <100, 0, 100>, <0, 100, 100>, 5, 5");
        writer.WriteLine("               adaptive 1 jitter }");
        writer.WriteLine();
        writer.WriteLine("light_source { <100, 100, -50> color White shadowless");
        writer.WriteLine("               area_light <100, 0, 0>, <0, 0, 100>, 5, 5");
        writer.WriteLine("               adaptive 1 jitter }");
        writer.WriteLine();
        writer.WriteLine("light_source { <100, 100, 150> color White shadowless");
        writer.WriteLine("               area_light <100, 100, 0>, <100, 0, 100>, 5, 5");
        writer.WriteLine("               adaptive 1 jitter }");
        writer.WriteLine();
        writer.Write("light_source {");
        writer.WriteLine("<{0:F3}, {1:F3}, {2:F3}> color White shadowless", location[0], location[2], location[1]);
        writer.WriteLine("               adaptive 1 jitter }");
        writer.WriteLine();
    }

    #endregion

    #region Scalar field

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
    /// Writes the POVray script for drawing points with specific type
    /// </summary>
    /// <param name="writer">Writing tool reference</param>
    /// <param name="Q_type">Input Q type</param>
    /// <param name="type">Reference Q type value</param>
    /// <param name="N_r">Plane number</param>
    /// <param name="plane_n">Plane (0-yz or x=const, 1-xz or y=const, 2-xy or z=const)</param>
    public static void POVray_Q_type_2D(StreamWriter writer, int[,,] Q_type, int type, int N_r, int plane_n)
    {
        int axis1, axis2, temp;
        int[] ijk = new int[3];

        #region Setting up display pane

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

        writer.WriteLine("blob {");
        writer.WriteLine("  threshold 0.99");

        for (ijk[0] = 0; ijk[0] < Q_type.GetLength(0); ijk[0]++)
        {
            for (ijk[1] = 0; ijk[1] < Q_type.GetLength(1); ijk[1]++)
            {
                for (ijk[2] = 0; ijk[2] < Q_type.GetLength(2); ijk[2]++)
                {
                    if (ijk[plane_n] != N_r) { continue; }

                    if ((Q_type[ijk[0], ijk[1], ijk[2]] & (type)) != 0) 
                    {
                        writer.WriteLine("  sphere {");
                        writer.WriteLine("           <{0},{1},0>, 1.5, 0.6", ijk[axis1], ijk[axis2]);
                        writer.WriteLine("         }");
                    }
                }
            }
        }

        writer.WriteLine("  sphere {");
        writer.WriteLine("           <{0},0,{0}>, 0.5, 0.0", - Q_type.GetLength(0));
        writer.WriteLine("         }");

        writer.WriteLine("   scale 1");
        writer.WriteLine("   pigment {rgb <0,1,0>}");
        writer.WriteLine("   finish { phong 0.8 }");
        writer.WriteLine("}");
        writer.WriteLine();
    }

    public static void POVray_Q_type_2D_diagonal(StreamWriter writer, int[,,] Q_type, int factor, int zoom1, int zoom2, int zoom3, int zoom_size, int type, int N_r, double[] normal)
    {
        int Nx, Ny, Nz;
        Nx = Q_type.GetLength(0);
        Ny = Q_type.GetLength(1);
        Nz = Q_type.GetLength(2);
        double[] normal_n = Analysis.Vector_normalization(normal);
        double plane;

        writer.WriteLine("blob {");
        writer.WriteLine("  threshold 0.99");

        for (int i = 0; i < Math.Min(Nx, zoom1 + zoom_size); i++)
        {
            for (int j = 0; j < Math.Min(Ny, zoom2 + zoom_size); j++)
            {
                for (int k = 0; k < Math.Min(Nz, zoom3 + zoom_size); k++)
                {
                    plane = (double)i * normal_n[0] + (double)j * normal_n[1] + (double)k * normal_n[2] - (double)N_r;

                    if (Math.Abs(plane) > 0.5) { continue; }
                    if ((Q_type[i, j, k] & (Q_tensor.FROZEN)) == 0) { continue; }

                    if (i % factor == 0 && j % factor == 0 && k % factor == 0) 
                    {
                        writer.WriteLine("  sphere {");
                        writer.WriteLine("           <{0},{1},{2}>, 2.0, 0.6", i, k, j);
                        writer.WriteLine("         }");
                    }
                }
            }
        }

        writer.WriteLine("  sphere {");
        writer.WriteLine("           <{0},0,{0}>, 0.5, 0.0", - Q_type.GetLength(0));
        writer.WriteLine("         }");

        writer.WriteLine("   scale 1");
        writer.WriteLine("   pigment {rgb <0,1,0>}");
        writer.WriteLine("   finish { phong 0.8 }");
        writer.WriteLine("}");
        writer.WriteLine();
    }

    /// <summary>
    /// Writes the POVray script for drawing points with high beta
    /// </summary>
    /// <param name="writer">Writing tool reference</param>
    /// <param name="datoteka">Input file</param>
    /// <param name="rgb">RGB colour designation</param>
    public static void POVray_blob(StreamWriter writer, string[] datoteka, double[] rgb, double transmit)
    {
        string[] data;
        string[] separators = { "\t", " " };
        int x_i, y_j, z_k;

        writer.WriteLine("blob {");
        writer.WriteLine("  threshold 0.9");

        for (int i = 0; i < datoteka.Length; i++)
        {
            data = datoteka[i].Split(separators, StringSplitOptions.RemoveEmptyEntries);
            if (data.Length < 3) { continue; }

            x_i = int.Parse(data[0]);
            y_j = int.Parse(data[1]);
            z_k = int.Parse(data[2]);

            writer.WriteLine("  sphere {");
            writer.WriteLine("           <{0},{1},{2}>, 2.5, 1.0", x_i + 1, z_k, y_j + 1);
            writer.WriteLine("         }");
        }

        writer.WriteLine("   scale 1");
        writer.WriteLine("   pigment {{ rgb <{0},{1},{2}> transmit {3} }}", rgb[0], rgb[1], rgb[2], transmit);
        writer.WriteLine("   finish { phong 0.8 }");
        writer.WriteLine("}");
        writer.WriteLine();
    }

    public static void POVray_blob(StreamWriter writer, double[,,] field, double field_c, double[] rgb, double transmit)
    {
        writer.WriteLine("blob {");
        writer.WriteLine("  threshold {0}", field_c);

        for (int i = 0; i < field.GetLength(0); i++)
        {
            for (int j = 0; j < field.GetLength(1); j++)
            {
                for (int k = 0; k < field.GetLength(2); k++)
                {
                    if (field[i, j, k] <= field_c * 0.8) { continue; }
                    writer.WriteLine("  sphere {");
                    writer.WriteLine("           <{0},{1},{2}>, 1.5, {3}", i + 1, j + 1, k, field[i, j, k]);
                    writer.WriteLine("         }");
                }
            }
        }

        writer.WriteLine("  sphere {");
        writer.WriteLine("           <{0},0,{0}>, 0.5, 0.0", - field.GetLength(0));
        writer.WriteLine("         }");

        writer.WriteLine("   scale 1");
        writer.WriteLine("   pigment {{ rgb <{0},{1},{2}> transmit {3} }}", rgb[0], rgb[1], rgb[2], transmit);
        writer.WriteLine("   finish { phong 0.8 }");
        writer.WriteLine("}");
        writer.WriteLine();
    }
    
    /// <summary>
    /// Writes the POVray script for drawing points on a chosen 2D plane with scalar field values above a chosen threshold
    /// </summary>
    /// <param name="writer">Writing tool reference</param>
    /// <param name="field">Input scalar field</param>
    /// <param name="field_c">Threshold value</param>
    /// <param name="N_r">Plane location parameter</param>
    /// <param name="normal">Plane normal</param>
    /// <param name="rgb">RGB colour designation</param>
    /// <param name="transmit">Colour transparency designation</param>
    public static void POVray_blob_diagonal(StreamWriter writer, int[,,] type, double[,,] field, double field_c, bool negative, int N_r, double[] normal, double[] rgb, double transmit)
    {
        double plane;
        double[] normal_n = Analysis.Vector_normalization(normal);

        int sign = 1;
        if (negative) { sign = -1; }

        writer.WriteLine("blob {");
        writer.WriteLine("  threshold {0}", field_c);

        for (int i = 0; i < field.GetLength(0); i++)
        {
            for (int j = 0; j < field.GetLength(1); j++)
            {
                for (int k = 0; k < field.GetLength(2); k++)
                {
                    if (type[i, j, k] > Q_tensor.LC) { continue; }

                    plane = (double)i * normal_n[0] + (double)j * normal_n[1] + (double)k * normal_n[2] - (double)N_r;
                    if (Math.Abs(plane) > 0.5) { continue; }
                    if (field[i, j, k] * sign <= field_c * 0.8) { continue; }
                    writer.WriteLine("  sphere {");
                    writer.WriteLine("           <{0},{2},{1}>, 1.5, {3}", i + 1, j + 1, k, field[i, j, k] * sign);
                    writer.WriteLine("         }");
                }
            }
        }

        writer.WriteLine("  sphere {");
        writer.WriteLine("           <{0},0,{0}>, 0.5, 0.0", - field.GetLength(0));
        writer.WriteLine("         }");

        writer.WriteLine("   scale 1");
        writer.WriteLine("   pigment {{ rgb <{0},{1},{2}> transmit {3} }}", rgb[0], rgb[1], rgb[2], transmit);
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
    public static void POVray_beta(StreamWriter writer, string[] datoteka, double[,,] set)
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
            writer.WriteLine("{{rgb<{0:F2},0,{1:F2}>}}", (1.0 + set[x_i, y_j, z_k]), set[x_i, y_j, z_k]);
            writer.WriteLine("         }");
        }

        writer.WriteLine("   scale 1");
        writer.WriteLine("   pigment {rgb <1,0,0>}");
        writer.WriteLine("   finish { phong 0.8 }");
        writer.WriteLine("}");
        writer.WriteLine();
    }

    /// <summary>
    /// Writes the POVray script for drawing isosurfaces
    /// </summary>
    /// <param name="writer">Writing tool for reference</param>
    /// <param name="Nx">System size in x</param>
    /// <param name="Ny">System size in y</param>
    /// <param name="Nz">System size in z</param>
    /// <param name="n_colour">Number of colours</param>
    /// <param name="dir">Input file directory</param>
    /// <param name="df3_name">Input file name</param>
    /// <param name="iso_s">Transparency</param>
    /// <param name="rgb">RGB colours array</param>
    public static void POVray_isosurface(StreamWriter writer, int Nx, int Ny, int Nz, int n_colour, string dir, string[] df3_name, double[][] iso_s, double[][] rgb)
    {
        for (int i = 0; i < n_colour; i++)
        {
            writer.WriteLine("#declare ISO{0}=function {{", i);
            writer.WriteLine("    pattern {");
            writer.WriteLine("        density_file df3 \"{0}\"", Path.Combine(dir, df3_name[i]));
            writer.WriteLine("        interpolate 2");
            writer.WriteLine("        scale <{0},{2},{1}>", Nx + 2, Ny + 2, Nz + 2);
            writer.WriteLine("        translate -0.5");
            writer.WriteLine("    }");
            writer.WriteLine("}");
            writer.WriteLine();
        }
        
        for (int i = 0; i < n_colour; i++)
        {
            writer.WriteLine("isosurface {");
            writer.WriteLine("    function {{ ISO{0}(x,y,z) }}", i);
            writer.WriteLine("    accuracy 0.0001");
            //writer.WriteLine("    max_gradient 1.0");
            writer.WriteLine("    threshold {0:F3}", iso_s[i][1]);// / ushort.MaxValue));
            writer.WriteLine("    open");
            writer.WriteLine("    contained_by {{ box {{ <1,1,1> <{0},{2},{1}> }} }}", Nx - 1, Ny - 1, Nz - 1);
            writer.WriteLine("    pigment {{ rgb <{0},{1},{2}> transmit {3} }}", rgb[i][0], rgb[i][1], rgb[i][2], iso_s[i][0]);
            writer.WriteLine("    finish { phong 0.8 }");
            writer.WriteLine("}");
            writer.WriteLine();
        }
    }
    
    #endregion

    #region Director field
    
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
                writer.WriteLine("    texture { pigment { color Blue }");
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
    /// <param name="plane_n">Plane (0-yz or x=const, 1-xz or y=const, 2-xy or z=const)</param>
    public static void POVray_director_field(StreamWriter writer, string[] datoteka, int factor, int N_r, int plane_n)
    {
        string[] data;
        string[] separators = { "\t", " " };
        int ii, jj, plane, axis1, axis2, temp;
        double[] n_img = new double[3];

        #region Setting up display pane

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

        for (int i = 0; i < datoteka.Length; i++)
        {
            data = datoteka[i].Split(separators, StringSplitOptions.RemoveEmptyEntries);

            plane = int.Parse(data[plane_n]);
            if (plane != N_r) { continue; }

            ii = int.Parse(data[axis1]);
            jj = int.Parse(data[axis2]);

            if (ii % factor == 0 && jj % factor == 0)
            {
                n_img[0] = double.Parse(data[axis1 + 3]);
                n_img[1] = double.Parse(data[axis2 + 3]);
                n_img[2] = double.Parse(data[plane_n + 3]);

                writer.WriteLine("object{");
                writer.WriteLine("  Round_Cylinder");
                writer.Write("   (<{0:F3},{1:F3},{2:F3}>,", -n_img[0] * 2.0, -n_img[1] * 2.0, -n_img[2] * 2.0);
                writer.WriteLine("<{0:F3},{1:F3},{2:F3}>, 0.8, 0.1, 1)", n_img[0] * 2.0, n_img[1] * 2.0, n_img[2] * 2.0);
                writer.WriteLine("    texture { pigment { color Blue }");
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
    /// <param name="Q">Input Q tensor field</param>
    /// <param name="factor">Display each factor point</param>
    /// <param name="N_r">Plane number</param>
    /// <param name="plane_n">Plane (0-yz or x=const, 1-xz or y=const, 2-xy or z=const)</param>
    public static void POVray_director_field(StreamWriter writer, Q_tensor Q, int factor, int N_r, int plane_n)
    {
        int axis1, axis2, temp;
        int[] ijk = new int[3];

        #region Setting up display pane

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

        for (ijk[0] = 0; ijk[0] < Q.Nx; ijk[0]++)
        {
            for (ijk[1] = 0; ijk[1] < Q.Ny; ijk[1]++)
            {
                for (ijk[2] = 0; ijk[2] < Q.Nz; ijk[2]++)
                {
                    if (ijk[plane_n] != N_r) { continue; }
                    if ((Q.Q_type[ijk[0], ijk[1], ijk[2]] & (Q_tensor.FROZEN)) != 0) { continue; }

                    if (ijk[axis1] % factor == 0 && ijk[axis2] % factor == 0)
                    {
                        Analysis.Director_field(Q, ijk[0], ijk[1], ijk[2], out double[] n, 2);

                        writer.WriteLine("object{");
                        writer.WriteLine("  Round_Cylinder");
                        writer.Write("   (<{0:F3},{1:F3},{2:F3}>,", -n[axis1] * factor / 2.0, -n[axis2] * factor / 2.0, -n[plane_n] * factor / 2.0);
                        writer.WriteLine("<{0:F3},{1:F3},{2:F3}>, 0.8, 0.1, 1)", n[axis1] * factor / 2.0, n[axis2] * factor / 2.0, n[plane_n] * factor / 2.0);
                        writer.WriteLine("    texture { pigment { color Blue }");
                        writer.WriteLine("    finish { reflection 0.05 phong 1 }");
                        writer.WriteLine("  }");
                        writer.WriteLine("  translate<{0},{1},0>", ijk[axis1], ijk[axis2]);
                        writer.WriteLine("}");
                        writer.WriteLine();
                    }
                }
            }
        }
    }

    /// <summary>
    /// Writes the POVray script for drawing the director field
    /// </summary>
    /// <param name="writer">Writing tool reference</param>
    /// <param name="Q">Input Q tensor field</param>
    /// <param name="factor">Display each factor point</param>
    /// <param name="N_r">Plane number</param>
    /// <param name="normal">Plane normal</param>
    public static void POVray_director_field_diagonal(StreamWriter writer, Q_tensor Q, int factor, int zoom1, int zoom2, int zoom3, int zoom_size, int N_r, double[] normal, int N_eigen)
    {
        double plane, S;
        double[] normal_n = Analysis.Vector_normalization(normal);

        for (int i = zoom1; i < Math.Min(Q.Nx, zoom1 + zoom_size); i++)
        {
            for (int j = zoom2; j < Math.Min(Q.Ny, zoom2 + zoom_size); j++)
            {
                for (int k = zoom3; k < Math.Min(Q.Nz, zoom3 + zoom_size); k++)
                {
                    plane = (double)i * normal_n[0] + (double)j * normal_n[1] + (double)k * normal_n[2] - (double)N_r;

                    if (Math.Abs(plane) > 0.5) { continue; }
                    if ((Q.Q_type[i, j, k] & (Q_tensor.FROZEN)) != 0) { continue; }

                    if (i % factor == 0 && j % factor == 0 && k % factor == 0)
                    {
                        S = Analysis.Director_field(Q, i, j, k, out double[] n, N_eigen);

                        writer.WriteLine("object{");
                        writer.WriteLine("  Round_Cylinder");
                        writer.Write("   (<{0:F3},{1:F3},{2:F3}>,", -n[0] * S * factor / 2.0, -n[2] * S * factor  / 2.0, -n[1] * S * factor  / 2.0);
                        writer.WriteLine("<{0:F3},{1:F3},{2:F3}>, 0.2, 0.1, 1)", n[0] * S * factor  / 2.0, n[2] * S * factor  / 2.0, n[1] * S * factor  / 2.0);
                        if (N_eigen < 2) { writer.WriteLine("    texture { pigment { color LightBlue }"); }
                        else { writer.WriteLine("    texture { pigment { color Blue }"); }
                        writer.WriteLine("    finish { reflection 0.05 phong 1 }");
                        writer.WriteLine("  }");
                        writer.WriteLine("  translate<{0},{1},{2}>", i, k, j);
                        writer.WriteLine("}");
                        writer.WriteLine();
                    }
                }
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
    /// <param name="plane_n">Plane (0-yz or x=const, 1-xz or y=const, 2-xy or z=const)</param>
    public static void POVray_director_field(StreamWriter writer, string[] datoteka, int zoom1, int zoom2, int zoom_size, int N_r, int plane_n)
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

            if (ii > zoom1 && ii < zoom1 + zoom_size && jj > zoom2 && jj < zoom2 + zoom_size)
            {
                n_img[0] = double.Parse(data[axis1 + 3]);
                n_img[1] = double.Parse(data[axis2 + 3]);
                n_img[2] = double.Parse(data[plane_n + 3]);

                writer.WriteLine("object{");
                writer.WriteLine("  Round_Cylinder");
                writer.WriteLine("   (<{0:F3},{1:F3},{2:F3}>,<{0:F3},{1:F3},{2:F3}>, 0.2, 0.1, 1)", -n_img[0] / 2.0, -n_img[1] / 2.0, -n_img[2] / 2.0, n_img[0] / 2.0, n_img[1] / 2.0, n_img[2] / 2.0);
                writer.WriteLine("    texture { pigment { color Blue }");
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
    /// <param name="Q">Input Q tensor field</param>
    /// <param name="zoom1">Zoomed in location in first direction</param>
    /// <param name="zoom2">Zoomed in location in second direction</param>
    /// <param name="N_r">Plane number</param>
    /// <param name="plane_n">Plane (0-yz or x=const, 1-xz or y=const, 2-xy or z=const)</param>
    public static void POVray_director_field(StreamWriter writer, Q_tensor Q, int zoom1, int zoom2, int zoom_size, int N_r, int plane_n)
    {
        int axis1, axis2, temp;
        int[] ijk = new int[3];

        #region Setting up display pane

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

        ijk[plane_n] = N_r;
        for (ijk[axis1] = zoom1; ijk[axis1] < zoom1 + zoom_size; ijk[axis1]++)
        {
            for (ijk[axis2] = zoom2; ijk[axis2] < zoom2 + zoom_size; ijk[axis2]++)
            {
                if ((Q.Q_type[ijk[0], ijk[1], ijk[2]] & (Q_tensor.FROZEN)) != 0) { continue; }
                Analysis.Director_field(Q, ijk[0], ijk[1], ijk[2], out double[] n, 2);

                writer.WriteLine("object{");
                writer.WriteLine("  Round_Cylinder");
                writer.Write("   (<{0:F3},{1:F3},{2:F3}>,", -n[axis1] / 2.0, -n[axis2] / 2.0, -n[plane_n] / 2.0);
                writer.WriteLine("<{0:F3},{1:F3},{2:F3}>, 0.2, 0.1, 1)", n[axis1] / 2.0, n[axis2] / 2.0, n[plane_n] / 2.0);
                writer.WriteLine("    texture { pigment { color Blue }");
                writer.WriteLine("    finish { reflection 0.05 phong 1 }");
                writer.WriteLine("  }");
                writer.WriteLine("  translate<{0},{1},0>", ijk[axis1], ijk[axis2]);
                writer.WriteLine("}");
                writer.WriteLine();
            }
        }
    }

    /// <summary>
    /// Writes the POVray script for drawing the director field
    /// </summary>
    /// <param name="writer">Writing tool reference</param>
    /// <param name="Q">Input Q tensor field</param>
    /// <param name="factor">Display each factor point</param>
    /// <param name="N_r">Plane number</param>
    /// <param name="plane_n">Plane (0-yz or x=const, 1-xz or y=const, 2-xy or z=const)</param>
    public static void POVray_director_field_3D(StreamWriter writer, Q_tensor Q, int factor, int N_r, int plane_n)
    {
        int axis1, axis2, temp;
        int[] ijk = new int[3];

        #region Setting up display pane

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

        for (ijk[0] = 0; ijk[0] < Q.Nx; ijk[0]++)
        {
            for (ijk[1] = 0; ijk[1] < Q.Ny; ijk[1]++)
            {
                for (ijk[2] = 0; ijk[2] < Q.Nz; ijk[2]++)
                {
                    if (ijk[plane_n] != N_r) { continue; }
                    if ((Q.Q_type[ijk[0], ijk[1], ijk[2]] & (Q_tensor.FROZEN)) != 0) { continue; }

                    if (ijk[axis1] % factor == 0 && ijk[axis2] % factor == 0)
                    {
                        Analysis.Director_field(Q, ijk[0], ijk[1], ijk[2], out double[] n, 2);

                        writer.WriteLine("object{");
                        writer.WriteLine("  Round_Cylinder");
                        writer.Write("   (<{0:F3},{1:F3},{2:F3}>,", -n[0] * factor / 2.0, -n[2] * factor / 2.0, -n[1] * factor / 2.0);
                        writer.WriteLine("<{0:F3},{1:F3},{2:F3}>, 0.8, 0.1, 1)", n[0] * factor / 2.0, n[2] * factor / 2.0, n[1] * factor / 2.0);
                        writer.WriteLine("    texture { pigment { color Blue }");
                        writer.WriteLine("    finish { reflection 0.05 phong 1 }");
                        writer.WriteLine("  }");
                        writer.WriteLine("  translate<{0},{1},{2}>", ijk[0], ijk[2], ijk[1]);
                        writer.WriteLine("}");
                        writer.WriteLine();
                    }
                }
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

    #region Output

    /// <summary>
    /// Writes the POVray script for drawing beta in 3D
    /// </summary>
    /// <param name="dir">Output folder</param>
    /// <param name="Q">Input tensor</param>
    /// <param name="it">Iteration number used in naming</param>
    /// <param name="val_critical">Critical value, above which point gets drawn</param>
    public static void POVray_output_beta_3D(string dir, Q_tensor Q, int it, double val_critical, bool transparent)
    {
        System_functions.Check_directory_existence(dir);
        string filename = "Script_" + it.ToString() + ".pov";
        double beta;

        using (StreamWriter writer = new StreamWriter(Path.Combine(dir, filename), false))
        {
            POVray_environment_3D(writer, transparent);

            writer.WriteLine("blob {");
            writer.WriteLine("  threshold 0.9");

            for (int i = 0; i < Q.Nx; i++)
            {
                for (int j = 0; j < Q.Ny; j++)
                {
                    for (int k = 0; k < Q.Nz; k++)
                    {
                        beta = Analysis.Beta(Q.Q1[i, j, k], Q.Q2[i, j, k], Q.Q3[i, j, k], Q.Q4[i, j, k], Q.Q5[i, j, k]);
                        if (beta >= val_critical) 
                        { 
                            writer.WriteLine("{0,4}  {1,4}  {2,4}", i, j, k); 
                            writer.WriteLine("  sphere {");
                            writer.Write("           <{0},{1},{2}>, 2.5, 1.0 pigment ", i + 1, k, j + 1);
                            writer.WriteLine("         }");
                        }
                    }
                }
            }

            writer.WriteLine("   scale 1");
            writer.WriteLine("   pigment {rgb <1,0,0>}");
            writer.WriteLine("   finish { phong 0.8 }");
            writer.WriteLine("}");
            writer.WriteLine();
        }
    }

    /// <summary>
    /// Writes POVray files from director field, beta, or S files, with input parameters from input parameter file
    /// </summary>
    /// <param name="dir_in">Input folder</param>
    /// <param name="file_params">File with tensor parameters</param>
    /// <param name="dir_out">Output folder</param>
    /// <param name="file_POVray">File with function parameters</param>
    public static void POVray_output(string dir_in, string file_params, string dir_out, string file_POVray)
    {
        #region Function parameters

        System_functions.Check_directory_existence(dir_out);
        System_functions.Delete_files(dir_out, "*.pov");

        Parse_POVray_camera_settings(file_POVray, out int[] location, out int[] look_at, out bool transparent);
        Parse_system_size(file_params, out int Nx, out int Ny, out int Nz);
        Parse_image_output_settings(file_POVray, out bool two_D, out bool beta, out bool n, out bool zoom_in, out bool diagonal, out int factor, out int N_r, out int plane_n, out int zoom1, out int zoom2, out int zoom3, out int zoom_size, out double[] normal);
        Parse_POVray_colour_settings(file_POVray, out int colours, out string[] pattern, out string[] min_to_max, out double[][] iso_s, out double[] iso_c, out double[][] rgb);

        string[] files = Directory.GetFiles(dir_in, "*.txt");//pattern[0]);

        #endregion

        #region IO setup

        string[] name, datoteka;
        string add0, filename;
        int num_max = 0;
        int[] num = new int[files.Length];
        for (int i = 0; i < files.Length; i++)
        {
            name = files[i].Substring(0, files[i].Length - 4).Split("/", StringSplitOptions.RemoveEmptyEntries);
            num[i] = int.Parse(name[name.Length - 1]);
            if (num[i] > num_max) { num_max = num[i]; }
        }
        int divide;
        if (num.Length > 1) { divide = num_max / (num.Length - 1); }
        else { divide = 1; }
        for (int i = 0; i < num.Length; i++) { num[i] = num[i] / divide; }

        #endregion

        #region First colour

        POVray_ini_script(dir_out, files.Length - 1, "General");

        for (int i = 0; i < files.Length; i++)
        {
            if (num[i] < 10) { add0 = "00"; }
            else if (num[i] < 100) { add0 = "0"; }
            else { add0 = ""; }
            filename = "Script" + add0 + num[i].ToString() + ".pov";

            datoteka = File.ReadAllLines(files[i]);
            using (StreamWriter writer = new StreamWriter(Path.Combine(dir_out, filename), false))
            {
                if (two_D)
                {
                    POVray_environment_orthographic(writer, Nx, Ny, transparent);
                    if (beta) { POVray_beta_2D(writer, datoteka); }
                    if (n) 
                    { 
                        if (zoom_in) { POVray_director_field(writer, datoteka, zoom1, zoom2, zoom_size, N_r, plane_n); }
                        else { POVray_director_field(writer, datoteka, factor, N_r, plane_n); }
                    }
                }
                else
                {
                    POVray_environment_3D(writer, transparent, location, look_at, Nx, Ny, Nz);
                    if (beta) { POVray_blob(writer, datoteka, rgb[0], iso_s[0][0]); }
                    if (n) { POVray_director_field(writer, datoteka, factor, N_r); }
                }
            }
        }

        #endregion

        #region Other colours

        if (colours > 1)
        {
            string[] colour_files;
            for (int i = 1; i < colours; i++)
            {
                colour_files = Directory.GetFiles(dir_in, pattern[i]);
                for (int j = 0; j < files.Length; j++)
                {
                    if (num[j] < 10) { add0 = "00"; }
                    else if (num[j] < 100) { add0 = "0"; }
                    else { add0 = ""; }
                    filename = "Script" + add0 + num[j].ToString() + ".pov";

                    using (StreamWriter writer = new StreamWriter(Path.Combine(dir_out, filename), true))
                    {
                        if (pattern[i].Contains("insert")) { datoteka = File.ReadAllLines(colour_files[0]); }
                        else { datoteka = File.ReadAllLines(colour_files[j]); }
                        POVray_blob(writer, datoteka, rgb[i], iso_s[i][0]);
                    }
                }
            }
        }

        #endregion
    }

    /// <summary>
    /// Writes POVray files from tensor files, with function parameters from input parameter file
    /// </summary>
    /// <param name="dir_in">Input folder</param>
    /// <param name="dir_out">Output folder</param>
    /// <param name="file_POVray">File with function parameters</param>
    public static void POVray_output(string file_POVray, bool multirun, int run_count)
    {
        #region Function parameters

        Parse_IO_directories(file_POVray, out string dir_in, out string dir_out);
        System_functions.Check_directory_existence(dir_out);
        if (!multirun || run_count == 0) { System_functions.Delete_files(dir_out, "*.pov"); }

        string[] files = Directory.GetFiles(dir_in, "*0.txt");
        Q_tensor Q = new Q_tensor(files[0]); //"Parameters.yml"

        Parse_POVray_camera_settings(file_POVray, out int[] location, out int[] look_at, out bool transparent);
        Parse_image_output_settings(file_POVray, out bool two_D, out bool beta, out bool n, out bool zoom_in, out bool diagonal, out int factor, out int N_r, out int plane_n, out int zoom1, out int zoom2, out int zoom3, out int zoom_size, out double[] normal);
        Parse_POVray_colour_settings(file_POVray, out int colours, out string[] pattern, out string[] min_to_max, out double[][] iso_s, out double[] iso_c, out double[][] rgb);

        #endregion

        #region IO setup

        string[] name;
        string add0, filename, dir_PNG;
        double[,,] field;
        int num_max = 0;
        int[] num = new int[files.Length];
        for (int i = 0; i < files.Length; i++)
        {
            name = files[i].Substring(0, files[i].Length - 4).Split("/", StringSplitOptions.RemoveEmptyEntries);
            num[i] = int.Parse(name[name.Length - 1]);
            if (num[i] > num_max) { num_max = num[i]; }
        }
        int divide;
        if (num.Length > 1) { divide = num_max / (num.Length - 1); }
        else { divide = 1; }
        for (int i = 0; i < num.Length; i++) { num[i] = num[i] / divide; }

        if (two_D)
        {
            if (beta) { dir_PNG = "PNG_2D_beta";  }
            else if (n) { dir_PNG = "PNG_2D_director"; }
            else { dir_PNG = "PNG_2D_other"; }
        }
        else
        {
            if (beta) { dir_PNG = "PNG_3D_beta";  }
            else if (n) { dir_PNG = "PNG_3D_director"; }
            else { dir_PNG = "PNG_3D_other";  }
        }
        System_functions.Check_directory_existence(Path.Combine(dir_out, dir_PNG));

        if (multirun) 
        {
            IO_functions.Parse_multirun_settings(file_POVray, out string param_change, out string secondary, out int N_steps, out int c_x, out int c_y, out int c_z);
            POVray_ini_script(dir_out, N_steps, dir_PNG); 
        }
        else { POVray_ini_script(dir_out, files.Length - 1, dir_PNG); }

        #endregion

        #region Script

        for (int i = 0; i < files.Length; i++)
        {
            #region File zeroes

            if (multirun)
            {
                if (run_count < 10) { add0 = "00"; }
                else if (run_count < 100) { add0 = "0"; }
                else { add0 = ""; }
                filename = "Script" + add0 + run_count.ToString() + ".pov";
            }
            else
            {
                if (num[i] < 10) { add0 = "00"; }
                else if (num[i] < 100) { add0 = "0"; }
                else { add0 = ""; }
                filename = "Script" + add0 + num[i].ToString() + ".pov";
            }

            #endregion

            Fill_3D_Q_tensor(files[i], Q.Nx, Q.Ny, Q.Nz, Q.Q_type, Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5);
            using (StreamWriter writer = new StreamWriter(Path.Combine(dir_out, filename), false))
            {
                #region 2D
                if (two_D)
                {
                    if (diagonal) {POVray_environment_orthographic_diagonal(writer, Q.Nx, Q.Ny, 2 * Q.Nz, zoom_size, N_r, normal, transparent); }
                    else if (zoom_in) { POVray_environment_orthographic(writer,  zoom1, zoom2, zoom_size, transparent); }
                    else { POVray_environment_orthographic(writer, Q.Nx, Q.Ny, transparent); }
                    
                    if (beta) 
                    {
                        //field = Analysis.Scalar_array(Q, pattern[0]);
                        //POVray_blob(writer, field, Parameters.beta_c, rgb[0], iso_s[0][0]); 

                        if  (diagonal)
                        {
                            for (int j = 0; j < colours; j++)
                            {
                                field = Analysis.Scalar_array(Q, pattern[j]);
                                if (min_to_max[j] == "negative") { POVray_blob_diagonal(writer, Q.Q_type, field, iso_s[j][1], true, N_r, normal, rgb[j], iso_s[j][0]); }
                                else { POVray_blob_diagonal(writer, Q.Q_type, field, iso_s[j][1], false, N_r, normal, rgb[j], iso_s[j][0]); }
                            }
                        }
                        else
                        {
                            string[] df3_filenames = new string[colours];
                            for (int j = 0; j < colours; j++)
                            {
                                field = Analysis.Scalar_array(Q, pattern[j]);
                                df3_filenames[j] = pattern[j] + "_" + min_to_max[j] + num[i].ToString() + ".df3";
                                Binary_16bit_scalar_field_scaled(Path.Combine(dir_out, "DF3_files"), df3_filenames[j], field, Q.Q_type, min_to_max[j], iso_c[j], Q.Nx, Q.Ny, Q.Nz);
                            }

                            POVray_isosurface(writer, Q.Nx, Q.Ny, Q.Nz, colours, "DF3_files", df3_filenames, iso_s, rgb);
                        }
                    }
                    if (n) 
                    {
                        if (diagonal) 
                        { 
                            POVray_director_field_diagonal(writer, Q, factor, zoom1, zoom2, zoom3, zoom_size, N_r, normal, 1); 
                            POVray_director_field_diagonal(writer, Q, factor, zoom1, zoom2, zoom3, zoom_size, N_r, normal, 2); 
                            POVray_Q_type_2D_diagonal(writer, Q.Q_type, factor, zoom1, zoom2, zoom3, zoom_size, Q_tensor.FROZEN, N_r, normal);
                        }
                        else
                        {
                            if (zoom_in) { POVray_director_field(writer, Q, zoom1, zoom2, zoom_size, N_r, plane_n); }
                            else { POVray_director_field(writer, Q, factor, N_r, plane_n); }
                            POVray_Q_type_2D(writer, Q.Q_type, Q_tensor.FROZEN, N_r, plane_n);
                        }
                        
                    }
                }
                #endregion
                #region 3D
                else
                {
                    POVray_environment_3D(writer, transparent, location, look_at, Q.Nx, Q.Ny, Q.Nz);
                    if (beta) 
                    {
                        string[] df3_filenames = new string[colours];
                        for (int j = 0; j < colours; j++)
                        {
                            field = Analysis.Scalar_array(Q, pattern[j]);
                            df3_filenames[j] = pattern[j] + "_" + min_to_max[j] + num[i].ToString() + ".df3";
                            Binary_16bit_scalar_field_scaled(Path.Combine(dir_out, "DF3_files"), df3_filenames[j], field, Q.Q_type, min_to_max[j], iso_c[j], Q.Nx, Q.Ny, Q.Nz);
                        }

                        POVray_isosurface(writer, Q.Nx, Q.Ny, Q.Nz, colours, "DF3_files", df3_filenames, iso_s, rgb);
                    }
                    if (n) 
                    { 
                        POVray_director_field_3D(writer, Q, factor, 0, plane_n);
                        POVray_director_field_3D(writer, Q, factor, Q.Nz - 1, plane_n); 
                    }
                }
                #endregion
            }
        }

        #endregion
    }

    #endregion

    #region Scalar field files for isosurface calculation

    public static void Binary_16bit_scalar_field(string dir, string filename, string extension, int[,,] field, bool min_to_max, int Nx, int Ny, int Nz)
    {
        System_functions.Check_directory_existence(dir);
        string name = filename + extension;
        int[] min_max = Analysis.Array_extremes(field);
        if ((min_max[1] - min_max[0]) > (int)ushort.MaxValue) { min_max[1] = min_max[0] + (int)short.MaxValue; }
        if (min_max[0] < (int)short.MinValue) { min_max[0] = (int)short.MinValue; }
        if (min_max[1] > (int)short.MaxValue) { min_max[1] = (int)short.MaxValue; }
        double value1;
        ushort[,,] value2 = new ushort[Nx, Ny, Nz];

        using (var stream = File.Open(Path.Combine(dir, name), FileMode.Create))
        {
            using (BinaryWriter writer = new BinaryWriter(stream))
            {
                writer.Write(BinaryPrimitives.ReverseEndianness((short)Nx));
                writer.Write(BinaryPrimitives.ReverseEndianness((short)Nz));
                writer.Write(BinaryPrimitives.ReverseEndianness((short)Ny));

                for (int j = 0; j < Ny; j++)
                {
                    for (int k = 0; k < Nz; k++)
                    {
                        for (int i = 0; i < Nx; i++)
                        {
                            if (min_to_max) { value1 = field[i, j, k] - min_max[0]; }
                            else { value1 = Math.Abs(field[i, j, k]); }

                            if (value1 < 0.0) { value2[i, j, k] = 0; }
                            else if (value1 > (int)ushort.MaxValue) { value2[i, j, k] = ushort.MaxValue; }
                            else { value2[i, j, k] = (ushort)value1; }

                            writer.Write(BinaryPrimitives.ReverseEndianness(value2[i,  j, k]));
                        }
                    }
                }
            }
        }
    }

    public static void Binary_16bit_scalar_field(string dir, string filename, string extension, double[,,] field, bool min_to_max, int Nx, int Ny, int Nz)
    {
        System_functions.Check_directory_existence(dir);
        string name = filename + extension;
        double[] min_max = Analysis.Array_extremes(field);
        if ((min_max[1] - min_max[0]) > (double)ushort.MaxValue) { min_max[1] = min_max[0] + (double)short.MaxValue; }
        if (min_max[0] < (double)short.MinValue) { min_max[0] = (double)short.MinValue; }
        if (min_max[1] > (double)short.MaxValue) { min_max[1] = (double)short.MaxValue; }
        double value1;
        ushort[,,] value2 = new ushort[Nx, Ny, Nz];

        using (var stream = File.Open(Path.Combine(dir, name), FileMode.Create))
        {
            using (BinaryWriter writer = new BinaryWriter(stream))
            {
                writer.Write(BinaryPrimitives.ReverseEndianness((short)Nx));
                writer.Write(BinaryPrimitives.ReverseEndianness((short)Nz));
                writer.Write(BinaryPrimitives.ReverseEndianness((short)Ny));

                for (int j = 0; j < Ny; j++)
                {
                    for (int k = 0; k < Nz; k++)
                    {
                        for (int i = 0; i < Nx; i++)
                        {
                            if (min_to_max) { value1 = field[i, j, k] - min_max[0]; }
                            else { value1 = Math.Abs(field[i, j, k]); }

                            if (value1 < 0.0) { value2[i, j, k] = 0; }
                            else if (value1 > (double)ushort.MaxValue) { value2[i, j, k] = ushort.MaxValue; }
                            else { value2[i, j, k] = (ushort)value1; }

                            writer.Write(BinaryPrimitives.ReverseEndianness(value2[i,  j, k]));
                        }
                    }
                }
            }
        }
    }

    public static void Binary_16bit_scalar_field_scaled(string dir, string filename, double[,,] field, int[,,] exclusions, string min_to_max, double factor, int Nx, int Ny, int Nz)
    {
        System_functions.Check_directory_existence(dir);
        double[] min_max = Analysis.Array_extremes(field);
        double value1;
        ushort value2;
        
        using (var stream = File.Open(Path.Combine(dir, filename), FileMode.Create))
        {
            using (BinaryWriter writer = new BinaryWriter(stream))
            {
                writer.Write(BinaryPrimitives.ReverseEndianness((short)(Nx + 2)));
                writer.Write(BinaryPrimitives.ReverseEndianness((short)(Nz + 2)));
                writer.Write(BinaryPrimitives.ReverseEndianness((short)(Ny + 2)));

                int ii, jj, kk;
                min_to_max = min_to_max.ToLower();
                for (int j = -1; j <= Ny; j++)
                {
                    jj = j;
                    if (j < 0) { jj = 0; }
                    else if (j >= Ny) { jj = Ny - 1; }

                    for (int k = -1; k <= Nz; k++)
                    {
                        kk = k;
                        if (k < 0) { kk = 0; }
                        else if (k >= Nz) { kk = Nz - 1; }

                        for (int i = -1; i <= Nx; i++)
                        {
                            ii = i;
                            if (i < 0) { ii = 0; }
                            else if (i >= Nx) { ii = Nx - 1; }

                            switch (min_to_max)
                            {
                                case "min_to_max":
                                    value1 = field[ii, jj, kk] - min_max[0];
                                    break;
                                case "absolute":
                                    value1 = Math.Abs(field[ii, jj, kk]);
                                    break;
                                case "negative":
                                    value1 = -field[ii, jj, kk];
                                    break;
                                case "one_minus":
                                    value1 = 1.0 - field[ii, jj, kk];
                                    break;
                                case "only_positive":
                                    value1 = field[ii, jj, kk];
                                    if (value1 < 0.0) { value1 = 0.0; }
                                    break;
                                case "only_negative":
                                    value1 = -field[ii, jj, kk];
                                    if (value1 < 0.0) { value1 = 0.0; }
                                    break;
                                case "general":
                                default:
                                    value1 = field[ii, jj, kk];
                                    break;
                            }
                            value1 *= factor;

                            if (exclusions[ii, jj, kk] > 33 && filename.Contains("S")) { value1 = (double)ushort.MaxValue; }
                            if (exclusions[ii, jj, kk] > 2 && filename.Contains("splay")) { value1 = 0.0; }
                            if (exclusions[ii, jj, kk] > 2 && filename.Contains("twist")) { value1 = 0.0; }

                            if (value1 < 0.0) { value2 = 0; }
                            else if (value1 > (double)ushort.MaxValue) { value2 = ushort.MaxValue; }
                            else { value2 = (ushort)value1; }
                            
                            writer.Write(BinaryPrimitives.ReverseEndianness(value2));
                        }
                    }
                }
            }
        }
    }

    public static void Binary_16bit_scalar_field_scaled(string dir, string filename, string extension, int[,,] field, bool min_to_max, int Nx, int Ny, int Nz)
    {
        System_functions.Check_directory_existence(dir);
        string name = filename + extension;
        int[] min_max = Analysis.Array_extremes(field);
        double factor, value1;
        ushort value2;
        
        if (min_to_max) { factor = (double)(ushort.MaxValue / (min_max[1] - min_max[0])); }
        else { factor = (double)(ushort.MaxValue / min_max[1]); }

        using (var stream = File.Open(Path.Combine(dir, name), FileMode.Create))
        {
            using (BinaryWriter writer = new BinaryWriter(stream))
            {
                writer.Write(BinaryPrimitives.ReverseEndianness((short)Nx));
                writer.Write(BinaryPrimitives.ReverseEndianness((short)Nz));
                writer.Write(BinaryPrimitives.ReverseEndianness((short)Ny));


                for (int j = 0; j < Ny; j++)
                {
                    for (int k = 0; k < Nz; k++)
                    {
                        for (int i = 0; i < Nx; i++)
                        {
                            if (min_to_max) { value1 = field[i, j, k] - min_max[0]; }
                            else { value1 = Math.Abs(field[i, j, k]); }
                            value1 *= factor;

                            if (value1 < 0.0) { value2 = 0; }
                            else if (value1 > (double)ushort.MaxValue) { value2 = ushort.MaxValue; }
                            else { value2 = (ushort)value1; }
                            
                            writer.Write(BinaryPrimitives.ReverseEndianness(value2));
                        }
                    }
                }
            }
        }
    }
    
    #endregion
}
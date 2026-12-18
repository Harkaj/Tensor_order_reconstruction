using System;
using System.Diagnostics;

namespace Class_library;

public static class System_functions
{
    /// <summary>
    /// Determines the operating system of the device
    /// </summary>
    /// <returns>String containing WIN, UNIX, or OTHER, for Windows, Unix, and other systems, respectively.</returns>
    public static string Determine_OS()
    {
        OperatingSystem os = Environment.OSVersion;
        PlatformID pid = os.Platform;

        switch (pid)
        {
            case PlatformID.Win32NT:
            case PlatformID.Win32S:
            case PlatformID.Win32Windows:
            case PlatformID.WinCE:
                return "WIN";
            case PlatformID.Unix:
                return "UNIX";
            default:
                return "OTHER";
        }
    }

    /// <summary>
    /// Runs specified GNUplot script from terminal
    /// </summary>
    /// <param name="gp_file">Path of GNUplot file</param>
    public static void Run_GNUplot_script(string gp_file)
    {
        Process plot = new Process();
        plot.StartInfo.FileName = "/usr/local/bin/gnuplot";
        plot.StartInfo.UseShellExecute = false;
        plot.StartInfo.RedirectStandardInput = true;
        plot.Start();

        StreamWriter sw = plot.StandardInput;
        sw.WriteLine("load '{0}'", gp_file);
        sw.Flush();
    }

    /// <summary>
    /// Check if directory exists, and if not, create it
    /// </summary>
    /// <param name="dir">Directory name</param>
    public static void Check_directory_existence(string dir)
    {
        if (!Directory.Exists(dir)) { Directory.CreateDirectory(dir); }
    }

    /// <summary>
    /// Check for existence of specific files within a directory
    /// </summary>
    /// <param name="dir">Directory</param>
    /// <param name="pattern">Pattern (e.g. "*.txt" for all .txt files)</param>
    /// <returns></returns>
    public static bool Check_file_existence(string dir, string pattern)
    {
        Check_directory_existence(dir);
        string[] files = Directory.GetFiles(dir, pattern);
        if (files.Length == 0) { return false; }
        return true;
    }

    /// <summary>
    /// Checks if the file has a size larger than zero (in other words, if it's empty)
    /// </summary>
    /// <param name="file">Input file</param>
    /// <returns>True if file is empty, false otherwise</returns>
    public static bool Check_is_file_empty(string file)
    {
        FileInfo info = new FileInfo(file);
        if (info.Length == 0) { return true; }
        return false;
    }

    /// <summary>
    /// Delete files within a directory that match a pattern
    /// </summary>
    /// <param name="dir">Directory</param>
    /// <param name="pattern">Pattern (e.g. "*.txt" for all .txt files)</param>
    public static void Delete_files(string dir, string pattern)
    {
        Check_directory_existence(dir);
        string[] files = Directory.GetFiles(dir, pattern);
        foreach (string file in files) { File.Delete(file); }
    }

    /// <summary>
    /// Copy files to keep for later use
    /// </summary>
    /// <param name="dir_in">Source directory</param>
    /// <param name="dir_out">Output directory</param>
    /// <param name="name_in">Source file name</param>
    /// <param name="name_out">Output file name</param>
    public static void Copy_files(string dir_in, string dir_out, string name_in, string name_out, bool overwrite)
    {
        Check_directory_existence(dir_out);
        string[] files = Directory.GetFiles(dir_in, name_in);
        foreach (string file in files) { File.Copy(file, Path.Combine(dir_out, name_out), overwrite); }  
    }

    public static bool Overwrite_file_parameters_output(string file, int count)
    {
        string[] data;
        string[] separators = { "\t", " ", ":", ",", "[", "]" };
        double sine, cosine;

        IO_functions.Parse_multirun_settings(file, out string param_change, out string secondary, out int N_steps, out int c_x, out int c_y, out int c_z);
        string[] old_file = File.ReadAllLines(file);

        cosine = Math.Cos(Math.PI * count / N_steps);
        sine = Math.Sin(Math.PI * count / N_steps);

        for (int i = 0; i < old_file.Length; i++)
        {
            data = old_file[i].Split(separators, StringSplitOptions.RemoveEmptyEntries);

            if (param_change == "ROTATE")
            {
                if (data[0] == "normal")
                {
                    switch (secondary)
                    {
                        case "X":
                            data[1] = "0.0";
                            data[2] = (-sine).ToString("F3");
                            data[3] = cosine.ToString("F3");
                            break;
                        case "Y":
                            data[1] = cosine.ToString("F3");
                            data[2] = 0.0.ToString("F3");
                            data[3] = sine.ToString("F3");
                            break;
                        case "Z":
                            data[1] = cosine.ToString("F3");
                            data[2] = sine.ToString("F3");
                            data[3] = 0.0.ToString("F3");
                            break;
                    }
                    old_file[i] = data[0] + ": [" + data[1] + ", " + data[2] + ", " + data[3] + "]";
                }
                if (data[0] == "N_r")
                {
                    switch (secondary)
                    {
                        case "X":
                            data[1] = ((double)c_y * (-sine) + (double)c_z * cosine).ToString("F0");
                            break;
                        case "Y":
                            data[1] = ((double)c_x * cosine + (double)c_z * sine).ToString("F0");
                            break;
                        case "Z":
                            data[1] = ((double)c_x * cosine + (double)c_y * sine).ToString("F0");
                            break;
                    }
                    old_file[i] = data[0] + ": " + data[1];
                }
            }            
        }

        using (StreamWriter writer = new StreamWriter(file, false))
        {
            foreach (string line in old_file) { writer.WriteLine(line); }
        }

        if (count <= N_steps) { return true; } else { return false; }
    }
}
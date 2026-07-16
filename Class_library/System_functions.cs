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
}
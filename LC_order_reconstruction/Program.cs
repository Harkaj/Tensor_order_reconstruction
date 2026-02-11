using System;
using Class_library;


namespace LC_order_reconstruction;
// See https://aka.ms/new-console-template for more information

public class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        string OS = System_functions.Determine_OS();
        switch (OS)
        {
            case "WIN":
                Console.WriteLine("Windows based OS");
                break;
            case "UNIX":
                Console.WriteLine("Unix based OS");
                break;
            default:
                Console.WriteLine("Other OS");
                break;
        }

    }
}

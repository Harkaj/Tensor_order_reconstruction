using System;

namespace Class_library;

public class Calculus
{
    /// <summary>
    /// First order derivation by chosen variable
    /// </summary>
    /// <param name="x_minus_1">Value in point i - 1</param>
    /// <param name="x_plus_1">Value in point i + 1</param>
    /// <param name="dx">Step length</param>
    /// <returns>First derivative</returns>
    public static double D(double x_minus_1, double x_plus_1, double dx)
    {
        double result = (x_plus_1 - x_minus_1) / (2 * dx);
        return result;
    }

    /// <summary>
    /// Second order derivation by chosen variable
    /// </summary>
    /// <param name="x_minus_1">Value in point i - 1</param>
    /// <param name="x">Value in point i</param>
    /// <param name="x_plus_1">Value in pointi + 1</param>
    /// <param name="dx">Step length</param>
    /// <returns>Second derivative</returns>
    public static double D2(double x_minus_1, double x, double x_plus_1, double dx)
    {
        double result = (x_plus_1 - 2.0 * x + x_minus_1) / (dx * dx);
        return result;
    }

}

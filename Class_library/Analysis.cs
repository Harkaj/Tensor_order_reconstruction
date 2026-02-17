using System;

namespace Class_library;

public class Analysis
{
    public static void Periodic_conditions(int N, int i, out int im, out int ip)
    {
        im = i - 1;
        ip = i + 1;
        if (im < 0) { im = N - 1; }
        if (ip > N - 1) { ip = 0; }
    }

    public static void Periodic_conditions_v2(int N, int i, out int im, out int ip)
    {
        im = (i - 1 + N) % N;
        ip = (i + 1) % N;
    }

    /// <summary>
    /// Performs linear interpolation for a chosen point in a 3D vector field
    /// </summary>
    /// <param name="field">Input vector field</param>
    /// <param name="x">Location on x</param>
    /// <param name="y">Location on y</param>
    /// <param name="z">Location on z</param>
    /// <param name="dx">Distance from point on x between 0 and 1</param>
    /// <param name="dy">Distance from point on y between 0 and 1</param>
    /// <param name="dz">Distance from point on z between 0 and 1</param>
    /// <returns></returns>
    public static double[] Interpolation_vector_3D(double[,,,] field, int x, int y, int z, double dx, double dy, double dz)
    {
        double fx00, fx01, fx10, fx11, fy0, fy1, ff;
        double[] v = new double[3];

        #region Linear interpolation

        for (int i = 0; i < v.Length; i++)
        {
            fx00 = field[x, y, z, i] * (1.0 - dx) + field[x + 1, y, z, i] * dx;
            fx10 = field[x, y + 1, z, i] * (1.0 - dx) + field[x + 1, y + 1, z, i] * dx;
            fx01 = field[x, y, z + 1, i] * (1.0 - dx) + field[x + 1, y, z + 1, i] * dx;
            fx11 = field[x, y + 1, z + 1, i] * (1.0 - dx) + field[x + 1, y + 1, z + 1, i] * dx;

            fy0 = fx00 * (1.0 - dy) + fx10 * dy;
            fy1 = fx01 * (1.0 - dy) + fx11 * dy;

            ff = fy0 * (1.0 - dz) + fy1 * dz;

            v[i] = ff;
        }

        #endregion

        #region Normalization

        double v_abs = Math.Sqrt(v[0] * v[0] + v[1] * v[1] + v[2] * v[2]);
        if (v_abs < 0.001)
        {
            v[0] = 0.0;
            v[1] = 0.0;
            v[2] = 1.0;
        }

        else
        {
            v[0] = v[0] / v_abs;
            v[1] = v[1] / v_abs;
            v[2] = v[2] / v_abs;
        }

        #endregion

        return v;
    }
        
    /// <summary>
    /// Izračuna pol trace od Q*Q
    /// </summary>
    /// <param name="q1"></param>
    /// <param name="q2"></param>
    /// <param name="q3"></param>
    /// <param name="q4"></param>
    /// <param name="q5"></param>
    /// <returns></returns>
    public static double Half_trQ_square(double q1, double q2, double q3, double q4, double q5)
    {
        double result = 3.0 * q1 * q1 + q2 * q2 + q3 * q3 + q4 * q4 + q5 * q5;
        return result;
    }

    /// <summary>
    /// Calculates half of trace Q*Q
    /// </summary>
    /// <param name="QQ">Input struct of the parameters</param>
    /// <returns></returns>
    public static double Half_trQ_square(Q_tensor.Q_point QQ)
    {
        double result = 3.0 * QQ.q1 * QQ.q1 + QQ.q2 * QQ.q2 + QQ.q3 * QQ.q3 + QQ.q4 * QQ.q4 + QQ.q5 * QQ.q5;
        return result;
    }
    /// <summary>
    /// Izračuna trace od Q*Q
    /// </summary>
    /// <param name="q1"></param>
    /// <param name="q2"></param>
    /// <param name="q3"></param>
    /// <param name="q4"></param>
    /// <param name="q5"></param>
    /// <returns></returns>
    public static double TrQ_square(double q1, double q2, double q3, double q4, double q5)
    {
        double result = 6.0 * q1 * q1 + 2.0 * q2 * q2 + 2.0 * q3 * q3 + 2.0 * q4 * q4 + 2.0 * q5 * q5;
        return result;
    }

    /// <summary>
    /// Izračuna trace od Q*Q*Q
    /// </summary>
    /// <param name="q1"></param>
    /// <param name="q2"></param>
    /// <param name="q3"></param>
    /// <param name="q4"></param>
    /// <param name="q5"></param>
    /// <returns></returns>
    public static double TrQ_cubed(double q1, double q2, double q3, double q4, double q5)
    {
        double result = -3.0 * (2.0 * q1 * q1 * q1 - 2.0 * q3 * q4 * q5 + q2 * (q5 * q5 - q4 * q4) + q1 * (-2.0 * q2 * q2 - 2.0 * q3 * q3 + q4 * q4 + q5 * q5));
        return result;
    }

    /// <summary>
    /// Izračuna beta kvadrat za Q
    /// </summary>
    /// <param name="q1"></param>
    /// <param name="q2"></param>
    /// <param name="q3"></param>
    /// <param name="q4"></param>
    /// <param name="q5"></param>
    /// <returns></returns>
    public static double Beta(double q1, double q2, double q3, double q4, double q5)
    {
        double trQ2, trQ3, result;

        trQ2 = 2.0 * Half_trQ_square(q1, q2, q3, q4, q5);
        trQ3 = TrQ_cubed(q1, q2, q3, q4, q5);

        if (trQ2 > 0.0)
        {
            result = 1 - (6.0 * trQ3 * trQ3) / (trQ2 * trQ2 * trQ2);
        }
        else
        {
            result = 0;
        }

        return result;
    }

}

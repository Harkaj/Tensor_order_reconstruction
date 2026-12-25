using System;

namespace Class_library;

public static class Analysis
{
    /// <summary>
    /// Setup the neigbour index values and wrap around the edge
    /// </summary>
    /// <param name="N">Size of array</param>
    /// <param name="i">Index value</param>
    /// <param name="im">Negative neighbour index value</param>
    /// <param name="ip">Positive neighbour index value</param>
    public static void Periodic_conditions(int N, int i, out int im, out int ip)
    {
        im = (i - 1 + N) % N;
        ip = (i + 1) % N;
    }

    /// <summary>
    /// Setup the neigbour index values and wrap around the edge
    /// </summary>
    /// <param name="N">Size of array</param>
    /// <param name="i">Index value</param>
    /// <param name="im">Negative neighbour index value</param>
    /// <param name="ip">Positive neighbour index value</param>
    public static void Periodic_conditions_v2(int N, int i, out int im, out int ip)
    {
        im = i - 1;
        ip = i + 1;
        if (im < 0) { im = N - 1; }
        if (ip > N - 1) { ip = 0; }
    }

    /// <summary>
    /// Normalizes a vector, making its length equal to 1
    /// </summary>
    /// <param name="v">Input vector</param>
    /// <returns>Normalized vector</returns>
    public static double[] Vector_normalization(double[] v)
    {
        double v_size = 0.0;
        double[] v_n = new double[v.Length];

        for (int i = 0; i < v.Length; i++) { v_size += v[i] * v[i]; }
        v_size = Math.Sqrt(v_size);

        if (v_size < 0.01) 
        { 
            for (int i = 0; i < v.Length; i++)
            {
                if (i == 0) { v[i] = 1.0; }
                else { v[i] = 0.0; }
            }
        }
        else
        {
            for (int i = 0; i < v.Length; i++) { v_n[i] = v[i] / v_size; }
        }

        return v_n;
    }

    public static void Plane_base_vectors(double[] normal, out double[] e1, out double[] e2)
    {
        e1 = new double[normal.Length];
        e2 = new double[normal.Length];

        if (normal[0] == 0.0 && normal[1] == 0.0) 
        { 
            e1[0] = 1.0; e1[1] = 0.0; e1[2] = 0.0; 
            e2[0] = 0.0; e2[1] = 1.0; e2[2] = 0.0;
        }
        else if (normal[0] == 0.0 && normal[2] == 0.0)
        {
            e1[0] = 1.0; e1[1] = 0.0; e1[2] = 0.0; 
            e2[0] = 0.0; e2[1] = 0.0; e2[2] = 1.0;
        }
        else if (normal[1] == 0.0 && normal[2] == 0.0)
        {
            e1[0] = 0.0; e1[1] = 1.0; e1[2] = 0.0; 
            e2[0] = 0.0; e2[1] = 0.0; e2[2] = 1.0;
        }
        else
        {
            if (Math.Abs(normal[1]) > 0.01) { e1[0] = 1.0; e1[1] = - normal[0] / normal[1]; }
            else { e1[0] = 0.0; e1[1] = 1.0; }
            e1[2] = 0.0;

            e2[0] = e1[1] * normal[2] - e1[2] * normal[1];
            e2[1] = e1[2] * normal[0] - e1[0] * normal[2];
            e2[2] = e1[0] * normal[1] - e1[1] * normal[0];
        }

        if (e1[0] < 0.0) { e1[0] = -e1[0]; e1[1] = -e1[1]; }
        if (e2[2] < 0.0) { e2[0] = -e2[0]; e2[1] = -e2[1]; e2[2] = -e2[2]; }
        
        e1 = Vector_normalization(e1);
        e2 = Vector_normalization(e2);
    }

    /// <summary>
    /// Return the minimum and maximum value contained in the array
    /// </summary>
    /// <param name="array">Input array</param>
    /// <returns>2-element array with minimum and maximum value</returns>
    public static int[] Array_extremes(int[] array)
    {
        int[] result = new int[2];

        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] < result[0]) { result[0] = array[i]; }
            if (array[i] > result[1]) { result[1] = array[i]; }
        }

        return result;
    }

    /// <summary>
    /// Return the minimum and maximum value contained in the array
    /// </summary>
    /// <param name="array">Input array</param>
    /// <returns>2-element array with minimum and maximum value</returns>
    public static int[] Array_extremes(int[,] array)
    {
        int[] result = new int[2];

        for (int i = 0; i < array.GetLength(0); i++)
        {
            for (int j = 0; j < array.GetLength(1); j++)
            {
                if (array[i, j] < result[0]) { result[0] = array[i, j]; }
                if (array[i, j] > result[1]) { result[1] = array[i, j]; }
            }
        }

        return result;
    }

    /// <summary>
    /// Return the minimum and maximum value contained in the array
    /// </summary>
    /// <param name="array">Input array</param>
    /// <returns>2-element array with minimum and maximum value</returns>
    public static int[] Array_extremes(int[,,] array)
    {
        int[] result = new int[2];

        for (int i = 0; i < array.GetLength(0); i++)
        {
            for (int j = 0; j < array.GetLength(1); j++)
            {
                for (int k = 0; k < array.GetLength(2); k++)
                {
                    if (array[i, j, k] < result[0]) { result[0] = array[i, j, k]; }
                    if (array[i, j, k] > result[1]) { result[1] = array[i, j, k]; }
                }   
            }
        }

        return result;
    }

    /// <summary>
    /// Return the minimum and maximum value contained in the array
    /// </summary>
    /// <param name="array">Input array</param>
    /// <returns>2-element array with minimum and maximum value</returns>
    public static double[] Array_extremes(double[] array)
    {
        double[] result = new double[2];

        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] < result[0]) { result[0] = array[i]; }
            if (array[i] > result[1]) { result[1] = array[i]; }
        }

        return result;
    }

    /// <summary>
    /// Return the minimum and maximum value contained in the array
    /// </summary>
    /// <param name="array">Input array</param>
    /// <returns>2-element array with minimum and maximum value</returns>
    public static double[] Array_extremes(double[,] array)
    {
        double[] result = new double[2];

        for (int i = 0; i < array.GetLength(0); i++)
        {
            for (int j = 0; j < array.GetLength(1); j++)
            {
                if (array[i, j] < result[0]) { result[0] = array[i, j]; }
                if (array[i, j] > result[1]) { result[1] = array[i, j]; }
            }
        }

        return result;
    }

    /// <summary>
    /// Return the minimum and maximum value contained in the array
    /// </summary>
    /// <param name="array">Input array</param>
    /// <returns>2-element array with minimum and maximum value</returns>
    public static double[] Array_extremes(double[,,] array)
    {
        double[] result = new double[2];

        for (int i = 0; i < array.GetLength(0); i++)
        {
            for (int j = 0; j < array.GetLength(1); j++)
            {
                for (int k = 0; k < array.GetLength(2); k++)
                {
                    if (array[i, j, k] < result[0]) { result[0] = array[i, j, k]; }
                    if (array[i, j, k] > result[1]) { result[1] = array[i, j, k]; }
                }   
            }
        }

        return result;
    }
    
    /// <summary>
    /// Performs linear interpolation for a chosen point in a 3D scalar field
    /// </summary>
    /// <param name="field">Input vector field</param>
    /// <param name="x">Location on x</param>
    /// <param name="y">Location on y</param>
    /// <param name="z">Location on z</param>
    /// <param name="dx">Distance from point on x between 0 and 1</param>
    /// <param name="dy">Distance from point on y between 0 and 1</param>
    /// <param name="dz">Distance from point on z between 0 and 1</param>
    /// <returns>Interpolated scalar value</returns>
    public static double Interpolation_3D(double[,,] field, int x, int y, int z, double dx, double dy, double dz)
    {
        double fx00, fx01, fx10, fx11, fy0, fy1, ff;
        double v;

        #region Linear interpolation

        fx00 = field[x, y, z] * (1.0 - dx) + field[x + 1, y, z] * dx;
        fx10 = field[x, y + 1, z] * (1.0 - dx) + field[x + 1, y + 1, z] * dx;
        fx01 = field[x, y, z + 1] * (1.0 - dx) + field[x + 1, y, z + 1] * dx;
        fx11 = field[x, y + 1, z + 1] * (1.0 - dx) + field[x + 1, y + 1, z + 1] * dx;

        fy0 = fx00 * (1.0 - dy) + fx10 * dy;
        fy1 = fx01 * (1.0 - dy) + fx11 * dy;

        ff = fy0 * (1.0 - dz) + fy1 * dz;

        v = ff;

        #endregion

        return v;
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
    /// <returns>Interpolated vector values</returns>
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
    /// Calculates half of trace of Q*Q
    /// </summary>
    /// <param name="q1">Parameter Q1</param>
    /// <param name="q2">Parameter Q2</param>
    /// <param name="q3">Parameter Q3</param>
    /// <param name="q4">Parameter Q4</param>
    /// <param name="q5">Parameter Q5</param>
    /// <returns>Half of Tr(Q*Q)</returns>
    public static double Half_trQ_square(double q1, double q2, double q3, double q4, double q5)
    {
        return 3.0 * q1 * q1 + q2 * q2 + q3 * q3 + q4 * q4 + q5 * q5;
    }

    /// <summary>
    /// Calculates trace of Q*Q
    /// </summary>
    /// <param name="q1">Parameter Q1</param>
    /// <param name="q2">Parameter Q2</param>
    /// <param name="q3">Parameter Q3</param>
    /// <param name="q4">Parameter Q4</param>
    /// <param name="q5">Parameter Q5</param>
    /// <returns>Tr(Q*Q)</returns>
    public static double TrQ_square(double q1, double q2, double q3, double q4, double q5)
    {
        return 6.0 * q1 * q1 + 2.0 * q2 * q2 + 2.0 * q3 * q3 + 2.0 * q4 * q4 + 2.0 * q5 * q5;
    }

    /// <summary>
    /// Calculates trace of Q*Q*Q
    /// </summary>
    /// <param name="q1">Parameter Q1</param>
    /// <param name="q2">Parameter Q2</param>
    /// <param name="q3">Parameter Q3</param>
    /// <param name="q4">Parameter Q4</param>
    /// <param name="q5">Parameter Q5</param>
    /// <returns>Tr(Q*Q*Q)</returns>
    public static double TrQ_cubed(double q1, double q2, double q3, double q4, double q5)
    {
        return -3.0 * (q1 * (2.0 * q1 * q1 - 2.0 * q2 * q2 - 2.0 * q3 * q3 + q4 * q4 + q5 * q5) + q2 * (q5 * q5 - q4 * q4) - 2.0 * q3 * q4 * q5);
    }

    /// <summary>
    /// Calculates the scalar order parameter for the 3D Q tensor field
    /// </summary>
    /// <param name="Q">Input Q tensor</param>
    /// <param name="i">Location in x</param>
    /// <param name="j">Location in y</param>
    /// <param name="k">Location in z</param>
    /// <returns>Scalar order parameter value</returns>
    public static double Scalar_order_parameter(Q_tensor Q, int i, int j, int k)
    {
        double S = TrQ_square(Q.Q1[i, j, k], Q.Q2[i, j, k], Q.Q3[i, j, k], Q.Q4[i, j, k], Q.Q5[i, j, k]);
        S = Math.Sqrt(S) / Q.P.tt;
        return S;
    }

    /// <summary>
    /// Izračuna beta kvadrat za Q
    /// </summary>
    /// <param name="q1">Parameter Q1</param>
    /// <param name="q2">Parameter Q2</param>
    /// <param name="q3">Parameter Q3</param>
    /// <param name="q4">Parameter Q4</param>
    /// <param name="q5">Parameter Q5</param>
    /// <returns>Beta value</returns>
    public static double Beta(double q1, double q2, double q3, double q4, double q5)
    {
        double trQ2, trQ3;

        trQ2 = TrQ_square(q1, q2, q3, q4, q5);
        trQ3 = TrQ_cubed(q1, q2, q3, q4, q5);

        if (trQ2 > 0.0) { return 1.0 - (6.0 * trQ3 * trQ3) / (trQ2 * trQ2 * trQ2); }
        else { return 0.0; }
    }

    /// <summary>
    /// Analyzes the Q tensor with selected analysis method and outputs the results
    /// </summary>
    /// <param name="Q">Input Q tensor</param>
    /// <param name="function">Analysis function</param>
    /// <returns>Scalar array</returns>
    public static double[,,] Scalar_array(Q_tensor Q, string function)
    {
        double[,,] result = new double[Q.Nx, Q.Ny, Q.Nz];

        for (int i = 0; i < Q.Nx; i++)
        {
            for (int j = 0; j < Q.Ny; j++)
            {
                for (int k = 0; k < Q.Nz; k++)
                {
                    switch (function)
                    {
                        case "beta":
                            result[i, j, k] = Beta(Q.Q1[i, j, k], Q.Q2[i, j, k], Q.Q3[i, j, k], Q.Q4[i, j, k], Q.Q5[i, j, k]);
                            break;
                        case "S":
                            result[i, j, k] = Scalar_order_parameter(Q, i, j, k);
                            //result[i, j, k] = Director_field(Q, i, j, k, out double[] n, 2);
                            break;
                        case "splay-bend":
                            result[i, j, k] = Splay_bend_parameter(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, Q.Nx, Q.Ny, Q.Nz, i, j, k, Q.P.dx, Q.P.dy, Q.P.dz);
                            break;
                        case "twist":
                            result[i, j, k] = Twist_parameter(Q.Q1, Q.Q2, Q.Q3, Q.Q4, Q.Q5, Q.Nx, Q.Ny, Q.Nz, i, j, k, Q.P.dx, Q.P.dy, Q.P.dz);
                            break;
                        case "type":
                        default:
                            result[i, j, k] = (double)Q.Q_type[i, j, k];
                            break;
                    }
                }
            }
        }
        
        return result;
    }

    /// <summary>
    /// Analyzes the Q tensor with selected analysis method and outputs the normalized [0-1] results
    /// </summary>
    /// <param name="Q">Input Q tensor</param>
    /// <param name="function">Analysis function</param>
    /// <param name="zero">Value of zero after normalization (zero or negative if all values were originally positive)</param>
    /// <returns>Normalized [0-1] scalar array</returns>
    public static double[,,] Scalar_array_normalized(Q_tensor Q, string function, out double zero)
    {
        double[,,] result = Scalar_array(Q, function);
        double min = 0.0, max = 0.0;
        zero = 0.0;

        for (int i = 0; i < Q.Nx; i++)
        {
            for (int j = 0; j < Q.Ny; j++)
            {
                for (int k = 0; k < Q.Nz; k++)
                {
                    if (result[i, j, k] < min) { min = result[i, j, k];}
                    if (result[i, j, k] > max) { max = result[i, j, k];}
                }
            }
        }

        switch (function)
        {
            case "beta":
                min = 0.0; max = 1.0;
                break;
            case "type":
                min = 0.0; max = 64.0;
                break;
        }

        if (min < -0.01) { zero = - min / (max - min); }

        for (int i = 0; i < Q.Nx; i++)
        {
            for (int j = 0; j < Q.Ny; j++)
            {
                for (int k = 0; k < Q.Nz; k++)
                {
                    result[i, j, k] = result[i, j, k] / (max - min);
                }
            }
        }

        return result;
    }

    /// <summary>
    /// Calculates the director from input order parameter tensor
    /// </summary>
    /// <param name="Q">Input order parameter tensor</param>
    /// <param name="i">Location in x</param>
    /// <param name="j">Location in y</param>
    /// <param name="k">Location in z</param>
    /// <param name="n">Output director</param>
    /// <param name="N_eigenvector">Output successive eigenvector</param>
    /// <returns>Scalar order parameter value</returns>
    public static double Director_field(Q_tensor Q, int i, int j, int k, out double[] n, int N_eigenvector)
    {
        double[,] matrix;
        double[] eigenvalues = new double[3];
        double[,] eigenvectors = new double[3, 3];
        double S;

        n = new double[3];
        matrix = Q_tensor_conversion(Q.Q1[i, j, k], Q.Q2[i, j, k], Q.Q3[i, j, k], Q.Q4[i, j, k], Q.Q5[i, j, k]);
        alglib.smatrixevd(matrix, 3, 1, true, out eigenvalues, out eigenvectors);

        S = TrQ_square(Q.Q1[i, j, k], Q.Q2[i, j, k], Q.Q3[i, j, k], Q.Q4[i, j, k], Q.Q5[i, j, k]);
        S = Math.Sqrt(S) / Q.P.tt;

        n[0] = eigenvectors[0, N_eigenvector];
        n[1] = eigenvectors[1, N_eigenvector];
        n[2] = eigenvectors[2, N_eigenvector];

        if (n[0] < 0.0) { n[0] = -n[0]; n[1] = -n[1]; n[2] = -n[2]; }

        return eigenvalues[2];
    }

    /// <summary>
    /// Calculates the director from input lipid order parameter tensor
    /// </summary>
    /// <param name="L">Input order parameter tensor</param>
    /// <param name="i">Location in x</param>
    /// <param name="j">Location in y</param>
    /// <param name="k">Location in z</param>
    /// <param name="n1">Output director for Q</param>
    /// <param name="n2">Output director for L</param>
    /// <param name="N_eigenvector">Output successive eigenvector</param>
    /// <returns>Scalar order parameter values for Q and L</returns>
    public static double[] Director_field(Lipid_bilayer L, int i, int j, int k, out double[] n1, out double[] n2, int N_eigenvector)
    {
        double[,] matrix;
        double[] eigenvalues = new double[3];
        double[,] eigenvectors = new double[3, 3];
        double[] S = new double[2];

        #region Q
        
        n1 = new double[3];
        matrix = Q_tensor_conversion(L.Q1[i, j, k], L.Q2[i, j, k], L.Q3[i, j, k], L.Q4[i, j, k], L.Q5[i, j, k]);
        alglib.smatrixevd(matrix, 3, 1, true, out eigenvalues, out eigenvectors);

        S[0] = TrQ_square(L.Q1[i, j, k], L.Q2[i, j, k], L.Q3[i, j, k], L.Q4[i, j, k], L.Q5[i, j, k]);
        S[0] = Math.Sqrt(S[0]) / L.rho_p;

        n1[0] = eigenvectors[0, N_eigenvector];
        n1[1] = eigenvectors[1, N_eigenvector];
        n1[2] = eigenvectors[2, N_eigenvector];

        if (n1[0] < 0.0) { n1[0] = -n1[0]; n1[1] = -n1[1]; n1[2] = -n1[2]; }

        #endregion

        #region L

        n2 = new double[3];
        matrix = Q_tensor_conversion(L.L1[i, j, k], L.L2[i, j, k], L.L3[i, j, k], L.L4[i, j, k], L.L5[i, j, k]);
        alglib.smatrixevd(matrix, 3, 1, true, out eigenvalues, out eigenvectors);

        S[1] = TrQ_square(L.L1[i, j, k], L.L2[i, j, k], L.L3[i, j, k], L.L4[i, j, k], L.L5[i, j, k]);
        S[1] = Math.Sqrt(S[1]) / L.P.tt;

        n2[0] = eigenvectors[0, N_eigenvector];
        n2[1] = eigenvectors[1, N_eigenvector];
        n2[2] = eigenvectors[2, N_eigenvector];

        if (n2[0] < 0.0) { n2[0] = -n2[0]; n2[1] = -n2[1]; n2[2] = -n2[2]; }

        #endregion

        return S; //eigenvalues[0];
    }

    /// <summary>
    /// Converts q parameters into tensor elements
    /// </summary>
    /// <param name="q1">Parameter Q1</param>
    /// <param name="q2">Parameter Q2</param>
    /// <param name="q3">Parameter Q3</param>
    /// <param name="q4">Parameter Q4</param>
    /// <param name="q5">Parameter Q5</param>
    /// <returns>Q tensor</returns>
    static double[,] Q_tensor_conversion(double q1, double q2, double q3, double q4, double q5)
    {
        double[,] matrix = new double[3, 3];

        matrix[0, 0] = q1 + q2;
        matrix[1, 1] = q1 - q2;
        matrix[2, 2] = -2.0 * q1;

        matrix[0, 1] = q3;
        matrix[0, 2] = q4;
        matrix[1, 2] = q5;
        /*
        matrix[1, 0] = q3;
        matrix[2, 0] = q4;
        matrix[2, 1] = q5;
        */
        return matrix;
    }

    /// <summary>
    /// Calculates the condensation term of the free energy
    /// </summary>
    /// <param name="q1">Parameter Q1</param>
    /// <param name="q2">Parameter Q2</param>
    /// <param name="q3">Parameter Q3</param>
    /// <param name="q4">Parameter Q4</param>
    /// <param name="q5">Parameter Q5</param>
    /// <param name="t">Reduced temperature parameter</param>
    /// <returns>Condensation term value</returns>
    public static double Energy_condensation(double q1, double q2, double q3, double q4, double q5, double t)
    {
        double trQ2, trQ3;

        trQ2 = Half_trQ_square(q1, q2, q3, q4, q5);
        trQ3 = TrQ_cubed(q1, q2, q3, q4, q5);

        return t * trQ2 / 3.0 + 2.0 * trQ3 / 3.0 + trQ2 * trQ2 / 2.0;
    }

    /// <summary>
    /// Calculates the elastic term of the free energy in the single elastic constant approximation
    /// </summary>
    /// <param name="Q1">Parameter field Q1</param>
    /// <param name="Q2">Parameter field Q2</param>
    /// <param name="Q3">Parameter field Q3</param>
    /// <param name="Q4">Parameter field Q4</param>
    /// <param name="Q5">Parameter field Q5</param>
    /// <param name="Nx">Size in x</param>
    /// <param name="Ny">Size in y</param>
    /// <param name="Nz">Size in z</param>
    /// <param name="i">Location in x</param>
    /// <param name="j">Location in y</param>
    /// <param name="k">Location in z</param>
    /// <param name="dx">Distance between neighbour points in x</param>
    /// <param name="dy">Distance between neighbour points in y</param>
    /// <param name="dz">Distance between neighbour points in z</param>
    /// <returns>Elastic term value</returns>
    public static double Energy_elastic_equal_L(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int Nx, int Ny, int Nz, int i, int j, int k, double dx, double dy, double dz)
    {
        double dq1_x, dq1_y, dq1_z, dq2_x, dq2_y, dq2_z, dq3_x, dq3_y, dq3_z, dq4_x, dq4_y, dq4_z, dq5_x, dq5_y, dq5_z, dq1, dq2, dq3, dq4, dq5;

        Analysis.Periodic_conditions(Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(Ny, j, out int jm, out int jp);
        Analysis.Periodic_conditions(Nz, k, out int km, out int kp);

        dq1_x = Calculus.D(Q1[im, j, k], Q1[ip, j, k], dx);
        dq1_y = Calculus.D(Q1[i, jm, k], Q1[i, jp, k], dy);
        dq1_z = Calculus.D(Q1[i, j, km], Q1[i, j, kp], dz);
        dq1 = dq1_x * dq1_x + dq1_y * dq1_y + dq1_z * dq1_z;

        dq2_x = Calculus.D(Q2[im, j, k], Q2[ip, j, k], dx);
        dq2_y = Calculus.D(Q2[i, jm, k], Q2[i, jp, k], dy);
        dq2_z = Calculus.D(Q2[i, j, km], Q2[i, j, kp], dz);
        dq2 = dq2_x * dq2_x + dq2_y * dq2_y + dq2_z * dq2_z;

        dq3_x = Calculus.D(Q3[im, j, k], Q3[ip, j, k], dx);
        dq3_y = Calculus.D(Q3[i, jm, k], Q3[i, jp, k], dy);
        dq3_z = Calculus.D(Q3[i, j, km], Q3[i, j, kp], dz);
        dq3 = dq3_x * dq3_x + dq3_y * dq3_y + dq3_z * dq3_z;

        dq4_x = Calculus.D(Q4[im, j, k], Q4[ip, j, k], dx);
        dq4_y = Calculus.D(Q4[i, jm, k], Q4[i, jp, k], dy);
        dq4_z = Calculus.D(Q4[i, j, km], Q4[i, j, kp], dz);
        dq4 = dq4_x * dq4_x + dq4_y * dq4_y + dq4_z * dq4_z;

        dq5_x = Calculus.D(Q5[im, j, k], Q5[ip, j, k], dx);
        dq5_y = Calculus.D(Q5[i, jm, k], Q5[i, jp, k], dy);
        dq5_z = Calculus.D(Q5[i, j, km], Q5[i, j, kp], dz);
        dq5 = dq5_x * dq5_x + dq5_y * dq5_y + dq5_z * dq5_z;

        return dq1 + dq2 + dq3 + dq4 + dq5;
    }

    /// <summary>
    /// Calculates the splay-bend parameter
    /// </summary>
    /// <param name="Q1">Parameter field Q1</param>
    /// <param name="Q2">Parameter field Q2</param>
    /// <param name="Q3">Parameter field Q3</param>
    /// <param name="Q4">Parameter field Q4</param>
    /// <param name="Q5">Parameter field Q5</param>
    /// <param name="Nx">Size in x</param>
    /// <param name="Ny">Size in y</param>
    /// <param name="Nz">Size in z</param>
    /// <param name="i">Location in x</param>
    /// <param name="j">Location in y</param>
    /// <param name="k">Location in z</param>
    /// <param name="dx">Distance between neighbour points in x</param>
    /// <param name="dy">Distance between neighbour points in y</param>
    /// <param name="dz">Distance between neighbour points in z</param>
    /// <returns>Splay-bend parameter value</returns>
    public static double Splay_bend_parameter(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int Nx, int Ny, int Nz, int i, int j, int k, double dx, double dy, double dz)
    {
        Analysis.Periodic_conditions(Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(Ny, j, out int jm, out int jp);
        Analysis.Periodic_conditions(Nz, k, out int km, out int kp);

        double dq1x, dq1y, dq1z, dq2x, dq2y, dq3xm, dq3xp, dq3, dq4xm, dq4xp, dq4, dq5ym, dq5yp, dq5;

        dq1x = Calculus.D2(Q1[im, j, k], Q1[i, j, k], Q1[ip, j, k], dx);
        dq1y = Calculus.D2(Q1[i, jm, k], Q1[i, j, k], Q1[i, jp, k], dy);
        dq1z = Calculus.D2(Q1[i, j, km], Q1[i, j, k], Q1[i, j, kp], dz);

        dq2x = Calculus.D2(Q2[im, j, k], Q2[i, j, k], Q2[ip, j, k], dx);
        dq2y = Calculus.D2(Q2[i, jm, k], Q2[i, j, k], Q2[i, jp, k], dy);

        dq3xm = Calculus.D(Q3[im, jm, k], Q3[ip, jm, k], dx);
        dq3xp = Calculus.D(Q3[im, jp, k], Q3[ip, jp, k], dx);
        dq3 = Calculus.D(dq3xm, dq3xp, dy);

        dq4xm = Calculus.D(Q4[im, j, km], Q4[ip, j, km], dx);
        dq4xp = Calculus.D(Q4[im, j, kp], Q4[ip, j, kp], dx);
        dq4 = Calculus.D(dq4xm, dq4xp, dz);

        dq5ym = Calculus.D(Q5[i, jm, km], Q5[i, jp, km], dy);
        dq5yp = Calculus.D(Q5[i, jm, kp], Q5[i, jp, kp], dy);
        dq5 = Calculus.D(dq5ym, dq5yp, dz);

        return dq1x + dq1y - 2.0 * dq1z + dq2x - dq2y + 2.0 * dq3 + 2.0 * dq4 + 2.0 * dq5;
    }

    /// <summary>
    /// Calculates the twist parameter for non-chiral systems
    /// </summary>
    /// <param name="Q1">Parameter field Q1</param>
    /// <param name="Q2">Parameter field Q2</param>
    /// <param name="Q3">Parameter field Q3</param>
    /// <param name="Q4">Parameter field Q4</param>
    /// <param name="Q5">Parameter field Q5</param>
    /// <param name="Nx">Size in x</param>
    /// <param name="Ny">Size in y</param>
    /// <param name="Nz">Size in z</param>
    /// <param name="i">Location in x</param>
    /// <param name="j">Location in y</param>
    /// <param name="k">Location in z</param>
    /// <param name="dx">Distance between neighbour points in x</param>
    /// <param name="dy">Distance between neighbour points in y</param>
    /// <param name="dz">Distance between neighbour points in z</param>
    /// <returns>Twist parameter value</returns>
    public static double Twist_parameter(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int Nx, int Ny, int Nz, int i, int j, int k, double dx, double dy, double dz)
    {
        Analysis.Periodic_conditions(Nx, i, out int im, out int ip);
        Analysis.Periodic_conditions(Ny, j, out int jm, out int jp);
        Analysis.Periodic_conditions(Nz, k, out int km, out int kp);

        double q1, q2, q3, q4, q5;
        double dq1x, dq1y, dq2x, dq2y, dq2z, dq3x, dq3y, dq3z, dq4x, dq4y, dq4z, dq5x, dq5y, dq5z;

        dq1x = Calculus.D(Q1[im, j, k], Q1[ip, j, k], dx);
        dq1y = Calculus.D(Q1[i, jm, k], Q1[i, jp, k], dy);

        dq2x = Calculus.D(Q2[im, j, k], Q2[ip, j, k], dx);
        dq2y = Calculus.D(Q2[i, jm, k], Q2[i, jp, k], dy);
        dq2z = Calculus.D(Q2[i, j, km], Q2[i, j, kp], dz);

        dq3x = Calculus.D(Q3[im, j, k], Q3[ip, j, k], dx);
        dq3y = Calculus.D(Q3[i, jm, k], Q3[i, jp, k], dy);
        dq3z = Calculus.D(Q3[i, j, km], Q3[i, j, kp], dz);

        dq4x = Calculus.D(Q4[im, j, k], Q4[ip, j, k], dx);
        dq4y = Calculus.D(Q4[i, jm, k], Q4[i, jp, k], dy);
        dq4z = Calculus.D(Q4[i, j, km], Q4[i, j, kp], dz);

        dq5x = Calculus.D(Q5[im, j, k], Q5[ip, j, k], dx);
        dq5y = Calculus.D(Q5[i, jm, k], Q5[i, jp, k], dy);
        dq5z = Calculus.D(Q5[i, j, km], Q5[i, j, kp], dz);

        q1 = Q1[i, j, k] * (3.0 * dq4y - dq5x);
        q2 = Q2[i, j, k] * (- 2.0 * dq3z + dq4y + dq5x);
        q3 = Q3[i, j, k] * (2.0 * dq2z - dq4x + dq5y);
        q4 = Q4[i, j, k] * (- 3.0 * dq1y - dq2y + dq3x - dq5z);
        q5 = Q5[i, j, k] * (3.0 * dq1x - dq2x - dq3y + dq4z);

        return q1 + q2 + q3 + q4 + q5;
    }

    /// <summary>
    /// Calculates the twist parameter for chiral systems
    /// </summary>
    /// <param name="Q1">Parameter field Q1</param>
    /// <param name="Q2">Parameter field Q2</param>
    /// <param name="Q3">Parameter field Q3</param>
    /// <param name="Q4">Parameter field Q4</param>
    /// <param name="Q5">Parameter field Q5</param>
    /// <param name="Nx">Size in x</param>
    /// <param name="Ny">Size in y</param>
    /// <param name="Nz">Size in z</param>
    /// <param name="i">Location in x</param>
    /// <param name="j">Location in y</param>
    /// <param name="k">Location in z</param>
    /// <param name="dx">Distance between neighbour points in x</param>
    /// <param name="dy">Distance between neighbour points in y</param>
    /// <param name="dz">Distance between neighbour points in z</param>
    /// <param name="q0">Chiral parameter</param>
    /// <returns>Chiral twist parameter value</returns>
    public static double Twist_parameter_chiral(double[,,] Q1, double[,,] Q2, double[,,] Q3, double[,,] Q4, double[,,] Q5, int Nx, int Ny, int Nz, int i, int j, int k, double dx, double dy, double dz, double q0)
    {
        double nonchiral = Twist_parameter(Q1, Q2, Q3, Q4, Q5, Nx, Ny, Nz, i, j, k, dx, dy, dz);
        double tr_Q2 = TrQ_square(Q1[i, j, k], Q2[i, j, k], Q3[i, j, k], Q4[i, j, k], Q5[i, j, k]);

        return nonchiral - 27.0 * q0 * tr_Q2 / 8.0;
    }
}

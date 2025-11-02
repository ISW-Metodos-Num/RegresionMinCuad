using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegresionMinCuad.WPF.Services
{
    public static class LeastSquares
    {
        public static double[] PolynomialRegression(DataTable points, int degree)
        {
            int n = degree;
            int m = points.Rows.Count;

            double[] S = new double[2 * n + 1];
            double[] T = new double[n + 1];

            for (int r = 0; r < m; r++)
            {
                double x = Convert.ToDouble(points.Rows[r]["X"]);
                double y = Convert.ToDouble(points.Rows[r]["Y"]);

                double xpow = 1.0;
                for (int k = 0; k <= 2 * n; k++)
                {
                    if (k == 0) S[k] += 1.0;
                    else { xpow *= x; S[k] += xpow; }
                }

                xpow = 1.0;
                for (int i = 0; i <= n; i++)
                {
                    if (i > 0) xpow *= x;
                    T[i] += y * xpow;
                }
            }

            // matriz aumentada de (n+1) × (n+2):
            int dim = n + 1;
            double[,] aug = new double[dim, dim + 1];
            for (int i = 0; i < dim; i++)
            {
                for (int j = 0; j < dim; j++)
                    aug[i, j] = S[i + j];
                aug[i, dim] = T[i];
            }

            return GaussJordanSolver.Solve(aug);
        }

        public static double[] MultipleLinearRegression(DataTable table, int nVariables)
        {
            int m = table.Rows.Count;
            int dim = nVariables + 1; 

           
            double[,] A = new double[dim, dim]; // X^T X
            double[] b = new double[dim];       // X^T y

            for (int r = 0; r < m; r++)
            {
                // fila de diseño: [1, x1, ..., xn]
                double[] row = new double[dim];
                row[0] = 1.0;
                for (int j = 1; j <= nVariables; j++)
                    row[j] = Convert.ToDouble(table.Rows[r][$"X{j}"]);

                double y = Convert.ToDouble(table.Rows[r]["Y"]);

                // acumular A += row^T * row, b += row^T * y
                for (int i = 0; i < dim; i++)
                {
                    b[i] += row[i] * y;
                    for (int j = 0; j < dim; j++)
                        A[i, j] += row[i] * row[j];
                }
            }

            // armar aumentada y resolver
            double[,] aug = new double[dim, dim + 1];
            for (int i = 0; i < dim; i++)
            {
                for (int j = 0; j < dim; j++)
                    aug[i, j] = A[i, j];
                aug[i, dim] = b[i];
            }

            return GaussJordanSolver.Solve(aug);
        }

        // Formatea con 6 decimales
        public static string FormatPolynomial(double[] a)
        {
            // y = a0 + a1 x + a2 x^2 + ...
            System.Text.StringBuilder sb = new();
            sb.Append("y = ");
            for (int i = 0; i < a.Length; i++)
            {
                string coef = a[i].ToString("F6");
                if (i == 0) sb.Append(coef);
                else if (i == 1) sb.Append($"  {coef}·x");
                else sb.Append($"  {coef}·x^{i}");
            }
            return sb.ToString();
        }

        public static string FormatLinear(double[] a, int nVariables)
        {
            // y = a0 + a1 x1 + a2 x2 + ...
            System.Text.StringBuilder sb = new();
            sb.Append("y = ");
            sb.Append(a[0].ToString("F6"));
            for (int j = 1; j <= nVariables; j++)
                sb.Append($"  {a[j].ToString("F6")}·x{j}");
            return sb.ToString();
        }
    }
}

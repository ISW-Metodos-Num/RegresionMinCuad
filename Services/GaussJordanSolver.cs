using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegresionMinCuad.WPF.Services
{
    class GaussJordanSolver
    {
        public static double[] Solve(double[,] aug)
        {
            int n = aug.GetLength(0);
            int m = aug.GetLength(1);
            for (int col = 0; col < n; col++)
            {
                // pivoteo parcial 
                int piv = col;
                double max = Math.Abs(aug[col, col]);
                for (int r = col + 1; r < n; r++)
                {
                    double val = Math.Abs(aug[r, col]);
                    if (val > max) { max = val; piv = r; }
                }
                if (Math.Abs(aug[piv, col]) < 1e-14)
                    throw new InvalidOperationException("Sistema singular o mal condicionado");

                // swap filas si hace falta
                if (piv != col)
                {
                    for (int c = col; c < m; c++)
                    {
                        (aug[col, c], aug[piv, c]) = (aug[piv, c], aug[col, c]);
                    }
                }

                // normalizar fila pivote a 1 en el pivote
                double pivVal = aug[col, col];
                for (int c = col; c < m; c++) aug[col, c] /= pivVal;

                
                for (int r = 0; r < n; r++)
                {
                    if (r == col) continue;
                    double factor = aug[r, col];
                    if (Math.Abs(factor) < 1e-15) continue;
                    for (int c = col; c < m; c++)
                    {
                        aug[r, c] -= factor * aug[col, c];
                    }
                }
            }

            // leer solucion 
            var x = new double[n];
            for (int i = 0; i < n; i++)
                x[i] = aug[i, n];
            return x;
        }
    }
}






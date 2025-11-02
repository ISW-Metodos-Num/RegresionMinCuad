using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//la neta no se si ponerlo, es que como en el poliniominal le pones grado 1 y ya hace esto
namespace RegresionMinCuad.WPF.Services
{
    public static class SimpleLinear
    {
        
        public static (double a0, double a1, double r2) Fit(DataTable points)
        {
            int m = points.Rows.Count;
            if (m < 2) throw new InvalidOperationException("Se requieren al menos 2 puntos wey");

            double n = m;
            double sx = 0, sy = 0, sxx = 0, syy = 0, sxy = 0;

            for (int i = 0; i < m; i++)
            {
                double x = Convert.ToDouble(points.Rows[i]["X"]);
                double y = Convert.ToDouble(points.Rows[i]["Y"]);
                sx += x;
                sy += y;
                sxx += x * x;
                syy += y * y;
                sxy += x * y;
            }

            double den = n * sxx - sx * sx;
            if (Math.Abs(den) < 1e-14) throw new InvalidOperationException("Varianza de X ~ 0. No se puede ajustar linea");

            double a1 = (n * sxy - sx * sy) / den;     
            double a0 = (sy - a1 * sx) / n;            

            double numR = (n * sxy - sx * sy);
            double denR = Math.Sqrt((n * sxx - sx * sx) * (n * syy - sy * sy));
            double r = (Math.Abs(denR) < 1e-14) ? 0.0 : numR / denR;
            double r2 = r * r;

            return (a0, a1, r2);
        }

        public static string FormatLine(double a0, double a1) =>
            $"y = {a0:F6}  {a1:F6}·x";
    }
}

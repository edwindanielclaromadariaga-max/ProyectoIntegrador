using System;
using System.Collections.Generic;
using System.Text;
using WinFormsApp1.Domain;

namespace WinFormsApp1.Tools
{
    internal static class Calculo
    {

        public static double VehiculoHoras(IEnumerable<Registro> registros, DateTime desde, DateTime hasta)
        {
            double total = 0;
            foreach (Registro r in registros)
            {
                DateTime ini = r.Entrada < desde ? desde : r.Entrada;
                DateTime fin = r.Salida ?? hasta;  
                if (fin > hasta) fin = hasta;
                if (fin > ini) total += (fin - ini).TotalHours;
            }
            return total;
        }

        public static double OcupacionPromedio(List<Registro> registros, DateTime desde, DateTime hasta)
        {
            return VehiculoHoras(registros, desde, hasta) / (hasta - desde).TotalHours;
        }

        public static double PorcentajeUso(List<Registro> registros, DateTime desde, DateTime hasta, int capacidad)
        {
            return 100.0 * OcupacionPromedio(registros, desde, hasta) / capacidad;
        }

        public static double TasaLlegadas(double h) 
        {
            double s = 1.5;
            return 50 * Math.Exp(-Math.Pow(h - 7, 2) / (2 * s * s))
                 + 35 * Math.Exp(-Math.Pow(h - 13, 2) / (2 * s * s));
        }

        public static double Simpson(Func<double, double> f, double a, double b, int n = 200)
        {
            double h = (b - a) / n;
            double suma = f(a) + f(b);
            for (int i = 1; i < n; i++)
                suma += f(a + i * h) * (i % 2 == 0 ? 2 : 4);
            return suma * h / 3;
        }
        public static int Ocupacion(IEnumerable<Registro> registros, DateTime t)
        {
            int n = 0;
            foreach (Registro r in registros)
                if (r.Entrada <= t && (r.Salida == null || r.Salida > t)) n++;
            return n;
        }


        public static List<Espacio> GenerarLayout(double alto, double ancho, Vehiculo.TipoVehiculo tipo)
        {
            if (tipo == Vehiculo.TipoVehiculo.Moto)
            {
                return GenerarLayout(alto, ancho, slotW: 3, slotH: 6, pasillo: 2, maxPorGrupo: 10);
            }
            return GenerarLayout(alto, ancho, slotW: 3, slotH: 6, pasillo: 3, maxPorGrupo: 8);
        }
        public static List<Espacio> GenerarLayout(double alto, double ancho,
            double slotW, double slotH, double pasillo, int maxPorGrupo)
        {
            List<Espacio> lista = new List<Espacio>();
            const double eps = 1e-9;

            double areaX = ancho - 2 * pasillo;
            double areaY = alto - 2 * pasillo;

            if (areaX < slotW || areaY < 2 * slotH)
            {
                return lista;
            }

            int porFila = 0;
            double usado = 0;
            while (true)
            {
                bool hayPasilloAntes = porFila > 0 && porFila % maxPorGrupo == 0;
                double necesita = slotW + (hayPasilloAntes ? pasillo : 0);
                if (usado + necesita > areaX + eps)
                {
                    break;
                }
                usado += necesita;
                porFila++;
            }

            int bloques = (int)((areaY + pasillo + eps) / (2 * slotH + pasillo));

            int fila = 0;
            for (int b = 0; b < bloques; b++)
            {
                double y0 = pasillo + b * (2 * slotH + pasillo);

                for (int par = 0; par < 2; par++)
                {
                    for (int c = 0; c < porFila; c++)
                    {
                        double x = pasillo + c * slotW + (c / maxPorGrupo) * pasillo;
                        lista.Add(new Espacio
                        {
                            X = x,
                            Y = y0 +par *slotH,
                            Ancho = slotW,
                            Alto = slotH,
                        });
                    }
                    fila++;
                }
            }
            return lista;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using WinFormsApp1.Contracts;

namespace WinFormsApp1.Domain
{
    internal class Espacio : IEntity<string>, IFactorycs<Espacio>, ISerialize<Espacio>
    {
        public string Id { get; set; }
        public Vehiculo.TipoVehiculo Tipo { get; set; }
        public bool Avaliable { get; set; }
        public string PlacaActual { get; set; }
        public string Seccion { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Ancho { get; set; }
        public double Alto { get; set; }
        public Espacio()
        {
            Id = string.Empty;
            Tipo = Vehiculo.TipoVehiculo.NoDefined;
            Avaliable = false;
            PlacaActual = string.Empty;
            Seccion = string.Empty;


        }
        private Espacio(double x, double y, double slotW, double slotH) 
        {
            X = x;
            Y = y;
            Ancho = slotW;
            Alto = slotH;
        }
        public static Espacio Create(double X, double Y, double Ancho, double Alto)
        {
            return new Espacio(X, Y,Ancho,Alto);
        }

        public static Espacio Create()
        {
            return new Espacio();
        }

        public static Espacio Create(string textCsv)
        {
            return Deserialize(textCsv);
        }

        public static Espacio Deserialize(string textSCV)
        {
            string[] datos = textSCV.Split(",");
            CultureInfo c = CultureInfo.InvariantCulture;
            return new Espacio
            {
                Id = datos[0],
                Tipo = Enum.Parse<Vehiculo.TipoVehiculo>(datos[1]),
                Avaliable = bool.Parse(datos[2]),
                PlacaActual = datos[3],
                Seccion = datos[4],
                X = double.Parse(datos[5], c),
                Y = double.Parse(datos[6],c),
                Ancho = double.Parse(datos[7], c),
                Alto = double.Parse(datos[8], c),
                
            };
        }

        public static string Serialize(Espacio obj)
        {
            CultureInfo c = CultureInfo.InvariantCulture;
            return $"{obj.Id},{obj.Tipo},{obj.Avaliable},{obj.PlacaActual},{obj.Seccion},{obj.X.ToString(c)},{obj.Y.ToString(c)},{obj.Ancho.ToString(c)},{obj.Alto.ToString(c)}";
        }
    }
}

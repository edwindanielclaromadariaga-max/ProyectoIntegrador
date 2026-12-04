using System;
using System.Collections.Generic;
using System.Text;
using WinFormsApp1.Contracts;

namespace WinFormsApp1.Domain
{
    internal class Vehiculo : IEntity<string>, ISerialize<Vehiculo>, IFactorycs<Vehiculo>
    {
        public string Id { get; set; }
        public TipoVehiculo tipo { get; set; }
        public long IdPersoma { get; set; }



        public enum TipoVehiculo
        {
            Carro, Moto, Cicla, NoDefined
        }

        public Vehiculo(){
            Id = string.Empty;
            tipo = TipoVehiculo.NoDefined;
            IdPersoma = 0;
        }
        public static Vehiculo Create()
        {
            return new Vehiculo();
        }

        public static Vehiculo Create(string textCsv)
        {
            return Deserialize(textCsv);
        }

        public static Vehiculo Deserialize(string textSCV)
        {
            string[] datos = textSCV.Split(',');
            return new Vehiculo
            {
                Id = datos[0],
                tipo = Enum.Parse<TipoVehiculo>(datos[1]),
                IdPersoma = long.Parse(datos[2])
            };
        }

        public static string Serialize(Vehiculo obj)
        {
            return $"{obj.Id},{obj.tipo},{obj.IdPersoma}";
        }

        public override string ToString()
        {
            return $"{Id},{tipo}";
        }
    }
}

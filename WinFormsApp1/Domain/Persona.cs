using System;
using System.Collections.Generic;
using System.Text;
using WinFormsApp1.Contracts;
using static WinFormsApp1.DinamicStructure.MyList;

namespace WinFormsApp1.Domain
{
    internal class Persona : IEntity<long>, IFactorycs<Persona>, ISerialize<Persona>
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public Cargo cargo { get; set; }
        public Lista<Vehiculo> VehiculoP { get; set; }
        public enum Cargo
        {
            Estudiante, Profesor, Administrativo, Visitante, noDefined
        }

        private Persona()
        {
            Id = 0;
            Name = string.Empty;
            cargo = Cargo.noDefined;
            VehiculoP = new Lista<Vehiculo>();
        }
        private Persona(long id)
        {
            Id = id;
            Name = string.Empty;
            cargo = Cargo.noDefined;
            VehiculoP = new Lista<Vehiculo>();
        }
        public static Persona Create(long id)
        {
            return new Persona(id);
        }
        public static Persona Create()
        {
            return new Persona();
        }

        public static Persona Create(string textCsv)
        {
            return Deserialize(textCsv);
        }

        public static Persona Deserialize(string textSCV)
        {
            string[] menber = textSCV.Split(",");
            return new Persona
            {
                Id = long.Parse(menber[0]),
                Name = menber[1],
                cargo = Enum.Parse<Cargo>(menber[2])
            };
        }

        public static string Serialize(Persona obj)
        {
            return $"{obj.Id},{obj.Name},{obj.cargo}";
        }
        public override string ToString()
        {
            return $"Cedula:{Id},{Name},{cargo}";
        }

    }

    
}

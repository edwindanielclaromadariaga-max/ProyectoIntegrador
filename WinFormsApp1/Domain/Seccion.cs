using System;
using System.Collections.Generic;
using System.Text;
using WinFormsApp1.Contracts;

namespace WinFormsApp1.Domain
{
    internal class Seccion : IEntity<string>, IFactorycs<Seccion>, ISerialize<Seccion>
    {
        public string Id { get; set; }
        public int Alto { get; set; }
        public int Ancho { get; set; }
        //public bool Teacher {  get; set; }
        private Seccion()
        {
            Id = string.Empty;
            Alto = 0;
            Ancho = 0;
            //Teacher = false;
        }

        public static Seccion Create()
        {
            return new Seccion();
        }

        public static Seccion Create(string textCsv)
        {
            string[] datos = textCsv.Split(',');
            return new Seccion
            {
                Id = datos[0],
                Alto = int.Parse(datos[1]),
                Ancho = int.Parse(datos[2]),
                // = bool.Parse(datos[3])
            };
        }

        public static Seccion Deserialize(string textSCV)
        {
            return Create(textSCV);
        }

        public static string Serialize(Seccion obj)
        {
            return $"{obj.Id},{obj.Alto},{obj.Ancho}";
        }
    }
}

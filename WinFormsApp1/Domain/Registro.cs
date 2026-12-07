using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using WinFormsApp1.Contracts;

namespace WinFormsApp1.Domain
{
    internal class Registro : IEntity<long>, ISerialize<Registro>, IFactorycs<Registro>
    {
        public long Id { get; set; }
        public string Placa { get; set; }
        public long IdPersona { get; set; }
        public string IdEspacio { get; set; }
        public DateTime Entrada { get; set; }
        public DateTime? Salida { get; set; }  
        public decimal Valor { get; set; }

        public bool YaSalio => Salida == null;

        private Registro()
        {
            Id = 0;
            Placa = string.Empty;
            IdPersona = 0;
            IdEspacio = string.Empty;
            Entrada = DateTime.Now;
            Salida = null;
        }

        public static Registro Create()
        {
            return new Registro();
        } 

        public static Registro Create(string textCsv)
        {
            return Deserialize(textCsv);
        } 

        public static Registro Deserialize(string textSCV)
        {
            string[] d = textSCV.Split(',');

            Registro registro = new Registro();
            registro.Id = long.Parse(d[0]);
            registro.Placa = d[1];
            registro.IdPersona = long.Parse(d[2]);
            registro.IdEspacio = d[3];
            registro.Entrada = DateTime.Parse(d[4], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);

            if (d.Length > 5 && d[5] != "")
            {
                registro.Salida = DateTime.Parse(d[5], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
            }
            else
            {
                registro.Salida = null;
            }

            if (d.Length > 6 && d[6] != "")
            {
                registro.Valor = decimal.Parse(d[6], CultureInfo.InvariantCulture);
            }
            else
            {
                registro.Valor = 0m;
            }

            return registro;
        }

            public static string Serialize(Registro obj)
            {
                string salida = obj.Salida.HasValue ? obj.Salida.Value.ToString("o") : string.Empty;
                return string.Join(",",
                    obj.Id,
                    obj.Placa,
                    obj.IdPersona,
                    obj.IdEspacio,
                    obj.Entrada.ToString("o"),
                    salida,
                    obj.Valor.ToString(CultureInfo.InvariantCulture));
            }
        }
}

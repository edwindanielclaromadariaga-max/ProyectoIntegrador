using System;
using System.Collections.Generic;
using System.Text;
using WinFormsApp1.Contracts;

namespace WinFormsApp1.Domain
{
    internal class Usuario : IEntity<string>, IFactorycs<Usuario>, ISerialize<Usuario>
    {

        public string Id { get; set; }
        public RolUsuario Rol { get; set; }
        public string Password { get; set; }
        public bool IsAdmid {  get; set; }


        public enum RolUsuario
        {
            Administrador, Usuario
        }

        public Usuario()
        {
            Id = string.Empty;
            Password = string.Empty;
            Rol = RolUsuario.Usuario;
        }
        public Usuario(string id, string password,  bool isAdmid):this()
        {
            Id =id;
            Password = password;
            Rol = isAdmid ? RolUsuario.Administrador : RolUsuario.Usuario;
        }

        public static Usuario Create()
        {
            return new Usuario();
        }

        public static Usuario Create(string textCsv)
        {
            return Deserialize(textCsv);
        }

        public static Usuario Deserialize(string textSCV)
        {
            string[] d = textSCV.Split(',');
            return new Usuario
            {
                Id = d[0],
                Password = d[1],
                Rol = Enum.Parse<RolUsuario>(d[2])
            };
        }

        public static string Serialize(Usuario obj)
        {
            return $"{obj.Id},{obj.Password},{obj.Rol}";
        }

        public override string ToString()
        {
            return $"{Id},{Rol}";
        }
    }
}
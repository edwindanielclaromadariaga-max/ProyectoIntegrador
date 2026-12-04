using System;
using System.Collections.Generic;
using System.Text;
using WinFormsApp1.Domain;
using static WinFormsApp1.DinamicStructure.MyList;

namespace WinFormsApp1.Infraestructure
{
    internal class RepositoryUsuarios
    {
        private static Lista<Usuario> usuarios = new Lista<Usuario>()
        {
            new Usuario("Edwin", "admin", true),
            new Usuario("Alan",  "1234",     false),
            new Usuario("Luisa", "abcd",     true),
        };

        public static Usuario Verificador(string id, string password)
        {
            foreach (Usuario usuario in usuarios)
            {
                if (usuario.Id.Equals(id) && usuario.Password.Equals(password))
                {
                    return usuario;
                }
            }
            return null;
        }
    }
}

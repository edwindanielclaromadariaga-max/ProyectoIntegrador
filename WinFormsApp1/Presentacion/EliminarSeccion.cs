using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinFormsApp1.DinamicStructure;
using WinFormsApp1.Domain;
using WinFormsApp1.Infraestructure;
using WinFormsApp1.Tools;
using static WinFormsApp1.DinamicStructure.MyList;

namespace WinFormsApp1.Presentacion
{
    public partial class EliminarSeccion : UserControl
    {
        RepositorySeccion repositorySeccion;
        RepositoryEspacio repositoryEspacio;
        public EliminarSeccion()
        {
            repositorySeccion = RepositorySeccion.GetInstancia(Configuration.ArchivoSecciones);
            repositoryEspacio = RepositoryEspacio.GetInstancia(Configuration.ArchivoEspacios);
            InitializeComponent();
        }

        private void Accedbutton_Click(object sender, EventArgs e)
        {
            string id = textBox1.Text.Trim();

            Lista<Seccion> seccions = repositorySeccion.GetAll().ToLista();
            Lista<Espacio> espacios = repositoryEspacio.GetAll().ToLista();

            Seccion seccionsa = seccions.Find(a => a.Id.Equals(id));
            if (seccionsa!= null)
            {
                Lista<Espacio>  Sespacios = espacios.Where(a => a.Seccion.Equals(id)).ToLista();
                if(Sespacios.Any(a=> !a.Avaliable))
                {
                    MessageBox.Show(" no se puede hay espacios ocupados");
                }
                else
                {
                    foreach (var item in Sespacios)
                    {
                        repositoryEspacio.Delete(item.Id);
                    }
                    repositorySeccion.Delete(seccionsa.Id);
                    repositoryEspacio.Commit();
                    repositorySeccion.Commit();
                    Control c = this.Parent;
                    while (c != null && c is not Mapacion) c = c.Parent;
                    (c as Mapacion)?.RecargarSecciones();
                }
            }
            else
            {
                MessageBox.Show("Nose pudo");
                return;
            }
            this.Dispose();
        }

        private void Cancelbutton_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}

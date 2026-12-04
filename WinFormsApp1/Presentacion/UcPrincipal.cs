using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinFormsApp1.Domain;
using WinFormsApp1.Infraestructure;
using WinFormsApp1.Tools;

namespace WinFormsApp1.Presentacion
{
    public partial class UcPrincipal : UserControl
    {
        private UcRegistroIngreso ucRegistroIngreso;
        private RepositorioRegistro repositoryRegistro;
        private RepositoryEspacio repositoryEspacio;
        public UcPrincipal()
        {
            InitializeComponent();
            repositoryRegistro = RepositorioRegistro.GetInstance(Configuration.ArchivoRegistros);
            repositoryEspacio = RepositoryEspacio.GetInstancia(Configuration.ArchivoEspacios);
            Elazacion(ucReportes1);
            ActualizarCantidad();
        }
        private void Elazacion(UcReportes ucReportes)
        {
            foreach (var elz in new[] { textBox1, textBox2, textBox3 })
            {
                elz.DataBindings.Clear();
            }
            textBox1.DataBindings.Add("Text", ucReportes.Enlace, "Cedula");
            textBox2.DataBindings.Add("Text", ucReportes.Enlace, "Nombre");
            textBox3.DataBindings.Add("Text", ucReportes.Enlace, "Cargo");
        }

        public void ActualizarCantidad()
        {
            label1.Text = repositoryRegistro.Contar().ToString();
            Cantidad.Text = repositoryEspacio.Contar().ToString();
            label2.Text = repositoryEspacio.ContarDisponibles().ToString();
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void toolVeiulos_Click(object sender, EventArgs e)
        {
            var uc = splitContainer2.Panel2.Controls.OfType<UcReportes>().FirstOrDefault();
            Persona? persona = uc?.ObtenerPersona();

            if (persona == null)
            {
                MessageBox.Show("Selecciona primero una persona de la lista");
                return;
            }
            using var frm = new FrmVehiculoPersona(persona);
            frm.ShowDialog(this);
        }

        private void toolRegistrePersonas_Click(object sender, EventArgs e)
        {
            Principal principal = new Principal();
            CargarControl(new UcRegistroIngreso(), paneRecesivo);
    
        }
        private void CargarControl(UserControl control, Panel sender)
        {
            sender.Controls.Clear();
            control.Dock = DockStyle.Fill;
            sender.Controls.Add(control);
            sender.Visible = true;
            sender.BringToFront();
        }
    }
}

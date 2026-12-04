using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinFormsApp1.Domain;
using WinFormsApp1.Infraestructure;
using WinFormsApp1.Presentacion;
using WinFormsApp1.Tools;

namespace WinFormsApp1
{
    public partial class Mapacion : UserControl
    {
        private RepositorioRegistro repositorioRegistro;
        private RepositoryEspacio repositoryEspacio;
        private RepositorySeccion repositorySeccion;
        public static Mapacion Actual { get; set; }
        public Mapacion()
        {
            InitializeComponent();
            Actual = this;
            repositorioRegistro = RepositorioRegistro.GetInstance(Configuration.ArchivoRegistros);
            repositoryEspacio = RepositoryEspacio.GetInstancia(Configuration.ArchivoEspacios);
            repositorySeccion = RepositorySeccion.GetInstancia(Configuration.ArchivoSecciones);
            ActualizarCantidad();

        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void Cantidad_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
        public void ActualizarCantidad()
        {
            label3.Text = repositorioRegistro.Contar().ToString();
            Cantidad.Text = repositoryEspacio.Contar().ToString();
            label5.Text = repositoryEspacio.ContarDisponibles().ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {

            //Button button = new Button();
            //button.Anchor = AnchorStyles.None;
            //button.Height = 100;
            //button.Width = 100;
            //button.Visible = true;
            //flowLayoutPanel1.Controls.Add(button);


        }

        private void Mapacion_Load(object sender, EventArgs e)
        {
            CargarSecciones();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button4_Click_1(object sender, EventArgs e)
        {

            //Panel p = new Panel();
            //p.Visible = true;
            //p.Height = 180;
            //p.Width = 252;
            //p.Anchor = AnchorStyles.None;
            //p.BringToFront();
            //int x = (splitContainer1.Width - p.Width) / 2;
            //int y = (splitContainer1.Height - p.Height) / 2;
            //p.Location = new Point(x, y);
            //splitContainer1.Panel2.Controls.Add(p);
            //CargarControl(new UsSeccion(), p);
            Configuration.OpenForm<FrmCreatSeccion>();

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Panel panel = new Panel();
            panel.Visible = true;
            panel.Height = 150;
            panel.Width = 340;
            panel.Anchor = AnchorStyles.None;
            panel.BringToFront();
            int x = (splitContainer1.Width - panel.Width) / 2;
            int y = (splitContainer1.Height - panel.Height) / 2;
            panel.Location = new Point(x, y);
            splitContainer1.Panel2.Controls.Add(panel);
            Configuration.CargarControl1(new EliminarSeccion(), panel);

        }
        private void CargarSecciones()
        {
            flowLayoutPanel1.Controls.Clear();
            
            foreach (Seccion s in repositorySeccion.GetAll())
            {
                UsSeccion.Crarbuton(flowLayoutPanel1, s.Alto, s.Ancho, s.Id);
            }
        }
        public static void Cargar()
        {
            Actual?.RecargarSecciones();
        }
        public void RecargarSecciones()
        {
            CargarSecciones();
            ActualizarCantidad();
        }
    }
}

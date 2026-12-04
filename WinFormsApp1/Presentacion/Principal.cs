using System.Reflection.PortableExecutable;
using WinFormsApp1.Domain;
using WinFormsApp1.Infraestructure;
using WinFormsApp1.Presentacion;
using WinFormsApp1.Tools;

namespace WinFormsApp1
{
    public partial class Principal : Form
    {
        private readonly Usuario usuarioActual;
        private static Principal PrincipalStatic { get; set; }
        private UcRegistroIngreso ucRegistroIngreso;
        private RepositorioRegistro repositoryRegistro;
        private RepositoryEspacio repositoryEspacio;
        internal Principal()
        {
            repositoryRegistro = RepositorioRegistro.GetInstance(Configuration.ArchivoRegistros);
            repositoryEspacio = RepositoryEspacio.GetInstancia(Configuration.ArchivoEspacios);
            InitializeComponent();
            PrincipalStatic = this;
            Elazacion(ucReportes1);
            ActualizarCantidad();
        }
        internal Principal(Usuario usuario)
        {
            usuarioActual = usuario;
            repositoryRegistro = RepositorioRegistro.GetInstance(Configuration.ArchivoRegistros);
            repositoryEspacio = RepositoryEspacio.GetInstancia(Configuration.ArchivoEspacios);
            InitializeComponent();
            Elazacion(ucReportes1);
            ActualizarCantidad();
            Permisos();
        }
        public static void Cargar()
        {

        }
        private void Permisos()
        {
            if (usuarioActual.Rol == Usuario.RolUsuario.Administrador)
            {
                return;
            }
            //Panel_Principal.Visible = false;
            //Registro_Salida.Visible = false;
            //Reports.Visible = false;
            Espacios_Click(this, EventArgs.Empty);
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

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void Panel_Principal_Click(object sender, EventArgs e)
        {
            panel1.Visible = true;
            Configuration.CargarControl(new UcPrincipal(), splitContainer1.Panel2);
            var uc = new UcReportes();
            Elazacion(uc);
            ActualizarCantidad();

        }

        private void Registro_Ingreso_Click(object sender, EventArgs e)
        {
            panel1.Visible = true;
            Configuration.CargarControl(new UcRegistroIngreso(), splitContainer1.Panel2);
        }

        private void Registro_Salida_Click(object sender, EventArgs e)
        {
            panel1.Visible = true;
            Configuration.CargarControl(new UcRegistroSalida(), splitContainer1.Panel2);
        }

        private void Personas_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
        }

        private void Reports_Click(object sender, EventArgs e)
        {
            panel1.Visible = true;
            Configuration.CargarControl(new UsReportes(), splitContainer1.Panel2);
        }


        private void toolRegistrePersonas_Click(object sender, EventArgs e)
        {
            Configuration.CargarControl1(new UcRegistroIngreso(), paneRecesivo);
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

        private void ucReportes1_Load(object sender, EventArgs e)
        {
        }

        private void Espacios_Click(object sender, EventArgs e)
        {
            panel1.Visible = true;
            Configuration.CargarControl(new Mapacion(), splitContainer1.Panel2);
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void splitContainer2_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Principal_Load(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
           // CargarControl(new seccion1(), splitContainer1.Panel2);
        }
    }
}

using WinFormsApp1.Domain;
using WinFormsApp1.Infraestructure;
using WinFormsApp1.Tools;
using WinFormsApp1.DinamicStructure;
using static WinFormsApp1.DinamicStructure.MyList;
namespace WinFormsApp1.Presentacion
{
    public partial class FrmVehiculoPersona : Form
    {
        private readonly Persona? _persona;
        private readonly RepositoryVeiculo _repoVeiculo;
        private readonly RepositoryEspacio _repoEspacio;
        private readonly RepositorioRegistro _repoRegistro;
        private Vehiculo? _veiculoSeleccionado;

        public FrmVehiculoPersona() : this(null) { }

        internal FrmVehiculoPersona(Persona persona)
        {
            InitializeComponent();
            _persona = persona;
            _repoVeiculo = RepositoryVeiculo.GetInstancia(Configuration.ArchivoVeiculos);
            _repoEspacio = RepositoryEspacio.GetInstancia(Configuration.ArchivoEspacios);
            _repoRegistro = RepositorioRegistro.GetInstance(Configuration.ArchivoRegistros);

            Registrados.SelectedIndexChanged += ListBox1_SelectedIndexChanged;
            CargarDatos();
        }

        private void CargarDatos()
        {
            if (_persona == null) return;

            textBox1.Text = _persona.Id.ToString();
            textBox2.Text = _persona.Name;
            textBox3.Text = _persona.cargo.ToString();

            _persona.VehiculoP = _repoVeiculo.GetByPersona(_persona.Id);

            Registrados.Items.Clear();
            foreach (Vehiculo v in _persona.VehiculoP)
            {
                Registrados.Items.Add(v);
            }
            textBox4.Text = _persona.VehiculoP.Count.ToString();

            _veiculoSeleccionado = null;
            textBox4.Clear();
        }

        private void ListBox1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            _veiculoSeleccionado = Registrados.SelectedItem as Vehiculo;
            textBox4.Text = _veiculoSeleccionado != null ? _veiculoSeleccionado.Id : string.Empty;

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            if (_persona == null) return;

            using var frm = new FrmRegistroVehiculo(_persona);
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                CargarDatos();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (_persona == null) return;

            if (_veiculoSeleccionado == null)
            {
                MessageBox.Show("Selecciona un vehiculo de la lista");
                return;
            }

            string placaslec = _veiculoSeleccionado.Id;

            if (_repoRegistro.GetAll().Any(r => r.Placa == placaslec && r.EstaAbierto))
            {
                MessageBox.Show("Ese vehiculo ya está dentro del parqueadero");
                return;
            }

            if (!_repoEspacio.HayDisponible(_veiculoSeleccionado.tipo))
            {
                MessageBox.Show("No hay espacios disponibles para " + _veiculoSeleccionado.tipo);
                return;
            }

            string idEspacio = _repoEspacio.AsignarEspacio(_veiculoSeleccionado.tipo, placaslec);

            long nuevoId = 1;
            foreach (Registro r in _repoRegistro.GetAll())
            {
                if (r.Id >= nuevoId) nuevoId = r.Id + 1;
            }

            Registro registro = Registro.Create();
            registro.Id = nuevoId;
            registro.Placa = placaslec;
            registro.IdPersona = _persona.Id;
            registro.IdEspacio = idEspacio;
            registro.Entrada = DateTime.Now;

            _repoRegistro.Add(registro);

            _repoRegistro.Commit();
            _repoEspacio.Commit();

            MessageBox.Show($"Ingreso registrado.\nPlaca: {placaslec}\nEspacio asignado: {idEspacio}");

            Principal? p = Owner as Principal;
            if (p != null)
            {
                p.ActualizarCantidad();
            }

            this.Close();

        }

        private void Documento_Click(object sender, EventArgs e)
        {

        }
    }
}
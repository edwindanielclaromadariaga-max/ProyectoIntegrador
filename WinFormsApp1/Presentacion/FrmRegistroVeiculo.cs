using WinFormsApp1.Domain;
using WinFormsApp1.Infraestructure;
using WinFormsApp1.Tools;
using static WinFormsApp1.Tools.Validaciones;

namespace WinFormsApp1.Presentacion
{
    public partial class FrmRegistroVehiculo : Form
    {
        private readonly Persona _persona;
        private readonly RepositoryVeiculo _repoVeiculo;

        public FrmRegistroVehiculo() { }

        internal FrmRegistroVehiculo(Persona persona)
        {
            InitializeComponent();
            _persona = persona;
            _repoVeiculo = RepositoryVeiculo.GetInstancia(Configuration.ArchivoVeiculos);
            comboBox2.Items.Clear();
            comboBox2.Items.AddRange(new object[] { "Carro", "Moto", "Cicla" });
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;


            button1.Click += button1_Click;
            button2.Click += button2_Click;
        }

        private void button1_Click(object? sender, EventArgs e)
        {
            if (_persona == null)
            {
                MessageBox.Show("No hay una persona seleccionada");
                return;
            }

            if (comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Selecciona el tipo de vehículo");
                return;
            }
            Vehiculo.TipoVehiculo tipo = Enum.Parse<Vehiculo.TipoVehiculo>(comboBox2.SelectedItem.ToString()!);

            if (!Validador.ValidarPlaca(textBox4.Text, tipo, out string placa, out string error))
            {
                MessageBox.Show(error, "Placa inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return;
            }
            if (_repoVeiculo.Exist(placa))
            {
                MessageBox.Show("Esa placa ya está registrada");
                return;
            }

            Vehiculo v = Vehiculo.Create();
            v.Id = placa;
            v.tipo = tipo;
            v.IdPersoma = _persona.Id;

            _repoVeiculo.Add(v);
            _repoVeiculo.Commit();

            DialogResult = DialogResult.OK;
        }

        private void button2_Click(object? sender, EventArgs e)
        {
            textBox4.Clear();
            textBox3.Clear();
            comboBox2.SelectedIndex = -1;
        }
        private void panel2_Paint(object sender, PaintEventArgs e) { }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }
    }
}
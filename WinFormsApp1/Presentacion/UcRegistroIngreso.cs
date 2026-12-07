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
using static WinFormsApp1.DinamicStructure.MyList;
using static WinFormsApp1.Tools.Validaciones;

namespace WinFormsApp1.Presentacion
{
    public partial class UcRegistroIngreso : UserControl
    {
        public static string path;
        private RepositorioRegistro repositoryRegistro;
        private RepositoryPersona repositoryPersona;
        private RepositoryVeiculo repositoryVeiculo;
        private RepositoryEspacio repositoryEspacio;
        private Principal principal;
        long cedula = 0;
        string placa = string.Empty;

        private Lista<Persona> _personas;
        private Lista<Vehiculo> _veiculos;
        private Lista<Registro> _registros;
        private Lista<Espacio> _espacio;
        public UcRegistroIngreso()
        {
            InitializeComponent();
            repositoryPersona = RepositoryPersona.GetInstancia(Configuration.ArchivoPersonas);
            repositoryVeiculo = RepositoryVeiculo.GetInstancia(Configuration.ArchivoVeiculos);
            repositoryEspacio = RepositoryEspacio.GetInstancia(Configuration.ArchivoEspacios);
            repositoryRegistro = RepositorioRegistro.GetInstance(Configuration.ArchivoRegistros);
        }
        private void fillpersona(Persona persona)
        {
            persona.Id = cedula;
            persona.Name = textBox2.Text;
            persona.cargo = Enum.Parse<Persona.Cargo>(comboBox1.SelectedItem.ToString());
        }

        private void fillVeiculo(Vehiculo veiculo)
        {
            //veiculo.Id = textBox4.Text.Trim().ToUpper();
            //veiculo.tipo = Enum.Parse<VeiculoD.TipoVeiculo>(comboBox2.SelectedItem.ToString());
            //veiculo.IdPersoma = long.Parse(textBox1.Text);
        }

        private void fillRegidtro(Registro registro, string idEspacio)
        {
            long nuevoId = 1;
            foreach (Registro r in repositoryRegistro.GetAll())
            {
                if (r.Id >= nuevoId)
                {
                    nuevoId = r.Id + 1;
                }
            }
            registro.Id = nuevoId;
            registro.Placa = placa;
            registro.IdPersona = cedula;
            registro.IdEspacio = idEspacio;
            registro.Entrada = DateTime.Now;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!Validador.ValidarDocumento(textBox1.Text, out cedula, out string errorDoc))
            {
                MessageBox.Show(errorDoc, "Cédula inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            if (textBox2.Text.Trim() == string.Empty)
            {
                MessageBox.Show("El nombre es obligatorio");
                return;
            }
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Selecciona el cargo");
                return;
            }

            if (!repositoryPersona.Exist(cedula))
            {
                Persona persona = Persona.Create();
                fillpersona(persona);
                repositoryPersona.Add(persona);
            }

            
            //Registro registro = Registro.Create();
            //repositoryRegistro.Add(registro);

            repositoryPersona.Commit();
            MessageBox.Show("Persoba Registrada con exito");
            this.Focus();
            this.Visible = false;
            this.Parent.Visible = false;

            //(FindForm() as Principal)?.ActualizarCantidad();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            repositoryPersona.Commit();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void Cancelar_Click(object sender, EventArgs e)
        {
            this.Focus();
            this.Visible = false;
            this.Parent.Visible = false;
        }

        private void button4_Click_1(object sender, EventArgs e)
        {

        }
    }
}

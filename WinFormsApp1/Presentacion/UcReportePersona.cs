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
    public partial class UcReportes : UserControl
    {
        private DataTable dt = new DataTable("Personas");
        private BindingSource bindingSource = new BindingSource();
        private RepositorioRegistro repositoryRegistro;
        private RepositoryVeiculo repositoryVeiculo;
        private RepositoryEspacio repositoryEspacio;
        private RepositoryPersona repositoryPersona;
        private ArbolBinarioBusqueda<Persona> _arbolPersonas;
        internal BindingSource Enlace => bindingSource;
        public UcReportes()
        {
            InitializeComponent();
            repositoryPersona = RepositoryPersona.GetInstancia(Configuration.ArchivoPersonas);
            repositoryVeiculo = RepositoryVeiculo.GetInstancia(Configuration.ArchivoVeiculos);
            repositoryEspacio = RepositoryEspacio.GetInstancia(Configuration.ArchivoEspacios);
            repositoryRegistro = RepositorioRegistro.GetInstance(Configuration.ArchivoRegistros);
            _arbolPersonas = new ArbolBinarioBusqueda<Persona>((a, b) => a.Id.CompareTo(b.Id));
            ConfigurationTable();
            CargarGrid();

        }
        private void ConfigurationTable()
        {
            dt.Columns.Add("Cedula", typeof(long));
            dt.Columns.Add("Nombre", typeof(string));
            dt.Columns.Add("Cargo", typeof(string));
            dt.PrimaryKey = new[]
            {
                dt.Columns["Cedula"]!
            };

            bindingSource.DataSource = dt;

            dataGridView1.AutoGenerateColumns = false;
            colPersona.DataPropertyName = "Cedula";
            clplaca.DataPropertyName = "Nombre";
            colVinculacion.DataPropertyName = "Cargo";
            dataGridView1.DataSource = bindingSource;
            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }
        public void CargarGrid()
        {
            //dt.Clear();
            //foreach (Persona p in repositoryPersona.GetAll())
            //{
            //    dt.Rows.Add(p.Id, p.Name, p.cargo.ToString());
            //}
            //dt.AcceptChanges();

            _arbolPersonas.Clear();
            foreach (Persona item in repositoryPersona.GetAll())
            {
                _arbolPersonas.Insert(item);
            }
            dt.Clear();
            foreach (Persona item in _arbolPersonas)
            {
                dt.Rows.Add(item.Id, item.Name, item.cargo.ToString());
            }
            dt.AcceptChanges();
        }
        internal Persona ObtenerPersona()
        {
            if (bindingSource.Current is DataRowView fila)
            {
                return repositoryPersona.GetById((long)fila["Cedula"]);
            }
            return null;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Persona persona = ObtenerPersona();
            if (persona == null)
            {
                return;
            }
            Lista<Vehiculo> veoculos = repositoryVeiculo.GetByPersona(persona.Id);
            HashSet<string> listPlacas = veoculos.Select(v => v.Id).ToHashSet();

            bool Veicullodentro = repositoryRegistro.GetAll().Any(r => r.EstaAbierto && (r.IdPersona == persona.Id || listPlacas.Contains(r.Placa)));
            if (Veicullodentro)
            {
                MessageBox.Show("este persona tiene un eiculo adentro");
                return;
            }
            string msj = $"borrar a {persona.Name} con Documento {persona.Id}??";

            if (veoculos.Count > 0)
            {
                msj += $"\nTambien se borran sus {veoculos.Count} veiculos(s): {string.Join(',', listPlacas)}";
            }
            msj += $"\nOprima elboton de guardar para salvar los cambios";

            if (MessageBox.Show(msj, "Confirmar borracion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            foreach (Vehiculo item in veoculos)
            {
                repositoryVeiculo.Delete(item.Id);
            }
            repositoryPersona.Delete(persona.Id);

            CargarGrid();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CargarGrid();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                repositoryPersona.Commit();
                repositoryVeiculo.Commit();
                MessageBox.Show("Cambios guardados correctamente");
            }
            catch (IOException ex)
            {
                MessageBox.Show("No se pudieron guardar los cambios:\n" + ex.Message);
            }
        }

        private void dataGridView1_DataError(object? sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!long.TryParse(textBox4.Text, out long cedula))
            {
                MessageBox.Show("Escribe un documento válido");
                return;
            }

            int pos = bindingSource.Find("Cedula", cedula);
            if (pos < 0)
            {
                MessageBox.Show("No se encontró una persona con ese documento");
                return;
            }

            bindingSource.Position = pos;
        }
    }
}

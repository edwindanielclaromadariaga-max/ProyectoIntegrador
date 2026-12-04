using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WinFormsApp1.Domain;
using WinFormsApp1.Infraestructure;
using WinFormsApp1.Tools;

namespace WinFormsApp1
{
    public partial class UcRegistroSalida : UserControl
    {
        private DataTable dt = new DataTable("Registros");
        private BindingSource bindingSource = new BindingSource();
        private RepositorioRegistro repositoryRegistro;
        private RepositoryVeiculo repositoryVeiculo;
        private RepositoryEspacio repositoryEspacio;
        private static UcRegistroSalida ucRegistroSalida;

        public UcRegistroSalida()
        {
            InitializeComponent();
            repositoryVeiculo = RepositoryVeiculo.GetInstancia(Configuration.ArchivoVeiculos);
            repositoryEspacio = RepositoryEspacio.GetInstancia(Configuration.ArchivoEspacios);
            repositoryRegistro = RepositorioRegistro.GetInstance(Configuration.ArchivoRegistros);

            ConfigurationTable();
            CargarGrid();
        }

        private void Panel_Principal_Click(object sender, EventArgs e)
        {
            if (ucRegistroSalida == null || ucRegistroSalida.IsDisposed)
            {
                ucRegistroSalida = new UcRegistroSalida();
            }
            ucRegistroSalida.Show();
            ucRegistroSalida.BringToFront();
        }


        private void ConfigurationTable()
        {
            dt.Columns.Add("Id", typeof(long));     
            dt.Columns.Add("Fecha", typeof(string));
            dt.Columns.Add("Hora", typeof(string));
            dt.Columns.Add("Placa", typeof(string));
            dt.Columns.Add("Tipo", typeof(string));
            dt.Columns.Add("Espacio", typeof(string));
            dt.PrimaryKey = new[]
            {
                dt.Columns["Id"]!
            };

            bindingSource.DataSource = dt;

            dataGridView1.AutoGenerateColumns = false;
            clplaca.DataPropertyName = "Fecha";
            colPersona.DataPropertyName = "Hora";
            colVehiculo.DataPropertyName = "Placa";
            colIngreso.DataPropertyName = "Tipo";
            Espacio.DataPropertyName = "Espacio";
            dataGridView1.DataSource = bindingSource;


            bindingSource.CurrentChanged += bindingSource_CurrentChanged;
        }


        public void CargarGrid()
        {
            dt.Clear();
            var vehiculos = repositoryVeiculo.GetAll().ToList();

            foreach (Registro r in repositoryRegistro.GetAll())
            {
                if (!r.EstaAbierto)
                {
                    continue;
                }

                var v = vehiculos.FirstOrDefault(x => x.Id == r.Placa);
                dt.Rows.Add(
                    r.Id,
                    r.Entrada.ToString("dd/MM/yyyy"),
                    r.Entrada.ToString("HH:mm"),
                    r.Placa,
                    v != null ? v.tipo.ToString() : "",
                    r.IdEspacio);
            }
            dt.AcceptChanges();
            MostrarDatos();
        }

        internal Registro ObtenerRegistro()
        {
            if (bindingSource.Current is DataRowView fila)
            {
                return repositoryRegistro.GetById((long)fila["Id"]);
            }
            return null;
        }

        private void bindingSource_CurrentChanged(object sender, EventArgs e)
        {
            MostrarDatos();
        }

        private void MostrarDatos()
        {
            Registro registro = ObtenerRegistro();

            if (registro == null)
            {
                LimpiarDatos();
            }
            else
            {
                textBox2.Text = registro.Entrada.ToString("dd/MM/yyyy HH:mm");
                textBox3.Text = registro.IdEspacio;
            }
        }

        private void LimpiarDatos()
        {
            textBox2.Text = "---/---/---";
            textBox3.Text = "---/---/---";
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string placa = textBox1.Text.Trim();
            if (placa == "")
            {
                MessageBox.Show("Escribe una placa");
                return;
            }

            int pos = bindingSource.Find("Placa", placa);
            if (pos < 0)
            {
                MessageBox.Show("No hay un vehículo con esa placa dentro del campus");
                return;
            }

            bindingSource.Position = pos;
        }
        private void button2_Click_1(object sender, EventArgs e)
        {
            Registro registro = ObtenerRegistro();
            if (registro == null)
            {
                MessageBox.Show("Selecciona un vehículo de la lista");
                return;
            }

            registro.Salida = DateTime.Now;
            TimeSpan tiempo = registro.Salida.Value - registro.Entrada;
            registro.Valor = Math.Round((decimal)tiempo.TotalMinutes, 0);

            repositoryRegistro.Update(registro);
            repositoryEspacio.LiberarEspacio(registro.Placa);

            repositoryRegistro.Commit();
            repositoryEspacio.Commit();

            int horas = (int)tiempo.TotalHours;
            MessageBox.Show("Salida registrada.\nTiempo dentro: " + horas + " h " + tiempo.Minutes + " min");

            textBox1.Clear();
            CargarGrid();
            (FindForm() as Principal)?.ActualizarCantidad();
        }


        private void button2_Click(object sender, EventArgs e) 
        { 

        }
        private void button4_Click(object sender, EventArgs e) 
        {

        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) 
        {

        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e) 
        {

        }
        private void textBox1_TextChanged(object sender, EventArgs e) 
        {
        
        }
        private void textBox2_TextChanged(object sender, EventArgs e) 
        {
        
        }
    }
}
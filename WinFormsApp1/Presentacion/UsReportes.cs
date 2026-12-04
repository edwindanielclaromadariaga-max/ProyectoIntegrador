using Microsoft.Win32;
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
    public partial class UsReportes : UserControl
    {
        private RepositorioRegistro repositoryRegistro;
        private RepositoryVeiculo repositoryVeiculo;
        private RepositoryPersona repositoryPersona;
        private string vista = "Ingresos";
        private DateTime Desde { get; set; }
        private double Vh { get; set; }
        private double Promedio { get; set; }
        private double Uso { get; set; }
        private int Horpico { get; set; }
        private int MaxDentro { get; set; }

        public UsReportes()
        {
            InitializeComponent();
            button7.Visible = false;
            button7.Enabled = false;
            repositoryPersona = RepositoryPersona.GetInstancia(Configuration.ArchivoPersonas);
            repositoryVeiculo = RepositoryVeiculo.GetInstancia(Configuration.ArchivoVeiculos);
            repositoryRegistro = RepositorioRegistro.GetInstance(Configuration.ArchivoRegistros);

            dataGridView1.DataSource = bindingSource1;
            pictureBox1.Cursor = Cursors.Hand;

        }

        public void CargarGrid()
        {
            vista = "Ingresos";

            DataTable dt = new DataTable("Registros");
            dt.Columns.Add("Fecha de ingreso", typeof(string));
            dt.Columns.Add("Hora de ingreso", typeof(string));
            dt.Columns.Add("Fecha de salida", typeof(string));
            dt.Columns.Add("Hora de salida", typeof(string));
            dt.Columns.Add("Placa", typeof(string));
            dt.Columns.Add("Tipo", typeof(string));
            dt.Columns.Add("Espacio", typeof(string));

            foreach (Registro r in repositoryRegistro.GetAll())
            {
                string tipo = "";
                foreach (Vehiculo v in repositoryVeiculo.GetAll())
                {
                    if (v.Id == r.Placa)
                    {
                        tipo = v.tipo.ToString();
                        break;
                    }
                }

                string fechaSalida = "-";
                string horaSalida = "-";
                if (r.Salida.HasValue)
                {
                    fechaSalida = r.Salida.Value.ToString("dd/MM/yyyy");
                    horaSalida = r.Salida.Value.ToString("HH:mm");
                }

                dt.Rows.Add(
                    r.Entrada.ToString("dd/MM/yyyy"),
                    r.Entrada.ToString("HH:mm"),
                    fechaSalida,
                    horaSalida,
                    r.Placa,
                    tipo,
                    r.IdEspacio);
            }
            bindingSource1.Filter = null;
            bindingSource1.DataSource = dt;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void bindingSource1_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void TablaPersonas()
        {
            vista = "Personas";

            DataTable dt = new DataTable("Personas");
            dt.Columns.Add("Documento", typeof(long));
            dt.Columns.Add("Nombre", typeof(string));
            dt.Columns.Add("Cargo", typeof(string));

            foreach (Persona p in repositoryPersona.GetAll())
                dt.Rows.Add(p.Id, p.Name, p.cargo.ToString());

            bindingSource1.Filter = null;
            bindingSource1.DataSource = dt;
        }

        private void TablaVehiculos()
        {
            vista = "Vehiculos";

            DataTable dt = new DataTable("Vehiculos");
            dt.Columns.Add("Placa", typeof(string));
            dt.Columns.Add("Tipo", typeof(string));
            dt.Columns.Add("Propietario", typeof(long));

            foreach (Vehiculo v in repositoryVeiculo.GetAll())
                dt.Rows.Add(v.Id, v.tipo.ToString(), v.IdPersoma);

            bindingSource1.Filter = null;
            bindingSource1.DataSource = dt;
        }

        private void TablaUso(DateTime dia)
        {
            vista = "Uso";
            Lista<Registro> reportes = repositoryRegistro.GetAll().ToLista();
            DateTime desde = dia.Date;
            DateTime hasta = desde.AddDays(1);

            DataTable dt = new DataTable("Uso");
            dt.Columns.Add("Hora", typeof(string));
            dt.Columns.Add("Vehículos dentro", typeof(int));
            dt.Columns.Add("Llegadas reales", typeof(int));
            dt.Columns.Add("Llegadas con calculo", typeof(double));

            int maxDentro = -1;
            int horaPico = 0;
            for (int h = 6; h < 23; h++)
            {
                DateTime ini = desde.AddHours(h);
                DateTime fin = ini.AddHours(1);

                int dentro = Calculo.Ocupacion(reportes, ini);
                int llegadas = reportes.Count(r => r.Entrada >= ini && r.Entrada < fin);
                double modelo = Calculo.Simpson(Calculo.TasaLlegadas, h, h + 1, 20);

                dt.Rows.Add(ini.ToString("HH:mm"), dentro, llegadas, Math.Round(modelo, 2));

                if (dentro > maxDentro) { maxDentro = dentro; horaPico = h; }
            }
            bindingSource1.Filter = null;
            bindingSource1.DataSource = dt;

            int capacidad = RepositoryEspacio.GetInstancia(Configuration.ArchivoEspacios).Contar();
            double vh = Calculo.VehiculoHoras(reportes, desde, hasta);
            double promedio = vh / 24.0;
            double uso = capacidad > 0 ? 100.0 * promedio / capacidad : 0;

            Desde = desde;
            Vh = vh;
            Promedio = promedio;
            Uso = uso;
            Horpico = horaPico;
            MaxDentro = maxDentro;
        }


        private void Mostrar()
        {
            MessageBox.Show(
                "Día: " + Desde.ToString("dd/MM/yyyy") + "\n" +
                "Vehículo-horas: " + Vh.ToString("F2") + "\n" +
                "Ocupacion promedio: " + Promedio.ToString("F2") + " vehículos\n" +
                "Uso del parqueadero: " + Uso.ToString("F1") + " %\n" +
                "Hora pico: " + Horpico + ":00 con " + MaxDentro + " vehículos");
        }

        private void LimpiarBusqueda()
        {
            textBox1.Clear();
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;
            button7.Visible = false;
            button7.Enabled = false;
        }

        private void buttonIngresos_Click(object sender, EventArgs e)
        {
            CargarGrid();
            LimpiarBusqueda();
            radioButton1.Enabled = false;
            radioButton2.Enabled = false;
            radioButton3.Enabled = false;
            radioButton4.Enabled = true;
            button7.Visible = false;
            button7.Enabled = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            TablaVehiculos();
            LimpiarBusqueda();
            radioButton1.Enabled = true;
            radioButton2.Enabled = false;
            radioButton3.Enabled = false;
            radioButton4.Enabled = true;
            button7.Visible = false;
            button7.Enabled = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            TablaPersonas();
            LimpiarBusqueda();
            radioButton1.Enabled = true;
            radioButton2.Enabled = true;
            radioButton3.Enabled = true;
            radioButton4.Enabled = false;
            button7.Visible = false;
            button7.Enabled = false;
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Buscar();
        }

        private void Buscar()
        {
            string texto = textBox1.Text.Trim();
            if (texto == "")
            {
                bindingSource1.Filter = null;
                return;
            }

            string columna = "";
            if (radioButton1.Checked)
            {
                if (vista == "Personas")
                    columna = "Documento";
                else
                    columna = "Propietario";
            }
            else if (radioButton2.Checked)
            {
                columna = "Nombre";
            }
            else if (radioButton3.Checked)
            {
                columna = "Cargo";
            }
            else if (radioButton4.Checked)
            {
                columna = "Placa";
            }

            if (columna == "")
            {
                MessageBox.Show("Selecciona por qué quieres buscar (Cedula, Nombre, Cargo o Placa)");
                return;
            }

            texto = texto.Replace("'", "''");

            try
            {
                if (columna == "Documento" || columna == "Propietario")
                {
                    bindingSource1.Filter = "Convert(" + columna + ", 'System.String') LIKE '%" + texto + "%'";
                }
                else
                {
                    bindingSource1.Filter = columna + " LIKE '%" + texto + "%'";
                }
            }
            catch (Exception)
            {
                MessageBox.Show("El texto de búsqueda no es válido");
                bindingSource1.Filter = null;
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            TablaUso(DateTime.Today);
            LimpiarBusqueda();
            radioButton1.Enabled = false;
            radioButton2.Enabled = false;
            radioButton3.Enabled = false;
            radioButton4.Enabled = false;
            button7.Visible = true;
            button7.Enabled = true;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Mostrar();
        }
    }
}
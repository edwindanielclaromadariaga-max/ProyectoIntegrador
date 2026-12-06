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
    public partial class UcReporteVeiculo : UserControl
    {
        Vehiculo p;
        private RepositorioRegistro repositoryRegistro;
        private RepositoryVeiculo repositoryVeiculo;
        private RepositoryEspacio repositoryEspacio;
        private RepositoryPersona repositoryPersona;
        public UcReporteVeiculo()
        {
            InitializeComponent();
            repositoryPersona = RepositoryPersona.GetInstancia(Configuration.ArchivoPersonas);
            repositoryVeiculo = RepositoryVeiculo.GetInstancia(Configuration.ArchivoVeiculos);
            repositoryEspacio = RepositoryEspacio.GetInstancia(Configuration.ArchivoEspacios);
            repositoryRegistro = RepositorioRegistro.GetInstance(Configuration.ArchivoRegistros);
            CargarGrid();
        }
        private void CargarGrid()
        {
            dataGridView1.Rows.Clear();
            foreach (var v in repositoryVeiculo.GetAll())
            {
                dataGridView1.Rows.Add(
                    v.Id,
                    v.tipo,
                    v.IdPersoma
                    );
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

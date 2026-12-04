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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WinFormsApp1
{
    public partial class FrmInicioSeccion : Form
    {
        internal Usuario Actual { get; private set; }
        public FrmInicioSeccion()
        {
            InitializeComponent();
        }

        private void Accep_Click_1(object sender, EventArgs e)
        {
            string user = textBox1.Text.Trim();
            string Pasword = textBox2.Text.Trim();
            Usuario seleccion = RepositoryUsuarios.Verificador(user, Pasword);

            if (seleccion == null )
            {
                MessageBox.Show("el usuario o la contraseña son incorrectos");
                textBox2.Clear();
                textBox2.Focus();
                return;
            }

            Actual = seleccion;
            DialogResult = DialogResult.OK;
        }
    }
}

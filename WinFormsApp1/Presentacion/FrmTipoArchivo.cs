using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1.Presentacion
{
    public partial class FrmTipoArchivo : Form
    {
        public string tipoArchivo { get; private set; } = "txt";
        public FrmTipoArchivo()
        {
            InitializeComponent();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            tipoArchivo = radioButton1.Checked? "txt" : "csv";
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}

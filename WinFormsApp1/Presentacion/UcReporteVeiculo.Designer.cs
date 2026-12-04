namespace WinFormsApp1.Presentacion
{
    partial class UcReporteVeiculo
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            colPersona = new DataGridViewTextBoxColumn();
            clplaca = new DataGridViewTextBoxColumn();
            colVinculacion = new DataGridViewTextBoxColumn();
            label10 = new Label();
            button1 = new Button();
            button4 = new Button();
            label2 = new Label();
            button3 = new Button();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colPersona, clplaca, colVinculacion });
            dataGridView1.Location = new Point(22, 172);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1788, 669);
            dataGridView1.TabIndex = 47;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // colPersona
            // 
            colPersona.HeaderText = "Placa";
            colPersona.Name = "colPersona";
            colPersona.ReadOnly = true;
            // 
            // clplaca
            // 
            clplaca.HeaderText = "Tipo de Veiculo";
            clplaca.Name = "clplaca";
            clplaca.ReadOnly = true;
            // 
            // colVinculacion
            // 
            colVinculacion.HeaderText = "CC";
            colVinculacion.Name = "colVinculacion";
            colVinculacion.ReadOnly = true;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F);
            label10.Location = new Point(22, 151);
            label10.Name = "label10";
            label10.Size = new Size(153, 21);
            label10.TabIndex = 46;
            label10.Text = "Veiculos Registrados";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 12F);
            button1.Location = new Point(171, 86);
            button1.Name = "button1";
            button1.Size = new Size(143, 50);
            button1.TabIndex = 45;
            button1.Text = "Actualizar";
            button1.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Font = new Font("Segoe UI", 12F);
            button4.Location = new Point(320, 86);
            button4.Name = "button4";
            button4.Size = new Size(143, 50);
            button4.TabIndex = 44;
            button4.Text = "Borrar Vehiculo";
            button4.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 20F);
            label2.Location = new Point(22, 33);
            label2.Name = "label2";
            label2.Size = new Size(331, 37);
            label2.TabIndex = 41;
            label2.Text = "Administrador de Vehiculo";
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 12F);
            button3.Location = new Point(469, 86);
            button3.Name = "button3";
            button3.Size = new Size(143, 50);
            button3.TabIndex = 43;
            button3.Text = "Guardar Cambios";
            button3.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 12F);
            button2.Location = new Point(22, 86);
            button2.Name = "button2";
            button2.Size = new Size(143, 50);
            button2.TabIndex = 42;
            button2.Text = "Registrar Vehiculo";
            button2.UseVisualStyleBackColor = true;
            // 
            // UcReporteVeiculo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dataGridView1);
            Controls.Add(label10);
            Controls.Add(button1);
            Controls.Add(button4);
            Controls.Add(label2);
            Controls.Add(button3);
            Controls.Add(button2);
            Name = "UcReporteVeiculo";
            Size = new Size(1813, 854);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label10;
        private Button button1;
        private Button button4;
        private Label label2;
        private Button button3;
        private Button button2;
        private DataGridViewTextBoxColumn colPersona;
        private DataGridViewTextBoxColumn clplaca;
        private DataGridViewTextBoxColumn colVinculacion;
    }
}

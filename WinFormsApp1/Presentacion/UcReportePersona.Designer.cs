namespace WinFormsApp1.Presentacion
{
    partial class UcReportes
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UcReportes));
            button1 = new Button();
            button4 = new Button();
            button3 = new Button();
            dataGridView1 = new DataGridView();
            colPersona = new DataGridViewTextBoxColumn();
            clplaca = new DataGridViewTextBoxColumn();
            colVinculacion = new DataGridViewTextBoxColumn();
            label10 = new Label();
            bindingSource1 = new BindingSource(components);
            textBox4 = new TextBox();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ControlDark;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 12F);
            button1.Location = new Point(16, 16);
            button1.Name = "button1";
            button1.Size = new Size(143, 50);
            button1.TabIndex = 25;
            button1.Text = "Actualizar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button4
            // 
            button4.BackColor = SystemColors.ControlDark;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 12F);
            button4.Location = new Point(165, 16);
            button4.Name = "button4";
            button4.Size = new Size(143, 50);
            button4.TabIndex = 24;
            button4.Text = "Borra persona";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.ControlDark;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 12F);
            button3.Location = new Point(314, 16);
            button3.Name = "button3";
            button3.Size = new Size(143, 50);
            button3.TabIndex = 23;
            button3.Text = "Guardar Cambios";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colPersona, clplaca, colVinculacion });
            dataGridView1.Location = new Point(16, 91);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.ScrollBars = ScrollBars.Vertical;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1789, 625);
            dataGridView1.TabIndex = 20;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // colPersona
            // 
            colPersona.HeaderText = "Documento";
            colPersona.Name = "colPersona";
            colPersona.ReadOnly = true;
            // 
            // clplaca
            // 
            clplaca.HeaderText = "Nombre";
            clplaca.Name = "clplaca";
            clplaca.ReadOnly = true;
            // 
            // colVinculacion
            // 
            colVinculacion.HeaderText = "Cargo";
            colVinculacion.Name = "colVinculacion";
            colVinculacion.ReadOnly = true;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(16, 72);
            label10.Name = "label10";
            label10.Size = new Size(112, 15);
            label10.TabIndex = 19;
            label10.Text = "Persona Registradas";
            // 
            // textBox4
            // 
            textBox4.Font = new Font("Segoe UI", 12F);
            textBox4.Location = new Point(463, 16);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(212, 29);
            textBox4.TabIndex = 27;
            // 
            // button2
            // 
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 12F);
            button2.Image = (Image)resources.GetObject("button2.Image");
            button2.Location = new Point(672, 16);
            button2.Name = "button2";
            button2.Size = new Size(36, 29);
            button2.TabIndex = 26;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // UcReportes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(textBox4);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(dataGridView1);
            Controls.Add(label10);
            Cursor = Cursors.Hand;
            Name = "UcReportes";
            Size = new Size(1825, 719);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button4;
        private Button button3;
        private DataGridView dataGridView1;
        private Label label10;
        private DataGridViewTextBoxColumn colPersona;
        private DataGridViewTextBoxColumn clplaca;
        private DataGridViewTextBoxColumn colVinculacion;
        private BindingSource bindingSource1;
        private TextBox textBox4;
        private Button button2;
    }
}

namespace WinFormsApp1
{
    partial class UcRegistroSalida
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
            textBox1 = new TextBox();
            label2 = new Label();
            Buscr_veiculo = new GroupBox();
            button1 = new Button();
            textBox3 = new TextBox();
            label3 = new Label();
            textBox2 = new TextBox();
            Fecha_Ingreso = new Label();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            dataGridView1 = new DataGridView();
            clplaca = new DataGridViewTextBoxColumn();
            colPersona = new DataGridViewTextBoxColumn();
            colVehiculo = new DataGridViewTextBoxColumn();
            colIngreso = new DataGridViewTextBoxColumn();
            Espacio = new DataGridViewTextBoxColumn();
            label10 = new Label();
            Buscr_veiculo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Cursor = Cursors.Hand;
            textBox1.Location = new Point(5, 46);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(238, 29);
            textBox1.TabIndex = 1;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(4, 22);
            label2.Name = "label2";
            label2.Size = new Size(100, 21);
            label2.TabIndex = 0;
            label2.Text = "Placa Veiculo";
            // 
            // Buscr_veiculo
            // 
            Buscr_veiculo.Controls.Add(button1);
            Buscr_veiculo.Controls.Add(textBox3);
            Buscr_veiculo.Controls.Add(label3);
            Buscr_veiculo.Controls.Add(textBox2);
            Buscr_veiculo.Controls.Add(Fecha_Ingreso);
            Buscr_veiculo.Controls.Add(textBox1);
            Buscr_veiculo.Controls.Add(label2);
            Buscr_veiculo.Font = new Font("Segoe UI", 12F);
            Buscr_veiculo.Location = new Point(15, 18);
            Buscr_veiculo.Name = "Buscr_veiculo";
            Buscr_veiculo.Size = new Size(351, 254);
            Buscr_veiculo.TabIndex = 4;
            Buscr_veiculo.TabStop = false;
            Buscr_veiculo.Text = "Buscar Veiculo";
            // 
            // button1
            // 
            button1.Cursor = Cursors.Hand;
            button1.Location = new Point(6, 188);
            button1.Name = "button1";
            button1.Size = new Size(78, 30);
            button1.TabIndex = 6;
            button1.Text = "Buscar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(4, 150);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.ReadOnly = true;
            textBox3.Size = new Size(238, 23);
            textBox3.TabIndex = 5;
            textBox3.Text = "---/---/---";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(3, 126);
            label3.Name = "label3";
            label3.Size = new Size(129, 21);
            label3.TabIndex = 4;
            label3.Text = "Espacio asignado";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(6, 100);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(238, 23);
            textBox2.TabIndex = 3;
            textBox2.Text = "---/---/---";
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // Fecha_Ingreso
            // 
            Fecha_Ingreso.AutoSize = true;
            Fecha_Ingreso.Location = new Point(5, 76);
            Fecha_Ingreso.Name = "Fecha_Ingreso";
            Fecha_Ingreso.Size = new Size(127, 21);
            Fecha_Ingreso.TabIndex = 2;
            Fecha_Ingreso.Text = "Fecha de ingreso";
            // 
            // button4
            // 
            button4.Cursor = Cursors.Hand;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 12F);
            button4.Location = new Point(902, 275);
            button4.Name = "button4";
            button4.Size = new Size(242, 50);
            button4.TabIndex = 16;
            button4.Text = "Borra Registro";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.Cursor = Cursors.Hand;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 12F);
            button3.Location = new Point(645, 275);
            button3.Name = "button3";
            button3.Size = new Size(242, 50);
            button3.TabIndex = 15;
            button3.Text = "Guardar Cambios";
            button3.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Cursor = Cursors.Hand;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 12F);
            button2.Location = new Point(387, 275);
            button2.Name = "button2";
            button2.Size = new Size(242, 50);
            button2.TabIndex = 14;
            button2.Text = "Registrar Salida";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click_1;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { clplaca, colPersona, colVehiculo, colIngreso, Espacio });
            dataGridView1.Location = new Point(20, 331);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1734, 535);
            dataGridView1.TabIndex = 13;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // clplaca
            // 
            clplaca.HeaderText = "Fecha ";
            clplaca.Name = "clplaca";
            clplaca.ReadOnly = true;
            // 
            // colPersona
            // 
            colPersona.HeaderText = "Hora de ingreso";
            colPersona.Name = "colPersona";
            colPersona.ReadOnly = true;
            // 
            // colVehiculo
            // 
            colVehiculo.HeaderText = "Placa";
            colVehiculo.Name = "colVehiculo";
            colVehiculo.ReadOnly = true;
            // 
            // colIngreso
            // 
            colIngreso.HeaderText = "tipo";
            colIngreso.Name = "colIngreso";
            colIngreso.ReadOnly = true;
            // 
            // Espacio
            // 
            Espacio.HeaderText = "Espacio";
            Espacio.Name = "Espacio";
            Espacio.ReadOnly = true;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F);
            label10.Location = new Point(20, 298);
            label10.Name = "label10";
            label10.Size = new Size(200, 21);
            label10.TabIndex = 12;
            label10.Text = "Veiculos dentro del campus";
            // 
            // UcRegistroSalida
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(dataGridView1);
            Controls.Add(label10);
            Controls.Add(Buscr_veiculo);
            Name = "UcRegistroSalida";
            Size = new Size(1767, 869);
            Buscr_veiculo.ResumeLayout(false);
            Buscr_veiculo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Label label2;
        private GroupBox Buscr_veiculo;
        private TextBox textBox3;
        private Label label3;
        private TextBox textBox2;
        private Label Fecha_Ingreso;
        private Button button4;
        private Button button3;
        private Button button2;
        private DataGridView dataGridView1;
        private Label label10;
        private DataGridViewTextBoxColumn clplaca;
        private DataGridViewTextBoxColumn colPersona;
        private DataGridViewTextBoxColumn colVehiculo;
        private DataGridViewTextBoxColumn colIngreso;
        private DataGridViewTextBoxColumn Espacio;
        private Button button1;
    }
}

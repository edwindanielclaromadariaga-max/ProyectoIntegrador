namespace WinFormsApp1.Presentacion
{
    partial class UcRegistroIngreso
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
            panel1 = new Panel();
            comboBox1 = new ComboBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            toolStrip1 = new ToolStrip();
            toolStripLabel1 = new ToolStripLabel();
            label2 = new Label();
            panel3 = new Panel();
            Cancelar = new Button();
            button1 = new Button();
            button2 = new Button();
            panel1.SuspendLayout();
            toolStrip1.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(comboBox1);
            panel1.Controls.Add(textBox2);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(toolStrip1);
            panel1.Location = new Point(21, 72);
            panel1.Name = "panel1";
            panel1.Size = new Size(356, 185);
            panel1.TabIndex = 9;
            // 
            // comboBox1
            // 
            comboBox1.Cursor = Cursors.Hand;
            comboBox1.Font = new Font("Segoe UI", 12F);
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Estudiante", "Profesor", "Administrativo", "Visitante" });
            comboBox1.Location = new Point(90, 130);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(234, 29);
            comboBox1.TabIndex = 6;
            // 
            // textBox2
            // 
            textBox2.Cursor = Cursors.Hand;
            textBox2.Font = new Font("Segoe UI", 12F);
            textBox2.Location = new Point(90, 91);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(245, 29);
            textBox2.TabIndex = 5;
            // 
            // textBox1
            // 
            textBox1.Cursor = Cursors.Hand;
            textBox1.Font = new Font("Segoe UI", 12F);
            textBox1.Location = new Point(90, 46);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(245, 29);
            textBox1.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(3, 133);
            label5.Name = "label5";
            label5.Size = new Size(52, 21);
            label5.TabIndex = 3;
            label5.Text = "Cargo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(3, 94);
            label4.Name = "label4";
            label4.Size = new Size(68, 21);
            label4.TabIndex = 2;
            label4.Text = "Nombre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(3, 49);
            label3.Name = "label3";
            label3.Size = new Size(91, 21);
            label3.TabIndex = 1;
            label3.Text = "Documento";
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripLabel1 });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(356, 25);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripLabel1
            // 
            toolStripLabel1.Font = new Font("Segoe UI", 12F);
            toolStripLabel1.Name = "toolStripLabel1";
            toolStripLabel1.Size = new Size(147, 22);
            toolStripLabel1.Text = "Datos de la persona";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(18, 28);
            label2.Name = "label2";
            label2.Size = new Size(145, 21);
            label2.TabIndex = 8;
            label2.Text = "Registro de ingreso";
            // 
            // panel3
            // 
            panel3.Controls.Add(Cancelar);
            panel3.Controls.Add(button1);
            panel3.Controls.Add(button2);
            panel3.Location = new Point(3, 263);
            panel3.Name = "panel3";
            panel3.Size = new Size(444, 44);
            panel3.TabIndex = 11;
            // 
            // Cancelar
            // 
            Cancelar.Cursor = Cursors.Hand;
            Cancelar.FlatStyle = FlatStyle.Flat;
            Cancelar.Font = new Font("Segoe UI", 12F);
            Cancelar.Location = new Point(237, 3);
            Cancelar.Name = "Cancelar";
            Cancelar.Size = new Size(75, 38);
            Cancelar.TabIndex = 2;
            Cancelar.Text = "Cancelar";
            Cancelar.UseVisualStyleBackColor = true;
            Cancelar.Click += Cancelar_Click;
            // 
            // button1
            // 
            button1.Cursor = Cursors.Hand;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 12F);
            button1.Location = new Point(14, 3);
            button1.Name = "button1";
            button1.Size = new Size(107, 38);
            button1.TabIndex = 0;
            button1.Text = "Agregar registro";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Cursor = Cursors.Hand;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 12F);
            button2.Location = new Point(142, 3);
            button2.Name = "button2";
            button2.Size = new Size(75, 38);
            button2.TabIndex = 1;
            button2.Text = "Limpiar";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // UcRegistroIngreso
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel3);
            Controls.Add(panel1);
            Controls.Add(label2);
            Name = "UcRegistroIngreso";
            Size = new Size(405, 337);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            panel3.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel panel1;
        private ComboBox comboBox1;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label label5;
        private Label label4;
        private Label label3;
        private ToolStrip toolStrip1;
        private ToolStripLabel toolStripLabel1;
        private Label label2;
        private Panel panel3;
        private Button Cancelar;
        private Button button1;
        private Button button2;
    }
}

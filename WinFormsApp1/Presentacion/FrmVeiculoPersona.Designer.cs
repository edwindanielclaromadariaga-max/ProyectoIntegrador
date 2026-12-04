namespace WinFormsApp1.Presentacion
{
    partial class FrmVehiculoPersona
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            splitContainer1 = new SplitContainer();
            toolStrip1 = new ToolStrip();
            toolStripButton1 = new ToolStripButton();
            Listado = new Label();
            Registrados = new ListBox();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            ListaVeiculosPersona = new Label();
            Tipo = new Label();
            Name = new Label();
            Documento = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Location = new Point(171, 24);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(toolStrip1);
            splitContainer1.Panel1.Controls.Add(Listado);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(Registrados);
            splitContainer1.Size = new Size(242, 246);
            splitContainer1.SplitterDistance = 61;
            splitContainer1.TabIndex = 19;
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripButton1 });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(242, 25);
            toolStrip1.TabIndex = 9;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripButton1
            // 
            toolStripButton1.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButton1.Image = Properties.Resources.add;
            toolStripButton1.ImageTransparentColor = Color.Magenta;
            toolStripButton1.Name = "toolStripButton1";
            toolStripButton1.Size = new Size(23, 22);
            toolStripButton1.Text = "toolStripButton1";
            toolStripButton1.Click += toolStripButton1_Click;
            // 
            // Listado
            // 
            Listado.AutoSize = true;
            Listado.Font = new Font("Segoe UI", 12F);
            Listado.Location = new Point(3, 32);
            Listado.Name = "Listado";
            Listado.Size = new Size(76, 21);
            Listado.TabIndex = 8;
            Listado.Text = "Vehiculos";
            // 
            // Registrados
            // 
            Registrados.Font = new Font("Segoe UI", 12F);
            Registrados.FormattingEnabled = true;
            Registrados.Location = new Point(3, 3);
            Registrados.Name = "Registrados";
            Registrados.Size = new Size(236, 172);
            Registrados.TabIndex = 9;
            // 
            // textBox4
            // 
            textBox4.Enabled = false;
            textBox4.Font = new Font("Segoe UI", 12F);
            textBox4.Location = new Point(8, 193);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(100, 29);
            textBox4.TabIndex = 18;
            // 
            // textBox3
            // 
            textBox3.Enabled = false;
            textBox3.Font = new Font("Segoe UI", 12F);
            textBox3.Location = new Point(8, 137);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 29);
            textBox3.TabIndex = 17;
            // 
            // textBox2
            // 
            textBox2.Enabled = false;
            textBox2.Font = new Font("Segoe UI", 12F);
            textBox2.Location = new Point(8, 81);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 29);
            textBox2.TabIndex = 16;
            // 
            // textBox1
            // 
            textBox1.Enabled = false;
            textBox1.Font = new Font("Segoe UI", 12F);
            textBox1.Location = new Point(8, 24);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 29);
            textBox1.TabIndex = 15;
            // 
            // ListaVeiculosPersona
            // 
            ListaVeiculosPersona.AutoSize = true;
            ListaVeiculosPersona.Font = new Font("Segoe UI", 12F);
            ListaVeiculosPersona.Location = new Point(8, 169);
            ListaVeiculosPersona.Name = "ListaVeiculosPersona";
            ListaVeiculosPersona.Size = new Size(46, 21);
            ListaVeiculosPersona.TabIndex = 14;
            ListaVeiculosPersona.Text = "Placa";
            // 
            // Tipo
            // 
            Tipo.AutoSize = true;
            Tipo.Font = new Font("Segoe UI", 12F);
            Tipo.Location = new Point(8, 113);
            Tipo.Name = "Tipo";
            Tipo.Size = new Size(52, 21);
            Tipo.TabIndex = 13;
            Tipo.Text = "Cargo";
            // 
            // Name
            // 
            Name.AutoSize = true;
            Name.Font = new Font("Segoe UI", 12F);
            Name.Location = new Point(8, 56);
            Name.Name = "Name";
            Name.Size = new Size(68, 21);
            Name.TabIndex = 12;
            Name.Text = "Nombre";
            // 
            // Documento
            // 
            Documento.AutoSize = true;
            Documento.Font = new Font("Segoe UI", 12F);
            Documento.Location = new Point(8, 0);
            Documento.Name = "Documento";
            Documento.Size = new Size(91, 21);
            Documento.TabIndex = 11;
            Documento.Text = "Documento";
            Documento.Click += Documento_Click;
            // 
            // button1
            // 
            button1.Cursor = Cursors.Hand;
            button1.Font = new Font("Segoe UI", 12F);
            button1.Location = new Point(8, 228);
            button1.Name = "button1";
            button1.Size = new Size(85, 32);
            button1.TabIndex = 20;
            button1.Text = "Registrar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // FrmVehiculoPersona
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(470, 317);
            Controls.Add(button1);
            Controls.Add(splitContainer1);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(ListaVeiculosPersona);
            Controls.Add(Tipo);
            Controls.Add(Name);
            Controls.Add(Documento);
//            Name = "FrmVehiculoPersona";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmVeiculoPersona";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private SplitContainer splitContainer1;
        private ToolStrip toolStrip1;
        private ToolStripButton toolStripButton1;
        private Label Listado;
        private ListBox Registrados;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label ListaVeiculosPersona;
        private Label Tipo;
        private Label Name;
        private Label Documento;
        private Button button1;
    }
}
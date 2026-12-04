namespace WinFormsApp1.Presentacion
{
    partial class UcPrincipal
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
            textBox3 = new TextBox();
            label10 = new Label();
            textBox2 = new TextBox();
            label8 = new Label();
            textBox1 = new TextBox();
            label7 = new Label();
            splitContainer2 = new SplitContainer();
            toolStrip1 = new ToolStrip();
            toolVeiulos = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            toolRegistrePersonas = new ToolStripButton();
            ucReportes1 = new UcReportes();
            paneRecesivo = new Panel();
            label3 = new Label();
            panel3 = new Panel();
            label2 = new Label();
            label6 = new Label();
            panel1 = new Panel();
            label1 = new Label();
            label4 = new Label();
            panel2 = new Panel();
            Cantidad = new Label();
            Texto = new Label();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            toolStrip1.SuspendLayout();
            panel3.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // textBox3
            // 
            textBox3.Font = new Font("Segoe UI", 12F);
            textBox3.Location = new Point(574, 190);
            textBox3.Name = "textBox3";
            textBox3.ReadOnly = true;
            textBox3.Size = new Size(210, 29);
            textBox3.TabIndex = 49;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F);
            label10.Location = new Point(576, 166);
            label10.Name = "label10";
            label10.Size = new Size(49, 21);
            label10.TabIndex = 48;
            label10.Text = "cargo";
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 12F);
            textBox2.Location = new Point(576, 125);
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(209, 29);
            textBox2.TabIndex = 47;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F);
            label8.Location = new Point(576, 102);
            label8.Name = "label8";
            label8.Size = new Size(68, 21);
            label8.TabIndex = 46;
            label8.Text = "Nombre";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 12F);
            textBox1.Location = new Point(574, 64);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(210, 29);
            textBox1.TabIndex = 45;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F);
            label7.Location = new Point(571, 40);
            label7.Name = "label7";
            label7.Size = new Size(91, 21);
            label7.TabIndex = 44;
            label7.Text = "Documento";
            // 
            // splitContainer2
            // 
            splitContainer2.Location = new Point(10, 229);
            splitContainer2.Name = "splitContainer2";
            splitContainer2.Orientation = Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(toolStrip1);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(ucReportes1);
            splitContainer2.Size = new Size(1731, 887);
            splitContainer2.SplitterDistance = 42;
            splitContainer2.TabIndex = 42;
            // 
            // toolStrip1
            // 
            toolStrip1.AutoSize = false;
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolVeiulos, toolStripSeparator1, toolRegistrePersonas });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1731, 44);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolVeiulos
            // 
            toolVeiulos.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolVeiulos.Image = Properties.Resources.minor_crash_24dp_000000_FILL0_wght400_GRAD0_opsz24;
            toolVeiulos.ImageTransparentColor = Color.Magenta;
            toolVeiulos.Name = "toolVeiulos";
            toolVeiulos.Size = new Size(23, 41);
            toolVeiulos.Text = "toolStripButton1";
            toolVeiulos.Click += toolVeiulos_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 44);
            // 
            // toolRegistrePersonas
            // 
            toolRegistrePersonas.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolRegistrePersonas.Image = Properties.Resources.person_24dp_000000_FILL0_wght400_GRAD0_opsz24;
            toolRegistrePersonas.ImageTransparentColor = Color.Magenta;
            toolRegistrePersonas.Name = "toolRegistrePersonas";
            toolRegistrePersonas.Size = new Size(23, 41);
            toolRegistrePersonas.Text = "toolStripButton2";
            toolRegistrePersonas.Click += toolRegistrePersonas_Click;
            // 
            // ucReportes1
            // 
            ucReportes1.Location = new Point(0, 3);
            ucReportes1.Name = "ucReportes1";
            ucReportes1.Size = new Size(1728, 719);
            ucReportes1.TabIndex = 0;
            // 
            // paneRecesivo
            // 
            paneRecesivo.Location = new Point(125, 135);
            paneRecesivo.Name = "paneRecesivo";
            paneRecesivo.Size = new Size(443, 367);
            paneRecesivo.TabIndex = 43;
            paneRecesivo.Visible = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(2, 7);
            label3.Name = "label3";
            label3.Size = new Size(111, 21);
            label3.TabIndex = 41;
            label3.Text = "Panel principal";
            // 
            // panel3
            // 
            panel3.Controls.Add(label2);
            panel3.Controls.Add(label6);
            panel3.Location = new Point(359, 41);
            panel3.Name = "panel3";
            panel3.Size = new Size(162, 58);
            panel3.TabIndex = 40;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15F);
            label2.Location = new Point(3, 24);
            label2.Name = "label2";
            label2.Size = new Size(23, 28);
            label2.TabIndex = 1;
            label2.Text = "0";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.Location = new Point(3, 3);
            label6.Name = "label6";
            label6.Size = new Size(91, 21);
            label6.TabIndex = 0;
            label6.Text = "Disponibles";
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label4);
            panel1.Location = new Point(180, 41);
            panel1.Name = "panel1";
            panel1.Size = new Size(162, 58);
            panel1.TabIndex = 39;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(3, 24);
            label1.Name = "label1";
            label1.Size = new Size(23, 28);
            label1.TabIndex = 1;
            label1.Text = "0";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(3, 3);
            label4.Name = "label4";
            label4.Size = new Size(80, 21);
            label4.TabIndex = 0;
            label4.Text = "Ocupados";
            // 
            // panel2
            // 
            panel2.Controls.Add(Cantidad);
            panel2.Controls.Add(Texto);
            panel2.Location = new Point(7, 41);
            panel2.Name = "panel2";
            panel2.Size = new Size(162, 58);
            panel2.TabIndex = 38;
            // 
            // Cantidad
            // 
            Cantidad.AutoSize = true;
            Cantidad.Font = new Font("Segoe UI", 15F);
            Cantidad.Location = new Point(3, 24);
            Cantidad.Name = "Cantidad";
            Cantidad.Size = new Size(23, 28);
            Cantidad.TabIndex = 1;
            Cantidad.Text = "0";
            // 
            // Texto
            // 
            Texto.AutoSize = true;
            Texto.Font = new Font("Segoe UI", 12F);
            Texto.Location = new Point(3, 3);
            Texto.Name = "Texto";
            Texto.Size = new Size(119, 21);
            Texto.TabIndex = 0;
            Texto.Text = "Espacios totales";
            // 
            // UcPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            Controls.Add(textBox3);
            Controls.Add(label10);
            Controls.Add(textBox2);
            Controls.Add(label8);
            Controls.Add(textBox1);
            Controls.Add(label7);
            Controls.Add(splitContainer2);
            Controls.Add(paneRecesivo);
            Controls.Add(label3);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Name = "UcPrincipal";
            Size = new Size(1744, 778);
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox3;
        private Label label10;
        private TextBox textBox2;
        private Label label8;
        private TextBox textBox1;
        private Label label7;
        private SplitContainer splitContainer2;
        private ToolStrip toolStrip1;
        private ToolStripButton toolVeiulos;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton toolRegistrePersonas;
        private UcReportes ucReportes1;
        private Panel paneRecesivo;
        private Label label3;
        private Panel panel3;
        private Label label2;
        private Label label6;
        private Panel panel1;
        private Label label1;
        private Label label4;
        private Panel panel2;
        private Label Cantidad;
        private Label Texto;
    }
}

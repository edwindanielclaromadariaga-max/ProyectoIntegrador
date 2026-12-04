namespace WinFormsApp1
{
    partial class Principal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Principal));
            splitContainer1 = new SplitContainer();
            button5 = new Button();
            pictureBox1 = new PictureBox();
            button2 = new Button();
            button1 = new Button();
            button4 = new Button();
            button3 = new Button();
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
            ucReportes1 = new WinFormsApp1.Presentacion.UcReportes();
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
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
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
            // splitContainer1
            // 
            splitContainer1.BackColor = SystemColors.Control;
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.BackColor = SystemColors.ControlLight;
            splitContainer1.Panel1.Controls.Add(button5);
            splitContainer1.Panel1.Controls.Add(pictureBox1);
            splitContainer1.Panel1.Controls.Add(button2);
            splitContainer1.Panel1.Controls.Add(button1);
            splitContainer1.Panel1.Controls.Add(button4);
            splitContainer1.Panel1.Controls.Add(button3);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(textBox3);
            splitContainer1.Panel2.Controls.Add(label10);
            splitContainer1.Panel2.Controls.Add(textBox2);
            splitContainer1.Panel2.Controls.Add(label8);
            splitContainer1.Panel2.Controls.Add(textBox1);
            splitContainer1.Panel2.Controls.Add(label7);
            splitContainer1.Panel2.Controls.Add(splitContainer2);
            splitContainer1.Panel2.Controls.Add(paneRecesivo);
            splitContainer1.Panel2.Controls.Add(label3);
            splitContainer1.Panel2.Controls.Add(panel3);
            splitContainer1.Panel2.Controls.Add(panel1);
            splitContainer1.Panel2.Controls.Add(panel2);
            splitContainer1.Size = new Size(1764, 833);
            splitContainer1.SplitterDistance = 38;
            splitContainer1.TabIndex = 1;
            // 
            // button5
            // 
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI", 12F);
            button5.Location = new Point(526, 3);
            button5.Name = "button5";
            button5.Size = new Size(94, 32);
            button5.TabIndex = 39;
            button5.Text = "Pruea";
            button5.UseVisualStyleBackColor = true;
            button5.Visible = false;
            button5.Click += button5_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(34, 33);
            pictureBox1.TabIndex = 38;
            pictureBox1.TabStop = false;
            // 
            // button2
            // 
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 12F);
            button2.Location = new Point(183, 5);
            button2.Name = "button2";
            button2.Size = new Size(156, 32);
            button2.TabIndex = 23;
            button2.Text = "Registro de salidas";
            button2.UseVisualStyleBackColor = true;
            button2.Click += Registro_Salida_Click;
            // 
            // button1
            // 
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 12F);
            button1.Location = new Point(57, 5);
            button1.Name = "button1";
            button1.Size = new Size(129, 32);
            button1.TabIndex = 22;
            button1.Text = "Panel Principal";
            button1.UseVisualStyleBackColor = true;
            button1.Click += Panel_Principal_Click;
            // 
            // button4
            // 
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 12F);
            button4.Location = new Point(426, 5);
            button4.Name = "button4";
            button4.Size = new Size(94, 32);
            button4.TabIndex = 24;
            button4.Text = "Reportes";
            button4.UseVisualStyleBackColor = true;
            button4.Click += Reports_Click;
            // 
            // button3
            // 
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 12F);
            button3.Location = new Point(336, 5);
            button3.Name = "button3";
            button3.Size = new Size(94, 32);
            button3.TabIndex = 25;
            button3.Text = "Espacios";
            button3.UseVisualStyleBackColor = true;
            button3.Click += Espacios_Click;
            // 
            // textBox3
            // 
            textBox3.Font = new Font("Segoe UI", 12F);
            textBox3.Location = new Point(598, 180);
            textBox3.Name = "textBox3";
            textBox3.ReadOnly = true;
            textBox3.Size = new Size(210, 29);
            textBox3.TabIndex = 37;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F);
            label10.Location = new Point(600, 156);
            label10.Name = "label10";
            label10.Size = new Size(49, 21);
            label10.TabIndex = 36;
            label10.Text = "cargo";
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 12F);
            textBox2.Location = new Point(600, 115);
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(209, 29);
            textBox2.TabIndex = 35;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F);
            label8.Location = new Point(600, 92);
            label8.Name = "label8";
            label8.Size = new Size(68, 21);
            label8.TabIndex = 34;
            label8.Text = "Nombre";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 12F);
            textBox1.Location = new Point(598, 54);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(210, 29);
            textBox1.TabIndex = 33;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F);
            label7.Location = new Point(595, 30);
            label7.Name = "label7";
            label7.Size = new Size(91, 21);
            label7.TabIndex = 32;
            label7.Text = "Documento";
            // 
            // splitContainer2
            // 
            splitContainer2.Location = new Point(12, 215);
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
            splitContainer2.Panel2.Paint += splitContainer2_Panel2_Paint;
            splitContainer2.Size = new Size(1740, 887);
            splitContainer2.SplitterDistance = 42;
            splitContainer2.TabIndex = 30;
            // 
            // toolStrip1
            // 
            toolStrip1.AutoSize = false;
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolVeiulos, toolStripSeparator1, toolRegistrePersonas });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1740, 44);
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
            ucReportes1.Size = new Size(1737, 719);
            ucReportes1.TabIndex = 0;
            // 
            // paneRecesivo
            // 
            paneRecesivo.Location = new Point(106, 115);
            paneRecesivo.Name = "paneRecesivo";
            paneRecesivo.Size = new Size(443, 367);
            paneRecesivo.TabIndex = 31;
            paneRecesivo.Visible = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(12, 13);
            label3.Name = "label3";
            label3.Size = new Size(111, 21);
            label3.TabIndex = 29;
            label3.Text = "Panel principal";
            // 
            // panel3
            // 
            panel3.Controls.Add(label2);
            panel3.Controls.Add(label6);
            panel3.Location = new Point(358, 37);
            panel3.Name = "panel3";
            panel3.Size = new Size(162, 58);
            panel3.TabIndex = 28;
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
            panel1.Location = new Point(179, 37);
            panel1.Name = "panel1";
            panel1.Size = new Size(162, 58);
            panel1.TabIndex = 27;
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
            panel2.Location = new Point(6, 37);
            panel2.Name = "panel2";
            panel2.Size = new Size(162, 58);
            panel2.TabIndex = 26;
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
            // Principal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1764, 833);
            Controls.Add(splitContainer1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            IsMdiContainer = true;
            Name = "Principal";
            Text = "Parkeflow";
            TransparencyKey = Color.White;
            Load += Principal_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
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
        }

        #endregion

        private SplitContainer splitContainer1;
        private Button button2;
        private Button button1;
        private Button button4;
        private Button button3;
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
        private Presentacion.UcReportes ucReportes1;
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
        private PictureBox pictureBox1;
        private Button button5;
    }
}

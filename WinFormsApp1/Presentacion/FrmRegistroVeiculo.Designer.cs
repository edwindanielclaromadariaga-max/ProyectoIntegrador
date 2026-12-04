namespace WinFormsApp1.Presentacion
{
    partial class FrmRegistroVehiculo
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
            panel2 = new Panel();
            comboBox2 = new ComboBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            toolStrip2 = new ToolStrip();
            toolStripLabel2 = new ToolStripLabel();
            button1 = new Button();
            button2 = new Button();
            panel2.SuspendLayout();
            toolStrip2.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Controls.Add(comboBox2);
            panel2.Controls.Add(textBox3);
            panel2.Controls.Add(textBox4);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(toolStrip2);
            panel2.Location = new Point(12, 12);
            panel2.Name = "panel2";
            panel2.Size = new Size(425, 207);
            panel2.TabIndex = 11;
            panel2.Paint += panel2_Paint;
            // 
            // comboBox2
            // 
            comboBox2.Cursor = Cursors.Hand;
            comboBox2.Font = new Font("Segoe UI", 12F);
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "Carro", "Moto", "Cicla", "Sin vehiculo", "Otro" });
            comboBox2.Location = new Point(73, 100);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(245, 29);
            comboBox2.TabIndex = 6;
            // 
            // textBox3
            // 
            textBox3.Cursor = Cursors.Hand;
            textBox3.Font = new Font("Segoe UI", 12F);
            textBox3.Location = new Point(73, 139);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(245, 29);
            textBox3.TabIndex = 5;
            // 
            // textBox4
            // 
            textBox4.Cursor = Cursors.Hand;
            textBox4.Font = new Font("Segoe UI", 12F);
            textBox4.Location = new Point(73, 58);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(245, 29);
            textBox4.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.Location = new Point(14, 100);
            label6.Name = "label6";
            label6.Size = new Size(40, 21);
            label6.TabIndex = 3;
            label6.Text = "Tipo";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F);
            label7.Location = new Point(14, 139);
            label7.Name = "label7";
            label7.Size = new Size(53, 21);
            label7.TabIndex = 2;
            label7.Text = "Marca";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F);
            label8.Location = new Point(14, 61);
            label8.Name = "label8";
            label8.Size = new Size(46, 21);
            label8.TabIndex = 1;
            label8.Text = "Placa";
            // 
            // toolStrip2
            // 
            toolStrip2.Items.AddRange(new ToolStripItem[] { toolStripLabel2 });
            toolStrip2.Location = new Point(0, 0);
            toolStrip2.Name = "toolStrip2";
            toolStrip2.Size = new Size(425, 25);
            toolStrip2.TabIndex = 0;
            toolStrip2.Text = "toolStrip2";
            // 
            // toolStripLabel2
            // 
            toolStripLabel2.Font = new Font("Segoe UI", 12F);
            toolStripLabel2.Name = "toolStripLabel2";
            toolStripLabel2.Size = new Size(138, 22);
            toolStripLabel2.Text = "Datos del Vehiculo";
            // 
            // button1
            // 
            button1.Cursor = Cursors.Hand;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 12F);
            button1.Location = new Point(19, 238);
            button1.Name = "button1";
            button1.Size = new Size(113, 32);
            button1.TabIndex = 12;
            button1.Text = "Agregar registro";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click_1;
            // 
            // button2
            // 
            button2.Cursor = Cursors.Hand;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 12F);
            button2.Location = new Point(147, 238);
            button2.Name = "button2";
            button2.Size = new Size(104, 32);
            button2.TabIndex = 13;
            button2.Text = "Limpiar";
            button2.UseVisualStyleBackColor = true;
            // 
            // FrmRegistroVehiculo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(491, 298);
            Controls.Add(button1);
            Controls.Add(button2);
            Controls.Add(panel2);
            Name = "FrmRegistroVehiculo";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmRegistroVehiculo";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            toolStrip2.ResumeLayout(false);
            toolStrip2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel2;
        private ComboBox comboBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private Label label6;
        private Label label7;
        private Label label8;
        private ToolStrip toolStrip2;
        private ToolStripLabel toolStripLabel2;
        private Button button1;
        private Button button2;
    }
}
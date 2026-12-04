namespace WinFormsApp1
{
    partial class Mapacion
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
            splitContainer1 = new SplitContainer();
            button1 = new Button();
            panel2 = new Panel();
            Cantidad = new Label();
            Texto = new Label();
            panel4 = new Panel();
            label5 = new Label();
            label6 = new Label();
            panel3 = new Panel();
            label3 = new Label();
            label4 = new Label();
            button4 = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Location = new Point(3, 6);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(button1);
            splitContainer1.Panel1.Controls.Add(panel2);
            splitContainer1.Panel1.Controls.Add(panel4);
            splitContainer1.Panel1.Controls.Add(panel3);
            splitContainer1.Panel1.Controls.Add(button4);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(flowLayoutPanel1);
            splitContainer1.Size = new Size(1828, 768);
            splitContainer1.SplitterDistance = 72;
            splitContainer1.TabIndex = 8;
            // 
            // button1
            // 
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 12F);
            button1.Location = new Point(611, 7);
            button1.Name = "button1";
            button1.Size = new Size(95, 38);
            button1.TabIndex = 12;
            button1.Text = "Eliminar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click_1;
            // 
            // panel2
            // 
            panel2.Controls.Add(Cantidad);
            panel2.Controls.Add(Texto);
            panel2.Location = new Point(4, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(164, 60);
            panel2.TabIndex = 8;
            // 
            // Cantidad
            // 
            Cantidad.AutoSize = true;
            Cantidad.Font = new Font("Segoe UI", 15F);
            Cantidad.Location = new Point(3, 25);
            Cantidad.Name = "Cantidad";
            Cantidad.Size = new Size(23, 28);
            Cantidad.TabIndex = 1;
            Cantidad.Text = "0";
            // 
            // Texto
            // 
            Texto.AutoSize = true;
            Texto.Font = new Font("Segoe UI", 12F);
            Texto.Location = new Point(3, 4);
            Texto.Name = "Texto";
            Texto.Size = new Size(119, 21);
            Texto.TabIndex = 0;
            Texto.Text = "Espacios totales";
            // 
            // panel4
            // 
            panel4.Controls.Add(label5);
            panel4.Controls.Add(label6);
            panel4.Location = new Point(342, 3);
            panel4.Name = "panel4";
            panel4.Size = new Size(164, 60);
            panel4.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 15F);
            label5.Location = new Point(3, 25);
            label5.Name = "label5";
            label5.Size = new Size(23, 28);
            label5.TabIndex = 1;
            label5.Text = "0";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.Location = new Point(3, 4);
            label6.Name = "label6";
            label6.Size = new Size(91, 21);
            label6.TabIndex = 0;
            label6.Text = "Disponibles";
            // 
            // panel3
            // 
            panel3.Controls.Add(label3);
            panel3.Controls.Add(label4);
            panel3.Location = new Point(172, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(164, 60);
            panel3.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15F);
            label3.Location = new Point(3, 24);
            label3.Name = "label3";
            label3.Size = new Size(23, 28);
            label3.TabIndex = 1;
            label3.Text = "0";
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
            // button4
            // 
            button4.BackColor = SystemColors.Control;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 12F);
            button4.Location = new Point(515, 7);
            button4.Name = "button4";
            button4.Size = new Size(87, 37);
            button4.TabIndex = 11;
            button4.Text = "Agregar";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click_1;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Location = new Point(3, 3);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1810, 661);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // Mapacion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(splitContainer1);
            Name = "Mapacion";
            Size = new Size(1840, 751);
            Load += Mapacion_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private SplitContainer splitContainer1;
        private Panel panel2;
        private Label Cantidad;
        private Label Texto;
        private Panel panel4;
        private Label label5;
        private Label label6;
        private Panel panel3;
        private Label label3;
        private Label label4;
        private Button button4;
        private Button button1;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}

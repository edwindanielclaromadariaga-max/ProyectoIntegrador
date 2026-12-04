namespace WinFormsApp1.Presentacion
{
    partial class UsSeccion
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            Accedbutton = new Button();
            Cancelbutton = new Button();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(3, 9);
            label1.Name = "label1";
            label1.Size = new Size(249, 21);
            label1.TabIndex = 0;
            label1.Text = "Introdusca las medidas del terreno";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(3, 40);
            label2.Name = "label2";
            label2.Size = new Size(38, 21);
            label2.TabIndex = 1;
            label2.Text = "Alto";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(119, 40);
            label3.Name = "label3";
            label3.Size = new Size(54, 21);
            label3.TabIndex = 2;
            label3.Text = "Ancho";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 12F);
            textBox1.Location = new Point(3, 58);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 29);
            textBox1.TabIndex = 3;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 12F);
            textBox2.Location = new Point(119, 58);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 29);
            textBox2.TabIndex = 4;
            // 
            // Accedbutton
            // 
            Accedbutton.Font = new Font("Segoe UI", 12F);
            Accedbutton.Location = new Point(7, 126);
            Accedbutton.Name = "Accedbutton";
            Accedbutton.Size = new Size(75, 29);
            Accedbutton.TabIndex = 5;
            Accedbutton.Text = "Acceptar";
            Accedbutton.UseVisualStyleBackColor = true;
            Accedbutton.Click += Accedbutton_Click;
            // 
            // Cancelbutton
            // 
            Cancelbutton.Font = new Font("Segoe UI", 12F);
            Cancelbutton.Location = new Point(88, 126);
            Cancelbutton.Name = "Cancelbutton";
            Cancelbutton.Size = new Size(76, 29);
            Cancelbutton.TabIndex = 6;
            Cancelbutton.Text = "Cancelar";
            Cancelbutton.UseVisualStyleBackColor = true;
            Cancelbutton.Click += Cancelbutton_Click;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Font = new Font("Segoe UI", 12F);
            radioButton1.Location = new Point(15, 101);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(67, 25);
            radioButton1.TabIndex = 7;
            radioButton1.TabStop = true;
            radioButton1.Text = "Carro";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Font = new Font("Segoe UI", 12F);
            radioButton2.Location = new Point(88, 101);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(65, 25);
            radioButton2.TabIndex = 8;
            radioButton2.TabStop = true;
            radioButton2.Text = "Moto";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // UsSeccion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(Cancelbutton);
            Controls.Add(Accedbutton);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "UsSeccion";
            Size = new Size(252, 180);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox textBox1;
        private TextBox textBox2;
        private Button Accedbutton;
        private Button Cancelbutton;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
    }
}

namespace WinFormsApp1.Presentacion
{
    partial class FrmCreatSeccion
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
            radioButton2 = new RadioButton();
            radioButton1 = new RadioButton();
            Cancelbutton = new Button();
            Accedbutton = new Button();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Font = new Font("Segoe UI", 12F);
            radioButton2.Location = new Point(97, 101);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(65, 25);
            radioButton2.TabIndex = 17;
            radioButton2.TabStop = true;
            radioButton2.Text = "Moto";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Font = new Font("Segoe UI", 12F);
            radioButton1.Location = new Point(24, 101);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(67, 25);
            radioButton1.TabIndex = 16;
            radioButton1.TabStop = true;
            radioButton1.Text = "Carro";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // Cancelbutton
            // 
            Cancelbutton.Font = new Font("Segoe UI", 12F);
            Cancelbutton.Location = new Point(97, 126);
            Cancelbutton.Name = "Cancelbutton";
            Cancelbutton.Size = new Size(76, 29);
            Cancelbutton.TabIndex = 15;
            Cancelbutton.Text = "Cancelar";
            Cancelbutton.UseVisualStyleBackColor = true;
            Cancelbutton.Click += Cancelbutton_Click;
            // 
            // Accedbutton
            // 
            Accedbutton.Font = new Font("Segoe UI", 12F);
            Accedbutton.Location = new Point(16, 126);
            Accedbutton.Name = "Accedbutton";
            Accedbutton.Size = new Size(75, 29);
            Accedbutton.TabIndex = 14;
            Accedbutton.Text = "Acceptar";
            Accedbutton.UseVisualStyleBackColor = true;
            Accedbutton.Click += Accedbutton_Click;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 12F);
            textBox2.Location = new Point(128, 58);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 29);
            textBox2.TabIndex = 13;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 12F);
            textBox1.Location = new Point(12, 58);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 29);
            textBox1.TabIndex = 12;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(128, 40);
            label3.Name = "label3";
            label3.Size = new Size(54, 21);
            label3.TabIndex = 11;
            label3.Text = "Ancho";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(12, 40);
            label2.Name = "label2";
            label2.Size = new Size(38, 21);
            label2.TabIndex = 10;
            label2.Text = "Alto";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(249, 21);
            label1.TabIndex = 9;
            label1.Text = "Introdusca las medidas del terreno";
            // 
            // FrmCreatSeccion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(278, 174);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(Cancelbutton);
            Controls.Add(Accedbutton);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmCreatSeccion";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmCreatSeccion";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton radioButton2;
        private RadioButton radioButton1;
        private Button Cancelbutton;
        private Button Accedbutton;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}
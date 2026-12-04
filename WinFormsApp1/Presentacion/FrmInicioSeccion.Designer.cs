namespace WinFormsApp1
{
    partial class FrmInicioSeccion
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
            panel1 = new Panel();
            Accep = new Button();
            textBox2 = new TextBox();
            Pasword = new Label();
            textBox1 = new TextBox();
            Ussername = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(Accep);
            panel1.Controls.Add(textBox2);
            panel1.Controls.Add(Pasword);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(Ussername);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(316, 262);
            panel1.TabIndex = 0;
            // 
            // Accep
            // 
            Accep.Cursor = Cursors.Hand;
            Accep.Location = new Point(13, 209);
            Accep.Name = "Accep";
            Accep.Size = new Size(75, 23);
            Accep.TabIndex = 4;
            Accep.Text = "Acceder";
            Accep.UseVisualStyleBackColor = true;
            Accep.Click += Accep_Click_1;
            // 
            // textBox2
            // 
            textBox2.Cursor = Cursors.Hand;
            textBox2.Location = new Point(13, 121);
            textBox2.Name = "textBox2";
            textBox2.PasswordChar = '+';
            textBox2.PlaceholderText = "Contraeña";
            textBox2.Size = new Size(224, 23);
            textBox2.TabIndex = 3;
            textBox2.UseSystemPasswordChar = true;
            // 
            // Pasword
            // 
            Pasword.AutoSize = true;
            Pasword.Location = new Point(13, 103);
            Pasword.Name = "Pasword";
            Pasword.Size = new Size(67, 15);
            Pasword.TabIndex = 2;
            Pasword.Text = "Contraseña";
            // 
            // textBox1
            // 
            textBox1.Cursor = Cursors.Hand;
            textBox1.Location = new Point(13, 35);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Usuario";
            textBox1.Size = new Size(224, 23);
            textBox1.TabIndex = 1;
            // 
            // Ussername
            // 
            Ussername.AutoSize = true;
            Ussername.Location = new Point(13, 17);
            Ussername.Name = "Ussername";
            Ussername.Size = new Size(109, 15);
            Ussername.TabIndex = 0;
            Ussername.Text = "Nombre de usuario";
            // 
            // FrmInicioSeccion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(334, 277);
            Controls.Add(panel1);
            Name = "FrmInicioSeccion";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmInicioSeccion";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button Accep;
        private TextBox textBox2;
        private Label Pasword;
        private TextBox textBox1;
        private Label Ussername;
    }
}
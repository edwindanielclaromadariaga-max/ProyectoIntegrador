namespace WinFormsApp1.Presentacion
{
    partial class EliminarSeccion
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
            Cancelbutton = new Button();
            Accedbutton = new Button();
            textBox1 = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // Cancelbutton
            // 
            Cancelbutton.Location = new Point(174, 96);
            Cancelbutton.Name = "Cancelbutton";
            Cancelbutton.Size = new Size(75, 23);
            Cancelbutton.TabIndex = 8;
            Cancelbutton.Text = "Cancelar";
            Cancelbutton.UseVisualStyleBackColor = true;
            Cancelbutton.Click += Cancelbutton_Click;
            // 
            // Accedbutton
            // 
            Accedbutton.Location = new Point(79, 96);
            Accedbutton.Name = "Accedbutton";
            Accedbutton.Size = new Size(75, 23);
            Accedbutton.TabIndex = 7;
            Accedbutton.Text = "Acceptar";
            Accedbutton.UseVisualStyleBackColor = true;
            Accedbutton.Click += Accedbutton_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(14, 48);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(303, 23);
            textBox1.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 17);
            label1.Name = "label1";
            label1.Size = new Size(303, 15);
            label1.TabIndex = 10;
            label1.Text = "Escriba el nombre de la sección a eliminar (ej: Seccion1):";
            // 
            // EliminarSeccion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(Cancelbutton);
            Controls.Add(Accedbutton);
            Name = "EliminarSeccion";
            Size = new Size(340, 150);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Cancelbutton;
        private Button Accedbutton;
        private TextBox textBox1;
        private Label label1;
    }
}

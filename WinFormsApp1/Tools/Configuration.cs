using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1.Tools
{
    internal class Configuration
    {
        private static string ArchiConfi = "confi.txt";
        public static string ArchivoPersonas;
        public static string ArchivoVeiculos;
        public static string ArchivoEspacios;
        public static string ArchivoRegistros;
        public static string ArchivoSecciones;

        public static void AdapterArchiver(string[] tipo)
        {
            ArchivoPersonas = tipo[0];
            ArchivoVeiculos = tipo[1];
            ArchivoEspacios = tipo[2];
            ArchivoRegistros= tipo[3];
            ArchivoSecciones= tipo[4];


        }
        public static string[] TipoArchivo(string archivo)
        {
            switch (archivo)
            {
                case "txt":
                    return new string[] {"personas.txt","veiculos.txt","espacios.txt","registros.txt","secciones.txt" };
                    break;
                case "csv":
                    return new string[] { "personas.csv", "veiculos.csv", "espacios.csv", "registros.csv", "secciones.csv" };
                    break;
                default:
                    return new string[] {};
                    break;
            }
        }

        public static string ReadConfi()
        {
            try
            {
                using (StreamReader sr = new StreamReader(ArchiConfi))
                {
                    return sr.ReadLine() ?? string.Empty;
                }
            }
            catch (FileNotFoundException)
            {
                return string.Empty;
            }
        }

        public static void SaveConfi(string formato)
        {
            using (StreamWriter sw = new StreamWriter(ArchiConfi))
            {
                sw.WriteLine(formato);
            }
        }
        public static void OpenForm<T>(Form parent) where T : Form, new()
        {
            T? newForm = Application.OpenForms.OfType<T>().FirstOrDefault();


            if (newForm != null && !newForm.IsDisposed)
            {
                newForm.BringToFront();
            }
            else
            {
                newForm = new T();
                newForm.MdiParent = parent;
                newForm.FormBorderStyle = FormBorderStyle.None;
                newForm.Dock = DockStyle.Fill;
                newForm.Show();
            }
        }
        public static void OpenForm<T>() where T : Form, new()
        {
            T? newForm = Application.OpenForms.OfType<T>().FirstOrDefault();


            if (newForm != null && !newForm.IsDisposed)
            {
                newForm.BringToFront();
            }
            else
            {
                newForm = new T();
                newForm.Dock = DockStyle.Bottom;
                newForm.Show();
            }
        }
        public static void CargarControl(UserControl control, Panel sender)
        {
            sender.Controls.Clear();
            control.Dock = DockStyle.Fill;
            sender.Controls.Add(control);
            sender.Visible = true;

        }
        public static void CargarControl1(UserControl control, Panel sender)
        {
            sender.Controls.Clear();
            control.Dock = DockStyle.Fill;
            sender.Controls.Add(control);
            sender.BringToFront();
            sender.Visible = true;

        }
    }
}

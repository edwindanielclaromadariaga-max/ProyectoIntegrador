using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinFormsApp1.Domain;
using WinFormsApp1.Infraestructure;
using WinFormsApp1.Tools;

namespace WinFormsApp1.Presentacion
{
    public partial class UsSeccion : UserControl
    {
        public static int i = 1;
        public static int siguienteX = 5;
        private RepositoryEspacio repositoryEspacio;
        private RepositorySeccion repositorySeccion;
        public UsSeccion()
        {
            repositoryEspacio = RepositoryEspacio.GetInstancia(Configuration.ArchivoEspacios);
            repositorySeccion = RepositorySeccion.GetInstancia(Configuration.ArchivoSecciones);
            InitializeComponent();

        }

        public static void Crarbuton(Control panel, int alto, int ancho, string id)
        {
            Button seccion = new Button();
            seccion.Height = alto * 4;
            seccion.Width = ancho * 4;
            seccion.BackColor = Color.Silver;
            seccion.FlatStyle = FlatStyle.Flat;
            seccion.Text = id;
            seccion.Tag = id;
            seccion.BringToFront();
            seccion.Location = new Point(siguienteX, 5);
            seccion.Click += (s, e) => CrearPanel(panel.Parent, seccion.Tag.ToString());
            panel.Controls.Add(seccion);
            siguienteX += (seccion.Width + 5);

            i++;

        }
        private const int PxPorMetro = 10;
        private static void CrearPanel(Control panel, string idSeccion)
        {
            Panel p = new Panel();
            p.Height = panel.Height;
            p.Width = panel.Width;
            p.BackColor = Color.Silver;
            p.AutoScroll = true;               
            p.Click += (s, e) => p.Dispose();

            CreatEspaciosDinamic(p, idSeccion);
            panel.Controls.Add(p);
            p.BringToFront();


        }
        public static void DeletePanel(Control panel, string idSeccion)
        {
            Button Eleminar = (Button)panel;
            foreach (Button item in panel.Controls)
            {
                if (item.Tag != null)
                {
                    Eleminar = item;
                    panel.Controls.Remove(item);
                }
            
            }
        }
        private static int SiguienteNumero(IEnumerable<string> ids, string prefijo)
        {
            return ids.Where(x => x.StartsWith(prefijo) && int.TryParse(x.Substring(prefijo.Length), out _))
                      .Select(x => int.Parse(x.Substring(prefijo.Length)))
                      .DefaultIfEmpty(0).Max() + 1;
        }
        private static void CreatEspaciosDinamic(Control panel, string idSeccion)
        {
            RepositoryEspacio repo = RepositoryEspacio.GetInstancia(Configuration.ArchivoEspacios);
            List<Espacio> espacios = repo.GetByEspacio(idSeccion).ToList();
            for (int i = 0; i < espacios.Count; i++)
            {
                Button button = new Button();
                button.Tag = espacios[i].Id;
                button.BackColor = espacios[i].Avaliable ? Color.Green : Color.Red;
                button.Text = espacios[i].Id;
                button.Click += BotonEspacio_Click;


                button.Width = (int)(espacios[i].Ancho * PxPorMetro);
                button.Height = (int)(espacios[i].Alto * PxPorMetro);


                button.Location = new Point((int)(espacios[i].X * PxPorMetro),(int)(espacios[i].Y * PxPorMetro));

                panel.Controls.Add(button);
            }

        }
        private static void BotonEspacio_Click(object sender, EventArgs e)
        {
            Button boton = (Button)sender;
            RepositoryEspacio repositoryEspacio = RepositoryEspacio.GetInstancia(Configuration.ArchivoEspacios);
            Espacio espacio = repositoryEspacio.GetById(boton.Tag.ToString());

            if (espacio == null)
            {
                return;
            }

            if (espacio.Avaliable)
            {
                MessageBox.Show("Espacio " + espacio.Id + " (" + espacio.Tipo + ")\nEstá libre");
            }
            else
            {
                MessageBox.Show("Espacio " + espacio.Id + " (" + espacio.Tipo + ")\nOcupado por la placa: " + espacio.PlacaActual);
            }
        }

        private void Accedbutton_Click(object sender, EventArgs e)
        {
            
            int alto = 0;
            int ancho = 0;
            if ((int.TryParse(textBox1.Text, out alto)) && (int.TryParse(textBox2.Text, out ancho)))
            {
                if (alto > 0 && ancho > 0)
                {
                    if (!radioButton1.Checked && !radioButton2.Checked)
                    {
                        MessageBox.Show("Seleccione si es carro o moto");
                        return;
                    }
                    else
                    {
                        

                        Vehiculo.TipoVehiculo tipo = radioButton1.Checked ? Vehiculo.TipoVehiculo.Carro : Vehiculo.TipoVehiculo.Moto;
                        string letra = radioButton1.Checked ? "C" : "M";
                        int existentes = repositoryEspacio.GetAll().Count(e => e.Tipo == tipo);
                        List<Espacio> layout = Calculo.GenerarLayout(alto, ancho, tipo);

                        if (layout.Count == 0)
                        {

                            MessageBox.Show("El terreno es muy pequeño");
                            return;
                        }
                        else
                        {
                            MessageBox.Show($"Espacios creados: {layout.Count}");
                            string idseccion = "Seccion" + SiguienteNumero(repositorySeccion.GetAll().Select(s => s.Id), "Seccion");
                            int n = SiguienteNumero(repositoryEspacio.GetAll().Select(x => x.Id), letra);

                            foreach (Espacio s in layout)
                            {
                                Espacio espacio = Espacio.Create();
                                espacio.Id = letra +  n;
                                espacio.Tipo = tipo;
                                espacio.Seccion = idseccion;
                                espacio.Avaliable = true;
                                espacio.X = s.X;
                                espacio.Y = s.Y;
                                espacio.Ancho = s.Ancho;
                                espacio.Alto = s.Alto;
                                repositoryEspacio.Add(espacio);
                                n++;
                            }
                            repositoryEspacio.Commit();
                            Seccion nueva = Seccion.Create();
                           // bool checke = checkBox1.Checked? true: false;
                            nueva.Id = idseccion;
                            nueva.Alto = alto;
                            nueva.Ancho = ancho;
                           // nueva.Teacher = checke;
                          
                            repositorySeccion.Add(nueva);

                            Mapacion mapa = this.Parent.Parent.Parent.Parent as Mapacion;
                            if (mapa != null)
                            {
                                mapa.ActualizarCantidad();
                            }

                            this.Parent.Dispose();
                            repositorySeccion.Commit();
                        }

                    
                    }
                }
                else
                {
                    MessageBox.Show("estama l");
                }
            }
            else
            {
                MessageBox.Show("esta mal");
            }

        }

        private void Cancelbutton_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}

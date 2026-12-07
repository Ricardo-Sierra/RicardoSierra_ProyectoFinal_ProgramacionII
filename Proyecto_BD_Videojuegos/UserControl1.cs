using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_BD_Videojuegos
{
    public partial class pantallaVer : UserControl
    {
        public pantallaVer()
        {
            InitializeComponent();
        }

        Categorias categorias = new Categorias();
        private void pantallaVer_Load(object sender, EventArgs e)
        {
            var datos = categorias.CargarLista("Genero");
            listGenero.DataSource = datos;
            listGenero.DisplayMember = "Nombre";
            listGenero.ValueMember = "Id";
            var datos2 = categorias.CargarLista("Desarrolladores");
            listDesarrolladores.DataSource = datos2;
            listDesarrolladores.DisplayMember = "Nombre";
            listDesarrolladores.ValueMember = "Id";
            var datos3 = categorias.CargarLista("Publishers");
            listPublishers.DataSource = datos3;
            listPublishers.DisplayMember = "Nombre";
            listPublishers.ValueMember = "Id";

        }

        private const int maxSelcciones = 2;
        private void listGenero_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            int conteoActual = listGenero.CheckedItems.Count;
            if (e.NewValue == CheckState.Checked)
            {
                if (conteoActual >= maxSelcciones)
                {
                    e.NewValue = e.CurrentValue; //Mantiene el estado anterior
                    MessageBox.Show($"Solo puedes seleccionar {maxSelcciones} elementos de la lista","Límite de selección",MessageBoxButtons.OK,MessageBoxIcon.Information);
                }
            }
        }

        private void listDesarrolladores_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            int conteoActual = listDesarrolladores.CheckedItems.Count;
            if (e.NewValue == CheckState.Checked)
            {
                if (conteoActual >= maxSelcciones)
                {
                    e.NewValue = e.CurrentValue; //Mantiene el estado anterior
                    MessageBox.Show($"Solo puedes seleccionar {maxSelcciones} de la lista", "Límite de selección", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void listPublishers_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            int conteoActual = listPublishers.CheckedItems.Count;
            if (e.NewValue == CheckState.Checked)
            {
                if (conteoActual >= maxSelcciones)
                {
                    e.NewValue = e.CurrentValue; //Mantiene el estado anterior
                    MessageBox.Show($"Solo puedes seleccionar {maxSelcciones} de la lista", "Límite de selección", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnAñadirImagen_Click(object sender, EventArgs e)
        {
            if (añadirImagen.ShowDialog() == DialogResult.OK)
            {
                imagenAñadir.Image = Image.FromFile(añadirImagen.FileName);
            }
        }

        private void añadirJuego_Click(object sender, EventArgs e)
        {
            if (listDesarrolladores.CheckedItems.Count == 0 || listGenero.CheckedItems.Count == 0 || listPublishers.CheckedItems.Count == 0)
            { MessageBox.Show("Debes seleccionar al menos un elemento en cada lista", "No has seleccionado elementos en alguna lista", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            else
            {
              
                    string nombre = txtIngresarNombre.Text;
                    string fecha = fechaJuego.Text;
                    int horas = Convert.ToInt32(numHoras.Value);
                    int calificaciones = Convert.ToInt32(numCalificaciones.Value);
                    string imagen = añadirImagen.FileName;
                    categorias.AñadirJuego(nombre, fecha, horas, calificaciones, imagen);
                    int idJuego = categorias.ConseguirIdJuego(nombre);

                    //Iniciamos con las condicionales para las relaciones muchos a muchos 
                    foreach (object item in listDesarrolladores.CheckedItems)
                    {
                        ItemCombo desarrolladoresSeleccionado = (ItemCombo)item;

                        int idDesarrolladores = desarrolladoresSeleccionado.Id;
                        categorias.ModificarRelaciones("Desarrolladores", idJuego, idDesarrolladores);
                    }
                    foreach (object item in listPublishers.CheckedItems)
                    {
                        ItemCombo publishersSeleccionado = (ItemCombo)item;

                        int idPublishers = publishersSeleccionado.Id;
                        categorias.ModificarRelaciones("Publishers", idJuego, idPublishers);
                    }
                    foreach (object item in listGenero.CheckedItems)
                    {
                        ItemCombo GenerosSeleccionado = (ItemCombo)item;

                        int idGeneros = GenerosSeleccionado.Id;
                        categorias.ModificarRelaciones("Genero", idJuego, idGeneros);
                    }
                
                
            }
        }
    }

            
   
}

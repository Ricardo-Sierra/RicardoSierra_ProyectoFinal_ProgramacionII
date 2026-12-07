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
    public partial class UserControl3 : UserControl
    {
        public string Nombre { get; set; } //Una variable que contiene el nombre del juego
        public int IdJuego { get; set; } //Una variable que contiene el id del juego 
        public bool clickbtnImagen { get; set; } = false; //Este bool es para saber si se activó el botón de añadir imagen cuando se quiere modificar
        public string DireccionImagen { get; set; } //Esta variable nos sirve para guardar la dirección de la imagen original en dado caso no haya cambiado
        public int IdGenero1 { get; set; } = -1; 
        public int IdGenero2 { get; set; } = -1; //Tanto idGenero 1 y 2 sirven para guardar el id de los géneros relacionados al juego, en dado caso no haya quedará como -1 para que cuando sew busque en la lista no aparezca
        public int IdDesarrolladores1 { get; set; } = -1;
        public int IdDesarrolladores2 { get; set; } = -1; //Es la misma función que tiene los idGenero, pero con los desarrolladores
        public int IdPublishers1 { get; set; } = -1; //Es la misma función que tienen los otros id, pero con los publishers
        public int IdPublishers2 { get; set; } = -1;
        private const int maxSelcciones = 2;
        public UserControl3()
        {
            InitializeComponent();
        }
        public UserControl3(string nombre):this()
        {
            Nombre = nombre; //Se añade el nombre del form1 a la variable de este control
        }
        Categorias categorias = new Categorias();

        private void UserControl3_Load(object sender, EventArgs e)
        {
            DataTable tabla = categorias.MostrarJuego(Nombre);
            if(tabla.Rows.Count > 0)
            {
                DataRow fila = tabla.Rows[0];
                lblNombreJuego.Text = fila["Nombre"].ToString();
                maskedTextBox1.Text = fila["FechaLanzamiento"].ToString();
                string[] partes = maskedTextBox1.Text.Split('-');
                fechaJuego.Text = $"{partes[2]}-{partes[1]}-{partes[0]}";

                numCalificaciones.Value = Convert.ToInt32(fila["Calificacion"]);
                imagenAñadir.Image = Image.FromFile(fila["Imagen"].ToString());
                DireccionImagen = fila["Imagen"].ToString();
                numHoras.Value = Convert.ToInt32(fila["HorasJuego"]);
            }
            label2.Text = Convert.ToString(numHoras.Value) + " horas";
            label3.Text = Convert.ToString(numCalificaciones.Value);
            int id = categorias.ConseguirIdJuego(Nombre);
            IdJuego = id;
            DataTable tabla2 = categorias.MostrarRelaciones(id, "Desarrolladores");
            if(tabla2.Rows.Count > 0 )
            {
                DataRow fila2 = tabla2.Rows[0];
                listDesarrolladores.DataSource = tabla2;
                listDesarrolladores.DisplayMember = "Desarrollador";
            }
            DataTable tabla3 = categorias.MostrarRelaciones(id, "Genero");
            if (tabla3.Rows.Count > 0)
            {
                DataRow fila3 = tabla3.Rows[0];
                listGenero.DataSource = tabla3;
                listGenero.DisplayMember = "Genero";
            }
            DataTable tabla4 = categorias.MostrarRelaciones(id, "Publishers");
            if (tabla4.Rows.Count > 0)
            {
                DataRow fila4 = tabla4.Rows[0];
                listPublishers.DataSource = tabla4;
                listPublishers.DisplayMember = "Publishers";
            }

        }

        private void listPublishers_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnModificarJuego_Click(object sender, EventArgs e)
        {
            nombreJuego.Visible = true;
            lblNombreJuego.Visible = false;
            txtIngresarNombre.Visible = true;
            txtIngresarNombre.Text = lblNombreJuego.Text;
            label2.Visible = false;
            lblCalificacion.Location = new Point(415,281);
            numCalificaciones.Visible = true;
            label3.Visible = false;
            lblHoras.Location = new Point(415, 233);
            numHoras.Visible = true;
            numHoras.ReadOnly = false;
            btnModificarJuego.Visible = false;
            btnGuardarCambios.Visible = true;
            btnAñadirImagen.Visible = true;
            fechaJuego.ReadOnly = false;
            listPublishers.Size = new Size(195,100);
            listGenero.Size = new Size(152, 151);
            listDesarrolladores.Size = new Size(195, 134);
            //Se añaden las listas
            var datos = categorias.CargarLista("Genero");
            listGenero.DataSource = datos;
            listGenero.DisplayMember = "Nombre";
            listGenero.ValueMember = "Id";

            DataTable tabla = categorias.ObtenerIdRelaciones(IdJuego, "Genero");
            DataRow fila = tabla.Rows[0];

            try 
            {
               IdGenero1 = Convert.ToInt32(fila["idGenero"]) - 1;
                fila = tabla.Rows[1];
                IdGenero2 = Convert.ToInt32(fila["idGenero"]) - 1;

            }
            catch 
            {//esto es por si solo hay un género seleccionado
                fila = tabla.Rows[0];
                IdGenero1 = Convert.ToInt32(fila["idGenero"]) - 1;
            }

            /*if (IdGenero1 < 0 && IdGenero2 < 0)
            {
                MessageBox.Show("Error en las relaciones");
            }
            else */if (IdGenero2 >= 0)
            {
                listGenero.SetItemChecked(IdGenero1, true);
                listGenero.SetItemChecked(IdGenero2, true);
                
            }
            else { listGenero.SetItemChecked(IdGenero1, true); }


                var datos2 = categorias.CargarLista("Desarrolladores");
            listDesarrolladores.DataSource = datos2;
            listDesarrolladores.DisplayMember = "Nombre";
            listDesarrolladores.ValueMember = "Id";

            DataTable tabla2 = categorias.ObtenerIdRelaciones(IdJuego, "Desarrolladores");
            DataRow fila2 = tabla2.Rows[0];
            

            try
            {
                IdDesarrolladores1 = Convert.ToInt32(fila2["idDesarrolladores"]) - 1;
                fila2 = tabla2.Rows[1];
                IdDesarrolladores2 = Convert.ToInt32(fila2["idDesarrolladores"]) - 1;

            }
            catch
            {
                fila2 = tabla2.Rows[0];
                IdDesarrolladores1 = Convert.ToInt32(fila2["idDesarrolladores"]) - 1;
            }

            /*if (IdDesarrolladores1 < 0 && IdDesarrolladores2 < 0)
            {
                MessageBox.Show("Error en las relaciones");
            }
            else */if (IdDesarrolladores2 >= 0)
            {
                listDesarrolladores.SetItemChecked(IdDesarrolladores1, true);
                listDesarrolladores.SetItemChecked(IdDesarrolladores2, true);

            }
            else { listDesarrolladores.SetItemChecked(IdDesarrolladores1, true); }

            var datos3 = categorias.CargarLista("Publishers");
            listPublishers.DataSource = datos3;
            listPublishers.DisplayMember = "Nombre";
            listPublishers.ValueMember = "Id";
            DataTable tabla3 = categorias.ObtenerIdRelaciones(IdJuego, "Publishers");
            DataRow fila3 = tabla3.Rows[0];

            try
            {
                IdPublishers1 = Convert.ToInt32(fila3["idPublishers"]) - 1;
                fila3 = tabla3.Rows[1];
                IdPublishers2 = Convert.ToInt32(fila3["idPublishers"]) - 1;

            }
            catch
            {
                fila3 = tabla3.Rows[0];
                IdPublishers1 = Convert.ToInt32(fila3["idPublishers"]) - 1;
            }

            /*if (IdPublishers1 < 0 && IdPublishers2 < 0)
            {
                MessageBox.Show("Error en las relaciones");
            }
            else*/ if (IdPublishers2  >= 0)
            {
                listPublishers.SetItemChecked(IdPublishers1, true);
                listPublishers.SetItemChecked(IdPublishers2, true);

            }
            else { listPublishers.SetItemChecked(IdPublishers1, true); }
        }

        private void btnGuardarCambios_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = txtIngresarNombre.Text;
                string fecha = fechaJuego.Text;
                int calificacion = Convert.ToInt32(numCalificaciones.Value);
                string imagen = DireccionImagen;
                if (clickbtnImagen)
                {
                    imagen = añadirImagen.FileName;
                }
                int horas = Convert.ToInt32(numHoras.Value);

                categorias.ActualizarJuego(IdJuego, nombre, fecha, calificacion, imagen, horas);
                //Iniciamos con las condicionales para las relaciones muchos a muchos 
                List<int> nuevosDesarrolladores = new List<int>(); //Esta lista está creada para añadir a los desarrolladores que se seleccionaron en el checkboxlist
                foreach (object item in listDesarrolladores.CheckedItems) //hacemos el foreach que sirve para leer los id de los desarrolladores que se selecionaron
                {
                    ItemCombo desarrolladoresSeleccionado = (ItemCombo)item;
                    int idDesarrolladores = desarrolladoresSeleccionado.Id;
                    categorias.ModificarRelaciones("Desarrolladores", IdJuego, idDesarrolladores);
                    nuevosDesarrolladores.Add(idDesarrolladores - 1); //Aquí añadimos a la lista de desarrolladores el id del desarrollador - 1 porque así lo tenemos guardado en la variable IdDesarrolladores
                                                                      //categorias.RelacionarJuegos(idJuego, idDesarrolladores, "Desarrolladores");
                }
                try
                {
                    //Este try trata de ver si el idDesarrollador1 aparece en dentro de los seleccionados por el usuario
                    //En dado caso no aparezca, se llama a la función que borra el id en la base de datos, ya que significa que el usuario no lo quiere ya
                    if (IdDesarrolladores1 != nuevosDesarrolladores[0] && IdDesarrolladores1 != nuevosDesarrolladores[1])
                    { categorias.EliminarRelacion("Desarrolladores", IdDesarrolladores1 + 1, IdJuego); }
                }
                catch
                { //Este catch sirve por si solo se seleccionó un desarrollador, no haya un error con nuevosDesarrolladores[1] ya que no existiría
                  //Por lo tanto, se hace la misma condición pero solo con una variable que es el idDesarrolladores[0]
                    if (IdDesarrolladores1 != nuevosDesarrolladores[0])
                    { categorias.EliminarRelacion("Desarrolladores", IdDesarrolladores1 + 1, IdJuego); }
                }
                try
                {
                    if (IdDesarrolladores2 != nuevosDesarrolladores[0] && IdDesarrolladores2 != nuevosDesarrolladores[1])
                    { categorias.EliminarRelacion("Desarrolladores", IdDesarrolladores2 + 1, IdJuego); }
                }
                catch
                {
                    if (IdDesarrolladores2 != nuevosDesarrolladores[0])
                    { categorias.EliminarRelacion("Desarrolladores", IdDesarrolladores2 + 1, IdJuego); }
                }

                List<int> nuevosGeneros = new List<int>();
                foreach (object item in listGenero.CheckedItems)
                {
                    ItemCombo generosSeleccionado = (ItemCombo)item;
                    int idGeneros = generosSeleccionado.Id;
                    categorias.ModificarRelaciones("Genero", IdJuego, idGeneros);
                    nuevosGeneros.Add(idGeneros - 1);
                }
                try
                {
                    if (IdGenero1 != nuevosGeneros[0] && IdGenero1 != nuevosGeneros[1])
                    { categorias.EliminarRelacion("Genero", IdGenero1 + 1, IdJuego); }
                }
                catch
                {
                    if (IdGenero1 != nuevosGeneros[0])
                    { categorias.EliminarRelacion("Genero", IdGenero1 + 1, IdJuego); }
                }
                try
                {
                    if (IdGenero2 != nuevosGeneros[0] && IdGenero2 != nuevosGeneros[1])
                    { categorias.EliminarRelacion("Genero", IdGenero2 + 1, IdJuego); }
                }
                catch
                {
                    if (IdGenero2 != nuevosGeneros[0])
                    { categorias.EliminarRelacion("Genero", IdGenero2 + 1, IdJuego); }
                }

                List<int> nuevosPublishers = new List<int>();
                foreach (object item in listPublishers.CheckedItems)
                {
                    ItemCombo publishersSeleccionado = (ItemCombo)item;
                    int idPublishers = publishersSeleccionado.Id;
                    categorias.ModificarRelaciones("Publishers", IdJuego, idPublishers);
                    nuevosPublishers.Add(idPublishers - 1);
                }
                try
                {
                    if (IdPublishers1 != nuevosPublishers[0] && IdPublishers1 != nuevosPublishers[1])
                    { categorias.EliminarRelacion("Publishers", IdPublishers1 + 1, IdJuego); }
                }
                catch
                {
                    if (IdPublishers1 != nuevosPublishers[0])
                    { categorias.EliminarRelacion("Publishers", IdPublishers1 + 1, IdJuego); }
                }
                try
                {
                    if (IdPublishers2 != nuevosPublishers[0] && IdPublishers2 != nuevosPublishers[1])
                    { categorias.EliminarRelacion("Publishers", IdPublishers2 + 1, IdJuego); }
                }
                catch
                {
                    if (IdPublishers2 != nuevosPublishers[0])
                    { categorias.EliminarRelacion("Publishers", IdPublishers2 + 1, IdJuego); }
                }
            } catch { MessageBox.Show("Error para modificar los datos del juego", "Error de modificación", MessageBoxButtons.OK, MessageBoxIcon.Error); }

        }
        
        private void btnAñadirImagen_Click(object sender, EventArgs e)
        {
            if (añadirImagen.ShowDialog() == DialogResult.OK)
            {
                imagenAñadir.Image = Image.FromFile(añadirImagen.FileName);
                clickbtnImagen = true;
            }
        }

        private void listGenero_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            int conteoActual = listGenero.CheckedItems.Count;
            if (e.NewValue == CheckState.Checked)
            {
                if (conteoActual >= maxSelcciones)
                {
                    e.NewValue = e.CurrentValue; //Mantiene el estado anterior
                    MessageBox.Show($"Solo puedes seleccionar {maxSelcciones} elementos de la lista", "Límite de selección", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
    }
}

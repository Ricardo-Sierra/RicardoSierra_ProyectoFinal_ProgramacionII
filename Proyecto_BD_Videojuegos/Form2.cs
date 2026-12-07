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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        Categorias categorias = new Categorias();
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if(txtBorrar.Text == "")
            {
                MessageBox.Show("Ingresa el nombre del juego en el cuadro de texto","Aviso",MessageBoxButtons.OK,MessageBoxIcon.Information);
                return;
            }
            string nombre = txtBorrar.Text;
            var respuesta = MessageBox.Show($"¿Seguro que quieres eliminar el juego {nombre} ?", "Eliminación del juego", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes)
            {
                
                int id = categorias.ConseguirIdJuego(nombre);
                categorias.EliminarRelaciones("Genero", id);
                categorias.EliminarRelaciones("Desarrolladores", id);
                categorias.EliminarRelaciones("Publishers", id);
                bool encontrado = categorias.EliminarJuego(id,nombre);
                if (encontrado)
                {
                    DialogResult = DialogResult.OK;
                }

            }
        }
    }
}

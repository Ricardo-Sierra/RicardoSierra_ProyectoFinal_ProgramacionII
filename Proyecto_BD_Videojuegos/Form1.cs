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
    public partial class Form1 : Form
    {
        Categorias categorias = new Categorias();
        private void MostrarControl(UserControl control)
        {
            panelContenedor.Controls.Clear();
            control.Dock = DockStyle.Fill;
            panelContenedor.Controls.Add(control);
        }
        public Form1()
        {
            InitializeComponent();
            pantallaInicio pantalla = new pantallaInicio();
            MostrarControl(pantalla);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DataTable tabla = categorias.IniciarUsuario();
            if (tabla.Rows.Count <= 0)
            {
                MessageBox.Show("No se encontraron registros");
            }
            else
            {
                DataRow fila = tabla.Rows[0];
                lblNombreUsuario.Text = fila["Nombre"].ToString();
                imagenUsuario.Image = Image.FromFile(fila["imagenUsuario"].ToString());
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            DialogResult resultado = form2.ShowDialog(this);
        }

        private void btnAñadir_Click(object sender, EventArgs e)
        {
            pantallaVer pantallaver = new pantallaVer();
            MostrarControl(pantallaver);
            txtBuscar.Text = "Escribe el nombre del juego que quieres buscar";
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (txtBuscar.Text == string.Empty || txtBuscar.Text == "Escribe el nombre del juego que quieres buscar")
            {
                MessageBox.Show("Tienes que añadir un nombre de un juego", "No hay nombre de juego", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else 
            {
                DataTable tabla = categorias.MostrarJuego(txtBuscar.Text);
                if (tabla.Rows.Count <= 0)
                {
                    MessageBox.Show("No se encontraron registros");
                }
                else
                {
                    UserControl3 userControl = new UserControl3(txtBuscar.Text);
                    MostrarControl(userControl);
                }
            }
        }

        private void txtBuscar_Enter(object sender, EventArgs e)
        {
            if(txtBuscar.Text == "Escribe el nombre del juego que quieres buscar")
            {
                txtBuscar.Text = string.Empty;
            }
        }

        private void txtBuscar_Leave(object sender, EventArgs e)
        {
            if(txtBuscar.Text == string.Empty)
            {
                txtBuscar.Text = "Escribe el nombre del juego que quieres buscar";
            }
        }

        private void txtBuscar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtBuscar.Text == string.Empty || txtBuscar.Text == "Escribe el nombre del juego que quieres buscar")
                {
                    MessageBox.Show("Tienes que añadir un nombre de un juego", "No hay nombre de juego", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    DataTable tabla = categorias.MostrarJuego(txtBuscar.Text);
                    if (tabla.Rows.Count <= 0)
                    {
                        MessageBox.Show("No se encontraron registros");
                    }
                    else
                    {
                        UserControl3 userControl = new UserControl3(txtBuscar.Text);
                        MostrarControl(userControl);
                    }
                }
            }
        }

        private void lblNombreUsuario_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            DialogResult resultado = form4.ShowDialog(this);
            if (resultado == DialogResult.OK)
            {
                lblNombreUsuario.Text = form4.Nombre;
                imagenUsuario.Image = Image.FromFile(form4.DireccionImagen);
            }
        }

        private void iconoHome_Click(object sender, EventArgs e)
        {
            pantallaInicio pantalla = new pantallaInicio();
            MostrarControl(pantalla);
        }

        private void imagenUsuario_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            DialogResult resultado = form4.ShowDialog(this);
            if (resultado == DialogResult.OK)
            {
                lblNombreUsuario.Text = form4.Nombre;
                imagenUsuario.Image = Image.FromFile(form4.DireccionImagen);
            }
        }
    }
}

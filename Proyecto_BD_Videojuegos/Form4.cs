using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Proyecto_BD_Videojuegos
{
    public partial class Form4 : Form
    {
        Categorias categorias = new Categorias();
        bool ClickbtnImagen { get; set; } = false;
       public string DireccionImagen { get; set; }
        string Contraseña { get; set; }
        bool TxtUsado { get; set; } = false;
       public string Nombre { get; set; }
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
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
                Nombre = fila["Nombre"].ToString();
                Contraseña = fila["Contraseña"].ToString();
                imagenUsuario.Image = System.Drawing.Image.FromFile(fila["imagenUsuario"].ToString());
                DireccionImagen = fila["imagenUsuario"].ToString();
            }
        }

        private void btnEditarPerfil_Click(object sender, EventArgs e)
        {
            lblNombreUsuario.Visible = false;//esto es para que se vean o no los elementos
            btnEditarPerfil.Visible = false;
            nombreUsuario.Visible = true;
            lblContraseña.Visible = true;
            txtNombreUsuario.Visible = true;
            txtContraseña.Visible = true;
            btnGuardarCambios.Visible = true;
            btnAñadirImagen.Visible = true;
            cbMostrarContraseña.Visible = true;
            txtNombreUsuario.Text = Nombre;
        }

        private void btnAñadirImagen_Click(object sender, EventArgs e)
        {
            if (añadirImagen.ShowDialog() == DialogResult.OK)
            {
                imagenUsuario.Image = System.Drawing.Image.FromFile(añadirImagen.FileName);
                ClickbtnImagen = true;
            }
        }

        private void btnGuardarCambios_Click(object sender, EventArgs e)
        {
            
                
                string contraseña = Contraseña;
                
                Nombre = txtNombreUsuario.Text;
                if (ClickbtnImagen)
                {
                    DireccionImagen = añadirImagen.FileName;
                }
                if (TxtUsado)
                {
                    contraseña = txtContraseña.Text;
                    if (contraseña == txtConfirmacionContraseña.Text && txtContraseñaAnterior.Text == Contraseña)
                    { 
                        categorias.ModificarUsuario(Nombre, contraseña, DireccionImagen);
                        DialogResult = DialogResult.OK;
                        
                    }
                    else { MessageBox.Show("Error en la contraseña. Verifíquelas", "Error en las contraseñas", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
                else 
                { 
                    categorias.ModificarUsuario( Nombre, contraseña, DireccionImagen); 
                    DialogResult = DialogResult.OK;
                }
            

        }

        private void txtContraseña_Leave(object sender, EventArgs e)
        {
            if(txtContraseña.Text != string.Empty)
            {
                lblContraseñaAnterior.Visible = true;
                txtContraseñaAnterior.Visible = true;
                lblConfirmarContraseña.Visible = true;
                txtConfirmacionContraseña.Visible = true;
                cbConfirmarContraseña.Visible = true;
                cbContraseñaAnterior.Visible = true;
                TxtUsado = true;
            }
        }

        private void cbMostrarContraseña_CheckedChanged(object sender, EventArgs e)
        {
            if (cbMostrarContraseña.Checked) { txtContraseña.UseSystemPasswordChar = false; }
            else { txtContraseña.UseSystemPasswordChar = true; }
        }

        private void cbConfirmarContraseña_CheckedChanged(object sender, EventArgs e)
        {
            if (cbConfirmarContraseña.Checked) { txtConfirmacionContraseña.UseSystemPasswordChar = false; }
            else { txtConfirmacionContraseña.UseSystemPasswordChar = true; }
        }

        private void cbContraseñaAnterior_CheckedChanged(object sender, EventArgs e)
        {
            if (cbContraseñaAnterior.Checked) { txtContraseñaAnterior.UseSystemPasswordChar = false; }
            else { txtContraseñaAnterior.UseSystemPasswordChar = true; }
        }

        private void txtContraseña_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) 
            {
                if(txtContraseña.Text != string.Empty)
                {
                    lblContraseñaAnterior.Visible = true;
                    txtContraseñaAnterior.Visible = true;
                    lblConfirmarContraseña.Visible = true;
                    txtConfirmacionContraseña.Visible = true;
                    cbConfirmarContraseña.Visible = true;
                    cbContraseñaAnterior.Visible = true;
                }
            }
        }
    }
}

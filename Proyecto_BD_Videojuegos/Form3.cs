using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_BD_Videojuegos
{
    public partial class LoginForm : Form
    {
        public string Nombre { get; set; }
        public string Contraseña {  get; set; }
        public LoginForm()
        {
            InitializeComponent();
        }

        Categorias categorias = new Categorias();
        private void LoginForm_Load(object sender, EventArgs e)
        {
            DataTable tabla = categorias.IniciarUsuario();
            if (tabla.Rows.Count <= 0)
            {
                MessageBox.Show("No se encontraron registros");
            }
            else
            {
                DataRow fila = tabla.Rows[0];
                Nombre = fila["Nombre"].ToString();
                Contraseña = fila["Contraseña"].ToString();
                imagenUsuario.Image = Image.FromFile(fila["imagenUsuario"].ToString());
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked) { txtContraseña.UseSystemPasswordChar = false; }
            else { txtContraseña.UseSystemPasswordChar= true; }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if(txtContraseña.Text == string.Empty || txtNombreUsuario.Text == string.Empty)
            {
                MessageBox.Show("Debes añadir una contraseña y/o Usuario","No hay valores",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if(txtContraseña.Text == Contraseña && txtNombreUsuario.Text == Nombre)
            {
                this.Hide();
                Form1 form1 = new Form1();
                form1.FormClosed += (s, args) => this.Close();
                form1.Show();
                
            } else { MessageBox.Show("Usuario o Contraseña incorrectos", "Error en inicio de sesión", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void txtContraseña_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtContraseña.Text == string.Empty || txtNombreUsuario.Text == string.Empty)
                {
                    MessageBox.Show("Debes añadir una contraseña y/o Usuario", "No hay valores", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (txtContraseña.Text == Contraseña && txtNombreUsuario.Text == Nombre)
                {
                    this.Hide();
                    Form1 form1 = new Form1();
                    form1.FormClosed += (s, args) => this.Close();
                    form1.Show();

                }
                else { MessageBox.Show("Usuario o Contraseña incorrectos", "Error en inicio de sesión", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void txtNombreUsuario_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtContraseña.Text == string.Empty || txtNombreUsuario.Text == string.Empty)
                {
                    MessageBox.Show("Debes añadir una contraseña y/o Usuario", "No hay valores", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (txtContraseña.Text == Contraseña && txtNombreUsuario.Text == Nombre)
                {
                    this.Hide();
                    Form1 form1 = new Form1();
                    form1.FormClosed += (s, args) => this.Close();
                    form1.Show();

                }
                else { MessageBox.Show("Usuario o Contraseña incorrectos", "Error en inicio de sesión", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }
    }
}

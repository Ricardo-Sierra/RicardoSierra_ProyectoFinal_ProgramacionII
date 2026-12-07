namespace Proyecto_BD_Videojuegos
{
    partial class Form4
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form4));
            this.lblContraseña = new System.Windows.Forms.Label();
            this.txtNombreUsuario = new System.Windows.Forms.TextBox();
            this.txtContraseña = new System.Windows.Forms.TextBox();
            this.imagenUsuario = new System.Windows.Forms.PictureBox();
            this.nombreUsuario = new System.Windows.Forms.Label();
            this.lblNombreUsuario = new System.Windows.Forms.Label();
            this.btnEditarPerfil = new System.Windows.Forms.Button();
            this.añadirImagen = new System.Windows.Forms.OpenFileDialog();
            this.btnAñadirImagen = new System.Windows.Forms.Button();
            this.btnGuardarCambios = new System.Windows.Forms.Button();
            this.lblContraseñaAnterior = new System.Windows.Forms.Label();
            this.txtContraseñaAnterior = new System.Windows.Forms.TextBox();
            this.cbMostrarContraseña = new System.Windows.Forms.CheckBox();
            this.lblConfirmarContraseña = new System.Windows.Forms.Label();
            this.txtConfirmacionContraseña = new System.Windows.Forms.TextBox();
            this.cbConfirmarContraseña = new System.Windows.Forms.CheckBox();
            this.cbContraseñaAnterior = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.imagenUsuario)).BeginInit();
            this.SuspendLayout();
            // 
            // lblContraseña
            // 
            this.lblContraseña.AutoSize = true;
            this.lblContraseña.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContraseña.Location = new System.Drawing.Point(202, 81);
            this.lblContraseña.Name = "lblContraseña";
            this.lblContraseña.Size = new System.Drawing.Size(91, 20);
            this.lblContraseña.TabIndex = 11;
            this.lblContraseña.Text = "Contraseña";
            this.lblContraseña.Visible = false;
            // 
            // txtNombreUsuario
            // 
            this.txtNombreUsuario.Location = new System.Drawing.Point(205, 48);
            this.txtNombreUsuario.Name = "txtNombreUsuario";
            this.txtNombreUsuario.Size = new System.Drawing.Size(261, 22);
            this.txtNombreUsuario.TabIndex = 10;
            this.txtNombreUsuario.Visible = false;
            // 
            // txtContraseña
            // 
            this.txtContraseña.Location = new System.Drawing.Point(205, 102);
            this.txtContraseña.Name = "txtContraseña";
            this.txtContraseña.Size = new System.Drawing.Size(261, 22);
            this.txtContraseña.TabIndex = 9;
            this.txtContraseña.UseSystemPasswordChar = true;
            this.txtContraseña.Visible = false;
            this.txtContraseña.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtContraseña_KeyDown);
            this.txtContraseña.Leave += new System.EventHandler(this.txtContraseña_Leave);
            // 
            // imagenUsuario
            // 
            this.imagenUsuario.Location = new System.Drawing.Point(50, 19);
            this.imagenUsuario.Name = "imagenUsuario";
            this.imagenUsuario.Size = new System.Drawing.Size(125, 115);
            this.imagenUsuario.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.imagenUsuario.TabIndex = 8;
            this.imagenUsuario.TabStop = false;
            // 
            // nombreUsuario
            // 
            this.nombreUsuario.AutoSize = true;
            this.nombreUsuario.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nombreUsuario.Location = new System.Drawing.Point(202, 27);
            this.nombreUsuario.Name = "nombreUsuario";
            this.nombreUsuario.Size = new System.Drawing.Size(150, 20);
            this.nombreUsuario.TabIndex = 7;
            this.nombreUsuario.Text = "Nombre de usuario";
            this.nombreUsuario.Visible = false;
            // 
            // lblNombreUsuario
            // 
            this.lblNombreUsuario.AutoSize = true;
            this.lblNombreUsuario.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreUsuario.Location = new System.Drawing.Point(200, 63);
            this.lblNombreUsuario.Name = "lblNombreUsuario";
            this.lblNombreUsuario.Size = new System.Drawing.Size(198, 27);
            this.lblNombreUsuario.TabIndex = 12;
            this.lblNombreUsuario.Text = "Nombre de usuario";
            // 
            // btnEditarPerfil
            // 
            this.btnEditarPerfil.Font = new System.Drawing.Font("Microsoft YaHei", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditarPerfil.Location = new System.Drawing.Point(325, 93);
            this.btnEditarPerfil.Name = "btnEditarPerfil";
            this.btnEditarPerfil.Size = new System.Drawing.Size(101, 26);
            this.btnEditarPerfil.TabIndex = 13;
            this.btnEditarPerfil.Text = "Editar Perfil";
            this.btnEditarPerfil.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnEditarPerfil.UseVisualStyleBackColor = true;
            this.btnEditarPerfil.Click += new System.EventHandler(this.btnEditarPerfil_Click);
            // 
            // añadirImagen
            // 
            this.añadirImagen.FileName = "openFileDialog1";
            // 
            // btnAñadirImagen
            // 
            this.btnAñadirImagen.Location = new System.Drawing.Point(57, 140);
            this.btnAñadirImagen.Name = "btnAñadirImagen";
            this.btnAñadirImagen.Size = new System.Drawing.Size(77, 51);
            this.btnAñadirImagen.TabIndex = 32;
            this.btnAñadirImagen.Text = "Añadir Imagen";
            this.btnAñadirImagen.UseVisualStyleBackColor = true;
            this.btnAñadirImagen.Visible = false;
            this.btnAñadirImagen.Click += new System.EventHandler(this.btnAñadirImagen_Click);
            // 
            // btnGuardarCambios
            // 
            this.btnGuardarCambios.Location = new System.Drawing.Point(50, 207);
            this.btnGuardarCambios.Name = "btnGuardarCambios";
            this.btnGuardarCambios.Size = new System.Drawing.Size(98, 46);
            this.btnGuardarCambios.TabIndex = 48;
            this.btnGuardarCambios.Text = "Guardar cambios";
            this.btnGuardarCambios.UseVisualStyleBackColor = true;
            this.btnGuardarCambios.Visible = false;
            this.btnGuardarCambios.Click += new System.EventHandler(this.btnGuardarCambios_Click);
            // 
            // lblContraseñaAnterior
            // 
            this.lblContraseñaAnterior.AutoSize = true;
            this.lblContraseñaAnterior.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContraseñaAnterior.Location = new System.Drawing.Point(204, 230);
            this.lblContraseñaAnterior.Name = "lblContraseñaAnterior";
            this.lblContraseñaAnterior.Size = new System.Drawing.Size(224, 20);
            this.lblContraseñaAnterior.TabIndex = 50;
            this.lblContraseñaAnterior.Text = "Ingresa la contraseña anterior";
            this.lblContraseñaAnterior.Visible = false;
            // 
            // txtContraseñaAnterior
            // 
            this.txtContraseñaAnterior.Location = new System.Drawing.Point(207, 251);
            this.txtContraseñaAnterior.Name = "txtContraseñaAnterior";
            this.txtContraseñaAnterior.Size = new System.Drawing.Size(261, 22);
            this.txtContraseñaAnterior.TabIndex = 49;
            this.txtContraseñaAnterior.UseSystemPasswordChar = true;
            this.txtContraseñaAnterior.Visible = false;
            // 
            // cbMostrarContraseña
            // 
            this.cbMostrarContraseña.AutoSize = true;
            this.cbMostrarContraseña.Location = new System.Drawing.Point(354, 130);
            this.cbMostrarContraseña.Name = "cbMostrarContraseña";
            this.cbMostrarContraseña.Size = new System.Drawing.Size(144, 20);
            this.cbMostrarContraseña.TabIndex = 51;
            this.cbMostrarContraseña.Text = "Mostrar contraseña";
            this.cbMostrarContraseña.UseVisualStyleBackColor = true;
            this.cbMostrarContraseña.Visible = false;
            this.cbMostrarContraseña.CheckedChanged += new System.EventHandler(this.cbMostrarContraseña_CheckedChanged);
            // 
            // lblConfirmarContraseña
            // 
            this.lblConfirmarContraseña.AutoSize = true;
            this.lblConfirmarContraseña.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmarContraseña.Location = new System.Drawing.Point(204, 157);
            this.lblConfirmarContraseña.Name = "lblConfirmarContraseña";
            this.lblConfirmarContraseña.Size = new System.Drawing.Size(175, 20);
            this.lblConfirmarContraseña.TabIndex = 53;
            this.lblConfirmarContraseña.Text = "Confirma la contraseña";
            this.lblConfirmarContraseña.Visible = false;
            // 
            // txtConfirmacionContraseña
            // 
            this.txtConfirmacionContraseña.Location = new System.Drawing.Point(207, 178);
            this.txtConfirmacionContraseña.Name = "txtConfirmacionContraseña";
            this.txtConfirmacionContraseña.Size = new System.Drawing.Size(261, 22);
            this.txtConfirmacionContraseña.TabIndex = 52;
            this.txtConfirmacionContraseña.UseSystemPasswordChar = true;
            this.txtConfirmacionContraseña.Visible = false;
            // 
            // cbConfirmarContraseña
            // 
            this.cbConfirmarContraseña.AutoSize = true;
            this.cbConfirmarContraseña.Location = new System.Drawing.Point(354, 203);
            this.cbConfirmarContraseña.Name = "cbConfirmarContraseña";
            this.cbConfirmarContraseña.Size = new System.Drawing.Size(144, 20);
            this.cbConfirmarContraseña.TabIndex = 54;
            this.cbConfirmarContraseña.Text = "Mostrar contraseña";
            this.cbConfirmarContraseña.UseVisualStyleBackColor = true;
            this.cbConfirmarContraseña.Visible = false;
            this.cbConfirmarContraseña.CheckedChanged += new System.EventHandler(this.cbConfirmarContraseña_CheckedChanged);
            // 
            // cbContraseñaAnterior
            // 
            this.cbContraseñaAnterior.AutoSize = true;
            this.cbContraseñaAnterior.Location = new System.Drawing.Point(354, 278);
            this.cbContraseñaAnterior.Name = "cbContraseñaAnterior";
            this.cbContraseñaAnterior.Size = new System.Drawing.Size(144, 20);
            this.cbContraseñaAnterior.TabIndex = 55;
            this.cbContraseñaAnterior.Text = "Mostrar contraseña";
            this.cbContraseñaAnterior.UseVisualStyleBackColor = true;
            this.cbContraseñaAnterior.Visible = false;
            this.cbContraseñaAnterior.CheckedChanged += new System.EventHandler(this.cbContraseñaAnterior_CheckedChanged);
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(510, 338);
            this.Controls.Add(this.cbContraseñaAnterior);
            this.Controls.Add(this.cbConfirmarContraseña);
            this.Controls.Add(this.lblConfirmarContraseña);
            this.Controls.Add(this.txtConfirmacionContraseña);
            this.Controls.Add(this.cbMostrarContraseña);
            this.Controls.Add(this.lblContraseñaAnterior);
            this.Controls.Add(this.txtContraseñaAnterior);
            this.Controls.Add(this.btnGuardarCambios);
            this.Controls.Add(this.btnAñadirImagen);
            this.Controls.Add(this.btnEditarPerfil);
            this.Controls.Add(this.lblNombreUsuario);
            this.Controls.Add(this.lblContraseña);
            this.Controls.Add(this.txtNombreUsuario);
            this.Controls.Add(this.txtContraseña);
            this.Controls.Add(this.imagenUsuario);
            this.Controls.Add(this.nombreUsuario);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Form4";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Perfil";
            this.Load += new System.EventHandler(this.Form4_Load);
            ((System.ComponentModel.ISupportInitialize)(this.imagenUsuario)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblContraseña;
        private System.Windows.Forms.TextBox txtNombreUsuario;
        private System.Windows.Forms.TextBox txtContraseña;
        private System.Windows.Forms.PictureBox imagenUsuario;
        private System.Windows.Forms.Label nombreUsuario;
        private System.Windows.Forms.Label lblNombreUsuario;
        private System.Windows.Forms.Button btnEditarPerfil;
        private System.Windows.Forms.OpenFileDialog añadirImagen;
        private System.Windows.Forms.Button btnAñadirImagen;
        private System.Windows.Forms.Button btnGuardarCambios;
        private System.Windows.Forms.Label lblContraseñaAnterior;
        private System.Windows.Forms.TextBox txtContraseñaAnterior;
        private System.Windows.Forms.CheckBox cbMostrarContraseña;
        private System.Windows.Forms.Label lblConfirmarContraseña;
        private System.Windows.Forms.TextBox txtConfirmacionContraseña;
        private System.Windows.Forms.CheckBox cbConfirmarContraseña;
        private System.Windows.Forms.CheckBox cbContraseñaAnterior;
    }
}
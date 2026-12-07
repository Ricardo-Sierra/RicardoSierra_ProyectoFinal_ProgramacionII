namespace Proyecto_BD_Videojuegos
{
    partial class UserControl3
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
            this.fechaJuego = new System.Windows.Forms.MaskedTextBox();
            this.numHoras = new System.Windows.Forms.NumericUpDown();
            this.numCalificaciones = new System.Windows.Forms.NumericUpDown();
            this.lblCalificacion = new System.Windows.Forms.Label();
            this.btnModificarJuego = new System.Windows.Forms.Button();
            this.txtIngresarNombre = new System.Windows.Forms.TextBox();
            this.listPublishers = new System.Windows.Forms.CheckedListBox();
            this.listGenero = new System.Windows.Forms.CheckedListBox();
            this.listDesarrolladores = new System.Windows.Forms.CheckedListBox();
            this.btnAñadirImagen = new System.Windows.Forms.Button();
            this.lblHoras = new System.Windows.Forms.Label();
            this.lblGenero = new System.Windows.Forms.Label();
            this.lblDesarrolladores = new System.Windows.Forms.Label();
            this.lblPublishers = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.nombreJuego = new System.Windows.Forms.Label();
            this.imagenAñadir = new System.Windows.Forms.PictureBox();
            this.lblNombreJuego = new System.Windows.Forms.Label();
            this.maskedTextBox1 = new System.Windows.Forms.MaskedTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnGuardarCambios = new System.Windows.Forms.Button();
            this.añadirImagen = new System.Windows.Forms.OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.numHoras)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCalificaciones)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imagenAñadir)).BeginInit();
            this.SuspendLayout();
            // 
            // fechaJuego
            // 
            this.fechaJuego.Location = new System.Drawing.Point(280, 84);
            this.fechaJuego.Mask = "0000-00-00";
            this.fechaJuego.Name = "fechaJuego";
            this.fechaJuego.ReadOnly = true;
            this.fechaJuego.Size = new System.Drawing.Size(100, 22);
            this.fechaJuego.TabIndex = 40;
            // 
            // numHoras
            // 
            this.numHoras.Location = new System.Drawing.Point(556, 311);
            this.numHoras.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numHoras.Name = "numHoras";
            this.numHoras.ReadOnly = true;
            this.numHoras.Size = new System.Drawing.Size(120, 22);
            this.numHoras.TabIndex = 39;
            this.numHoras.Visible = false;
            // 
            // numCalificaciones
            // 
            this.numCalificaciones.Location = new System.Drawing.Point(556, 365);
            this.numCalificaciones.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numCalificaciones.Name = "numCalificaciones";
            this.numCalificaciones.ReadOnly = true;
            this.numCalificaciones.Size = new System.Drawing.Size(120, 22);
            this.numCalificaciones.TabIndex = 38;
            this.numCalificaciones.Visible = false;
            // 
            // lblCalificacion
            // 
            this.lblCalificacion.AutoSize = true;
            this.lblCalificacion.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCalificacion.Location = new System.Drawing.Point(501, 269);
            this.lblCalificacion.Name = "lblCalificacion";
            this.lblCalificacion.Size = new System.Drawing.Size(162, 20);
            this.lblCalificacion.TabIndex = 37;
            this.lblCalificacion.Text = "Calificación personal:";
            // 
            // btnModificarJuego
            // 
            this.btnModificarJuego.Location = new System.Drawing.Point(84, 315);
            this.btnModificarJuego.Name = "btnModificarJuego";
            this.btnModificarJuego.Size = new System.Drawing.Size(98, 46);
            this.btnModificarJuego.TabIndex = 36;
            this.btnModificarJuego.Text = "Modificar Juego";
            this.btnModificarJuego.UseVisualStyleBackColor = true;
            this.btnModificarJuego.Click += new System.EventHandler(this.btnModificarJuego_Click);
            // 
            // txtIngresarNombre
            // 
            this.txtIngresarNombre.Location = new System.Drawing.Point(469, 21);
            this.txtIngresarNombre.Name = "txtIngresarNombre";
            this.txtIngresarNombre.Size = new System.Drawing.Size(265, 22);
            this.txtIngresarNombre.TabIndex = 35;
            this.txtIngresarNombre.Visible = false;
            // 
            // listPublishers
            // 
            this.listPublishers.FormattingEnabled = true;
            this.listPublishers.Location = new System.Drawing.Point(246, 140);
            this.listPublishers.Name = "listPublishers";
            this.listPublishers.Size = new System.Drawing.Size(199, 55);
            this.listPublishers.TabIndex = 34;
            this.listPublishers.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.listPublishers_ItemCheck);
            this.listPublishers.SelectedIndexChanged += new System.EventHandler(this.listPublishers_SelectedIndexChanged);
            // 
            // listGenero
            // 
            this.listGenero.FormattingEnabled = true;
            this.listGenero.Location = new System.Drawing.Point(543, 111);
            this.listGenero.Name = "listGenero";
            this.listGenero.Size = new System.Drawing.Size(171, 55);
            this.listGenero.TabIndex = 33;
            this.listGenero.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.listGenero_ItemCheck);
            // 
            // listDesarrolladores
            // 
            this.listDesarrolladores.FormattingEnabled = true;
            this.listDesarrolladores.Location = new System.Drawing.Point(249, 297);
            this.listDesarrolladores.Name = "listDesarrolladores";
            this.listDesarrolladores.Size = new System.Drawing.Size(196, 55);
            this.listDesarrolladores.TabIndex = 32;
            this.listDesarrolladores.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.listDesarrolladores_ItemCheck);
            // 
            // btnAñadirImagen
            // 
            this.btnAñadirImagen.Location = new System.Drawing.Point(97, 226);
            this.btnAñadirImagen.Name = "btnAñadirImagen";
            this.btnAñadirImagen.Size = new System.Drawing.Size(75, 51);
            this.btnAñadirImagen.TabIndex = 31;
            this.btnAñadirImagen.Text = "Añadir Imagen";
            this.btnAñadirImagen.UseVisualStyleBackColor = true;
            this.btnAñadirImagen.Visible = false;
            this.btnAñadirImagen.Click += new System.EventHandler(this.btnAñadirImagen_Click);
            // 
            // lblHoras
            // 
            this.lblHoras.AutoSize = true;
            this.lblHoras.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHoras.Location = new System.Drawing.Point(529, 217);
            this.lblHoras.Name = "lblHoras";
            this.lblHoras.Size = new System.Drawing.Size(127, 20);
            this.lblHoras.TabIndex = 30;
            this.lblHoras.Text = "Horas de Juego:";
            // 
            // lblGenero
            // 
            this.lblGenero.AutoSize = true;
            this.lblGenero.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGenero.Location = new System.Drawing.Point(539, 89);
            this.lblGenero.Name = "lblGenero";
            this.lblGenero.Size = new System.Drawing.Size(63, 20);
            this.lblGenero.TabIndex = 29;
            this.lblGenero.Text = "Género";
            // 
            // lblDesarrolladores
            // 
            this.lblDesarrolladores.AutoSize = true;
            this.lblDesarrolladores.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDesarrolladores.Location = new System.Drawing.Point(245, 269);
            this.lblDesarrolladores.Name = "lblDesarrolladores";
            this.lblDesarrolladores.Size = new System.Drawing.Size(124, 20);
            this.lblDesarrolladores.TabIndex = 28;
            this.lblDesarrolladores.Text = "Desarrolladores";
            // 
            // lblPublishers
            // 
            this.lblPublishers.AutoSize = true;
            this.lblPublishers.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPublishers.Location = new System.Drawing.Point(245, 117);
            this.lblPublishers.Name = "lblPublishers";
            this.lblPublishers.Size = new System.Drawing.Size(83, 20);
            this.lblPublishers.TabIndex = 27;
            this.lblPublishers.Text = "Publishers";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha.Location = new System.Drawing.Point(236, 61);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(304, 20);
            this.lblFecha.TabIndex = 26;
            this.lblFecha.Text = "Fecha que iniciaste a jugar (YYY-MM-DD)";
            // 
            // nombreJuego
            // 
            this.nombreJuego.AutoSize = true;
            this.nombreJuego.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nombreJuego.Location = new System.Drawing.Point(302, 24);
            this.nombreJuego.Name = "nombreJuego";
            this.nombreJuego.Size = new System.Drawing.Size(143, 20);
            this.nombreJuego.TabIndex = 25;
            this.nombreJuego.Text = "Nombre del juego";
            this.nombreJuego.Visible = false;
            // 
            // imagenAñadir
            // 
            this.imagenAñadir.Location = new System.Drawing.Point(58, 21);
            this.imagenAñadir.Name = "imagenAñadir";
            this.imagenAñadir.Size = new System.Drawing.Size(172, 199);
            this.imagenAñadir.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.imagenAñadir.TabIndex = 24;
            this.imagenAñadir.TabStop = false;
            // 
            // lblNombreJuego
            // 
            this.lblNombreJuego.Font = new System.Drawing.Font("Bernard MT Condensed", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreJuego.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblNombreJuego.Location = new System.Drawing.Point(236, 1);
            this.lblNombreJuego.Name = "lblNombreJuego";
            this.lblNombreJuego.Size = new System.Drawing.Size(603, 60);
            this.lblNombreJuego.TabIndex = 42;
            this.lblNombreJuego.Text = "Nombre del juego";
            this.lblNombreJuego.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // maskedTextBox1
            // 
            this.maskedTextBox1.Location = new System.Drawing.Point(412, 89);
            this.maskedTextBox1.Mask = "00-00-0000";
            this.maskedTextBox1.Name = "maskedTextBox1";
            this.maskedTextBox1.ReadOnly = true;
            this.maskedTextBox1.Size = new System.Drawing.Size(100, 22);
            this.maskedTextBox1.TabIndex = 43;
            this.maskedTextBox1.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(670, 218);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 20);
            this.label2.TabIndex = 44;
            this.label2.Text = "label2";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(670, 269);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 20);
            this.label3.TabIndex = 45;
            this.label3.Text = "label3";
            // 
            // btnGuardarCambios
            // 
            this.btnGuardarCambios.Location = new System.Drawing.Point(84, 315);
            this.btnGuardarCambios.Name = "btnGuardarCambios";
            this.btnGuardarCambios.Size = new System.Drawing.Size(98, 46);
            this.btnGuardarCambios.TabIndex = 47;
            this.btnGuardarCambios.Text = "Guardar cambios";
            this.btnGuardarCambios.UseVisualStyleBackColor = true;
            this.btnGuardarCambios.Visible = false;
            this.btnGuardarCambios.Click += new System.EventHandler(this.btnGuardarCambios_Click);
            // 
            // añadirImagen
            // 
            this.añadirImagen.FileName = "openFileDialog1";
            // 
            // UserControl3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.Controls.Add(this.btnGuardarCambios);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.maskedTextBox1);
            this.Controls.Add(this.lblNombreJuego);
            this.Controls.Add(this.fechaJuego);
            this.Controls.Add(this.numHoras);
            this.Controls.Add(this.numCalificaciones);
            this.Controls.Add(this.lblCalificacion);
            this.Controls.Add(this.btnModificarJuego);
            this.Controls.Add(this.txtIngresarNombre);
            this.Controls.Add(this.listPublishers);
            this.Controls.Add(this.listGenero);
            this.Controls.Add(this.listDesarrolladores);
            this.Controls.Add(this.btnAñadirImagen);
            this.Controls.Add(this.lblHoras);
            this.Controls.Add(this.lblGenero);
            this.Controls.Add(this.lblDesarrolladores);
            this.Controls.Add(this.lblPublishers);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.nombreJuego);
            this.Controls.Add(this.imagenAñadir);
            this.Name = "UserControl3";
            this.Size = new System.Drawing.Size(842, 472);
            this.Load += new System.EventHandler(this.UserControl3_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numHoras)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCalificaciones)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imagenAñadir)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MaskedTextBox fechaJuego;
        private System.Windows.Forms.NumericUpDown numHoras;
        private System.Windows.Forms.NumericUpDown numCalificaciones;
        private System.Windows.Forms.Label lblCalificacion;
        private System.Windows.Forms.Button btnModificarJuego;
        private System.Windows.Forms.TextBox txtIngresarNombre;
        private System.Windows.Forms.CheckedListBox listPublishers;
        private System.Windows.Forms.CheckedListBox listGenero;
        private System.Windows.Forms.CheckedListBox listDesarrolladores;
        private System.Windows.Forms.Button btnAñadirImagen;
        private System.Windows.Forms.Label lblHoras;
        private System.Windows.Forms.Label lblGenero;
        private System.Windows.Forms.Label lblDesarrolladores;
        private System.Windows.Forms.Label lblPublishers;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label nombreJuego;
        private System.Windows.Forms.PictureBox imagenAñadir;
        private System.Windows.Forms.Label lblNombreJuego;
        private System.Windows.Forms.MaskedTextBox maskedTextBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnGuardarCambios;
        private System.Windows.Forms.OpenFileDialog añadirImagen;
    }
}

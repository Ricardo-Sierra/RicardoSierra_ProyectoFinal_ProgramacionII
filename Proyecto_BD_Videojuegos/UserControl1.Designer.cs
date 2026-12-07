namespace Proyecto_BD_Videojuegos
{
    partial class pantallaVer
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
            this.imagenAñadir = new System.Windows.Forms.PictureBox();
            this.nombreJuego = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblPublishers = new System.Windows.Forms.Label();
            this.lblDesarrolladores = new System.Windows.Forms.Label();
            this.lblGenero = new System.Windows.Forms.Label();
            this.lblHoras = new System.Windows.Forms.Label();
            this.btnAñadirImagen = new System.Windows.Forms.Button();
            this.añadirImagen = new System.Windows.Forms.OpenFileDialog();
            this.listDesarrolladores = new System.Windows.Forms.CheckedListBox();
            this.listGenero = new System.Windows.Forms.CheckedListBox();
            this.listPublishers = new System.Windows.Forms.CheckedListBox();
            this.txtIngresarNombre = new System.Windows.Forms.TextBox();
            this.añadirJuego = new System.Windows.Forms.Button();
            this.lblCalificacion = new System.Windows.Forms.Label();
            this.numCalificaciones = new System.Windows.Forms.NumericUpDown();
            this.numHoras = new System.Windows.Forms.NumericUpDown();
            this.fechaJuego = new System.Windows.Forms.MaskedTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.imagenAñadir)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCalificaciones)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHoras)).BeginInit();
            this.SuspendLayout();
            // 
            // imagenAñadir
            // 
            this.imagenAñadir.Location = new System.Drawing.Point(16, 30);
            this.imagenAñadir.Name = "imagenAñadir";
            this.imagenAñadir.Size = new System.Drawing.Size(172, 199);
            this.imagenAñadir.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.imagenAñadir.TabIndex = 0;
            this.imagenAñadir.TabStop = false;
            this.imagenAñadir.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // nombreJuego
            // 
            this.nombreJuego.AutoSize = true;
            this.nombreJuego.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nombreJuego.Location = new System.Drawing.Point(218, 27);
            this.nombreJuego.Name = "nombreJuego";
            this.nombreJuego.Size = new System.Drawing.Size(213, 20);
            this.nombreJuego.TabIndex = 1;
            this.nombreJuego.Text = "Escribe el nombre del juego";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha.Location = new System.Drawing.Point(194, 70);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(313, 20);
            this.lblFecha.TabIndex = 2;
            this.lblFecha.Text = "Fecha que iniciaste a jugar (YYYY-MM-DD)";
            // 
            // lblPublishers
            // 
            this.lblPublishers.AutoSize = true;
            this.lblPublishers.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPublishers.Location = new System.Drawing.Point(228, 127);
            this.lblPublishers.Name = "lblPublishers";
            this.lblPublishers.Size = new System.Drawing.Size(83, 20);
            this.lblPublishers.TabIndex = 4;
            this.lblPublishers.Text = "Publishers";
            // 
            // lblDesarrolladores
            // 
            this.lblDesarrolladores.AutoSize = true;
            this.lblDesarrolladores.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDesarrolladores.Location = new System.Drawing.Point(219, 282);
            this.lblDesarrolladores.Name = "lblDesarrolladores";
            this.lblDesarrolladores.Size = new System.Drawing.Size(124, 20);
            this.lblDesarrolladores.TabIndex = 5;
            this.lblDesarrolladores.Text = "Desarrolladores";
            // 
            // lblGenero
            // 
            this.lblGenero.AutoSize = true;
            this.lblGenero.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGenero.Location = new System.Drawing.Point(520, 98);
            this.lblGenero.Name = "lblGenero";
            this.lblGenero.Size = new System.Drawing.Size(63, 20);
            this.lblGenero.TabIndex = 8;
            this.lblGenero.Text = "Género";
            // 
            // lblHoras
            // 
            this.lblHoras.AutoSize = true;
            this.lblHoras.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHoras.Location = new System.Drawing.Point(511, 306);
            this.lblHoras.Name = "lblHoras";
            this.lblHoras.Size = new System.Drawing.Size(123, 20);
            this.lblHoras.TabIndex = 10;
            this.lblHoras.Text = "Horas de Juego";
            // 
            // btnAñadirImagen
            // 
            this.btnAñadirImagen.BackColor = System.Drawing.Color.White;
            this.btnAñadirImagen.Location = new System.Drawing.Point(55, 235);
            this.btnAñadirImagen.Name = "btnAñadirImagen";
            this.btnAñadirImagen.Size = new System.Drawing.Size(75, 51);
            this.btnAñadirImagen.TabIndex = 12;
            this.btnAñadirImagen.Text = "Añadir Imagen";
            this.btnAñadirImagen.UseVisualStyleBackColor = false;
            this.btnAñadirImagen.Click += new System.EventHandler(this.btnAñadirImagen_Click);
            // 
            // añadirImagen
            // 
            this.añadirImagen.FileName = "openFileDialog1";
            this.añadirImagen.Filter = "Archivos de imagen|*.png;";
            this.añadirImagen.Title = "Selecciona una imagen";
            // 
            // listDesarrolladores
            // 
            this.listDesarrolladores.FormattingEnabled = true;
            this.listDesarrolladores.Location = new System.Drawing.Point(206, 306);
            this.listDesarrolladores.Name = "listDesarrolladores";
            this.listDesarrolladores.Size = new System.Drawing.Size(263, 157);
            this.listDesarrolladores.TabIndex = 14;
            this.listDesarrolladores.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.listDesarrolladores_ItemCheck);
            // 
            // listGenero
            // 
            this.listGenero.FormattingEnabled = true;
            this.listGenero.Location = new System.Drawing.Point(501, 120);
            this.listGenero.Name = "listGenero";
            this.listGenero.Size = new System.Drawing.Size(242, 174);
            this.listGenero.TabIndex = 15;
            this.listGenero.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.listGenero_ItemCheck);
            // 
            // listPublishers
            // 
            this.listPublishers.FormattingEnabled = true;
            this.listPublishers.Location = new System.Drawing.Point(204, 149);
            this.listPublishers.Name = "listPublishers";
            this.listPublishers.Size = new System.Drawing.Size(265, 123);
            this.listPublishers.TabIndex = 16;
            this.listPublishers.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.listPublishers_ItemCheck);
            // 
            // txtIngresarNombre
            // 
            this.txtIngresarNombre.Location = new System.Drawing.Point(453, 27);
            this.txtIngresarNombre.Name = "txtIngresarNombre";
            this.txtIngresarNombre.Size = new System.Drawing.Size(265, 22);
            this.txtIngresarNombre.TabIndex = 17;
            // 
            // añadirJuego
            // 
            this.añadirJuego.BackColor = System.Drawing.Color.White;
            this.añadirJuego.Location = new System.Drawing.Point(55, 324);
            this.añadirJuego.Name = "añadirJuego";
            this.añadirJuego.Size = new System.Drawing.Size(75, 46);
            this.añadirJuego.TabIndex = 18;
            this.añadirJuego.Text = "Añadir Juego";
            this.añadirJuego.UseVisualStyleBackColor = false;
            this.añadirJuego.Click += new System.EventHandler(this.añadirJuego_Click);
            // 
            // lblCalificacion
            // 
            this.lblCalificacion.AutoSize = true;
            this.lblCalificacion.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCalificacion.Location = new System.Drawing.Point(508, 354);
            this.lblCalificacion.Name = "lblCalificacion";
            this.lblCalificacion.Size = new System.Drawing.Size(158, 20);
            this.lblCalificacion.TabIndex = 19;
            this.lblCalificacion.Text = "Calificación personal";
            // 
            // numCalificaciones
            // 
            this.numCalificaciones.Location = new System.Drawing.Point(514, 376);
            this.numCalificaciones.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numCalificaciones.Name = "numCalificaciones";
            this.numCalificaciones.Size = new System.Drawing.Size(120, 22);
            this.numCalificaciones.TabIndex = 20;
            // 
            // numHoras
            // 
            this.numHoras.Location = new System.Drawing.Point(514, 329);
            this.numHoras.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numHoras.Name = "numHoras";
            this.numHoras.Size = new System.Drawing.Size(120, 22);
            this.numHoras.TabIndex = 21;
            // 
            // fechaJuego
            // 
            this.fechaJuego.Location = new System.Drawing.Point(224, 93);
            this.fechaJuego.Mask = "0000-00-00";
            this.fechaJuego.Name = "fechaJuego";
            this.fechaJuego.Size = new System.Drawing.Size(100, 22);
            this.fechaJuego.TabIndex = 22;
            // 
            // pantallaVer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.Controls.Add(this.fechaJuego);
            this.Controls.Add(this.numHoras);
            this.Controls.Add(this.numCalificaciones);
            this.Controls.Add(this.lblCalificacion);
            this.Controls.Add(this.añadirJuego);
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
            this.Name = "pantallaVer";
            this.Size = new System.Drawing.Size(813, 489);
            this.Load += new System.EventHandler(this.pantallaVer_Load);
            ((System.ComponentModel.ISupportInitialize)(this.imagenAñadir)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCalificaciones)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHoras)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox imagenAñadir;
        private System.Windows.Forms.Label nombreJuego;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblPublishers;
        private System.Windows.Forms.Label lblDesarrolladores;
        private System.Windows.Forms.Label lblGenero;
        private System.Windows.Forms.Label lblHoras;
        private System.Windows.Forms.Button btnAñadirImagen;
        private System.Windows.Forms.OpenFileDialog añadirImagen;
        private System.Windows.Forms.CheckedListBox listDesarrolladores;
        private System.Windows.Forms.CheckedListBox listGenero;
        private System.Windows.Forms.CheckedListBox listPublishers;
        private System.Windows.Forms.TextBox txtIngresarNombre;
        private System.Windows.Forms.Button añadirJuego;
        private System.Windows.Forms.Label lblCalificacion;
        private System.Windows.Forms.NumericUpDown numCalificaciones;
        private System.Windows.Forms.NumericUpDown numHoras;
        private System.Windows.Forms.MaskedTextBox fechaJuego;
    }
}

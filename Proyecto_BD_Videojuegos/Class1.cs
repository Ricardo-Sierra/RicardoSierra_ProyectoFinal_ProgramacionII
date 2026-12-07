using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;

namespace Proyecto_BD_Videojuegos
{
    public class ItemCombo //Se crea una lista llamada item combo para que pueda guardar el Id y el Nombre
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
    /*public class DatosJuego
    { 
        public int Id { get; set; }
        public string NombreJuego { get; set; }
        public string Fecha { get; set; }
        public int Horas { get; set; }
        public int Calificacion { get; set; }
        public string Imagen {  get; set; }
    }*/
    public class Categorias
    {
        static string conexionstring = "Server = LAPTOP-TMQJJ5OI\\SQLEXPRESS; database = Videojuegos; integrated security = true;";
        SqlConnection conexion = new SqlConnection(conexionstring);

        //Método para cargar combos (Método que ya no se usa)

        public DataTable CargarCombo(string nombre)
        {
            string query = "EXEC SP_CARGARCMB" + nombre;
            SqlCommand cmd = new SqlCommand(query, conexion);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable  dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        public List<ItemCombo> CargarLista(string nombre) 
        {
            List<ItemCombo> listaDatos = new List<ItemCombo>();
            listaDatos.Clear();
            string query = "EXEC sp_CargarLista" + nombre;
            

           SqlCommand cmd = new SqlCommand(query, conexion);

            try
            {
                conexion.Open();
                SqlDataReader lector = cmd.ExecuteReader();
                while (lector.Read())
                {
                    listaDatos.Add(new ItemCombo()
                    {
                        Id = Convert.ToInt32(lector[$"id{nombre}"]),
                        Nombre = lector["Nombre"].ToString()
                    });
                    
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la base de datos: " + ex.Message);
            }
            conexion.Close();
            return listaDatos;
        }
        public void AñadirJuego(string nombre,string fecha,int horas, int calificacion, string imagen)
        {
            try
            {
                string query = "INSERT INTO Juegos(Nombre,FechaLanzamiento,HorasJuego,Calificacion,Imagen)\r\nVALUES(@Nombre,@FechaLanzamiento,@HorasJuego,@Calificacion,@Imagen);";
                SqlCommand comando = new SqlCommand(query,conexion);
                comando.Parameters.AddWithValue("@Nombre",nombre);
                comando.Parameters.AddWithValue("@FechaLanzamiento",fecha);
                comando.Parameters.AddWithValue("@HorasJuego", horas);
                comando.Parameters.AddWithValue("@Calificacion", calificacion);
                comando.Parameters.AddWithValue("@Imagen", imagen);

            
                conexion.Open();
                int filasAfectadas = comando.ExecuteNonQuery();
               MessageBox.Show($"Se insertó correctamente. Filas afectadas: {filasAfectadas}");
            }
            catch
            {
                MessageBox.Show($"No se ha podido añadir datos","Error para añadir datos",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            conexion.Close();
        }
        public int ConseguirIdJuego(string nombre)
        {
            int id = -1;
            string query = $"EXEC sp_BuscarIdJuego '{nombre}'";
            SqlCommand comando = new SqlCommand( query,conexion);

            try
            {
                conexion.Open();
                id = Convert.ToInt32(comando.ExecuteScalar());
            }
            catch
            {
                MessageBox.Show($"No se pudieron buscar datos", "Error para buscar datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            conexion.Close();
            return id;
        }
        
        public DataTable MostrarJuego(string nombre)
        {
            DataTable dt = new DataTable();
            string query = $"SELECT * FROM Juegos WHERE Nombre = @Nombre";
            SqlCommand comando = new SqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@Nombre", nombre);
            SqlDataAdapter adaptador = new SqlDataAdapter(comando);
            adaptador.Fill(dt);
            conexion.Close();
            return dt;

        }
        public DataTable MostrarRelaciones(int id,string nombreRelacion)
        {
            DataTable dt = new DataTable();
            string query = $"EXEC sp_MostrarRelaciones{nombreRelacion} {id}";
            SqlCommand comando = new SqlCommand( query, conexion);
            try
            {
                conexion.Open();
                SqlDataAdapter adapter = new SqlDataAdapter( comando);
                adapter.Fill(dt);

            }
            catch
            {
                MessageBox.Show($"No se pudieron buscar datos", "Error para buscar datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            conexion.Close();
            return dt;
        }

        public DataTable ObtenerIdRelaciones(int id, string nombreRelacion)
        {
            DataTable dt = new DataTable();
            string query = $"SELECT * FROM Juegos{nombreRelacion} WHERE idJuegos = @pIdJuegos";
            SqlCommand comando = new SqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@pIdJuegos", id);
            try
            {
                conexion.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(comando);
                adapter.Fill(dt);
            }
            catch {MessageBox.Show($"Error para buscar relaciones", "Error para buscar datos", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            conexion.Close();
            return dt;
        }

        public void ActualizarJuego(int id,string nombre, string fecha,int calificacion, string imagen, int horas)
        {
            string query = $"UPDATE Juegos\r\nSet Nombre = @Nombre,\r\n\tFechaLanzamiento = @FechaLanzamiento,\r\n\tCalificacion = @Calificacion,\r\n\tImagen = @Imagen,\r\n\tHorasJuego = @HorasJuego\r\nWHERE idJuegos = @idJuegos";
            SqlCommand comando = new SqlCommand(query , conexion);
            comando.Parameters.AddWithValue("@Nombre", nombre);
            comando.Parameters.AddWithValue("@FechaLanzamiento", fecha);
            comando.Parameters.AddWithValue("@Calificacion", calificacion);
            comando.Parameters.AddWithValue("@Imagen", imagen);
            comando.Parameters.AddWithValue("@HorasJuego", horas);
            comando.Parameters.AddWithValue("@idJuegos", id);
            try
            {
                conexion.Open();
                comando.ExecuteNonQuery();
                MessageBox.Show("Se actualizaron los datos correctamente.","Actualización de datos");
            }
            catch
            {
                MessageBox.Show($"No se pudo modificar los datos", "Error para modificar datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            conexion.Close();
        }
        public void ModificarRelaciones(string nombre, int idJuego, int idRelacion)
        {
            string query = $"EXEC sp_ModificarRelaciones{nombre} @pidJuegos,@pidRelacion";
            SqlCommand comando = new SqlCommand(query, conexion);
            comando.Parameters.AddWithValue("@pidJuegos", idJuego);
            comando.Parameters.AddWithValue("pidRelacion", idRelacion);
            try
            {
                conexion.Open();
                comando.ExecuteNonQuery();
            }
            catch { } //MessageBox.Show($"Error de SQL: {ex.Message}", "Error para modificar datos", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            conexion.Close();
        }
        public void EliminarRelacion(string nombre, int idRelacion, int idJuegos)
        {
            string query = $"DELETE FROM Juegos{nombre} WHERE id{nombre} = @pidRelacion AND idJuegos = @pidJuegos";
            SqlCommand comando = new SqlCommand( query, conexion);
            comando.Parameters.AddWithValue("@pidRelacion", idRelacion);
            comando.Parameters.AddWithValue("@pidJuegos", idJuegos);
            try
            {
                conexion.Open();
                comando.ExecuteNonQuery();
            }
            catch { }//MessageBox.Show($"Error de SQL: {ex.Message}", "Error para modificar datos", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            conexion.Close();
        }
        public void EliminarRelaciones(string nombre, int id)
        {
            string query = $"SELECT * FROM Juegos{nombre}\r\nDELETE FROM Juegos{nombre}\r\nWHERE idJuegos = {id}";
            SqlCommand comando = new SqlCommand( query, conexion);
            try
            {
                conexion.Open();
                comando.ExecuteNonQuery();
            }
            catch
            {
                //MessageBox.Show($"Error de SQL: {ex.Message}", "Error para borrar datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            conexion.Close();

        }
        public bool EliminarJuego(int id, string nombre)
        {
            bool encontrado = false;
            string query = $"DELETE FROM Juegos\nWHERE idJuegos = '{id}';";
            SqlCommand comando = new SqlCommand(query,conexion);

            try
            {
                conexion.Open();
                int filasAfectadas = comando.ExecuteNonQuery();
                if (filasAfectadas <= 0) { MessageBox.Show($"No se ha encontrado el juego", "Error para borrar datos", MessageBoxButtons.OK, MessageBoxIcon.Information); }
                else
                {
                    MessageBox.Show($"Se borró correctamente el juego {nombre}.", "Se ha borrado el juego", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    encontrado = true;
                }
            }
            catch
            {
                MessageBox.Show($"No se pudo borrar el juego","Error para borrar datos",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            conexion.Close();
            return encontrado;
        }
        public DataTable IniciarUsuario()
        {
           DataTable dt = new DataTable();
            string query = "SELECT * FROM Usuarios WHERE idUsuarios = @idUsuarios";
            SqlCommand comando = new SqlCommand(query,conexion);
            comando.Parameters.AddWithValue("@idUsuarios", 1);
            try
            {
                conexion.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(comando);
                adapter.Fill(dt);
            }
            catch { MessageBox.Show($"No se encontraron usuarios", "Error para buscar Usuarios", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            conexion.Close();
            return dt;
        }
        public void ModificarUsuario (string nombreNuevo,string contraseña, string imagenUsuario)
        {
            string query = "UPDATE Usuarios \r\nSet Nombre = @NombreNuevo, Contraseña = @Contraseña, imagenUsuario = @imagenUsuario WHERE idUsuarios = @idUsuarios";
            SqlCommand comando = new SqlCommand( query,conexion);
            comando.Parameters.AddWithValue("@NombreNuevo", nombreNuevo);
            comando.Parameters.AddWithValue("@Contraseña",contraseña);
            comando.Parameters.AddWithValue("@imagenUsuario", imagenUsuario);
            comando.Parameters.AddWithValue("@idUsuarios",1);
            try
            {
                conexion.Open();
                comando.ExecuteNonQuery();
                MessageBox.Show("Se actualizaron los datos de usuario correctamente.", "Actualización de datos de usuario");
            } catch { MessageBox.Show($"No se pudo modificar el usuario", "Error para Modificar Usuarios", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}

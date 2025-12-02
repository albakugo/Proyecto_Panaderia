using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Proyecto_Panaderia.Backend.Modelo;

namespace Proyecto_Panaderia.Backend.Services
{
    public class UserService
    {
        private string connectionString = "server=localhost; database=VENTAS; user=appuser; pwd=miclave123";

        // VALIDAR DUPLICADOS
        public bool ExisteUsuario(string usuario, string email, int idExcluir = 0)
        {
            bool existe = false;
            using (MySqlConnection cn = new MySqlConnection(connectionString))
            {
                try
                {
                    cn.Open();
                    // Buscamos coincidencias
                    string sql = "SELECT COUNT(*) FROM usuarios WHERE (usuario = @u OR email = @e) AND id <> @id";

                    using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@u", usuario);
                        cmd.Parameters.AddWithValue("@e", email);
                        cmd.Parameters.AddWithValue("@id", idExcluir); 

                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        if (count > 0) existe = true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al validar duplicados: " + ex.Message);
                    existe = true; 
                }
            }
            return existe;
        }

        // OBTENER TODOS
        public List<clsUsuario> ObtenerTodos()
        {
            List<clsUsuario> lista = new List<clsUsuario>();
            using (MySqlConnection cn = new MySqlConnection(connectionString))
            {
                try
                {
                    cn.Open();
                    string sql = "SELECT id, nombre_completo, usuario, email, rol, password FROM usuarios";

                    using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new clsUsuario
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                NombreCompleto = reader["nombre_completo"] != DBNull.Value ? reader["nombre_completo"].ToString() : "",
                                Usuario = reader["usuario"].ToString(),
                                Email = reader["email"].ToString(),
                                Rol = reader["rol"].ToString(),
                                PasswordHash = reader["password"].ToString()
                            });
                        }
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error al leer usuarios: " + ex.Message); }
            }
            return lista;
        }

        // AGREGAR USUARIO 
        public bool AgregarUsuario(clsUsuario user, string passwordPlana)
        {
            if (ExisteUsuario(user.Usuario, user.Email))
            {
                MessageBox.Show("El usuario o correo ya existen.", "Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning); // no se dice cual para seguridad
                return false;
            }

            bool exito = false;
            using (MySqlConnection cn = new MySqlConnection(connectionString))
            {
                try
                {
                    cn.Open();
                    string sql = "INSERT INTO usuarios (nombre_completo, usuario, email, password, rol) VALUES (@nom, @u, @e, SHA2(@p, 256), @r)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@nom", user.NombreCompleto);
                        cmd.Parameters.AddWithValue("@u", user.Usuario);
                        cmd.Parameters.AddWithValue("@e", user.Email);
                        cmd.Parameters.AddWithValue("@p", passwordPlana);
                        cmd.Parameters.AddWithValue("@r", user.Rol);

                        cmd.ExecuteNonQuery();
                        exito = true;
                    }
                }
                catch (MySqlException ex)
                {
                    if (ex.Number == 1062) MessageBox.Show("Usuario o correo duplicado (Error BD).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    else MessageBox.Show("Error BD: " + ex.Message);
                }
            }
            return exito;
        }

        // ACTUALIZAR USUARIO 
        public bool ActualizarUsuario(clsUsuario user)
        {
            if (ExisteUsuario(user.Usuario, user.Email, user.Id))
            {
                MessageBox.Show("El usuario o correo ya están en uso por otra persona.", "Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            bool exito = false;
            using (MySqlConnection cn = new MySqlConnection(connectionString))
            {
                try
                {
                    cn.Open();
                    string sql = "UPDATE usuarios SET nombre_completo=@nom, usuario=@u, email=@e, rol=@r WHERE id=@id";

                    using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@nom", user.NombreCompleto);
                        cmd.Parameters.AddWithValue("@u", user.Usuario);
                        cmd.Parameters.AddWithValue("@e", user.Email);
                        cmd.Parameters.AddWithValue("@r", user.Rol);
                        cmd.Parameters.AddWithValue("@id", user.Id);

                        cmd.ExecuteNonQuery();
                        exito = true;
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error al actualizar: " + ex.Message); }
            }
            return exito;
        }

        // ELIMINAR USUARIO
        public bool EliminarUsuario(int id)
        {
            bool exito = false;
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "DELETE FROM usuarios WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                        exito = true;
                    }
                }
                catch (Exception ex)
                {
                    if (ex.Message.Contains("foreign key constraint"))
                        MessageBox.Show("No se puede eliminar este usuario porque tiene ventas registradas.", "Restricción", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    else
                        MessageBox.Show("Error al eliminar: " + ex.Message);
                }
            }
            return exito;
        }
    }
}
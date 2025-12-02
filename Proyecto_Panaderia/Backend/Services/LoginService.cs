using MySql.Data.MySqlClient;
using System;
using System.Data;
using Proyecto_Panaderia.Backend.Modelo;

namespace Proyecto_Panaderia.Backend.Services
{
    public class LoginService
    {
        private string connectionString = "server=localhost; database=VENTAS; user=appuser; pwd=miclave123";

        public clsUsuario ValidarIngreso(string usuarioOrEmail, string passwordPlana)
        {
            clsUsuario usuarioEncontrado = null;

            using (MySqlConnection cn = new MySqlConnection(connectionString))
            {
                try
                {
                    cn.Open();
                    // REVISION
                    string sql = "SELECT id, nombre_completo, usuario, email, rol FROM usuarios " +
                                 "WHERE (usuario = @u OR email = @u) AND password = SHA2(@p, 256)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@u", usuarioOrEmail);
                        cmd.Parameters.AddWithValue("@p", passwordPlana);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                usuarioEncontrado = new clsUsuario();
                                usuarioEncontrado.Id = Convert.ToInt32(reader["id"]);
                                usuarioEncontrado.NombreCompleto = reader["nombre_completo"].ToString();
                                usuarioEncontrado.Usuario = reader["usuario"].ToString();
                                usuarioEncontrado.Email = reader["email"].ToString();
                                usuarioEncontrado.Rol = reader["rol"].ToString();
                            }
                        }
                    }
                }
                catch (Exception)
                {
                    return null;
                }
            }
            return usuarioEncontrado;
        }
    }
}
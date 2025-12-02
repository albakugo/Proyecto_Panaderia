using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Proyecto_Panaderia.Backend.Conexion;
using Proyecto_Panaderia.Backend.Modelo;
using MySql.Data.MySqlClient;

namespace Proyecto_Panaderia.Backend.DAO
{
    public class UsuariosDAO
    {
        public clsUsuario GetByUserAndHash(string usuario, string passwordHash)
        {
            try
            {
                using (var conn = ConexionBD.GetConnection())
                using (var cmd = new MySqlCommand("SELECT id, usuario, email, password, rol FROM usuarios WHERE usuario=@u AND password=@p", conn))
                {
                    cmd.Parameters.AddWithValue("@u", usuario);
                    cmd.Parameters.AddWithValue("@p", passwordHash);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            return new clsUsuario
                            {
                                Id = r.GetInt32("id"),
                                Usuario = r.GetString("usuario"),
                                Email = r.IsDBNull(r.GetOrdinal("email")) ? "" : r.GetString("email"),
                                PasswordHash = r.GetString("password"),
                                Rol = r.GetString("rol")
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en UsuariosDAO: " + ex.Message);
            }
            return null;
        }
    }
}
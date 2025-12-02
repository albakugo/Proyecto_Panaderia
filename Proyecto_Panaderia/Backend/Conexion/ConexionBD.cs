using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace Proyecto_Panaderia.Backend.Conexion
{
    public static class ConexionBD
    {
        private static string cadena = "Server=localhost;Database=VENTAS;Uid=appuser;Pwd=miclave123;SslMode=None;";

        public static MySqlConnection GetConnection()
        {
            try
            {
                var conn = new MySqlConnection(cadena);
                conn.Open();
                return conn;
            }
            catch (MySqlException ex)
            {
                throw new Exception("Error al conectar (ConexionBD): " + ex.Message);
            }
        }
    }
}
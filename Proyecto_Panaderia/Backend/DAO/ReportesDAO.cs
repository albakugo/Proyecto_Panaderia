using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Proyecto_Panaderia.Backend.Conexion;
using Proyecto_Panaderia.Backend.Modelo;
using MySql.Data.MySqlClient;

namespace Proyecto_Panaderia.Backend.DAO
{
    public class ReportesDAO
    {
        public DataTable GetVentasPorPeriodo(DateTime inicio, DateTime fin, int? usuarioId = null)
        {
            var dt = new DataTable();
            try
            {
                using (var conn = ConexionBD.GetConnection())
                using (var cmd = new MySqlCommand(@"SELECT v.id, v.fecha, v.total, u.usuario 
                                                   FROM ventas v JOIN usuarios u ON v.usuario_id = u.id
                                                   WHERE DATE(v.fecha) BETWEEN @inicio AND @fin
                                                   " + (usuarioId.HasValue ? " AND v.usuario_id = @uid " : "") + " ORDER BY v.fecha DESC", conn))
                {
                    cmd.Parameters.AddWithValue("@inicio", inicio.Date);
                    cmd.Parameters.AddWithValue("@fin", fin.Date);
                    if (usuarioId.HasValue) cmd.Parameters.AddWithValue("@uid", usuarioId.Value);
                    using (var da = new MySqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Error al obtener reporte: " + ex.Message); }
            return dt;
        }

        public int ContarVentasPorProducto(int productoId, DateTime inicio, DateTime fin)
        {
            try
            {
                using (var conn = ConexionBD.GetConnection())
                using (var cmd = new MySqlCommand("SELECT VENTAS.fn_contar_ventas_producto(@idp, @ini, @fin)", conn))
                {
                    cmd.Parameters.AddWithValue("@idp", productoId);
                    cmd.Parameters.AddWithValue("@ini", inicio.Date);
                    cmd.Parameters.AddWithValue("@fin", fin.Date);
                    var res = cmd.ExecuteScalar();
                    return Convert.ToInt32(res);
                }
            }
            catch (Exception ex) { throw new Exception("Error al ejecutar función de reporte: " + ex.Message); }
        }
    }
}
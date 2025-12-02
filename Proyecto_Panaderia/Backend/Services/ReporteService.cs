using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace Proyecto_Panaderia.Backend.Services
{
    public class ReporteService
    {
        private string connectionString = "server=localhost; database=VENTAS; user=appuser; pwd=miclave123";

        // REPORTE DETALLADO DE VENTAS 
        /// <summary>
        /// COMENTARIOS DE DOCUMENTACIÓN
        /// </summary>
        /// <param name="fechaInicio"></param>
        /// <param name="fechaFin"></param>
        /// <returns></returns>
        public DataTable ReporteVentasDetallado(DateTime fechaInicio, DateTime fechaFin)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection cn = new MySqlConnection(connectionString))
            {
                try
                {
                    cn.Open();
                    DateTime finAjustado = new DateTime(fechaFin.Year, fechaFin.Month, fechaFin.Day, 23, 59, 59);

                    string sql = @"
                        SELECT 
                            p.id AS 'ID',
                            v.fecha AS 'Fecha',
                            p.nombre AS 'Producto', 
                            d.cantidad AS 'Cant', 
                            d.precio_unitario AS 'Precio',
                            d.subtotal AS 'Total'
                        FROM ventas_detalle d
                        INNER JOIN ventas v ON d.venta_id = v.id
                        INNER JOIN productos p ON d.producto_id = p.id
                        WHERE v.fecha BETWEEN @inicio AND @fin
                        ORDER BY v.fecha DESC";

                    using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@inicio", fechaInicio);
                        cmd.Parameters.AddWithValue("@fin", finAjustado);
                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al generar reporte de ventas: " + ex.Message);
                }
            }
            return dt;
        }

        // LISTA SIMPLE DE PRODUCTOS 
        public DataTable ObtenerListaProductosSimple()
        {
            DataTable dt = new DataTable();
            using (MySqlConnection cn = new MySqlConnection(connectionString))
            {
                try
                {
                    cn.Open();
                    string sql = "SELECT id, nombre FROM productos WHERE descontinuado = 0 ORDER BY nombre";
                    using (MySqlDataAdapter da = new MySqlDataAdapter(sql, cn))
                    {
                        da.Fill(dt);
                    }
                }
                catch { }
            }
            return dt;
        }

        // REPORTE COMPARATIVO (DINÁMICO: TODOS O FILTRADOS)
        public DataTable ReporteComparativo(int mes1, int anio1, int mes2, int anio2, List<int> idsProductos)
        {
            DataTable dt = new DataTable();

            string filtroProducto = "";

            // Solo si hay IDs seleccionados, aplicamos el filtro IN 
            if (idsProductos != null && idsProductos.Count > 0)
            {
                string listaIds = string.Join(",", idsProductos);
                filtroProducto = $"AND d.producto_id IN ({listaIds})";
            }
            // Si la lista está vacía, filtroProducto se queda vacío y trae TODO.

            using (MySqlConnection cn = new MySqlConnection(connectionString))
            {
                try
                {
                    cn.Open();
                    string sql = $@"
                        SELECT 
                            p.id AS 'ID',
                            p.nombre AS 'Producto',
                            p.precio_unitario AS 'Precio',
                            SUM(CASE WHEN MONTH(v.fecha) = @m1 AND YEAR(v.fecha) = @a1 THEN d.cantidad ELSE 0 END) AS 'Ventas_Mes_1',
                            SUM(CASE WHEN MONTH(v.fecha) = @m2 AND YEAR(v.fecha) = @a2 THEN d.cantidad ELSE 0 END) AS 'Ventas_Mes_2'
                        FROM ventas_detalle d
                        INNER JOIN ventas v ON d.venta_id = v.id
                        INNER JOIN productos p ON d.producto_id = p.id
                        WHERE 1=1 {filtroProducto} 
                        AND (
                            (MONTH(v.fecha) = @m1 AND YEAR(v.fecha) = @a1) OR 
                            (MONTH(v.fecha) = @m2 AND YEAR(v.fecha) = @a2)
                        )
                        GROUP BY p.id, p.nombre, p.precio_unitario";

                    using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@m1", mes1);
                        cmd.Parameters.AddWithValue("@a1", anio1);
                        cmd.Parameters.AddWithValue("@m2", mes2);
                        cmd.Parameters.AddWithValue("@a2", anio2);

                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al generar comparativo: " + ex.Message);
                }
            }
            return dt;
        }
    }
}
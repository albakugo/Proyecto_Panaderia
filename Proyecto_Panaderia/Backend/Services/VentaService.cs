using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Proyecto_Panaderia.Backend.Services
{
    public class VentaService
    {
        private string connectionString = "server=127.0.0.1; database=VENTAS; user=appuser; pwd=miclave123";

        // CUENTA TODO LO QUE HAY EN LA TABLA  
        public int ContarVentasTotales()
        {
            using (MySqlConnection cn = new MySqlConnection(connectionString))
            {
                try
                {
                    cn.Open();
                    MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM ventas", cn);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
                catch { return -1; }
            }
        }

        // OBTENER HISTORIAL POR USUARIO 
        public DataTable ObtenerVentasPorUsuario(int idUsuario)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection cn = new MySqlConnection(connectionString))
            {
                try
                {
                    cn.Open();
                    string sql = "SELECT id AS 'Folio', fecha AS 'Fecha', total AS 'Total' " +
                                 "FROM ventas WHERE usuario_id = @user ORDER BY fecha DESC";

                    using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@user", idUsuario);
                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al leer historial: " + ex.Message);
                }
            }
            return dt;
        }

        // OBTENER DETALLES
        public DataTable ObtenerDetalleVenta(int idVenta)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection cn = new MySqlConnection(connectionString))
            {
                try
                {
                    cn.Open();
                    string sql = "SELECT p.nombre AS 'Producto', d.cantidad AS 'Cant', d.precio_unitario AS 'Precio', d.subtotal AS 'Subtotal' " +
                                 "FROM ventas_detalle d " +
                                 "INNER JOIN productos p ON d.producto_id = p.id " +
                                 "WHERE d.venta_id = @venta";

                    using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@venta", idVenta);
                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
                catch { }
            }
            return dt;
        }

        // REGISTRAR VENTA
        public bool RegistrarVenta(int idUsuario, decimal total, DataTable productosCarrito)
        {
            bool exito = false;
            using (MySqlConnection cn = new MySqlConnection(connectionString))
            {
                try
                {
                    cn.Open();
                    MySqlTransaction transaccion = cn.BeginTransaction();
                    try
                    {
                        string sqlVenta = "INSERT INTO ventas (fecha, total, usuario_id) VALUES (@fecha, @total, @user); SELECT LAST_INSERT_ID();";
                        int idVentaGenerada = 0;

                        using (MySqlCommand cmd = new MySqlCommand(sqlVenta, cn, transaccion))
                        {
                            cmd.Parameters.AddWithValue("@fecha", DateTime.Now);
                            cmd.Parameters.AddWithValue("@total", total);
                            cmd.Parameters.AddWithValue("@user", idUsuario);
                            idVentaGenerada = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        string sqlDetalle = "INSERT INTO ventas_detalle (venta_id, producto_id, cantidad, precio_unitario, subtotal) VALUES (@idv, @idp, @cant, @prec, @sub)";
                        string sqlUpdateStock = "UPDATE productos SET stock = stock - @cant WHERE id = @idp";

                        foreach (DataRow fila in productosCarrito.Rows)
                        {
                            using (MySqlCommand cmdDet = new MySqlCommand(sqlDetalle, cn, transaccion))
                            {
                                cmdDet.Parameters.AddWithValue("@idv", idVentaGenerada);
                                cmdDet.Parameters.AddWithValue("@idp", Convert.ToInt32(fila["Id"]));
                                cmdDet.Parameters.AddWithValue("@cant", Convert.ToInt32(fila["Cantidad"]));
                                cmdDet.Parameters.AddWithValue("@prec", Convert.ToDecimal(fila["Precio"]));
                                cmdDet.Parameters.AddWithValue("@sub", Convert.ToDecimal(fila["Subtotal"]));
                                cmdDet.ExecuteNonQuery();
                            }
                            using (MySqlCommand cmdStock = new MySqlCommand(sqlUpdateStock, cn, transaccion))
                            {
                                cmdStock.Parameters.AddWithValue("@cant", Convert.ToInt32(fila["Cantidad"]));
                                cmdStock.Parameters.AddWithValue("@idp", Convert.ToInt32(fila["Id"]));
                                cmdStock.ExecuteNonQuery();
                            }
                        }
                        transaccion.Commit();
                        exito = true;
                    }
                    catch { transaccion.Rollback(); throw; }
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
            return exito;
        }
    }
}
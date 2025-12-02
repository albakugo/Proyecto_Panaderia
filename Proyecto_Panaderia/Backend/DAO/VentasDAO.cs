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
    public class VentasDAO
    {
        public int RegistrarVenta(clsVenta venta)
        {
            try
            {
                using (var conn = ConexionBD.GetConnection())
                using (var tx = conn.BeginTransaction())
                {
                    int idVenta;
                    using (var cmd = new MySqlCommand("INSERT INTO ventas(fecha, total, usuario_id) VALUES (NOW(), @total, @usuario); SELECT LAST_INSERT_ID()", conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@total", venta.Total);
                        cmd.Parameters.AddWithValue("@usuario", venta.UsuarioId);
                        idVenta = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    foreach (var d in venta.Detalles)
                    {
                        using (var cmdD = new MySqlCommand("INSERT INTO ventas_detalle(venta_id, producto_id, cantidad, precio_unitario, subtotal) VALUES(@v,@p,@c,@pr,@sub)", conn, tx))
                        {
                            cmdD.Parameters.AddWithValue("@v", idVenta);
                            cmdD.Parameters.AddWithValue("@p", d.ProductoId);
                            cmdD.Parameters.AddWithValue("@c", d.Cantidad);
                            cmdD.Parameters.AddWithValue("@pr", d.PrecioUnitario);
                            cmdD.Parameters.AddWithValue("@sub", d.Subtotal);
                            cmdD.ExecuteNonQuery();
                        }

                        using (var cmdCheck = new MySqlCommand("SELECT stock FROM productos WHERE id=@id FOR UPDATE", conn, tx))
                        {
                            cmdCheck.Parameters.AddWithValue("@id", d.ProductoId);
                            var obj = cmdCheck.ExecuteScalar();
                            if (obj == null) throw new Exception("Producto no encontrado (id=" + d.ProductoId + ")");
                            int stockActual = Convert.ToInt32(obj);
                            if (stockActual < d.Cantidad) throw new Exception($"Stock insuficiente para producto {d.ProductoId} (disponible {stockActual}).");
                        }

                        using (var cmdUpd = new MySqlCommand("UPDATE productos SET stock = stock - @cant WHERE id=@id", conn, tx))
                        {
                            cmdUpd.Parameters.AddWithValue("@cant", d.Cantidad);
                            cmdUpd.Parameters.AddWithValue("@id", d.ProductoId);
                            cmdUpd.ExecuteNonQuery();
                        }
                    }

                    tx.Commit();
                    return idVenta;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al registrar venta: " + ex.Message);
            }
        }
    }
}
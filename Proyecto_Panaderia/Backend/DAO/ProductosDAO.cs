using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using Proyecto_Panaderia.Backend.Conexion;
using Proyecto_Panaderia.Backend.Modelo;

namespace Proyecto_Panaderia.Backend.DAO
{
    public class ProductosDAO
    {
        public List<clsProducto> GetAll()
        {
            var list = new List<clsProducto>();
            try
            {
                using (var conn = ConexionBD.GetConnection())
                {
                    string sql = "SELECT id, nombre, descripcion, categoria, precio_unitario, stock, descontinuado, imagen FROM productos ORDER BY id DESC";

                    using (var cmd = new MySqlCommand(sql, conn))
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new clsProducto
                            {
                                Id = r.GetInt32("id"),
                                Nombre = r.GetString("nombre"),
                                Descripcion = r.IsDBNull(r.GetOrdinal("descripcion")) ? "" : r.GetString("descripcion"),
                                Categoria = r.GetString("categoria"),
                                Precio = r.GetDecimal("precio_unitario"),
                                Stock = r.GetInt32("stock"),
                                Descontinuado = r.GetBoolean("descontinuado"),
                                Imagen = r.IsDBNull(r.GetOrdinal("imagen")) ? null : r.GetString("imagen")
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Error al obtener productos: " + ex.Message); }
            return list;
        }

        public int Insert(clsProducto p)
        {
            try
            {
                using (var conn = ConexionBD.GetConnection())
                {
                    string sql = @"INSERT INTO productos (nombre, descripcion, categoria, precio_unitario, stock, descontinuado, imagen)
                                   VALUES (@n,@d,@c,@pr,@st,@des,@img);
                                   SELECT LAST_INSERT_ID();";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@n", p.Nombre);
                        cmd.Parameters.AddWithValue("@d", p.Descripcion ?? "");
                        cmd.Parameters.AddWithValue("@c", p.Categoria);
                        cmd.Parameters.AddWithValue("@pr", p.Precio);
                        cmd.Parameters.AddWithValue("@st", p.Stock);
                        cmd.Parameters.AddWithValue("@des", p.Descontinuado);
                        cmd.Parameters.AddWithValue("@img", (object)p.Imagen ?? DBNull.Value);

                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Error al insertar producto: " + ex.Message); }
        }

        public void Update(clsProducto p)
        {
            try
            {
                using (var conn = ConexionBD.GetConnection())
                {
                    string sql = @"UPDATE productos SET nombre=@n, descripcion=@d, categoria=@c, precio_unitario=@pr, stock=@st, descontinuado=@des, imagen=@img WHERE id=@id";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@n", p.Nombre);
                        cmd.Parameters.AddWithValue("@d", p.Descripcion ?? "");
                        cmd.Parameters.AddWithValue("@c", p.Categoria);
                        cmd.Parameters.AddWithValue("@pr", p.Precio);
                        cmd.Parameters.AddWithValue("@st", p.Stock);
                        cmd.Parameters.AddWithValue("@des", p.Descontinuado);
                        cmd.Parameters.AddWithValue("@img", (object)p.Imagen ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@id", p.Id);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Error al actualizar producto: " + ex.Message); }
        }

        public void Delete(int id)
        {
            try
            {
                using (var conn = ConexionBD.GetConnection())
                using (var cmd = new MySqlCommand("DELETE FROM productos WHERE id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex) { throw new Exception("Error al eliminar producto: " + ex.Message); }
        }

        public clsProducto GetById(int id)
        {
            try
            {
                using (var conn = ConexionBD.GetConnection())
                {
                    string sql = "SELECT id, nombre, descripcion, categoria, precio_unitario, stock, descontinuado, imagen FROM productos WHERE id=@id";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                return new clsProducto
                                {
                                    Id = r.GetInt32("id"),
                                    Nombre = r.GetString("nombre"),
                                    Descripcion = r.IsDBNull(r.GetOrdinal("descripcion")) ? "" : r.GetString("descripcion"),
                                    Categoria = r.GetString("categoria"),
                                    Precio = r.GetDecimal("precio_unitario"),
                                    Stock = r.GetInt32("stock"),
                                    Descontinuado = r.GetBoolean("descontinuado"),
                                    Imagen = r.IsDBNull(r.GetOrdinal("imagen")) ? null : r.GetString("imagen")
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Error al obtener producto: " + ex.Message); }
            return null;
        }
    }
}
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Proyecto_Panaderia.Backend.Modelo;

namespace Proyecto_Panaderia.Backend.Services
{
    public class ProductoService
    {
        private string connectionString = "server=localhost; database=VENTAS; user=appuser; pwd=miclave123";

        // VALIDAR SI YA EXISTE UNA IMAGEN 
        public bool ExisteImagen(string nombreImagen)
        {
            bool existe = false;
            if (string.IsNullOrEmpty(nombreImagen)) return false;

            using (MySqlConnection cn = new MySqlConnection(connectionString))
            {
                try
                {
                    cn.Open();
                    string sql = "SELECT COUNT(*) FROM productos WHERE imagen = @img";

                    using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@img", nombreImagen);

                        int count = Convert.ToInt32(cmd.ExecuteScalar());

                        if (count > 0) existe = true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al validar existencia de imagen: " + ex.Message);
                }
            }
            return existe;
        }

        // --- OBTENER CATEGORÍAS (DESDE LA BD)
        public List<string> ObtenerCategorias()
        {
            List<string> categorias = new List<string>();
            using (MySqlConnection cn = new MySqlConnection(connectionString))
            {
                try
                {
                    cn.Open();

                    string sql = "SELECT DISTINCT categoria FROM productos WHERE categoria IS NOT NULL AND categoria <> '' ORDER BY categoria";

                    using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (reader["categoria"] != DBNull.Value)
                            {
                                categorias.Add(reader["categoria"].ToString());
                            }
                        }
                    }

                    // --- SEGURIDAD ---
                    // Si la base de datos está vacía (0 productos), la lista saldrá vacía.
                    // Agregamos unas por defecto para que no se quede en blanco el sistema al inicio.
                    if (categorias.Count == 0)
                    {
                        categorias.Add("GENERAL");
                        categorias.Add("DULCE");
                        categorias.Add("SALADO");
                    }
                }
                catch (Exception ex)
                {
                    categorias.AddRange(new string[] { "GENERAL", "ERROR_CONEXION" });
                    MessageBox.Show("No se pudieron cargar las categorías de la BD: " + ex.Message);
                }
            }
            return categorias;
        }

        // OBTENER TODOS 
        public List<clsProducto> ObtenerTodos()
        {
            List<clsProducto> lista = new List<clsProducto>();
            using (MySqlConnection cn = new MySqlConnection(connectionString))
            {
                try
                {
                    cn.Open();
                    string sql = "SELECT * FROM productos";
                    using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new clsProducto
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Nombre = reader["nombre"].ToString(),
                                Descripcion = reader["descripcion"].ToString(),
                                Categoria = reader["categoria"].ToString(),
                                Precio = Convert.ToDecimal(reader["precio_unitario"]),
                                Stock = Convert.ToInt32(reader["stock"]),
                                Descontinuado = Convert.ToBoolean(reader["descontinuado"]),
                                Imagen = reader["imagen"] != DBNull.Value ? reader["imagen"].ToString() : null
                            });
                        }
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error al leer productos: " + ex.Message); }
            }
            return lista;
        }

        // AGREGAR 
        public bool Agregar(clsProducto producto)
        {
            bool exito = false;
            using (MySqlConnection cn = new MySqlConnection(connectionString))
            {
                try
                {
                    cn.Open();
                    string sql = "INSERT INTO productos (nombre, descripcion, categoria, precio_unitario, stock, descontinuado, imagen) " +
                                 "VALUES (@nom, @desc, @cat, @precio, @stock, @descnt, @img)";
                    using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@nom", producto.Nombre);
                        cmd.Parameters.AddWithValue("@desc", producto.Descripcion);
                        cmd.Parameters.AddWithValue("@cat", producto.Categoria);
                        cmd.Parameters.AddWithValue("@precio", producto.Precio);
                        cmd.Parameters.AddWithValue("@stock", producto.Stock);
                        cmd.Parameters.AddWithValue("@descnt", producto.Descontinuado);
                        cmd.Parameters.AddWithValue("@img", (object)producto.Imagen ?? DBNull.Value);
                        cmd.ExecuteNonQuery();
                        exito = true;
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error al guardar: " + ex.Message); }
            }
            return exito;
        }

        // ELIMINAR
        public bool EliminarProducto(int id)
        {
            bool exito = false;
            using (MySqlConnection cn = new MySqlConnection(connectionString))
            {
                try
                {
                    cn.Open();
                    string sql = "DELETE FROM productos WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                        exito = true;
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error al eliminar: " + ex.Message); }
            }
            return exito;
        }

        // OBTENER POR ID
        public clsProducto ObtenerPorId(int id)
        {
            clsProducto prod = null;
            using (MySqlConnection cn = new MySqlConnection(connectionString))
            {
                try
                {
                    cn.Open();
                    string sql = "SELECT * FROM productos WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                prod = new clsProducto
                                {
                                    Id = Convert.ToInt32(reader["id"]),
                                    Nombre = reader["nombre"].ToString(),
                                    Descripcion = reader["descripcion"].ToString(),
                                    Categoria = reader["categoria"].ToString(),
                                    Precio = Convert.ToDecimal(reader["precio_unitario"]),
                                    Stock = Convert.ToInt32(reader["stock"]),
                                    Descontinuado = Convert.ToBoolean(reader["descontinuado"]),
                                    Imagen = reader["imagen"] != DBNull.Value ? reader["imagen"].ToString() : null
                                };
                            }
                        }
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error al leer por ID: " + ex.Message); }
            }
            return prod;
        }

        // ACTUALIZAR
        public bool Actualizar(clsProducto producto)
        {
            bool exito = false;
            using (MySqlConnection cn = new MySqlConnection(connectionString))
            {
                try
                {
                    cn.Open();
                    string sql = "UPDATE productos SET nombre=@nom, descripcion=@desc, categoria=@cat, " +
                                 "precio_unitario=@precio, stock=@stock, descontinuado=@descnt, imagen=@img WHERE id=@id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@nom", producto.Nombre);
                        cmd.Parameters.AddWithValue("@desc", producto.Descripcion);
                        cmd.Parameters.AddWithValue("@cat", producto.Categoria);
                        cmd.Parameters.AddWithValue("@precio", producto.Precio);
                        cmd.Parameters.AddWithValue("@stock", producto.Stock);
                        cmd.Parameters.AddWithValue("@descnt", producto.Descontinuado);
                        cmd.Parameters.AddWithValue("@img", (object)producto.Imagen ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@id", producto.Id);
                        cmd.ExecuteNonQuery();
                        exito = true;
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error al actualizar: " + ex.Message); }
            }
            return exito;
        }
    }
}
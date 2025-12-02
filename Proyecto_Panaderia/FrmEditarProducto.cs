using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Proyecto_Panaderia.Backend.Modelo;
using Proyecto_Panaderia.Backend.Services;
using Proyecto_Panaderia.Backend.Util; 
using MySql.Data.MySqlClient; 

namespace Proyecto_Panaderia
{
    public partial class FrmEditarProducto : Form
    {
        private int _idProducto;
        private ProductoService svc = new ProductoService();
        private string rutaFotoTemporal = "";

        public FrmEditarProducto(int id)
        {
            InitializeComponent();
            _idProducto = id;
        }

        private void FrmEditarProducto_Load(object sender, EventArgs e)
        {
            // Cargamos las categorías disponibles
            CargarCategorias();

            // Cargamos los datos del producto
            CargarDatosProducto();
        }

        private void CargarCategorias()
        {
            try
            {
                cmbCategoria.Items.Clear();
                var lista = svc.ObtenerCategorias();

                if (lista != null)
                    cmbCategoria.Items.AddRange(lista.ToArray());

                cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList; 
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar las categorías: " + ex.Message);
            }
        }

        private void CargarDatosProducto()
        {
            try
            {
                var prod = svc.ObtenerPorId(_idProducto);
                if (prod != null)
                {
                    txtNombre.Text = prod.Nombre;
                    txtDescripcion.Text = prod.Descripcion;

                    // Seleccionamos la categoría correcta en el combo
                    if (cmbCategoria.Items.Contains(prod.Categoria))
                    {
                        cmbCategoria.SelectedItem = prod.Categoria;
                    }
                    else
                    {
                        cmbCategoria.Items.Add(prod.Categoria);
                        cmbCategoria.SelectedItem = prod.Categoria;
                    }

                    txtPrecio.Text = prod.Precio.ToString();
                    txtStock.Text = prod.Stock.ToString();
                    chkDescontinuado.Checked = prod.Descontinuado;

                    // CARGA DE IMAGEN 
                    if (!string.IsNullOrEmpty(prod.Imagen))
                    {
                        string rutaImagen = ImageHelper.ObtenerRuta(prod.Imagen);
                        if (!string.IsNullOrEmpty(rutaImagen))
                        {
                            pbxImagen.ImageLocation = rutaImagen;
                            pbxImagen.SizeMode = PictureBoxSizeMode.StretchImage;
                        }
                    }
                }
                else
                {
                    MessageBox.Show("No se encontró el producto solicitado.");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos del producto: " + ex.Message);
            }
        }

        private void btnCargarImagen_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Imágenes|*.jpg;*.png;*.jpeg";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                rutaFotoTemporal = ofd.FileName;
                pbxImagen.ImageLocation = rutaFotoTemporal;
                pbxImagen.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // VALIDACIONES 

            // Validar Categoría
            if (cmbCategoria.SelectedItem == null || string.IsNullOrEmpty(cmbCategoria.Text))
            {
                MessageBox.Show("Por favor selecciona una Categoría válida.", "Falta información", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre del producto no puede estar vacío.", "Falta información", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Recuperamos el producto original para mantener la imagen anterior si no se cambió
                var prodOriginal = svc.ObtenerPorId(_idProducto);

                clsProducto prod = new clsProducto();
                prod.Id = _idProducto;
                prod.Nombre = txtNombre.Text.Trim();
                prod.Descripcion = txtDescripcion.Text.Trim();
                prod.Categoria = cmbCategoria.SelectedItem.ToString();
                prod.Precio = Convert.ToDecimal(txtPrecio.Text);
                prod.Stock = Convert.ToInt32(txtStock.Text);
                prod.Descontinuado = chkDescontinuado.Checked;

                // LÓGICA DE IMAGEN
                if (!string.IsNullOrEmpty(rutaFotoTemporal))
                {
                    string nombreArchivo = Path.GetFileName(rutaFotoTemporal);

                    if (prodOriginal.Imagen != nombreArchivo && svc.ExisteImagen(nombreArchivo))
                    {
                        MessageBox.Show($"La imagen '{nombreArchivo}' ya está siendo usada por otro producto.\nCambia el nombre del archivo para evitar conflictos.", "Imagen Duplicada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    prod.Imagen = ImageHelper.GuardarImagen(rutaFotoTemporal);
                }
                else
                {
                    prod.Imagen = prodOriginal.Imagen;
                }

                if (svc.Actualizar(prod))
                {
                    MessageBox.Show("¡Producto actualizado correctamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (MySqlException sqlEx)
            {
                // MANEJO DE ERRORES 
                if (sqlEx.Message.Contains("Data truncated"))
                {
                    MessageBox.Show("Error de datos: Una de las opciones seleccionadas (probablemente Categoría) no coincide con las permitidas por la base de datos.", "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Ocurrió un error con la base de datos: " + sqlEx.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado: " + ex.Message);
            }
        }
    }
}
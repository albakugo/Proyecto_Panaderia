using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Proyecto_Panaderia.Backend.Modelo;
using Proyecto_Panaderia.Backend.Services;
using Proyecto_Panaderia.Backend.Util;

namespace Proyecto_Panaderia
{
    public partial class FrmAgregarProducto : Form
    {
        private ProductoService svc = new ProductoService();

        // Variable para guardar la ruta de la foto que el usuario seleccionó en su PC
        private string rutaFotoTemporal = "";

        public FrmAgregarProducto()
        {
            InitializeComponent();
        }

        private void FrmAgregarProducto_Load(object sender, EventArgs e)
        {
            try
            {
                cmbCategoria.Items.Clear();

                // 1. PEDIMOS LA LISTA 
                var listaCategorias = svc.ObtenerCategorias();

                // 2. LLENAMOS EL COMBO
                cmbCategoria.Items.AddRange(listaCategorias.ToArray());

                // Configuración visual
                cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;

                // Seleccionar el primero si hay datos
                if (cmbCategoria.Items.Count > 0)
                    cmbCategoria.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar categorías: " + ex.Message);
            }
        }

        private void btnCargarImagen_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Imágenes|*.jpg;*.png;*.jpeg";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // Guardamos la ruta del archivo que eligió
                rutaFotoTemporal = ofd.FileName;

                // La mostramos en el cuadro
                pbxImagen.ImageLocation = rutaFotoTemporal;
                pbxImagen.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // 1. Validaciones
            if (string.IsNullOrEmpty(txtNombre.Text) || string.IsNullOrEmpty(txtPrecio.Text))
            {
                MessageBox.Show("El nombre y el precio son obligatorios.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 2. Crear objeto Producto
                clsProducto nuevoProd = new clsProducto();

                nuevoProd.Nombre = txtNombre.Text.Trim();
                nuevoProd.Descripcion = txtDescripcion.Text.Trim();
                nuevoProd.Categoria = cmbCategoria.Text;
                nuevoProd.Precio = Convert.ToDecimal(txtPrecio.Text);
                nuevoProd.Stock = Convert.ToInt32(txtStock.Text);
                nuevoProd.Descontinuado = false;

                // 3. PROCESAR IMAGEN 
                if (!string.IsNullOrEmpty(rutaFotoTemporal) && File.Exists(rutaFotoTemporal))
                {
                    nuevoProd.Imagen = ImageHelper.GuardarImagen(rutaFotoTemporal);
                }
                else
                {
                    nuevoProd.Imagen = null; 
                }

                // 4. Guardar en Base de Datos 
                if (svc.Agregar(nuevoProd))
                {
                    MessageBox.Show("Producto guardado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Por favor, ingresa números válidos en Precio y Existencias.", "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
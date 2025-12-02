using Proyecto_Panaderia.Backend.Modelo;
using Proyecto_Panaderia.Backend.Services;
using Proyecto_Panaderia.Backend.Util; 
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Proyecto_Panaderia
{
    public partial class FrmGestionProductos : Form
    {
        private ProductoService svc = new ProductoService();

        // Lista para guardar todos los productos en memoria y poder filtrar sin ir a la BD cada vez
        private List<clsProducto> _listaOriginal = new List<clsProducto>();

        public FrmGestionProductos()
        {
            InitializeComponent();
        }

        private void FrmGestionProductos_Load(object sender, EventArgs e)
        {
            // Configurar columnas automáticas
            dgvProductos.AutoGenerateColumns = true;

            // Configuración visual del Grid
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.MultiSelect = false;
            dgvProductos.ReadOnly = true;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            CargarComboCategorias();
            CargarProductos();
        }

        private void CargarComboCategorias()
        {
            cmbBuscarCategoria.Items.Clear();
            cmbBuscarCategoria.Items.Add("TODAS");

            cmbBuscarCategoria.Items.Add("DULCE");
            cmbBuscarCategoria.Items.Add("SALADO");
            cmbBuscarCategoria.Items.Add("INTEGRAL");
            cmbBuscarCategoria.Items.Add("ESPECIAL");

            if (cmbBuscarCategoria.Items.Count > 0)
                cmbBuscarCategoria.SelectedIndex = 0; 
        }

        private void CargarProductos()
        {
            try
            {
                // Traemos todos los datos
                _listaOriginal = svc.ObtenerTodos();

                FiltrarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR CRÍTICO al cargar productos: " + ex.Message);
            }
        }

        private void FiltrarGrid()
        {
            if (_listaOriginal == null) return;

            var listaFiltrada = _listaOriginal;

            // Filtro por Nombre
            if (!string.IsNullOrWhiteSpace(txtBuscarNombre.Text))
            {
                listaFiltrada = listaFiltrada.Where(p => p.Nombre.ToLower().Contains(txtBuscarNombre.Text.ToLower())).ToList();
            }

            // Filtro por Categoría
            if (cmbBuscarCategoria.SelectedIndex > 0 && cmbBuscarCategoria.SelectedItem != null && cmbBuscarCategoria.SelectedItem.ToString() != "TODAS")
            {
                string catSeleccionada = cmbBuscarCategoria.SelectedItem.ToString();
                listaFiltrada = listaFiltrada.Where(p => p.Categoria == catSeleccionada).ToList();
            }

            // Actualizamos el Grid
            dgvProductos.DataSource = null;
            dgvProductos.DataSource = listaFiltrada;

            if (dgvProductos.Columns["Id"] != null) dgvProductos.Columns["Id"].Visible = false;

            if (dgvProductos.Columns["Imagen"] != null) dgvProductos.Columns["Imagen"].Visible = false;
        }

        // MOSTRAR IMAGEN DESDE ARCHIVO 
        private void dgvProductos_SelectionChanged(object sender, EventArgs e)
        {
            // Si no hay nada seleccionado, limpiamos la imagen
            if (dgvProductos.SelectedRows.Count == 0)
            {
                pbPreview.Image = null;
                return;
            }

            // Obtenemos el producto seleccionado
            var p = dgvProductos.SelectedRows[0].DataBoundItem as clsProducto;

            if (p != null)
            {
                // CARGA DE IMAGEN 
                // Usamos FileHelper para obtener la ruta completa en el disco
                string nombreImagen = p.Imagen;
                string rutaCompleta = ImageHelper.ObtenerRuta(nombreImagen);

                if (!string.IsNullOrEmpty(rutaCompleta))
                {
                    // Cargamos directamente desde la ruta del archivo
                    pbPreview.ImageLocation = rutaCompleta;
                    pbPreview.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                else
                {
                    // Si tiene nombre pero el archivo no existe, o es null
                    pbPreview.Image = null;
                }
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmAgregarProducto())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    CargarProductos();
                }
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un producto de la lista.");
                return;
            }

            var prod = dgvProductos.SelectedRows[0].DataBoundItem as clsProducto;

            // Pasamos el ID para editar
            using (var frm = new FrmEditarProducto(prod.Id))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                    CargarProductos();
            }
        }

        // BOTÓN ELIMINAR CON LIMPIEZA DE IMAGEN 
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un producto para eliminar.");
                return;
            }

            var prod = dgvProductos.SelectedRows[0].DataBoundItem as clsProducto;

            var r = MessageBox.Show($"¿Eliminar {prod.Nombre}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
            {
                try
                {
                    // 1. SOLTAR LA IMAGEN (Vital para poder borrarla)
                    pbPreview.Image = null;

                    // 2. BORRAR DE BASE DE DATOS
                    if (svc.EliminarProducto(prod.Id))
                    {
                        // 3. BORRAR ARCHIVO FÍSICO 
                        if (!string.IsNullOrEmpty(prod.Imagen))
                        {
                            ImageHelper.EliminarImagen(prod.Imagen);
                        }

                        MessageBox.Show("Eliminado correctamente.");
                        CargarProductos();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message);
                }
            }
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            CargarProductos();
        }

        // EVENTOS DE LOS FILTROS
        private void txtBuscarNombre_TextChanged(object sender, EventArgs e)
        {
            FiltrarGrid();
        }

        private void cmbBuscarCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            FiltrarGrid();
        }
    }
}
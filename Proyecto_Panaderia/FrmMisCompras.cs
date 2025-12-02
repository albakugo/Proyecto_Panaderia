using System;
using System.Windows.Forms;
using Proyecto_Panaderia.Backend.Services;

namespace Proyecto_Panaderia
{
    public partial class FrmMisCompras : Form
    {
        public int IdUsuarioActual { get; set; }
        private VentaService svc = new VentaService();

        public FrmMisCompras()
        {
            InitializeComponent();

            // CONEXIÓN DE EVENTOS MANUAL
            this.Load += new EventHandler(FrmMisCompras_Load);

            dgvVentas.CellClick += new DataGridViewCellEventHandler(dgvVentas_CellClick);

            dgvVentas.SelectionChanged += new EventHandler(dgvVentas_SelectionChanged);
        }

        private void FrmMisCompras_Load(object sender, EventArgs e)
        {
            ConfigurarTablas();

            if (IdUsuarioActual == 0) IdUsuarioActual = 1; 

            CargarHistorial();
        }

        private void ConfigurarTablas()
        {
            dgvVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVentas.MultiSelect = false;
            dgvVentas.ReadOnly = true;
            dgvVentas.RowHeadersVisible = false;
            dgvVentas.AllowUserToAddRows = false;

            dgvDetalles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalles.ReadOnly = true;
            dgvDetalles.RowHeadersVisible = false;
            dgvDetalles.AllowUserToAddRows = false;
        }

        private void CargarHistorial()
        {
            try
            {
                var tabla = svc.ObtenerVentasPorUsuario(IdUsuarioActual);

                dgvVentas.DataSource = null;
                dgvVentas.Columns.Clear();
                dgvVentas.AutoGenerateColumns = true;
                dgvVentas.DataSource = tabla;

                int cantidad = (tabla != null) ? tabla.Rows.Count : 0;
                this.Text = $"Mis Compras - Usuario ID: {IdUsuarioActual} | Registros: {cantidad}";

                dgvDetalles.DataSource = null;

                if (cantidad > 0)
                {
                    // Forzamos la carga de detalles del primer registro al iniciar
                    CargarDetallesDeFila(0);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar historial: " + ex.Message);
            }
        }

        // MÉTODO CENTRALIZADO PARA CARGAR DETALLES 
        private void CargarDetallesDeFila(int rowIndex)
        {
            try
            {
                if (rowIndex >= 0 && rowIndex < dgvVentas.Rows.Count)
                {
                    // Obtenemos el valor de la columna 
                    var celdaFolio = dgvVentas.Rows[rowIndex].Cells["Folio"];

                    if (celdaFolio != null && celdaFolio.Value != null)
                    {
                        int idVenta = Convert.ToInt32(celdaFolio.Value);

                        var tablaDetalles = svc.ObtenerDetalleVenta(idVenta);

                        dgvDetalles.DataSource = null;
                        dgvDetalles.Columns.Clear();
                        dgvDetalles.AutoGenerateColumns = true;
                        dgvDetalles.DataSource = tablaDetalles;
                    }
                }
            }
            catch { /* Ignorar errores de interfaz */ }
        }

        // CLIC DEL MOUSE
        private void dgvVentas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                CargarDetallesDeFila(e.RowIndex);
            }
        }

        // CAMBIO DE SELECCIÓN
        private void dgvVentas_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvVentas.SelectedRows.Count > 0)
            {
                CargarDetallesDeFila(dgvVentas.SelectedRows[0].Index);
            }
        }
    }
}
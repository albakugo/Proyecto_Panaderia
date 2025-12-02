using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;
using Proyecto_Panaderia.Backend.Modelo;
using Proyecto_Panaderia.Backend.Services;
using Proyecto_Panaderia.Backend.Util;

namespace Proyecto_Panaderia
{
    public partial class FrmRealizarPedido : Form
    {
        public int IdVendedorActual { get; set; }

        private ProductoService prodService = new ProductoService();
        private VentaService ventaService = new VentaService();

        private DataTable dtCarrito;
        private decimal totalPagar = 0;

        public FrmRealizarPedido()
        {
            InitializeComponent();
        }

        private void FrmRealizarPedido_Load(object sender, EventArgs e)
        {
            ConfigurarTablaCarrito();
            CargarCatalogoVisual();
        }

        private void ConfigurarTablaCarrito()
        {
            dtCarrito = new DataTable();
            dtCarrito.Columns.Add("Id", typeof(int));
            dtCarrito.Columns.Add("Producto", typeof(string));
            dtCarrito.Columns.Add("Precio", typeof(decimal));
            dtCarrito.Columns.Add("Cantidad", typeof(int));
            dtCarrito.Columns.Add("Subtotal", typeof(decimal));

            dgvCarrito.DataSource = dtCarrito;

            if (dgvCarrito.Columns["Id"] != null) dgvCarrito.Columns["Id"].Visible = false;

            dgvCarrito.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCarrito.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCarrito.AllowUserToAddRows = false;
            dgvCarrito.ReadOnly = true;
        }

        private void CargarCatalogoVisual()
        {
            try
            {
                flowProductos.Controls.Clear();
                List<clsProducto> productos = prodService.ObtenerTodos();

                foreach (var prod in productos)
                {
                    if (prod.Descontinuado || prod.Stock <= 0) continue;

                    var prodActual = prod;

                    // TARJETA 
                    Panel card = new Panel();
                    card.Size = new Size(150, 200);
                    card.BorderStyle = BorderStyle.FixedSingle;
                    card.Margin = new Padding(10);
                    card.BackColor = Color.White;
                    card.Cursor = Cursors.Hand;

                    // IMAGEN 
                    PictureBox pb = new PictureBox();
                    pb.Size = new Size(130, 130);
                    pb.Location = new Point(10, 10);
                    pb.SizeMode = PictureBoxSizeMode.StretchImage;

                    string rutaImagen = ImageHelper.ObtenerRuta(prod.Imagen);

                    if (!string.IsNullOrEmpty(rutaImagen))
                        pb.ImageLocation = rutaImagen;
                    else
                        pb.BackColor = Color.LightGray;

                    // ETIQUETAS 
                    Label lblNombre = new Label();
                    lblNombre.Text = prod.Nombre;
                    lblNombre.Location = new Point(5, 145);
                    lblNombre.Size = new Size(140, 20);
                    lblNombre.TextAlign = ContentAlignment.MiddleCenter;
                    lblNombre.Font = new Font("Arial", 9, FontStyle.Bold);

                    Label lblPrecio = new Label();
                    lblPrecio.Text = "$" + prod.Precio.ToString("N2");
                    lblPrecio.Location = new Point(5, 170);
                    lblPrecio.Size = new Size(140, 20);
                    lblPrecio.TextAlign = ContentAlignment.MiddleCenter;
                    lblPrecio.ForeColor = Color.Green;

                    // EVENTOS CLICK 
                    EventHandler agregarEvent = (s, ev) => AgregarAlCarrito(prodActual);

                    pb.Click += agregarEvent;
                    card.Click += agregarEvent;
                    lblNombre.Click += agregarEvent;
                    lblPrecio.Click += agregarEvent;

                    card.Controls.Add(pb);
                    card.Controls.Add(lblNombre);
                    card.Controls.Add(lblPrecio);

                    flowProductos.Controls.Add(card);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el catálogo: " + ex.Message);
            }
        }

        private void AgregarAlCarrito(clsProducto prod)
        {
            bool existe = false;
            foreach (DataRow fila in dtCarrito.Rows)
            {
                if (Convert.ToInt32(fila["Id"]) == prod.Id)
                {
                    int cantidadActual = Convert.ToInt32(fila["Cantidad"]);

                    if (cantidadActual + 1 > prod.Stock)
                    {
                        MessageBox.Show("No hay suficiente stock.");
                        return;
                    }

                    fila["Cantidad"] = cantidadActual + 1;
                    fila["Subtotal"] = (cantidadActual + 1) * prod.Precio;
                    existe = true;
                    break;
                }
            }

            if (!existe)
            {
                dtCarrito.Rows.Add(prod.Id, prod.Nombre, prod.Precio, 1, prod.Precio);
            }

            CalcularTotal();
        }

        private void CalcularTotal()
        {
            totalPagar = 0;
            foreach (DataRow fila in dtCarrito.Rows)
            {
                totalPagar += Convert.ToDecimal(fila["Subtotal"]);
            }
            lblTotal.Text = "Total: $" + totalPagar.ToString("N2");
        }

        // Atajo para restar 1 unidad
        private void dgvCarrito_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnRestarUno_Click(sender, e);
        }

        // RESTAR UN SOLO PRODUCTO 
        private void btnRestarUno_Click(object sender, EventArgs e)
        {
            if (dgvCarrito.SelectedRows.Count > 0)
            {
                int indice = dgvCarrito.SelectedRows[0].Index;
                DataRow fila = dtCarrito.Rows[indice];

                int cantidad = Convert.ToInt32(fila["Cantidad"]);
                decimal precio = Convert.ToDecimal(fila["Precio"]);

                if (cantidad > 1)
                {
                    fila["Cantidad"] = cantidad - 1;
                    fila["Subtotal"] = (cantidad - 1) * precio;
                }
                else
                {
                    dtCarrito.Rows.RemoveAt(indice);
                }

                CalcularTotal();
            }
            else
            {
                MessageBox.Show("Selecciona un producto de la tabla para restar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ELIMINAR TODA LA FILA 
        private void btnEliminarFila_Click(object sender, EventArgs e)
        {
            if (dgvCarrito.SelectedRows.Count > 0)
            {
                int indice = dgvCarrito.SelectedRows[0].Index;
                string nombreProd = dgvCarrito.SelectedRows[0].Cells["Producto"].Value.ToString();

                var r = MessageBox.Show($"¿Eliminar '{nombreProd}' del pedido?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (r == DialogResult.Yes)
                {
                    dtCarrito.Rows.RemoveAt(indice);
                    CalcularTotal();
                }
            }
            else
            {
                MessageBox.Show("Selecciona una fila completa para eliminar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (dtCarrito.Rows.Count == 0)
            {
                MessageBox.Show("El carrito está vacío.");
                return;
            }

            if (MessageBox.Show("¿Confirmar venta por " + lblTotal.Text + "?", "Venta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int idUser = (IdVendedorActual > 0) ? IdVendedorActual : 1;

                if (ventaService.RegistrarVenta(idUser, totalPagar, dtCarrito))
                {
                    MessageBox.Show("¡Venta realizada con éxito!");
                    dtCarrito.Rows.Clear();
                    CalcularTotal();
                    CargarCatalogoVisual();
                }
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (dtCarrito.Rows.Count > 0)
            {
                if (MessageBox.Show("¿Cancelar pedido?", "Salir", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    this.Close();
            }
            else
            {
                this.Close();
            }
        }
    }
}
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Proyecto_Panaderia
{
    public partial class FrmDashboardUsuario : Form
    {
        public bool IsAdminLogin { get; set; }
        public int IdUsuarioActual { get; set; }

        public FrmDashboardUsuario()
        {
            InitializeComponent();
        }

        private void FrmDashboardUsuario_Load(object sender, EventArgs e)
        {
            this.Text = "Punto de Venta - Empleado";
        }

        private void btnGestionProductos_Click(object sender, EventArgs e)
        {
            FrmGestionProductos frm = new FrmGestionProductos();
            frm.ShowDialog();
        }

        private void btnRealizarPedido_Click(object sender, EventArgs e)
        {
            FrmRealizarPedido frm = new FrmRealizarPedido();

            frm.IdVendedorActual = this.IdUsuarioActual;

            frm.ShowDialog();
        }

        private void btnMisCompras_Click(object sender, EventArgs e)
        {
            using (FrmMisCompras frm = new FrmMisCompras())
            {
                frm.IdUsuarioActual = this.IdUsuarioActual;

                frm.ShowDialog();
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
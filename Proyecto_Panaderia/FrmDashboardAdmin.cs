using System;
using System.Drawing;
using System.Windows.Forms;

namespace Proyecto_Panaderia
{
    public partial class FrmDashboardAdmin : Form
    {
        public bool IsAdminLogin { get; set; }

        public int IdUsuarioActual { get; set; }

        public FrmDashboardAdmin()
        {
            InitializeComponent();
        }

        private void FrmDashboardAdmin_Load(object sender, EventArgs e)
        {
            this.Text = "Panel de Administrador - " + (IsAdminLogin ? "Acceso Total" : "Vista Restringida");

            if (!IsAdminLogin)
            {
                btnGestionEmpleados.Enabled = false; 
            }
        }

        private void btnGestionProductos_Click(object sender, EventArgs e)
        {
            FrmGestionProductos frm = new FrmGestionProductos();
            frm.ShowDialog(this);
        }

        private void btnGestionEmpleados_Click(object sender, EventArgs e)
        {
            FrmGestionEmpleados frm = new FrmGestionEmpleados();
            frm.ShowDialog(this);
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            FrmReportes frm = new FrmReportes();
            frm.ShowDialog(this);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
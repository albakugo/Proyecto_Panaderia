using System;
using System.Windows.Forms;

namespace Proyecto_Panaderia
{
    public partial class FrmInicio : Form
    {
        public FrmInicio()
        {
            InitializeComponent();
            Proyecto_Panaderia.Backend.Util.ImageHelper.InitCarpeta();
        }
        private void btnUsuario_Click(object sender, EventArgs e)
        {
            FrmLogin frm = new FrmLogin(false);
            frm.Show();

            this.Hide();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            FrmLogin frm = new FrmLogin(true);
            frm.Show();

            this.Hide();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FrmInicio_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
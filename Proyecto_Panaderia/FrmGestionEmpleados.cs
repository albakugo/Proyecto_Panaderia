using System;
using System.Windows.Forms;
using Proyecto_Panaderia.Backend.Modelo;
using Proyecto_Panaderia.Backend.Services; 

namespace Proyecto_Panaderia
{
    public partial class FrmGestionEmpleados : Form
    {
        private UserService svc = new UserService();

        public FrmGestionEmpleados()
        {
            InitializeComponent();
        }

        private void FrmGestionEmpleados_Load(object sender, EventArgs e)
        {
            // Configuración inicial del Grid
            dgvEmpleados.AutoGenerateColumns = true;

            // Configuración visual
            dgvEmpleados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmpleados.MultiSelect = false;
            dgvEmpleados.ReadOnly = true;
            dgvEmpleados.AllowUserToAddRows = false;

            CargarGrid();
        }

        // Llenar la tabla con los usuarios de la BD
        private void CargarGrid()
        {
            try
            {
                // 1. Obtenemos la lista de Usuarios
                var lista = svc.ObtenerTodos();

                // 2. Refrescamos el DataGridView
                dgvEmpleados.DataSource = null;
                dgvEmpleados.DataSource = lista;

                // OCULTAR COLUMNAS SENSIBLES O TÉCNICAS

                if (dgvEmpleados.Columns["Id"] != null)
                    dgvEmpleados.Columns["Id"].Visible = false;

                if (dgvEmpleados.Columns["Password"] != null)
                    dgvEmpleados.Columns["Password"].Visible = false;

                if (dgvEmpleados.Columns["PasswordHash"] != null)
                    dgvEmpleados.Columns["PasswordHash"].Visible = false;

                dgvEmpleados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la lista: " + ex.Message);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            FrmAgregarEmpleado frm = new FrmAgregarEmpleado();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CargarGrid();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvEmpleados.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, selecciona un usuario de la lista.");
                return;
            }

            // Obtenemos el objeto seleccionado y lo convertimos a clsUsuario
            var usuarioSeleccionado = dgvEmpleados.SelectedRows[0].DataBoundItem as clsUsuario;

            if (usuarioSeleccionado != null)
            {
                // Se lo pasamos a la ventana de Editar
                FrmEditarEmpleado frm = new FrmEditarEmpleado(usuarioSeleccionado);

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    CargarGrid();
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvEmpleados.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un empleado para eliminar.");
                return;
            }

            // Obtenemos el usuario a eliminar
            var user = dgvEmpleados.SelectedRows[0].DataBoundItem as clsUsuario;

            if (user != null)
            {
                if (MessageBox.Show($"¿Estás seguro de eliminar al usuario '{user.Usuario}'?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    if (svc.EliminarUsuario(user.Id))
                    {
                        MessageBox.Show("Usuario eliminado correctamente.");
                        CargarGrid();
                    }
                }
            }
        }
        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            CargarGrid();
        }
    }
}
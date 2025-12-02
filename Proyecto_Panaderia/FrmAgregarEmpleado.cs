using System;
using System.Windows.Forms;
using Proyecto_Panaderia.Backend.Modelo;
using Proyecto_Panaderia.Backend.Services;

namespace Proyecto_Panaderia
{
    public partial class FrmAgregarEmpleado : Form
    {
        private UserService svc = new UserService();

        public FrmAgregarEmpleado()
        {
            InitializeComponent();
        }

        private void FrmAgregarEmpleado_Load(object sender, EventArgs e)
        {
            // Configurar el ComboBox de Roles
            cmbRol.Items.Clear();
            cmbRol.Items.Add("ADMIN");
            cmbRol.Items.Add("EMPLEADO");
            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList; 
            cmbRol.SelectedIndex = 1; 
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // 1. Validaciones
            if (string.IsNullOrWhiteSpace(txtNombreCompleto.Text) ||
                string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios.", "Faltan datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbRol.SelectedItem == null)
            {
                MessageBox.Show("Debes seleccionar un Rol.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 2. Crear el objeto Usuario
                clsUsuario nuevoUsuario = new clsUsuario();
                nuevoUsuario.NombreCompleto = txtNombreCompleto.Text.Trim(); 
                nuevoUsuario.Usuario = txtUsuario.Text.Trim();
                nuevoUsuario.Email = txtEmail.Text.Trim();
                nuevoUsuario.Rol = cmbRol.SelectedItem.ToString();
                string passwordPlana = txtPassword.Text.Trim();

                // 3. Guardar en Base de Datos
                if (svc.AgregarUsuario(nuevoUsuario, passwordPlana))
                {
                    MessageBox.Show("Usuario registrado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK; 
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
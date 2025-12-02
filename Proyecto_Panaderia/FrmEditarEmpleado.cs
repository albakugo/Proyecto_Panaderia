using System;
using System.Windows.Forms;
using Proyecto_Panaderia.Backend.Modelo;
using Proyecto_Panaderia.Backend.Services;

namespace Proyecto_Panaderia
{
    public partial class FrmEditarEmpleado : Form
    {
        private UserService svc = new UserService();
        private clsUsuario _usuario;

        public FrmEditarEmpleado(clsUsuario usuarioEditar)
        {
            InitializeComponent();
            _usuario = usuarioEditar;
        }

        private void FrmEditarEmpleado_Load(object sender, EventArgs e)
        {
            // 1. Configurar Roles
            if (cmbRol.Items.Count == 0)
            {
                cmbRol.Items.Add("ADMIN");
                cmbRol.Items.Add("EMPLEADO");
            }
            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;

            // 2. Cargar Datos
            if (_usuario != null)
            {
                txtNombreCompleto.Text = _usuario.NombreCompleto;
                txtUsuario.Text = _usuario.Usuario;
                txtEmail.Text = _usuario.Email;

                if (cmbRol.Items.Contains(_usuario.Rol))
                    cmbRol.SelectedItem = _usuario.Rol;
                else
                    cmbRol.SelectedIndex = 0;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // 1. Validaciones de Campos Vacíos
            if (string.IsNullOrWhiteSpace(txtNombreCompleto.Text) ||
                string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Todos los campos (Nombre, Usuario, Email) son obligatorios.", "Faltan datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // VALIDACIÓN DE DUPLICADOS
            string usuario = txtUsuario.Text.Trim();
            string email = txtEmail.Text.Trim();

            int idActual = (_usuario != null) ? _usuario.Id : 0;

            if (svc.ExisteUsuario(usuario, email, idActual))
            {
                MessageBox.Show("El nombre de usuario o el correo electrónico ya están en uso por otra persona.\n\nPor favor verifica los datos.",
                                "Duplicado Detectado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }

            try
            {
                // 3. Actualizar objeto en memoria
                if (_usuario != null)
                {
                    _usuario.NombreCompleto = txtNombreCompleto.Text.Trim();
                    _usuario.Usuario = usuario;
                    _usuario.Email = email;
                    _usuario.Rol = cmbRol.Text;

                    // 4. Guardar en BD
                    if (svc.ActualizarUsuario(_usuario))
                    {
                        MessageBox.Show("Usuario actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al actualizar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
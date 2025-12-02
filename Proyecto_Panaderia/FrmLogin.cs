using System;
using System.Windows.Forms;
using Proyecto_Panaderia.Backend.Services;
using Proyecto_Panaderia.Backend.Modelo;

namespace Proyecto_Panaderia
{
    public partial class FrmLogin : Form
    {
        // Esta variable nos dice en qué "puerta" entró el usuario 
        private bool isAdminMode;

        public FrmLogin(bool isAdminMode)
        {
            InitializeComponent();
            this.isAdminMode = isAdminMode;

            this.Text = isAdminMode ? "Acceso Administrativo" : "Acceso de Empleados";
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            // Validar campos vacíos
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Por favor, ingrese usuario y contraseña.", "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var svc = new LoginService();

                // Verificar credenciales en la Base de Datos
                var user = svc.ValidarIngreso(txtUsuario.Text.Trim(), txtPassword.Text.Trim());

                if (user == null)
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.", "Error de Autenticación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // VALIDACIÓN DE SEGURIDAD CRUZADA (DISTINGUIR EN LOS ROLES)

                if (isAdminMode)
                {
                    if (user.Rol == "ADMIN")
                    {
                        var dash = new FrmDashboardAdmin();
                        dash.IsAdminLogin = true;
                        dash.IdUsuarioActual = user.Id;

                        this.Hide();
                        dash.ShowDialog();
                        Application.Exit();
                    }
                    else
                    {
                        MessageBox.Show($"El usuario '{user.Usuario}' no tiene permisos de Administrador.\n\nPor favor ingresa por el acceso de Empleados.",
                                        "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else 
                {
                    if (user.Rol == "ADMIN")
                    {
                        MessageBox.Show($"El usuario '{user.Usuario}' es Administrador.\n\nPor seguridad, debes usar el botón 'Administrador' en la pantalla principal.",
                                        "Acceso Incorrecto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        var dash = new FrmDashboardUsuario();
                        dash.IsAdminLogin = false;
                        dash.IdUsuarioActual = user.Id;

                        this.Hide();
                        dash.ShowDialog();
                        Application.Exit();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al intentar iniciar sesión: " + ex.Message, "Error del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            FrmInicio inicio = new FrmInicio();
            inicio.Show();
            this.Close();
        }

        private void FrmLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
using System;
using System.Drawing;
using System.Windows.Forms;
using RestauranteReservas.Datos;

namespace RestauranteReservas.Presentacion
{
    public partial class FrmRegistro : Form
    {
        public FrmRegistro()
        {
            InitializeComponent();
            txtClave.PasswordChar = '●';
            txtConfirmarClave.PasswordChar = '●';
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = string.Empty;

            string nombre = txtNombre.Text.Trim();
            string telefono = txtTelefono.Text.Trim();
            string correo = txtCorreo.Text.Trim();
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text;
            string confirmarClave = txtConfirmarClave.Text;

            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(correo) ||
                string.IsNullOrWhiteSpace(usuario) ||
                string.IsNullOrWhiteSpace(clave) ||
                string.IsNullOrWhiteSpace(confirmarClave))
            {
                lblMensaje.Text = "Complete todos los campos obligatorios.";
                lblMensaje.ForeColor = Color.Red;
                return;
            }

            if (clave != confirmarClave)
            {
                lblMensaje.Text = "Las contraseñas no coinciden.";
                lblMensaje.ForeColor = Color.Red;
                txtConfirmarClave.Clear();
                txtConfirmarClave.Focus();
                return;
            }

            try
            {
                var res = UsuarioDatos.RegistrarCliente(nombre, usuario, clave, telefono, correo);
                if (res.Exito)
                {
                    MessageBox.Show("Cliente registrado correctamente. Ya puede iniciar sesión.",
                        "Registro exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
                else
                {
                    lblMensaje.Text = res.Mensaje;
                    lblMensaje.ForeColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al registrar: " + ex.Message;
                lblMensaje.ForeColor = Color.Red;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
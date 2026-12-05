using RestauranteReservas.Datos;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace RestauranteReservas.Presentacion
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
            txtContrasenia.PasswordChar = '●';
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasenia = txtContrasenia.Text;

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contrasenia))
            {
                lblMensaje.Text = "Complete todos los campos";
                lblMensaje.ForeColor = Color.Orange;
                return;
            }

            try
            {
                UsuarioDatos.ResultadoLogin resultado = UsuarioDatos.ValidarLogin(usuario, contrasenia);

                if (resultado.Exito)
                {
                    lblMensaje.Text = string.Empty;
                    Hide();

                    using (var frmPlano = new FrmPlano(resultado.Id))
                    {
                        // ✅ Pasamos si es administrador al formulario principal
                        frmPlano.EsAdministrador = (resultado.Rol == "Administrador");
                        frmPlano.ShowDialog();
                    }

                    Show();
                    txtContrasenia.Clear();
                    txtUsuario.Focus();
                }
                else
                {
                    string mensaje = resultado.Mensaje;
                    if (mensaje.Contains("MySQL", StringComparison.OrdinalIgnoreCase) ||
                        mensaje.Contains("Unable to connect", StringComparison.OrdinalIgnoreCase) ||
                        mensaje.Contains("Connect", StringComparison.OrdinalIgnoreCase))
                    {
                        mensaje = "No se pudo conectar con la base de datos. Verifique que el servicio de MySQL esté iniciado.";
                    }

                    lblMensaje.Text = mensaje;
                    lblMensaje.ForeColor = Color.Red;
                    txtContrasenia.Clear();
                    txtContrasenia.Focus();
                }
            }
            catch (Exception)
            {
                lblMensaje.Text = "No se pudo conectar con la base de datos. Verifique que el servicio de MySQL esté iniciado.";
                lblMensaje.ForeColor = Color.Red;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtUsuario_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtContrasenia.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtContrasenia_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnIngresar.PerformClick();
                e.SuppressKeyPress = true;
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            FrmRegistro registro = new FrmRegistro();
            registro.ShowDialog();
        }
    }
}

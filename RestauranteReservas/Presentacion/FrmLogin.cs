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
            DisenarLogin();
            txtContrasenia.PasswordChar = '●';
        }

        private void DisenarLogin()
        {
            EstiloRestaurante.Aplicar(this);
            ClientSize = new Size(850, 510);
            var lateral = new Panel { Location = Point.Empty, Size = new Size(325,510), BackColor = EstiloRestaurante.Cafe };
            var marca = EstiloRestaurante.Texto("EL SABOR\nDE NIDIA", 30, 55, 270, 120, 30, Color.White, true);
            lateral.Controls.Add(marca);
            lateral.Controls.Add(EstiloRestaurante.Texto("TRADICIÓN COSTARRICENSE", 32, 190, 270, 40, 12, EstiloRestaurante.Oro, true));
            var foto = new PictureBox { Location = new Point(32,245), Size = new Size(260,175), SizeMode = PictureBoxSizeMode.Zoom, Image = Properties.Resources.WhatsApp_Image_2026_12_05_at_12_27_41_AM_png };
            lateral.Controls.Add(foto);
            lateral.Controls.Add(EstiloRestaurante.Texto("Sistema de reservas  •  2026",32,450,270,35,10,Color.White));
            Controls.Add(lateral);
            lblTitulo.Text = "¡Bienvenido!"; lblTitulo.Location = new Point(370,38); lblTitulo.Font = new Font("Segoe UI",26,FontStyle.Bold);
            Controls.Add(EstiloRestaurante.Texto("Ingresa a tu cuenta para continuar",373,95,425,35,12,EstiloRestaurante.Cafe));
            lblUsuario.Location = new Point(375,145); txtUsuario.Location = new Point(375,174); txtUsuario.Size = new Size(420,35);
            lblContrasenia.Location = new Point(375,222); txtContrasenia.Location = new Point(375,251); txtContrasenia.Size = new Size(420,35);
            lblMensaje.AutoSize = false; lblMensaje.Location = new Point(375,290); lblMensaje.Size = new Size(420,65);
            btnIngresar.Text = "Iniciar sesión"; btnIngresar.Location = new Point(375,360); btnIngresar.Size = new Size(420,48);
            btnRegistrar.Location = new Point(375,425); btnRegistrar.Size = new Size(205,40);
            btnCancelar.Location = new Point(590,425); btnCancelar.Size = new Size(205,40);
            AcceptButton = btnIngresar;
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

                    using (var frmPlano = new FrmPlano(resultado.Id, resultado.Nombre))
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
                        mensaje = "No se pudo conectar con la base de datos. Verifique el servicio MySQL, puerto y contraseña. " + resultado.Mensaje;
                    }

                    lblMensaje.Text = mensaje;
                    lblMensaje.ForeColor = Color.Red;
                    txtContrasenia.Clear();
                    txtContrasenia.Focus();
                }
            }
            catch (Exception ex)
            {
                Show();
                lblMensaje.Text = ex.Message;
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

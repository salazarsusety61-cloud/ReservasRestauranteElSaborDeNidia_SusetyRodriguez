using RestauranteReservas.Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RestauranteReservas.Presentacion
{
    public partial class FrmMisReservas : Form
    {
        public FrmMisReservas()
        {
            InitializeComponent();
        }

        private void dgvReservas_CellClick(object sender, EventArgs e)
        {

        }
        private int usuarioActualId; // Asignas este valor al abrir la ventana
        private int usuarioIdConectado;

        private void CargarReservas()
        {
            dgvReservas.DataSource = ReservaDatos.ListarPorUsuario(usuarioActualId);
        }

        private void btnVerDetalle_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Aquí se mostrará el detalle y la factura de la reserva seleccionada.", "Ver Detalle");
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que quieres cancelar esta reserva?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                MessageBox.Show("Reserva cancelada correctamente.", "Éxito");
            }
        }

        private void FrmMisReservas_Load(object sender, EventArgs e)
        {
            // Trae SOLO las del usuario que inició sesión:
            var reservas = ReservaDatos.ListarPorUsuario(usuarioIdConectado);

        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close(); // Cierra esta ventana y vuelve al plan
        }

        private void dgvReservas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

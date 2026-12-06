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
        public FrmMisReservas() : this(0) { }
        public FrmMisReservas(int usuarioId)
        {
            _usuarioId = usuarioId;
            InitializeComponent();
            Shown += (s, e) => EstiloRestaurante.Aplicar(this);
            dgvReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservas.ReadOnly = true;
            dgvReservas.AllowUserToAddRows = false;
        }

        private void dgvReservas_CellClick(object sender, EventArgs e)
        {

        }
        private int usuarioActualId; // Asignas este valor al abrir la ventana
        private int usuarioIdConectado;
        private int _usuarioId;
        private readonly string _rol;
        private void CargarReservas()
        {
            try
            {
                // Obtenemos las reservas del usuario que inició sesión
                var lista = ReservaDatos.ListarPorUsuario(_usuarioId);

                // Limpiamos lo que haya antes
                dgvReservas.DataSource = null;

                // Mostramos la lista en la tabla
                dgvReservas.DataSource = lista;

                // Opcional: Ajustamos los encabezados para que se vean bonito
                dgvReservas.AutoGenerateColumns = true;
                dgvReservas.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar reservas: " + ex.Message);
                
            }
        }
        private void btnVerDetalle_Click(object sender, EventArgs e)
        {
            // Primero verificamos si hay una fila seleccionada
            if (dgvReservas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, selecciona una reserva de la lista primero.",
                    "Seleccionar reserva", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // Obtenemos el ID de la reserva seleccionada
                var filaSeleccionada = dgvReservas.SelectedRows[0];
                int reservaId = Convert.ToInt32(filaSeleccionada.Cells["Id"].Value);

                // Abrimos la factura o el detalle de la reserva
                using (var frmFactura = new FrmFactura(reservaId))
                {
                    frmFactura.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el detalle: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
                if (dgvReservas.CurrentRow?.DataBoundItem is not ReservaDatos.FilaReserva r || r.UsuarioId != _usuarioId || r.Estado != "Confirmada") return;
                var resultado = ReservaDatos.CambiarEstado(r.Id, "Cancelada");
                MessageBox.Show(resultado.Exito ? "Reserva cancelada correctamente." : resultado.Mensaje);
                CargarReservas();
            }
        }

        private void FrmMisReservas_Load(object sender, EventArgs e)
        {
            CargarReservas();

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

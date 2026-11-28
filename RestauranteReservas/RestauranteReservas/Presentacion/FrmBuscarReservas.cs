using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using RestauranteReservas.Datos;

namespace RestauranteReservas.Presentacion
{
    public partial class FrmBuscarReservas : Form
    {
        private readonly int _usuarioId;
        private readonly string _rol;
        private List<ReservaDatos.FilaReserva> _resultadosActuales = new List<ReservaDatos.FilaReserva>();

        public FrmBuscarReservas() : this(0, "Administrador")
        {
        }

        public FrmBuscarReservas(int usuarioId, string rol)
        {
            _usuarioId = usuarioId;
            _rol = rol ?? "Cliente";
            InitializeComponent();
            ConfigurarGrid();
        }

        private void ConfigurarGrid()
        {
            dgvReservas.AutoGenerateColumns = false;
            dgvReservas.Columns.Clear();

            dgvReservas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                DataPropertyName = "Id",
                HeaderText = "ID",
                Width = 50
            });
            dgvReservas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "NombreCliente",
                DataPropertyName = "NombreCliente",
                HeaderText = "Cliente",
                Width = 140
            });
            dgvReservas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "NumeroMesa",
                DataPropertyName = "NumeroMesa",
                HeaderText = "Mesa",
                Width = 65
            });
            dgvReservas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Fecha",
                DataPropertyName = "Fecha",
                HeaderText = "Fecha",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" },
                Width = 95
            });
            dgvReservas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "HoraInicio",
                DataPropertyName = "HoraInicio",
                HeaderText = "Inicio",
                Width = 70
            });
            dgvReservas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "HoraFin",
                DataPropertyName = "HoraFin",
                HeaderText = "Fin",
                Width = 70
            });
            dgvReservas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CantidadPersonas",
                DataPropertyName = "CantidadPersonas",
                HeaderText = "Pers.",
                Width = 55
            });
            dgvReservas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Estado",
                DataPropertyName = "Estado",
                HeaderText = "Estado",
                Width = 95
            });
        }

        private void FrmBuscarReservas_Load(object sender, EventArgs e)
        {
            BuscarReservas();
        }

        private void BuscarReservas()
        {
            try
            {
                string filtroCliente = txtNombreCliente.Text.Trim();
                var lista = ReservaDatos.Listar(string.IsNullOrEmpty(filtroCliente) ? null : filtroCliente);

                if (!string.Equals(_rol, "Administrador", StringComparison.OrdinalIgnoreCase) && _usuarioId > 0)
                {
                    lista = lista.Where(r => r.UsuarioId == _usuarioId).ToList();
                }

                if (!chkTodasFechas.Checked)
                {
                    DateTime fechaBuscada = dtpFecha.Value.Date;
                    lista = lista.Where(r => r.Fecha.Date == fechaBuscada).ToList();
                }

                if (!string.IsNullOrWhiteSpace(txtMesa.Text) && int.TryParse(txtMesa.Text.Trim(), out int numMesa))
                {
                    lista = lista.Where(r => r.NumeroMesa == numMesa).ToList();
                }

                _resultadosActuales = lista;
                dgvReservas.DataSource = null;
                dgvReservas.DataSource = _resultadosActuales;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar reservas: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private ReservaDatos.FilaReserva? ObtenerReservaSeleccionada()
        {
            if (dgvReservas.CurrentRow == null) return null;
            return dgvReservas.CurrentRow.DataBoundItem as ReservaDatos.FilaReserva;
        }

        private void btnBuscar_Click(object sender, EventArgs e) => BuscarReservas();

        private void txtNombreCliente_TextChanged(object sender, EventArgs e) => BuscarReservas();

        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {
            if (!chkTodasFechas.Checked) BuscarReservas();
        }

        private void chkTodasFechas_CheckedChanged(object sender, EventArgs e) => BuscarReservas();

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombreCliente.Clear();
            txtMesa.Clear();
            chkTodasFechas.Checked = true;
            dtpFecha.Value = DateTime.Today;
            BuscarReservas();
        }

        private void btnVerDetalle_Click(object sender, EventArgs e)
        {
            var sel = ObtenerReservaSeleccionada();
            if (sel == null)
            {
                MessageBox.Show("Seleccione una reserva.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var detalles = DetalleOrdenDatos.ListarPorReserva(sel.Id);
            var sb = new StringBuilder();
            sb.AppendLine($"Reserva #{sel.Id} | Cliente: {sel.NombreCliente}");
            sb.AppendLine($"Mesa: {sel.NumeroMesa} | Fecha: {sel.Fecha:yyyy-MM-dd}");
            sb.AppendLine($"Horario: {sel.HoraInicio:hh\\:mm} - {sel.HoraFin:hh\\:mm} | Estado: {sel.Estado}");
            sb.AppendLine($"Personas: {sel.CantidadPersonas}");
            if (!string.IsNullOrWhiteSpace(sel.Observaciones))
                sb.AppendLine($"Observaciones: {sel.Observaciones}");

            sb.AppendLine("\nOrden asociada:");
            if (detalles.Count == 0)
            {
                sb.AppendLine("  (Sin platos ordenados)");
            }
            else
            {
                foreach (var d in detalles)
                {
                    sb.AppendLine($"  - {d.PlatoNombre} x{d.Cantidad} @ ₡{d.PrecioUnitario:N2} = ₡{d.Importe:N2}");
                }
            }

            MessageBox.Show(sb.ToString(), "Detalle de Reserva", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            var sel = ObtenerReservaSeleccionada();
            if (sel == null)
            {
                MessageBox.Show("Seleccione una reserva para modificar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var frm = new FrmReserva(sel.UsuarioId, sel.NombreCliente))
            {
                frm.MesaSeleccionadaId = sel.MesaId;
                frm.MesaNumero = sel.NumeroMesa;
                frm.FechaInicial = sel.Fecha;
                frm.HoraInicioInicial = sel.HoraInicio;
                frm.HoraFinInicial = sel.HoraFin;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    BuscarReservas();
                }
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            var sel = ObtenerReservaSeleccionada();
            if (sel == null)
            {
                MessageBox.Show("Seleccione una reserva para cancelar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string msg = $"¿Desea cancelar la reserva de la mesa #{sel.NumeroMesa} el {sel.Fecha:yyyy-MM-dd} de {sel.HoraInicio:hh\\:mm} a {sel.HoraFin:hh\\:mm}?";
            if (MessageBox.Show(msg, "Confirmar cancelación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var res = ReservaDatos.CambiarEstado(sel.Id, "Cancelada");
                if (res.Exito)
                {
                    MessageBox.Show("Reserva cancelada. La mesa queda libre en ese rango.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BuscarReservas();
                }
                else
                {
                    MessageBox.Show(res.Mensaje, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            var sel = ObtenerReservaSeleccionada();
            if (sel == null)
            {
                MessageBox.Show("Seleccione una reserva para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string msg = $"¿Eliminar permanentemente la reserva de la mesa #{sel.NumeroMesa} el {sel.Fecha:yyyy-MM-dd} ({sel.HoraInicio:hh\\:mm} - {sel.HoraFin:hh\\:mm}) y su orden asociada?";
            if (MessageBox.Show(msg, "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                var res = ReservaDatos.EliminarConDetalle(sel.Id);
                if (res.Exito)
                {
                    MessageBox.Show("Reserva eliminada junto con su detalle.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BuscarReservas();
                }
                else
                {
                    MessageBox.Show(res.Mensaje, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e) => Close();
    }
}
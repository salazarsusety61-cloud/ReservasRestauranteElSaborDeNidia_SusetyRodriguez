using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using RestauranteReservas.Datos;
using RestauranteReservas.Entidades;
using System.Text;

namespace RestauranteReservas.Presentacion
{
    public partial class FrmGestionReservas : Form
    {
        public FrmGestionReservas()
        {
            InitializeComponent();
            Shown += (s, e) => EstiloRestaurante.Aplicar(this);
            ConfigurarGrid();
            CargarReservas();
        }

        private void ConfigurarGrid()
        {
            dgvReservas.AutoGenerateColumns = false;
            dgvReservas.ReadOnly = true;
            dgvReservas.AllowUserToAddRows = false;
            dgvReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservas.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

            dgvReservas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "N° Reserva",
                DataPropertyName = "Id",
                Width = 80
            });

            dgvReservas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Mesa",
                HeaderText = "Mesa",

                DataPropertyName = "NumeroMesa",
                Width = 70
            });

            dgvReservas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Fecha",
                HeaderText = "Fecha",
                DataPropertyName = "Fecha",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
            });

            dgvReservas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Hora",
                HeaderText = "Hora",
                DataPropertyName = "HoraInicio",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "hh\\:mm" }
            });

            dgvReservas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Personas",
                HeaderText = "Personas",
                DataPropertyName = "CantidadPersonas",
                Width = 80
            });

            dgvReservas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Estado",
                HeaderText = "Estado",
                DataPropertyName = "Estado",
                Width = 120
            });
        }

        private void CargarReservas()
        {
            try
            {
                dgvReservas.DataSource = null;
                var lista = ReservaDatos.ListarTodas();
                dgvReservas.DataSource = lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar reservas: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int? ObtenerIdSeleccionado()
        {
            if (dgvReservas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una reserva primero.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }
            return Convert.ToInt32(dgvReservas.SelectedRows[0].Cells["Id"].Value);
        }

        private string ObtenerEstadoSeleccionado()
        {
            if (dgvReservas.SelectedRows.Count == 0) return "";
            return dgvReservas.SelectedRows[0].Cells["Estado"].Value.ToString() ?? "";
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            var id = ObtenerIdSeleccionado();
            if (id == null) return;

            if (ObtenerEstadoSeleccionado() == "Cancelada")
            {
                MessageBox.Show("Esta reserva ya está cancelada.", "Información");
                return;
            }

            var confirmar = MessageBox.Show(
                "¿Está seguro de cancelar esta reserva?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmar == DialogResult.Yes)
            {
                try
                {
                    var resultado = ReservaDatos.CambiarEstado(id.Value, "Cancelada");
                    if (!resultado.Exito) { MessageBox.Show(resultado.Mensaje); return; }
                    MessageBox.Show("Reserva cancelada correctamente.", "Éxito");
                    CargarReservas();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error");
                }
            }
        }

        private void btnCompletada_Click(object sender, EventArgs e)
        {
            var id = ObtenerIdSeleccionado();
            if (id == null) return;

            if (ObtenerEstadoSeleccionado() == "Completada")
            {
                MessageBox.Show("Esta reserva ya está completada.", "Información");
                return;
            }

            try
            {
                var resultado = ReservaDatos.CambiarEstado(id.Value, "Completada");
                    if (!resultado.Exito) { MessageBox.Show(resultado.Mensaje); return; }
                MessageBox.Show("Reserva marcada como completada.", "Éxito");
                CargarReservas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error");
            }
        }

        private void btnFactura_Click(object sender, EventArgs e)
        {
            var id = ObtenerIdSeleccionado();
            if (id == null) return;

            try
            {
                var frmFactura = new FrmFactura(id.Value);
                frmFactura.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir factura: " + ex.Message, "Error");
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}

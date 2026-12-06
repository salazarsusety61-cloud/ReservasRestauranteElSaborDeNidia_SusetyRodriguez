using System;
using System.Linq;
using System.Windows.Forms;
using RestauranteReservas.Datos;

namespace RestauranteReservas.Presentacion
{
    public partial class FrmCocina : Form
    {
        public FrmCocina()
        {
            InitializeComponent();
            panelTop.Dock = DockStyle.Top;
            panelTop.Height = 65;
            lblFecha.Text = "Fecha:";
            lblFecha.Location = new System.Drawing.Point(15, 16);
            panelTop.BringToFront();
            dgvOrdenes.Dock = DockStyle.Fill;
            dtpFecha.Value = DateTime.Today;
            Shown += (s, e) => EstiloRestaurante.Aplicar(this);

            dtpFecha.ValueChanged += (_, _) => CargarOrdenes();
            btnActualizar.Click += (_, _) => CargarOrdenes();
            Load += (_, _) => CargarOrdenes();
        }

        private void CargarOrdenes()
        {
            try
            {
                var datos = CocinaDatos.ListarOrdenesPorFecha(dtpFecha.Value.Date)
                    .Select(x => new
                    {
                        Hora = x.HoraLlegada.ToString(@"hh\:mm"),
                        Mesa = $"Mesa #{x.NumeroMesa}",
                        Cliente = x.Cliente,
                        Plato = x.Plato,
                        Cantidad = x.Cantidad,
                        Observaciones = x.Observaciones
                    })
                    .ToList();

                dgvOrdenes.DataSource = datos;
                lblResumen.Text = $"Platos programados: {datos.Sum(d => d.Cantidad)} ({datos.Count} líneas)";
            }
            catch (Exception ex)
            {
                dgvOrdenes.DataSource = null;
                lblResumen.Text = "Error al cargar pedidos";
                MessageBox.Show(ex.Message, "Error de cocina", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
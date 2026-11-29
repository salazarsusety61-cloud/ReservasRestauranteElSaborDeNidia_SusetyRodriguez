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

            dtpFecha.ValueChanged += (_, _) => CargarOrdenes();
            btnActualizar.Click += (_, _) => CargarOrdenes();
            Load += (_, _) => CargarOrdenes();
        }

        private void CargarOrdenes()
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
    }
}
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using RestauranteReservas.Datos;

namespace RestauranteReservas.Presentacion
{
    public partial class FrmPlano : Form
    {
        private readonly ToolTip _toolTipMesas = new ToolTip();

        // 🔴 ELIMINAMOS los colores fijos de aquí
        // En su lugar guardamos la configuración cargada
        private Entidades.Configuracion _config;

        public FrmPlano()
        {
            InitializeComponent();
        }

        private void FrmPlano_Load(object sender, EventArgs e)
        {
            //  Cargamos TODO desde tu tabla configuracion
            _config = ConfiguracionDatos.ObtenerActual();

            ConfigurarValoresIniciales();
            ConstruirLeyenda();
            DibujarElementosFijos();
            CargarPlano();
        }

        private void ConfigurarValoresIniciales()
        {
            dtpFecha.Value = DateTime.Today;
            dtpHoraInicio.Value = DateTime.Today.Add(_config.HoraApertura);
            dtpHoraFin.Value = DateTime.Today.Add(_config.HoraCierre);

            dtpFecha.ValueChanged += (_, _) => CargarPlano();
            dtpHoraInicio.ValueChanged += (_, _) => CargarPlano();
            dtpHoraFin.ValueChanged += (_, _) => CargarPlano();
            btnRefrescar.Click += (_, _) => CargarPlano();

            //  Aplicamos el color de fondo desde la configuración
            pnlPlano.BackColor = ColorTranslator.FromHtml(_config.ColorFondo);

            //  Actualizamos el título con el nombre del restaurante
            Text = $"{_config.NombreRestaurante} — Plano del Restaurante";
        }

        private void ConstruirLeyenda()
        {
            pnlLeyenda.Controls.Clear();

            pnlLeyenda.Location = new Point(12, 380);
            pnlLeyenda.Size = new Size(210, 160);

            var lblTitulo = new Label
            {
                Text = "Leyenda de Estados",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(12, 12),
                AutoSize = true
            };
            pnlLeyenda.Controls.Add(lblTitulo);

            //  Usamos los colores de la base de datos
            var colorDisp = ColorTranslator.FromHtml(_config.ColorDisponible);
            var colorOcup = ColorTranslator.FromHtml(_config.ColorOcupada);
            var colorFuera = ColorTranslator.FromHtml(_config.ColorFueraServicio);

            AgregarItemLeyenda(1, "Disponible", colorDisp, 48);
            AgregarItemLeyenda(2, "Ocupada", colorOcup, 88);
            AgregarItemLeyenda(3, "Fuera de servicio", colorFuera, 128);
        }

        private void AgregarItemLeyenda(int indice, string texto, Color color, int top)
        {
            var muestra = new Panel
            {
                BackColor = color,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(14, top),
                Size = new Size(24, 24)
            };

            var etiqueta = new Label
            {
                Text = texto,
                Location = new Point(46, top + 3),
                AutoSize = true
            };
            pnlLeyenda.Controls.Add(muestra);
            pnlLeyenda.Controls.Add(etiqueta);
        }

        private void DibujarElementosFijos()
        {
            var elementos = new[]
            {
                new { Texto = "ENTRADA", X = 20,  Y = 20,  W = 140, H = 36 },
                new { Texto = "BARRA",   X = 560, Y = 20,  W = 170, H = 42 },
                new { Texto = "COCINA",  X = 560, Y = 490, W = 170, H = 48 }
            };

            foreach (var el in elementos)
            {
                var lbl = new Label
                {
                    Text = el.Texto,
                    TextAlign = ContentAlignment.MiddleCenter,
                    BackColor = el.Texto == "BARRA" ? Color.BurlyWood :
                                el.Texto == "COCINA" ? Color.Gainsboro : Color.LightSteelBlue,
                    BorderStyle = BorderStyle.FixedSingle,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Location = new Point(el.X, el.Y),
                    Size = new Size(el.W, el.H),
                    Tag = "FIJO"
                };
                pnlPlano.Controls.Add(lbl);
            }
        }

        private void CargarPlano()
        {
            try
            {
                var controlesMesas = pnlPlano.Controls.OfType<Control>()
                    .Where(c => c.Tag is not string s || s != "FIJO")
                    .ToList();

                foreach (var ctrl in controlesMesas)
                {
                    pnlPlano.Controls.Remove(ctrl);
                    ctrl.Dispose();
                }

                var mesas = MesaDatos.ListarTodas();
                var reservasDia = ReservaDatos.ListarPorFecha(dtpFecha.Value.Date)
                    .Where(r => !string.Equals(r.Estado, "Cancelada", StringComparison.OrdinalIgnoreCase))
                    .ToList();

                TimeSpan inicioSel = dtpHoraInicio.Value.TimeOfDay;
                TimeSpan finSel = dtpHoraFin.Value.TimeOfDay;

                //  Cargamos los colores una sola vez
                var colorDisponible = ColorTranslator.FromHtml(_config.ColorDisponible);
                var colorOcupada = ColorTranslator.FromHtml(_config.ColorOcupada);
                var colorFueraServicio = ColorTranslator.FromHtml(_config.ColorFueraServicio);

                foreach (var mesa in mesas)
                {
                    var reservasMesa = reservasDia.Where(r => r.MesaId == mesa.Id).ToList();

                    bool estaOcupada = reservasMesa.Any(r =>
                        inicioSel < r.HoraFin && finSel > r.HoraInicio);

                    string estado;
                    Color colorEstado;

                    if (mesa.FueraServicio)
                    {
                        estado = "Fuera de servicio";
                        colorEstado = colorFueraServicio;
                    }
                    else if (estaOcupada)
                    {
                        estado = "Ocupada";
                        colorEstado = colorOcupada;
                    }
                    else
                    {
                        estado = "Disponible";
                        colorEstado = colorDisponible;
                    }

                    Size tamano = string.Equals(mesa.Forma, "rectangular", StringComparison.OrdinalIgnoreCase)
                        ? new Size(130, 75)
                        : string.Equals(mesa.Forma, "cuadrada", StringComparison.OrdinalIgnoreCase)
                            ? new Size(85, 85)
                            : new Size(90, 90);

                    var btnMesa = new Button
                    {
                        Text = $"Mesa {mesa.Numero}\n({mesa.Capacidad} pers.)\n{estado}",
                        BackColor = colorEstado,
                        FlatStyle = FlatStyle.Flat,
                        Location = new Point(mesa.PosicionX, mesa.PosicionY),
                        Size = tamano,
                        Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                        Cursor = mesa.FueraServicio ? Cursors.No : Cursors.Hand
                    };

                    if (string.Equals(mesa.Forma, "redonda", StringComparison.OrdinalIgnoreCase))
                    {
                        var path = new GraphicsPath();
                        path.AddEllipse(0, 0, btnMesa.Width, btnMesa.Height);
                        btnMesa.Region = new Region(path);
                    }

                    string tooltipTexto = reservasMesa.Count == 0
                        ? $"Mesa #{mesa.Numero} (Cap. {mesa.Capacidad}) - Sin reservas hoy"
                        : $"Mesa #{mesa.Numero} (Cap. {mesa.Capacidad}) - Reservas hoy:\n" +
                          string.Join("\n", reservasMesa.Select(r =>
                              $"• {r.HoraInicio:hh\\:mm} a {r.HoraFin:hh\\:mm} ({r.Estado})"));

                    _toolTipMesas.SetToolTip(btnMesa, tooltipTexto);
                    btnMesa.Click += (_, _) => ManejarClicMesa(mesa, estado, reservasMesa);
                    pnlPlano.Controls.Add(btnMesa);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el plano: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ManejarClicMesa(MesaDatos.FilaMesa mesa, string estado, List<ReservaDatos.FilaReserva> reservasMesa)
        {
            if (mesa.FueraServicio)
            {
                MessageBox.Show($"La mesa #{mesa.Numero} está fuera de servicio y no puede seleccionarse.",
                    "Mesa no disponible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ocupadosTexto = reservasMesa.Count == 0
                ? "Ninguno (toda el día disponible)"
                : string.Join(", ", reservasMesa.Select(r => $"{r.HoraInicio:hh\\:mm} - {r.HoraFin:hh\\:mm}"));

            if (string.Equals(estado, "Ocupada", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    $"La mesa #{mesa.Numero} está ocupada en el rango seleccionado.\nRangos ocupados hoy: {ocupadosTexto}",
                    "Mesa ocupada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MessageBox.Show(
                $"Mesa #{mesa.Numero} disponible.\nRangos ocupados hoy: {ocupadosTexto}",
                "Seleccionar mesa", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void pnlPlano_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlLeyenda_Paint(object sender, PaintEventArgs e)
        {

        }

        private void toolStripEdicion_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {

        }

        private void pnlControles_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {

        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {

        }

        private void lblAyuda_Click(object sender, EventArgs e)
        {

        }

        private void btnCerrarEdicion_Click(object sender, EventArgs e)
        {

        }

        private void dtpHoraFin_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dtpHoraInicio_ValueChanged(object sender, EventArgs e)
        {

        }

        private void lblFecha_Click(object sender, EventArgs e)
        {

        }

        private void lblInicio_Click(object sender, EventArgs e)
        {

        }

        private void lblFin_Click(object sender, EventArgs e)
        {

        }
    }
}

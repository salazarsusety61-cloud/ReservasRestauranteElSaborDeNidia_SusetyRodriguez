using RestauranteReservas.Datos;
using RestauranteReservas.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

#pragma warning disable WFO1000
namespace RestauranteReservas.Presentacion
{
    public partial class FrmReserva : Form
    {
        private readonly int _usuarioId;
        private readonly string _nombreClienteInicial;
        private List<MesaDatos.FilaMesa> _mesas = new List<MesaDatos.FilaMesa>();
        private List<PlatoDatos.FilaPlato> _platosDisponibles = new List<PlatoDatos.FilaPlato>();
        private void CerrarSesion()
        {
            var conf = MessageBox.Show("¿Desea cerrar sesión y volver al inicio de sesión?",
                "Cerrar sesión", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (conf != DialogResult.Yes) return;

            Hide();
            using var login = new FrmLogin();
            login.ShowDialog();
            Close();
        }
        private void RecalcularTotalesEnPantalla(IEnumerable<(decimal PrecioUnitario, int Cantidad)> platosSeleccionados,
    Label lblSubtotal, Label lblServicio, Label lblIva, Label lblTotal)
        {
            var calc = FacturaLogica.CalcularDesdeConfiguracion(platosSeleccionados);
            lblSubtotal.Text = $"Subtotal: {FacturaLogica.FormatearColones(calc.Subtotal)}";
            lblServicio.Text = $"Servicio ({calc.PorcentajeServicio:0.##}%): {FacturaLogica.FormatearColones(calc.MontoServicio)}";
            lblIva.Text = $"IVA ({calc.PorcentajeIva:0.##}%): {FacturaLogica.FormatearColones(calc.MontoIva)}";
            lblTotal.Text = $"Total a pagar: {FacturaLogica.FormatearColones(calc.Total)}";
        }

        private void AlConfirmarReserva(int reservaId)
        {
            var resFac = FacturaDatos.GuardarOActualizarPorReserva(reservaId);
            if (!resFac.Exito)
            {
                MessageBox.Show($"Reserva confirmada, pero ocurrió un problema al generar la factura: {resFac.Mensaje}",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var factura = FacturaDatos.ObtenerPorReservaId(reservaId);
            if (factura != null)
            {
                using var frm = new FrmFactura(factura);
                frm.ShowDialog(this);
            }
        }
        private TimeSpan _horaApertura = new TimeSpan(11, 0, 0);
        private TimeSpan _horaCierre = new TimeSpan(22, 0, 0);
        private int DuracionMaximaMinutos = 120;

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int MesaSeleccionadaId { get; set; }
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int MesaNumero { get; set; }
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public DateTime? FechaInicial { get; set; }
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public TimeSpan? HoraInicioInicial { get; set; }
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public TimeSpan? HoraFinInicial { get; set; }

        public FrmReserva() : this(0, "")
        {
        }

        public FrmReserva(int usuarioId, string nombreCliente)
        {
            _usuarioId = usuarioId;
            _nombreClienteInicial = nombreCliente ?? string.Empty;
            InitializeComponent();
            Shown += (s, e) => EstiloRestaurante.Aplicar(this);
        }

        private void FrmReserva_Load(object sender, EventArgs e)
        {
            try { var cfg = ConfiguracionDatos.ObtenerActual(); _horaApertura = cfg.HoraApertura; _horaCierre = cfg.HoraCierre; DuracionMaximaMinutos = cfg.DuracionMaximaMinutos; } catch(Exception ex) { MessageBox.Show(ex.Message); }
            dtpFecha.MinDate = DateTime.Today;
            dtpFecha.Value = (FechaInicial ?? DateTime.Today) < DateTime.Today
                ? DateTime.Today
                : (FechaInicial ?? DateTime.Today).Date;

            dtpHoraInicio.ShowUpDown = true;
            dtpHoraFin.ShowUpDown = true;

            dtpHoraInicio.Value = DateTime.Today.Add(HoraInicioInicial ?? new TimeSpan(18, 0, 0));
            dtpHoraFin.Value = DateTime.Today.Add(HoraFinInicial ?? new TimeSpan(20, 0, 0));

            if (!string.IsNullOrWhiteSpace(_nombreClienteInicial))
            {
                txtNombreCliente.Text = _nombreClienteInicial;
            }

            if (cboEstado.SelectedIndex < 0)
            {
                cboEstado.SelectedItem = "Confirmada";
            }

            CargarMesas();
            CargarPlatosDisponibles();
        }

        //private void CargarMesas()
        //{
        //    try
        //    {
        //        _mesas = MesaDatos.ObtenerTodas()
        //            .Where(m => !m.FueraServicio)
        //            .ToList();

        //        cboMesa.DataSource = null;
        //        cboMesa.DisplayMember = nameof(MesaDatos.FilaMesa.Numero);
        //        cboMesa.ValueMember = nameof(MesaDatos.FilaMesa.Id);
        //        cboMesa.DataSource = _mesas;

        //        if (MesaSeleccionadaId > 0 && _mesas.Any(m => m.Id == MesaSeleccionadaId))
        //        {
        //            cboMesa.SelectedValue = MesaSeleccionadaId;
        //        }
        //        else if (MesaNumero > 0)
        //        {
        //            var match = _mesas.FirstOrDefault(m => m.Numero == MesaNumero);
        //            if (match != null) cboMesa.SelectedValue = match.Id;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error al cargar mesas: " + ex.Message, "Error",
        //            MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}

        private void CargarMesas()
        {
            try
            {
                _mesas = MesaDatos.ListarTodas()
                    .Where(m => !m.FueraServicio)
                    .ToList();

                cboMesa.DataSource = null;
                cboMesa.DisplayMember = nameof(MesaDatos.FilaMesa.Numero);
                cboMesa.ValueMember = nameof(MesaDatos.FilaMesa.Id);
                cboMesa.DataSource = _mesas;

                if (MesaSeleccionadaId > 0 &&
                    _mesas.Any(m => m.Id == MesaSeleccionadaId))
                {
                    cboMesa.SelectedValue = MesaSeleccionadaId;
                }
                else if (MesaNumero > 0)
                {
                    var match = _mesas.FirstOrDefault(
                        m => m.Numero == MesaNumero
                    );

                    if (match != null)
                        cboMesa.SelectedValue = match.Id;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar mesas: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private void CargarPlatosDisponibles()
        {
            try
            {
                _platosDisponibles = PlatoDatos.Listar(true);
                clbPlatos.FormattingEnabled = true;
                clbPlatos.Items.Clear();

                foreach (var plato in _platosDisponibles)
                {
                    clbPlatos.Items.Add(plato, false);
                }

                clbPlatos.Format += (_, e) =>
                {
                    if (e.ListItem is PlatoDatos.FilaPlato p)
                    {
                        e.Value = $"{p.Nombre} ({p.CategoriaNombre}) - ₡{p.Precio:N2}";
                    }
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar menú: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarReglasReserva(out MesaDatos.FilaMesa? mesaElegida,
                                         out DateTime fecha,
                                         out TimeSpan inicio,
                                         out TimeSpan fin,
                                         out int personas,
                                         out string error)
        {
            mesaElegida = cboMesa.SelectedItem as MesaDatos.FilaMesa;
            fecha = dtpFecha.Value.Date;
            inicio = dtpHoraInicio.Value.TimeOfDay;
            fin = dtpHoraFin.Value.TimeOfDay;
            personas = (int)nudPersonas.Value;
            error = string.Empty;

            // 1. Campos obligatorios
            if (mesaElegida == null || cboMesa.SelectedIndex < 0)
            {
                error = "Debe seleccionar una mesa.";
                return false;
            }
            if (personas <= 0)
            {
                error = "La cantidad de personas es obligatoria y debe ser mayor que 0.";
                return false;
            }

            // 2. Fecha y hora no pueden estar en el pasado
            DateTime inicioCompleto = fecha.Add(inicio);
            if (fecha < DateTime.Today || (fecha == DateTime.Today && inicioCompleto < DateTime.Now))
            {
                error = "La fecha y la hora de la reserva no pueden estar en el pasado.";
                return false;
            }

            // 3. Hora de fin posterior a hora de inicio
            if (fin <= inicio)
            {
                error = "La hora de fin debe ser posterior a la hora de inicio.";
                return false;
            }

            // 4. Dentro del horario de atención
            if (inicio < _horaApertura || fin > _horaCierre)
            {
                error = $"La reserva debe estar dentro del horario de atención ({_horaApertura:hh\\:mm} a {_horaCierre:hh\\:mm}).";
                return false;
            }

            // 5. Duración máxima configurada
            double duracionMinutos = (fin - inicio).TotalMinutes;
            if (duracionMinutos > DuracionMaximaMinutos)
            {
                error = $"La duración no puede superar el máximo configurado de {DuracionMaximaMinutos} minutos.";
                return false;
            }

            // 6. Cantidad de personas no supera capacidad de la mesa
            if (personas > mesaElegida.Capacidad)
            {
                error = $"La cantidad de personas ({personas}) supera la capacidad de la mesa #{mesaElegida.Numero} ({mesaElegida.Capacidad}).";
                return false;
            }

            // 7. Regla de disponibilidad (sin choque con reservas activas)
            bool hayChoque = ReservaDatos.ExisteConflictoHorario(mesaElegida.Id, fecha, inicio, fin, 0);
            if (hayChoque)
            {
                error = $"El rango {inicio:hh\\:mm} - {fin:hh\\:mm} choca con otra reserva activa de la mesa #{mesaElegida.Numero}.";
                return false;
            }

            return true;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarReglasReserva(out var mesaElegida, out var fecha, out var inicio,
                                      out var fin, out var personas, out string error))
            {
                MessageBox.Show(error, "Validación de reserva",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_usuarioId <= 0) { MessageBox.Show("Inicie sesión primero."); return; }
            string observaciones = txtObservaciones.Text.Trim();
            var resReserva = ReservaDatos.Agregar(
                _usuarioId,
                mesaElegida!.Id,
                fecha,
                inicio,
                fin,
                personas,
                observaciones
            );

            if (!resReserva.Exito || resReserva.IdGenerado <= 0)
            {
                MessageBox.Show("No se pudo guardar la reserva: " + resReserva.Mensaje, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (var item in clbPlatos.CheckedItems)
            {
                if (item is PlatoDatos.FilaPlato plato)
                {
                    var resLinea = DetalleOrdenDatos.GuardarLinea(
                        resReserva.IdGenerado,
                        plato.Id,
                        1,
                        plato.Precio
                    );

                    if (!resLinea.Exito)
                    {
                        MessageBox.Show("Reserva guardada, pero hubo un error al guardar un plato de la orden: " + resLinea.Mensaje,
                            "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }

            if (clbPlatos.CheckedItems.Count > 0) AlConfirmarReserva(resReserva.IdGenerado);
            MessageBox.Show("Reserva guardada correctamente.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void FrmReserva_Load_1(object sender, EventArgs e) => FrmReserva_Load(sender, e);
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void lblEstado_Click(object sender, EventArgs e) { }
    }
}
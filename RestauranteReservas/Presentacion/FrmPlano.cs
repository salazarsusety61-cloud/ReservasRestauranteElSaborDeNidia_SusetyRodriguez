
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using RestauranteReservas.Datos;
using RestauranteReservas.Logica;
using RestauranteReservas.Entidades;
using System.ComponentModel;

namespace RestauranteReservas.Presentacion
{
    public partial class FrmPlano : Form
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool EsAdministrador { get; set; }
        private string nombreUsuario = "";
        private bool inicializado;
        public FrmPlano() : this(0) { }

        private int duracionMaxima = 120;

        private int usuarioIdActual;

        private TimeSpan horaApertura;
        private TimeSpan horaCierre;

        private Color colorDisponible = Color.FromArgb(124, 197, 118);
        private Color colorReservada = Color.FromArgb(240, 173, 78);
        private Color colorFueraServicio = Color.FromArgb(217, 83, 79);


        public FrmPlano(int usuarioId, string nombre = "")
        {
            InitializeComponent();
            DisenarPlano();

            usuarioIdActual = usuarioId;
            nombreUsuario = nombre;

            Console.WriteLine(usuarioIdActual.ToString());
        }

        private Panel barraLateral = null!;
        private void DisenarPlano()
        {
            EstiloRestaurante.Aplicar(this);
            ClientSize = new Size(1160, 760);
            MinimumSize = new Size(950,650);
            WindowState = FormWindowState.Maximized;
            barraLateral = new Panel { Dock = DockStyle.Left, Width = 205, BackColor = EstiloRestaurante.Cafe };
            Controls.Add(barraLateral);
            barraLateral.Controls.Add(EstiloRestaurante.Texto("EL SABOR\nDE NIDIA",15,15,175,75,20,Color.White,true));
            Button[] navegacion = { btnReservas, btnMisReservas, btnBuscarReservas, btnFactura, btnCocina, btnConfiguracion };
            for (int i = 0; i < navegacion.Length; i++)
            {
                Button b = navegacion[i]; barraLateral.Controls.Add(b); b.SetBounds(15,105+i*51,175,38); EstiloRestaurante.Boton(b,EstiloRestaurante.Oliva);
            }
            barraLateral.Controls.Add(btnRegresar); btnRegresar.SetBounds(15,475,175,38); btnRegresar.Text = "Cerrar sesión"; EstiloRestaurante.Boton(btnRegresar,EstiloRestaurante.Oliva);
            Controls.Add(EstiloRestaurante.Texto("Plano del restaurante",225,10,620,46,23,EstiloRestaurante.Cafe,true));
            lblFecha.Location = new Point(225,65); dtpFecha.SetBounds(285,62,145,28);
            lblDesde.Location = new Point(445,65); dtpHoraDesde.SetBounds(505,62,110,28);
            lblHasta.Location = new Point(630,65); dtpHoraHasta.SetBounds(685,62,110,28);
            btnActualizar.SetBounds(810,60,115,34);
            btnAgregar.SetBounds(225,105,115,34); btnEliminar.SetBounds(350,105,115,34); btnGuardar.SetBounds(475,105,115,34); btnModoEdicion.SetBounds(600,105,150,34);
            lblLeyenda.Location = new Point(225,150); lblLeyenda.BringToFront();
            pnlPlano.SetBounds(225,185,915,550); pnlPlano.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlPlano.BorderStyle = BorderStyle.FixedSingle;
        }

        private void FrmPlano_Load(object sender, EventArgs e)
        {
            lblLeyenda.Text =
                "🟢 Disponible   🟡 Reservada   🔴 Fuera de servicio";

            // Si NO es administrador, oculta estos botones
            if (!EsAdministrador)
            {
                btnConfiguracion.Visible = false;
                btnCocina.Visible = false;
                btnModoEdicion.Visible = false;
                btnBuscarReservas.Visible = false;
                btnAgregar.Visible = btnEliminar.Visible = btnGuardar.Visible = btnFactura.Visible = false;
            }

            ConfigurarControles();
            CargarConfiguracion();

            // Compartir la configuración con la capa lógica
            ReservaLogica.HoraApertura = horaApertura;
            ReservaLogica.HoraCierre = horaCierre;
            ReservaLogica.DuracionMaximaMinutos = duracionMaxima;



            if (EsAdministrador)
            {
                var menu = new Button
                {
                    Name = "btnMenuPlatos",
                    Text = "Menú de platos",
                    Location = new Point(15, 420),
                    Size = new Size(175, 38),
                    Cursor = Cursors.Hand
                };

                EstiloRestaurante.Boton(menu, EstiloRestaurante.Oliva);

                menu.Click += btnAdministrarPlatos_Click;

                barraLateral.Controls.Add(menu);
                menu.BringToFront();
            }

            inicializado = true;
            CargarMesas();
        }

        // Configuración inicial de los controles

        private void ConfigurarControles()
        {
            pnlPlano.AutoScroll = true;
            pnlPlano.BackColor = EstiloRestaurante.Crema;

            dtpFecha.MinDate = DateTime.Today;

            dtpHoraDesde.Format = DateTimePickerFormat.Time;
            dtpHoraDesde.ShowUpDown = true;

            dtpHoraHasta.Format = DateTimePickerFormat.Time;
            dtpHoraHasta.ShowUpDown = true;

            // Horarios iniciales
            dtpHoraDesde.Value = DateTime.Today.AddHours(18);
            dtpHoraHasta.Value = DateTime.Today.AddHours(20);

            // Valores predeterminados
            horaApertura = new TimeSpan(11, 0, 0);
            horaCierre = new TimeSpan(22, 0, 0);
            duracionMaxima = 120;
        }


        // Obtener parámetros desde MySQL
        private void CargarConfiguracion()
        {
            try
            {
                string apertura = MesaDatos.ObtenerConfiguracion("horario_apertura");
                string cierre = MesaDatos.ObtenerConfiguracion("horario_cierre");
                string duracion = MesaDatos.ObtenerConfiguracion("duracion_maxima_min");
                string disponible = MesaDatos.ObtenerConfiguracion("color_disponible");
                string reservada = MesaDatos.ObtenerConfiguracion("color_ocupada");
                string fueraServicio = MesaDatos.ObtenerConfiguracion("color_fuera_servicio");

                if (!string.IsNullOrEmpty(apertura)) horaApertura = TimeSpan.Parse(apertura);
                if (!string.IsNullOrEmpty(cierre)) horaCierre = TimeSpan.Parse(cierre);
                if (!string.IsNullOrEmpty(duracion)) duracionMaxima = int.Parse(duracion);
                if (!string.IsNullOrEmpty(disponible)) colorDisponible = ColorTranslator.FromHtml(disponible);
                if (!string.IsNullOrEmpty(reservada)) colorReservada = ColorTranslator.FromHtml(reservada);
                if (!string.IsNullOrEmpty(fueraServicio)) colorFueraServicio = ColorTranslator.FromHtml(fueraServicio);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cargar la configuración:\n" + ex.Message, "Configuración", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                
            }
        }

        // Cargar las mesas desde MySQL

        private void CargarMesas()
        {
            if (!inicializado) return;
            try
            {
                pnlPlano.Controls.Clear();

                TimeSpan desde = dtpHoraDesde.Value.TimeOfDay;
                TimeSpan hasta = dtpHoraHasta.Value.TimeOfDay;

                // Validar el horario antes de consultar
                if (!ValidarHorario(false))
                {
                    pnlPlano.Invalidate();
                    return;
                }

                var mesas = MesaDatos.ObtenerTodas(
                    dtpFecha.Value.Date,
                    desde,
                    hasta
                );




                if (mesas.Count == 0)
                {
                    MessageBox.Show(
                        "No se encontraron mesas en la base de datos.",
                        "Información"
                    );
                    return;
                }

                // Calcular el espacio necesario para mostrar todas las mesas
                int anchoMaximo = 0;
                int altoMaximo = 0;

                foreach (var mesa in mesas)
                {
                    int derecha = mesa.PosicionX + mesa.Ancho + 30;
                    int abajo = mesa.PosicionY + mesa.Alto + 30;

                    if (derecha > anchoMaximo)
                        anchoMaximo = derecha;

                    if (abajo > altoMaximo)
                        altoMaximo = abajo;
                }

                // Habilitar desplazamiento dentro del Panel
                pnlPlano.AutoScroll = true;
                pnlPlano.AutoScrollMinSize = new Size(
                    anchoMaximo,
                    altoMaximo
                );

                // Crear los botones
                foreach (var mesa in mesas)
                {
                    CrearBotonMesa(mesa);
                }

                pnlPlano.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar las mesas:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private string SolicitarObservaciones()
        {
            Form formulario = new Form();

            formulario.Text = "Observaciones de la reserva";
            formulario.Size = new Size(350, 220);
            formulario.StartPosition = FormStartPosition.CenterParent;
            formulario.FormBorderStyle = FormBorderStyle.FixedDialog;
            formulario.MaximizeBox = false;
            formulario.MinimizeBox = false;

            Label lbl = new Label();
            lbl.Text = "Observaciones (opcional):";
            lbl.Location = new Point(15, 15);
            lbl.AutoSize = true;

            TextBox txt = new TextBox();
            txt.Location = new Point(15, 45);
            txt.Size = new Size(300, 65);
            txt.Multiline = true;

            Button btnAceptar = new Button();
            btnAceptar.Text = "Aceptar";
            btnAceptar.Location = new Point(55, 125);
            btnAceptar.DialogResult = DialogResult.OK;

            Button btnCancelar = new Button();
            btnCancelar.Text = "Cancelar";
            btnCancelar.Location = new Point(165, 125);
            btnCancelar.DialogResult = DialogResult.Cancel;

            formulario.Controls.Add(lbl);
            formulario.Controls.Add(txt);
            formulario.Controls.Add(btnAceptar);
            formulario.Controls.Add(btnCancelar);

            formulario.AcceptButton = btnAceptar;
            formulario.CancelButton = btnCancelar;

            string observaciones = null;

            if (formulario.ShowDialog(this) == DialogResult.OK)
            {
                observaciones = txt.Text.Trim();
            }

            formulario.Dispose();

            return observaciones;
        }
        // Crear visualmente cada mesa
        private void CrearBotonMesa(MesaDatos.FilaMesa mesa)
        {
            Button btn = new Button();

            btn.Name = "btnMesa" + mesa.Numero;

            btn.Text = "Mesa " + mesa.Numero +
                       "\n" + mesa.Capacidad + " pers.";

            btn.Size = new Size(mesa.Ancho, mesa.Alto);

            // Utilizar las coordenadas de MySQL
            btn.Location = new Point(
                mesa.PosicionX,
                mesa.PosicionY
            );

            btn.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btn.TextAlign = ContentAlignment.MiddleCenter;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            btn.Tag = mesa.Id;
            btn.Cursor = Cursors.Hand;
            btn.ForeColor = EstiloRestaurante.Cafe;

            // Determinar apariencia según la forma
            if (mesa.Forma.ToLower() == "redonda")
            {
                GraphicsPath ruta = new GraphicsPath();

                ruta.AddEllipse(
                    0, 0,
                    btn.Width,
                    btn.Height
                );

                btn.Region = new Region(ruta);
                ruta.Dispose();
            }

            // Determinar estado y color
            switch (mesa.Estado)
            {
                case "Fuera de servicio":

                    btn.BackColor = colorFueraServicio;
                    btn.Text += "\nFuera de servicio";
                    btn.Enabled = false;

                    break;

                case "Reservada":

                    btn.BackColor = colorReservada;
                    btn.Text += "\nReservada";

                    btn.Click += (s, e) =>
                    {
                        MessageBox.Show(
                            "La mesa " + mesa.Numero +
                            " ya tiene una reserva en ese horario.",
                            "Mesa reservada",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    };

                    break;

                default:

                    btn.BackColor = colorDisponible;
                    btn.Text += "\nDisponible";

                    btn.Click += (s, e) =>
                    {
                        SeleccionarMesa(mesa);
                    };

                    break;
            }

            pnlPlano.Controls.Add(btn);
        }

        // Seleccionar una mesa disponible

        private void SeleccionarMesa(MesaDatos.FilaMesa mesa)
        {
            // Validar el horario seleccionado
            if (!ValidarHorario(true))
                return;

            // Verificar que la mesa continúe disponible
            bool disponible = MesaDatos.EstaDisponible(
                mesa.Id,
                dtpFecha.Value.Date,
                dtpHoraDesde.Value.TimeOfDay,
                dtpHoraHasta.Value.TimeOfDay
            );

            if (!disponible)
            {
                MessageBox.Show(
                    "La mesa ya no está disponible para ese horario.",
                    "Mesa no disponible",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                CargarMesas();
                return;
            }

            // Solicitar cantidad de personas
            int personas = SolicitarPersonas(mesa.Capacidad);

            if (personas == 0)
                return;

            // Solicitar observaciones
            string observaciones = SolicitarObservaciones();

            if (observaciones == null)
                return;

            // Construir el objeto Reserva
            Reserva reserva = new Reserva
            {
                UsuarioId = usuarioIdActual,
                MesaId = mesa.Id,
                NumeroMesa = mesa.Numero,
                Fecha = dtpFecha.Value.Date,
                HoraInicio = dtpHoraDesde.Value.TimeOfDay,
                HoraFin = dtpHoraHasta.Value.TimeOfDay,
                CantidadPersonas = personas,
                Observaciones = observaciones,
                Estado = "Confirmada"
            };

            // Registrar mediante la capa lógica
            var resultado = ReservaLogica.RegistrarReserva(
                reserva,
                mesa.Capacidad
            );

            if (resultado.Exito)
            {
                MessageBox.Show(
                    "¡La reserva se registró correctamente!\n\n" +
                    "Número de reserva: " + resultado.IdGenerado +
                    "\nMesa: " + mesa.Numero +
                    "\nPersonas: " + personas +
                    "\nFecha: " + reserva.Fecha.ToShortDateString() +
                    "\nHora: " + reserva.HoraInicio.ToString(@"hh\:mm") +
                    " - " + reserva.HoraFin.ToString(@"hh\:mm"),
                    "Reserva registrada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Actualizar los estados de las mesas
                CargarMesas();
            }
            else
            {
                MessageBox.Show(
                    resultado.Mensaje,
                    "No se pudo registrar la reserva",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                CargarMesas();
            }
        }


        // Solicitar cantidad de personas
        private int SolicitarPersonas(int capacidad)
        {
            Form formulario = new Form();

            formulario.Text = "Cantidad de personas";
            formulario.Size = new Size(300, 170);
            formulario.StartPosition = FormStartPosition.CenterParent;
            formulario.FormBorderStyle = FormBorderStyle.FixedDialog;
            formulario.MaximizeBox = false;
            formulario.MinimizeBox = false;

            Label lbl = new Label();

            lbl.Text = "Ingrese la cantidad de personas:";
            lbl.Location = new Point(15, 15);
            lbl.AutoSize = true;

            NumericUpDown nud = new NumericUpDown();

            nud.Location = new Point(18, 45);
            nud.Minimum = 1;
            nud.Maximum = capacidad;
            nud.Value = 1;
            nud.Width = 240;

            Button btnAceptar = new Button();

            btnAceptar.Text = "Aceptar";
            btnAceptar.Location = new Point(35, 85);
            btnAceptar.DialogResult = DialogResult.OK;

            Button btnCancelar = new Button();

            btnCancelar.Text = "Cancelar";
            btnCancelar.Location = new Point(140, 85);
            btnCancelar.DialogResult = DialogResult.Cancel;

            formulario.Controls.Add(lbl);
            formulario.Controls.Add(nud);
            formulario.Controls.Add(btnAceptar);
            formulario.Controls.Add(btnCancelar);

            formulario.AcceptButton = btnAceptar;
            formulario.CancelButton = btnCancelar;

            int resultado = 0;

            if (formulario.ShowDialog(this) == DialogResult.OK)
            {
                resultado = Convert.ToInt32(nud.Value);
            }

            formulario.Dispose();

            return resultado;
        }

        // Validar fechas, horarios y duración

        private bool ValidarHorario(bool mostrarMensaje)
        {
            TimeSpan desde = dtpHoraDesde.Value.TimeOfDay;
            TimeSpan hasta = dtpHoraHasta.Value.TimeOfDay;

            string error = "";

            if (dtpFecha.Value.Date < DateTime.Today)
            {
                error = "No puedes seleccionar una fecha anterior a hoy.";
            }
            else if (desde >= hasta)
            {
                error = "La hora inicial debe ser menor que la hora final.";
            }
            else if (desde < horaApertura || hasta > horaCierre)
            {
                error = "El restaurante atiende de " +
                        horaApertura.ToString(@"hh\:mm") +
                        " a " +
                        horaCierre.ToString(@"hh\:mm") + ".";
            }
            else if ((hasta - desde).TotalMinutes > duracionMaxima)
            {
                error = "La duración máxima permitida es de " +
                        duracionMaxima + " minutos.";
            }

            if (!string.IsNullOrEmpty(error))
            {
                if (mostrarMensaje)
                {
                    MessageBox.Show(
                        error,
                        "Validación del horario",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }

                return false;
            }

            return true;
        }


        // Eventos de actualización
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarMesas();
        }

        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {
            CargarMesas();
        }

        private void dtpHoraDesde_ValueChanged(object sender, EventArgs e)
        {
            CargarMesas();
        }

        private void dtpHoraHasta_ValueChanged(object sender, EventArgs e)
        {
            CargarMesas();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!EsAdministrador) return;
            using var frm = new FrmAcomodoMesas();
            frm.ShowDialog(this);
            CargarMesas();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!EsAdministrador) return;
            using var frm = new FrmAcomodoMesas();
            frm.ShowDialog(this);
            CargarMesas();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!EsAdministrador) return;
            using var frm = new FrmAcomodoMesas();
            frm.ShowDialog(this);
            CargarMesas();
        }

        private void btnModoEdicion_Click(object sender, EventArgs e)
        {
            if (!EsAdministrador) return;
            using var frm = new FrmAcomodoMesas();
            frm.ShowDialog(this);
            CargarMesas();
        }

        private void pnlPlano_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnConfiguracion_Click(object sender, EventArgs e)
        {
            if (!EsAdministrador)
                return;

            try
            {
                using var frm = new FrmConfiguracion();
                frm.ShowDialog(this);

                CargarConfiguracion();

                ReservaLogica.HoraApertura = horaApertura;
                ReservaLogica.HoraCierre = horaCierre;
                ReservaLogica.DuracionMaximaMinutos = duracionMaxima;

                CargarMesas();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al abrir la configuración:\n" + ex.Message,
                    "Error de configuración",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnCocina_Click(object sender, EventArgs e)
        {
            if (!EsAdministrador)
                return;

            try
            {
                using var frm = new FrmCocina();
                frm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al abrir la cocina:\n" + ex.Message,
                    "Error de cocina",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }



        private void btnFactura_Click(object sender, EventArgs e)
        {
            using var frm = new FrmGestionReservas();
            frm.ShowDialog();
        }

        private void btnReservas_Click(object sender, EventArgs e)
        {
            using var frm = new FrmReserva(usuarioIdActual, nombreUsuario) { FechaInicial = dtpFecha.Value.Date, HoraInicioInicial = dtpHoraDesde.Value.TimeOfDay, HoraFinInicial = dtpHoraHasta.Value.TimeOfDay };
            frm.ShowDialog(this);
            CargarMesas();

        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnMisReservas_Click(object sender, EventArgs e)
        {
            using var frm = new FrmMisReservas(usuarioIdActual);
            frm.ShowDialog();
        }
        private void btnAdministrarPlatos_Click(object sender, EventArgs e)
        {
            FrmAdministrarPlatos frm = new FrmAdministrarPlatos();
            frm.ShowDialog();
        }
        private void btnBuscarReservas_Click(object sender, EventArgs e)
        {
            FrmGestionReservas frm = new FrmGestionReservas();
            frm.ShowDialog();
        }
    }
}

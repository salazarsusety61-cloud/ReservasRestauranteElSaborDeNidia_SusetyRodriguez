using System;
using System.Drawing;
using System.Windows.Forms;
using RestauranteReservas.Entidades;
using RestauranteReservas.Logica;

namespace RestauranteReservas.Presentacion
{
    public partial class FrmConfiguracion : Form
    {
        private Configuracion _actual = new Configuracion();
        private readonly TextBox txtNombre = new TextBox();
        private readonly Panel pnlFondo = new Panel();
        private readonly Panel pnlDisponible = new Panel();
        private readonly Panel pnlOcupada = new Panel();
        private readonly Panel pnlFuera = new Panel();
        private readonly DateTimePicker dtpApertura = new DateTimePicker();
        private readonly DateTimePicker dtpCierre = new DateTimePicker();
        private readonly NumericUpDown nudDuracion = new NumericUpDown();
        private readonly NumericUpDown nudPrecioReserva = new NumericUpDown();
        private readonly NumericUpDown nudServicio = new NumericUpDown();
        private readonly NumericUpDown nudIva = new NumericUpDown();

        public event Action<Configuracion>? ConfiguracionGuardada;

        public FrmConfiguracion()
        {
            Text = "Configuración del Restaurante";
            Size = new Size(520, 490);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            ConstruirInterfaz();
            Load += (_, _) => CargarDatos();
        }

        private void ConstruirInterfaz()
        {
            int y = 20;
            AgregarFila("Nombre del restaurante:", txtNombre, ref y, 240);

            AgregarSelectorColor("Color de fondo:", pnlFondo, ref y);
            AgregarSelectorColor("Color disponible:", pnlDisponible, ref y);
            AgregarSelectorColor("Color ocupada:", pnlOcupada, ref y);
            AgregarSelectorColor("Color fuera de servicio:", pnlFuera, ref y);

            dtpApertura.Format = DateTimePickerFormat.Time;
            dtpApertura.ShowUpDown = true;
            AgregarFila("Hora de apertura:", dtpApertura, ref y, 120);

            dtpCierre.Format = DateTimePickerFormat.Time;
            dtpCierre.ShowUpDown = true;
            AgregarFila("Hora de cierre:", dtpCierre, ref y, 120);

            nudDuracion.Minimum = 15;
            nudDuracion.Maximum = 720;
            nudDuracion.Increment = 15;
            AgregarFila("Duración máxima (min):", nudDuracion, ref y, 120);

            nudPrecioReserva.Minimum = 0;
            nudPrecioReserva.Maximum = 1000000;
            nudPrecioReserva.DecimalPlaces = 2;
            AgregarFila("Precio de reserva (₡):", nudPrecioReserva, ref y, 140);

            nudServicio.Minimum = 0;
            nudServicio.Maximum = 100;
            nudServicio.DecimalPlaces = 2;
            AgregarFila("Porcentaje servicio (%):", nudServicio, ref y, 120);

            nudIva.Minimum = 0;
            nudIva.Maximum = 100;
            nudIva.DecimalPlaces = 2;
            AgregarFila("Porcentaje IVA (%):", nudIva, ref y, 120);

            var btnGuardar = new Button { Text = "Guardar", Location = new Point(220, y + 12), Size = new Size(110, 32) };
            btnGuardar.Click += BtnGuardar_Click;

            var btnCancelar = new Button { Text = "Cancelar", Location = new Point(340, y + 12), Size = new Size(110, 32) };
            btnCancelar.Click += (_, _) => Close();

            Controls.AddRange(new Control[] { btnGuardar, btnCancelar });
        }

        private void AgregarFila(string etiqueta, Control ctrl, ref int y, int ancho)
        {
            var lbl = new Label { Text = etiqueta, Location = new Point(24, y + 4), AutoSize = true };
            ctrl.Location = new Point(210, y);
            ctrl.Width = ancho;
            Controls.Add(lbl);
            Controls.Add(ctrl);
            y += 34;
        }

        private void AgregarSelectorColor(string etiqueta, Panel muestra, ref int y)
        {
            var lbl = new Label { Text = etiqueta, Location = new Point(24, y + 4), AutoSize = true };
            muestra.Location = new Point(210, y);
            muestra.Size = new Size(44, 24);
            muestra.BorderStyle = BorderStyle.FixedSingle;

            var btn = new Button { Text = "Elegir...", Location = new Point(264, y - 1), Size = new Size(85, 26) };
            btn.Click += (_, _) =>
            {
                using var dlg = new ColorDialog { Color = muestra.BackColor };
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    muestra.BackColor = dlg.Color;
                }
            };

            Controls.AddRange(new Control[] { lbl, muestra, btn });
            y += 34;
        }

        private void CargarDatos()
        {
            _actual = ConfiguracionLogica.Obtener();
            txtNombre.Text = _actual.NombreRestaurante;
            pnlFondo.BackColor = ColorTranslator.FromHtml(_actual.ColorFondo);
            pnlDisponible.BackColor = ColorTranslator.FromHtml(_actual.ColorDisponible);
            pnlOcupada.BackColor = ColorTranslator.FromHtml(_actual.ColorOcupada);
            pnlFuera.BackColor = ColorTranslator.FromHtml(_actual.ColorFueraServicio);
            dtpApertura.Value = DateTime.Today.Add(_actual.HoraApertura);
            dtpCierre.Value = DateTime.Today.Add(_actual.HoraCierre);
            nudDuracion.Value = Math.Clamp(_actual.DuracionMaximaMinutos, 15, 720);
            nudPrecioReserva.Value = _actual.PrecioReserva;

            nudServicio.Minimum = 0;
            nudServicio.Maximum = 100;
            nudServicio.DecimalPlaces = 2;

            nudServicio.Value = Math.Max(
                nudServicio.Minimum,
                Math.Min(
                    nudServicio.Maximum,
                    Convert.ToDecimal(_actual.PorcentajeServicio)
                )
            );


            nudIva.Minimum = 0;
            nudIva.Maximum = 100;
            nudIva.DecimalPlaces = 2;

            nudIva.Value = Math.Max(
                nudIva.Minimum,
                Math.Min(
                    nudIva.Maximum,
                    Convert.ToDecimal(_actual.PorcentajeIva)
                )
            );

        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            _actual.NombreRestaurante = txtNombre.Text.Trim();
            _actual.ColorFondo = ColorTranslator.ToHtml(pnlFondo.BackColor);
            _actual.ColorDisponible = ColorTranslator.ToHtml(pnlDisponible.BackColor);
            _actual.ColorOcupada = ColorTranslator.ToHtml(pnlOcupada.BackColor);
            _actual.ColorFueraServicio = ColorTranslator.ToHtml(pnlFuera.BackColor);
            _actual.HoraApertura = dtpApertura.Value.TimeOfDay;
            _actual.HoraCierre = dtpCierre.Value.TimeOfDay;
            _actual.DuracionMaximaMinutos = (int)nudDuracion.Value;
            _actual.PrecioReserva = nudPrecioReserva.Value;
            _actual.PorcentajeServicio = nudServicio.Value;
            _actual.PorcentajeIva = nudIva.Value;

            var res = ConfiguracionLogica.Guardar(_actual);
            if (!res.Exito)
            {
                MessageBox.Show(res.Mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ConfiguracionGuardada?.Invoke(_actual);
            MessageBox.Show("Configuración guardada correctamente.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
    }
}

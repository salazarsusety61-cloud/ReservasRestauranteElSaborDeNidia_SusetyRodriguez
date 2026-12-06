using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using RestauranteReservas.Datos;
using RestauranteReservas.Logica;

namespace RestauranteReservas.Presentacion
{
    public partial class FrmAcomodoMesas : Form
    {
        private readonly Panel pnlPlano = new Panel();
        private readonly ComboBox cboMesas = new ComboBox();
        private readonly NumericUpDown nudNumero = new NumericUpDown();
        private readonly NumericUpDown nudCapacidad = new NumericUpDown();
        private readonly ComboBox cboForma = new ComboBox();
        private readonly ComboBox cboEstado = new ComboBox();
        private readonly NumericUpDown nudAncho = new NumericUpDown();
        private readonly NumericUpDown nudAlto = new NumericUpDown();
        private readonly NumericUpDown nudX = new NumericUpDown();
        private readonly NumericUpDown nudY = new NumericUpDown();

        private readonly List<MesaPlanoItem> _mesas = new List<MesaPlanoItem>();
        private MesaPlanoItem? _seleccionada;
        private int _siguienteId = 1;
        private bool _cargandoControles;

        public FrmAcomodoMesas()
        {
            InitializeComponent();
            Shown += (s, e) => EstiloRestaurante.Aplicar(this);
            StartPosition = FormStartPosition.CenterParent;

            ConstruirInterfaz();
            Load += (_, _) => InicializarMesasDemo();
        }

        private void ConstruirInterfaz()
        {
            var pnlLateral = new Panel
            {
                Dock = DockStyle.Right,
                Width = 310,
                Padding = new Padding(12),
                BackColor = Color.FromArgb(248, 249, 250)
            };

            pnlPlano.Dock = DockStyle.Fill;
            pnlPlano.BorderStyle = BorderStyle.FixedSingle;
            pnlPlano.AutoScroll = true;

            int y = 12;
            pnlLateral.Controls.Add(new Label { Text = "Mesa seleccionada:", Location = new Point(12, y), AutoSize = true });
            cboMesas.Location = new Point(12, y + 20);
            cboMesas.Width = 280;
            cboMesas.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMesas.SelectedIndexChanged += (_, _) => SeleccionarDesdeCombo();
            pnlLateral.Controls.Add(cboMesas);
            y += 54;

            AgregarCampo(pnlLateral, "Número:", nudNumero, 1, 999, ref y);
            AgregarCampo(pnlLateral, "Capacidad:", nudCapacidad, 1, 50, ref y);

            pnlLateral.Controls.Add(new Label { Text = "Forma:", Location = new Point(12, y + 4), AutoSize = true });
            cboForma.Location = new Point(115, y);
            cboForma.Width = 177;
            cboForma.DropDownStyle = ComboBoxStyle.DropDownList;
            cboForma.Items.AddRange(new object[] { "Rectangular", "Redonda", "Cuadrada" });
            cboForma.SelectedIndex = 0;
            pnlLateral.Controls.Add(cboForma);
            y += 32;

            pnlLateral.Controls.Add(new Label { Text = "Estado:", Location = new Point(12, y + 4), AutoSize = true });
            cboEstado.Location = new Point(115, y);
            cboEstado.Width = 177;
            cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstado.Items.AddRange(new object[] { "Disponible", "Fuera de servicio" });
            cboEstado.SelectedIndex = 0;
            pnlLateral.Controls.Add(cboEstado);
            y += 32;

            AgregarCampo(pnlLateral, "Ancho:", nudAncho, 40, 300, ref y);
            AgregarCampo(pnlLateral, "Alto:", nudAlto, 40, 300, ref y);
            AgregarCampo(pnlLateral, "Posición X:", nudX, 0, 2000, ref y);
            AgregarCampo(pnlLateral, "Posición Y:", nudY, 0, 2000, ref y);

            nudX.ValueChanged += (_, _) => MoverDesdeCampos();
            nudY.ValueChanged += (_, _) => MoverDesdeCampos();

            var btnArriba = new Button { Text = "↑", Location = new Point(135, y), Size = new Size(38, 30) };
            var btnIzq = new Button { Text = "←", Location = new Point(95, y + 34), Size = new Size(38, 30) };
            var btnDer = new Button { Text = "→", Location = new Point(175, y + 34), Size = new Size(38, 30) };
            var btnAbajo = new Button { Text = "↓", Location = new Point(135, y + 68), Size = new Size(38, 30) };

            btnArriba.Click += (_, _) => Desplazar(0, -10);
            btnAbajo.Click += (_, _) => Desplazar(0, 10);
            btnIzq.Click += (_, _) => Desplazar(-10, 0);
            btnDer.Click += (_, _) => Desplazar(10, 0);
            pnlLateral.Controls.AddRange(new Control[] { btnArriba, btnIzq, btnDer, btnAbajo });
            y += 108;

            var btnAgregar = new Button { Text = "Agregar Nueva", Location = new Point(12, y), Size = new Size(135, 32) };
            var btnGuardar = new Button { Text = "Guardar Cambios", Location = new Point(157, y), Size = new Size(135, 32) };
            var btnEliminar = new Button { Text = "Eliminar Mesa", Location = new Point(12, y + 38), Size = new Size(280, 32) };

            btnAgregar.Click += BtnAgregar_Click;
            btnGuardar.Click += BtnGuardar_Click;
            btnEliminar.Click += BtnEliminar_Click;

            pnlLateral.Controls.AddRange(new Control[] { btnAgregar, btnGuardar, btnEliminar });

            Controls.Add(pnlPlano);
            Controls.Add(pnlLateral);
        }

        private static void AgregarCampo(Panel parent, string texto, NumericUpDown nud, int min, int max, ref int y)
        {
            parent.Controls.Add(new Label { Text = texto, Location = new Point(12, y + 4), AutoSize = true });
            nud.Minimum = min;
            nud.Maximum = max;
            nud.Location = new Point(115, y);
            nud.Width = 177;
            parent.Controls.Add(nud);
            y += 32;
        }

        private void InicializarMesasDemo()
        {
            var cfg = ConfiguracionLogica.Obtener();
            pnlPlano.BackColor = ColorTranslator.FromHtml(cfg.ColorFondo);

            try {
                _mesas.Clear();
                foreach (var m in MesaDatos.ObtenerTodas(DateTime.Today, TimeSpan.Zero, TimeSpan.Zero))
                    _mesas.Add(new MesaPlanoItem { Id=m.Id, Numero=m.Numero, Capacidad=m.Capacidad, Forma=System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(m.Forma), Estado=m.FueraServicio?"Fuera de servicio":"Disponible", Ancho=m.Ancho, Alto=m.Alto, PosX=m.PosicionX, PosY=m.PosicionY });
            } catch(Exception ex) { MessageBox.Show(ex.Message); }
            RefrescarComboYPlano(_mesas.FirstOrDefault());
        }

        private void RefrescarComboYPlano(MesaPlanoItem? seleccionar)
        {
            var cfg = ConfiguracionLogica.Obtener();
            pnlPlano.BackColor = ColorTranslator.FromHtml(cfg.ColorFondo);

            _cargandoControles = true;
            cboMesas.Items.Clear();
            foreach (var m in _mesas)
            {
                cboMesas.Items.Add(m);
            }
            cboMesas.DisplayMember = nameof(MesaPlanoItem.Numero);
            _cargandoControles = false;

            if (seleccionar != null && _mesas.Contains(seleccionar))
            {
                _cargandoControles = true;
                cboMesas.SelectedItem = seleccionar;
                _cargandoControles = false;
                SeleccionarMesa(seleccionar);
            }
            else if (_mesas.Count > 0)
            {
                _cargandoControles = true;
                cboMesas.SelectedIndex = 0;
                _cargandoControles = false;
                SeleccionarMesa(_mesas[0]);
            }
            else
            {
                _seleccionada = null;
                PrepararCamposNuevaMesa();
                DibujarPlano();
            }
        }

        private void SeleccionarDesdeCombo()
        {
            if (_cargandoControles || cboMesas.SelectedItem is not MesaPlanoItem mesa) return;
            SeleccionarMesa(mesa);
        }

        private void SeleccionarMesa(MesaPlanoItem mesa)
        {
            _seleccionada = mesa;
            _cargandoControles = true;
            nudNumero.Value = Math.Clamp(mesa.Numero, 1, 999);
            nudCapacidad.Value = Math.Clamp(mesa.Capacidad, 1, 50);
            cboForma.SelectedItem = string.Equals(mesa.Forma, "Redonda", StringComparison.OrdinalIgnoreCase)
                ? "Redonda" : "Rectangular";
            cboEstado.SelectedItem = string.Equals(mesa.Estado, "Fuera de servicio", StringComparison.OrdinalIgnoreCase)
                ? "Fuera de servicio" : "Disponible";
            nudAncho.Value = Math.Clamp(mesa.Ancho, 40, 300);
            nudAlto.Value = Math.Clamp(mesa.Alto, 40, 300);
            nudX.Value = Math.Clamp(mesa.PosX, 0, 2000);
            nudY.Value = Math.Clamp(mesa.PosY, 0, 2000);
            _cargandoControles = false;

            DibujarPlano();
        }

        private void PrepararCamposNuevaMesa()
        {
            _cargandoControles = true;
            nudNumero.Value = _mesas.Count > 0 ? _mesas.Max(m => m.Numero) + 1 : 1;
            nudCapacidad.Value = 4;
            cboForma.SelectedIndex = 0;
            cboEstado.SelectedIndex = 0;
            nudAncho.Value = 95;
            nudAlto.Value = 75;
            nudX.Value = 30;
            nudY.Value = 30;
            _cargandoControles = false;
        }

        private void MoverDesdeCampos()
        {
            if (_cargandoControles || _seleccionada == null) return;
            _seleccionada.PosX = (int)nudX.Value;
            _seleccionada.PosY = (int)nudY.Value;
            DibujarPlano();
        }

        private void Desplazar(int dx, int dy)
        {
            if (_seleccionada == null) return;
            int nuevoX = Math.Max(0, _seleccionada.PosX + dx);
            int nuevoY = Math.Max(0, _seleccionada.PosY + dy);
            _seleccionada.PosX = nuevoX;
            _seleccionada.PosY = nuevoY;

            _cargandoControles = true;
            nudX.Value = Math.Clamp(nuevoX, 0, 2000);
            nudY.Value = Math.Clamp(nuevoY, 0, 2000);
            _cargandoControles = false;

            DibujarPlano();
        }

        private void DibujarPlano()
        {
            var cfg = ConfiguracionLogica.Obtener();
            Color colorDisp = ColorTranslator.FromHtml(cfg.ColorDisponible);
            Color colorFuera = ColorTranslator.FromHtml(cfg.ColorFueraServicio);

            pnlPlano.Controls.Clear();
            foreach (var m in _mesas)
            {
                var btn = new Button
                {
                    Text = $"Mesa {m.Numero}\n({m.Capacidad}p)",
                    Location = new Point(m.PosX, m.PosY),
                    Size = new Size(m.Ancho, m.Alto),
                    BackColor = string.Equals(m.Estado, "Fuera de servicio", StringComparison.OrdinalIgnoreCase)
                        ? colorFuera : colorDisp,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                if (_seleccionada?.Id == m.Id)
                {
                    btn.FlatAppearance.BorderColor = Color.Yellow;
                    btn.FlatAppearance.BorderSize = 3;
                }
                btn.Click += (_, _) =>
                {
                    _cargandoControles = true;
                    cboMesas.SelectedItem = m;
                    _cargandoControles = false;
                    SeleccionarMesa(m);
                };
                pnlPlano.Controls.Add(btn);
            }
        }

        private void BtnAgregar_Click(object? sender, EventArgs e)
        {
            var nueva = new MesaPlanoItem
            {
                Id = _siguienteId++,
                Numero = (int)nudNumero.Value,
                Capacidad = (int)nudCapacidad.Value,
                Forma = cboForma.SelectedItem?.ToString() ?? "Rectangular",
                Estado = cboEstado.SelectedItem?.ToString() ?? "Disponible",
                Ancho = (int)nudAncho.Value,
                Alto = (int)nudAlto.Value,
                PosX = (int)nudX.Value,
                PosY = (int)nudY.Value
            };

            var res = MesaLogica.ValidarMesa(nueva, _mesas, esEdicion: false);
            if (!res.Exito)
            {
                MessageBox.Show(res.Mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try { nueva.Id = Persistir(nueva, true); } catch(Exception ex) { MessageBox.Show(ex.Message); return; }
            _mesas.Add(nueva);
            RefrescarComboYPlano(nueva);
            MessageBox.Show("Mesa agregada al plano.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (_seleccionada == null) return;

            var candidata = new MesaPlanoItem
            {
                Id = _seleccionada.Id,
                Numero = (int)nudNumero.Value,
                Capacidad = (int)nudCapacidad.Value,
                Forma = cboForma.SelectedItem?.ToString() ?? "Rectangular",
                Estado = cboEstado.SelectedItem?.ToString() ?? "Disponible",
                Ancho = (int)nudAncho.Value,
                Alto = (int)nudAlto.Value,
                PosX = (int)nudX.Value,
                PosY = (int)nudY.Value
            };

            var res = MesaLogica.ValidarMesa(candidata, _mesas, esEdicion: true);
            if (!res.Exito)
            {
                MessageBox.Show(res.Mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try { Persistir(candidata, false); } catch(Exception ex) { MessageBox.Show(ex.Message); return; }
            _seleccionada.Numero = candidata.Numero;
            _seleccionada.Capacidad = candidata.Capacidad;
            _seleccionada.Forma = candidata.Forma;
            _seleccionada.Estado = candidata.Estado;
            _seleccionada.Ancho = candidata.Ancho;
            _seleccionada.Alto = candidata.Alto;
            _seleccionada.PosX = candidata.PosX;
            _seleccionada.PosY = candidata.PosY;

            RefrescarComboYPlano(_seleccionada);
            MessageBox.Show("Cambios de la mesa aplicados.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (_seleccionada == null) return;

            var conf = MessageBox.Show($"¿Desea eliminar la mesa #{_seleccionada.Numero}?",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (conf != DialogResult.Yes) return;

            if (MesaLogica.TieneReservasFuturas(_seleccionada.Id))
            {
                MessageBox.Show("No se puede eliminar la mesa porque tiene reservas futuras confirmadas.",
                    "No se puede eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try { using var cn=Conexion.ObtenerConexion(); cn.Open(); using var cmd=new MySqlConnector.MySqlCommand("DELETE FROM mesa WHERE id=@id",cn); cmd.Parameters.AddWithValue("@id",_seleccionada.Id); cmd.ExecuteNonQuery(); } catch(Exception ex) { MessageBox.Show("No se pudo eliminar: " + ex.Message); return; }
            _mesas.Remove(_seleccionada);
            _seleccionada = null;
            RefrescarComboYPlano(_mesas.FirstOrDefault());
            MessageBox.Show("Mesa eliminada.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private int Persistir(MesaPlanoItem m, bool nueva) {
            using var cn=Conexion.ObtenerConexion(); cn.Open();
            using var cmd=new MySqlConnector.MySqlCommand(nueva?"INSERT INTO mesa(numero,capacidad,forma,posicion_x,posicion_y,fuera_servicio) VALUES(@n,@c,@f,@x,@y,@e)":"UPDATE mesa SET numero=@n,capacidad=@c,forma=@f,posicion_x=@x,posicion_y=@y,fuera_servicio=@e WHERE id=@id",cn);
            cmd.Parameters.AddWithValue("@n",m.Numero);cmd.Parameters.AddWithValue("@c",m.Capacidad);cmd.Parameters.AddWithValue("@f",m.Forma.ToLowerInvariant());cmd.Parameters.AddWithValue("@x",m.PosX);cmd.Parameters.AddWithValue("@y",m.PosY);cmd.Parameters.AddWithValue("@e",m.Estado=="Fuera de servicio");cmd.Parameters.AddWithValue("@id",m.Id);cmd.ExecuteNonQuery();return nueva?(int)cmd.LastInsertedId:m.Id;
        }
    }
}

using RestauranteReservas.Entidades;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace RestauranteReservas.Presentacion
{
    public partial class FrmPlano : Form
    {
        public FrmPlano()
        {
            InitializeComponent();
            InicializarColoresMesas();
            dtpFecha.Value = DateTime.Today;
            dtpHoraInicio.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 11, 0, 0);
            dtpHoraFin.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 22, 0, 0);
        }

        private void InicializarColoresMesas()
        {
            var colorDisponible = Color.LightBlue;
            var colorOcupada = Color.LightCoral;
            var colorFuera = Color.LightGray;

            AsignarColorAMesa(mesa01, colorDisponible);
            AsignarColorAMesa(mesa02, colorDisponible);
            AsignarColorAMesa(mesa03, colorDisponible);
            AsignarColorAMesa(mesa04, colorDisponible);
            AsignarColorAMesa(mesa05, colorDisponible);
            AsignarColorAMesa(mesa06, colorDisponible);
            AsignarColorAMesa(mesa07, colorDisponible);
            AsignarColorAMesa(mesa08, colorDisponible);
            AsignarColorAMesa(mesa09, colorDisponible);
            AsignarColorAMesa(mesa010, colorDisponible);
        }

        private void AsignarColorAMesa(Button btn, Color color)
        {
            btn.BackColor = color;
            btn.ForeColor = Color.DarkBlue;
            btn.FlatStyle = FlatStyle.Standard;
            btn.Cursor = Cursors.Hand;
        }

        private void pnlLeyenda_Paint(object sender, PaintEventArgs e)
        {
            var y = 10;
            var leyenda = new[]
            {
                new { Texto = "Disponible", Color = Color.LightBlue },
                new { Texto = "Ocupada", Color = Color.LightCoral },
                new { Texto = "Fuera de servicio", Color = Color.LightGray }
            };

            foreach (var item in leyenda)
            {
                e.Graphics.FillRectangle(new SolidBrush(item.Color), 10, y, 20, 20);
                e.Graphics.DrawRectangle(Pens.Black, 10, y, 20, 20);
                e.Graphics.DrawString(item.Texto, new Font("Segoe UI", 9), Brushes.Black, 40, y + 2);
                y += 30;
            }
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Plano actualizado correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dtpHoraFin_ValueChanged(object sender, EventArgs e)
        {
            // Evento configurado
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Función: Agregar mesa", "Edición", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Seleccione una mesa para eliminar", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Plano guardado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCerrarEdicion_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Modo edición cerrado", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void propMesaSelec_Click(object sender, EventArgs e)
        {
            // Evento configurado
        }

        private void mesaTemplate_Click(object sender, EventArgs e)
        {
            // Evento de plantilla
        }

        private void mesa01_Click(object sender, EventArgs e) => SeleccionarMesa("Mesa 1");
        private void mesa02_Click(object sender, EventArgs e) => SeleccionarMesa("Mesa 2");
        private void mesa03_Click(object sender, EventArgs e) => SeleccionarMesa("Mesa 3");
        private void mesa04_Click(object sender, EventArgs e) => SeleccionarMesa("Mesa 4");
        private void mesa05_Click(object sender, EventArgs e) => SeleccionarMesa("Mesa 5");
        private void button6_Click(object sender, EventArgs e) => SeleccionarMesa("Mesa 6");
        private void mesa07_Click(object sender, EventArgs e) => SeleccionarMesa("Mesa 7");
        private void mesa08_Click(object sender, EventArgs e) => SeleccionarMesa("Mesa 8");
        private void mesa09_Click(object sender, EventArgs e) => SeleccionarMesa("Mesa 9");
        private void button10_Click(object sender, EventArgs e) => SeleccionarMesa("Mesa 10");

        private void SeleccionarMesa(string numeroMesa)
        {
            MessageBox.Show($"{numeroMesa} seleccionada", "Mesa", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

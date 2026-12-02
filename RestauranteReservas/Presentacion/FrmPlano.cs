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
        }

        private void FrmPlano_Load(object sender, EventArgs e)
        {
            lblLeyenda.Text = "🟢 Disponible   🟡 Reservada   🔴 Fuera de servicio";
            CargarMesas();
        }

        private void CargarMesas()
        {
            flpMesas.Controls.Clear();

            for (int i = 1; i <= 10; i++)
            {
                Button btn = new Button();
                btn.Name = "btnMesa" + i;
                btn.Text = "Mesa " + i + "\n4 pers.";
                btn.Size = new Size(100, 90);
                btn.Font = new Font("Segoe UI", 9f);
                btn.TextAlign = ContentAlignment.MiddleCenter;

                if (i == 3 || i == 6 || i == 9)
                {
                    btn.BackColor = Color.FromArgb(217, 83, 79);
                    btn.Text = "Mesa " + i + "\nFuera de servicio";
                    btn.Enabled = false;
                }
                else if (i == 2 || i == 5 || i == 8)
                {
                    btn.BackColor = Color.FromArgb(240, 173, 78);
                    btn.Click += (s, args) =>
                    {
                        MessageBox.Show("Mesa " + i + "\n⚠️ Ya está reservada", "Información");
                    };
                }
                else
                {
                    btn.BackColor = Color.FromArgb(124, 197, 118);
                    btn.Click += (s, args) =>
                    {
                        var res = MessageBox.Show(
                            "¿Reservar la Mesa " + i + "?\nFecha: " + dtpFecha.Value.ToShortDateString(),
                            "Reservar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (res == DialogResult.Yes)
                        {
                            MessageBox.Show("✅ ¡Reserva confirmada!", "Éxito");
                            CargarMesas();
                        }
                    };
                }

                flpMesas.Controls.Add(btn);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarMesas();
        }

        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {
            CargarMesas();
        }

        private void dtpHoraDesde_ValueChanged(object sender, EventArgs e) { }
        private void dtpHoraHasta_ValueChanged(object sender, EventArgs e) { }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Agregar nueva mesa", "Información");
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Selecciona una mesa primero", "Aviso");
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Cambios guardados ✅", "Información");
        }

        private void btnModoEdicion_Click(object sender, EventArgs e)
        {
            MessageBox.Show("🔧 Modo edición", "Información");
        }
    }
}

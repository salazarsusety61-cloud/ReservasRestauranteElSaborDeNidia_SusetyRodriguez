using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using RestauranteReservas.Datos;

namespace RestauranteReservas.Presentacion
{
    public partial class FrmPlatos : Form
    {
        private readonly Dictionary<string, int> _categorias = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            { "Entradas", 1 },
            { "Platos fuertes", 2 },
            { "Postres", 3 },
            { "Bebidas", 4 }
        };

        public FrmPlatos()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("Escribe el nombre del plato.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtPrecio.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal precio) &&
                    !decimal.TryParse(txtPrecio.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out precio))
                {
                    MessageBox.Show("El precio debe ser un número válido.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (precio < 0)
                {
                    MessageBox.Show("El precio no puede ser negativo.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int? tiempoPreparacion = null;
                if (!string.IsNullOrWhiteSpace(txtTiempo.Text))
                {
                    if (!int.TryParse(txtTiempo.Text.Trim(), out int t) || t <= 0)
                    {
                        MessageBox.Show("El tiempo de preparación debe ser un número entero mayor que 0.", "Aviso",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    tiempoPreparacion = t;
                }

                string descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text)
                    ? string.Empty
                    : txtDescripcion.Text.Trim();

                // Categoría por defecto "Platos fuertes" (id = 2) si el formulario no tiene selector de categoría
                int categoriaId = _categorias["Platos fuertes"];

                ResultadoDatos res = PlatoDatos.Agregar(
                    txtNombre.Text.Trim(),
                    descripcion,
                    precio,
                    tiempoPreparacion,
                    categoriaId
                );

                if (res.Exito)
                {
                    MessageBox.Show("Plato guardado correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show(res.Mensaje, "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el plato: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtPrecio.Clear();
            txtTiempo.Clear();
            chkDisponible.Checked = true;
            txtNombre.Focus();
        }
    }
}
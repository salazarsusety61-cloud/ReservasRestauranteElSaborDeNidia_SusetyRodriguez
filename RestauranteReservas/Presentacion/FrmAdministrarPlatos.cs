using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using RestauranteReservas.Datos;

namespace RestauranteReservas.Presentacion
{
    public partial class FrmAdministrarPlatos : Form
    {
        private int _platoSeleccionadoId = 0;
        private List<PlatoDatos.FilaPlato> _cachePlatos = new List<PlatoDatos.FilaPlato>();

        private readonly Dictionary<string, int> _categorias = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            { "Entradas", 1 },
            { "Platos fuertes", 2 },
            { "Postres", 3 },
            { "Bebidas", 4 }
        };


        public FrmAdministrarPlatos()
        {
            InitializeComponent();

            // Conectar los botones con sus funciones.
            btnAgregar.Click -= btnAgregar_Click;
            btnAgregar.Click += btnAgregar_Click;

            btnModificar.Click -= btnModificar_Click;
            btnModificar.Click += btnModificar_Click;

            btnDesactivar.Click -= btnDesactivar_Click;
            btnDesactivar.Click += btnDesactivar_Click;

            btnLimpiar.Click -= btnLimpiar_Click;
            btnLimpiar.Click += btnLimpiar_Click;

            btnCerrar.Click -= btnCerrar_Click;
            btnCerrar.Click += btnCerrar_Click;

            // Conectar la selección de platillos.
            dgvPlatos.CellClick -= dgvPlatos_CellClick;
            dgvPlatos.CellClick += dgvPlatos_CellClick;

            // Conectar el buscador.
            txtBuscar.TextChanged -= txtBuscar_TextChanged;
            txtBuscar.TextChanged += txtBuscar_TextChanged;

            Shown += (s, e) => EstiloRestaurante.Aplicar(this);

            ConfigurarGrid();

            dgvPlatos.ReadOnly = true;
            dgvPlatos.MultiSelect = false;
            dgvPlatos.AllowUserToAddRows = false;
            dgvPlatos.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            CargarCategorias();
            CargarPlatos();
        }

        private void ConfigurarGrid()
        {
            dgvPlatos.AutoGenerateColumns = false;
            dgvPlatos.Columns.Clear();

            dgvPlatos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                DataPropertyName = "Id",
                HeaderText = "ID",
                Width = 55
            });
            dgvPlatos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nombre",
                DataPropertyName = "Nombre",
                HeaderText = "Nombre",
                Width = 150
            });
            dgvPlatos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CategoriaNombre",
                DataPropertyName = "CategoriaNombre",
                HeaderText = "Categoría",
                Width = 115
            });
            dgvPlatos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Descripcion",
                DataPropertyName = "Descripcion",
                HeaderText = "Descripción",
                Width = 150
            });
            dgvPlatos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Precio",
                DataPropertyName = "Precio",
                HeaderText = "Precio (₡)",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" },
                Width = 90
            });
            dgvPlatos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TiempoPreparacion",
                DataPropertyName = "TiempoPreparacion",
                HeaderText = "Min",
                Width = 55
            });
            dgvPlatos.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "Disponible",
                DataPropertyName = "Disponible",
                HeaderText = "Disp.",
                Width = 60
            });
        }

        private void CargarCategorias()
        {
            cboCategoria.Items.Clear();
            foreach (var cat in _categorias.Keys)
            {
                cboCategoria.Items.Add(cat);
            }
        }

        private void CargarPlatos()
        {
            try
            {
                _cachePlatos = PlatoDatos.ListarTodos();
                string filtro = (txtBuscar.Text ?? string.Empty).Trim();

                var filtrados = string.IsNullOrEmpty(filtro)
                    ? _cachePlatos
                    : _cachePlatos.Where(p =>
                        p.Nombre.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                        p.CategoriaNombre.Contains(filtro, StringComparison.OrdinalIgnoreCase))
                      .ToList();

                dgvPlatos.DataSource = null;
                dgvPlatos.DataSource = filtrados;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar platos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool LeerFormulario(out string nombre, out int categoriaId, out string descripcion,
                                   out decimal precio, out int? tiempoPreparacion, out string error)
        {
            nombre = txtNombre.Text.Trim();
            descripcion = txtDescripcion.Text.Trim();
            categoriaId = 0;
            precio = 0;
            tiempoPreparacion = null;
            error = string.Empty;

            if (string.IsNullOrWhiteSpace(nombre))
            {
                error = "El nombre del plato es obligatorio.";
                return false;
            }

            string catTexto = cboCategoria.Text.Trim();
            if (!_categorias.TryGetValue(catTexto, out categoriaId))
            {
                error = "Debe seleccionar una categoría válida.";
                return false;
            }

            if (!decimal.TryParse(txtPrecio.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out precio) &&
                !decimal.TryParse(txtPrecio.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out precio))
            {
                error = "Ingrese un precio numérico válido.";
                return false;
            }

            if (precio < 0)
            {
                error = "El precio no puede ser negativo.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtTiempo.Text))
            {
                if (!int.TryParse(txtTiempo.Text.Trim(), out int min) || min <= 0)
                {
                    error = "El tiempo de preparación debe ser un número entero mayor que 0.";
                    return false;
                }
                tiempoPreparacion = min;
            }

            return true;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!LeerFormulario(out string nombre, out int categoriaId, out string descripcion,
                                out decimal precio, out int? tiempo, out string error))
            {
                MessageBox.Show(error, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var res = PlatoDatos.Agregar(nombre, descripcion, precio, tiempo, categoriaId);
            if (res.Exito)
            {
                MessageBox.Show("Plato agregado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarPlatos();
            }
            else
            {
                MessageBox.Show(res.Mensaje, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (_platoSeleccionadoId <= 0)
            {
                MessageBox.Show("Seleccione un plato de la tabla para modificar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!LeerFormulario(out string nombre, out int categoriaId, out string descripcion,
                                out decimal precio, out int? tiempo, out string error))
            {
                MessageBox.Show(error, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var fila = new PlatoDatos.FilaPlato
            {
                Id = _platoSeleccionadoId,
                Nombre = nombre,
                CategoriaId = categoriaId,
                Descripcion = descripcion,
                Precio = precio,
                TiempoPreparacion = tiempo,
                Disponible = chkDisponible.Checked
            };

            var res = PlatoDatos.Modificar(fila);
            if (res.Exito)
            {
                MessageBox.Show("Plato actualizado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarPlatos();
            }
            else
            {
                MessageBox.Show(res.Mensaje, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            if (_platoSeleccionadoId <= 0)
            {
                MessageBox.Show("Seleccione un plato de la tabla para desactivar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var res = PlatoDatos.DarDeBaja(_platoSeleccionadoId);
            MessageBox.Show(res.Mensaje, res.Exito ? "Información" : "Aviso",
                MessageBoxButtons.OK, res.Exito ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (res.Exito)
            {
                LimpiarCampos();
                CargarPlatos();
            }
        }

        private void dgvPlatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvPlatos.Rows.Count) return;

            if (dgvPlatos.Rows[e.RowIndex].DataBoundItem is PlatoDatos.FilaPlato fila)
            {
                _platoSeleccionadoId = fila.Id;
                txtNombre.Text = fila.Nombre;
                cboCategoria.Text = fila.CategoriaNombre;
                txtDescripcion.Text = fila.Descripcion;
                txtPrecio.Text = fila.Precio.ToString("0.##", CultureInfo.CurrentCulture);
                txtTiempo.Text = fila.TiempoPreparacion?.ToString() ?? string.Empty;
                chkDisponible.Checked = fila.Disponible;
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarPlatos();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            _platoSeleccionadoId = 0;
            txtNombre.Clear();
            cboCategoria.SelectedIndex = -1;
            txtDescripcion.Clear();
            txtPrecio.Clear();
            txtTiempo.Clear();
            chkDisponible.Checked = true;
            dgvPlatos.ClearSelection();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvPlatos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
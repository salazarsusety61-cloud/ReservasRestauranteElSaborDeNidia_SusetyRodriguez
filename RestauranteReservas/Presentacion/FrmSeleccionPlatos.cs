using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using RestauranteReservas.Datos;
using RestauranteReservas.Entidades;

namespace RestauranteReservas.Presentacion
{
    public partial class FrmSeleccionPlatos : Form
    {
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public List<LineaFactura> LineasSeleccionadas { get; private set; } = new List<LineaFactura>();
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public decimal Subtotal { get; private set; } = 0m;

        public FrmSeleccionPlatos()
        {
            InitializeComponent();
            Shown += (s, e) => EstiloRestaurante.Aplicar(this);
            ConfigurarGrid();
            CargarPlatos();
            ActualizarTotal();
        }

        private void ConfigurarGrid()
        {
            dgvPlatos.AutoGenerateColumns = false;
            dgvPlatos.AllowUserToAddRows = false;
            dgvPlatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPlatos.Width = 560;

            dgvPlatos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "ID",
                DataPropertyName = "Id",
                Width = 50,
                Visible = false
            });

            dgvPlatos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nombre",
                HeaderText = "Plato",
                DataPropertyName = "Nombre",
                Width = 200
            });

            dgvPlatos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Precio",
                HeaderText = "Precio",
                DataPropertyName = "Precio",
                Width = 90,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgvPlatos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Categoria",
                HeaderText = "Categoría",
                DataPropertyName = "Categoria",
                Width = 120
            });

            dgvPlatos.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "Agregar",
                HeaderText = "Agregar",
                Text = "+",
                UseColumnTextForButtonValue = true,
                Width = 70
            });

            dgvPlatos.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "Quitar",
                HeaderText = "Quitar",
                Text = "-",
                UseColumnTextForButtonValue = true,
                Width = 70
            });
        }

        private void CargarPlatos()
        {
            try
            {
                var lista = PlatoDatos.Listar(true);
                dgvPlatos.DataSource = lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar platos: " + ex.Message);
            }
        }

        private void dgvPlatos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var plato = (PlatoDatos.FilaPlato)dgvPlatos.Rows[e.RowIndex].DataBoundItem;

            if (e.ColumnIndex == dgvPlatos.Columns["Agregar"].Index)
            {
                var existente = LineasSeleccionadas.FirstOrDefault(l => l.PlatoId == plato.Id);
                if (existente != null)
                    existente.Cantidad++;
                else
                    LineasSeleccionadas.Add(new LineaFactura
                    {
                        PlatoId = plato.Id,
                        Descripcion = plato.Nombre,
                        PrecioUnitario = plato.Precio,
                        Cantidad = 1
                    });
                ActualizarTotal();
            }
            else if (e.ColumnIndex == dgvPlatos.Columns["Quitar"].Index)
            {
                var existente = LineasSeleccionadas.FirstOrDefault(l => l.PlatoId == plato.Id);
                if (existente != null)
                {
                    existente.Cantidad--;
                    if (existente.Cantidad <= 0)
                        LineasSeleccionadas.Remove(existente);
                }
                ActualizarTotal();
            }
        }

        private void ActualizarTotal()
        {
            Subtotal = LineasSeleccionadas.Sum(l => l.Subtotal);
            lblTotal.Text = $"Subtotal: {Subtotal:C2}";
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (LineasSeleccionadas.Count == 0)
            {
                var respuesta = MessageBox.Show(
                    "No has seleccionado ningún plato.\n¿Generar factura solo con servicios?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (respuesta != DialogResult.Yes)
                    return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
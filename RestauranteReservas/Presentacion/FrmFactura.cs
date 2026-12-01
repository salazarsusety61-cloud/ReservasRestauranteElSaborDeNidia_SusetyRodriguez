using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using RestauranteReservas.Entidades;
using RestauranteReservas.Logica;
using RestauranteReservas.Reportes;

namespace RestauranteReservas.Presentacion
{
    public partial class FrmFactura : Form
    {
        private readonly Factura _factura;
        private readonly DataGridView dgvLineas = new DataGridView();

        public FrmFactura(Factura factura)
        {
            _factura = factura ?? throw new ArgumentNullException(nameof(factura));

            Text = $"Factura N.º {_factura.Numero:D4} — {_factura.NombreRestaurante}";
            Size = new Size(720, 560);
            StartPosition = FormStartPosition.CenterParent;

            ConstruirInterfaz();
        }

        public FrmFactura()
        {
        }

        private void ConstruirInterfaz()
        {
            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 115, Padding = new Padding(16) };
            var lblTitulo = new Label
            {
                Text = _factura.NombreRestaurante,
                Font = new Font(Font.FontFamily, 15, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, 12)
            };
            var lblMeta = new Label
            {
                Text = $"Factura N.º {_factura.Numero:D4}   |   Emisión: {_factura.FechaEmision:dd/MM/yyyy HH:mm}\n" +
                       $"Cliente: {_factura.NombreCliente}   |   Mesa: #{_factura.NumeroMesa}\n" +
                       $"Fecha reserva: {_factura.FechaReserva:dd/MM/yyyy}   |   Horario: {_factura.HoraInicio:hh\\:mm} - {_factura.HoraFin:hh\\:mm}",
                AutoSize = true,
                Location = new Point(16, 46)
            };
            pnlTop.Controls.AddRange(new Control[] { lblTitulo, lblMeta });

            dgvLineas.Dock = DockStyle.Fill;
            dgvLineas.ReadOnly = true;
            dgvLineas.AllowUserToAddRows = false;
            dgvLineas.AllowUserToDeleteRows = false;
            dgvLineas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLineas.DataSource = _factura.Lineas.Select(l => new
            {
                Descripción = l.Descripcion,
                Cantidad = l.Cantidad,
                PrecioUnitario = FacturaLogica.FormatearColones(l.PrecioUnitario),
                Subtotal = FacturaLogica.FormatearColones(l.Subtotal)
            }).ToList();

            var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 135, Padding = new Padding(16) };
            var lblTotales = new Label
            {
                Text = $"Subtotal: {FacturaLogica.FormatearColones(_factura.Subtotal)}\n" +
                       $"Servicio ({_factura.PorcentajeServicio:0.##}%): {FacturaLogica.FormatearColones(_factura.MontoServicio)}\n" +
                       $"IVA ({_factura.PorcentajeIva:0.##}%): {FacturaLogica.FormatearColones(_factura.MontoIva)}\n" +
                       $"TOTAL A PAGAR: {FacturaLogica.FormatearColones(_factura.Total)}",
                Font = new Font(Font.FontFamily, 10.5f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, 12)
            };

            var btnPdf = new Button { Text = "Descargar PDF", Size = new Size(140, 34), Location = new Point(400, 45) };
            btnPdf.Click += BtnPdf_Click;

            var btnCerrar = new Button { Text = "Cerrar", Size = new Size(110, 34), Location = new Point(555, 45) };
            btnCerrar.Click += (_, _) => Close();

            pnlBottom.Controls.AddRange(new Control[] { lblTotales, btnPdf, btnCerrar });

            Controls.Add(dgvLineas);
            Controls.Add(pnlBottom);
            Controls.Add(pnlTop);
        }

        private void BtnPdf_Click(object? sender, EventArgs e)
        {
            try
            {
                using SaveFileDialog dlgGuardar = new SaveFileDialog
                {
                    Filter = "Archivo PDF (*.pdf)|*.pdf",
                    FileName = "Factura_" + _factura.Numero.ToString("D4") + ".pdf"
                };

                if (dlgGuardar.ShowDialog() == DialogResult.OK)
                {
                    FacturaPdf.Generar(_factura, dlgGuardar.FileName);
                    MessageBox.Show($"Factura guardada en:\n{dlgGuardar.FileName}",
                        "PDF generado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo generar el PDF: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Label lblNumFactura;
        private Label lblFecha;
        private Label lblCliente;
        private Label lblDetalle;

        private void InitializeComponent()
        {
            lblNumFactura = new Label();
            lblFecha = new Label();
            lblCliente = new Label();
            lblDetalle = new Label();
            dgvItems = new DataGridView();
            lblTotal = new Label();
            btnCerrar = new Button();
            btnImprimir = new Button();
            lblSubtotal = new Label();
            lblImpuesto = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            SuspendLayout();
            // 
            // lblNumFactura
            // 
            lblNumFactura.AutoSize = true;
            lblNumFactura.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNumFactura.Location = new Point(118, 24);
            lblNumFactura.Name = "lblNumFactura";
            lblNumFactura.Size = new Size(73, 20);
            lblNumFactura.TabIndex = 0;
            lblNumFactura.Text = "N°Factura";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(21, 76);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(50, 20);
            lblFecha.TabIndex = 1;
            lblFecha.Text = "Fecha:";
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(21, 110);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(58, 20);
            lblCliente.TabIndex = 2;
            lblCliente.Text = "Cliente:";
            // 
            // lblDetalle
            // 
            lblDetalle.AutoSize = true;
            lblDetalle.Location = new Point(21, 150);
            lblDetalle.Name = "lblDetalle";
            lblDetalle.Size = new Size(137, 20);
            lblDetalle.TabIndex = 3;
            lblDetalle.Text = "Detalle del pedido:";
            // 
            // dgvItems
            // 
            dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItems.Location = new Point(225, 42);
            dgvItems.Name = "dgvItems";
            dgvItems.ReadOnly = true;
            dgvItems.RowHeadersVisible = false;
            dgvItems.RowHeadersWidth = 51;
            dgvItems.Size = new Size(321, 128);
            dgvItems.TabIndex = 4;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.ForeColor = Color.DarkRed;
            lblTotal.Location = new Point(55, 298);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(50, 20);
            lblTotal.TabIndex = 5;
            lblTotal.Text = "TOTAL";
            // 
            // btnCerrar
            // 
            btnCerrar.DialogResult = DialogResult.Cancel;
            btnCerrar.Location = new Point(76, 398);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(94, 29);
            btnCerrar.TabIndex = 6;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // btnImprimir
            // 
            btnImprimir.Location = new Point(213, 398);
            btnImprimir.Name = "btnImprimir";
            btnImprimir.Size = new Size(100, 35);
            btnImprimir.TabIndex = 7;
            btnImprimir.Text = "Imprimir";
            btnImprimir.UseVisualStyleBackColor = true;
            btnImprimir.Click += btnImprimir_Click;
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(21, 186);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(68, 20);
            lblSubtotal.TabIndex = 8;
            lblSubtotal.Text = "Subtotal:";
            lblSubtotal.Click += lblSubtotal_Click;
            // 
            // lblImpuesto
            // 
            lblImpuesto.AutoSize = true;
            lblImpuesto.Location = new Point(21, 226);
            lblImpuesto.Name = "lblImpuesto";
            lblImpuesto.Size = new Size(112, 20);
            lblImpuesto.TabIndex = 9;
            lblImpuesto.Text = "Impuesto(13%):";
            // 
            // FrmFactura
            // 
            ClientSize = new Size(558, 576);
            Controls.Add(lblImpuesto);
            Controls.Add(lblSubtotal);
            Controls.Add(btnImprimir);
            Controls.Add(btnCerrar);
            Controls.Add(lblTotal);
            Controls.Add(dgvItems);
            Controls.Add(lblDetalle);
            Controls.Add(lblCliente);
            Controls.Add(lblFecha);
            Controls.Add(lblNumFactura);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "FrmFactura";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Factura";
            Load += btnImprimir_Click;
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        private DataGridView dgvItems;
        private Label lblTotal;
        private Button btnCerrar;
        private Button btnImprimir;
        private Label lblSubtotal;
        private Label lblImpuesto;

        private void lblSubtotal_Click(object sender, EventArgs e)
        {

        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {

        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {

        }
    }
}
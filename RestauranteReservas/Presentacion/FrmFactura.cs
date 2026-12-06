using System;
using System.Windows.Forms;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using RestauranteReservas.Entidades;
using RestauranteReservas.Datos;

namespace RestauranteReservas.Presentacion
{
    public partial class FrmFactura : Form
    {
        // Variables
        private Factura? _factura = null;

        // Constructor vacío — lo necesita el diseñador
        public FrmFactura()
        {
            InitializeComponent();
        }

        // Constructor que recibe un objeto Factura
        public FrmFactura(Factura factura) : this()
        {
            _factura = factura;
        }

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblNumFactura = new Label();
            lblFecha = new Label();
            lblCliente = new Label();
            lblDetalle = new Label();
            lblSubtotal = new Label();
            lblIva = new Label();
            lblTotal = new Label();
            btnCerrar = new Button();
            btnDescargar = new Button();
            dgvDetalle = new DataGridView();
            lblMensaje = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
            SuspendLayout();

            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Showcard Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(37, 35);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(196, 26);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "FACTURA DE VENTA";

            lblNumFactura.AutoSize = true;
            lblNumFactura.Location = new Point(29, 101);
            lblNumFactura.Name = "lblNumFactura";
            lblNumFactura.Size = new Size(87, 20);
            lblNumFactura.TabIndex = 1;
            lblNumFactura.Text = "Factura N.º: ";

            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(30, 143);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(50, 20);
            lblFecha.TabIndex = 2;
            lblFecha.Text = "Fecha:";

            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(30, 183);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(58, 20);
            lblCliente.TabIndex = 3;
            lblCliente.Text = "Cliente:";

            lblDetalle.AutoSize = true;
            lblDetalle.Location = new Point(12, 232);
            lblDetalle.Name = "lblDetalle";
            lblDetalle.Size = new Size(149, 20);
            lblDetalle.TabIndex = 4;
            lblDetalle.Text = "Detalle del consumo:";

            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(29, 282);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(68, 20);
            lblSubtotal.TabIndex = 5;
            lblSubtotal.Text = "Subtotal:";

            lblIva.AutoSize = true;
            lblIva.Location = new Point(37, 334);
            lblIva.Name = "lblIva";
            lblIva.Size = new Size(34, 20);
            lblIva.TabIndex = 6;
            lblIva.Text = "IVA:";

            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(37, 394);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(57, 20);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "TOTAL: ";

            btnCerrar.Location = new Point(153, 569);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(94, 29);
            btnCerrar.TabIndex = 8;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;

            btnDescargar.Location = new Point(30, 569);
            btnDescargar.Name = "btnDescargar";
            btnDescargar.Size = new Size(94, 29);
            btnDescargar.TabIndex = 9;
            btnDescargar.Text = "Descargar PDF";
            btnDescargar.UseVisualStyleBackColor = true;
            btnDescargar.Click += btnDescargar_Click;

            dgvDetalle.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalle.Location = new Point(216, 207);
            dgvDetalle.Name = "dgvDetalle";
            dgvDetalle.RowHeadersWidth = 51;
            dgvDetalle.Size = new Size(300, 188);
            dgvDetalle.TabIndex = 10;

            lblMensaje.AutoSize = true;
            lblMensaje.Location = new Point(39, 449);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(411, 20);
            lblMensaje.TabIndex = 11;
            lblMensaje.Text = "¡Gracias por preferir El Sabor de Nidia! Su pedido #[número]";

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(762, 646);
            Controls.Add(lblMensaje);
            Controls.Add(dgvDetalle);
            Controls.Add(btnDescargar);
            Controls.Add(btnCerrar);
            Controls.Add(lblTotal);
            Controls.Add(lblIva);
            Controls.Add(lblSubtotal);
            Controls.Add(lblDetalle);
            Controls.Add(lblCliente);
            Controls.Add(lblFecha);
            Controls.Add(lblNumFactura);
            Controls.Add(lblTitulo);
            Name = "FrmFactura";
            Text = "FACTURA";
            Load += FrmFactura_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void FrmFactura_Load(object sender, EventArgs e)
        {
            if (_factura != null)
            {
                // Mostramos los datos reales de la factura
                lblNumFactura.Text = _factura.Id.ToString("D5");
                lblFecha.Text = _factura.FechaEmision.ToString("dd/MM/yyyy");
                lblCliente.Text = _factura.NombreCliente;

                lblSubtotal.Text = $"₡{_factura.Subtotal:N0}";
                lblIva.Text = $"₡{_factura.MontoIva:N0}";
                lblTotal.Text = $"₡{_factura.Total:N0}";

                lblMensaje.Text = $"¡Gracias por preferir El Sabor de Nidia!\nSu pedido #{_factura.Id:D5}";
            }
            else
            {
                MessageBox.Show(
                    "No hay datos de factura para mostrar.\nPrimero guarda una factura en la base de datos.",
                    "Información",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDescargar_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog guardar = new SaveFileDialog();
                guardar.Filter = "Archivo PDF (*.pdf)|*.pdf";
                guardar.FileName = "Factura_000001.pdf";

                if (guardar.ShowDialog() == DialogResult.OK)
                {
                    using (var writer = new PdfWriter(guardar.FileName))
                    using (var pdf = new PdfDocument(writer))
                    using (var documento = new Document(pdf))
                    {
                        documento.Add(
                            new Paragraph("FACTURA DE VENTA")
                                .SetTextAlignment(TextAlignment.CENTER)
                                .SetFontSize(22)
                        );
                        documento.Add(
                            new Paragraph("El Sabor de Nidia")
                                .SetTextAlignment(TextAlignment.CENTER)
                                .SetFontSize(14)
                        );
                        documento.Add(new Paragraph("Comida Casera Tradicional")
                            .SetTextAlignment(TextAlignment.CENTER));
                        documento.Add(new Paragraph("========================================"));

                        string numFactura = _factura != null ? _factura.Id.ToString("D5") : "000001";
                        string fecha = _factura != null ? _factura.FechaEmision.ToString("dd/MM/yyyy") : DateTime.Now.ToString("dd/MM/yyyy");
                        string cliente = _factura != null ? _factura.NombreCliente : "María López";
                        string subtotal = _factura != null ? _factura.Subtotal.ToString("N0") : "15.000";
                        string iva = _factura != null ? _factura.MontoIva.ToString("N0") : "1.950";
                        string total = _factura != null ? _factura.Total.ToString("N0") : "16.950";

                        documento.Add(new Paragraph($"Número: {numFactura}"));
                        documento.Add(new Paragraph($"Fecha: {fecha}"));
                        documento.Add(new Paragraph($"Cliente: {cliente}"));
                        documento.Add(new Paragraph("\nDetalle del consumo:"));

                        var tabla = new Table(new float[] { 3, 1, 2, 2 }).UseAllAvailableWidth();
                        tabla.AddHeaderCell("Descripción");
                        tabla.AddHeaderCell("Cant.");
                        tabla.AddHeaderCell("Precio");
                        tabla.AddHeaderCell("Total");

                        tabla.AddCell("Plato especial");
                        tabla.AddCell("2");
                        tabla.AddCell("₡7.500");
                        tabla.AddCell("₡15.000");
                        tabla.AddCell("Refresco");
                        tabla.AddCell("2");
                        tabla.AddCell("₡975");
                        tabla.AddCell("₡1.950");

                        documento.Add(tabla);

                        documento.Add(new Paragraph($"\nSubtotal: ₡{subtotal}"));
                        documento.Add(new Paragraph($"IVA (13%): ₡{iva}"));
                        documento.Add(new Paragraph($"TOTAL: ₡{total}").SetFontSize(14));
                        documento.Add(new Paragraph("\n¡Gracias por su preferencia!")
                            .SetTextAlignment(TextAlignment.CENTER));
                    }

                    MessageBox.Show(
                        $"Factura generada correctamente en:\n{guardar.FileName}",
                        "PDF Generado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al generar el PDF: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Declaración de controles
        private Label lblTitulo;
        private Label lblNumFactura;
        private Label lblFecha;
        private Label lblCliente;
        private Label lblDetalle;
        private Label lblSubtotal;
        private Label lblIva;
        private Label lblTotal;
        private Button btnCerrar;
        private Button btnDescargar;
        private DataGridView dgvDetalle;
        private Label lblMensaje;
    }
}

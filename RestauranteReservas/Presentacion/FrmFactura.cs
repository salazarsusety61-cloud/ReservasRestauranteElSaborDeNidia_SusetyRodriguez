
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using RestauranteReservas.Entidades;
using RestauranteReservas.Datos;

namespace RestauranteReservas.Presentacion
{
    public partial class FrmFactura : Form
    {
        private Factura? _factura = null;
        private string _errorFactura = "";

        public FrmFactura()
        {
            InitializeComponent();

            Shown += (s, e) =>
            {
                EstiloRestaurante.Aplicar(this);
            };
        }

        public FrmFactura(Factura factura) : this()
        {
            _factura = factura;
        }

        public FrmFactura(int reservaId) : this()
        {
            try
            {
                _factura = FacturaDatos.ObtenerPorReservaId(reservaId);

                if (_factura == null)
                {
                    var resultado =
                        FacturaDatos.GuardarOActualizarPorReserva(reservaId);

                    if (resultado.Exito)
                    {
                        _factura =
                            FacturaDatos.ObtenerPorReservaId(reservaId);
                    }
                    else
                    {
                        _errorFactura = resultado.Mensaje;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorFactura = ex.Message;
            }
        }

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblNumFactura = new Label();
            lblFecha = new Label();
            lblCliente = new Label();
            lblMesa = new Label();
            lblDetalle = new Label();
            lblSubtotal = new Label();
            lblServicio = new Label();
            lblIva = new Label();
            lblTotal = new Label();
            lblMensaje = new Label();

            btnCerrar = new Button();
            btnDescargar = new Button();
            dgvDetalle = new DataGridView();

            SuspendLayout();

            // Ventana principal
            Text = "Factura - El Sabor de Nidia";
            ClientSize = new Size(850, 720);
            MinimumSize = new Size(870, 760);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F);

            // Título
            lblTitulo.Text = "EL SABOR DE NIDIA";
            lblTitulo.Font = new Font(
                "Segoe UI", 23F, FontStyle.Bold);

            lblTitulo.ForeColor = Color.FromArgb(73, 49, 36);
            lblTitulo.SetBounds(30, 20, 790, 45);
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;

            // Información de la factura
            lblNumFactura.Text = "Factura N.º:";
            lblNumFactura.SetBounds(30, 85, 790, 28);

            lblFecha.Text = "Fecha:";
            lblFecha.SetBounds(30, 115, 790, 28);

            lblCliente.Text = "Cliente:";
            lblCliente.SetBounds(30, 145, 790, 28);

            lblMesa.Text = "Mesa:";
            lblMesa.SetBounds(30, 175, 790, 28);

            lblDetalle.Text = "DETALLE DEL CONSUMO";
            lblDetalle.Font = new Font(
                "Segoe UI", 11F, FontStyle.Bold);

            lblDetalle.SetBounds(30, 215, 790, 30);

            // Tabla de platos
            dgvDetalle.SetBounds(30, 250, 790, 220);
            dgvDetalle.ReadOnly = true;
            dgvDetalle.AllowUserToAddRows = false;
            dgvDetalle.AllowUserToDeleteRows = false;
            dgvDetalle.RowHeadersVisible = false;
            dgvDetalle.AutoGenerateColumns = true;

            dgvDetalle.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvDetalle.BackgroundColor = Color.White;

            // Montos
            lblSubtotal.SetBounds(30, 485, 790, 28);
            lblServicio.SetBounds(30, 515, 790, 28);
            lblIva.SetBounds(30, 545, 790, 28);
            lblTotal.SetBounds(30, 575, 790, 35);

            lblTotal.Font = new Font(
                "Segoe UI", 15F, FontStyle.Bold);

            lblTotal.ForeColor = Color.DarkGreen;

            // Mensaje de agradecimiento
            lblMensaje.SetBounds(30, 615, 790, 30);
            lblMensaje.TextAlign =
                ContentAlignment.MiddleCenter;

            // Botón descargar
            btnDescargar.Text = "Descargar PDF";
            btnDescargar.SetBounds(30, 660, 200, 40);
            btnDescargar.Cursor = Cursors.Hand;
            btnDescargar.Click += btnDescargar_Click;

            // Botón cerrar
            btnCerrar.Text = "Cerrar";
            btnCerrar.SetBounds(620, 660, 200, 40);
            btnCerrar.Cursor = Cursors.Hand;
            btnCerrar.Click += btnCerrar_Click;

            Controls.AddRange(new Control[]
            {
                lblTitulo,
                lblNumFactura,
                lblFecha,
                lblCliente,
                lblMesa,
                lblDetalle,
                dgvDetalle,
                lblSubtotal,
                lblServicio,
                lblIva,
                lblTotal,
                lblMensaje,
                btnDescargar,
                btnCerrar
            });

            Load += FrmFactura_Load;

            ResumeLayout(false);
        }

        private void FrmFactura_Load(object sender, EventArgs e)
        {
            if (_factura == null)
            {
                btnDescargar.Enabled = false;

                MessageBox.Show(
                    "No se pudo cargar la factura.\n\n" +
                    _errorFactura,
                    "Información de factura",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            lblNumFactura.Text =
                $"Factura N.º: {_factura.Id:D6}";

            lblFecha.Text =
                $"Fecha: {_factura.FechaEmision:dd/MM/yyyy HH:mm}";

            lblCliente.Text =
                $"Cliente: {_factura.NombreCliente}";

            lblMesa.Text =
                $"Mesa: {_factura.NumeroMesa}";

            lblSubtotal.Text =
                $"Subtotal: ₡{_factura.Subtotal:N2}";

            lblServicio.Text =
                $"Servicio: ₡{_factura.MontoServicio:N2}";

            lblIva.Text =
                $"IVA: ₡{_factura.MontoIva:N2}";

            lblTotal.Text =
                $"TOTAL: ₡{_factura.Total:N2}";

            if (_factura.Lineas != null)
            {
                dgvDetalle.DataSource = _factura.Lineas
                    .Select(d => new
                    {
                        Plato = d.Descripcion,
                        Cantidad = d.Cantidad,
                        Precio = d.PrecioUnitario,
                        Importe = d.Cantidad * d.PrecioUnitario
                    }).ToList();

                if (dgvDetalle.Columns.Contains("Precio"))
                {
                    dgvDetalle.Columns["Precio"]
                        .DefaultCellStyle.Format = "N2";
                }

                if (dgvDetalle.Columns.Contains("Importe"))
                {
                    dgvDetalle.Columns["Importe"]
                        .DefaultCellStyle.Format = "N2";
                }
            }

            lblMensaje.Text =
                "¡Gracias por preferir El Sabor de Nidia!";

            btnDescargar.Enabled = true;
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnDescargar_Click(object sender, EventArgs e)
        {
            if (_factura == null)
            {
                MessageBox.Show(
                    "No hay una factura disponible para descargar.",
                    "Factura",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            using var dialog = new SaveFileDialog
            {
                Title = "Guardar factura en PDF",
                Filter = "Archivos PDF (*.pdf)|*.pdf",
                DefaultExt = "pdf",
                AddExtension = true,
                OverwritePrompt = true,
                FileName = $"Factura_{_factura.Id:D6}.pdf",
                InitialDirectory = Environment.GetFolderPath(
                    Environment.SpecialFolder.MyDocuments)
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                QuestPDF.Settings.License =
                    QuestPDF.Infrastructure.LicenseType.Community;

                RestauranteReservas.Reportes.FacturaPdf.Generar(
                    _factura,
                    dialog.FileName
                );

                if (!File.Exists(dialog.FileName) ||
                    new FileInfo(dialog.FileName).Length == 0)
                {
                    throw new IOException(
                        "No se pudo crear el archivo PDF.");
                }

                MessageBox.Show(
                    "¡Factura descargada correctamente!\n\n" +
                    "Archivo guardado en:\n" +
                    dialog.FileName,
                    "Descarga exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al generar el PDF:\n" + ex.Message,
                    "Error de descarga",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private Label lblTitulo;
        private Label lblNumFactura;
        private Label lblFecha;
        private Label lblCliente;
        private Label lblMesa;
        private Label lblDetalle;
        private Label lblSubtotal;
        private Label lblServicio;
        private Label lblIva;
        private Label lblTotal;
        private Label lblMensaje;

        private Button btnCerrar;
        private Button btnDescargar;
        private DataGridView dgvDetalle;
    }
}

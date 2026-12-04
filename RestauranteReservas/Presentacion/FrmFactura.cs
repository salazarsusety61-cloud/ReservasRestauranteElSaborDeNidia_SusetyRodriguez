using System;
using System.Windows.Forms;
using RestauranteReservas.Entidades;

namespace RestauranteReservas.Presentacion
{
    public partial class FrmFactura : Form
    {
        private Factura? _factura;

        public FrmFactura()
        {
            InitializeComponent();
            this.Shown += FrmFactura_Shown;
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
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(81, 44);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(71, 20);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "FACTURA";
            lblTitulo.Click += label1_Click;
            // 
            // lblNumFactura
            // 
            lblNumFactura.AutoSize = true;
            lblNumFactura.Location = new Point(29, 101);
            lblNumFactura.Name = "lblNumFactura";
            lblNumFactura.Size = new Size(87, 20);
            lblNumFactura.TabIndex = 1;
            lblNumFactura.Text = "Factura N.º: ";
            lblNumFactura.Click += lblNumFactura_Click;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(30, 143);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(50, 20);
            lblFecha.TabIndex = 2;
            lblFecha.Text = "Fecha:";
            lblFecha.Click += lblFecha_Click;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(30, 183);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(58, 20);
            lblCliente.TabIndex = 3;
            lblCliente.Text = "Cliente:";
            lblCliente.Click += lblCliente_Click;
            // 
            // lblDetalle
            // 
            lblDetalle.AutoSize = true;
            lblDetalle.Location = new Point(30, 232);
            lblDetalle.Name = "lblDetalle";
            lblDetalle.Size = new Size(149, 20);
            lblDetalle.TabIndex = 4;
            lblDetalle.Text = "Detalle del consumo:";
            lblDetalle.Click += lblDetalle_Click;
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(29, 282);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(68, 20);
            lblSubtotal.TabIndex = 5;
            lblSubtotal.Text = "Subtotal:";
            lblSubtotal.Click += lblSubtotal_Click;
            // 
            // lblIva
            // 
            lblIva.AutoSize = true;
            lblIva.Location = new Point(37, 334);
            lblIva.Name = "lblIva";
            lblIva.Size = new Size(34, 20);
            lblIva.TabIndex = 6;
            lblIva.Text = "IVA:";
            lblIva.Click += lblIva_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(37, 394);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(57, 20);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "TOTAL: ";
            lblTotal.Click += lblTotal_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(189, 569);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(94, 29);
            btnCerrar.TabIndex = 8;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click_1;
            // 
            // btnDescargar
            // 
            btnDescargar.Location = new Point(89, 569);
            btnDescargar.Name = "btnDescargar";
            btnDescargar.Size = new Size(94, 29);
            btnDescargar.TabIndex = 9;
            btnDescargar.Text = "Descargar PDF";
            btnDescargar.UseVisualStyleBackColor = true;
            btnDescargar.Click += btnDescargar_Click;
            // 
            // FrmFactura
            // 
            ClientSize = new Size(282, 646);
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
            ResumeLayout(false);
            PerformLayout();

        }

        public FrmFactura(Factura factura) : this()
        {
            _factura = factura;
        }

        private void FrmFactura_Shown(object sender, EventArgs e)
        {
            foreach (Control control in this.Controls)
            {
                if (control.Name == "lblNumFactura") control.Text = "0001";
                if (control.Name == "lblFecha") control.Text = DateTime.Now.ToShortDateString();
                if (control.Name == "lblCliente") control.Text = "María López";
                if (control.Name == "lblDetalle") control.Text = "Plato especial x2, Refrescos x2";
                if (control.Name == "lblSubtotal") control.Text = "₡15.000";
                if (control.Name == "lblImpuesto") control.Text = "₡1.950";
                if (control.Name == "lblTotal") control.Text = "₡16.950";
            }

            var dgv = this.Controls.Find("dgvItems", true);
            if (dgv.Length > 0)
            {
                DataGridView grid = (DataGridView)dgv[0];
                grid.Rows.Clear();
                grid.Rows.Add("Plato especial", "2", "₡7.500", "₡15.000");
                grid.Rows.Add("Refresco", "2", "₡1.000", "₡2.000");
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Factura generada como PDF", "Imprimir");
        }

        private Label lblTitulo;

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private Label lblNumFactura;
        private Label lblFecha;
        private Label lblCliente;
        private Label lblDetalle;
        private Label lblSubtotal;
        private Label lblIva;
        private Label lblTotal;
        private Button btnCerrar;

        private void lblNumFactura_Click(object sender, EventArgs e)
        {

        }

        private void lblFecha_Click(object sender, EventArgs e)
        {

        }

        private void lblCliente_Click(object sender, EventArgs e)
        {

        }

        private void lblDetalle_Click(object sender, EventArgs e)
        {

        }

        private void lblSubtotal_Click(object sender, EventArgs e)
        {

        }

        private void lblIva_Click(object sender, EventArgs e)
        {

        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }

        private void btnCerrar_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private Button btnDescargar;

        private void btnDescargar_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog guardar = new SaveFileDialog();
                guardar.Filter = "Archivo PDF (*.pdf)|*.pdf";
                guardar.FileName = "Factura.pdf";

                if (guardar.ShowDialog() == DialogResult.OK)
                {
                    string contenido = "                FACTURA\r\n" +
                                       "================================\r\n" +
                                       "Número: 0001\r\n" +
                                       "Fecha: " + DateTime.Now.ToShortDateString() + "\r\n" +
                                       "Cliente: María López\r\n" +
                                       "--------------------------------\r\n" +
                                       "Detalle:\r\n" +
                                       "- Ensalada César × 1      ₡8,500.00\r\n" +
                                       "- Refresco × 2           ₡6,450.00\r\n" +
                                       "--------------------------------\r\n" +
                                       "Subtotal:   ₡14,950.00\r\n" +
                                       "IVA (13%):  ₡1,943.50\r\n" +
                                       "TOTAL:      ₡16,893.50\r\n" +
                                       "\r\n" +
                                       "¡Gracias por su preferencia!";

                    System.IO.File.WriteAllText(guardar.FileName, contenido);

                    MessageBox.Show(" Factura guardada correctamente en:\n" + guardar.FileName,
                        "PDF Generado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
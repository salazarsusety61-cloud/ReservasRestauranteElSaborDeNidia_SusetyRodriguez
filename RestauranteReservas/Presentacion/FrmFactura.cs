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
            throw new NotImplementedException();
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
    }
}
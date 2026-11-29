using System;
using System.Drawing;
using System.Windows.Forms;

namespace RestauranteReservas.Presentacion
{
#nullable enable
    partial class FrmCocina
    {
        private System.ComponentModel.IContainer? components = null;
        private DateTimePicker dtpFecha = null!;
        private Button btnActualizar = null!;
        private DataGridView dgvOrdenes = null!;
        private Label lblResumen = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dtpFecha = new DateTimePicker();
            this.btnActualizar = new Button();
            this.dgvOrdenes = new DataGridView();
            this.lblResumen = new Label();

            var panelTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 54,
                Padding = new Padding(12)
            };

            var lblFecha = new Label
            {
                Text = "Fecha de servicio:",
                AutoSize = true,
                Location = new Point(12, 18)
            };

            this.dtpFecha.Format = DateTimePickerFormat.Short;
            this.dtpFecha.Location = new Point(130, 14);
            this.dtpFecha.Width = 130;

            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.Location = new Point(275, 13);
            this.btnActualizar.Size = new Size(100, 27);

            this.lblResumen.AutoSize = true;
            this.lblResumen.Location = new Point(400, 18);
            this.lblResumen.Font = new Font(this.Font, FontStyle.Bold);

            panelTop.Controls.AddRange(new Control[] { lblFecha, this.dtpFecha, this.btnActualizar, this.lblResumen });

            ((System.ComponentModel.ISupportInitialize)(this.dgvOrdenes)).BeginInit();
            this.dgvOrdenes.Dock = DockStyle.Fill;
            this.dgvOrdenes.ReadOnly = true;
            this.dgvOrdenes.AllowUserToAddRows = false;
            this.dgvOrdenes.AllowUserToDeleteRows = false;
            this.dgvOrdenes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrdenes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(844, 481);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Vista de Cocina — Órdenes por Fecha";

            this.Controls.Add(this.dgvOrdenes);
            this.Controls.Add(panelTop);

            ((System.ComponentModel.ISupportInitialize)(this.dgvOrdenes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
#nullable disable
}
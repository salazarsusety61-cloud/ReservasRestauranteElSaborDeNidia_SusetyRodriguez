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
            dtpFecha = new DateTimePicker();
            btnActualizar = new Button();
            dgvOrdenes = new DataGridView();
            lblResumen = new Label();
            panelTop = new Panel();
            lblFecha = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvOrdenes).BeginInit();
            panelTop.SuspendLayout();
            SuspendLayout();
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(130, 14);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(130, 27);
            dtpFecha.TabIndex = 1;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(275, 13);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(100, 27);
            btnActualizar.TabIndex = 2;
            btnActualizar.Text = "Actualizar";
            // 
            // dgvOrdenes
            // 
            dgvOrdenes.AllowUserToAddRows = false;
            dgvOrdenes.AllowUserToDeleteRows = false;
            dgvOrdenes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrdenes.ColumnHeadersHeight = 29;
            dgvOrdenes.Dock = DockStyle.Fill;
            dgvOrdenes.Location = new Point(0, 0);
            dgvOrdenes.Name = "dgvOrdenes";
            dgvOrdenes.ReadOnly = true;
            dgvOrdenes.RowHeadersWidth = 51;
            dgvOrdenes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrdenes.Size = new Size(844, 481);
            dgvOrdenes.TabIndex = 0;
            // 
            // lblResumen
            // 
            lblResumen.AutoSize = true;
            lblResumen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblResumen.Location = new Point(400, 18);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(0, 20);
            lblResumen.TabIndex = 3;
            // 
            // panelTop
            // 
            panelTop.Controls.Add(lblFecha);
            panelTop.Controls.Add(dtpFecha);
            panelTop.Controls.Add(btnActualizar);
            panelTop.Controls.Add(lblResumen);
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(200, 100);
            panelTop.TabIndex = 1;
            // 
            // lblFecha
            // 
            lblFecha.Location = new Point(0, 0);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(100, 23);
            lblFecha.TabIndex = 0;
            // 
            // FrmCocina
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.WhatsApp_Image_2026_12_05_at_12_27_41_AM_png;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(844, 481);
            Controls.Add(dgvOrdenes);
            Controls.Add(panelTop);
            Name = "FrmCocina";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Vista de Cocina — Órdenes por Fecha";
            ((System.ComponentModel.ISupportInitialize)dgvOrdenes).EndInit();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private Label lblFecha;
    }
#nullable disable
}
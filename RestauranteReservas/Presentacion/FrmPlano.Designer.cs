using System.Drawing;
using System.Windows.Forms;

namespace RestauranteReservas.Presentacion
{
    partial class FrmPlano
    {
        private System.ComponentModel.IContainer components = null;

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
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            lblDesde = new Label();
            dtpHoraDesde = new DateTimePicker();
            lblHasta = new Label();
            dtpHoraHasta = new DateTimePicker();
            btnActualizar = new Button();
            btnAgregar = new Button();
            btnEliminar = new Button();
            btnGuardar = new Button();
            btnModoEdicion = new Button();
            flpMesas = new FlowLayoutPanel();
            lblLeyenda = new Label();
            SuspendLayout();

            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(20, 15);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(50, 20);
            lblFecha.Text = "Fecha:";

            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(70, 12);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(107, 27);
            dtpFecha.TabIndex = 1;

            lblDesde.AutoSize = true;
            lblDesde.Location = new Point(300, 15);
            lblDesde.Name = "lblDesde";
            lblDesde.Size = new Size(54, 20);
            lblDesde.Text = "Desde:";

            dtpHoraDesde.Format = DateTimePickerFormat.Time;
            dtpHoraDesde.Location = new Point(360, 12);
            dtpHoraDesde.Name = "dtpHoraDesde";
            dtpHoraDesde.ShowUpDown = true;
            dtpHoraDesde.Size = new Size(120, 27);
            dtpHoraDesde.TabIndex = 3;

            lblHasta.AutoSize = true;
            lblHasta.Location = new Point(500, 15);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(50, 20);
            lblHasta.Text = "Hasta:";

            dtpHoraHasta.Format = DateTimePickerFormat.Time;
            dtpHoraHasta.Location = new Point(560, 12);
            dtpHoraHasta.Name = "dtpHoraHasta";
            dtpHoraHasta.ShowUpDown = true;
            dtpHoraHasta.Size = new Size(120, 27);
            dtpHoraHasta.TabIndex = 5;

            btnActualizar.Location = new Point(710, 10);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(110, 30);
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;

            btnAgregar.Location = new Point(830, 10);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(100, 30);
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;

            btnEliminar.Location = new Point(20, 55);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(100, 30);
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;

            btnGuardar.Location = new Point(130, 55);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(100, 30);
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;

            btnModoEdicion.Location = new Point(240, 55);
            btnModoEdicion.Name = "btnModoEdicion";
            btnModoEdicion.Size = new Size(130, 30);
            btnModoEdicion.Text = "Modo Edición";
            btnModoEdicion.UseVisualStyleBackColor = true;
            btnModoEdicion.Click += btnModoEdicion_Click;

            flpMesas.AutoScroll = true;
            flpMesas.BackColor = Color.WhiteSmoke;
            flpMesas.BorderStyle = BorderStyle.FixedSingle;
            flpMesas.Location = new Point(20, 100);
            flpMesas.Name = "flpMesas";
            flpMesas.Size = new Size(940, 520);
            flpMesas.TabIndex = 11;

            lblLeyenda.AutoSize = true;
            lblLeyenda.Font = new Font("Segoe UI", 9F);
            lblLeyenda.ForeColor = Color.DimGray;
            lblLeyenda.Location = new Point(20, 630);
            lblLeyenda.Name = "lblLeyenda";
            lblLeyenda.Size = new Size(284, 20);
            lblLeyenda.Text = "🟢 Disponible   🟡 Reservada   🔴 Fuera de servicio";

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 684);
            Controls.Add(lblLeyenda);
            Controls.Add(flpMesas);
            Controls.Add(btnModoEdicion);
            Controls.Add(btnGuardar);
            Controls.Add(btnEliminar);
            Controls.Add(btnAgregar);
            Controls.Add(btnActualizar);
            Controls.Add(dtpHoraHasta);
            Controls.Add(lblHasta);
            Controls.Add(dtpHoraDesde);
            Controls.Add(lblDesde);
            Controls.Add(dtpFecha);
            Controls.Add(lblFecha);
            Name = "FrmPlano";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Plano del Restaurante";
            ResumeLayout(false);
            PerformLayout();
        }

    

        #endregion

        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private Label lblDesde;
        private DateTimePicker dtpHoraDesde;
        private Label lblHasta;
        private DateTimePicker dtpHoraHasta;
        private Button btnActualizar;
        private Button btnAgregar;
        private Button btnEliminar;
        private Button btnGuardar;
        private Button btnModoEdicion;
        private FlowLayoutPanel flpMesas;
        private Label lblLeyenda;
    }
}

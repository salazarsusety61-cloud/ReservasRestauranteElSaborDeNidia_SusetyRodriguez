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
            lblLeyenda = new Label();
            pnlPlano = new Panel();
            btnReservas = new Button();
            btnFactura = new Button();
            btnCocina = new Button();
            btnConfiguracion = new Button();
            btnRegresar = new Button();
            btnMisReservas = new Button();
            btnBuscarReservas = new Button();
            SuspendLayout();
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(20, 15);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(50, 20);
            lblFecha.TabIndex = 19;
            lblFecha.Text = "Fecha:";
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(70, 12);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(107, 27);
            dtpFecha.TabIndex = 1;
            // 
            // lblDesde
            // 
            lblDesde.AutoSize = true;
            lblDesde.Location = new Point(300, 15);
            lblDesde.Name = "lblDesde";
            lblDesde.Size = new Size(54, 20);
            lblDesde.TabIndex = 18;
            lblDesde.Text = "Desde:";
            // 
            // dtpHoraDesde
            // 
            dtpHoraDesde.Format = DateTimePickerFormat.Time;
            dtpHoraDesde.Location = new Point(360, 12);
            dtpHoraDesde.Name = "dtpHoraDesde";
            dtpHoraDesde.ShowUpDown = true;
            dtpHoraDesde.Size = new Size(120, 27);
            dtpHoraDesde.TabIndex = 3;
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.Location = new Point(500, 15);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(50, 20);
            lblHasta.TabIndex = 17;
            lblHasta.Text = "Hasta:";
            // 
            // dtpHoraHasta
            // 
            dtpHoraHasta.Format = DateTimePickerFormat.Time;
            dtpHoraHasta.Location = new Point(560, 12);
            dtpHoraHasta.Name = "dtpHoraHasta";
            dtpHoraHasta.ShowUpDown = true;
            dtpHoraHasta.Size = new Size(120, 27);
            dtpHoraHasta.TabIndex = 5;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(710, 10);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(110, 30);
            btnActualizar.TabIndex = 16;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(830, 10);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(100, 30);
            btnAgregar.TabIndex = 15;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(20, 55);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(100, 30);
            btnEliminar.TabIndex = 14;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(130, 55);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(100, 30);
            btnGuardar.TabIndex = 13;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnModoEdicion
            // 
            btnModoEdicion.Location = new Point(240, 55);
            btnModoEdicion.Name = "btnModoEdicion";
            btnModoEdicion.Size = new Size(130, 30);
            btnModoEdicion.TabIndex = 12;
            btnModoEdicion.Text = "Modo Edición";
            btnModoEdicion.UseVisualStyleBackColor = true;
            btnModoEdicion.Click += btnModoEdicion_Click;
            // 
            // lblLeyenda
            // 
            lblLeyenda.AutoSize = true;
            lblLeyenda.Font = new Font("Segoe UI", 9F);
            lblLeyenda.ForeColor = Color.DimGray;
            lblLeyenda.Location = new Point(20, 630);
            lblLeyenda.Name = "lblLeyenda";
            lblLeyenda.Size = new Size(359, 20);
            lblLeyenda.TabIndex = 0;
            lblLeyenda.Text = "\U0001f7e2 Disponible   \U0001f7e1 Reservada   🔴 Fuera de servicio";
            // 
            // pnlPlano
            // 
            pnlPlano.AutoScroll = true;
            pnlPlano.BackColor = Color.WhiteSmoke;
            pnlPlano.BorderStyle = BorderStyle.FixedSingle;
            pnlPlano.Location = new Point(20, 109);
            pnlPlano.Name = "pnlPlano";
            pnlPlano.Size = new Size(910, 700);
            pnlPlano.TabIndex = 20;
            pnlPlano.Paint += pnlPlano_Paint;
            // 
            // btnReservas
            // 
            btnReservas.Location = new Point(950, 10);
            btnReservas.Name = "btnReservas";
            btnReservas.Size = new Size(100, 35);
            btnReservas.TabIndex = 21;
            btnReservas.Text = "Reservas";
            btnReservas.UseVisualStyleBackColor = true;
            btnReservas.Click += btnReservas_Click;
            // 
            // btnFactura
            // 
            btnFactura.Location = new Point(950, 55);
            btnFactura.Name = "btnFactura";
            btnFactura.Size = new Size(100, 35);
            btnFactura.TabIndex = 22;
            btnFactura.Text = "Factura";
            btnFactura.UseVisualStyleBackColor = true;
            btnFactura.Click += btnFactura_Click;
            // 
            // btnCocina
            // 
            btnCocina.Location = new Point(830, 55);
            btnCocina.Name = "btnCocina";
            btnCocina.Size = new Size(100, 35);
            btnCocina.TabIndex = 23;
            btnCocina.Text = "Vista Cocina";
            btnCocina.UseVisualStyleBackColor = true;
            btnCocina.Click += btnCocina_Click;
            // 
            // btnConfiguracion
            // 
            btnConfiguracion.Location = new Point(710, 55);
            btnConfiguracion.Name = "btnConfiguracion";
            btnConfiguracion.Size = new Size(130, 35);
            btnConfiguracion.TabIndex = 24;
            btnConfiguracion.Text = "Configuración";
            btnConfiguracion.UseVisualStyleBackColor = true;
            btnConfiguracion.Click += btnConfiguracion_Click;
            // 
            // btnRegresar
            // 
            btnRegresar.Location = new Point(950, 760);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(100, 35);
            btnRegresar.TabIndex = 25;
            btnRegresar.Text = "Cerrar";
            btnRegresar.UseVisualStyleBackColor = true;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // btnMisReservas
            // 
            btnMisReservas.BackColor = Color.LightBlue;
            btnMisReservas.ForeColor = Color.Black;
            btnMisReservas.Location = new Point(389, 53);
            btnMisReservas.Name = "btnMisReservas";
            btnMisReservas.Size = new Size(120, 35);
            btnMisReservas.TabIndex = 26;
            btnMisReservas.Text = "Mis Reservas";
            btnMisReservas.UseVisualStyleBackColor = false;
            btnMisReservas.Click += btnMisReservas_Click;
            // 
            // btnBuscarReservas
            // 
            btnBuscarReservas.Location = new Point(1056, 31);
            btnBuscarReservas.Name = "btnBuscarReservas";
            btnBuscarReservas.Size = new Size(110, 35);
            btnBuscarReservas.TabIndex = 27;
            btnBuscarReservas.Text = "Buscar Reservas";
            btnBuscarReservas.UseVisualStyleBackColor = true;
            btnBuscarReservas.Click += btnBuscarReservas_Click;
            // 
            // FrmPlano
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1163, 848);
            Controls.Add(btnBuscarReservas);
            Controls.Add(btnMisReservas);
            Controls.Add(btnRegresar);
            Controls.Add(btnConfiguracion);
            Controls.Add(btnCocina);
            Controls.Add(btnFactura);
            Controls.Add(btnReservas);
            Controls.Add(pnlPlano);
            Controls.Add(lblLeyenda);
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
            Load += FrmPlano_Load;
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
        private Label lblLeyenda;
        private Panel pnlPlano;
        private Button btnReservas;
        private Button btnFactura;
        private Button btnCocina;
        private Button btnConfiguracion;
        private Button btnRegresar;
        private Button btnMisReservas;
        private Button btnBuscarReservas;
    }
}

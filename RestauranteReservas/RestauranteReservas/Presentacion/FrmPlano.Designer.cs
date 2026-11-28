using System;
using System.Drawing;
using System.Windows.Forms;

namespace RestauranteReservas.Presentacion
{
    partial class FrmPlano
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel pnlControles;
        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private Label lblInicio;
        private DateTimePicker dtpHoraInicio;
        private Label lblFin;
        private DateTimePicker dtpHoraFin;
        private Button btnRefrescar;

        private Panel pnlPlano;
        private Button mesa01;
        private Button mesa02;
        private Button mesa03;
        private Button mesa04;
        private Button mesa05;
        private Button mesa06;
        private Button mesa07;
        private Button mesa08;
        private Button mesa09;
        private Button mesa010;
        private Button mesaTemplate;

        private Panel pnlLeyenda;
        private PropertyGrid propMesaSelec;
        private ToolStrip toolStripEdicion;
        private Button btnAgregar;
        private Button btnEliminar;
        private Button btnGuardar;
        private Button btnCerrarEdicion;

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
            pnlControles = new Panel();
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            lblInicio = new Label();
            dtpHoraInicio = new DateTimePicker();
            lblFin = new Label();
            dtpHoraFin = new DateTimePicker();
            btnRefrescar = new Button();
            btnAgregar = new Button();
            btnEliminar = new Button();
            btnGuardar = new Button();
            btnCerrarEdicion = new Button();
            pnlPlano = new Panel();
            mesa01 = new Button();
            mesa02 = new Button();
            mesa03 = new Button();
            mesa04 = new Button();
            mesa05 = new Button();
            mesa06 = new Button();
            mesa07 = new Button();
            mesa08 = new Button();
            mesa09 = new Button();
            mesa010 = new Button();
            mesaTemplate = new Button();
            pnlLeyenda = new Panel();
            propMesaSelec = new PropertyGrid();
            toolStripEdicion = new ToolStrip();
            lblAyuda = new ToolStripLabel();
            pnlLateral = new Panel();
            pnlControles.SuspendLayout();
            pnlPlano.SuspendLayout();
            toolStripEdicion.SuspendLayout();
            pnlLateral.SuspendLayout();
            SuspendLayout();
            // 
            // pnlControles
            // 
            pnlControles.BackColor = Color.FromArgb(245, 246, 248);
            pnlControles.Controls.Add(lblFecha);
            pnlControles.Controls.Add(dtpFecha);
            pnlControles.Controls.Add(lblInicio);
            pnlControles.Controls.Add(dtpHoraInicio);
            pnlControles.Controls.Add(lblFin);
            pnlControles.Controls.Add(dtpHoraFin);
            pnlControles.Controls.Add(btnRefrescar);
            pnlControles.Controls.Add(btnAgregar);
            pnlControles.Controls.Add(btnEliminar);
            pnlControles.Controls.Add(btnGuardar);
            pnlControles.Controls.Add(btnCerrarEdicion);
            pnlControles.Dock = DockStyle.Top;
            pnlControles.Location = new Point(0, 0);
            pnlControles.Name = "pnlControles";
            pnlControles.Size = new Size(1160, 60);
            pnlControles.TabIndex = 0;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(16, 20);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(50, 20);
            lblFecha.TabIndex = 0;
            lblFecha.Text = "Fecha:";
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(66, 16);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(115, 27);
            dtpFecha.TabIndex = 1;
            // 
            // lblInicio
            // 
            lblInicio.AutoSize = true;
            lblInicio.Location = new Point(194, 20);
            lblInicio.Name = "lblInicio";
            lblInicio.Size = new Size(48, 20);
            lblInicio.TabIndex = 2;
            lblInicio.Text = "Inicio:";
            // 
            // dtpHoraInicio
            // 
            dtpHoraInicio.Format = DateTimePickerFormat.Time;
            dtpHoraInicio.Location = new Point(238, 16);
            dtpHoraInicio.Name = "dtpHoraInicio";
            dtpHoraInicio.ShowUpDown = true;
            dtpHoraInicio.Size = new Size(95, 27);
            dtpHoraInicio.TabIndex = 2;
            // 
            // lblFin
            // 
            lblFin.AutoSize = true;
            lblFin.Location = new Point(346, 20);
            lblFin.Name = "lblFin";
            lblFin.Size = new Size(31, 20);
            lblFin.TabIndex = 3;
            lblFin.Text = "Fin:";
            // 
            // dtpHoraFin
            // 
            dtpHoraFin.Format = DateTimePickerFormat.Time;
            dtpHoraFin.Location = new Point(376, 16);
            dtpHoraFin.Name = "dtpHoraFin";
            dtpHoraFin.ShowUpDown = true;
            dtpHoraFin.Size = new Size(95, 27);
            dtpHoraFin.TabIndex = 3;
            dtpHoraFin.ValueChanged += dtpHoraFin_ValueChanged;
            // 
            // btnRefrescar
            // 
            btnRefrescar.Location = new Point(485, 15);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Size = new Size(105, 29);
            btnRefrescar.TabIndex = 4;
            btnRefrescar.Text = "Actualizar";
            btnRefrescar.UseVisualStyleBackColor = true;
            btnRefrescar.Click += btnRefrescar_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(605, 15);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(95, 29);
            btnAgregar.TabIndex = 5;
            btnAgregar.Text = "Agregar";
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(706, 15);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(95, 29);
            btnEliminar.TabIndex = 6;
            btnEliminar.Text = "Eliminar";
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(807, 15);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(95, 29);
            btnGuardar.TabIndex = 7;
            btnGuardar.Text = "Guardar";
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCerrarEdicion
            // 
            btnCerrarEdicion.Location = new Point(908, 15);
            btnCerrarEdicion.Name = "btnCerrarEdicion";
            btnCerrarEdicion.Size = new Size(115, 29);
            btnCerrarEdicion.TabIndex = 8;
            btnCerrarEdicion.Text = "Modo Edición";
            btnCerrarEdicion.Click += btnCerrarEdicion_Click;
            // 
            // pnlPlano
            // 
            pnlPlano.AutoScroll = true;
            pnlPlano.BackColor = Color.White;
            pnlPlano.BorderStyle = BorderStyle.FixedSingle;
            pnlPlano.Controls.Add(mesa01);
            pnlPlano.Controls.Add(mesa02);
            pnlPlano.Controls.Add(mesa03);
            pnlPlano.Controls.Add(mesa04);
            pnlPlano.Controls.Add(mesa05);
            pnlPlano.Controls.Add(mesa06);
            pnlPlano.Controls.Add(mesa07);
            pnlPlano.Controls.Add(mesa08);
            pnlPlano.Controls.Add(mesa09);
            pnlPlano.Controls.Add(mesa010);
            pnlPlano.Controls.Add(mesaTemplate);
            pnlPlano.Dock = DockStyle.Fill;
            pnlPlano.Location = new Point(0, 60);
            pnlPlano.Name = "pnlPlano";
            pnlPlano.Size = new Size(1160, 575);
            pnlPlano.TabIndex = 0;
            // 
            // mesa01
            // 
            mesa01.Location = new Point(0, 0);
            mesa01.Name = "mesa01";
            mesa01.Size = new Size(75, 23);
            mesa01.TabIndex = 0;
            // 
            // mesa02
            // 
            mesa02.Location = new Point(0, 0);
            mesa02.Name = "mesa02";
            mesa02.Size = new Size(75, 23);
            mesa02.TabIndex = 1;
            // 
            // mesa03
            // 
            mesa03.Location = new Point(0, 0);
            mesa03.Name = "mesa03";
            mesa03.Size = new Size(75, 23);
            mesa03.TabIndex = 2;
            // 
            // mesa04
            // 
            mesa04.Location = new Point(0, 0);
            mesa04.Name = "mesa04";
            mesa04.Size = new Size(75, 23);
            mesa04.TabIndex = 3;
            // 
            // mesa05
            // 
            mesa05.Location = new Point(0, 0);
            mesa05.Name = "mesa05";
            mesa05.Size = new Size(75, 23);
            mesa05.TabIndex = 4;
            // 
            // mesa06
            // 
            mesa06.Location = new Point(0, 0);
            mesa06.Name = "mesa06";
            mesa06.Size = new Size(75, 23);
            mesa06.TabIndex = 5;
            // 
            // mesa07
            // 
            mesa07.Location = new Point(0, 0);
            mesa07.Name = "mesa07";
            mesa07.Size = new Size(75, 23);
            mesa07.TabIndex = 6;
            // 
            // mesa08
            // 
            mesa08.Location = new Point(0, 0);
            mesa08.Name = "mesa08";
            mesa08.Size = new Size(75, 23);
            mesa08.TabIndex = 7;
            // 
            // mesa09
            // 
            mesa09.Location = new Point(0, 0);
            mesa09.Name = "mesa09";
            mesa09.Size = new Size(75, 23);
            mesa09.TabIndex = 8;
            // 
            // mesa010
            // 
            mesa010.Location = new Point(0, 0);
            mesa010.Name = "mesa010";
            mesa010.Size = new Size(75, 23);
            mesa010.TabIndex = 9;
            // 
            // mesaTemplate
            // 
            mesaTemplate.Location = new Point(0, 0);
            mesaTemplate.Name = "mesaTemplate";
            mesaTemplate.Size = new Size(75, 23);
            mesaTemplate.TabIndex = 10;
            mesaTemplate.Visible = false;
            mesaTemplate.Click += mesaTemplate_Click;
            // 
            // pnlLeyenda
            // 
            pnlLeyenda.BorderStyle = BorderStyle.FixedSingle;
            pnlLeyenda.Dock = DockStyle.Top;
            pnlLeyenda.Location = new Point(0, 0);
            pnlLeyenda.Name = "pnlLeyenda";
            pnlLeyenda.Size = new Size(200, 120);
            pnlLeyenda.TabIndex = 1;
            pnlLeyenda.Paint += pnlLeyenda_Paint;
            // 
            // propMesaSelec
            // 
            propMesaSelec.BackColor = SystemColors.Control;
            propMesaSelec.Dock = DockStyle.Fill;
            propMesaSelec.Location = new Point(0, 120);
            propMesaSelec.Name = "propMesaSelec";
            propMesaSelec.Size = new Size(200, 0);
            propMesaSelec.TabIndex = 0;
            propMesaSelec.Click += propMesaSelec_Click;
            // 
            // toolStripEdicion
            // 
            toolStripEdicion.Dock = DockStyle.Bottom;
            toolStripEdicion.ImageScalingSize = new Size(20, 20);
            toolStripEdicion.Items.AddRange(new ToolStripItem[] { lblAyuda });
            toolStripEdicion.Location = new Point(0, 635);
            toolStripEdicion.Name = "toolStripEdicion";
            toolStripEdicion.Size = new Size(1160, 25);
            toolStripEdicion.TabIndex = 2;
            // 
            // lblAyuda
            // 
            lblAyuda.Name = "lblAyuda";
            lblAyuda.Size = new Size(417, 22);
            lblAyuda.Text = "Clic en mesa para reservar | En edición: flechas o propiedades";
            // 
            // pnlLateral
            // 
            pnlLateral.Controls.Add(propMesaSelec);
            pnlLateral.Controls.Add(pnlLeyenda);
            pnlLateral.Location = new Point(0, 0);
            pnlLateral.Name = "pnlLateral";
            pnlLateral.Size = new Size(200, 100);
            pnlLateral.TabIndex = 1;
            // 
            // FrmPlano
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1160, 660);
            Controls.Add(pnlPlano);
            Controls.Add(pnlLateral);
            Controls.Add(pnlControles);
            Controls.Add(toolStripEdicion);
            MinimumSize = new Size(900, 520);
            Name = "FrmPlano";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Plano del Restaurante";
            pnlControles.ResumeLayout(false);
            pnlControles.PerformLayout();
            pnlPlano.ResumeLayout(false);
            toolStripEdicion.ResumeLayout(false);
            toolStripEdicion.PerformLayout();
            pnlLateral.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private static void ConfigurarBotonMesa(Button btn, string name, string text, Point loc, Size size, EventHandler handler)
        {
            btn.Name = name;
            btn.Text = text;
            btn.Location = loc;
            btn.Size = size;
            btn.Click += handler;
        }

        #endregion

        private ToolStripLabel lblAyuda;
        private Panel pnlLateral;
    }
}
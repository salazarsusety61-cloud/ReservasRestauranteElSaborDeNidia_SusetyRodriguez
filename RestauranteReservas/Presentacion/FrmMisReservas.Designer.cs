namespace RestauranteReservas.Presentacion
{
    partial class FrmMisReservas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            dgvReservas = new DataGridView();
            btnVerDetalle = new Button();
            btnCancelar = new Button();
            btnCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvReservas).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(227, 21);
            label1.Name = "label1";
            label1.Size = new Size(145, 31);
            label1.TabIndex = 0;
            label1.Text = "Mis Reservas";
            // 
            // dgvReservas
            // 
            dgvReservas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReservas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReservas.Location = new Point(91, 83);
            dgvReservas.Name = "dgvReservas";
            dgvReservas.RowHeadersWidth = 51;
            dgvReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservas.Size = new Size(440, 188);
            dgvReservas.TabIndex = 1;
            dgvReservas.CellContentClick += dgvReservas_CellContentClick;
            dgvReservas.Click += dgvReservas_CellClick;
            // 
            // btnVerDetalle
            // 
            btnVerDetalle.Enabled = false;
            btnVerDetalle.Location = new Point(133, 323);
            btnVerDetalle.Name = "btnVerDetalle";
            btnVerDetalle.Size = new Size(94, 29);
            btnVerDetalle.TabIndex = 2;
            btnVerDetalle.Text = "Ver Detalle";
            btnVerDetalle.UseVisualStyleBackColor = true;
            btnVerDetalle.Click += btnVerDetalle_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.ForeColor = Color.Red;
            btnCancelar.Location = new Point(264, 323);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "Cancelar Reserva";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(407, 323);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(94, 29);
            btnCerrar.TabIndex = 4;
            btnCerrar.Text = "Volver";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // FrmMisReservas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 451);
            Controls.Add(btnCerrar);
            Controls.Add(btnCancelar);
            Controls.Add(btnVerDetalle);
            Controls.Add(dgvReservas);
            Controls.Add(label1);
            Name = "FrmMisReservas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mis Reservas";
            Load += FrmMisReservas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvReservas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dgvReservas;
        private Button btnVerDetalle;
        private Button btnCancelar;
        private Button btnCerrar;
    }
}
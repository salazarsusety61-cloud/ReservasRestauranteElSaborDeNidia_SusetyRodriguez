namespace RestauranteReservas.Presentacion
{
    partial class FrmGestionReservas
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
            dgvReservas = new DataGridView();
            btnCancelar = new Button();
            btnCompletada = new Button();
            btnFactura = new Button();
            btnCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvReservas).BeginInit();
            SuspendLayout();
            // 
            // dgvReservas
            // 
            dgvReservas.AllowUserToAddRows = false;
            dgvReservas.AllowUserToDeleteRows = false;
            dgvReservas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReservas.Dock = DockStyle.Fill;
            dgvReservas.Location = new Point(0, 0);
            dgvReservas.Name = "dgvReservas";
            dgvReservas.ReadOnly = true;
            dgvReservas.RowHeadersWidth = 51;
            dgvReservas.Size = new Size(800, 450);
            dgvReservas.TabIndex = 0;
            dgvReservas.CellContentClick += dgvReservas_CellContentClick;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(145, 378);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(150, 29);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar Reserva";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnCompletada
            // 
            btnCompletada.Location = new Point(311, 378);
            btnCompletada.Name = "btnCompletada";
            btnCompletada.Size = new Size(94, 29);
            btnCompletada.TabIndex = 2;
            btnCompletada.Text = "Marcar Completada";
            btnCompletada.UseVisualStyleBackColor = true;
            btnCompletada.Click += btnCompletada_Click;
            // 
            // btnFactura
            // 
            btnFactura.Location = new Point(421, 378);
            btnFactura.Name = "btnFactura";
            btnFactura.Size = new Size(94, 29);
            btnFactura.TabIndex = 3;
            btnFactura.Text = "Generar Factura";
            btnFactura.UseVisualStyleBackColor = true;
            btnFactura.Click += btnFactura_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(521, 379);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(94, 29);
            btnCerrar.TabIndex = 4;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // FrmGestionReservas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCerrar);
            Controls.Add(btnFactura);
            Controls.Add(btnCompletada);
            Controls.Add(btnCancelar);
            Controls.Add(dgvReservas);
            Name = "FrmGestionReservas";
            Text = "FrmGestionReservas";
            Load += FrmGestionReservas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvReservas).EndInit();
            ResumeLayout(false);
        }

        private void FrmGestionReservas_Load(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void dgvReservas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private DataGridView dgvReservas;
        private Button btnCancelar;
        private Button btnCompletada;
        private Button btnFactura;
        private Button btnCerrar;
    }
}
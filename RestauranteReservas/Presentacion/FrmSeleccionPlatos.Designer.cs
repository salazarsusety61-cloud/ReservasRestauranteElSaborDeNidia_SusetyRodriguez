namespace RestauranteReservas.Presentacion
{
    partial class FrmSeleccionPlatos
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
            dgvPlatos = new DataGridView();
            lblTotal = new Label();
            btnConfirmar = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPlatos).BeginInit();
            SuspendLayout();
            // 
            // dgvPlatos
            // 
            dgvPlatos.AllowUserToAddRows = false;
            dgvPlatos.AllowUserToDeleteRows = false;
            dgvPlatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPlatos.Dock = DockStyle.Top;
            dgvPlatos.Location = new Point(0, 0);
            dgvPlatos.Name = "dgvPlatos";
            dgvPlatos.ReadOnly = true;
            dgvPlatos.RowHeadersWidth = 51;
            dgvPlatos.Size = new Size(800, 188);
            dgvPlatos.TabIndex = 0;
            dgvPlatos.CellContentClick += dgvPlatos_CellContentClick;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(51, 218);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(133, 28);
            lblTotal.TabIndex = 1;
            lblTotal.Text = "Subtotal: 0.00";
            lblTotal.Click += lblTotal_Click;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Location = new Point(82, 278);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(200, 40);
            btnConfirmar.TabIndex = 2;
            btnConfirmar.Text = "Confirmar y Generar Factura";
            btnConfirmar.UseVisualStyleBackColor = true;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(288, 278);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(120, 40);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmSeleccionPlatos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCancelar);
            Controls.Add(btnConfirmar);
            Controls.Add(lblTotal);
            Controls.Add(dgvPlatos);
            Name = "FrmSeleccionPlatos";
            Text = "FrmSeleccionPlatos";
            Load += FrmSeleccionPlatos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPlatos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void FrmSeleccionPlatos_Load(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void lblTotal_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private DataGridView dgvPlatos;
        private Label lblTotal;
        private Button btnConfirmar;
        private Button btnCancelar;
    }
}
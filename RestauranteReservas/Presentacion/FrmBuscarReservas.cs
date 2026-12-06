using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RestauranteReservas.Presentacion
{
    public partial class FrmBuscarReservas : Form
    {
        public FrmBuscarReservas()
        {
            InitializeComponent();
            Shown += (s, e) => EstiloRestaurante.Aplicar(this);
        }
    }
}

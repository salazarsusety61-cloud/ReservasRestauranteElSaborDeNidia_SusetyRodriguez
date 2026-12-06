using System.Drawing;
using System.Windows.Forms;

namespace RestauranteReservas.Presentacion
{
    internal static class EstiloRestaurante
    {
        internal static readonly Color Crema = Color.FromArgb(248,243,231);
        internal static readonly Color Cafe = Color.FromArgb(73,50,37);
        internal static readonly Color Oliva = Color.FromArgb(100,117,74);
        internal static readonly Color Oro = Color.FromArgb(196,154,82);
        internal static void Boton(Button b, Color color)
        {
            b.UseVisualStyleBackColor = false;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = color;
            b.ForeColor = Color.White;
            b.Cursor = Cursors.Hand;
            b.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }
        internal static void Aplicar(Form f)
        {
            f.BackColor = Crema;
            f.BackgroundImage = null;
            Recorrer(f);
        }
        private static void Recorrer(Control padre)
        {
            foreach (Control c in padre.Controls)
            {
                if (c is Button b) Boton(b, b.Text.Contains("Cancelar") || b.Text.Contains("Cerrar") ? Cafe : Oliva);
                else if (c is Label l) { l.ForeColor = Cafe; l.BackColor = Color.Transparent; }
                else if (c is TextBox t) { t.BackColor = Color.White; t.ForeColor = Cafe; t.BorderStyle = BorderStyle.FixedSingle; }
                else if (c is DataGridView g)
                {
                    g.BackgroundColor = Color.White; g.BorderStyle = BorderStyle.None;
                    g.EnableHeadersVisualStyles = false;
                    g.ColumnHeadersDefaultCellStyle.BackColor = Cafe;
                    g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    g.DefaultCellStyle.ForeColor = Cafe;
                    g.DefaultCellStyle.SelectionBackColor = Oliva;
                    g.DefaultCellStyle.SelectionForeColor = Color.White;
                    g.AlternatingRowsDefaultCellStyle.BackColor = Crema;
                    g.GridColor = Color.FromArgb(230,222,207);
                }
                Recorrer(c);
            }
        }
        internal static Label Texto(string texto, int x, int y, int w, int h, float tam, Color color, bool negrita = false)
        {
            return new Label { Text = texto, Location = new Point(x,y), Size = new Size(w,h), ForeColor = color, BackColor = Color.Transparent, Font = new Font("Segoe UI",tam,negrita ? FontStyle.Bold : FontStyle.Regular), TextAlign = ContentAlignment.MiddleLeft };
        }
    }
}

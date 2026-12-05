using System;
using System.Collections.Generic;
using System.Text;

namespace RestauranteReservas.Entidades
{
    public class LineaFactura
    {
        public int Id { get; set; }
        public int FacturaId { get; set; }
        public int PlatoId { get; set; }
        public string Descripcion { get; set; } = "";
        public decimal PrecioUnitario { get; set; }
        public int Cantidad { get; set; } = 1;
        public decimal Subtotal => PrecioUnitario * Cantidad;
    }
}
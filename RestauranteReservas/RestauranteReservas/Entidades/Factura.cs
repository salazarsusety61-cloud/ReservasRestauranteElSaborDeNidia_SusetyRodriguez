using System;
using System.Collections.Generic;

namespace RestauranteReservas.Entidades
{
    public class LineaFactura
    {
        public string Descripcion { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal => decimal.Round(PrecioUnitario * Cantidad, 2);
    }

    public class Factura
    {
        public int Id { get; set; }
        public int ReservaId { get; set; }
        public int Numero { get; set; }
        public DateTime FechaEmision { get; set; } = DateTime.Now;
        public string NombreRestaurante { get; set; } = "El Sabor de Nidia";
        public string NombreCliente { get; set; } = string.Empty;
        public int NumeroMesa { get; set; }
        public DateTime FechaReserva { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public decimal PrecioReserva { get; set; }
        public decimal Subtotal { get; set; }
        public decimal PorcentajeServicio { get; set; }
        public decimal MontoServicio { get; set; }
        public decimal PorcentajeIva { get; set; }
        public decimal MontoIva { get; set; }
        public decimal Total { get; set; }
        public List<LineaFactura> Lineas { get; set; } = new List<LineaFactura>();
    }
}
using System;
using System.Collections.Generic;

namespace RestauranteReservas.Entidades
{
    public class Factura
    {
        public int Id { get; set; }
        public int ReservaId { get; set; }

        // Propiedades que faltaban
        public DateTime Fecha { get; set; }
        public DateTime FechaEmision { get; set; }
        public DateTime FechaReserva { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }

        public string Numero { get; set; } = string.Empty;
        public string NombreCliente { get; set; } = string.Empty;
        public int NumeroMesa { get; set; }

        public decimal Subtotal { get; set; }
        public decimal PorcentajeServicio { get; set; }
        public decimal MontoServicio { get; set; }
        public decimal PorcentajeIva { get; set; }
        public decimal MontoIva { get; set; }
        public decimal Total { get; set; }

        public string NombreRestaurante { get; set; } = "El Sabor de Nidia";

        public List<DetalleFactura> Lineas { get; set; } = new List<DetalleFactura>();
        public decimal Iva { get; internal set; }
    }

    public class DetalleFactura
    {
        public string Descripcion { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal => Cantidad * PrecioUnitario;
    }
}

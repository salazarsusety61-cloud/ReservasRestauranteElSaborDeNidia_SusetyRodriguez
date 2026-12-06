using QuestPDF.Fluent;
using System;
using System.Collections.Generic;

namespace RestauranteReservas.Entidades
{
    public class Factura
    {
        public decimal Subtotal { get; set; }

        public int Id { get; set; }
        public int ReservaId { get; set; }
        public DateTime FechaEmision { get; set; } = DateTime.Now;
        public string NombreCliente { get; set; } = "";
        public int NumeroMesa { get; set; }
        public DateTime FechaReserva { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public decimal MontoServicio { get; set; }
        public decimal MontoIva { get; set; }
        public decimal Total { get; set; }
        public decimal PorcentajeServicio { get; set; } = 10m;
        public decimal PorcentajeIva { get; set; } = 13m;
        public List<FacturaDetalle> Lineas { get; set; } = new List<FacturaDetalle>();

        public string NombreRestaurante { get; set; } = "El Sabor de Nidia";
        public int Numero => Id;
        public DateTime Fecha { get => FechaEmision; set => FechaEmision = value; }
    }

    //  AGREGA ESTA CLASE AQUÍ
    public class FacturaDetalle
    {
        public int Id { get; set; }
        public string Descripcion { get; set; } = "";
        public int Cantidad { get; set; } = 1;
        public decimal PrecioUnitario { get; set; }
        public decimal SubtotalLinea => Cantidad * PrecioUnitario;
        public decimal Subtotal => SubtotalLinea;
        public bool EsReserva { get; set; }
        public DateTime Fecha { get; set; }
        public int Numero { get; set; }
        public string NombreRestaurante { get; set; } = "";


    }
}

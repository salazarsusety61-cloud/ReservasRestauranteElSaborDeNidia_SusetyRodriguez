using System;

namespace RestauranteReservas.Entidades
{
    public class Configuracion
    {
        public int Id { get; set; } = 1;
        public string NombreRestaurante { get; set; } = "El Sabor de Nidia";
        public string ColorFondo { get; set; } = "#F4F6F9";
        public string ColorDisponible { get; set; } = "#2E7D32";
        public string ColorOcupada { get; set; } = "#C62828";
        public string ColorFueraServicio { get; set; } = "#757575";
        public TimeSpan HoraApertura { get; set; } = new TimeSpan(11, 0, 0);
        public TimeSpan HoraCierre { get; set; } = new TimeSpan(22, 0, 0);
        public int DuracionMaximaMinutos { get; set; } = 120;
        public decimal PrecioReserva { get; set; } = 5000m;
        public decimal PorcentajeServicio { get; set; } = 10m;
        public decimal PorcentajeIva { get; set; } = 13m;
    }
}
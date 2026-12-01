namespace RestauranteReservas.Entidades
{
    public class Configuracion
    {
        public int Id { get; set; }
        public string NombreRestaurante { get; set; } = "";
        public string ColorFondo { get; set; } = "#FFFFFF";
        public string ColorDisponible { get; set; } = "#7CC576";
        public string ColorOcupada { get; set; } = "#F0AD4E";
        public string ColorFueraServicio { get; set; } = "#D9534F";
        public TimeSpan HoraApertura { get; set; }
        public TimeSpan HoraCierre { get; set; }
        public int DuracionMaximaMinutos { get; set; }
        public decimal PrecioReserva { get; set; }
        public decimal PorcentajeServicio { get; set; }
        public decimal PorcentajeIva { get; set; }
    }
}

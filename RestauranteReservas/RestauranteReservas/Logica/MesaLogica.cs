using System;
using System.Collections.Generic;
using System.Linq;
using RestauranteReservas.Datos;

namespace RestauranteReservas.Logica
{
    public class MesaPlanoItem
    {
        public int Id { get; set; }
        public int Numero { get; set; }
        public int Capacidad { get; set; }
        public string Forma { get; set; } = "Rectangular";
        public string Estado { get; set; } = "Disponible";
        public int Ancho { get; set; } = 95;
        public int Alto { get; set; } = 80;
        public int PosX { get; set; } = 30;
        public int PosY { get; set; } = 30;
    }

    public static class MesaLogica
    {
        public static ResultadoDatos ValidarMesa(MesaPlanoItem mesa, IEnumerable<MesaPlanoItem> existentes, bool esEdicion = false)
        {
            if (mesa.Numero <= 0)
                return new ResultadoDatos { Mensaje = "El número de mesa debe ser mayor a 0." };
            if (mesa.Capacidad <= 0)
                return new ResultadoDatos { Mensaje = "La capacidad debe ser al menos de 1 persona." };
            if (mesa.Ancho <= 0 || mesa.Alto <= 0)
                return new ResultadoDatos { Mensaje = "El ancho y el alto deben ser mayores a 0." };
            if (mesa.PosX < 0 || mesa.PosY < 0)
                return new ResultadoDatos { Mensaje = "Las coordenadas X e Y no pueden ser negativas." };

            bool duplicado = existentes.Any(m => m.Numero == mesa.Numero && (!esEdicion || m.Id != mesa.Id));
            if (duplicado)
                return new ResultadoDatos { Mensaje = $"Ya existe una mesa con el número {mesa.Numero}." };

            return new ResultadoDatos { Exito = true, Mensaje = "OK" };
        }

        public static bool TieneReservasFuturas(int mesaId)
        {
            var reservas = ReservaDatos.ListarTodas(null);
            DateTime ahora = DateTime.Now;
            return reservas.Any(r =>
                r.MesaId == mesaId &&
                !string.Equals(r.Estado, "Cancelada", StringComparison.OrdinalIgnoreCase) &&
                r.Fecha.Date.Add(r.HoraFin) >= ahora);
        }
    }
}
using System;
using RestauranteReservas.Datos;
using RestauranteReservas.Entidades;

namespace RestauranteReservas.Logica
{
    public static class ConfiguracionLogica
    {
        public static Configuracion Obtener() => ConfiguracionDatos.ObtenerActual();

        public static ResultadoDatos Guardar(Configuracion cfg)
        {
            var r = new ResultadoDatos();

            if (string.IsNullOrWhiteSpace(cfg.NombreRestaurante))
            {
                r.Mensaje = "El nombre del restaurante es obligatorio.";
                return r;
            }
            if (cfg.HoraCierre <= cfg.HoraApertura)
            {
                r.Mensaje = "La hora de cierre debe ser posterior a la hora de apertura.";
                return r;
            }
            if (cfg.DuracionMaximaMinutos <= 0)
            {
                r.Mensaje = "La duración máxima de reserva debe ser mayor a 0 minutos.";
                return r;
            }
            if (cfg.PrecioReserva < 0m || cfg.PorcentajeServicio < 0m || cfg.PorcentajeIva < 0m)
            {
                r.Mensaje = "El precio de reserva y los porcentajes no pueden ser negativos.";
                return r;
            }

            return ConfiguracionDatos.Guardar(cfg);
        }
    }
}
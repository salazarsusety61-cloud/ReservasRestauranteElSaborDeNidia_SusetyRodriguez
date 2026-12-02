using System;
using RestauranteReservas.Datos;
using RestauranteReservas.Entidades;

namespace RestauranteReservas.Logica
{
    public static class ReservaLogica
    {
        public static TimeSpan HoraApertura { get; set; } = new TimeSpan(11, 0, 0);
        public static TimeSpan HoraCierre { get; set; } = new TimeSpan(22, 0, 0);
        public static int DuracionMaximaMinutos { get; set; } = 120;

        public static string ValidarReserva(Reserva reserva, int capacidadMesa, int reservaIdExcluir = 0)
        {
            // 1. Campos obligatorios
            if (reserva == null || reserva.MesaId <= 0 || reserva.CantidadPersonas <= 0)
            {
                return "Ningún dato obligatorio puede estar vacío.";
            }

            // 2. Fecha y hora no pueden estar en el pasado
            DateTime inicioCompleto = reserva.Fecha.Date.Add(reserva.HoraInicio);
            if (reserva.Fecha.Date < DateTime.Today ||
                (reserva.Fecha.Date == DateTime.Today && inicioCompleto < DateTime.Now))
            {
                return "La fecha y la hora no pueden estar en el pasado.";
            }

            // 3. Hora de fin debe ser posterior a la hora de inicio
            if (reserva.HoraFin <= reserva.HoraInicio)
            {
                return "La hora de fin debe ser posterior a la hora de inicio.";
            }

            // 4. Dentro del horario de atención
            if (reserva.HoraInicio < HoraApertura || reserva.HoraFin > HoraCierre)
            {
                return $"La reserva debe estar dentro del horario de atención ({HoraApertura:hh\\:mm} a {HoraCierre:hh\\:mm}).";
            }

            // 5. Duración máxima configurada
            double duracionMinutos = (reserva.HoraFin - reserva.HoraInicio).TotalMinutes;
            if (duracionMinutos > DuracionMaximaMinutos)
            {
                return $"La duración no puede superar la duración máxima configurada ({DuracionMaximaMinutos} minutos).";
            }

            // 6. Cantidad de personas no supera capacidad de la mesa
            if (reserva.CantidadPersonas > capacidadMesa)
            {
                return $"La cantidad de personas ({reserva.CantidadPersonas}) no puede superar la capacidad de la mesa ({capacidadMesa}).";
            }

            // 7. Regla de disponibilidad (sin choque con reservas activas)
            bool hayChoque = ReservaDatos.ExisteConflictoHorario(
                reserva.MesaId,
                reserva.Fecha.Date,
                reserva.HoraInicio,
                reserva.HoraFin,
                reservaIdExcluir);

            if (hayChoque)
            {
                return "El rango de horas choca con otra reserva activa de la misma mesa.";
            }

            return string.Empty;
        }


        public static ResultadoDatos RegistrarReserva(Reserva reserva, int capacidadMesa)
        {
            // Primero validamos las reglas del negocio
            string mensajeValidacion = ValidarReserva(reserva, capacidadMesa);

            if (!string.IsNullOrEmpty(mensajeValidacion))
            {
                return new ResultadoDatos
                {
                    Exito = false,
                    Mensaje = mensajeValidacion
                };
            }

            // Si todo está correcto, guardamos en la base de datos
            return ReservaDatos.Agregar(
                reserva.UsuarioId,
                reserva.MesaId,
                reserva.Fecha.Date,
                reserva.HoraInicio,
                reserva.HoraFin,
                reserva.CantidadPersonas,
                reserva.Observaciones
            );
        }

    }
}
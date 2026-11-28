using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using RestauranteReservas.Datos;
using RestauranteReservas.Entidades;

namespace RestauranteReservas.Logica
{
    public struct CalculoFactura
    {
        public decimal PrecioReserva { get; set; }
        public decimal SubtotalPlatos { get; set; }
        public decimal Subtotal { get; set; }
        public decimal PorcentajeServicio { get; set; }
        public decimal MontoServicio { get; set; }
        public decimal PorcentajeIva { get; set; }
        public decimal MontoIva { get; set; }
        public decimal Total { get; set; }
    }

    public static class FacturaLogica
    {
        private static readonly CultureInfo CulturaColones = new CultureInfo("es-CR");

        public static string FormatearColones(decimal monto)
        {
            return $"₡{monto.ToString("N2", CulturaColones)}";
        }

        public static CalculoFactura CalcularTotales(
            decimal precioReserva,
            IEnumerable<(decimal PrecioUnitario, int Cantidad)>? platos,
            decimal porcentajeServicio,
            decimal porcentajeIva)
        {
            decimal baseReserva = Math.Max(0m, decimal.Round(precioReserva, 2));
            decimal subtotalPlatos = 0m;

            if (platos != null)
            {
                foreach (var item in platos)
                {
                    if (item.Cantidad > 0)
                    {
                        subtotalPlatos += decimal.Round(Math.Max(0m, item.PrecioUnitario) * item.Cantidad, 2);
                    }
                }
            }

            decimal subtotal = decimal.Round(baseReserva + subtotalPlatos, 2);
            decimal pctServicio = Math.Max(0m, porcentajeServicio);
            decimal pctIva = Math.Max(0m, porcentajeIva);

            decimal montoServicio = decimal.Round(subtotal * (pctServicio / 100m), 2);
            decimal montoIva = decimal.Round(subtotal * (pctIva / 100m), 2);
            decimal total = decimal.Round(subtotal + montoServicio + montoIva, 2);

            return new CalculoFactura
            {
                PrecioReserva = baseReserva,
                SubtotalPlatos = subtotalPlatos,
                Subtotal = subtotal,
                PorcentajeServicio = pctServicio,
                MontoServicio = montoServicio,
                PorcentajeIva = pctIva,
                MontoIva = montoIva,
                Total = total
            };
        }

        public static CalculoFactura CalcularDesdeConfiguracion(
            IEnumerable<(decimal PrecioUnitario, int Cantidad)>? platos,
            decimal? precioReservaOverride = null)
        {
            var cfg = ConfiguracionDatos.ObtenerActual();
            decimal precioReserva = precioReservaOverride ?? cfg.PrecioReserva;
            return CalcularTotales(precioReserva, platos, cfg.PorcentajeServicio, cfg.PorcentajeIva);
        }

        public static Factura ConstruirFacturaEnMemoria(
            int reservaId,
            int numeroFactura,
            DateTime fechaEmision,
            string nombreCliente,
            int numeroMesa,
            DateTime fechaReserva,
            TimeSpan horaInicio,
            TimeSpan horaFin,
            int cantidadPersonas,
            decimal precioReserva,
            decimal porcentajeServicio,
            decimal porcentajeIva,
            IEnumerable<LineaFactura>? lineasPlatos)
        {
            var cfg = ConfiguracionDatos.ObtenerActual();
            var listaPlatos = lineasPlatos?.Where(l => l.Cantidad > 0).ToList() ?? new List<LineaFactura>();

            var calc = CalcularTotales(
                precioReserva,
                listaPlatos.Select(l => (l.PrecioUnitario, l.Cantidad)),
                porcentajeServicio,
                porcentajeIva);

            var lineasCompletas = new List<LineaFactura>
            {
                new LineaFactura
                {
                    Descripcion = $"Reserva Mesa #{numeroMesa} ({cantidadPersonas} pers.)",
                    Cantidad = 1,
                    PrecioUnitario = calc.PrecioReserva
                }
            };
            lineasCompletas.AddRange(listaPlatos);

            return new Factura
            {
                ReservaId = reservaId,
                Numero = numeroFactura,
                FechaEmision = fechaEmision,
                NombreRestaurante = string.IsNullOrWhiteSpace(cfg.NombreRestaurante)
                    ? "El Sabor de Nidia"
                    : cfg.NombreRestaurante,
                NombreCliente = nombreCliente,
                NumeroMesa = numeroMesa,
                FechaReserva = fechaReserva.Date,
                HoraInicio = horaInicio,
                HoraFin = horaFin,
                PrecioReserva = calc.PrecioReserva,
                Subtotal = calc.Subtotal,
                PorcentajeServicio = calc.PorcentajeServicio,
                MontoServicio = calc.MontoServicio,
                PorcentajeIva = calc.PorcentajeIva,
                MontoIva = calc.MontoIva,
                Total = calc.Total,
                Lineas = lineasCompletas
            };
        }
    }
}
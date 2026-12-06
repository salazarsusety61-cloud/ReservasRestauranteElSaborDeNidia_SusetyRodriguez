using System;
using System.Linq;
using RestauranteReservas.Datos;

namespace RestauranteReservas.Entidades
{
    public static class FacturaLogica
    {
        // Valores por defecto desde configuración
        public static decimal PorcentajeServicio { get; set; } = 10m;
        public static decimal PorcentajeIva { get; set; } = 13m;
        public static Factura CalcularDesdeConfiguracion(Reserva reserva, decimal precioReservaBase)
        {
            var config = ConfiguracionDatos.ObtenerActual();

            var factura = new Factura
            {
                ReservaId = reserva.Id,
                Fecha = DateTime.Now,
                NombreCliente = reserva.NombreCliente,
                Subtotal = precioReservaBase,
                PorcentajeServicio = config.PorcentajeServicio,
                PorcentajeIva = config.PorcentajeIva
            };

            factura.MontoServicio = factura.Subtotal * (config.PorcentajeServicio / 100m);
            factura.MontoIva = (factura.Subtotal + factura.MontoServicio) * (config.PorcentajeIva / 100m);
            factura.Total = factura.Subtotal + factura.MontoServicio + factura.MontoIva;

            return factura;
        }

        // Validar que los datos de la factura sean correctos
        public static string ValidarFactura(Factura factura)
        {
            if (factura == null || factura.Lineas == null || factura.Lineas.Count == 0)
            {
                return "No hay artículos en la factura.";
            }

            if (string.IsNullOrWhiteSpace(factura.NombreCliente))
            {
                return "El nombre del cliente es obligatorio.";
            }

            if (factura.Subtotal <= 0)
            {
                return "El subtotal debe ser mayor a cero.";
            }

            return string.Empty;
        }

        // Calcular montos automáticamente
        public static void CalcularTotales(Factura factura)
        {
            factura.Subtotal = factura.Lineas.Sum(l => l.Subtotal);
            factura.MontoServicio = factura.Subtotal * (PorcentajeServicio / 100m);
            factura.MontoIva = (factura.Subtotal + factura.MontoServicio) * (PorcentajeIva / 100m);
            factura.Total = factura.Subtotal + factura.MontoServicio + factura.MontoIva;
        }

        // Generar y guardar la factura
        public static ResultadoDatos GenerarFactura(Factura factura)
        {
            string mensaje = ValidarFactura(factura);
            if (!string.IsNullOrEmpty(mensaje))
            {
                return new ResultadoDatos { Exito = false, Mensaje = mensaje };
            }

            CalcularTotales(factura);

            return FacturaDatos.Guardar(factura);
        }

        // Formatear montos para mostrar en pantalla
        public static string FormatearColones(decimal monto)
        {
            return "₡" + monto.ToString("N2");
        }

        internal static Factura CalcularDesdeConfiguracion(IEnumerable<(decimal PrecioUnitario, int Cantidad)> platosSeleccionados)
        {
            return CalcularDesdeConfiguracion(new Reserva(), platosSeleccionados.Sum(p => p.PrecioUnitario * p.Cantidad));
        }
    }
}

using System;
using System.Collections.Generic;
using MySqlConnector;
using RestauranteReservas.Entidades;
using RestauranteReservas.Logica;

namespace RestauranteReservas.Datos
{
    public static class FacturaDatos
    {
        public class ResumenFactura
        {
            public int ReservaId { get; set; }
            public int NumeroFactura { get; set; }
            public DateTime FechaEmision { get; set; }
            public string Cliente { get; set; } = string.Empty;
            public int NumeroMesa { get; set; }
            public DateTime FechaReserva { get; set; }
            public decimal Total { get; set; }
        }

        public static ResultadoDatos GuardarOActualizarPorReserva(int reservaId)
        {
            var r = new ResultadoDatos();
            try
            {
                using (var cn = Conexion.ObtenerConexion())
                {
                    cn.Open();
                    using (var tx = cn.BeginTransaction())
                    {
                        var datosReserva = ObtenerDatosReserva(cn, tx, reservaId);
                        if (datosReserva == null)
                        {
                            tx.Rollback();
                            r.Mensaje = "No se encontró la reserva indicada.";
                            return r;
                        }

                        var cfg = ConfiguracionDatos.ObtenerActual();
                        var platos = ObtenerPlatosReserva(cn, tx, reservaId);
                        var calc = FacturaLogica.CalcularTotales(
                            cfg.PrecioReserva,
                            platos,
                            cfg.PorcentajeServicio,
                            cfg.PorcentajeIva);

                        int? numeroExistente = ObtenerNumeroFacturaExistente(cn, tx, reservaId);
                        int numeroAsignado = numeroExistente ?? ObtenerSiguienteNumeroFactura(cn, tx);
                        DateTime fechaEmision = DateTime.Now;

                        if (numeroExistente.HasValue)
                        {
                            const string sqlUpdate = @"UPDATE factura
                                                       SET subtotal = @subtotal,
                                                           porcentaje_servicio = @pctSvc,
                                                           monto_servicio = @montoSvc,
                                                           porcentaje_iva = @pctIva,
                                                           monto_iva = @montoIva,
                                                           total = @total
                                                       WHERE reserva_id = @reservaId;";
                            using (var cmd = new MySqlCommand(sqlUpdate, cn, tx))
                            {
                                cmd.Parameters.AddWithValue("@subtotal", calc.Subtotal);
                                cmd.Parameters.AddWithValue("@pctSvc", calc.PorcentajeServicio);
                                cmd.Parameters.AddWithValue("@montoSvc", calc.MontoServicio);
                                cmd.Parameters.AddWithValue("@pctIva", calc.PorcentajeIva);
                                cmd.Parameters.AddWithValue("@montoIva", calc.MontoIva);
                                cmd.Parameters.AddWithValue("@total", calc.Total);
                                cmd.Parameters.AddWithValue("@reservaId", reservaId);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            const string sqlInsert = @"INSERT INTO factura
                                (reserva_id, numero_factura, fecha_emision, subtotal,
                                 porcentaje_servicio, monto_servicio, porcentaje_iva, monto_iva, total)
                                VALUES (@reservaId, @numero, @fechaEmision, @subtotal,
                                        @pctSvc, @montoSvc, @pctIva, @montoIva, @total);
                                SELECT LAST_INSERT_ID();";
                            using (var cmd = new MySqlCommand(sqlInsert, cn, tx))
                            {
                                cmd.Parameters.AddWithValue("@reservaId", reservaId);
                                cmd.Parameters.AddWithValue("@numero", numeroAsignado);
                                cmd.Parameters.AddWithValue("@fechaEmision", fechaEmision);
                                cmd.Parameters.AddWithValue("@subtotal", calc.Subtotal);
                                cmd.Parameters.AddWithValue("@pctSvc", calc.PorcentajeServicio);
                                cmd.Parameters.AddWithValue("@montoSvc", calc.MontoServicio);
                                cmd.Parameters.AddWithValue("@pctIva", calc.PorcentajeIva);
                                cmd.Parameters.AddWithValue("@montoIva", calc.MontoIva);
                                cmd.Parameters.AddWithValue("@total", calc.Total);
                                r.IdGenerado = Convert.ToInt32(cmd.ExecuteScalar());
                            }
                        }

                        tx.Commit();
                        r.Exito = true;
                        r.Mensaje = "OK";
                    }
                }
            }
            catch (MySqlException ex)
            {
                r.Mensaje = $"MySQL {ex.Number}: {ex.Message}";
            }
            catch (Exception ex)
            {
                r.Mensaje = ex.Message;
            }
            return r;
        }

        public static Factura? ObtenerPorReservaId(int reservaId)
        {
            try
            {
                using (var cn = Conexion.ObtenerConexion())
                {
                    cn.Open();
                    const string sql = @"SELECT f.id, f.reserva_id, f.numero_factura, f.fecha_emision,
                                                f.subtotal, f.porcentaje_servicio, f.monto_servicio,
                                                f.porcentaje_iva, f.monto_iva, f.total,
                                                u.nombre AS cliente, m.numero AS numero_mesa,
                                                r.fecha, r.hora_inicio, r.hora_fin, r.cantidad_personas
                                         FROM factura f
                                         JOIN reserva r ON r.id = f.reserva_id
                                         JOIN usuario u ON u.id = r.usuario_id
                                         JOIN mesa m ON m.id = r.mesa_id
                                         WHERE f.reserva_id = @reservaId;";

                    Factura? fac = null;
                    using (var cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@reservaId", reservaId);
                        using (var leer = cmd.ExecuteReader())
                        {
                            if (leer.Read())
                            {
                                var cfg = ConfiguracionDatos.ObtenerActual();
                                decimal subtotal = leer.GetDecimal(leer.GetOrdinal("subtotal"));
                                decimal montoSvc = leer.GetDecimal(leer.GetOrdinal("monto_servicio"));
                                decimal montoIva = leer.GetDecimal(leer.GetOrdinal("monto_iva"));
                                decimal total = leer.GetDecimal(leer.GetOrdinal("total"));

                                fac = new Factura
                                {
                                    Id = leer.GetInt32(leer.GetOrdinal("id")),
                                    ReservaId = leer.GetInt32(leer.GetOrdinal("reserva_id")),
                                    Numero = leer.GetInt32(leer.GetOrdinal("numero_factura")),
                                    FechaEmision = leer.GetDateTime(leer.GetOrdinal("fecha_emision")),
                                    NombreRestaurante = string.IsNullOrWhiteSpace(cfg.NombreRestaurante)
                                        ? "El Sabor de Nidia"
                                        : cfg.NombreRestaurante,
                                    NombreCliente = leer.GetString(leer.GetOrdinal("cliente")),
                                    NumeroMesa = leer.GetInt32(leer.GetOrdinal("numero_mesa")),
                                    FechaReserva = leer.GetDateTime(leer.GetOrdinal("fecha")),
                                    HoraInicio = leer.GetTimeSpan(leer.GetOrdinal("hora_inicio")),
                                    HoraFin = leer.GetTimeSpan(leer.GetOrdinal("hora_fin")),
                                    Subtotal = subtotal,
                                    PorcentajeServicio = leer.GetDecimal(leer.GetOrdinal("porcentaje_servicio")),
                                    MontoServicio = montoSvc,
                                    PorcentajeIva = leer.GetDecimal(leer.GetOrdinal("porcentaje_iva")),
                                    MontoIva = montoIva,
                                    Total = total,
                                    Lineas = new List<LineaFactura>()
                                };
                            }
                        }
                    }

                    if (fac == null) return null;

                    var platos = ObtenerDetalleLineas(cn, reservaId);
                    decimal sumaPlatos = 0m;
                    foreach (var p in platos) sumaPlatos += p.Subtotal;
                    fac.PrecioReserva = Math.Max(0m, decimal.Round(fac.Subtotal - sumaPlatos, 2));

                    fac.Lineas.Add(new LineaFactura
                    {
                        Descripcion = $"Reserva Mesa #{fac.NumeroMesa}",
                        Cantidad = 1,
                        PrecioUnitario = fac.PrecioReserva
                    });
                    fac.Lineas.AddRange(platos);

                    return fac;
                }
            }
            catch (MySqlException)
            {
                return null;
            }
        }

        public static List<ResumenFactura> Buscar(DateTime? fechaEmision, string? filtroCliente)
        {
            var lista = new List<ResumenFactura>();
            try
            {
                using (var cn = Conexion.ObtenerConexion())
                {
                    cn.Open();
                    const string sql = @"SELECT f.reserva_id, f.numero_factura, f.fecha_emision,
                                                u.nombre AS cliente, m.numero AS numero_mesa,
                                                r.fecha AS fecha_reserva, f.total
                                         FROM factura f
                                         JOIN reserva r ON r.id = f.reserva_id
                                         JOIN usuario u ON u.id = r.usuario_id
                                         JOIN mesa m ON m.id = r.mesa_id
                                         WHERE (@fecha IS NULL OR DATE(f.fecha_emision) = @fecha)
                                           AND (@cliente IS NULL OR u.nombre LIKE @patronCliente)
                                         ORDER BY f.numero_factura DESC;";
                    using (var cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@fecha", fechaEmision.HasValue ? fechaEmision.Value.Date : DBNull.Value);
                        bool tieneCliente = !string.IsNullOrWhiteSpace(filtroCliente);
                        cmd.Parameters.AddWithValue("@cliente", tieneCliente ? filtroCliente!.Trim() : DBNull.Value);
                        cmd.Parameters.AddWithValue("@patronCliente", tieneCliente ? $"%{filtroCliente!.Trim()}%" : DBNull.Value);

                        using (var leer = cmd.ExecuteReader())
                        {
                            while (leer.Read())
                            {
                                lista.Add(new ResumenFactura
                                {
                                    ReservaId = leer.GetInt32(leer.GetOrdinal("reserva_id")),
                                    NumeroFactura = leer.GetInt32(leer.GetOrdinal("numero_factura")),
                                    FechaEmision = leer.GetDateTime(leer.GetOrdinal("fecha_emision")),
                                    Cliente = leer.GetString(leer.GetOrdinal("cliente")),
                                    NumeroMesa = leer.GetInt32(leer.GetOrdinal("numero_mesa")),
                                    FechaReserva = leer.GetDateTime(leer.GetOrdinal("fecha_reserva")),
                                    Total = leer.GetDecimal(leer.GetOrdinal("total"))
                                });
                            }
                        }
                    }
                }
            }
            catch (MySqlException)
            {
                lista = new List<ResumenFactura>();
            }
            return lista;
        }

        private static (int UsuarioId, int MesaId, DateTime Fecha, TimeSpan Inicio, TimeSpan Fin)? ObtenerDatosReserva(
            MySqlConnection cn, MySqlTransaction tx, int reservaId)
        {
            const string sql = @"SELECT usuario_id, mesa_id, fecha, hora_inicio, hora_fin
                                 FROM reserva WHERE id = @id;";
            using (var cmd = new MySqlCommand(sql, cn, tx))
            {
                cmd.Parameters.AddWithValue("@id", reservaId);
                using (var leer = cmd.ExecuteReader())
                {
                    if (!leer.Read()) return null;
                    return (
                        leer.GetInt32(0),
                        leer.GetInt32(1),
                        leer.GetDateTime(2),
                        leer.GetTimeSpan(3),
                        leer.GetTimeSpan(4)
                    );
                }
            }
        }

        private static List<(decimal PrecioUnitario, int Cantidad)> ObtenerPlatosReserva(
            MySqlConnection cn, MySqlTransaction tx, int reservaId)
        {
            var items = new List<(decimal, int)>();
            const string sql = @"SELECT precio_unitario, cantidad
                                 FROM detalle_orden WHERE reserva_id = @reservaId;";
            using (var cmd = new MySqlCommand(sql, cn, tx))
            {
                cmd.Parameters.AddWithValue("@reservaId", reservaId);
                using (var leer = cmd.ExecuteReader())
                {
                    while (leer.Read())
                    {
                        items.Add((leer.GetDecimal(0), leer.GetInt32(1)));
                    }
                }
            }
            return items;
        }

        private static List<LineaFactura> ObtenerDetalleLineas(MySqlConnection cn, int reservaId)
        {
            var lineas = new List<LineaFactura>();
            const string sql = @"SELECT p.nombre, d.cantidad, d.precio_unitario
                                 FROM detalle_orden d
                                 JOIN plato p ON p.id = d.plato_id
                                 WHERE d.reserva_id = @reservaId;";
            using (var cmd = new MySqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@reservaId", reservaId);
                using (var leer = cmd.ExecuteReader())
                {
                    while (leer.Read())
                    {
                        lineas.Add(new LineaFactura
                        {
                            Descripcion = leer.GetString(0),
                            Cantidad = leer.GetInt32(1),
                            PrecioUnitario = leer.GetDecimal(2)
                        });
                    }
                }
            }
            return lineas;
        }

        private static int? ObtenerNumeroFacturaExistente(MySqlConnection cn, MySqlTransaction tx, int reservaId)
        {
            const string sql = @"SELECT numero_factura FROM factura WHERE reserva_id = @reservaId;";
            using (var cmd = new MySqlCommand(sql, cn, tx))
            {
                cmd.Parameters.AddWithValue("@reservaId", reservaId);
                object? val = cmd.ExecuteScalar();
                return val == null || val == DBNull.Value ? null : Convert.ToInt32(val);
            }
        }

        private static int ObtenerSiguienteNumeroFactura(MySqlConnection cn, MySqlTransaction tx)
        {
            const string sql = @"SELECT COALESCE(MAX(numero_factura), 0) + 1 FROM factura;";
            using (var cmd = new MySqlCommand(sql, cn, tx))
            {
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }
}
using MySqlConnector;
using RestauranteReservas.Entidades;
using System;
using System.Collections.Generic;

namespace RestauranteReservas.Datos
{
    public static class FacturaDatos
    {
        public static Factura? ObtenerUltima()
        {
            try
            {
                using (var cn = Conexion.ObtenerConexion())
                {
                    cn.Open();
                    const string sql = @"
                        SELECT id, reserva_id, fecha, subtotal, iva, total, nombre_cliente
                        FROM factura
                        ORDER BY id DESC
                        LIMIT 1;";

                    using (var cmd = new MySqlCommand(sql, cn))
                    using (var leer = cmd.ExecuteReader())
                    {
                        if (leer.Read())
                        {
                            return new Factura
                            {
                                Id = leer.GetInt32("id"),
                                ReservaId = leer.GetInt32("reserva_id"),
                                Fecha = leer.GetDateTime("fecha"),
                                Subtotal = leer.GetDecimal("subtotal"),
                                Iva = leer.GetDecimal("iva"),
                                Total = leer.GetDecimal("total"),
                                NombreCliente = leer.GetString("nombre_cliente")
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en FacturaDatos: " + ex.Message);
            }
            return null;
        }

        public static List<Factura> ListarTodas()
        {
            var lista = new List<Factura>();
            try
            {
                using (var cn = Conexion.ObtenerConexion())
                {
                    cn.Open();
                    const string sql = @"
                        SELECT id, reserva_id, fecha, subtotal, iva, total, nombre_cliente
                        FROM factura
                        ORDER BY id DESC;";

                    using (var cmd = new MySqlCommand(sql, cn))
                    using (var leer = cmd.ExecuteReader())
                    {
                        while (leer.Read())
                        {
                            lista.Add(new Factura
                            {
                                Id = leer.GetInt32("id"),
                                ReservaId = leer.GetInt32("reserva_id"),
                                Fecha = leer.GetDateTime("fecha"),
                                Subtotal = leer.GetDecimal("subtotal"),
                                Iva = leer.GetDecimal("iva"),
                                Total = leer.GetDecimal("total"),
                                NombreCliente = leer.GetString("nombre_cliente")
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en FacturaDatos: " + ex.Message);
            }
            return lista;
        }

        public static ResultadoDatos Guardar(Factura factura)
        {
            try
            {
                using (var cn = Conexion.ObtenerConexion())
                {
                    cn.Open();
                    const string sql = @"
                        INSERT INTO factura (reserva_id, fecha, subtotal, iva, total, nombre_cliente)
                        VALUES (@reservaId, @fecha, @subtotal, @iva, @total, @cliente);";

                    using (var cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@reservaId", factura.ReservaId);
                        cmd.Parameters.AddWithValue("@fecha", factura.Fecha);
                        cmd.Parameters.AddWithValue("@subtotal", factura.Subtotal);
                        cmd.Parameters.AddWithValue("@iva", factura.Iva);
                        cmd.Parameters.AddWithValue("@total", factura.Total);
                        cmd.Parameters.AddWithValue("@cliente", factura.NombreCliente);

                        cmd.ExecuteNonQuery();
                    }
                }
                return new ResultadoDatos { Exito = true, Mensaje = "Factura guardada correctamente." };
            }
            catch (Exception ex)
            {
                return new ResultadoDatos { Exito = false, Mensaje = "Error: " + ex.Message };
            }
        }

        public static Factura? ObtenerPorReservaId(int reservaId)
        {
            try
            {
                using (var cn = Conexion.ObtenerConexion())
                {
                    cn.Open();
                    const string sql = @"
                        SELECT id, reserva_id, fecha, subtotal, iva, total, nombre_cliente
                        FROM factura
                        WHERE reserva_id = @reservaId
                        LIMIT 1;";

                    using (var cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@reservaId", reservaId);
                        using (var leer = cmd.ExecuteReader())
                        {
                            if (leer.Read())
                            {
                                return new Factura
                                {
                                    Id = leer.GetInt32("id"),
                                    ReservaId = leer.GetInt32("reserva_id"),
                                    Fecha = leer.GetDateTime("fecha"),
                                    Subtotal = leer.GetDecimal("subtotal"),
                                    Iva = leer.GetDecimal("iva"),
                                    Total = leer.GetDecimal("total"),
                                    NombreCliente = leer.GetString("nombre_cliente")
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            return null;
        }

        public static ResultadoDatos GuardarOActualizarPorReserva(int reservaId, Factura factura)
        {
            var existente = ObtenerPorReservaId(reservaId);
            if (existente == null)
            {
                return Guardar(factura);
            }
            return new ResultadoDatos { Exito = true, Mensaje = "La factura ya existe para esta reserva." };
        }

        internal static object GuardarOActualizarPorReserva(int reservaId)
        {
            throw new NotImplementedException();
        }
    }
}

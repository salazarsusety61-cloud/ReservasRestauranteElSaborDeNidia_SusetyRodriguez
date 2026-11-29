using System;
using MySqlConnector;
using RestauranteReservas.Entidades;

namespace RestauranteReservas.Datos
{
    public static class ConfiguracionDatos
    {
        public static Configuracion ObtenerActual()
        {
            var cfg = new Configuracion();
            try
            {
                using (var cn = Conexion.ObtenerConexion())
                {
                    cn.Open();
                    const string sql = @"SELECT id, nombre_restaurante,
                                                color_fondo, color_disponible, color_ocupada, color_fuera_servicio,
                                                hora_apertura, hora_cierre, duracion_maxima_minutos,
                                                precio_reserva, porcentaje_servicio, porcentaje_iva
                                         FROM configuracion
                                         LIMIT 1;";
                    using (var cmd = new MySqlCommand(sql, cn))
                    using (var leer = cmd.ExecuteReader())
                    {
                        if (leer.Read())
                        {
                            cfg.Id = leer.GetInt32(leer.GetOrdinal("id"));
                            cfg.NombreRestaurante = leer.GetString(leer.GetOrdinal("nombre_restaurante"));
                            cfg.ColorFondo = leer.GetString(leer.GetOrdinal("color_fondo"));
                            cfg.ColorDisponible = leer.GetString(leer.GetOrdinal("color_disponible"));
                            cfg.ColorOcupada = leer.GetString(leer.GetOrdinal("color_ocupada"));
                            cfg.ColorFueraServicio = leer.GetString(leer.GetOrdinal("color_fuera_servicio"));
                            cfg.HoraApertura = leer.GetTimeSpan(leer.GetOrdinal("hora_apertura"));
                            cfg.HoraCierre = leer.GetTimeSpan(leer.GetOrdinal("hora_cierre"));
                            cfg.DuracionMaximaMinutos = leer.GetInt32(leer.GetOrdinal("duracion_maxima_minutos"));
                            cfg.PrecioReserva = leer.GetDecimal(leer.GetOrdinal("precio_reserva"));
                            cfg.PorcentajeServicio = leer.GetDecimal(leer.GetOrdinal("porcentaje_servicio"));
                            cfg.PorcentajeIva = leer.GetDecimal(leer.GetOrdinal("porcentaje_iva"));
                        }
                    }
                }
            }
            catch (MySqlException)
            {
                // Si aún no hay fila o hay fallo puntual, devuelve valores por defecto seguros
            }
            return cfg;
        }

        public static ResultadoDatos Guardar(Configuracion cfg)
        {
            var r = new ResultadoDatos();
            try
            {
                using (var cn = Conexion.ObtenerConexion())
                {
                    cn.Open();
                    const string sql = @"UPDATE configuracion
                                         SET nombre_restaurante = @nombre,
                                             color_fondo = @cFondo,
                                             color_disponible = @cDisp,
                                             color_ocupada = @cOcup,
                                             color_fuera_servicio = @cFuera,
                                             hora_apertura = @apertura,
                                             hora_cierre = @cierre,
                                             duracion_maxima_minutos = @duracion,
                                             precio_reserva = @precioReserva,
                                             porcentaje_servicio = @pctServicio,
                                             porcentaje_iva = @pctIva
                                         WHERE id = @id;";
                    using (var cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@nombre", cfg.NombreRestaurante.Trim());
                        cmd.Parameters.AddWithValue("@cFondo", cfg.ColorFondo);
                        cmd.Parameters.AddWithValue("@cDisp", cfg.ColorDisponible);
                        cmd.Parameters.AddWithValue("@cOcup", cfg.ColorOcupada);
                        cmd.Parameters.AddWithValue("@cFuera", cfg.ColorFueraServicio);
                        cmd.Parameters.AddWithValue("@apertura", cfg.HoraApertura);
                        cmd.Parameters.AddWithValue("@cierre", cfg.HoraCierre);
                        cmd.Parameters.AddWithValue("@duracion", cfg.DuracionMaximaMinutos);
                        cmd.Parameters.AddWithValue("@precioReserva", cfg.PrecioReserva);
                        cmd.Parameters.AddWithValue("@pctServicio", cfg.PorcentajeServicio);
                        cmd.Parameters.AddWithValue("@pctIva", cfg.PorcentajeIva);
                        cmd.Parameters.AddWithValue("@id", cfg.Id);

                        int filas = cmd.ExecuteNonQuery();
                        r.Exito = filas > 0;
                        r.Mensaje = r.Exito ? "OK" : "No se encontró el registro de configuración.";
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
    }
}
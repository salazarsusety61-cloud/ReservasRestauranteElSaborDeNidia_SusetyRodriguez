using System;
using System.Collections.Generic;
using RestauranteReservas.Entidades;
using MySqlConnector;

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
                    string sql = "SELECT clave, valor FROM configuracion;";
                    using (var cmd = new MySqlCommand(sql, cn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        var datos = new Dictionary<string, string>();
                        while (reader.Read())
                        {
                            datos[reader.GetString("clave")] = reader.GetString("valor");
                        }

                        // Asignar cada valor con su conversión
                        cfg.Id = 1;
                        cfg.ColorFondo = datos.GetValueOrDefault("color_fondo", "#FFFFFF");
                        cfg.PrecioReserva = decimal.Parse(datos.GetValueOrDefault("precio_reserva", "0"), System.Globalization.CultureInfo.InvariantCulture);
                        cfg.NombreRestaurante = datos.ContainsKey("nombre_restaurante")
                            ? datos["nombre_restaurante"]
                            : "Restaurante";

                        cfg.ColorDisponible = datos.ContainsKey("color_disponible")
                            ? datos["color_disponible"]
                            : "#7CC576";

                        cfg.ColorOcupada = datos.ContainsKey("color_ocupada")
                            ? datos["color_ocupada"]
                            : "#F0AD4E";

                        cfg.ColorFueraServicio = datos.ContainsKey("color_fuera_servicio")
                            ? datos["color_fuera_servicio"]
                            : "#D9534F";

                        cfg.HoraApertura = datos.ContainsKey("horario_apertura")
                            ? TimeSpan.Parse(datos["horario_apertura"])
                            : new TimeSpan(11, 0, 0);

                        cfg.HoraCierre = datos.ContainsKey("horario_cierre")
                            ? TimeSpan.Parse(datos["horario_cierre"])
                            : new TimeSpan(22, 0, 0);

                        cfg.DuracionMaximaMinutos = datos.ContainsKey("duracion_maxima_min")
                            ? int.Parse(datos["duracion_maxima_min"])
                            : 120;

                        // ✅ CORRECCIÓN: Convertir a decimal y redondear
                        cfg.PorcentajeServicio = datos.ContainsKey("porcentaje_servicio")
                            ? decimal.Parse(datos["porcentaje_servicio"], System.Globalization.CultureInfo.InvariantCulture)
                            : 10m;

                        cfg.PorcentajeIva = datos.ContainsKey("porcentaje_iva")
                            ? decimal.Parse(datos["porcentaje_iva"], System.Globalization.CultureInfo.InvariantCulture)
                            : 13m;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al leer configuración: " + ex.Message);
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
                    string[] claves = {
                        "nombre_restaurante", "color_fondo", "precio_reserva", "color_disponible", "color_ocupada",
                        "color_fuera_servicio", "horario_apertura", "horario_cierre",
                        "duracion_maxima_min", "porcentaje_servicio", "porcentaje_iva"
                    };

                    foreach (string clave in claves)
                    {
                        string valor = clave switch
                        {
                            "nombre_restaurante" => cfg.NombreRestaurante,
                            "color_fondo" => cfg.ColorFondo,
                            "precio_reserva" => cfg.PrecioReserva.ToString(System.Globalization.CultureInfo.InvariantCulture),
                            "color_disponible" => cfg.ColorDisponible,
                            "color_ocupada" => cfg.ColorOcupada,
                            "color_fuera_servicio" => cfg.ColorFueraServicio,
                            "horario_apertura" => cfg.HoraApertura.ToString(@"hh\:mm\:ss"),
                            "horario_cierre" => cfg.HoraCierre.ToString(@"hh\:mm\:ss"),
                            "duracion_maxima_min" => cfg.DuracionMaximaMinutos.ToString(),
                            "porcentaje_servicio" => cfg.PorcentajeServicio.ToString("0"),
                            "porcentaje_iva" => cfg.PorcentajeIva.ToString("0"),
                            _ => ""
                        };

                        string sql = "INSERT INTO configuracion(clave,valor) VALUES(@clave,@valor) ON DUPLICATE KEY UPDATE valor=@valor;";
                        using (var cmd = new MySqlCommand(sql, cn))
                        {
                            cmd.Parameters.AddWithValue("@valor", valor);
                            cmd.Parameters.AddWithValue("@clave", clave);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    r.Exito = true;
                    r.Mensaje = "Configuración guardada correctamente";
                }
            }
            catch (Exception ex)
            {
                r.Mensaje = ex.Message;
                r.Exito = false;
            }
            return r;
        }
    }
}

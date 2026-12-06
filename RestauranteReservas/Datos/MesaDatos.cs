//using MySqlConnector;
//using System;
//using System.Collections.Generic;

//namespace RestauranteReservas.Datos
//{
//    public static class MesaDatos
//    {
//        public class FilaMesa
//        {
//            public int Id;
//            public int Numero;
//            public int Capacidad;
//            public string Forma = "";
//            public int PosicionX;
//            public int PosicionY;
//            public int Ancho;        
//            public int Alto;        
//            public bool FueraServicio;
//        }

//        public static List<FilaMesa> ListarTodas()
//        {
//            var lista = new List<FilaMesa>();
//            try
//            {
//                using (var cn = Conexion.ObtenerConexion())
//                {
//                    cn.Open();
//                    const string sql = @"SELECT id, numero, capacidad, forma,
//                                                posicion_x, posicion_y, ancho, alto, fuera_servicio
//                                         FROM mesa
//                                         ORDER BY numero;";
//                    using (var cmd = new MySqlCommand(sql, cn))
//                    using (var leer = cmd.ExecuteReader())
//                    {
//                        while (leer.Read())
//                        {
//                            lista.Add(new FilaMesa
//                            {
//                                Id = leer.GetInt32("id"),
//                                Numero = leer.GetInt32("numero"),
//                                Capacidad = leer.GetInt32("capacidad"),
//                                Forma = leer.GetString("forma"),
//                                PosicionX = leer.GetInt32("posicion_x"),
//                                PosicionY = leer.GetInt32("posicion_y"),
//                                Ancho = leer.GetInt32("ancho"),      
//                                Alto = leer.GetInt32("alto"),        
//                                FueraServicio = leer.GetBoolean("fuera_servicio")
//                            });
//                        }
//                    }
//                }
//            }
//            catch (MySqlException)
//            {
//                lista = new List<FilaMesa>();
//            }
//            return lista;
//        }

//        internal static IEnumerable<object> ObtenerTodas(DateTime value)
//        {
//            throw new NotImplementedException();
//        }
//    }
//}



using MySqlConnector;
using System;
using System.Collections.Generic;

namespace RestauranteReservas.Datos
{
    public static class MesaDatos
    {
        public class FilaMesa
        {
            public int Id { get; set; }
            public int Numero { get; set; }
            public int Capacidad { get; set; }
            public string Forma { get; set; } = "";
            public int PosicionX { get; set; }
            public int PosicionY { get; set; }
            public int Ancho { get; set; }
            public int Alto { get; set; }
            public bool FueraServicio { get; set; }
            public string Estado { get; set; } = "";
        }

        // Obtener todas las mesas y sus estados
        public static List<FilaMesa> ObtenerTodas(
            DateTime fecha,
            TimeSpan horaDesde,
            TimeSpan horaHasta)
        {
            var lista = new List<FilaMesa>();

            const string sql = @"
                SELECT
                    m.id,
                    m.numero,
                    m.capacidad,
                    m.forma,
                    m.posicion_x,
                    m.posicion_y,
                    m.fuera_servicio,

                    CASE
                        WHEN m.fuera_servicio = TRUE
                            THEN 'Fuera de servicio'

                        WHEN EXISTS (
                            SELECT 1
                            FROM reserva r
                            WHERE r.mesa_id = m.id
                              AND r.fecha = @fecha
                              AND r.estado = 'Confirmada'
                              AND r.hora_inicio < @horaHasta
                              AND r.hora_fin > @horaDesde
                        )
                            THEN 'Reservada'

                        ELSE 'Disponible'
                    END AS estado

                FROM mesa m
                ORDER BY m.numero;";

            using (var cn = Conexion.ObtenerConexion())
            {
                cn.Open();

                using (var cmd = new MySqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@fecha", fecha.Date);
                    cmd.Parameters.AddWithValue("@horaDesde", horaDesde);
                    cmd.Parameters.AddWithValue("@horaHasta", horaHasta);

                    using (var leer = cmd.ExecuteReader())
                    {
                        while (leer.Read())
                        {
                            var mesa = new FilaMesa
                            {
                                Id = leer.GetInt32("id"),
                                Numero = leer.GetInt32("numero"),
                                Capacidad = leer.GetInt32("capacidad"),
                                Forma = leer.GetString("forma"),
                                PosicionX = leer.GetInt32("posicion_x"),
                                PosicionY = leer.GetInt32("posicion_y"),
                                FueraServicio = leer.GetBoolean("fuera_servicio"),
                                Estado = leer.GetString("estado")
                            };

                            // Dimensiones según la forma
                            switch (mesa.Forma.ToLower())
                            {
                                case "redonda":
                                    mesa.Ancho = 90;
                                    mesa.Alto = 90;
                                    break;

                                case "cuadrada":
                                    mesa.Ancho = 85;
                                    mesa.Alto = 85;
                                    break;

                                case "rectangular":
                                    mesa.Ancho = 125;
                                    mesa.Alto = 75;
                                    break;

                                default:
                                    mesa.Ancho = 100;
                                    mesa.Alto = 80;
                                    break;
                            }

                            lista.Add(mesa);
                        }
                    }
                }
            }

            return lista;
        }

        // Verificar si una mesa está disponible en un horario
        public static bool EstaDisponible(
            int mesaId,
            DateTime fecha,
            TimeSpan horaDesde,
            TimeSpan horaHasta)
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM mesa m
                WHERE m.id = @mesaId
                  AND m.fuera_servicio = FALSE
                  AND NOT EXISTS (
                      SELECT 1
                      FROM reserva r
                      WHERE r.mesa_id = m.id
                        AND r.fecha = @fecha
                        AND r.estado = 'Confirmada'
                        AND r.hora_inicio < @horaHasta
                        AND r.hora_fin > @horaDesde
                  );";

            using (var cn = Conexion.ObtenerConexion())
            {
                cn.Open();

                using (var cmd = new MySqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@mesaId", mesaId);
                    cmd.Parameters.AddWithValue("@fecha", fecha.Date);
                    cmd.Parameters.AddWithValue("@horaDesde", horaDesde);
                    cmd.Parameters.AddWithValue("@horaHasta", horaHasta);

                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        // Obtener una configuración del restaurante
        public static string ObtenerConfiguracion(string clave)
        {
            const string sql = @"
                SELECT valor
                FROM configuracion
                WHERE clave = @clave
                LIMIT 1;";

            using (var cn = Conexion.ObtenerConexion())
            {
                cn.Open();

                using (var cmd = new MySqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@clave", clave);

                    object resultado = cmd.ExecuteScalar();

                    return resultado == null || resultado == DBNull.Value
                        ? null
                        : resultado.ToString();
                }
            }
        }


        public static List<FilaMesa> ListarTodas()
        {
            var lista = new List<FilaMesa>();

            const string sql = @"
        SELECT id, numero, capacidad, forma,
               posicion_x, posicion_y, fuera_servicio
        FROM mesa
        WHERE fuera_servicio = FALSE
        ORDER BY numero;";

            using (var cn = Conexion.ObtenerConexion())
            {
                cn.Open();

                using (var cmd = new MySqlCommand(sql, cn))
                using (var leer = cmd.ExecuteReader())
                {
                    while (leer.Read())
                    {
                        lista.Add(new FilaMesa
                        {
                            Id = leer.GetInt32("id"),
                            Numero = leer.GetInt32("numero"),
                            Capacidad = leer.GetInt32("capacidad"),
                            Forma = leer.GetString("forma"),
                            PosicionX = leer.GetInt32("posicion_x"),
                            PosicionY = leer.GetInt32("posicion_y"),
                            FueraServicio = leer.GetBoolean("fuera_servicio"),
                            Estado = "Disponible"
                        });
                    }
                }
            }

            return lista;
        }

    }
}

using System;
using System.Collections.Generic;
using MySqlConnector;

namespace RestauranteReservas.Datos
{
    public static class CocinaDatos
    {
        public class FilaOrdenCocina
        {
            public TimeSpan HoraLlegada { get; set; }
            public int NumeroMesa { get; set; }
            public string Cliente { get; set; } = string.Empty;
            public string Plato { get; set; } = string.Empty;
            public int Cantidad { get; set; }
            public string Observaciones { get; set; } = string.Empty;
        }

        public static List<FilaOrdenCocina> ListarOrdenesPorFecha(DateTime fecha)
        {
            var lista = new List<FilaOrdenCocina>();
            try
            {
                using (var cn = Conexion.ObtenerConexion())
                {
                    cn.Open();
                    const string sql = @"SELECT r.hora_inicio, m.numero AS numero_mesa, u.nombre AS cliente,
                                                p.nombre AS plato, d.cantidad,
                                                COALESCE(r.observaciones, '') AS observaciones
                                         FROM reserva r
                                         JOIN mesa m ON m.id = r.mesa_id
                                         JOIN usuario u ON u.id = r.usuario_id
                                         JOIN detalle_orden d ON d.reserva_id = r.id
                                         JOIN plato p ON p.id = d.plato_id
                                         WHERE r.fecha = @fecha
                                           AND r.estado <> 'Cancelada'
                                         ORDER BY r.hora_inicio ASC, m.numero ASC, p.nombre ASC;";
                    using (var cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@fecha", fecha.Date);
                        using (var leer = cmd.ExecuteReader())
                        {
                            while (leer.Read())
                            {
                                lista.Add(new FilaOrdenCocina
                                {
                                    HoraLlegada = leer.GetTimeSpan(leer.GetOrdinal("hora_inicio")),
                                    NumeroMesa = leer.GetInt32(leer.GetOrdinal("numero_mesa")),
                                    Cliente = leer.GetString(leer.GetOrdinal("cliente")),
                                    Plato = leer.GetString(leer.GetOrdinal("plato")),
                                    Cantidad = leer.GetInt32(leer.GetOrdinal("cantidad")),
                                    Observaciones = leer.GetString(leer.GetOrdinal("observaciones"))
                                });
                            }
                        }
                    }
                }
            }
            catch (MySqlException)
            {
                lista = new List<FilaOrdenCocina>();
            }
            return lista;
        }
    }
}
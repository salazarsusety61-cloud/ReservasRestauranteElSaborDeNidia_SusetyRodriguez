using System;
using System.Collections.Generic;
using MySqlConnector;

namespace RestauranteReservas.Datos
{
 
    public class ResultadoDatos
    {
        public bool Exito;
        public int IdGenerado;
        public string Mensaje;
    }

    public static class ReservaDatos
    {
        public class FilaReserva
        {
            public int Id;
            public int UsuarioId;
            public string NombreCliente;
            public int MesaId;
            public int NumeroMesa;
            public DateTime Fecha;
            public TimeSpan HoraInicio;
            public TimeSpan HoraFin;
            public int CantidadPersonas;
            public string Observaciones;
            public string Estado;
            
        }

        public static List<FilaReserva> ListarTodas()
        {
            var lista = new List<FilaReserva>();
            try
            {
                using (var cn = Conexion.ObtenerConexion())
                {
                    cn.Open();
                    string sql = @"SELECT r.id, r.usuario_id, u.nombre AS NombreCliente,
                                          r.mesa_id, m.numero AS NumeroMesa,
                                          r.fecha, r.hora_inicio, r.hora_fin,
                                          r.cantidad_personas, r.observaciones, r.estado
                                   FROM reserva r
                                   JOIN usuario u ON u.id = r.usuario_id
                                   JOIN mesa m ON m.id = r.mesa_id";
                    using (var cmd = new MySqlCommand(sql, cn))
                    {
                        using (var lector = cmd.ExecuteReader())
                        {
                            while (lector.Read())
                            {
                                lista.Add(new FilaReserva
                                {
                                    Id = lector.GetInt32(0),
                                    UsuarioId = lector.GetInt32(1),
                                    NombreCliente = lector.GetString(2),
                                    MesaId = lector.GetInt32(3),
                                    NumeroMesa = lector.GetInt32(4),
                                    Fecha = lector.GetDateTime(5),
                                    HoraInicio = lector.GetTimeSpan(6),
                                    HoraFin = lector.GetTimeSpan(7),
                                    CantidadPersonas = lector.GetInt32(8),
                                    Observaciones = lector.IsDBNull(9) ? "" : lector.GetString(9),
                                    Estado = lector.GetString(10)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de error simple
            }
            return lista;
        }

        public static ResultadoDatos Agregar(int usuarioId, int mesaId, DateTime fecha,
                                              TimeSpan horaInicio, TimeSpan horaFin,
                                              int cantidadPersonas, string observaciones)
        {
            ResultadoDatos resultado = new ResultadoDatos();
            try
            {
                using (var cn = Conexion.ObtenerConexion())
                {
                    cn.Open();
                    string sql = @"INSERT INTO reserva 
                        (usuario_id, mesa_id, fecha, hora_inicio, hora_fin, cantidad_personas, observaciones, estado)
                        VALUES (@ui, @mi, @f, @hi, @hf, @cp, @obs, 'Confirmada');
                        SELECT LAST_INSERT_ID();";

                    using (var cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@ui", usuarioId);
                        cmd.Parameters.AddWithValue("@mi", mesaId);
                        cmd.Parameters.AddWithValue("@f", fecha);
                        cmd.Parameters.AddWithValue("@hi", horaInicio);
                        cmd.Parameters.AddWithValue("@hf", horaFin);
                        cmd.Parameters.AddWithValue("@cp", cantidadPersonas);
                        cmd.Parameters.AddWithValue("@obs", observaciones ?? (object)DBNull.Value);

                        var id = cmd.ExecuteScalar();
                        resultado.IdGenerado = (id != null && id != DBNull.Value) ? Convert.ToInt32(id) : 0;
                        resultado.Exito = true;
                        resultado.Mensaje = "OK";
                    }
                }
            }
            catch (Exception ex)
            {
                resultado.Exito = false;
                resultado.Mensaje = ex.Message;
                resultado.IdGenerado = 0;
            }
            return resultado;
        }

        public static bool ExisteConflictoHorario(int mesaId, DateTime fecha,
                                                  TimeSpan horaInicio, TimeSpan horaFin,
                                                  int idExcluir = 0)
        {
            try
            {
                using (var cn = Conexion.ObtenerConexion())
                {
                    cn.Open();
                    string sql = @"SELECT COUNT(1) FROM reserva 
                        WHERE mesa_id = @mi AND fecha = @f AND id <> @id 
                        AND estado <> 'Cancelada'
                        AND hora_inicio < @hf AND hora_fin > @hi";
                    using (var cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@mi", mesaId);
                        cmd.Parameters.AddWithValue("@f", fecha);
                        cmd.Parameters.AddWithValue("@hi", horaInicio);
                        cmd.Parameters.AddWithValue("@hf", horaFin);
                        cmd.Parameters.AddWithValue("@id", idExcluir);
                        int cantidad = Convert.ToInt32(cmd.ExecuteScalar());
                        return cantidad > 0;
                    }
                }
            }
            catch
            {
                return true;
            }
        }
    }
}

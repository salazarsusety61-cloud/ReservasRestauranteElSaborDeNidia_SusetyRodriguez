using MySqlConnector;
using RestauranteReservas.Entidades;
using System;
using System.Collections.Generic;

namespace RestauranteReservas.Datos
{
    public static class ReservaDatos
    {
        public class FilaReserva
        {
            public int Id { get; set; }
            public int UsuarioId { get; set; }
            public string NombreCliente { get; set; } = "";
            public int MesaId { get; set; }
            public int NumeroMesa { get; set; }
            public DateTime Fecha { get; set; }
            public TimeSpan HoraInicio { get; set; }
            public TimeSpan HoraFin { get; set; }
            public int CantidadPersonas { get; set; }
            public string Observaciones { get; set; } = "";
            public string Estado { get; set; } = "";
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
            catch
            {
                // Manejo de error simple
            }
            return lista;
        }

        //  MÉTODO AGREGADO PARA FRMPLANO
        public static List<FilaReserva> ListarPorFecha(DateTime fecha)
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
                                   JOIN mesa m ON m.id = r.mesa_id
                                   WHERE r.fecha = @fecha";

                    using (var cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@fecha", fecha.Date);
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
            catch
            {
                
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
                // Validaciones básicas
                if (usuarioId <= 0 || mesaId <= 0)
                    throw new Exception("El usuario o la mesa no son válidos.");

                if (horaInicio >= horaFin)
                    throw new Exception("La hora de inicio debe ser anterior a la hora de finalización.");

                if (cantidadPersonas <= 0)
                    throw new Exception("La cantidad de personas debe ser mayor que cero.");

                using (var cn = Conexion.ObtenerConexion())
                {
                    cn.Open();

                    using (var tx = cn.BeginTransaction())
                    {
                        // Comprobar que la mesa esté disponible
                        string sqlConflicto = @"
                    SELECT COUNT(1)
                    FROM reserva
                    WHERE mesa_id = @mi
                      AND fecha = @f
                      AND estado = 'Confirmada'
                      AND hora_inicio < @hf
                      AND hora_fin > @hi";

                        using (var cmd = new MySqlCommand(sqlConflicto, cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@mi", mesaId);
                            cmd.Parameters.AddWithValue("@f", fecha.Date);
                            cmd.Parameters.AddWithValue("@hi", horaInicio);
                            cmd.Parameters.AddWithValue("@hf", horaFin);

                            int conflictos = Convert.ToInt32(cmd.ExecuteScalar());

                            if (conflictos > 0)
                            {
                                tx.Rollback();
                                resultado.Exito = false;
                                resultado.Mensaje = "La mesa ya tiene una reserva confirmada en ese horario.";
                                return resultado;
                            }
                        }

                        // Insertar la reserva
                        string sqlInsertar = @"
                    INSERT INTO reserva
                    (usuario_id, mesa_id, fecha, hora_inicio, hora_fin,
                     cantidad_personas, observaciones, estado)
                    VALUES
                    (@ui, @mi, @f, @hi, @hf, @cp, @obs, 'Confirmada')";

                        using (var cmd = new MySqlCommand(sqlInsertar, cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@ui", usuarioId);
                            cmd.Parameters.AddWithValue("@mi", mesaId);
                            cmd.Parameters.AddWithValue("@f", fecha.Date);
                            cmd.Parameters.AddWithValue("@hi", horaInicio);
                            cmd.Parameters.AddWithValue("@hf", horaFin);
                            cmd.Parameters.AddWithValue("@cp", cantidadPersonas);
                            cmd.Parameters.AddWithValue("@obs",
                                string.IsNullOrWhiteSpace(observaciones)
                                ? (object)DBNull.Value
                                : observaciones.Trim());

                            cmd.ExecuteNonQuery();

                            resultado.IdGenerado = Convert.ToInt32(cmd.LastInsertedId);
                        }

                        tx.Commit();

                        resultado.Exito = true;
                        resultado.Mensaje = "La reserva se guardó correctamente.";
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
                        AND estado <> 'Confirmada'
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

        public static List<FilaReserva> Listar(string? filtroCliente)
        {
            var lista = ListarTodas();
            if (string.IsNullOrWhiteSpace(filtroCliente)) return lista;
            return lista.FindAll(r => r.NombreCliente.Contains(filtroCliente.Trim(),
                                          StringComparison.OrdinalIgnoreCase));
        }
     
        public static ResultadoDatos CambiarEstado(int idReserva, string estado)
        {
            var r = new ResultadoDatos();
            try
            {
                using (var cn = Conexion.ObtenerConexion())
                {
                    cn.Open();
                    string sql = "UPDATE reserva SET estado = @estado WHERE id = @id";
                    using (var cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@estado", estado);
                        cmd.Parameters.AddWithValue("@id", idReserva);
                        r.Exito = cmd.ExecuteNonQuery() > 0;
                        r.Mensaje = r.Exito ? "OK" : "No se encontró la reserva.";
                    }
                }
            }
            catch (MySqlException ex)
            {
                r.Mensaje = "MySQL " + ex.Number + ": " + ex.Message;
            }
            return r;
        }
        public static ResultadoDatos EliminarConDetalle(int idReserva)
        {
            var r = new ResultadoDatos();
            try
            {
                using (var cn = Conexion.ObtenerConexion())
                {
                    cn.Open();
                    using (var tx = cn.BeginTransaction())
                    {
                        string[] sentencias =
                        {
                            "DELETE FROM detalle_orden WHERE reserva_id = @id",
                            "DELETE FROM factura WHERE reserva_id = @id",
                            "DELETE FROM reserva WHERE id = @id"
                        };
                        foreach (string sql in sentencias)
                        {
                            using (var cmd = new MySqlCommand(sql, cn, tx))
                            {
                                cmd.Parameters.AddWithValue("@id", idReserva);
                                cmd.ExecuteNonQuery();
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
                r.Mensaje = "MySQL " + ex.Number + ": " + ex.Message;
            }
            return r;
        }

        public static List<FilaReserva> ListarPorUsuario(int usuarioId) => ListarTodas().Where(r => r.UsuarioId == usuarioId).ToList();
    }
}

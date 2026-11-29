using MySqlConnector;
using System;
using System.Collections.Generic;

namespace RestauranteReservas.Datos
{
    public static class MesaDatos
    {
        public class FilaMesa
        {
            public int Id;
            public int Numero;
            public int Capacidad;
            public string Forma = "";
            public int PosicionX;
            public int PosicionY;
            public bool FueraServicio;
        }

        public static List<FilaMesa> ListarTodas()
        {
            var lista = new List<FilaMesa>();
            try
            {
                using (var cn = Conexion.ObtenerConexion())
                {
                    cn.Open();
                    const string sql = @"SELECT id, numero, capacidad, forma,
                                                posicion_x, posicion_y, fuera_servicio
                                         FROM mesa
                                         ORDER BY numero;";
                    using (var cmd = new MySqlCommand(sql, cn))
                    using (var leer = cmd.ExecuteReader())
                    {
                        while (leer.Read())
                        {
                            lista.Add(new FilaMesa
                            {
                                Id = leer.GetInt32(leer.GetOrdinal("id")),
                                Numero = leer.GetInt32(leer.GetOrdinal("numero")),
                                Capacidad = leer.GetInt32(leer.GetOrdinal("capacidad")),
                                Forma = leer.GetString(leer.GetOrdinal("forma")),
                                PosicionX = leer.GetInt32(leer.GetOrdinal("posicion_x")),
                                PosicionY = leer.GetInt32(leer.GetOrdinal("posicion_y")),
                                FueraServicio = leer.GetBoolean(leer.GetOrdinal("fuera_servicio"))
                            });
                        }
                    }
                }
            }
            catch (MySqlException)
            {
                lista = new List<FilaMesa>();
            }
            return lista;
        }
    }
}
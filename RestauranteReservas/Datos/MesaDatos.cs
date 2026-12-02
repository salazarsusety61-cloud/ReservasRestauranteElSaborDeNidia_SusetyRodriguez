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
            public int Ancho;        
            public int Alto;        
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
                                                posicion_x, posicion_y, ancho, alto, fuera_servicio
                                         FROM mesa
                                         ORDER BY numero;";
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
                                Ancho = leer.GetInt32("ancho"),      
                                Alto = leer.GetInt32("alto"),        
                                FueraServicio = leer.GetBoolean("fuera_servicio")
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

        internal static IEnumerable<object> ObtenerTodas(DateTime value)
        {
            throw new NotImplementedException();
        }
    }
}

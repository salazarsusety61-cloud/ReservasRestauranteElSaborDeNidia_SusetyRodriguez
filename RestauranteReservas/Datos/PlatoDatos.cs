using MySqlConnector;
using RestauranteReservas.Entidades;
using System;
using System.Collections.Generic;

namespace RestauranteReservas.Datos
{
    public static class PlatoDatos
    {
        public class FilaPlato
        {
            internal object CategoriaNombre;

            public int Id { get; set; }
            public string Nombre { get; set; } = "";
            public decimal Precio { get; set; }
            public string Categoria { get; set; } = "";
            public bool Disponible { get; set; }
        }

        // LISTAR TODOS LOS PLATOS
        public static List<FilaPlato> Listar()
        {
            var lista = new List<FilaPlato>();
            try
            {
                using (var cn = Conexion.ObtenerConexion())
                {
                    cn.Open();
                    const string sql = @"
                        SELECT id, nombre, precio, categoria, disponible
                        FROM plato
                        ORDER BY categoria, nombre;";

                    using (var cmd = new MySqlCommand(sql, cn))
                    using (var lector = cmd.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            lista.Add(new FilaPlato
                            {
                                Id = lector.GetInt32("id"),
                                Nombre = lector.GetString("nombre"),
                                Precio = lector.GetDecimal("precio"),
                                Categoria = lector.GetString("categoria"),
                                Disponible = lector.GetBoolean("disponible")
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cargar platos: " + ex.Message);
            }
            return lista;
        }

        // AGREGAR PLATO
        public static int Agregar(FilaPlato plato)
        {
            try
            {
                using (var cn = Conexion.ObtenerConexion())
                {
                    cn.Open();
                    const string sql = @"
                        INSERT INTO plato (nombre, precio, categoria, disponible)
                        VALUES (@nombre, @precio, @categoria, @disponible);
                        SELECT LAST_INSERT_ID();";

                    using (var cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@nombre", plato.Nombre);
                        cmd.Parameters.AddWithValue("@precio", plato.Precio);
                        cmd.Parameters.AddWithValue("@categoria", plato.Categoria);
                        cmd.Parameters.AddWithValue("@disponible", plato.Disponible);

                        var resultado = cmd.ExecuteScalar();
                        return Convert.ToInt32(resultado);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar plato: " + ex.Message);
            }
        }

        // ACTUALIZAR PLATO
        public static bool Actualizar(FilaPlato plato)
        {
            try
            {
                using (var cn = Conexion.ObtenerConexion())
                {
                    cn.Open();
                    const string sql = @"
                        UPDATE plato 
                        SET nombre = @nombre, precio = @precio, 
                            categoria = @categoria, disponible = @disponible
                        WHERE id = @id;";

                    using (var cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@nombre", plato.Nombre);
                        cmd.Parameters.AddWithValue("@precio", plato.Precio);
                        cmd.Parameters.AddWithValue("@categoria", plato.Categoria);
                        cmd.Parameters.AddWithValue("@disponible", plato.Disponible);
                        cmd.Parameters.AddWithValue("@id", plato.Id);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar plato: " + ex.Message);
            }
        }

        // ELIMINAR PLATO
        public static bool Eliminar(int id)
        {
            try
            {
                using (var cn = Conexion.ObtenerConexion())
                {
                    cn.Open();
                    const string sql = "DELETE FROM plato WHERE id = @id;";

                    using (var cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar plato: " + ex.Message);
            }
        }

        internal static object Listar(bool v)
        {
            throw new NotImplementedException();
        }
    }
}

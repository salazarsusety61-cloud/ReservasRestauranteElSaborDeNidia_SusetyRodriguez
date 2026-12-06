using System;
using System.IO;
using MySqlConnector;
namespace RestauranteReservas.Datos
{
    public class Conexion
    {
        public static MySqlConnection ObtenerConexion()
        {
            string ruta = Path.Combine(AppContext.BaseDirectory, "conexion.local.txt");
            string cadena = File.Exists(ruta) ? File.ReadAllText(ruta).Trim() : "Server=localhost;Port=3307;Database=restaurante;User ID=root;Password=Uisil2026;";
            return new MySqlConnection(cadena);
        }
    }
}

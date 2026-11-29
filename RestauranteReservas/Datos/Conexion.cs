using MySqlConnector;

namespace RestauranteReservas.Datos
{
    // Única clase que conoce la cadena de conexión a MySQL.
    public static class Conexion
    {
        private const string CadenaConexion =
            "Server=localhost;Port=3307;Database=restaurante;User ID=root;Password=Uisil2026;";

        public static MySqlConnection ObtenerConexion()
        {
            return new MySqlConnection(CadenaConexion);
        }
    }
}
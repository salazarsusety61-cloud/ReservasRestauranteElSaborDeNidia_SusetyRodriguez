using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace RestauranteReservas.Logica
{
    internal class UsuarioLogica
    {
        public UsuarioLogica()
        {
        }

        // Validar nombre de usuario
        public bool ValidarNombreUsuario(string nombreUsuario)
        {
            return !string.IsNullOrWhiteSpace(nombreUsuario)
                && nombreUsuario.Length >= 3
                && nombreUsuario.Length <= 30;
        }

        // Validar contraseña
        public bool ValidarContrasenia(string contrasenia)
        {
            return !string.IsNullOrWhiteSpace(contrasenia)
                && contrasenia.Length >= 6;
        }

        // Validar correo electrónico
        public bool ValidarCorreo(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo))
                return false;

            try
            {
                return Regex.IsMatch(correo,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                    RegexOptions.IgnoreCase);
            }
            catch
            {
                return false;
            }
        }
    }

    //  Clase para encriptar contraseñas
    public static class Seguridad
    {
        public static string EncriptarContraseña(string contraseña)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(contraseña);
                byte[] hash = sha.ComputeHash(bytes);

                StringBuilder resultado = new StringBuilder();
                foreach (byte b in hash)
                    resultado.Append(b.ToString("x2"));

                return resultado.ToString();
            }
        }
    }
}

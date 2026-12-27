using System;
using System.IO;
using System.Text.Json;
using MySql.Data.MySqlClient;

namespace PortalVideojuegos
{
    /// <summary>Centraliza la configuración y las operaciones de acceso a Usuarios.</summary>
    public static class DatabaseHelper
    {
        private static readonly string ConnectionString = LoadConnectionString();

        private static string LoadConnectionString()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (!File.Exists(path))
                throw new InvalidOperationException("No se encuentra appsettings.json junto a la aplicación.");

            using JsonDocument document = JsonDocument.Parse(File.ReadAllText(path));
            return document.RootElement.GetProperty("ConnectionStrings")
                .GetProperty("PortalVideojuegos").GetString()
                ?? throw new InvalidOperationException("La cadena PortalVideojuegos está vacía.");
        }

        public static bool ValidarCredenciales(string nombreUsuario, string password)
        {
            using var connection = new MySqlConnection(ConnectionString);
            connection.Open();
            const string sql = "SELECT COUNT(*) FROM Usuarios WHERE nombre_usuario = @usuario AND password = @password";
            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@usuario", nombreUsuario);
            command.Parameters.AddWithValue("@password", password);
            return Convert.ToInt32(command.ExecuteScalar()) == 1;
        }

        public static void CrearUsuario(string nombreUsuario, string password)
        {
            using var connection = new MySqlConnection(ConnectionString);
            connection.Open();
            const string sql = "INSERT INTO Usuarios (nombre_usuario, password) VALUES (@usuario, @password)";
            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@usuario", nombreUsuario);
            command.Parameters.AddWithValue("@password", password);
            command.ExecuteNonQuery();
        }
    }
}

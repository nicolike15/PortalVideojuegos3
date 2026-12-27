using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using MySql.Data.MySqlClient;

namespace PortalVideojuegos
{
    public class Juego
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Plataforma { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public string Caratula { get; set; } = string.Empty;
    }

    /// <summary>Centraliza la configuración y las operaciones de acceso a Usuarios y Juegos.</summary>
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

        public static List<Juego> ObtenerJuegos()
        {
            try
            {
                var lista = new List<Juego>();
                using var connection = new MySqlConnection(ConnectionString);
                connection.Open();
                const string sql = "SELECT id, titulo, plataforma, precio, caratula FROM Juegos ORDER BY id";
                using var command = new MySqlCommand(sql, connection);
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Juego
                    {
                        Id = reader.GetInt32("id"),
                        Titulo = reader.GetString("titulo"),
                        Plataforma = reader.GetString("plataforma"),
                        Precio = reader.GetDecimal("precio"),
                        Caratula = reader.GetString("caratula")
                    });
                }
                if (lista.Count > 0) return lista;
            }
            catch
            {
                // Fallback si MySQL no está disponible en el equipo
            }

            return new List<Juego>
            {
                new() { Id = 1, Titulo = "EA Sports FC 24", Plataforma = "PS5", Precio = 59.99m, Caratula = "fc24.jpg" },
                new() { Id = 2, Titulo = "Red Dead Redemption 2", Plataforma = "PC", Precio = 39.99m, Caratula = "rdr2.jpg" },
                new() { Id = 3, Titulo = "The Witcher 3", Plataforma = "Xbox Series X", Precio = 29.99m, Caratula = "witcher3.jpg" },
                new() { Id = 4, Titulo = "Cyberpunk 2077", Plataforma = "PC", Precio = 49.99m, Caratula = "fc24.jpg" },
                new() { Id = 5, Titulo = "Elden Ring", Plataforma = "PS5", Precio = 59.99m, Caratula = "rdr2.jpg" },
                new() { Id = 6, Titulo = "Zelda: Tears of the Kingdom", Plataforma = "Switch", Precio = 59.99m, Caratula = "witcher3.jpg" }
            };
        }
    }
}
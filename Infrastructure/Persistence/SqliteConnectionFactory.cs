using System;
using System.Data;
using Microsoft.Data.Sqlite;

namespace SupermercadoCRUD.Infrastructure.Persistence
{
    public sealed class SqliteConnectionFactory
    {
        private readonly string _connectionString;

        // Ctor por defecto: respeta SUPERMERCADO_DB; si no, usa la carpeta del proyecto.
        public SqliteConnectionFactory()
        {
            var envPath = Environment.GetEnvironmentVariable("SUPERMERCADO_DB");

            string dbPath;
            if (!string.IsNullOrWhiteSpace(envPath))
            {
                dbPath = envPath!;
            }
            else
            {
                // Sube desde bin/... hasta la carpeta del proyecto
                var projectDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\.."));
                dbPath = Path.Combine(projectDir, "DataBase", "supermercado.db3");
            }

            Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
            _connectionString = $"Data Source={dbPath};Cache=Shared";

            // Log mínimo útil (puedes quitarlo si no quieres ver la ruta)
            Console.WriteLine($"[DB] Usando SQLite en: {dbPath}");
        }

        // Ctor alternativo por si quieres inyectar una ruta manualmente
        public SqliteConnectionFactory(string absoluteDbPath)
        {
            if (string.IsNullOrWhiteSpace(absoluteDbPath))
                throw new ArgumentException("Ruta de BD inválida.", nameof(absoluteDbPath));

            Directory.CreateDirectory(Path.GetDirectoryName(absoluteDbPath)!);
            _connectionString = $"Data Source={absoluteDbPath};Cache=Shared";
            Console.WriteLine($"[DB] Usando SQLite en: {absoluteDbPath}");
        }

        public SqliteConnection CreateConnection()
        {
            var conn = new SqliteConnection(_connectionString);
            conn.Open();
            return conn;
        }
    }
}

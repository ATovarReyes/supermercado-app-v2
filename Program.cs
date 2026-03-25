using System;
using System.IO;
using Microsoft.Data.Sqlite;

// Infra / Persistence
using SupermercadoCRUD.Infrastructure.Persistence;

// INVENTORY
using SupermercadoCRUD.Modules.Inventory.Application;
using SupermercadoCRUD.Modules.Inventory.Infrastructure;
using SupermercadoCRUD.Modules.Inventory.Presentation;

// CRM
using SupermercadoCRUD.Modules.CRM.Application;
using SupermercadoCRUD.Modules.CRM.Infrastructure;
using SupermercadoCRUD.Modules.CRM.Presentation;

// HR
using SupermercadoCRUD.Modules.HR.Application;
using SupermercadoCRUD.Modules.HR.Infrastructure;
using SupermercadoCRUD.Modules.HR.Presentation;

// SALES
using SupermercadoCRUD.Modules.Sales.Application;
using SupermercadoCRUD.Modules.Sales.Infrastructure;
using SupermercadoCRUD.Modules.Sales.Presentation;

namespace SupermercadoCRUD;

public class Program
{
    public static void Main()
    {
        // === 1) Resolver la ruta de la BD ===
        // Si SUPERMERCADO_DB está definida, se usa esa; si no, usa DataBase/supermercado.db3 del proyecto
        var envPath = Environment.GetEnvironmentVariable("SUPERMERCADO_DB");
        string projectDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\.."));
        string defaultDbPath = Path.Combine(projectDir, "DataBase", "supermercado.db3");
        string dbPath = !string.IsNullOrWhiteSpace(envPath) ? envPath! : defaultDbPath;

        // Asegurar carpeta
        Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

        // Log útil
        bool existed = File.Exists(dbPath);
        Console.WriteLine($"[DB] Ruta resuelta: {dbPath}  (existe: {existed})");

        // Exportar para que la factoría (ctor por defecto) lo lea
        Environment.SetEnvironmentVariable("SUPERMERCADO_DB", dbPath);

        // === 2) Crear esquema SOLO si NO existía la BD ===
        if (!existed)
        {
            var ddlPath = Path.Combine(projectDir, "DataBase", "DDL.sql");
            Directory.CreateDirectory(Path.GetDirectoryName(ddlPath)!);

            if (!File.Exists(ddlPath))
            {
                // Si no tienes DDL.sql, dejamos uno mínimo (puedes reemplazarlo por el tuyo)
                File.WriteAllText(ddlPath, @"-- DDL mínimo de ejemplo. Reemplázalo por tu esquema real.
CREATE TABLE IF NOT EXISTS Categoria (
    Id_Categoria INTEGER PRIMARY KEY AUTOINCREMENT,
    Nombre       TEXT NOT NULL,
    Descripcion  TEXT,
    Estado       INTEGER NOT NULL DEFAULT 1
);
");
            }

            Console.WriteLine("→ Creando esquema desde DDL.sql...");
            using var raw = new SqliteConnection($"Data Source={dbPath};Cache=Shared");
            raw.Open();
            using var cmd = raw.CreateCommand();
            cmd.CommandText = File.ReadAllText(ddlPath);
            cmd.ExecuteNonQuery();
            Console.WriteLine("→ Esquema creado.");
        }

        // === 3) Instanciar la factoría y repositorios ===
        var connectionFactory = new SqliteConnectionFactory(); // lee SUPERMERCADO_DB internamente

        // INVENTORY
        ICategoriaRepository categoriaRepo = new CategoriaRepository(connectionFactory);
        IProductoRepository productoRepo   = new ProductoRepository(connectionFactory);

        // === ALERTA DE STOCK BAJO ===
        try
        {
            var productos = productoRepo.GetAllAsync().GetAwaiter().GetResult();
            foreach (var p in productos)
            {
                if (p.Stock < 5) // umbral bajo
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"⚠️  ALERTA: El producto '{p.Nombre}' tiene stock bajo ({p.Stock} unidades).");
                    Console.ResetColor();
                }
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ERROR alerta stock] {ex.Message}");
            Console.ResetColor();
        }

        // CRM
        IProveedorRepository proveedorRepo = new ProveedorRepository(connectionFactory);
        IClienteRepository   clienteRepo   = new ClienteRepository(connectionFactory);

        // HR
        IEmpleadoRepository empleadoRepo   = new EmpleadoRepository(connectionFactory);

        // SALES
        IVentaRepository         ventaRepo    = new VentaRepository(connectionFactory);
        IDetalleVentaRepository  detalleRepo  = new DetalleVentaRepository(connectionFactory);

        // === 4) Handlers de consola ===
        var categoriaHandler  = new CategoriaConsoleHandler(categoriaRepo);
        var productoHandler   = new ProductoConsoleHandler(productoRepo);
        var proveedorHandler  = new ProveedorConsoleHandler(proveedorRepo);
        var clienteHandler    = new ClienteConsoleHandler(clienteRepo);
        var empleadoHandler   = new EmpleadoConsoleHandler(empleadoRepo);
        // Importante: el constructor de VentaConsoleHandler que espera (IVentaRepository, IDetalleVentaRepository, IProductoRepository)
        var ventaHandler      = new VentaConsoleHandler(ventaRepo, detalleRepo, productoRepo);

        // === 5) Menú principal ===
        while (true)
        {
            Console.WriteLine("\n=== SISTEMA CRUD SUPERMERCADO ===");
            Console.WriteLine("1) Categorías");
            Console.WriteLine("2) Productos");
            Console.WriteLine("3) Proveedores");
            Console.WriteLine("4) Clientes");
            Console.WriteLine("5) Empleados");
            Console.WriteLine("6) Ventas");
            Console.WriteLine("9) Salir");
            Console.Write(">> Opción: ");
            var op = Console.ReadLine();

            switch (op)
            {
                case "1":
                    SafeRun(async () => await categoriaHandler.RunAsync());
                    break;

                case "2":
                    SafeRun(async () => await productoHandler.RunAsync());
                    break;

                case "3":
                    SafeRun(async () => await proveedorHandler.RunAsync());
                    break;

                case "4":
                    SafeRun(async () => await clienteHandler.RunAsync());
                    break;

                case "5":
                    SafeRun(async () => await empleadoHandler.RunAsync());
                    break;

                case "6":
                    SafeRun(async () => await ventaHandler.RunAsync());
                    break;

                case "9":
                case "0":
                case "salir":
                case "SALIR":
                    TryBeep();
                    Console.WriteLine("¡Hasta luego!");
                    return;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }
        }
    }

    /// <summary>
    /// Ejecuta una función async y captura excepciones mostrando un mensaje amigable.
    /// </summary>
    private static void SafeRun(Func<System.Threading.Tasks.Task> action)
    {
        try
        {
            action().GetAwaiter().GetResult();
        }
        catch (SqliteException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[SQLite] {ex.Message}");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ERROR] {ex.Message}");
            Console.ResetColor();
        }
    }

    private static void TryBeep()
    {
        try
        {
            if (OperatingSystem.IsWindows())
                Console.Beep(800, 120);
        }
        catch { /* ignorar */ }
    }
}

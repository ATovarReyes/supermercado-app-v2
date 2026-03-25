using SupermercadoCRUD.Modules.Inventory.Application;
using SupermercadoCRUD.Modules.Inventory.Domain;

namespace SupermercadoCRUD.Modules.Inventory.Presentation;

public class ProductoConsoleHandler
{
    private readonly IProductoRepository _repo;
    public ProductoConsoleHandler(IProductoRepository repo) => _repo = repo;

    public async Task RunAsync()
    {
        while (true)
        {
            Console.WriteLine("\n== Productos ==");
            Console.WriteLine("1) Listar  2) Agregar  3) Editar  4) Eliminar  0) Volver");
            Console.Write("Opción: ");
            var op = Console.ReadLine();
            if (op == "0") return;

            switch (op)
            {
                case "1":
                    foreach (var p in await _repo.GetAllAsync())
                        Console.WriteLine($"{p.Id_Producto} - {p.Nombre} ${p.Precio} Stock:{p.Stock} Cat:{p.Id_Categoria} (Estado:{p.Estado})");
                    break;
                case "2":
                    var n = Ask("Nombre: ");
                    var precio = AskDouble("Precio: ");
                    var stock = AskInt("Stock: ");
                    var idCat = AskInt("Id Categoria: ");
                    var nuevo = await _repo.AddAsync(new Producto { Nombre = n, Precio = precio, Stock = stock, Id_Categoria = idCat, Estado = 1 });
                    Console.WriteLine($"Creado Id {nuevo.Id_Producto}");
                    break;
                case "3":
                    var idE = AskInt("Id a editar: ");
                    var e = await _repo.GetByIdAsync(idE);
                    if (e is null) { Console.WriteLine("No existe."); break; }
                    e.Nombre = Ask($"Nombre ({e.Nombre}): ", defaultValue: e.Nombre);
                    e.Precio = AskDouble($"Precio ({e.Precio}): ");
                    e.Stock = AskInt($"Stock ({e.Stock}): ", e.Stock);
                    e.Id_Categoria = AskInt($"Id Categoria ({e.Id_Categoria}): ", e.Id_Categoria);
                    e.Estado = AskInt($"Estado 1/0 ({e.Estado}): ", e.Estado);
                    Console.WriteLine(await _repo.UpdateAsync(e) ? "Actualizado." : "Sin cambios.");
                    break;
                case "4":
                    var idD = AskInt("Id a eliminar: ");
                    Console.WriteLine(await _repo.DeleteAsync(idD) ? "Eliminado." : "No se pudo eliminar.");
                    break;
            }
        }
    }

    private static string Ask(string label, bool allowEmpty = false, string? defaultValue = null)
    {
        Console.Write(label);
        var t = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(t))
            return allowEmpty ? (defaultValue ?? "") : Ask(label, allowEmpty, defaultValue);
        return t!;
    }
    private static int AskInt(string label, int? def = null)
    {
        Console.Write(label);
        var s = Console.ReadLine();
        if (int.TryParse(s, out var v)) return v;
        if (def.HasValue && string.IsNullOrWhiteSpace(s)) return def.Value;
        return AskInt(label, def);
    }
    private static double AskDouble(string label)
    {
        Console.Write(label);
        var s = Console.ReadLine();
        if (double.TryParse(s, out var v)) return v;
        return AskDouble(label);
    }
}

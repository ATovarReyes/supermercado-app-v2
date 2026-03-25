using SupermercadoCRUD.Modules.Inventory.Application;
using SupermercadoCRUD.Modules.Inventory.Domain;

namespace SupermercadoCRUD.Modules.Inventory.Presentation;

public class CategoriaConsoleHandler
{
    private readonly ICategoriaRepository _repo;
    public CategoriaConsoleHandler(ICategoriaRepository repo) => _repo = repo;

    public async Task RunAsync()
    {
        while (true)
        {
            Console.WriteLine("\n== Categorías ==");
            Console.WriteLine("1) Listar  2) Agregar  3) Editar  4) Eliminar  0) Volver");
            Console.Write("Opción: ");
            var op = Console.ReadLine();
            if (op == "0") return;

            switch (op)
            {
                case "1":
                    foreach (var c in await _repo.GetAllAsync())
                        Console.WriteLine($"{c.Id_Categoria} - {c.Nombre} (Estado:{c.Estado})");
                    break;
                case "2":
                    var n = Ask("Nombre: ");
                    var d = Ask("Descripción (opcional): ", allowEmpty: true);
                    var cat = await _repo.AddAsync(new Categoria { Nombre = n, Descripcion = string.IsNullOrWhiteSpace(d) ? null : d, Estado = 1 });
                    Console.WriteLine($"Creada Id {cat.Id_Categoria}");
                    break;
                case "3":
                    var idE = AskInt("Id a editar: ");
                    var e = await _repo.GetByIdAsync(idE);
                    if (e is null) { Console.WriteLine("No existe."); break; }
                    e.Nombre = Ask($"Nombre ({e.Nombre}): ", defaultValue: e.Nombre);
                    var nd = Ask($"Descripción ({e.Descripcion ?? "-"}) : ", allowEmpty: true);
                    e.Descripcion = string.IsNullOrWhiteSpace(nd) ? null : nd;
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
}

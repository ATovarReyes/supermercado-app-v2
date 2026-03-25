using SupermercadoCRUD.Modules.CRM.Application;
using SupermercadoCRUD.Modules.CRM.Domain;

namespace SupermercadoCRUD.Modules.CRM.Presentation;

public class ProveedorConsoleHandler
{
    private readonly IProveedorRepository _repo;
    public ProveedorConsoleHandler(IProveedorRepository repo) => _repo = repo;

    public async Task RunAsync()
    {
        while (true)
        {
            Console.WriteLine("\n== Proveedores ==");
            Console.WriteLine("1) Listar  2) Agregar  3) Editar  4) Eliminar  0) Volver");
            Console.Write("Opción: ");
            var op = Console.ReadLine();
            if (op == "0") return;

            switch (op)
            {
                case "1":
                    foreach (var p in await _repo.GetAllAsync())
                        Console.WriteLine($"{p.Id_Proveedor} - {p.Nombre} Tel:{p.Telefono} (Estado:{p.Estado})");
                    break;
                case "2":
                    var n = Ask("Nombre: ");
                    var t = Ask("Teléfono (opcional): ", allowEmpty: true);
                    var prov = await _repo.AddAsync(new Proveedor { Nombre = n, Telefono = string.IsNullOrWhiteSpace(t) ? null : t, Estado = 1 });
                    Console.WriteLine($"Creado Id {prov.Id_Proveedor}");
                    break;
                case "3":
                    var idE = AskInt("Id a editar: ");
                    var e = await _repo.GetByIdAsync(idE);
                    if (e is null) { Console.WriteLine("No existe."); break; }
                    e.Nombre = Ask($"Nombre ({e.Nombre}): ", defaultValue: e.Nombre);
                    var nt = Ask($"Teléfono ({e.Telefono ?? "-"}) : ", allowEmpty: true);
                    e.Telefono = string.IsNullOrWhiteSpace(nt) ? null : nt;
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

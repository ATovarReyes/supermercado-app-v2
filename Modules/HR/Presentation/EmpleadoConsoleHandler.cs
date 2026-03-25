using SupermercadoCRUD.Modules.HR.Application;
using SupermercadoCRUD.Modules.HR.Domain;

namespace SupermercadoCRUD.Modules.HR.Presentation;

public class EmpleadoConsoleHandler
{
    private readonly IEmpleadoRepository _repo;
    public EmpleadoConsoleHandler(IEmpleadoRepository repo) => _repo = repo;

    public async Task RunAsync()
    {
        while (true)
        {
            Console.WriteLine("\n== Empleados ==");
            Console.WriteLine("1) Listar  2) Agregar  3) Editar  4) Eliminar  0) Volver");
            Console.Write("Opción: ");
            var op = Console.ReadLine();
            if (op == "0") return;

            switch (op)
            {
                case "1":
                    foreach (var e in await _repo.GetAllAsync())
                        Console.WriteLine($"{e.Id_Empleado} - {e.Nombre} ({e.Cargo}) (Estado:{e.Estado})");
                    break;
                case "2":
                    var n = Ask("Nombre: ");
                    var c = Ask("Cargo (opcional): ", allowEmpty: true);
                    var emp = await _repo.AddAsync(new Empleado { Nombre = n, Cargo = string.IsNullOrWhiteSpace(c) ? null : c, Estado = 1 });
                    Console.WriteLine($"Creado Id {emp.Id_Empleado}");
                    break;
                case "3":
                    var idE = AskInt("Id a editar: ");
                    var ed = await _repo.GetByIdAsync(idE);
                    if (ed is null) { Console.WriteLine("No existe."); break; }
                    ed.Nombre = Ask($"Nombre ({ed.Nombre}): ", defaultValue: ed.Nombre);
                    var nc = Ask($"Cargo ({ed.Cargo ?? "-"}) : ", allowEmpty: true);
                    ed.Cargo = string.IsNullOrWhiteSpace(nc) ? null : nc;
                    ed.Estado = AskInt($"Estado 1/0 ({ed.Estado}): ", ed.Estado);
                    Console.WriteLine(await _repo.UpdateAsync(ed) ? "Actualizado." : "Sin cambios.");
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

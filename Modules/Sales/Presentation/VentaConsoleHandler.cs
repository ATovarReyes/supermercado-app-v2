using SupermercadoCRUD.Modules.Sales.Application;
using SupermercadoCRUD.Modules.Sales.Domain;
using SupermercadoCRUD.Modules.Inventory.Application;

namespace SupermercadoCRUD.Modules.Sales.Presentation;

public class VentaConsoleHandler
{
    private readonly IVentaRepository _ventas;
    private readonly IDetalleVentaRepository _detalles;
    private readonly IProductoRepository _productos;

    public VentaConsoleHandler(IVentaRepository ventas, IDetalleVentaRepository detalles, IProductoRepository productos)
    {
        _ventas = ventas;
        _detalles = detalles;
        _productos = productos;
    }

    public async Task RunAsync()
    {
        while (true)
        {
            Console.WriteLine("\n== Ventas ==");
            Console.WriteLine("1) Listar  2) Agregar  3) Editar  4) Eliminar  0) Volver");
            Console.Write("Opción: ");
            var op = Console.ReadLine();
            if (op == "0") return;

            switch (op)
            {
                case "1":
                    foreach (var v in await _ventas.GetAllAsync())
                        Console.WriteLine($"#{v.Id_Venta} - Cliente:{v.Id_Cliente} Empleado:{v.Id_Empleado} Fecha:{v.FechaVenta:yyyy-MM-dd HH:mm} Pago:{v.MetodoPago} Total:{v.MontoTotal} Estado:{v.Estado}");
                    break;

                case "2":
                    var idCli = AskInt("Id Cliente: ");
                    var idEmp = AskInt("Id Empleado: ");
                    var metodo = Ask("Método de pago: ");
                    var venta = await _ventas.AddAsync(new Venta
                    {
                        Id_Cliente = idCli,
                        Id_Empleado = idEmp,
                        MetodoPago = metodo,
                        FechaVenta = DateTime.Now,
                        MontoTotal = 0,
                        Estado = 1
                    });
                    Console.WriteLine($"Venta #{venta.Id_Venta} creada. Agrega detalles (Id Producto 0 para terminar).");
                    while (true)
                    {
                        var idProd = AskInt("Id Producto: ", 0);
                        if (idProd == 0) break;
                        var cant = AskInt("Cantidad: ");

                        var prod = await _productos.GetByIdAsync(idProd);
                        if (prod is null) { Console.WriteLine("Producto no existe."); continue; }
                        if (prod.Stock < cant) { Console.WriteLine("Stock insuficiente."); continue; }

                        var det = await _detalles.AddAsync(new Detalle_Venta
                        {
                            Id_Venta = venta.Id_Venta,
                            Id_Producto = idProd,
                            Cantidad = cant,
                            PrecioUnitario = prod.Precio,
                            Subtotal = cant * prod.Precio
                        });

                        // Actualizar total de la venta
                        venta.MontoTotal += det.Subtotal;
                        await _ventas.UpdateAsync(venta);

                        // Descontar stock
                        prod.Stock -= cant;
                        await _productos.UpdateAsync(prod);

                        Console.WriteLine($"Detalle agregado. Total: {venta.MontoTotal}");
                    }
                    break;

                case "3":
                    var idEd = AskInt("Id venta a editar: ");
                    var vta = await _ventas.GetByIdAsync(idEd);
                    if (vta is null) { Console.WriteLine("No existe."); break; }
                    vta.MetodoPago = Ask($"Método de pago ({vta.MetodoPago}): ", defaultValue: vta.MetodoPago);
                    vta.Estado = AskInt($"Estado 1/0 ({vta.Estado}): ", vta.Estado);
                    Console.WriteLine(await _ventas.UpdateAsync(vta) ? "Actualizado." : "Sin cambios.");
                    break;

                case "4":
                    var idDel = AskInt("Id a eliminar: ");
                    Console.WriteLine(await _ventas.DeleteAsync(idDel) ? "Eliminado." : "No se pudo eliminar.");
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


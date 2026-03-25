namespace SupermercadoCRUD.Modules.Sales.Domain;

public class Venta
{
    public int Id_Venta { get; set; }
    public int Id_Cliente { get; set; }
    public int Id_Empleado { get; set; }
    public DateTime FechaVenta { get; set; } = DateTime.Now;
    public string MetodoPago { get; set; } = "";
    public double MontoTotal { get; set; }
    public int Estado { get; set; } = 1;
}

namespace SupermercadoCRUD.Modules.Sales.Domain;

public class Detalle_Venta
{
    public int Id_Detalle { get; set; }
    public int Id_Venta { get; set; }
    public int Id_Producto { get; set; }
    public int Cantidad { get; set; }
    public double PrecioUnitario { get; set; }
    public double Subtotal { get; set; }
}


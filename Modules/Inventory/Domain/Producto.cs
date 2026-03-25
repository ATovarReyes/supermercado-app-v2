namespace SupermercadoCRUD.Modules.Inventory.Domain;

public class Producto
{
    public int Id_Producto { get; set; }
    public string Nombre { get; set; } = "";
    public double Precio { get; set; }
    public int Stock { get; set; }
    public int Id_Categoria { get; set; }
    public int Estado { get; set; } = 1;
}



namespace SupermercadoCRUD.Modules.Inventory.Domain;

public class Categoria
{
    public int Id_Categoria { get; set; }
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    public int Estado { get; set; } = 1;
}

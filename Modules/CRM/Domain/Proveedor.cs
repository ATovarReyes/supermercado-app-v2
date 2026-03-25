namespace SupermercadoCRUD.Modules.CRM.Domain;

public class Proveedor
{
    public int Id_Proveedor { get; set; }
    public string Nombre { get; set; } = "";
    public string? Telefono { get; set; }
    public int Estado { get; set; } = 1;
}


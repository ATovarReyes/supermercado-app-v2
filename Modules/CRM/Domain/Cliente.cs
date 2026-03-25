namespace SupermercadoCRUD.Modules.CRM.Domain;

public class Cliente
{
    public int Id_Cliente { get; set; }
    public string Nombre { get; set; } = "";
    public string? Telefono { get; set; }
    public int Estado { get; set; } = 1;
}



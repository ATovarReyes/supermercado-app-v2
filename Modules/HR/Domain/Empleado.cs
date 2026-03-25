namespace SupermercadoCRUD.Modules.HR.Domain;

public class Empleado
{
    public int Id_Empleado { get; set; }
    public string Nombre { get; set; } = "";
    public string? Cargo { get; set; }
    public int Estado { get; set; } = 1;
}



using Microsoft.Data.Sqlite;
using SupermercadoCRUD.Infrastructure.Persistence;
using SupermercadoCRUD.Modules.Sales.Application;
using SupermercadoCRUD.Modules.Sales.Domain;

namespace SupermercadoCRUD.Modules.Sales.Infrastructure;

public class VentaRepository : IVentaRepository
{
    private readonly SqliteConnectionFactory _factory;
    public VentaRepository(SqliteConnectionFactory factory) => _factory = factory;

    public async Task<Venta> AddAsync(Venta entity)
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"INSERT INTO Venta(Id_Cliente, Id_Empleado, FechaVenta, MetodoPago, MontoTotal, Estado)
                            VALUES(@c,@e,@f,@m,@t,@s); SELECT last_insert_rowid();";
        cmd.Parameters.Add(new SqliteParameter("@c", entity.Id_Cliente));
        cmd.Parameters.Add(new SqliteParameter("@e", entity.Id_Empleado));
        cmd.Parameters.Add(new SqliteParameter("@f", entity.FechaVenta.ToString("yyyy-MM-dd HH:mm:ss")));
        cmd.Parameters.Add(new SqliteParameter("@m", entity.MetodoPago));
        cmd.Parameters.Add(new SqliteParameter("@t", entity.MontoTotal));
        cmd.Parameters.Add(new SqliteParameter("@s", entity.Estado));
        var id = (long)(await cmd.ExecuteScalarAsync() ?? 0L);
        entity.Id_Venta = (int)id;
        return entity;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "DELETE FROM Venta WHERE Id_Venta=@id";
        cmd.Parameters.Add(new SqliteParameter("@id", id));
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<IReadOnlyList<Venta>> GetAllAsync()
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT Id_Venta, Id_Cliente, Id_Empleado, FechaVenta, MetodoPago, MontoTotal, Estado FROM Venta ORDER BY Id_Venta DESC";
        var list = new List<Venta>();
        using var rd = await cmd.ExecuteReaderAsync();
        while (await rd.ReadAsync())
        {
            list.Add(new Venta
            {
                Id_Venta = rd.GetInt32(0),
                Id_Cliente = rd.GetInt32(1),
                Id_Empleado = rd.GetInt32(2),
                FechaVenta = DateTime.Parse(rd.GetString(3)),
                MetodoPago = rd.GetString(4),
                MontoTotal = rd.GetDouble(5),
                Estado = rd.GetInt32(6)
            });
        }
        return list;
    }

    public async Task<Venta?> GetByIdAsync(int id)
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"SELECT Id_Venta, Id_Cliente, Id_Empleado, FechaVenta, MetodoPago, MontoTotal, Estado
                            FROM Venta WHERE Id_Venta=@id";
        cmd.Parameters.Add(new SqliteParameter("@id", id));
        using var rd = await cmd.ExecuteReaderAsync();
        if (!await rd.ReadAsync()) return null;
        return new Venta
        {
            Id_Venta = rd.GetInt32(0),
            Id_Cliente = rd.GetInt32(1),
            Id_Empleado = rd.GetInt32(2),
            FechaVenta = DateTime.Parse(rd.GetString(3)),
            MetodoPago = rd.GetString(4),
            MontoTotal = rd.GetDouble(5),
            Estado = rd.GetInt32(6)
        };
    }

    public async Task<bool> UpdateAsync(Venta entity)
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"UPDATE Venta SET Id_Cliente=@c, Id_Empleado=@e, FechaVenta=@f, MetodoPago=@m, MontoTotal=@t, Estado=@s
                            WHERE Id_Venta=@id";
        cmd.Parameters.Add(new SqliteParameter("@c", entity.Id_Cliente));
        cmd.Parameters.Add(new SqliteParameter("@e", entity.Id_Empleado));
        cmd.Parameters.Add(new SqliteParameter("@f", entity.FechaVenta.ToString("yyyy-MM-dd HH:mm:ss")));
        cmd.Parameters.Add(new SqliteParameter("@m", entity.MetodoPago));
        cmd.Parameters.Add(new SqliteParameter("@t", entity.MontoTotal));
        cmd.Parameters.Add(new SqliteParameter("@s", entity.Estado));
        cmd.Parameters.Add(new SqliteParameter("@id", entity.Id_Venta));
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}

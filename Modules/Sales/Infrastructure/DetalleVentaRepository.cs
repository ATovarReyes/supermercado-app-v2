using Microsoft.Data.Sqlite;
using SupermercadoCRUD.Infrastructure.Persistence;
using SupermercadoCRUD.Modules.Sales.Application;
using SupermercadoCRUD.Modules.Sales.Domain;

namespace SupermercadoCRUD.Modules.Sales.Infrastructure;

public class DetalleVentaRepository : IDetalleVentaRepository
{
    private readonly SqliteConnectionFactory _factory;
    public DetalleVentaRepository(SqliteConnectionFactory factory) => _factory = factory;

    public async Task<Detalle_Venta> AddAsync(Detalle_Venta entity)
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"INSERT INTO Detalle_Venta(Id_Venta, Id_Producto, Cantidad, PrecioUnitario, Subtotal)
                            VALUES(@v,@p,@c,@pu,@s); SELECT last_insert_rowid();";
        cmd.Parameters.Add(new SqliteParameter("@v", entity.Id_Venta));
        cmd.Parameters.Add(new SqliteParameter("@p", entity.Id_Producto));
        cmd.Parameters.Add(new SqliteParameter("@c", entity.Cantidad));
        cmd.Parameters.Add(new SqliteParameter("@pu", entity.PrecioUnitario));
        cmd.Parameters.Add(new SqliteParameter("@s", entity.Subtotal));
        var id = (long)(await cmd.ExecuteScalarAsync() ?? 0L);
        entity.Id_Detalle = (int)id;
        return entity;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "DELETE FROM Detalle_Venta WHERE Id_Detalle=@id";
        cmd.Parameters.Add(new SqliteParameter("@id", id));
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<IReadOnlyList<Detalle_Venta>> GetAllAsync()
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"SELECT Id_Detalle, Id_Venta, Id_Producto, Cantidad, PrecioUnitario, Subtotal
                            FROM Detalle_Venta ORDER BY Id_Detalle DESC";
        var list = new List<Detalle_Venta>();
        using var rd = await cmd.ExecuteReaderAsync();
        while (await rd.ReadAsync())
        {
            list.Add(new Detalle_Venta
            {
                Id_Detalle = rd.GetInt32(0),
                Id_Venta = rd.GetInt32(1),
                Id_Producto = rd.GetInt32(2),
                Cantidad = rd.GetInt32(3),
                PrecioUnitario = rd.GetDouble(4),
                Subtotal = rd.GetDouble(5)
            });
        }
        return list;
    }

    public async Task<Detalle_Venta?> GetByIdAsync(int id)
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"SELECT Id_Detalle, Id_Venta, Id_Producto, Cantidad, PrecioUnitario, Subtotal
                            FROM Detalle_Venta WHERE Id_Detalle=@id";
        cmd.Parameters.Add(new SqliteParameter("@id", id));
        using var rd = await cmd.ExecuteReaderAsync();
        if (!await rd.ReadAsync()) return null;
        return new Detalle_Venta
        {
            Id_Detalle = rd.GetInt32(0),
            Id_Venta = rd.GetInt32(1),
            Id_Producto = rd.GetInt32(2),
            Cantidad = rd.GetInt32(3),
            PrecioUnitario = rd.GetDouble(4),
            Subtotal = rd.GetDouble(5)
        };
    }

    public async Task<bool> UpdateAsync(Detalle_Venta entity)
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"UPDATE Detalle_Venta SET Id_Venta=@v, Id_Producto=@p, Cantidad=@c, PrecioUnitario=@pu, Subtotal=@s
                            WHERE Id_Detalle=@id";
        cmd.Parameters.Add(new SqliteParameter("@v", entity.Id_Venta));
        cmd.Parameters.Add(new SqliteParameter("@p", entity.Id_Producto));
        cmd.Parameters.Add(new SqliteParameter("@c", entity.Cantidad));
        cmd.Parameters.Add(new SqliteParameter("@pu", entity.PrecioUnitario));
        cmd.Parameters.Add(new SqliteParameter("@s", entity.Subtotal));
        cmd.Parameters.Add(new SqliteParameter("@id", entity.Id_Detalle));
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}

using Microsoft.Data.Sqlite;
using SupermercadoCRUD.Infrastructure.Persistence;
using SupermercadoCRUD.Modules.CRM.Application;
using SupermercadoCRUD.Modules.CRM.Domain;

namespace SupermercadoCRUD.Modules.CRM.Infrastructure;

public class ProveedorRepository : IProveedorRepository
{
    private readonly SqliteConnectionFactory _factory;
    public ProveedorRepository(SqliteConnectionFactory factory) => _factory = factory;

    public async Task<Proveedor> AddAsync(Proveedor entity)
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"INSERT INTO Proveedor(Nombre, Telefono, Estado)
                            VALUES(@n,@t,@e); SELECT last_insert_rowid();";
        cmd.Parameters.Add(new SqliteParameter("@n", entity.Nombre));
        cmd.Parameters.Add(new SqliteParameter("@t", (object?)entity.Telefono ?? DBNull.Value));
        cmd.Parameters.Add(new SqliteParameter("@e", entity.Estado));
        var id = (long)(await cmd.ExecuteScalarAsync() ?? 0L);
        entity.Id_Proveedor = (int)id;
        return entity;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "DELETE FROM Proveedor WHERE Id_Proveedor=@id";
        cmd.Parameters.Add(new SqliteParameter("@id", id));
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<IReadOnlyList<Proveedor>> GetAllAsync()
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT Id_Proveedor, Nombre, Telefono, Estado FROM Proveedor ORDER BY Id_Proveedor DESC";
        var list = new List<Proveedor>();
        using var rd = await cmd.ExecuteReaderAsync();
        while (await rd.ReadAsync())
        {
            list.Add(new Proveedor
            {
                Id_Proveedor = rd.GetInt32(0),
                Nombre = rd.GetString(1),
                Telefono = rd.IsDBNull(2) ? null : rd.GetString(2),
                Estado = rd.GetInt32(3)
            });
        }
        return list;
    }

    public async Task<Proveedor?> GetByIdAsync(int id)
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT Id_Proveedor, Nombre, Telefono, Estado FROM Proveedor WHERE Id_Proveedor=@id";
        cmd.Parameters.Add(new SqliteParameter("@id", id));
        using var rd = await cmd.ExecuteReaderAsync();
        if (!await rd.ReadAsync()) return null;
        return new Proveedor
        {
            Id_Proveedor = rd.GetInt32(0),
            Nombre = rd.GetString(1),
            Telefono = rd.IsDBNull(2) ? null : rd.GetString(2),
            Estado = rd.GetInt32(3)
        };
    }

    public async Task<bool> UpdateAsync(Proveedor entity)
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"UPDATE Proveedor SET Nombre=@n, Telefono=@t, Estado=@e
                            WHERE Id_Proveedor=@id";
        cmd.Parameters.Add(new SqliteParameter("@n", entity.Nombre));
        cmd.Parameters.Add(new SqliteParameter("@t", (object?)entity.Telefono ?? DBNull.Value));
        cmd.Parameters.Add(new SqliteParameter("@e", entity.Estado));
        cmd.Parameters.Add(new SqliteParameter("@id", entity.Id_Proveedor));
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}

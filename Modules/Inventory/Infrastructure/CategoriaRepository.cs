using Microsoft.Data.Sqlite;
using SupermercadoCRUD.Infrastructure.Persistence;
using SupermercadoCRUD.Modules.Inventory.Application;
using SupermercadoCRUD.Modules.Inventory.Domain;

namespace SupermercadoCRUD.Modules.Inventory.Infrastructure;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly SqliteConnectionFactory _factory;
    public CategoriaRepository(SqliteConnectionFactory factory) => _factory = factory;

    public async Task<Categoria> AddAsync(Categoria entity)
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"INSERT INTO Categoria(Nombre, Descripcion, Estado)
                            VALUES(@n, @d, @e); SELECT last_insert_rowid();";
        cmd.Parameters.Add(new SqliteParameter("@n", entity.Nombre));
        cmd.Parameters.Add(new SqliteParameter("@d", (object?)entity.Descripcion ?? DBNull.Value));
        cmd.Parameters.Add(new SqliteParameter("@e", entity.Estado));
        var id = (long)(await cmd.ExecuteScalarAsync() ?? 0L);
        entity.Id_Categoria = (int)id;
        return entity;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "DELETE FROM Categoria WHERE Id_Categoria=@id";
        cmd.Parameters.Add(new SqliteParameter("@id", id));
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<IReadOnlyList<Categoria>> GetAllAsync()
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT Id_Categoria, Nombre, Descripcion, Estado FROM Categoria ORDER BY Id_Categoria DESC";
        var list = new List<Categoria>();
        using var rd = await cmd.ExecuteReaderAsync();
        while (await rd.ReadAsync())
        {
            list.Add(new Categoria
            {
                Id_Categoria = rd.GetInt32(0),
                Nombre = rd.GetString(1),
                Descripcion = rd.IsDBNull(2) ? null : rd.GetString(2),
                Estado = rd.GetInt32(3)
            });
        }
        return list;
    }

    public async Task<Categoria?> GetByIdAsync(int id)
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT Id_Categoria, Nombre, Descripcion, Estado FROM Categoria WHERE Id_Categoria=@id";
        cmd.Parameters.Add(new SqliteParameter("@id", id));
        using var rd = await cmd.ExecuteReaderAsync();
        if (!await rd.ReadAsync()) return null;
        return new Categoria
        {
            Id_Categoria = rd.GetInt32(0),
            Nombre = rd.GetString(1),
            Descripcion = rd.IsDBNull(2) ? null : rd.GetString(2),
            Estado = rd.GetInt32(3)
        };
    }

    public async Task<bool> UpdateAsync(Categoria entity)
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"UPDATE Categoria SET Nombre=@n, Descripcion=@d, Estado=@e
                            WHERE Id_Categoria=@id";
        cmd.Parameters.Add(new SqliteParameter("@n", entity.Nombre));
        cmd.Parameters.Add(new SqliteParameter("@d", (object?)entity.Descripcion ?? DBNull.Value));
        cmd.Parameters.Add(new SqliteParameter("@e", entity.Estado));
        cmd.Parameters.Add(new SqliteParameter("@id", entity.Id_Categoria));
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}


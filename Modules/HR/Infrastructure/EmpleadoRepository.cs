using Microsoft.Data.Sqlite;
using SupermercadoCRUD.Infrastructure.Persistence;
using SupermercadoCRUD.Modules.HR.Application;
using SupermercadoCRUD.Modules.HR.Domain;

namespace SupermercadoCRUD.Modules.HR.Infrastructure;

public class EmpleadoRepository : IEmpleadoRepository
{
    private readonly SqliteConnectionFactory _factory;
    public EmpleadoRepository(SqliteConnectionFactory factory) => _factory = factory;

    public async Task<Empleado> AddAsync(Empleado entity)
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"INSERT INTO Empleado(Nombre, Cargo, Estado)
                            VALUES(@n,@c,@e); SELECT last_insert_rowid();";
        cmd.Parameters.Add(new SqliteParameter("@n", entity.Nombre));
        cmd.Parameters.Add(new SqliteParameter("@c", (object?)entity.Cargo ?? DBNull.Value));
        cmd.Parameters.Add(new SqliteParameter("@e", entity.Estado));
        var id = (long)(await cmd.ExecuteScalarAsync() ?? 0L);
        entity.Id_Empleado = (int)id;
        return entity;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "DELETE FROM Empleado WHERE Id_Empleado=@id";
        cmd.Parameters.Add(new SqliteParameter("@id", id));
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<IReadOnlyList<Empleado>> GetAllAsync()
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT Id_Empleado, Nombre, Cargo, Estado FROM Empleado ORDER BY Id_Empleado DESC";
        var list = new List<Empleado>();
        using var rd = await cmd.ExecuteReaderAsync();
        while (await rd.ReadAsync())
        {
            list.Add(new Empleado
            {
                Id_Empleado = rd.GetInt32(0),
                Nombre = rd.GetString(1),
                Cargo = rd.IsDBNull(2) ? null : rd.GetString(2),
                Estado = rd.GetInt32(3)
            });
        }
        return list;
    }

    public async Task<Empleado?> GetByIdAsync(int id)
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT Id_Empleado, Nombre, Cargo, Estado FROM Empleado WHERE Id_Empleado=@id";
        cmd.Parameters.Add(new SqliteParameter("@id", id));
        using var rd = await cmd.ExecuteReaderAsync();
        if (!await rd.ReadAsync()) return null;
        return new Empleado
        {
            Id_Empleado = rd.GetInt32(0),
            Nombre = rd.GetString(1),
            Cargo = rd.IsDBNull(2) ? null : rd.GetString(2),
            Estado = rd.GetInt32(3)
        };
    }

    public async Task<bool> UpdateAsync(Empleado entity)
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"UPDATE Empleado SET Nombre=@n, Cargo=@c, Estado=@e
                            WHERE Id_Empleado=@id";
        cmd.Parameters.Add(new SqliteParameter("@n", entity.Nombre));
        cmd.Parameters.Add(new SqliteParameter("@c", (object?)entity.Cargo ?? DBNull.Value));
        cmd.Parameters.Add(new SqliteParameter("@e", entity.Estado));
        cmd.Parameters.Add(new SqliteParameter("@id", entity.Id_Empleado));
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}


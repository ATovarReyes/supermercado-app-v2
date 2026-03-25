using Microsoft.Data.Sqlite;
using SupermercadoCRUD.Infrastructure.Persistence;
using SupermercadoCRUD.Modules.Inventory.Application;
using SupermercadoCRUD.Modules.Inventory.Domain;

namespace SupermercadoCRUD.Modules.Inventory.Infrastructure;

public class ProductoRepository : IProductoRepository
{
    private readonly SqliteConnectionFactory _factory;
    public ProductoRepository(SqliteConnectionFactory factory) => _factory = factory;

    public async Task<Producto> AddAsync(Producto entity)
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"INSERT INTO Producto(Nombre, Precio, Stock, Id_Categoria, Estado)
                            VALUES(@n,@p,@s,@c,@e); SELECT last_insert_rowid();";
        cmd.Parameters.Add(new SqliteParameter("@n", entity.Nombre));
        cmd.Parameters.Add(new SqliteParameter("@p", entity.Precio));
        cmd.Parameters.Add(new SqliteParameter("@s", entity.Stock));
        cmd.Parameters.Add(new SqliteParameter("@c", entity.Id_Categoria));
        cmd.Parameters.Add(new SqliteParameter("@e", entity.Estado));
        var id = (long)(await cmd.ExecuteScalarAsync() ?? 0L);
        entity.Id_Producto = (int)id;
        return entity;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "DELETE FROM Producto WHERE Id_Producto=@id";
        cmd.Parameters.Add(new SqliteParameter("@id", id));
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<IReadOnlyList<Producto>> GetAllAsync()
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"SELECT Id_Producto, Nombre, Precio, Stock, Id_Categoria, Estado
                            FROM Producto ORDER BY Id_Producto DESC";
        var list = new List<Producto>();
        using var rd = await cmd.ExecuteReaderAsync();
        while (await rd.ReadAsync())
        {
            list.Add(new Producto
            {
                Id_Producto = rd.GetInt32(0),
                Nombre = rd.GetString(1),
                Precio = rd.GetDouble(2),
                Stock = rd.GetInt32(3),
                Id_Categoria = rd.GetInt32(4),
                Estado = rd.GetInt32(5)
            });
        }
        return list;
    }

    public async Task<Producto?> GetByIdAsync(int id)
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"SELECT Id_Producto, Nombre, Precio, Stock, Id_Categoria, Estado
                            FROM Producto WHERE Id_Producto=@id";
        cmd.Parameters.Add(new SqliteParameter("@id", id));
        using var rd = await cmd.ExecuteReaderAsync();
        if (!await rd.ReadAsync()) return null;
        return new Producto
        {
            Id_Producto = rd.GetInt32(0),
            Nombre = rd.GetString(1),
            Precio = rd.GetDouble(2),
            Stock = rd.GetInt32(3),
            Id_Categoria = rd.GetInt32(4),
            Estado = rd.GetInt32(5)
        };
    }

    public async Task<bool> UpdateAsync(Producto entity)
    {
        using var con = _factory.CreateConnection();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"UPDATE Producto SET Nombre=@n, Precio=@p, Stock=@s, Id_Categoria=@c, Estado=@e
                            WHERE Id_Producto=@id";
        cmd.Parameters.Add(new SqliteParameter("@n", entity.Nombre));
        cmd.Parameters.Add(new SqliteParameter("@p", entity.Precio));
        cmd.Parameters.Add(new SqliteParameter("@s", entity.Stock));
        cmd.Parameters.Add(new SqliteParameter("@c", entity.Id_Categoria));
        cmd.Parameters.Add(new SqliteParameter("@e", entity.Estado));
        cmd.Parameters.Add(new SqliteParameter("@id", entity.Id_Producto));
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}


using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using FoodCampuss.Application.Interfaces;
using FoodCampuss.Infrastructure.Persistence.Mappers;
using FoodCampuss.Domain.Entities;
using FoodCampuss.Infrastructure.Persistence.Models;

namespace FoodCampuss.Infrastructure.Persistence.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly string _connectionString = "workstation id=FoodCampuss.mssql.somee.com;packet size=4096;user id=R4D1C4L_3DU4RT;pwd=C0WB0YB3B0P;data source=FoodCampuss.mssql.somee.com;persist security info=False;initial catalog=FoodCampuss;TrustServerCertificate=True";

    private IDbConnection CreateConnection() => new SqlConnection(_connectionString);

    public async Task<IEnumerable<Usuario>> ObtenerTodosAsync()
    {
        const string sql = "SELECT * FROM Usuario";
        using var db = CreateConnection();
        var models = await db.QueryAsync<UsuarioModel>(sql);
        return models.Select(m => m.ToDomain());
    }

    public async Task<Usuario?> ObtenerPorIdAsync(int id)
    {
        const string sql = "SELECT * FROM Usuario WHERE Id = @Id";
        using var db = CreateConnection();
        var model = await db.QueryFirstOrDefaultAsync<UsuarioModel>(sql, new { Id = id });
        return model?.ToDomain();
    }
}

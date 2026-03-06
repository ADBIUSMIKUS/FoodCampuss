using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using FoodCampuss.Application.Interfaces;
using FoodCampuss.Infrastructure.Persistence.Mappers;
using FoodCampuss.Domain.Entities;
using FoodCampuss.Infrastructure.Persistence.Models;

namespace FoodCampuss.Infrastructure.Persistence.Repositories;

public class PlatilloRepository : IPlatilloRepository
{
    private readonly string _connectionString = "workstation id=FoodCampuss.mssql.somee.com;packet size=4096;user id=R4D1C4L_3DU4RT;pwd=C0WB0YB3B0P;data source=FoodCampuss.mssql.somee.com;persist security info=False;initial catalog=FoodCampuss;TrustServerCertificate=True";

    private IDbConnection CreateConnection() => new SqlConnection(_connectionString);

    public async Task<IEnumerable<Platillo>> ObtenerPorRestauranteAsync(int idRestaurante)
    {
        const string sql = "SELECT * FROM Platillo WHERE IdRestaurante = @IdRestaurante";
        using var db = CreateConnection();
        var models = await db.QueryAsync<PlatilloModel>(sql, new { IdRestaurante = idRestaurante });
        return models.Select(m => m.ToDomain());
    }

    public async Task<int> CrearAsync(Platillo platillo)
    {
        const string sql = "INSERT INTO Platillo (IdRestaurante, Nombre, Precio, Cantidad) VALUES (@IdRestaurante, @Nombre, @Precio, @Cantidad); SELECT CAST(SCOPE_IDENTITY() as int);";
        var model = platillo.ToPersistence();
        using var db = CreateConnection();
        return await db.ExecuteScalarAsync<int>(sql, new { model.IdRestaurante, model.Nombre, model.Precio, model.Cantidad });
    }
}

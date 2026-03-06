using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using FoodCampuss.Application.Interfaces;
using FoodCampuss.Infrastructure.Persistence.Mappers;
using FoodCampuss.Domain.Entities;
using FoodCampuss.Infrastructure.Persistence.Models;

namespace FoodCampuss.Infrastructure.Persistence.Repositories;

public class RestauranteRepository : IRestauranteRepository
{
    private readonly string _connectionString = "workstation id=FoodCampuss.mssql.somee.com;packet size=4096;user id=R4D1C4L_3DU4RT;pwd=C0WB0YB3B0P;data source=FoodCampuss.mssql.somee.com;persist security info=False;initial catalog=FoodCampuss;TrustServerCertificate=True";

    private IDbConnection CreateConnection() => new SqlConnection(_connectionString);

    public async Task<int> CrearAsync(Restaurante restaurante)
    {
        const string sql = @"
            INSERT INTO Restaurante (Nombre, Especialidad, HorarioApertura, HorarioCierre)
            VALUES (@Nombre, @Especialidad, @HorarioApertura, @HorarioCierre);
            SELECT CAST(SCOPE_IDENTITY() as int);";

        var model = restaurante.ToPersistence();

        using var db = CreateConnection();
        return await db.ExecuteScalarAsync<int>(sql, new 
        {
            model.Nombre,
            model.Especialidad,
            model.HorarioApertura,
            model.HorarioCierre
        });
    }

    public async Task<IEnumerable<Restaurante>> ObtenerTodosAsync()
    {
        const string sql = "SELECT * FROM Restaurante";

        using var db = CreateConnection();
        var models = await db.QueryAsync<RestauranteModel>(sql);
        
        return models.Select(m => m.ToDomain());
    }

    public async Task<Restaurante?> ObtenerPorIdAsync(int id)
    {
        const string sql = "SELECT * FROM Restaurante WHERE Id = @Id";

        using var db = CreateConnection();
        var model = await db.QueryFirstOrDefaultAsync<RestauranteModel>(sql, new { Id = id });
        
        return model?.ToDomain();
    }
}

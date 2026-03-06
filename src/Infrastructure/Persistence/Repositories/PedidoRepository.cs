using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using FoodCampuss.Application.Interfaces;
using FoodCampuss.Infrastructure.Persistence.Mappers;
using FoodCampuss.Domain.Entities;
using FoodCampuss.Infrastructure.Persistence.Models;

namespace FoodCampuss.Infrastructure.Persistence.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly string _connectionString = "workstation id=FoodCampuss.mssql.somee.com;packet size=4096;user id=R4D1C4L_3DU4RT;pwd=C0WB0YB3B0P;data source=FoodCampuss.mssql.somee.com;persist security info=False;initial catalog=FoodCampuss;TrustServerCertificate=True";

    private IDbConnection CreateConnection() => new SqlConnection(_connectionString);

    public async Task<int> CrearAsync(Pedido pedido, IEnumerable<DetallePedido> detalles)
    {
        using var db = CreateConnection();
        db.Open();
        using var transaction = db.BeginTransaction();
        try
        {
            const string sqlPedido = "INSERT INTO Pedido (IdUsuario, FechaHora, CostoEnvio) VALUES (@IdUsuario, @FechaHora, @CostoEnvio); SELECT CAST(SCOPE_IDENTITY() as int);";
            var pedidoModel = pedido.ToPersistence();
            var idPedido = await db.ExecuteScalarAsync<int>(sqlPedido, new { pedidoModel.IdUsuario, pedidoModel.FechaHora, pedidoModel.CostoEnvio }, transaction);
            const string sqlDetalle = "INSERT INTO DetallePedido (IdPedido, IdPlatillo, NombrePlatillo, Cantidad, Subtotal) VALUES (@IdPedido, @IdPlatillo, @NombrePlatillo, @Cantidad, @Subtotal);";
            foreach (var detalle in detalles)
            {
                var detalleModel = detalle.ToPersistence();
                await db.ExecuteAsync(sqlDetalle, new { IdPedido = idPedido, detalleModel.IdPlatillo, detalleModel.NombrePlatillo, detalleModel.Cantidad, detalleModel.Subtotal }, transaction);
            }
            transaction.Commit();
            return idPedido;
        }
        catch { transaction.Rollback(); throw; }
    }

    public async Task<IEnumerable<Pedido>> ObtenerPorUsuarioAsync(int idUsuario)
    {
        const string sql = "SELECT * FROM Pedido WHERE IdUsuario = @IdUsuario";
        using var db = CreateConnection();
        var models = await db.QueryAsync<PedidoModel>(sql, new { IdUsuario = idUsuario });
        return models.Select(m => m.ToDomain());
    }

    public async Task<(Pedido Pedido, IEnumerable<DetallePedido> Detalles)?> ObtenerConDetallesAsync(int idPedido)
    {
        const string sqlPedido = "SELECT * FROM Pedido WHERE IdPedido = @IdPedido";
        const string sqlDetalles = "SELECT * FROM DetallePedido WHERE IdPedido = @IdPedido";
        using var db = CreateConnection();
        var pedidoModel = await db.QueryFirstOrDefaultAsync<PedidoModel>(sqlPedido, new { IdPedido = idPedido });
        if (pedidoModel == null) return null;
        var detalleModels = await db.QueryAsync<DetallePedidoModel>(sqlDetalles, new { IdPedido = idPedido });
        return (pedidoModel.ToDomain(), detalleModels.Select(d => d.ToDomain()));
    }

    public async Task<IEnumerable<(Pedido Pedido, IEnumerable<DetallePedido> Detalles)>> ObtenerTodosConDetallesAsync()
    {
        const string sql = "SELECT * FROM Pedido; SELECT * FROM DetallePedido;";
        using var db = CreateConnection();
        using var multi = await db.QueryMultipleAsync(sql);
        
        var pedidos = (await multi.ReadAsync<PedidoModel>()).Select(p => p.ToDomain()).ToList();
        var detalles = (await multi.ReadAsync<DetallePedidoModel>()).Select(d => d.ToDomain()).ToList();

        var resultado = new List<(Pedido Pedido, IEnumerable<DetallePedido> Detalles)>();
        foreach (var p in pedidos)
        {
            var detallesDePedido = detalles.Where(d => d.IdPedido == p.IdPedido).ToList();
            resultado.Add((p, detallesDePedido));
        }
        return resultado;
    }

    public async Task<bool> ActualizarAsync(Pedido pedido)
    {
        const string sql = "UPDATE Pedido SET IdUsuario = @IdUsuario, FechaHora = @FechaHora, CostoEnvio = @CostoEnvio WHERE IdPedido = @IdPedido";
        using var db = CreateConnection();
        var rows = await db.ExecuteAsync(sql, new { pedido.IdUsuario, pedido.FechaHora, pedido.CostoEnvio, pedido.IdPedido });
        return rows > 0;
    }
}

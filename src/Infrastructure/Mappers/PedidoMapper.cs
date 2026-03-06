using FoodCampuss.Domain.Entities;
using FoodCampuss.Infrastructure.Persistence.Models;

namespace FoodCampuss.Infrastructure.Persistence.Mappers;

public static class PedidoMapper
{
    public static Pedido ToDomain(this PedidoModel model)
    {
        return new Pedido
        {
            IdPedido = model.IdPedido,
            IdUsuario = model.IdUsuario,
            FechaHora = model.FechaHora,
            CostoEnvio = model.CostoEnvio
        };
    }

    public static PedidoModel ToPersistence(this Pedido domain)
    {
        return new PedidoModel
        {
            IdPedido = domain.IdPedido,
            IdUsuario = domain.IdUsuario,
            FechaHora = domain.FechaHora,
            CostoEnvio = domain.CostoEnvio
        };
    }
}

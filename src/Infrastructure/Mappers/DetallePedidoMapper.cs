using FoodCampuss.Domain.Entities;
using FoodCampuss.Infrastructure.Persistence.Models;

namespace FoodCampuss.Infrastructure.Persistence.Mappers;

public static class DetallePedidoMapper
{
    public static DetallePedido ToDomain(this DetallePedidoModel model)
    {
        return new DetallePedido
        {
            IdDetalle = model.IdDetalle,
            IdPedido = model.IdPedido,
            IdPlatillo = model.IdPlatillo,
            NombrePlatillo = model.NombrePlatillo,
            Cantidad = model.Cantidad,
            Subtotal = model.Subtotal
        };
    }

    public static DetallePedidoModel ToPersistence(this DetallePedido domain)
    {
        return new DetallePedidoModel
        {
            IdDetalle = domain.IdDetalle,
            IdPedido = domain.IdPedido,
            IdPlatillo = domain.IdPlatillo,
            NombrePlatillo = domain.NombrePlatillo,
            Cantidad = domain.Cantidad,
            Subtotal = domain.Subtotal
        };
    }
}

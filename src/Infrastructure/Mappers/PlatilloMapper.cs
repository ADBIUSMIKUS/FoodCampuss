using FoodCampuss.Domain.Entities;
using FoodCampuss.Infrastructure.Persistence.Models;

namespace FoodCampuss.Infrastructure.Persistence.Mappers;

public static class PlatilloMapper
{
    public static Platillo ToDomain(this PlatilloModel model)
    {
        return new Platillo
        {
            Id = model.Id,
            IdRestaurante = model.IdRestaurante,
            Nombre = model.Nombre,
            Precio = model.Precio,
            Cantidad = model.Cantidad
        };
    }

    public static PlatilloModel ToPersistence(this Platillo domain)
    {
        return new PlatilloModel
        {
            Id = domain.Id,
            IdRestaurante = domain.IdRestaurante,
            Nombre = domain.Nombre,
            Precio = domain.Precio,
            Cantidad = domain.Cantidad
        };
    }
}

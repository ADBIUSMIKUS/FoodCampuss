using FoodCampuss.Domain.Entities;
using FoodCampuss.Infrastructure.Persistence.Models;

namespace FoodCampuss.Infrastructure.Persistence.Mappers;

public static class UsuarioMapper
{
    public static Usuario ToDomain(this UsuarioModel model)
    {
        return new Usuario
        {
            Id = model.Id,
            Nombre = model.Nombre,
            Correo = model.Correo
        };
    }

    public static UsuarioModel ToPersistence(this Usuario domain)
    {
        return new UsuarioModel
        {
            Id = domain.Id,
            Nombre = domain.Nombre,
            Correo = domain.Correo
        };
    }
}

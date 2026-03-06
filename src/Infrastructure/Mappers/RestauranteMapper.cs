using FoodCampuss.Domain.Entities;
using FoodCampuss.Infrastructure.Persistence.Models;

namespace FoodCampuss.Infrastructure.Persistence.Mappers;

public static class RestauranteMapper
{
    public static Restaurante ToDomain(this RestauranteModel model)
    {
        return new Restaurante
        {
            Id = model.Id,
            Nombre = model.Nombre,
            Especialidad = model.Especialidad,
            HorarioApertura = TimeOnly.FromTimeSpan(model.HorarioApertura),
            HorarioCierre = TimeOnly.FromTimeSpan(model.HorarioCierre)
        };
    }

    public static RestauranteModel ToPersistence(this Restaurante domain)
    {
        return new RestauranteModel
        {
            Id = domain.Id,
            Nombre = domain.Nombre,
            Especialidad = domain.Especialidad,
            HorarioApertura = domain.HorarioApertura.ToTimeSpan(),
            HorarioCierre = domain.HorarioCierre.ToTimeSpan()
        };
    }
}

using FoodCampuss.Domain.Entities;

namespace FoodCampuss.Domain.Extensions;

public static class RestauranteExtensions
{
    public static bool EstaAbierto(this Restaurante restaurante, TimeOnly horaActual)
    {
        if (restaurante.HorarioApertura < restaurante.HorarioCierre)
        {
            return horaActual >= restaurante.HorarioApertura && horaActual <= restaurante.HorarioCierre;
        }

        // Caso donde el restaurante cierra después de medianoche (ej: 18:00 a 02:00)
        return horaActual >= restaurante.HorarioApertura || horaActual <= restaurante.HorarioCierre;
    }
}

using FoodCampuss.Domain.Entities;

namespace FoodCampuss.Application.Interfaces;

public interface IPlatilloRepository
{
    Task<IEnumerable<Platillo>> ObtenerPorRestauranteAsync(int idRestaurante);
    Task<int> CrearAsync(Platillo platillo);
}

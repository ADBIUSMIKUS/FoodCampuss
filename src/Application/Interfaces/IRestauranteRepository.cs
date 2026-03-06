using FoodCampuss.Domain.Entities;

namespace FoodCampuss.Application.Interfaces;

public interface IRestauranteRepository
{
    Task<int> CrearAsync(Restaurante restaurante);
    Task<IEnumerable<Restaurante>> ObtenerTodosAsync();
    Task<Restaurante?> ObtenerPorIdAsync(int id);
}

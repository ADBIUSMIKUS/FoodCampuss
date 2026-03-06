using FoodCampuss.Application.Interfaces;
using FoodCampuss.Domain.Entities;

namespace FoodCampuss.Application.UseCases;

public class ConsultarRestaurantesUseCase
{
    private readonly IRestauranteRepository _restauranteRepository;

    public ConsultarRestaurantesUseCase(IRestauranteRepository restauranteRepository)
    {
        _restauranteRepository = restauranteRepository;
    }

    public async Task<IEnumerable<Restaurante>> ExecuteAsync()
    {
        return await _restauranteRepository.ObtenerTodosAsync();
    }
}

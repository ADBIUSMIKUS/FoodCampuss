using FoodCampuss.Application.Interfaces;
using FoodCampuss.Domain.Entities;

namespace FoodCampuss.Application.UseCases;

public class RegistrarRestauranteUseCase
{
    private readonly IRestauranteRepository _restauranteRepository;

    public RegistrarRestauranteUseCase(IRestauranteRepository restauranteRepository)
    {
        _restauranteRepository = restauranteRepository;
    }

    public async Task<int> ExecuteAsync(Restaurante restaurante)
    {
        // La validación de negocio ya está en la entidad (POCO con 'field')
        return await _restauranteRepository.CrearAsync(restaurante);
    }
}

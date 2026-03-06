using FoodCampuss.Application.Interfaces;
using FoodCampuss.Domain.Entities;

namespace FoodCampuss.Application.UseCases;

public class ConsultarPlatillosUseCase
{
    private readonly IPlatilloRepository _platilloRepository;

    public ConsultarPlatillosUseCase(IPlatilloRepository platilloRepository)
    {
        _platilloRepository = platilloRepository;
    }

    public async Task<IEnumerable<Platillo>> ExecuteAsync(int idRestaurante)
    {
        return await _platilloRepository.ObtenerPorRestauranteAsync(idRestaurante);
    }
}

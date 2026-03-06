using FoodCampuss.Application.Interfaces;
using FoodCampuss.Domain.Entities;

namespace FoodCampuss.Application.UseCases;

public class RegistrarPlatilloUseCase
{
    private readonly IPlatilloRepository _platilloRepository;

    public RegistrarPlatilloUseCase(IPlatilloRepository platilloRepository)
    {
        _platilloRepository = platilloRepository;
    }

    public async Task<int> ExecuteAsync(Platillo platillo)
    {
        if (platillo.Precio < 0) throw new ArgumentException("El precio no puede ser negativo.");
        if (string.IsNullOrWhiteSpace(platillo.Nombre)) throw new ArgumentException("El nombre es obligatorio.");

        return await _platilloRepository.CrearAsync(platillo);
    }
}

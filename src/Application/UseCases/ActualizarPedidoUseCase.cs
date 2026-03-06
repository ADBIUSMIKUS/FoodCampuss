using FoodCampuss.Application.Interfaces;
using FoodCampuss.Domain.Entities;

namespace FoodCampuss.Application.UseCases;

public class ActualizarPedidoUseCase
{
    private readonly IPedidoRepository _pedidoRepository;

    public ActualizarPedidoUseCase(IPedidoRepository pedidoRepository)
    {
        _pedidoRepository = pedidoRepository;
    }

    public async Task<bool> ExecuteAsync(Pedido pedido)
    {
        // Aquí se podrían agregar validaciones de negocio
        if (pedido.CostoEnvio < 0) throw new ArgumentException("El costo de envío no puede ser negativo.");
        
        return await _pedidoRepository.ActualizarAsync(pedido);
    }
}

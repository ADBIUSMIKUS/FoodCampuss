using FoodCampuss.Application.Interfaces;
using FoodCampuss.Domain.Entities;

namespace FoodCampuss.Application.UseCases;

public class RegistrarPedidoUseCase
{
    private readonly IPedidoRepository _pedidoRepository;

    public RegistrarPedidoUseCase(IPedidoRepository pedidoRepository)
    {
        _pedidoRepository = pedidoRepository;
    }

    public async Task<int> ExecuteAsync(Pedido pedido, IEnumerable<DetallePedido> detalles)
    {
        // En un caso de uso real aquí se podrían sumar subtotales, validar stock, etc.
        // Las validaciones básicas ya están en las entidades (field setters).
        return await _pedidoRepository.CrearAsync(pedido, detalles);
    }
}

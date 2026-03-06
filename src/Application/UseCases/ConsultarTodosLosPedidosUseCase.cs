using FoodCampuss.Application.Interfaces;
using FoodCampuss.Domain.Entities;

namespace FoodCampuss.Application.UseCases;

public class ConsultarTodosLosPedidosUseCase
{
    private readonly IPedidoRepository _pedidoRepository;

    public ConsultarTodosLosPedidosUseCase(IPedidoRepository pedidoRepository)
    {
        _pedidoRepository = pedidoRepository;
    }

    public async Task<IEnumerable<(Pedido Pedido, IEnumerable<DetallePedido> Detalles)>> ExecuteAsync()
    {
        return await _pedidoRepository.ObtenerTodosConDetallesAsync();
    }
}

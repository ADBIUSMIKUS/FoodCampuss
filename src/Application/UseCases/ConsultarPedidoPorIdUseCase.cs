using FoodCampuss.Application.Interfaces;
using FoodCampuss.Domain.Entities;

namespace FoodCampuss.Application.UseCases;

public class ConsultarPedidoPorIdUseCase
{
    private readonly IPedidoRepository _pedidoRepository;

    public ConsultarPedidoPorIdUseCase(IPedidoRepository pedidoRepository)
    {
        _pedidoRepository = pedidoRepository;
    }

    public async Task<(Pedido Pedido, IEnumerable<DetallePedido> Detalles)?> ExecuteAsync(int idPedido)
    {
        return await _pedidoRepository.ObtenerConDetallesAsync(idPedido);
    }
}

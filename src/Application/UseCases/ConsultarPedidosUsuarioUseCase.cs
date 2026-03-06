using FoodCampuss.Application.Interfaces;
using FoodCampuss.Domain.Entities;

namespace FoodCampuss.Application.UseCases;

public class ConsultarPedidosUsuarioUseCase
{
    private readonly IPedidoRepository _pedidoRepository;

    public ConsultarPedidosUsuarioUseCase(IPedidoRepository pedidoRepository)
    {
        _pedidoRepository = pedidoRepository;
    }

    public async Task<IEnumerable<Pedido>> ExecuteAsync(int idUsuario)
    {
        return await _pedidoRepository.ObtenerPorUsuarioAsync(idUsuario);
    }
}

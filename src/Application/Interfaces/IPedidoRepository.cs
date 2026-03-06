using FoodCampuss.Domain.Entities;

namespace FoodCampuss.Application.Interfaces;

public interface IPedidoRepository
{
    Task<int> CrearAsync(Pedido pedido, IEnumerable<DetallePedido> detalles);
    Task<IEnumerable<Pedido>> ObtenerPorUsuarioAsync(int idUsuario);
    Task<(Pedido Pedido, IEnumerable<DetallePedido> Detalles)?> ObtenerConDetallesAsync(int idPedido);
    Task<IEnumerable<(Pedido Pedido, IEnumerable<DetallePedido> Detalles)>> ObtenerTodosConDetallesAsync();
    Task<bool> ActualizarAsync(Pedido pedido);
}

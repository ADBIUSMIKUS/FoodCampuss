namespace FoodCampuss.Infrastructure.Persistence.Models;

public class DetallePedidoModel
{
    public int IdDetalle { get; set; }
    public int IdPedido { get; set; }
    public int IdPlatillo { get; set; }
    public string NombrePlatillo { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal Subtotal { get; set; }
}

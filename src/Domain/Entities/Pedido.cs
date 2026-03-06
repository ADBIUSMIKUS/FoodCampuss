namespace FoodCampuss.Domain.Entities;

public class Pedido
{
    public int IdPedido { get; set; }

    public int IdUsuario { get; set; }

    public DateTime FechaHora { get; set; }

    public decimal CostoEnvio
    {
        get;
        set => field = value < 0 
            ? throw new ArgumentOutOfRangeException(nameof(CostoEnvio), "Costo de envío no puede ser negativo") 
            : value;
    }
}

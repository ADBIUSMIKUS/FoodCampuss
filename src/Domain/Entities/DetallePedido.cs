namespace FoodCampuss.Domain.Entities;

public class DetallePedido
{
    public int IdDetalle { get; set; }

    public int IdPedido { get; set; }

    public int IdPlatillo { get; set; }

    public string NombrePlatillo { get; set; } = string.Empty;

    public int Cantidad
    {
        get;
        set => field = value <= 0 
            ? throw new ArgumentOutOfRangeException(nameof(Cantidad), "Cantidad debe ser mayor a 0") 
            : value;
    }

    public decimal Subtotal { get; set; }
}

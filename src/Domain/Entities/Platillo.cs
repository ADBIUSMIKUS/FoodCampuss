namespace FoodCampuss.Domain.Entities;

public class Platillo
{
    public int Id { get; set; }
    public int IdRestaurante { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Cantidad { get; set; } // Representa el stock o porción disponible
}

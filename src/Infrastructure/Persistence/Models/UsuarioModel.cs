namespace FoodCampuss.Infrastructure.Persistence.Models;

public class UsuarioModel
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
}

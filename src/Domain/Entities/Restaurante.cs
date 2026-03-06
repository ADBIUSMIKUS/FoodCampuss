namespace FoodCampuss.Domain.Entities;

public class Restaurante
{
    public int Id { get; set; }

    public required string Nombre
    {
        get;
        set => field = string.IsNullOrWhiteSpace(value) 
            ? throw new ArgumentException("Nombre es obligatorio") 
            : value;
    }

    public string Especialidad { get; set; } = string.Empty;

    public TimeOnly HorarioApertura { get; set; }

    public TimeOnly HorarioCierre { get; set; }
}

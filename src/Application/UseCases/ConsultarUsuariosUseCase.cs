using FoodCampuss.Application.Interfaces;
using FoodCampuss.Domain.Entities;

namespace FoodCampuss.Application.UseCases;

public class ConsultarUsuariosUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;

    public ConsultarUsuariosUseCase(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public async Task<IEnumerable<Usuario>> ExecuteAsync()
    {
        return await _usuarioRepository.ObtenerTodosAsync();
    }
}

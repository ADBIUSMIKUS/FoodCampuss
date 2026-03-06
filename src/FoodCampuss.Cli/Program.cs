using Microsoft.Extensions.DependencyInjection;
using FoodCampuss.Application.Interfaces;
using FoodCampuss.Application.UseCases;
using FoodCampuss.Domain.Entities;
using FoodCampuss.Infrastructure.Persistence.Repositories;
using System.Globalization;

namespace FoodCampuss.Cli;

class Program
{
    static async Task Main(string[] args)
    {
        var services = new ServiceCollection();
        ConfigureServices(services);
        var serviceProvider = services.BuildServiceProvider();

        bool running = true;
        while (running)
        {
            Console.Clear();
            Console.WriteLine("=== FoodCampuss CLI System ===");
            Console.WriteLine("1. Registrar restaurante");
            Console.WriteLine("2. Consultar restaurantes");
            Console.WriteLine("3. Consultar platillos de restaurante");
            Console.WriteLine("4. Registrar pedido");
            Console.WriteLine("5. Consultar pedidos por usuario");
            Console.WriteLine("6. Consultar TODOS los pedidos y platillos");
            Console.WriteLine("7. Consultar TODOS los usuarios");
            Console.WriteLine("8. Editar pedido");
            Console.WriteLine("9. Registrar platillo");
            Console.WriteLine("10. Salir");
            Console.Write("\nSeleccione una opción: ");

            var input = Console.ReadLine();

            try
            {
                switch (input)
                {
                    case "1": await RegistrarRestaurante(serviceProvider.GetRequiredService<RegistrarRestauranteUseCase>()); break;
                    case "2": await ConsultarRestaurantes(serviceProvider.GetRequiredService<ConsultarRestaurantesUseCase>()); break;
                    case "3": await ConsultarPlatillos(serviceProvider.GetRequiredService<ConsultarPlatillosUseCase>()); break;
                    case "4": await RegistrarPedido(serviceProvider.GetRequiredService<RegistrarPedidoUseCase>()); break;
                    case "5": await ConsultarPedidosPorUsuario(serviceProvider.GetRequiredService<ConsultarPedidosUsuarioUseCase>()); break;
                    case "6": await ConsultarTodosLosPedidos(serviceProvider.GetRequiredService<ConsultarTodosLosPedidosUseCase>()); break;
                    case "7": await ConsultarUsuarios(serviceProvider.GetRequiredService<ConsultarUsuariosUseCase>()); break;
                    case "8": await EditarPedido(serviceProvider.GetRequiredService<ActualizarPedidoUseCase>(), serviceProvider.GetRequiredService<ConsultarPedidoPorIdUseCase>()); break;
                    case "9": await RegistrarPlatillo(serviceProvider.GetRequiredService<RegistrarPlatilloUseCase>()); break;
                    case "10": running = false; break;
                    default: MostrarError("Opción no válida."); break;
                }
            }
            catch (Exception ex) { MostrarError($"Ocurrió un error inesperado: {ex.Message}"); }

            if (running) { Console.WriteLine("\nPresione cualquier tecla para continuar..."); Console.ReadKey(); }
        }
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddScoped<IRestauranteRepository, RestauranteRepository>();
        services.AddScoped<IPedidoRepository, PedidoRepository>();
        services.AddScoped<IPlatilloRepository, PlatilloRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<RegistrarRestauranteUseCase>();
        services.AddScoped<RegistrarPedidoUseCase>();
        services.AddScoped<ConsultarRestaurantesUseCase>();
        services.AddScoped<ConsultarPedidosUsuarioUseCase>();
        services.AddScoped<ConsultarPlatillosUseCase>();
        services.AddScoped<ConsultarTodosLosPedidosUseCase>();
        services.AddScoped<ConsultarUsuariosUseCase>();
        services.AddScoped<ActualizarPedidoUseCase>();
        services.AddScoped<ConsultarPedidoPorIdUseCase>();
        services.AddScoped<RegistrarPlatilloUseCase>();
    }

    private static async Task RegistrarPlatillo(RegistrarPlatilloUseCase useCase)
    {
        Console.WriteLine("\n--- Registrar Nuevo Platillo ---");
        // El ID es generado automáticamente por la base de datos (IDENTITY)
        Console.Write("Nombre del Platillo: "); string nombre = Console.ReadLine() ?? "";
        Console.Write("Precio: "); if (!decimal.TryParse(Console.ReadLine(), out decimal precio)) { MostrarError("Precio inválido."); return; }
        Console.Write("ID Restaurante: "); if (!int.TryParse(Console.ReadLine(), out int idRestaurante)) { MostrarError("ID Restaurante inválido."); return; }
        Console.Write("Cantidad inicial (opcional, enter para 100): ");
        string inputCant = Console.ReadLine() ?? "";
        int cantidad = string.IsNullOrWhiteSpace(inputCant) ? 100 : (int.TryParse(inputCant, out int c) ? c : 100);

        try
        {
            var id = await useCase.ExecuteAsync(new Platillo { Nombre = nombre, Precio = precio, IdRestaurante = idRestaurante, Cantidad = cantidad });
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Platillo registrado exitosamente (ID: {id})");
            Console.ResetColor();
        }
        catch (Exception ex) { MostrarError(ex.Message); }
    }

    private static async Task ConsultarUsuarios(ConsultarUsuariosUseCase useCase)
    {
        Console.WriteLine("\n--- Lista de Usuarios ---");
        var usuarios = await useCase.ExecuteAsync();
        if (!usuarios.Any()) { Console.WriteLine("No hay usuarios registrados."); return; }
        foreach (var u in usuarios) Console.WriteLine($"ID: {u.Id} | Nombre: {u.Nombre} | Correo: {u.Correo}");
    }

    private static async Task EditarPedido(ActualizarPedidoUseCase actualizarUseCase, ConsultarPedidoPorIdUseCase consultarUseCase)
    {
        Console.WriteLine("\n--- Editar Pedido ---");
        Console.Write("Ingrese el ID del pedido a editar: ");
        if (!int.TryParse(Console.ReadLine(), out int idPedido)) { MostrarError("ID inválido."); return; }

        var result = await consultarUseCase.ExecuteAsync(idPedido);
        if (result == null) { MostrarError("Pedido no encontrado."); return; }

        var pedido = result.Value.Pedido;
        Console.WriteLine($"Editando Pedido #{pedido.IdPedido} (Usuario actual: {pedido.IdUsuario}, Envío actual: ${pedido.CostoEnvio})");

        Console.Write("Nuevo ID Usuario (deje en blanco para mantener): ");
        string inputIdU = Console.ReadLine() ?? "";
        if (!string.IsNullOrEmpty(inputIdU) && int.TryParse(inputIdU, out int nuevoIdU)) pedido.IdUsuario = nuevoIdU;

        Console.Write("Nuevo Costo Envío (deje en blanco para mantener): ");
        string inputEnvio = Console.ReadLine() ?? "";
        if (!string.IsNullOrEmpty(inputEnvio) && decimal.TryParse(inputEnvio, out decimal nuevoEnvio)) pedido.CostoEnvio = nuevoEnvio;

        try
        {
            var exito = await actualizarUseCase.ExecuteAsync(pedido);
            if (exito) { Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("Pedido actualizado exitosamente."); Console.ResetColor(); }
            else { MostrarError("No se pudo actualizar el pedido."); }
        }
        catch (Exception ex) { MostrarError(ex.Message); }
    }

    private static async Task RegistrarRestaurante(RegistrarRestauranteUseCase useCase)
    {
        Console.WriteLine("\n--- Registrar Nuevo Restaurante ---");
        Console.Write("Nombre: "); string nombre = Console.ReadLine() ?? "";
        Console.Write("Especialidad: "); string especialidad = Console.ReadLine() ?? "";
        Console.Write("Horario Apertura (HH:mm): "); if (!TimeOnly.TryParseExact(Console.ReadLine(), "HH:mm", out var apertura)) { MostrarError("Formato de hora inválido."); return; }
        Console.Write("Horario Cierre (HH:mm): "); if (!TimeOnly.TryParseExact(Console.ReadLine(), "HH:mm", out var cierre)) { MostrarError("Formato de hora inválido."); return; }
        try { var id = await useCase.ExecuteAsync(new Restaurante { Nombre = nombre, Especialidad = especialidad, HorarioApertura = apertura, HorarioCierre = cierre }); Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine($"Restaurante registrado exitosamente (ID: {id})"); Console.ResetColor(); }
        catch (Exception ex) { MostrarError(ex.Message); }
    }

    private static async Task ConsultarRestaurantes(ConsultarRestaurantesUseCase useCase)
    {
        var res = await useCase.ExecuteAsync();
        foreach (var r in res) Console.WriteLine($"[{r.Id}] {r.Nombre} ({r.Especialidad}) | {r.HorarioApertura} - {r.HorarioCierre}");
    }

    private static async Task ConsultarPlatillos(ConsultarPlatillosUseCase useCase)
    {
        Console.Write("ID Restaurante: "); if (!int.TryParse(Console.ReadLine(), out int id)) return;
        var plats = await useCase.ExecuteAsync(id);
        foreach (var p in plats) Console.WriteLine($"ID: {p.Id} | {p.Nombre} | Cant: {p.Cantidad} | Precio: ${p.Precio}");
    }

    private static async Task RegistrarPedido(RegistrarPedidoUseCase useCase)
    {
        Console.Write("ID Usuario: "); if (!int.TryParse(Console.ReadLine(), out int idU)) return;
        Console.Write("Costo Envío: "); if (!decimal.TryParse(Console.ReadLine(), out decimal envio)) return;
        var detalles = new List<DetallePedido>();
        while (true) {
            Console.WriteLine("\nAgregar Detalle (ID Platillo o enter para finalizar):");
            string sId = Console.ReadLine() ?? ""; if (string.IsNullOrEmpty(sId)) break;
            if (!int.TryParse(sId, out int idP)) break;
            Console.Write("Nombre Platillo: "); string nP = Console.ReadLine() ?? "";
            Console.Write("Cantidad: "); if (!int.TryParse(Console.ReadLine(), out int cant)) break;
            Console.Write("Precio Unitario: "); if (!decimal.TryParse(Console.ReadLine(), out decimal pre)) break;
            detalles.Add(new DetallePedido { IdPlatillo = idP, NombrePlatillo = nP, Cantidad = cant, Subtotal = cant * pre });
        }
        if (detalles.Any()) { var id = await useCase.ExecuteAsync(new Pedido { IdUsuario = idU, FechaHora = DateTime.Now, CostoEnvio = envio }, detalles); Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine($"Pedido registrado exitosamente (ID: {id})"); Console.ResetColor(); }
    }

    private static async Task ConsultarPedidosPorUsuario(ConsultarPedidosUsuarioUseCase useCase)
    {
        Console.Write("ID Usuario: "); if (!int.TryParse(Console.ReadLine(), out int id)) return;
        var peds = await useCase.ExecuteAsync(id);
        foreach (var p in peds) Console.WriteLine($"ID: {p.IdPedido} | Fecha: {p.FechaHora} | Envío: ${p.CostoEnvio}");
    }

    private static async Task ConsultarTodosLosPedidos(ConsultarTodosLosPedidosUseCase useCase)
    {
        var data = await useCase.ExecuteAsync();
        if (!data.Any()) { Console.WriteLine("No hay pedidos registrados."); return; }

        foreach (var item in data)
        {
            Console.WriteLine($"\n========================================");
            Console.WriteLine($"PEDIDO #{item.Pedido.IdPedido} | Usuario: {item.Pedido.IdUsuario}");
            Console.WriteLine($"Fecha: {item.Pedido.FechaHora} | Envío: ${item.Pedido.CostoEnvio}");
            Console.WriteLine($"----------------------------------------");
            Console.WriteLine($"  ID  | Platillo             | Cant | Subtotal");
            foreach (var d in item.Detalles)
            {
                Console.WriteLine($"  {d.IdPlatillo,-3} | {d.NombrePlatillo,-20} | {d.Cantidad,-4} | ${d.Subtotal}");
            }
            decimal total = item.Detalles.Sum(d => d.Subtotal) + item.Pedido.CostoEnvio;
            Console.WriteLine($"----------------------------------------");
            Console.WriteLine($"TOTAL DEL PEDIDO: ${total}");
        }
    }

    private static void MostrarError(string mensaje) { Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine($"ERROR: {mensaje}"); Console.ResetColor(); }
}

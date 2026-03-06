Contexto:
Sistema FoodCampuss en .NET 10 con arquitectura limpia.

Proyecto:
/src/Application

Tarea:

Definir interfaces de repositorio para:

Restaurantes
Pedidos

Requisitos:

RestauranteRepository
- Crear restaurante
- Obtener todos
- Buscar por Id

PedidoRepository
- Crear pedido
- Obtener pedidos por usuario
- Obtener pedido con detalles

Restricciones:

- Solo interfaces
- Sin implementación
- Sin referencias a Infrastructure
- Deben trabajar con entidades de Domain

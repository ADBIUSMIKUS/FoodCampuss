Contexto:
Sistema FoodCampuss implementado con Clean Architecture.

Necesito mappers que conviertan:

Infrastructure Models → Domain Entities
Domain Entities → Infrastructure Models

Tablas:

Restaurante
Pedido
DetallePedido

Restricciones:

- Los mappers deben estar en el proyecto Application.
- No usar AutoMapper.
- Implementar clases estáticas manuales.
- Mantener separación estricta entre Domain e Infrastructure.

Salida esperada:

Clases Mapper con métodos:

ToDomain()
ToPersistence()

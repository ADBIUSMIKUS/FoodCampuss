Contexto:
Estoy desarrollando el sistema "FoodCampuss" en .NET 10 con C# 14 usando Clean Architecture.

Estructura del proyecto:
/src
   /Domain
   /Application
   /Infrastructure
   /FoodCampuss.Cli

Reglas del dominio:
Catálogo:
Restaurante(Id, Nombre obligatorio, Especialidad, HorarioApertura, HorarioCierre)

Maestro:
Pedido(IdPedido, IdUsuario, FechaHora, CostoEnvio no negativo)

Detalle:
DetallePedido(IdDetalle, IdPedido, IdPlatillo, Cantidad > 0, Subtotal)

Restricciones técnicas obligatorias:
- Las entidades deben ser POCOs puras.
- Sin dependencias externas.
- Usar la nueva palabra clave `field` en setters para validar reglas de negocio.
- Evitar campos privados explícitos.

Además:
Implementa un Extension Member que determine si un restaurante está abierto basado en su horario.

Salida esperada:
Clases completas de dominio en C#.
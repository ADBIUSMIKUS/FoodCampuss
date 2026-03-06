Contexto:
Estoy desarrollando un sistema de consola en .NET 10 y C# 14 llamado "FoodCampuss". 
La base de datos está en SQL Server 2022 Express alojada en Somee.

Restricciones de infraestructura:
- Somee impone un límite de 30 MB para datos y 30 MB para logs.
- El script dummy debe ser ligero.
- Máximo 15 restaurantes.
- Solo algunos pedidos históricos.

Base de datos:
FoodCampuss
Servidor:
FoodCampuss.mssql.somee.com

Tablas existentes:
Restaurante(Id, Nombre, Especialidad, HorarioApertura, HorarioCierre)
Pedido(IdPedido, IdUsuario, FechaHora, CostoEnvio)
DetallePedido(IdDetalle, IdPedido, IdPlatillo, Cantidad, Subtotal)

Tarea:
Genera un script SQL Server que:

1 Inserte máximo 15 restaurantes.
2 Inserte algunos pedidos históricos (5-10).
3 Inserte detalles de pedidos asociados.
4 Mantenga coherencia entre claves foráneas.
5 Cantidad siempre mayor a 0.
6 Subtotal consistente.

El script debe ser optimizado para Somee.
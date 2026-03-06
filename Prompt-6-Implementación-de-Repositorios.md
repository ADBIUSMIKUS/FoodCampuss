Contexto:
Sistema FoodCampuss.

Proyecto:
/src/Infrastructure

Tecnologías:
Dapper
SQL Server
Somee

Connection String:

workstation id=FoodCampuss.mssql.somee.com;
packet size=4096;
user id=R4D1C4L_3DU4RT;
pwd=C0WB0YB3B0P;
data source=FoodCampuss.mssql.somee.com;
persist security info=False;
initial catalog=FoodCampuss;
TrustServerCertificate=True

Tarea:

Implementar las interfaces:

IRestauranteRepository
IPedidoRepository

Requisitos:

- Usar Dapper
- Consultas SQL explícitas
- Manejo de conexión SQL
- Manejo de errores

Funciones:

Restaurantes
- Insertar
- Obtener todos
- Obtener por Id

Pedidos
- Crear pedido maestro
- Insertar detalles
- Consultar pedidos por usuario

Salida:

Clases listas para compilar.
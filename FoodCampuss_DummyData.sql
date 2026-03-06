-- SQL Script for FoodCampuss - Dummy Data for Somee (SQL Server 2022)
-- Constraints: 30MB data/log limit, lightweight, max 15 restaurants.

-- 1. Insert up to 5 Users
SET IDENTITY_INSERT Usuario ON;
INSERT INTO Usuario (Id, Nombre, Correo) VALUES
(500, 'Juan Perez', 'juan.perez@example.com'),
(501, 'Maria Lopez', 'maria.lopez@example.com'),
(502, 'Carlos Ruiz', 'carlos.ruiz@example.com'),
(503, 'Ana Gomez', 'ana.gomez@example.com'),
(504, 'Luis Torres', 'luis.torres@example.com');
SET IDENTITY_INSERT Usuario OFF;

-- 2. Insert up to 15 Restaurants
INSERT INTO Restaurante (Id, Nombre, Especialidad, HorarioApertura, HorarioCierre) VALUES
(1, 'Pizzería Napolitana', 'Italiana', '12:00:00', '23:00:00'),
(2, 'Burger Master', 'Hamburguesas', '11:00:00', '22:00:00'),
(3, 'Sushi Zen', 'Japonesa', '13:00:00', '23:30:00'),
(4, 'Tacos El Guero', 'Mexicana', '09:00:00', '01:00:00'),
(5, 'Curry House', 'India', '12:00:00', '21:00:00'),
(6, 'Steak & Grill', 'Carnes', '13:00:00', '22:00:00'),
(7, 'Pasta Fresca', 'Italiana', '11:30:00', '21:30:00'),
(8, 'Wok & Roll', 'Asiática Fusion', '11:00:00', '22:00:00'),
(9, 'La Parrilla Paisa', 'Colombiana', '07:00:00', '19:00:00'),
(10, 'Veggie Delight', 'Vegetariana', '10:00:00', '20:00:00'),
(11, 'Donut King', 'Postres', '08:00:00', '20:00:00'),
(12, 'Sea Food Palace', 'Mariscos', '12:00:00', '22:00:00'),
(13, 'Chicken Express', 'Pollo Frito', '10:00:00', '23:00:00'),
(14, 'Healthy Bowl', 'Ensaladas', '09:00:00', '18:00:00'),
(15, 'Baguette Gourmet', 'Sandwiches', '08:00:00', '21:00:00');

-- 3. Insert Historical Orders (8 orders)
SET IDENTITY_INSERT Pedido ON;
INSERT INTO Pedido (IdPedido, IdUsuario, FechaHora, CostoEnvio) VALUES
(101, 500, '2026-03-01 12:30:00', 5.50),
(102, 501, '2026-03-01 14:15:00', 3.00),
(103, 502, '2026-03-02 19:45:00', 4.00),
(104, 500, '2026-03-03 20:00:00', 2.50),
(105, 503, '2026-03-04 13:00:00', 6.00),
(106, 504, '2026-03-05 11:30:00', 1.50),
(107, 501, '2026-03-05 21:10:00', 5.00),
(108, 502, '2026-03-06 12:00:00', 4.50);
SET IDENTITY_INSERT Pedido OFF;

-- 4. Insert Order Details (Linked to Pedido and dummy Platillo IDs)
-- Note: Assuming IdPlatillo exists elsewhere or the DB schema is lax for this dummy script.
SET IDENTITY_INSERT DetallePedido ON;
INSERT INTO DetallePedido (IdDetalle, IdPedido, IdPlatillo, Cantidad, Subtotal) VALUES
(1, 101, 1001, 2, 25.00), -- Order 101: 2x Pizza Margarita
(2, 101, 1002, 1, 12.50), -- Order 101: 1x Garlic Bread
(3, 102, 2001, 1, 15.00), -- Order 102: 1x Cheese Burger
(4, 103, 3001, 3, 45.00), -- Order 103: 3x Salmon Nigiri
(5, 104, 4001, 5, 20.00), -- Order 104: 5x Tacos al Pastor
(6, 105, 5001, 1, 18.00), -- Order 105: 1x Chicken Curry
(7, 105, 5002, 2, 4.00),  -- Order 105: 2x Naan Bread
(8, 106, 9001, 2, 16.00), -- Order 106: 2x Arepa de Huevo
(9, 107, 1001, 1, 12.50), -- Order 107: 1x Pizza Margarita
(10, 108, 1101, 6, 18.00); -- Order 108: 6x Donuts Mix
SET IDENTITY_INSERT DetallePedido OFF;


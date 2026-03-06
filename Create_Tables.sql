-- Script para crear las tablas en FoodCampuss (Somee SQL Server)

-- 1. Tabla Usuario
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Usuario]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Usuario](
        [Id] [int] IDENTITY(1,1) PRIMARY KEY,
        [Nombre] [nvarchar](100) NOT NULL,
        [Correo] [nvarchar](100) NOT NULL
    )
END

-- 2. Tabla Restaurante
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Restaurante]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Restaurante](
        [Id] [int] IDENTITY(1,1) PRIMARY KEY,
        [Nombre] [nvarchar](100) NOT NULL,
        [Especialidad] [nvarchar](100) NULL,
        [HorarioApertura] [time](7) NOT NULL,
        [HorarioCierre] [time](7) NOT NULL
    )
END

-- 3. Tabla Pedido
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Pedido]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Pedido](
        [IdPedido] [int] IDENTITY(1,1) PRIMARY KEY,
        [IdUsuario] [int] NOT NULL,
        [FechaHora] [datetime] NOT NULL,
        [CostoEnvio] [decimal](18, 2) NOT NULL,
        CONSTRAINT [FK_Pedido_Usuario] FOREIGN KEY([IdUsuario])
        REFERENCES [dbo].[Usuario] ([Id])
    )
END

-- 3. Tabla DetallePedido
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DetallePedido]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[DetallePedido](
        [IdDetalle] [int] IDENTITY(1,1) PRIMARY KEY,
        [IdPedido] [int] NOT NULL,
        [IdPlatillo] [int] NOT NULL,
        [Cantidad] [int] NOT NULL,
        [Subtotal] [decimal](18, 2) NOT NULL,
        CONSTRAINT [FK_DetallePedido_Pedido] FOREIGN KEY([IdPedido])
        REFERENCES [dbo].[Pedido] ([IdPedido])
    )
END

-- 4. Tabla Platillo
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Platillo]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Platillo](
        [Id] [int] IDENTITY(1,1) PRIMARY KEY,
        [IdRestaurante] [int] NOT NULL,
        [Nombre] [nvarchar](100) NOT NULL,
        [Precio] [decimal](18, 2) NOT NULL,
        [Cantidad] [int] NOT NULL DEFAULT 100,
        CONSTRAINT [FK_Platillo_Restaurante] FOREIGN KEY([IdRestaurante])
        REFERENCES [dbo].[Restaurante] ([Id])
    )
END

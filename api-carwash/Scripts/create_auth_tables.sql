-- ──────────────────────────────────────────────────────────────────────────────
-- TABLA DE ROLES
-- ──────────────────────────────────────────────────────────────────────────────
CREATE TABLE [dbo].[Roles] (
    [Id] INT PRIMARY KEY, -- Usamos 0 para Admin y 1 para Usuario según pedido
    [Nombre] NVARCHAR(50) NOT NULL UNIQUE
);

-- Insertar roles iniciales
INSERT INTO [dbo].[Roles] ([Id], [Nombre]) VALUES (0, 'Admin');
INSERT INTO [dbo].[Roles] ([Id], [Nombre]) VALUES (1, 'Usuario');

-- ──────────────────────────────────────────────────────────────────────────────
-- TABLA DE USUARIOS (Versión corregida con FK a Roles)
-- ──────────────────────────────────────────────────────────────────────────────
CREATE TABLE [dbo].[Usuarios] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [NombreUsuario] NVARCHAR(100) NOT NULL UNIQUE,
    [Email] NVARCHAR(255) NOT NULL UNIQUE,
    [PasswordHash] NVARCHAR(MAX) NOT NULL,
    [IdRol] INT NOT NULL DEFAULT 1,
    [Activo] BIT NOT NULL DEFAULT 1,
    [CreadoEn] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT [FK_Usuarios_Roles] FOREIGN KEY ([IdRol]) REFERENCES [dbo].[Roles]([Id])
);

-- Index para búsquedas rápidas por nombre de usuario
CREATE INDEX [IX_Usuarios_NombreUsuario] ON [dbo].[Usuarios] ([NombreUsuario]);
